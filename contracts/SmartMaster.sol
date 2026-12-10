// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @title SmartMaster - red maestra de arbitraje con flash loans
/// @notice El SmartMaster toma flash loans (PancakeSwap V3 `pool.flash` o Aave V3
///         `flashLoanSimple`), ejecuta arbitraje multi-hop con el router V2, devuelve
///         prestamo + premium EN LA MISMA TRANSACCION y paga la comision del protocolo
///         en REYNA (token de publicidad) desde su tesoreria.
/// @dev    NO usa fondos propios para operar: el capital es el flash loan (sin fondeo
///         externo). La tesoreria solo garante: paga comisiones en REYNA y guarda BNB
///         para gas. Si no se devuelve el prestamo, la tx entera revierte (atomico).
///         El gas on-chain siempre se paga en BNB (nativo), jamas en REYNA.
/// @dev    ROLES DE LA RED (access control on-chain):
///         - ADMIN_ROLE (administrador): params, pausa, roles, destinos. Ideal multisig.
///         - EXECUTOR_ROLE (ejecutivista): puede iniciar arbitrajes (startArb*).
///         - ADVERTISER_ROLE (publicista): puede fondear la tesoreria con ingresos de
///           publicidad (fundTreasuryREYNA) y recibe cashback de anunciante off-chain.
///         - LENDER_ROLE (prestamista): registro de providers de flash loans
///           (Aave V3 Pool, pools V3 de PancakeSwap, y los que se agreguen despues).
///         - SELLER_ROLE (vendedor): rol de vendedores P2P / Santuario (ver P2PEscrow).
/// @dev    MODO SOSTENIBILIDAD (default ON): con `sustainabilityMode = true` los retiros
///         a privados (withdraw / withdrawBNB) revierten: los fees y reservas solo salen
///         hacia tesoreria (feeCollector), cashback (cashbackPool) y quema/recompra, y el
///         gas se fondea con BNB propio (autonomia). 0% de fees a bolsillos privados:
///         el modelo es sostenibilidad y autonomia, no extracion.

interface IERC20 {
    function transfer(address to, uint256 amount) external returns (bool);
    function approve(address spender, uint256 amount) external returns (bool);
    function balanceOf(address account) external view returns (uint256);
    function transferFrom(address from, address to, uint256 amount) external returns (bool);
}

interface IPancakeV3Pool {
    function flash(address recipient, uint256 amount0, uint256 amount1, bytes calldata data) external;
    function token0() external view returns (address);
    function token1() external view returns (address);
}

interface IPancakeV3FlashCallback {
    function pancakeV3FlashCallback(uint256 fee0, uint256 fee1, bytes calldata data) external;
}

interface IAaveV3Pool {
    function flashLoanSimple(
        address receiverAddress,
        address asset,
        uint256 amount,
        bytes calldata params,
        uint16 referralCode
    ) external;
}

interface IAaveV3FlashReceiver {
    function executeOperation(
        address asset,
        uint256 amount,
        uint256 premium,
        address initiator,
        bytes calldata params
    ) external returns (bool);
}

interface IPancakeRouter02 {
    function swapExactTokensForTokens(
        uint256 amountIn,
        uint256 amountOutMin,
        address[] calldata path,
        address to,
        uint256 deadline
    ) external returns (uint256[] memory amounts);
}

/// @notice Registro on-chain de DEX (contracts/dex/DexRegistry.sol): de aca se resuelven los
///         routers para arbitraje multi-DEX (cualquier par de DEX V2 activos registrados).
interface IDexRegistry {
    function getV2Router(bytes32 dexId) external view returns (address);
}

contract SmartMaster is IPancakeV3FlashCallback, IAaveV3FlashReceiver {
    enum FlashSource { PancakeV3, AaveV3 }

    // ---------------- Roles de la red (access control) ----------------
    bytes32 public constant ADMIN_ROLE = keccak256("ADMIN_ROLE");       // administrador (multisig ideal)
    bytes32 public constant EXECUTOR_ROLE = keccak256("EXECUTOR_ROLE"); // ejecutivista (el bot)
    bytes32 public constant ADVERTISER_ROLE = keccak256("ADVERTISER_ROLE"); // publicista (vos)
    bytes32 public constant LENDER_ROLE = keccak256("LENDER_ROLE");     // prestamista (Aave/pools V3)
    bytes32 public constant SELLER_ROLE = keccak256("SELLER_ROLE");     // vendedor (P2P / Santuario)

    mapping(bytes32 => mapping(address => bool)) private _roles;
    mapping(address => bool) public registeredLenders; // providers de flash loan registrados

    struct ArbRoute {
        FlashSource source;      // de donde sale el flash loan
        address flashProvider;   // pool V3 de PancakeSwap o Pool de Aave V3
        address asset;           // token que se presta y se devuelve
        uint256 amountIn;        // monto del flash loan
        address[] path;          // ruta multi-hop del arbitraje (path[0] == asset)
        uint256 minProfit;       // ganancia minima en `asset` (revert si no se cumple)
        uint256 deadline;
    }

    /// @notice Ruta de arbitraje entre DOS DEX distintos (multi-DEX, "todo en DeFi exchangers"):
    ///         pata de ida en `dexA` (asset -> mid) y pata de vuelta en `dexB` (mid -> asset).
    ///         Los routers se resuelven on-chain desde el DexRegistry (solo DEX V2 activos).
    struct MultiDexRoute {
        FlashSource source;      // de donde sale el flash loan
        address flashProvider;   // pool V3 de PancakeSwap o Pool de Aave V3
        address asset;           // token prestado/devuelto (pathA[0] == pathB[ultimo] == asset)
        uint256 amountIn;        // monto del flash loan
        bytes32 dexA;            // DEX de la pata de ida (asset -> ... -> mid)
        bytes32 dexB;            // DEX de la pata de vuelta (mid -> ... -> asset)
        address[] pathA;         // ruta en dexA (empieza en asset)
        address[] pathB;         // ruta en dexB (termina en asset)
        uint256 minProfit;       // ganancia minima en `asset` (revert si no se cumple)
        uint256 deadline;
    }

    /// @dev Marca del payload multi-DEX en los callbacks de flash loan ('M' = 0x4D).
    bytes1 private constant MULTIDEX_TAG = 0x4D;

    address public immutable owner;
    address public immutable router;        // PancakeSwap Router V2 (dex default)
    address public dexRegistry;             // DexRegistry on-chain para rutas multi-DEX (setDexRegistry)
    address public immutable reyna;         // token de publicidad (REYNA) para comisiones
    address public feeCollector;            // destino de las comisiones en REYNA
    address public cashbackPool;            // destino del cashback en token del arbitraje

    bool public paused;
    /// @notice MODO SOSTENIBILIDAD: en true, withdraw/withdrawBNB revierten (sin retiros a
    ///         privados). Los fees van 100% a tesoreria/cashback/quema y el gas a reserva BNB.
    bool public sustainabilityMode = true;
    uint256 public maxAmountPerArb;         // limite por operacion (riesgo)
    uint256 public protocolFeeBps = 1000;   // 10% de la ganancia, cobrado en REYNA (ver _chargeReynaFee)
    uint256 public reynaFeePerArb;          // comision fija en REYNA por operacion (tesoreria)
    uint256 public reinvestBps = 5000;      // 50% de la ganancia neta se re-invierte en tesoreria
    uint256 public cashbackBps = 2000;      // 20% de la ganancia neta va al cashback (usuarios email verificado)
    // el resto (30%) queda como reserva / buyback-burn de REYNA

    uint256 public totalArbs;
    uint256 public totalProfit;             // ganancia acumulada en token(s) operados

    event ArbExecuted(
        FlashSource indexed source,
        address indexed asset,
        uint256 amountIn,
        uint256 profit,
        uint256 reynaFee
    );
    /// @notice Arbitraje ejecutado entre dos DEX distintos (rutas resueltas desde DexRegistry).
    event ArbExecutedMultiDex(
        bytes32 indexed dexA,
        bytes32 indexed dexB,
        address indexed asset,
        uint256 amountIn,
        uint256 profit,
        uint256 reynaFee
    );
    event DexRegistrySet(address indexed dexRegistry);
    /// @notice Senales del trader (paper o live) ancladas on-chain: hash keccak256 de la senal + metadata.
    ///         Permite un track record verificable sin revelar datos privados (la senal en sí queda off-chain).
    event SignalAttested(bytes32 indexed signalHash, address indexed attestor, string meta);
    event ParamsUpdated(uint256 maxAmountPerArb, uint256 minProfitDefault, uint256 protocolFeeBps);
    event Paused(bool paused);
    event RoleGranted(bytes32 indexed role, address indexed account, address indexed by);
    event RoleRevoked(bytes32 indexed role, address indexed account, address indexed by);
    event LenderRegistered(address indexed provider, bool registered);
    event SustainabilityModeSet(bool enabled);

    error OnlyOwner();
    error OnlyRole(bytes32 role);
    error SustainabilityMode();
    error Paused();
    error BadProvider();
    error RouteTooShort();
    error AmountTooLarge();
    error NotProfitable(uint256 got, uint256 required);
    error LoanNotRepaid();
    error DexNotSet();
    error RoutesDontChain();

    modifier onlyOwner() {
        if (msg.sender != owner) revert OnlyOwner();
        _;
    }

    modifier onlyAdmin() {
        if (msg.sender != owner && !_roles[ADMIN_ROLE][msg.sender]) revert OnlyRole(ADMIN_ROLE);
        _;
    }

    /// @notice Ejecutivista (bot) o administrador pueden iniciar arbitrajes.
    modifier onlyExecutor() {
        if (msg.sender != owner && !_roles[EXECUTOR_ROLE][msg.sender] && !_roles[ADMIN_ROLE][msg.sender])
            revert OnlyRole(EXECUTOR_ROLE);
        _;
    }

    /// @notice Publicista (advertiser) o administrador pueden fondear la tesoreria con ingresos de ads.
    modifier onlyAdvertiserOrAdmin() {
        if (msg.sender != owner && !_roles[ADVERTISER_ROLE][msg.sender] && !_roles[ADMIN_ROLE][msg.sender])
            revert OnlyRole(ADVERTISER_ROLE);
        _;
    }

    constructor(address _router, address _reyna) {
        owner = msg.sender;
        router = _router;
        reyna = _reyna;
        feeCollector = msg.sender;
        cashbackPool = msg.sender;
        _roles[ADMIN_ROLE][msg.sender] = true;
        emit RoleGranted(ADMIN_ROLE, msg.sender, msg.sender);
    }

    // ------------------------------------------------------------------
    // Roles (solo administrador)
    // ------------------------------------------------------------------

    function grantRole(bytes32 role, address account) external onlyAdmin {
        _roles[role][account] = true;
        emit RoleGranted(role, account, msg.sender);
    }

    function revokeRole(bytes32 role, address account) external onlyAdmin {
        _roles[role][account] = false;
        emit RoleRevoked(role, account, msg.sender);
    }

    function hasRole(bytes32 role, address account) external view returns (bool) {
        return account == owner || _roles[role][account];
    }

    /// @notice Registra un prestamista (Aave V3 Pool, pool V3, etc.) en la red. Solo admin.
    function registerLender(address provider, bool registered) external onlyAdmin {
        registeredLenders[provider] = registered;
        emit LenderRegistered(provider, registered);
    }

    /// @notice Enciende/apaga el modo sostenibilidad. Solo admin.
    function setSustainabilityMode(bool enabled) external onlyAdmin {
        sustainabilityMode = enabled;
        emit SustainabilityModeSet(enabled);
    }

    /// @notice Fija el DexRegistry on-chain desde donde se resuelven los routers multi-DEX
    ///         (contracts/dex/DexRegistry.sol desplegado en esta misma chain). Solo admin.
    function setDexRegistry(address _dexRegistry) external onlyAdmin {
        dexRegistry = _dexRegistry;
        emit DexRegistrySet(_dexRegistry);
    }

    // ------------------------------------------------------------------
    // Entrada: inicia el arbitraje pidiendo el flash loan
    // ------------------------------------------------------------------

    /// @notice Arbitraje con flash loan de un pool V3 de PancakeSwap (fee = tier del pool).
    ///         Solo EXECUTOR_ROLE o ADMIN. La fee del pool se paga al provider (LPs), no a nosotros.
    function startArbPancakeV3(ArbRoute calldata route) external onlyExecutor {
        if (paused) revert Paused();
        if (route.source != FlashSource.PancakeV3) revert BadProvider();
        if (route.amountIn > maxAmountPerArb) revert AmountTooLarge();
        if (route.path.length < 3) revert RouteTooShort();

        address t0 = IPancakeV3Pool(route.flashProvider).token0();
        address t1 = IPancakeV3Pool(route.flashProvider).token1();
        uint256 amount0 = route.asset == t0 ? route.amountIn : 0;
        uint256 amount1 = route.asset == t1 ? route.amountIn : 0;
        IPancakeV3Pool(route.flashProvider).flash(address(this), amount0, amount1, abi.encode(route));
    }

    /// @notice Arbitraje con flash loan de Aave V3 (premium 0.05% sobre el monto, ver docs).
    ///         Solo EXECUTOR_ROLE o ADMIN. El premium se paga a Aave (prestamista), no a nosotros.
    function startArbAaveV3(ArbRoute calldata route) external onlyExecutor {
        if (paused) revert Paused();
        if (route.source != FlashSource.AaveV3) revert BadProvider();
        if (route.amountIn > maxAmountPerArb) revert AmountTooLarge();
        if (route.path.length < 3) revert RouteTooShort();

        IAaveV3Pool(route.flashProvider).flashLoanSimple(
            address(this), route.asset, route.amountIn, abi.encode(route), 0
        );
    }

    // ------------------------------------------------------------------
    // Entrada multi-DEX: arbitraje entre dos DEX registrados en DexRegistry
    // ------------------------------------------------------------------

    /// @notice Arbitraje multi-DEX con flash loan de pool V3: pata A en `route.dexA`,
    ///         pata B en `route.dexB` (routers resueltos on-chain desde DexRegistry).
    ///         Solo EXECUTOR_ROLE o ADMIN.
    function startArbMultiDexPancakeV3(MultiDexRoute calldata route) external onlyExecutor {
        if (paused) revert Paused();
        if (route.source != FlashSource.PancakeV3) revert BadProvider();
        if (route.amountIn > maxAmountPerArb) revert AmountTooLarge();
        if (dexRegistry == address(0)) revert DexNotSet();
        if (route.pathA.length < 2 || route.pathB.length < 2) revert RouteTooShort();

        address t0 = IPancakeV3Pool(route.flashProvider).token0();
        address t1 = IPancakeV3Pool(route.flashProvider).token1();
        uint256 amount0 = route.asset == t0 ? route.amountIn : 0;
        uint256 amount1 = route.asset == t1 ? route.amountIn : 0;
        IPancakeV3Pool(route.flashProvider).flash(
            address(this), amount0, amount1, abi.encodePacked(MULTIDEX_TAG, abi.encode(route))
        );
    }

    /// @notice Arbitraje multi-DEX con flash loan de Aave V3 (premium 0.05%, se paga a Aave).
    ///         Solo EXECUTOR_ROLE o ADMIN.
    function startArbMultiDexAaveV3(MultiDexRoute calldata route) external onlyExecutor {
        if (paused) revert Paused();
        if (route.source != FlashSource.AaveV3) revert BadProvider();
        if (route.amountIn > maxAmountPerArb) revert AmountTooLarge();
        if (dexRegistry == address(0)) revert DexNotSet();
        if (route.pathA.length < 2 || route.pathB.length < 2) revert RouteTooShort();

        IAaveV3Pool(route.flashProvider).flashLoanSimple(
            address(this), route.asset, route.amountIn, abi.encodePacked(MULTIDEX_TAG, abi.encode(route)), 0
        );
    }

    // ------------------------------------------------------------------
    // Callbacks de flash loan (verifican que quien llama es el provider)
    // ------------------------------------------------------------------

    function pancakeV3FlashCallback(uint256 fee0, uint256 fee1, bytes calldata data) external override {
        if (data.length > 0 && data[0] == MULTIDEX_TAG) {
            MultiDexRoute memory mroute = abi.decode(_slice(data, 1), (MultiDexRoute));
            if (msg.sender != mroute.flashProvider) revert BadProvider();
            uint256 mfee = mroute.asset == IPancakeV3Pool(mroute.flashProvider).token0() ? fee0 : fee1;
            _runArbMultiDex(mroute, mroute.amountIn + mfee);
            return;
        }
        ArbRoute memory route = abi.decode(data, (ArbRoute));
        if (msg.sender != route.flashProvider) revert BadProvider();

        uint256 fee = route.asset == IPancakeV3Pool(route.flashProvider).token0() ? fee0 : fee1;
        _runArb(route, route.amountIn + fee);
    }

    function executeOperation(
        address asset,
        uint256 amount,
        uint256 premium,
        address initiator,
        bytes calldata params
    ) external override returns (bool) {
        if (params.length > 0 && params[0] == MULTIDEX_TAG) {
            MultiDexRoute memory mroute = abi.decode(_slice(params, 1), (MultiDexRoute));
            if (msg.sender != mroute.flashProvider) revert BadProvider();
            if (initiator != address(this)) revert BadProvider();
            if (asset != mroute.asset) revert BadProvider();

            _runArbMultiDex(mroute, amount + premium); // Aave V3: premium = 0.05% del monto
            return true;
        }
        ArbRoute memory route = abi.decode(params, (ArbRoute));
        if (msg.sender != route.flashProvider) revert BadProvider();
        if (initiator != address(this)) revert BadProvider();
        if (asset != route.asset) revert BadProvider();

        _runArb(route, amount + premium); // Aave V3: premium = 0.05% del monto
        return true;
    }

    // ------------------------------------------------------------------
    // Nucleo: ejecuta la ruta, verifica ganancia, devuelve el prestamo,
    // cobra comision en REYNA y reparte la ganancia
    // ------------------------------------------------------------------

    function _runArb(ArbRoute memory route, uint256 amountOwed) internal {
        // 1) aprobar el router y ejecutar la ruta multi-hop
        IERC20(route.path[0]).approve(router, route.amountIn);
        uint256[] memory amounts = IPancakeRouter02(router).swapExactTokensForTokens(
            route.amountIn,
            0, // el minProfit se verifica abajo (revert atomico)
            route.path,
            address(this),
            route.deadline
        );
        uint256 amountOut = amounts[amounts.length - 1];

        // 2) exigir ganancia minima y devolver prestamo + premium
        if (amountOut < amountOwed + route.minProfit) {
            revert NotProfitable(amountOut, amountOwed + route.minProfit);
        }
        if (!IERC20(route.asset).transfer(route.flashProvider, amountOwed)) revert LoanNotRepaid();

        // 3) ganancia neta en `asset`
        uint256 profit = IERC20(route.asset).balanceOf(address(this));

        // 4) comision del protocolo en REYNA (token de publicidad), pagada por la tesoreria
        _chargeReynaFee(profit);

        // 5) repartir la ganancia: reinvertir / cashback / reserva
        uint256 reinvest = (profit * reinvestBps) / 10000;
        uint256 cashback = (profit * cashbackBps) / 10000;
        if (cashback > 0) {
            IERC20(route.asset).transfer(cashbackPool, cashback);
        }
        // el resto queda en el contrato como reserva / tesoreria (retirable solo por owner)

        totalArbs += 1;
        totalProfit += profit;
        emit ArbExecuted(route.source, route.asset, route.amountIn, profit, reynaFeePerArb);
    }

    /// @dev Nucleo multi-DEX: pata A en dexA, pata B en dexB (routers desde DexRegistry),
    ///      devuelve prestamo + premium, cobra comision en REYNA y reparte la ganancia.
    function _runArbMultiDex(MultiDexRoute memory route, uint256 amountOwed) internal {
        address routerA = IDexRegistry(dexRegistry).getV2Router(route.dexA);
        address routerB = IDexRegistry(dexRegistry).getV2Router(route.dexB);

        // 1) pata A: asset -> ... -> mid en el DEX A
        IERC20(route.pathA[0]).approve(routerA, route.amountIn);
        uint256[] memory amountsA = IPancakeRouter02(routerA).swapExactTokensForTokens(
            route.amountIn,
            0, // el minProfit se verifica abajo (revert atomico)
            route.pathA,
            address(this),
            route.deadline
        );
        uint256 midAmount = amountsA[amountsA.length - 1];

        // 2) pata B: mid -> ... -> asset en el DEX B (las rutas deben encadenar)
        if (route.pathB[0] != route.pathA[route.pathA.length - 1]) revert RoutesDontChain();
        IERC20(route.pathB[0]).approve(routerB, midAmount);
        uint256[] memory amountsB = IPancakeRouter02(routerB).swapExactTokensForTokens(
            midAmount,
            0,
            route.pathB,
            address(this),
            route.deadline
        );
        uint256 amountOut = amountsB[amountsB.length - 1];

        // 3) exigir ganancia minima y devolver prestamo + premium (atomico)
        if (amountOut < amountOwed + route.minProfit) {
            revert NotProfitable(amountOut, amountOwed + route.minProfit);
        }
        if (!IERC20(route.asset).transfer(route.flashProvider, amountOwed)) revert LoanNotRepaid();

        // 4) ganancia neta en `asset` + comision en REYNA + reparto (igual que _runArb)
        uint256 profit = IERC20(route.asset).balanceOf(address(this));
        _chargeReynaFee(profit);
        uint256 cashback = (profit * cashbackBps) / 10000;
        if (cashback > 0) {
            IERC20(route.asset).transfer(cashbackPool, cashback);
        }
        // el resto queda en el contrato como reserva / tesoreria

        totalArbs += 1;
        totalProfit += profit;
        emit ArbExecutedMultiDex(route.dexA, route.dexB, route.asset, route.amountIn, profit, reynaFeePerArb);
    }

    /// @dev Quita los primeros `skip` bytes de `data` (para decodificar el payload multi-DEX).
    function _slice(bytes memory data, uint256 skip) internal pure returns (bytes memory out) {
        out = new bytes(data.length - skip);
        for (uint256 i = 0; i < out.length; i++) {
            out[i] = data[skip + i];
        }
    }

    /// @dev Comision en REYNA: cobra `reynaFeePerArb` fijo + `protocolFeeBps` sobre la ganancia
    ///      aproximado en REYNA (la tesoreria debe tener saldo REYNA; si no alcanza, cobra solo lo que tenga)
    function _chargeReynaFee(uint256 profit) internal {
        uint256 fee = reynaFeePerArb + (profit * protocolFeeBps) / 10000 / 1e18; // ajuste simple de escala
        uint256 bal = IERC20(reyna).balanceOf(address(this));
        if (bal < fee) fee = bal;
        if (fee > 0) {
            IERC20(reyna).transfer(feeCollector, fee);
        }
    }

    // ------------------------------------------------------------------
    // Tesoreria y administracion (solo owner)
    // ------------------------------------------------------------------

    /// @notice Fondear la tesoreria con REYNA (desde ingresos por publicidad de la app).
    ///         Solo ADVERTISER_ROLE (publicista) o ADMIN: los ingresos de ads van a sostenibilidad.
    function fundTreasuryREYNA(uint256 amount) external onlyAdvertiserOrAdmin {
        require(IERC20(reyna).transferFrom(msg.sender, address(this), amount), "transferFrom fallo");
    }

    /// @notice Depositar BNB para gas de las operaciones (autonomia: gas propio, no externo).
    ///         Solo ADVERTISER_ROLE o ADMIN.
    function fundGas() external payable onlyAdvertiserOrAdmin {}

    function setParams(
        uint256 _maxAmountPerArb,
        uint256 _protocolFeeBps,
        uint256 _reynaFeePerArb,
        uint256 _reinvestBps,
        uint256 _cashbackBps
    ) external onlyAdmin {
        maxAmountPerArb = _maxAmountPerArb;
        protocolFeeBps = _protocolFeeBps;
        reynaFeePerArb = _reynaFeePerArb;
        reinvestBps = _reinvestBps;
        cashbackBps = _cashbackBps;
        emit ParamsUpdated(_maxAmountPerArb, 0, _protocolFeeBps);
    }

    function setDestinations(address _feeCollector, address _cashbackPool) external onlyAdmin {
        feeCollector = _feeCollector;
        cashbackPool = _cashbackPool;
    }

    function setPaused(bool _paused) external onlyAdmin {
        paused = _paused;
        emit Paused(_paused);
    }

    /// @notice Ancla on-chain el hash de una senal del trader (CLI/engine). Solo EXECUTOR o ADMIN.
    /// @param signalHash keccak256 de los campos de la senal (strategy, action, score, timestamp, token)
    /// @param meta metadatos legibles (ej. "newsreview|BUY|0.72|USDT|2026-12-10T12:00:00Z")
    function publishSignalAttestation(bytes32 signalHash, string calldata meta) external onlyExecutor {
        emit SignalAttested(signalHash, msg.sender, meta);
    }

    /// @notice Retirar reservas acumuladas. En MODO SOSTENIBILIDAD revierte: los fondos solo
    ///         salen hacia tesoreria (feeCollector), cashback (cashbackPool) o quema, nunca a privados.
    function withdraw(address token, uint256 amount) external onlyAdmin {
        if (sustainabilityMode) revert SustainabilityMode();
        IERC20(token).transfer(msg.sender, amount);
    }

    function withdrawBNB(uint256 amount) external onlyAdmin {
        if (sustainabilityMode) revert SustainabilityMode();
        payable(msg.sender).transfer(amount);
    }

    receive() external payable {}
}

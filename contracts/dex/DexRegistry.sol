// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @title DexRegistry - registro on-chain de exchangers DeFi (DEX) de UNA chain
/// @notice Se despliega UNA vez por red EVM (ej. en BSC mainnet chainId 56) y registra
///         TODOS los DEX donde la red puede operar: router, factory, quoter, tipo y fee.
///         SmartMaster resuelve desde aca los routers para arbitraje multi-DEX
///         (startArbMultiDex*): cualquier par de DEX V2 activos sirve para arb.
/// @dev    Los tokens REYNA (ReynaToken.sol) y SANT (SantoReceptacle.sol) son BEP-20/ERC-20
///         planos (sin blacklist, sin impuesto, sin hooks): se pueden listar como par en
///         CUALQUIERA de estos DEX, igual que cualquier otro token.
/// @dev    Tipos: V2 (router estilo Uniswap V2 / PancakeSwap V2, ejecutable on-chain por
///         SmartMaster), V3 (liquidez concentrada, solo cotizacion via quoter por ahora),
///         Solidly (Aerodrome-style, rutas como structs), Aggregator (smart router).
///         Invertir en criptoactivos es de alto riesgo. DYOR. Nada de aca es consejo financiero.
contract DexRegistry {
    enum DexType { V2, V3, Solidly, Aggregator }

    // ---------------- Roles ----------------
    bytes32 public constant ADMIN_ROLE = keccak256("ADMIN_ROLE");         // administrador (multisig ideal)
    bytes32 public constant REGISTRAR_ROLE = keccak256("REGISTRAR_ROLE"); // puede registrar/activar DEX y lenders

    struct DexInfo {
        bytes32 dexId;        // keccak256 del id normalizado, ej. keccak256("pancakeswap-v2")
        string name;          // "PancakeSwap V2"
        DexType dexType;      // V2 | V3 | Solidly | Aggregator
        address router;       // router de swaps
        address factory;      // factory de pools/pares
        address quoter;       // quoter V3 (address(0) si no aplica)
        uint16 feeBps;        // V2: fee total por salto en bps (25 = 0.25%, 30 = 0.30%); otros: 0 (usan tiers)
        uint24 feeTier;       // V3: fee tier default del pool (100/500/3000/10000); otros: 0
        bool active;          // si esta activo para operar
        uint256 registeredAt;
    }

    address public immutable owner;
    mapping(bytes32 => mapping(address => bool)) private _roles;
    mapping(bytes32 => DexInfo) private _dexes;
    bytes32[] private _dexIds;

    event RoleGranted(bytes32 indexed role, address indexed account, address indexed by);
    event RoleRevoked(bytes32 indexed role, address indexed account, address indexed by);
    event DexRegistered(bytes32 indexed dexId, string name, DexType dexType, address router, address factory, address quoter);
    event DexAddressesUpdated(bytes32 indexed dexId, address router, address factory, address quoter);
    event DexSetActive(bytes32 indexed dexId, bool active);

    error OnlyOwner();
    error OnlyRole(bytes32 role);
    error DexExists();
    error DexUnknown();
    error NotV2OrInactive();
    error BadArgs();

    modifier onlyAdmin() {
        if (msg.sender != owner && !_roles[ADMIN_ROLE][msg.sender]) revert OnlyRole(ADMIN_ROLE);
        _;
    }

    modifier onlyRegistrarOrAdmin() {
        if (msg.sender != owner && !_roles[REGISTRAR_ROLE][msg.sender] && !_roles[ADMIN_ROLE][msg.sender])
            revert OnlyRole(REGISTRAR_ROLE);
        _;
    }

    constructor() {
        owner = msg.sender;
        _roles[ADMIN_ROLE][msg.sender] = true;
        emit RoleGranted(ADMIN_ROLE, msg.sender, msg.sender);
    }

    // ---------------- Roles ----------------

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

    /// @notice chainId de la red donde esta desplegado este registro (block.chainid).
    function chainId() external view returns (uint256) {
        return block.chainid;
    }

    /// @notice Id canonico de un DEX a partir de su nombre normalizado (ej. "pancakeswap-v2").
    function dexIdOf(string calldata name) external pure returns (bytes32) {
        return keccak256(bytes(name));
    }

    // ---------------- Registro de DEX ----------------

    /// @notice Registra un DEX. Solo REGISTRAR_ROLE o ADMIN. dexId = keccak256(name normalizado).
    function registerDex(
        bytes32 dexId,
        string calldata name,
        DexType dexType,
        address router,
        address factory,
        address quoter,
        uint16 feeBps,
        uint24 feeTier
    ) external onlyRegistrarOrAdmin {
        if (dexId == bytes32(0)) revert BadArgs();
        if (_dexes[dexId].router != address(0)) revert DexExists();
        if (router == address(0) || factory == address(0)) revert BadArgs();
        _dexes[dexId] = DexInfo({
            dexId: dexId,
            name: name,
            dexType: dexType,
            router: router,
            factory: factory,
            quoter: quoter,
            feeBps: feeBps,
            feeTier: feeTier,
            active: true,
            registeredAt: block.timestamp
        });
        _dexIds.push(dexId);
        emit DexRegistered(dexId, name, dexType, router, factory, quoter);
    }

    /// @notice Registro en lote (seed inicial del catalogo, ej. desde config/dexs.example.json).
    function registerMany(
        bytes32[] calldata ids,
        string[] calldata names,
        DexType[] calldata types,
        address[] calldata routers,
        address[] calldata factories,
        address[] calldata quoters,
        uint16[] calldata feesBps,
        uint24[] calldata feeTiers
    ) external onlyRegistrarOrAdmin {
        uint256 n = ids.length;
        if (names.length != n || types.length != n || routers.length != n || factories.length != n
            || quoters.length != n || feesBps.length != n || feeTiers.length != n) revert BadArgs();
        for (uint256 i = 0; i < n; i++) {
            if (ids[i] == bytes32(0) || _dexes[ids[i]].router != address(0)) continue; // salta duplicados
            if (routers[i] == address(0) || factories[i] == address(0)) continue;
            _dexes[ids[i]] = DexInfo({
                dexId: ids[i],
                name: names[i],
                dexType: types[i],
                router: routers[i],
                factory: factories[i],
                quoter: quoters[i],
                feeBps: feesBps[i],
                feeTier: feeTiers[i],
                active: true,
                registeredAt: block.timestamp
            });
            _dexIds.push(ids[i]);
            emit DexRegistered(ids[i], names[i], types[i], routers[i], factories[i], quoters[i]);
        }
    }

    /// @notice Activa/desactiva un DEX para operar. Solo REGISTRAR_ROLE o ADMIN.
    function setDexActive(bytes32 dexId, bool active) external onlyRegistrarOrAdmin {
        if (_dexes[dexId].router == address(0)) revert DexUnknown();
        _dexes[dexId].active = active;
        emit DexSetActive(dexId, active);
    }

    /// @notice Actualiza direcciones de un DEX (router/factory/quoter). Solo ADMIN.
    function updateDexAddresses(bytes32 dexId, address router, address factory, address quoter) external onlyAdmin {
        DexInfo storage d = _dexes[dexId];
        if (d.router == address(0)) revert DexUnknown();
        require(router != address(0) && factory != address(0), "router/factory cero");
        d.router = router;
        d.factory = factory;
        d.quoter = quoter;
        emit DexAddressesUpdated(dexId, router, factory, quoter);
    }

    // ---------------- Consultas ----------------

    function getDex(bytes32 dexId) external view returns (DexInfo memory) {
        DexInfo storage d = _dexes[dexId];
        if (d.router == address(0)) revert DexUnknown();
        return d;
    }

    function isActive(bytes32 dexId) external view returns (bool) {
        return _dexes[dexId].router != address(0) && _dexes[dexId].active;
    }

    /// @notice Router de cualquier DEX registrado (activo o no).
    function getRouter(bytes32 dexId) external view returns (address) {
        DexInfo storage d = _dexes[dexId];
        if (d.router == address(0)) revert DexUnknown();
        return d.router;
    }

    /// @notice Router compatible con Router02 (V2) y ACTIVO, para ejecucion on-chain por SmartMaster.
    ///         Revierte si el DEX no existe, no es V2 o esta inactivo.
    function getV2Router(bytes32 dexId) external view returns (address) {
        DexInfo storage d = _dexes[dexId];
        if (d.router == address(0) || d.dexType != DexType.V2 || !d.active) revert NotV2OrInactive();
        return d.router;
    }

    function count() external view returns (uint256) {
        return _dexIds.length;
    }

    function dexIdAt(uint256 index) external view returns (bytes32) {
        return _dexIds[index];
    }

    function listDexIds() external view returns (bytes32[] memory) {
        return _dexIds;
    }
}

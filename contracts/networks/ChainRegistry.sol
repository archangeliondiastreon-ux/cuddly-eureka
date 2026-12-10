// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @title ChainRegistry - registro HUB multi-chain de la red SmartMaster
/// @notice Se despliega UNA SOLA VEZ (hub, ej. en BSC mainnet) y registra cada red EVM
///         donde la red opera: chainId, nombre, wrapped native, los contratos desplegados
///         en esa chain (SmartMaster, DexRegistry, REYNA, SANT) y los lenders de flash loans.
///         Ademas ancla cross-chain los hashes de las senales ejecutadas en cada red
///         (track record verificable sin revelar datos privados).
/// @dev    El gas on-chain siempre se paga en el nativo de cada red (BNB/ETH/MATIC...),
///         jamas en REYNA. Las direcciones de contratos por chain son referencias
///         informativas para la app y los auditores (cada despliegue vive en su propia chain).
///         Invertir en criptoactivos es de alto riesgo. DYOR. Nada de aca es consejo financiero.
contract ChainRegistry {
    // ---------------- Roles ----------------
    bytes32 public constant ADMIN_ROLE = keccak256("ADMIN_ROLE");         // administrador (multisig ideal)
    bytes32 public constant REGISTRAR_ROLE = keccak256("REGISTRAR_ROLE"); // registra redes y lenders
    bytes32 public constant ATTESTOR_ROLE = keccak256("ATTESTOR_ROLE");   // ancla senales cross-chain (el bot)

    struct NetworkInfo {
        uint64 chainId;          // 56 = BSC, 1 = Ethereum, 137 = Polygon, 42161 = Arbitrum, 8453 = Base, 97 = BSC testnet
        string name;             // "BNB Smart Chain"
        address wrappedNative;   // WBNB / WETH / WMATIC ...
        address smartMaster;     // SmartMaster desplegado en esa chain (address(0) si aun no)
        address dexRegistry;     // DexRegistry desplegado en esa chain (address(0) si aun no)
        address reynaToken;      // REYNA (ReynaToken) desplegado en esa chain (address(0) si aun no)
        address santToken;       // SANT (SantoReceptacle) desplegado en esa chain (address(0) si aun no)
        bool active;
        uint256 registeredAt;
    }

    struct LenderInfo {
        address provider;        // contrato del lender en ESA chain (Aave V3 Pool, pool V3, Venus...)
        string kind;             // "aave-v3" | "pancake-v3-pool" | "venus" | otro
        bool active;
    }

    address public immutable owner;
    mapping(bytes32 => mapping(address => bool)) private _roles;
    mapping(uint64 => NetworkInfo) private _networks;
    mapping(uint64 => mapping(address => LenderInfo)) private _lenders;
    uint64[] private _chainIds;

    event RoleGranted(bytes32 indexed role, address indexed account, address indexed by);
    event RoleRevoked(bytes32 indexed role, address indexed account, address indexed by);
    event NetworkRegistered(uint64 indexed chainId, string name, address wrappedNative);
    event NetworkSetActive(uint64 indexed chainId, bool active);
    event NetworkContractsUpdated(uint64 indexed chainId, address smartMaster, address dexRegistry, address reynaToken, address santToken);
    event LenderRegistered(uint64 indexed chainId, address indexed provider, string kind, bool active);
    /// @notice Senal ejecutada en `chainId` anclada cross-chain: hash keccak256 de la senal + metadata.
    event SignalAttestedCrossChain(uint64 indexed chainId, bytes32 indexed signalHash, address indexed attestor, string meta);

    error OnlyOwner();
    error OnlyRole(bytes32 role);
    error NetworkExists();
    error NetworkUnknown();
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

    modifier onlyAttestor() {
        if (msg.sender != owner && !_roles[ATTESTOR_ROLE][msg.sender] && !_roles[ADMIN_ROLE][msg.sender])
            revert OnlyRole(ATTESTOR_ROLE);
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

    /// @notice chainId del hub donde esta desplegado este registro.
    function hubChainId() external view returns (uint256) {
        return block.chainid;
    }

    // ---------------- Redes ----------------

    /// @notice Registra una red EVM donde la red SmartMaster opera. Solo REGISTRAR_ROLE o ADMIN.
    function registerNetwork(
        uint64 chainId,
        string calldata name,
        address wrappedNative,
        address smartMaster,
        address dexRegistry,
        address reynaToken,
        address santToken
    ) external onlyRegistrarOrAdmin {
        if (chainId == 0) revert BadArgs();
        if (bytes(_networks[chainId].name).length != 0) revert NetworkExists();
        if (wrappedNative == address(0)) revert BadArgs();
        _networks[chainId] = NetworkInfo({
            chainId: chainId,
            name: name,
            wrappedNative: wrappedNative,
            smartMaster: smartMaster,
            dexRegistry: dexRegistry,
            reynaToken: reynaToken,
            santToken: santToken,
            active: true,
            registeredAt: block.timestamp
        });
        _chainIds.push(chainId);
        emit NetworkRegistered(chainId, name, wrappedNative);
    }

    /// @notice Activa/desactiva una red. Solo REGISTRAR_ROLE o ADMIN.
    function setNetworkActive(uint64 chainId, bool active) external onlyRegistrarOrAdmin {
        if (bytes(_networks[chainId].name).length == 0) revert NetworkUnknown();
        _networks[chainId].active = active;
        emit NetworkSetActive(chainId, active);
    }

    /// @notice Actualiza las direcciones de contratos desplegados en una red. Solo ADMIN.
    function updateNetworkContracts(
        uint64 chainId,
        address smartMaster,
        address dexRegistry,
        address reynaToken,
        address santToken
    ) external onlyAdmin {
        NetworkInfo storage n = _networks[chainId];
        if (bytes(n.name).length == 0) revert NetworkUnknown();
        n.smartMaster = smartMaster;
        n.dexRegistry = dexRegistry;
        n.reynaToken = reynaToken;
        n.santToken = santToken;
        emit NetworkContractsUpdated(chainId, smartMaster, dexRegistry, reynaToken, santToken);
    }

    // ---------------- Lenders (flash loans) por red ----------------

    /// @notice Registra un provider de flash loans en una red (Aave V3 Pool, pool V3, Venus...).
    function registerLender(uint64 chainId, address provider, string calldata kind, bool active)
        external
        onlyRegistrarOrAdmin
    {
        if (bytes(_networks[chainId].name).length == 0) revert NetworkUnknown();
        if (provider == address(0)) revert BadArgs();
        _lenders[chainId][provider] = LenderInfo({ provider: provider, kind: kind, active: active });
        emit LenderRegistered(chainId, provider, kind, active);
    }

    function setLenderActive(uint64 chainId, address provider, bool active) external onlyRegistrarOrAdmin {
        if (_lenders[chainId][provider].provider == address(0)) revert BadArgs();
        _lenders[chainId][provider].active = active;
        emit LenderRegistered(chainId, provider, _lenders[chainId][provider].kind, active);
    }

    // ---------------- Consultas ----------------

    function getNetwork(uint64 chainId) external view returns (NetworkInfo memory) {
        NetworkInfo storage n = _networks[chainId];
        if (bytes(n.name).length == 0) revert NetworkUnknown();
        return n;
    }

    function isNetworkActive(uint64 chainId) external view returns (bool) {
        return bytes(_networks[chainId].name).length != 0 && _networks[chainId].active;
    }

    function getLender(uint64 chainId, address provider) external view returns (LenderInfo memory) {
        return _lenders[chainId][provider];
    }

    function count() external view returns (uint256) {
        return _chainIds.length;
    }

    function chainIdAt(uint256 index) external view returns (uint64) {
        return _chainIds[index];
    }

    function listChainIds() external view returns (uint64[] memory) {
        return _chainIds;
    }

    // ---------------- Attestation cross-chain de senales ----------------

    /// @notice Ancla cross-chain el hash de una senal ejecutada en `chainId` (solo ATTESTOR_ROLE o ADMIN).
    /// @param chainId red donde se ejecuto la senal (debe estar activa)
    /// @param signalHash keccak256 de los campos de la senal (strategy, action, score, timestamp, token)
    /// @param meta metadatos legibles (ej. "arbitrage|BUY|0.81|USDT|2026-12-10T12:00:00Z")
    function attestSignal(uint64 chainId, bytes32 signalHash, string calldata meta) external onlyAttestor {
        if (!this.isNetworkActive(chainId)) revert NetworkUnknown();
        emit SignalAttestedCrossChain(chainId, signalHash, msg.sender, meta);
    }
}

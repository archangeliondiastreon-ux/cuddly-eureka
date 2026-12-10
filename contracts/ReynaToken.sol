// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @title ReynaToken (REYNA) - token BEP-20 de publicidad/utilidad de DeFi Arb App
/// @notice NO es una inversion: no promete retorno, ni revalorizacion, ni dividendos.
///         Utilidad prevista (todo on-chain y verificable):
///         1) Parte de los ingresos por publicidad de la app se destina a la tesoreria
///            del token (recompra+quema o fondos del proyecto).
///         2) Pagos entre usuarios (incl. envios de grandes sumas) usando el contrato
///            P2PEscrow, nunca custodia de fondos por la app.
///         3) Recompensas por ver anuncios rewarded de forma voluntaria (opt-in), emitidas
///            por el rol minter (tesoreria) via mintReward.
///         Caracteristicas de seguridad: suministro maximo fijo (MAX_SUPPLY), emision solo
///         por rol minter, pausa de transferencias (circuit breaker), burn/burnFrom,
///         y aprobaciones gasless con EIP-2612 (permit).
///         Invertir en tokens es de alto riesgo. DYOR. Nada de aca es consejo financiero.
contract ReynaToken {
    // ------------------------------------------------------------------
    // Metadatos ERC-20 / BEP-20
    // ------------------------------------------------------------------
    string public constant name = "Reyna Ad Token";
    string public constant symbol = "REYNA";
    uint8 public constant decimals = 18;

    /// @notice Suministro maximo fijo: 1.000 millones de REYNA (con 18 decimales).
    uint256 public constant MAX_SUPPLY = 1_000_000_000 * 10 ** 18;

    uint256 public totalSupply;

    mapping(address => uint256) public balanceOf;
    mapping(address => mapping(address => uint256)) public allowance;

    // ------------------------------------------------------------------
    // Roles y control
    // ------------------------------------------------------------------
    address public owner;
    mapping(address => bool) public minters; // tesoreria / SmartMaster autorizados a emitir

    /// @notice Circuit breaker: cuando esta en true, se bloquean transferencias y aprobaciones.
    bool public paused;

    // ------------------------------------------------------------------
    // EIP-2612 (permit gasless)
    // ------------------------------------------------------------------
    bytes32 public constant PERMIT_TYPEHASH =
        keccak256("Permit(address owner,address spender,uint256 value,uint256 nonce,uint256 deadline)");
    bytes32 public immutable DOMAIN_SEPARATOR;
    mapping(address => uint256) public nonces;

    // ------------------------------------------------------------------
    // Eventos
    // ------------------------------------------------------------------
    event Transfer(address indexed from, address indexed to, uint256 value);
    event Approval(address indexed owner, address indexed spender, uint256 value);
    event OwnershipTransferred(address indexed previousOwner, address indexed newOwner);
    event MinterSet(address indexed account, bool allowed);
    event Minted(address indexed to, uint256 amount, string purpose);
    event Burned(address indexed from, uint256 amount);
    event Paused(address indexed by);
    event Unpaused(address indexed by);

    // ------------------------------------------------------------------
    // Errores
    // ------------------------------------------------------------------
    error OwnerZero();
    error NotOwner();
    error NotMinter();
    error ZeroAddress();
    error InsufficientBalance();
    error InsufficientAllowance();
    error CapExceeded();
    error IsPaused();
    error BadSignature();
    error PermitExpired();

    modifier onlyOwner() {
        if (msg.sender != owner) revert NotOwner();
        _;
    }

    modifier onlyMinter() {
        if (!minters[msg.sender]) revert NotMinter();
        _;
    }

    modifier whenNotPaused() {
        if (paused) revert IsPaused();
        _;
    }

    constructor(uint256 initialSupply, address[] memory initialMinters) {
        if (initialSupply > MAX_SUPPLY) revert CapExceeded();
        owner = msg.sender;
        emit OwnershipTransferred(address(0), msg.sender);
        DOMAIN_SEPARATOR = keccak256(
            abi.encode(
                keccak256("EIP712Domain(string name,string version,uint256 chainId,address verifyingContract)"),
                keccak256(bytes(name)),
                keccak256("1"),
                block.chainid,
                address(this)
            )
        );
        for (uint256 i = 0; i < initialMinters.length; i++) {
            minters[initialMinters[i]] = true;
            emit MinterSet(initialMinters[i], true);
        }
        _mint(msg.sender, initialSupply, "emision inicial");
    }

    // ------------------------------------------------------------------
    // ERC-20 basico (compatible con IERC20 de SmartMaster.sol)
    // ------------------------------------------------------------------
    function transfer(address to, uint256 amount) external whenNotPaused returns (bool) {
        _transfer(msg.sender, to, amount);
        return true;
    }

    function approve(address spender, uint256 amount) external whenNotPaused returns (bool) {
        if (spender == address(0)) revert ZeroAddress();
        allowance[msg.sender][spender] = amount;
        emit Approval(msg.sender, spender, amount);
        return true;
    }

    function transferFrom(address from, address to, uint256 amount) external whenNotPaused returns (bool) {
        uint256 allowed = allowance[from][msg.sender];
        if (allowed < amount) revert InsufficientAllowance();
        if (allowed != type(uint256).max) {
            allowance[from][msg.sender] = allowed - amount;
        }
        _transfer(from, to, amount);
        return true;
    }

    // ------------------------------------------------------------------
    // EIP-2612: approve gasless con firma
    // ------------------------------------------------------------------
    function permit(
        address permitOwner,
        address spender,
        uint256 value,
        uint256 deadline,
        uint8 v,
        bytes32 r,
        bytes32 s
    ) external whenNotPaused {
        if (block.timestamp > deadline) revert PermitExpired();
        uint256 nonce = nonces[permitOwner]++;
        bytes32 digest = keccak256(
            abi.encodePacked(
                "\x19\x01",
                DOMAIN_SEPARATOR,
                keccak256(abi.encode(PERMIT_TYPEHASH, permitOwner, spender, value, nonce, deadline))
            )
        );
        address recovered = ecrecover(digest, v, r, s);
        if (recovered == address(0) || recovered != permitOwner) revert BadSignature();
        allowance[permitOwner][spender] = value;
        emit Approval(permitOwner, spender, value);
    }

    // ------------------------------------------------------------------
    // Emision / quema
    // ------------------------------------------------------------------
    /// @notice Emite tokens a `to`. Solo rol minter (tesoreria). Respeta MAX_SUPPLY.
    function mint(address to, uint256 amount) external onlyMinter {
        _mint(to, amount, "mint tesoreria");
    }

    /// @notice Emision con motivo trazable (recompensas por anuncios opt-in, cashback, etc.).
    function mintReward(address to, uint256 amount, string calldata purpose) external onlyMinter {
        _mint(to, amount, purpose);
    }

    function burn(uint256 amount) external {
        _burn(msg.sender, amount);
    }

    /// @notice Quema tokens de otra cuenta usando allowance (buyback-burn desde tesoreria).
    function burnFrom(address account, uint256 amount) external {
        uint256 allowed = allowance[account][msg.sender];
        if (allowed < amount) revert InsufficientAllowance();
        if (allowed != type(uint256).max) {
            allowance[account][msg.sender] = allowed - amount;
        }
        _burn(account, amount);
    }

    // ------------------------------------------------------------------
    // Admin
    // ------------------------------------------------------------------
    function setMinter(address account, bool allowed) external onlyOwner {
        minters[account] = allowed;
        emit MinterSet(account, allowed);
    }

    function pause() external onlyOwner {
        paused = true;
        emit Paused(msg.sender);
    }

    function unpause() external onlyOwner {
        paused = false;
        emit Unpaused(msg.sender);
    }

    function transferOwnership(address newOwner) external onlyOwner {
        if (newOwner == address(0)) revert OwnerZero();
        emit OwnershipTransferred(owner, newOwner);
        owner = newOwner;
    }

    // ------------------------------------------------------------------
    // Internas
    // ------------------------------------------------------------------
    function _transfer(address from, address to, uint256 amount) internal {
        if (to == address(0)) revert ZeroAddress();
        if (balanceOf[from] < amount) revert InsufficientBalance();
        balanceOf[from] -= amount;
        balanceOf[to] += amount;
        emit Transfer(from, to, amount);
    }

    function _mint(address to, uint256 amount, string memory purpose) internal {
        if (to == address(0)) revert ZeroAddress();
        if (totalSupply + amount > MAX_SUPPLY) revert CapExceeded();
        totalSupply += amount;
        balanceOf[to] += amount;
        emit Transfer(address(0), to, amount);
        emit Minted(to, amount, purpose);
    }

    function _burn(address from, uint256 amount) internal {
        if (balanceOf[from] < amount) revert InsufficientBalance();
        balanceOf[from] -= amount;
        totalSupply -= amount;
        emit Transfer(from, address(0), amount);
        emit Burned(from, amount);
    }
}

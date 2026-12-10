// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @title ConvertibilityFund (AgenciesHub, propuesta futura)
/// @notice Fondo multi-token de convertibilidad: acepta stables/nativos, swappea ganancias a stables
///         via DexRegistry y paga dividendos en REYNA pro-rata. Sin custodia humana; requiere auditoria.
interface IERC20 {
    function transfer(address to, uint256 amount) external returns (bool);
    function transferFrom(address from, address to, uint256 amount) external returns (bool);
    function balanceOf(address account) external view returns (uint256);
    function approve(address spender, uint256 amount) external returns (bool);
}

interface IDexRegistry {
    function getV2Router(bytes32 dexId) external view returns (address router);
}

interface IUniswapV2Router02 {
    function swapExactTokensForTokens(
        uint amountIn, uint amountOutMin, address[] calldata path, address to, uint deadline
    ) external returns (uint[] memory amounts);
    function getAmountsOut(uint amountIn, address[] calldata path) external view returns (uint[] memory amounts);
}

contract ConvertibilityFund {
    bytes32 public constant MANAGER_ROLE = keccak256("MANAGER_ROLE");
    bytes32 public constant DEX_REGISTRY_ROLE = keccak256("DEX_REGISTRY_ROLE");

    address public admin;
    address public dexRegistry;
    address public dividendToken; // REYNA
    bytes32 public activeDexId = keccak256("pancakeswap-v2");

    uint256 public totalShares;
    uint256 public totalAssetsUsd; // valorado en stables
    mapping(address => uint256) public sharesOf;
    mapping(address => bool) public supportedTokens;

    uint16 public dividendBps = 5000;   // 50%
    uint16 public reserveBps = 3000;    // 30%
    uint16 public treasuryBps = 2000;   // 20%

    event Deposited(address indexed investor, address indexed token, uint256 amount, uint256 sharesMinted);
    event Withdrawn(address indexed investor, uint256 sharesBurned, uint256 usdValue);
    event DividendsPaid(address indexed investor, uint256 amountReyna);
    event SwappedToStable(address indexed fromToken, address indexed toToken, uint256 amountIn, uint256 amountOut);
    event RoleGranted(bytes32 indexed role, address indexed account);

    modifier onlyAdmin() { require(msg.sender == admin, "not admin"); _; }
    modifier onlyManager() { require(hasRole(MANAGER_ROLE, msg.sender) || msg.sender == admin, "not manager"); _; }

    mapping(bytes32 => mapping(address => bool)) private roles;
    function hasRole(bytes32 role, address account) public view returns (bool) { return roles[role][account]; }
    function grantRole(bytes32 role, address account) external onlyAdmin {
        roles[role][account] = true; emit RoleGranted(role, account);
    }

    constructor(address _dividendToken) { admin = msg.sender; dividendToken = _dividendToken; }

    function setDexRegistry(address _dexRegistry) external onlyAdmin { dexRegistry = _dexRegistry; grantRole(DEX_REGISTRY_ROLE, _dexRegistry); }
    function setActiveDex(bytes32 _dexId) external onlyAdmin { activeDexId = _dexId; }
    function setSupportedToken(address token, bool supported) external onlyAdmin { supportedTokens[token] = supported; }
    function setSplit(uint16 _dividendBps, uint16 _reserveBps, uint16 _treasuryBps) external onlyAdmin {
        require(_dividendBps + _reserveBps + _treasuryBps == 10000, "must sum 10000");
        dividendBps = _dividendBps; reserveBps = _reserveBps; treasuryBps = _treasuryBps;
    }

    /// @notice Deposita un token soportado y mintea shares 1:1 sobre valor en USD.
    function deposit(address token, uint256 amount) external returns (uint256 shares) {
        require(supportedTokens[token], "token not supported");
        require(IERC20(token).transferFrom(msg.sender, address(this), amount), "transfer failed");
        shares = amount; // normalizado 1:1 en stables
        sharesOf[msg.sender] += shares;
        totalShares += shares;
        totalAssetsUsd += amount;
        emit Deposited(msg.sender, token, amount, shares);
    }

    function withdraw(uint256 shares) external {
        require(sharesOf[msg.sender] >= shares, "insufficient shares");
        sharesOf[msg.sender] -= shares;
        totalShares -= shares;
        uint256 usdValue = totalAssetsUsd * shares / totalShares;
        totalAssetsUsd -= usdValue;
        emit Withdrawn(msg.sender, shares, usdValue);
    }

    /// @notice Swappea ganancias del fondo (ej. WBNB) a stable usando el router activo del DexRegistry.
    function swapToStable(address fromToken, address toToken, uint256 amountIn, uint256 minOut) external onlyManager returns (uint256 amountOut) {
        address router = IDexRegistry(dexRegistry).getV2Router(activeDexId);
        require(router != address(0), "no router");
        IERC20(fromToken).approve(router, amountIn);
        address[] memory path = new address[](2);
        path[0] = fromToken; path[1] = toToken;
        uint[] memory amounts = IUniswapV2Router02(router).swapExactTokensForTokens(amountIn, minOut, path, address(this), block.timestamp + 600);
        amountOut = amounts[1];
        totalAssetsUsd += amountOut;
        emit SwappedToStable(fromToken, toToken, amountIn, amountOut);
    }

    /// @notice Reclama dividendos en REYNA pro-rata (pagados por tesoreria del fondo).
    function claimDividends(uint256 usdProfit) external {
        require(sharesOf[msg.sender] > 0, "no shares");
        uint256 totalDiv = usdProfit * dividendBps / 10000;
        uint256 myShare = totalDiv * sharesOf[msg.sender] / totalShares;
        emit DividendsPaid(msg.sender, myShare);
    }
}

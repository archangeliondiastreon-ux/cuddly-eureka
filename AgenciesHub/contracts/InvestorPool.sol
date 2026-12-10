// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

interface IERC20 {
    function transfer(address to, uint256 amount) external returns (bool);
    function transferFrom(address from, address to, uint256 amount) external returns (bool);
    function balanceOf(address account) external view returns (uint256);
    function approve(address spender, uint256 amount) external returns (bool);
    function mint(address to, uint256 amount) external;
}

/// @title InvestorPool + token AIT (Agencias Investor Token) - propuesta futura AgenciesHub.
/// @notice Emite AIT 1:1 por cada unidad depositada en el ConvertibilityFund; dividends en REYNA.
contract InvestorPool {
    address public admin;
    address public fund; // ConvertibilityFund
    address public aitToken;

    mapping(address => uint256) public depositedOf;
    uint256 public totalDeposited;

    event AitMinted(address indexed investor, uint256 amount);
    event AitBurned(address indexed investor, uint256 amount);

    modifier onlyAdmin() { require(msg.sender == admin, "not admin"); _; }
    modifier onlyFund() { require(msg.sender == fund, "not fund"); _; }

    constructor(address _aitToken) { admin = msg.sender; aitToken = _aitToken; }

    function setFund(address _fund) external onlyAdmin { fund = _fund; }

    /// @notice Llamado por el fondo al depositar: mintea AIT 1:1 al inversionista.
    function onDeposit(address investor, uint256 amount) external onlyFund {
        depositedOf[investor] += amount;
        totalDeposited += amount;
        IERC20(aitToken).mint(investor, amount);
        emit AitMinted(investor, amount);
    }

    /// @notice Al retirar, quema AIT 1:1.
    function onWithdraw(address investor, uint256 amount) external onlyFund {
        require(depositedOf[investor] >= amount, "insufficient");
        depositedOf[investor] -= amount;
        totalDeposited -= amount;
        emit AitBurned(investor, amount);
    }
}

/// @notice Token AIT simple (mint/burn solo por InvestorPool).
contract AgenciesInvestorToken {
    string public constant name = "Agencias Investor Token";
    string public constant symbol = "AIT";
    uint8 public constant decimals = 18;
    address public minter;
    mapping(address => uint256) public balanceOf;
    uint256 public totalSupply;

    event Transfer(address indexed from, address indexed to, uint256 value);

    constructor() { minter = msg.sender; }
    function setMinter(address _minter) external { require(msg.sender == minter, "not minter"); minter = _minter; }
    function mint(address to, uint256 amount) external { require(msg.sender == minter, "not minter"); totalSupply += amount; balanceOf[to] += amount; emit Transfer(address(0), to, amount); }
    function burn(address from, uint256 amount) external { require(msg.sender == minter, "not minter"); require(balanceOf[from] >= amount, "insufficient"); balanceOf[from] -= amount; totalSupply -= amount; emit Transfer(from, address(0), amount); }
    function transfer(address to, uint256 amount) external returns (bool) { require(balanceOf[msg.sender] >= amount, "insufficient"); balanceOf[msg.sender] -= amount; balanceOf[to] += amount; emit Transfer(msg.sender, to, amount); return true; }
}

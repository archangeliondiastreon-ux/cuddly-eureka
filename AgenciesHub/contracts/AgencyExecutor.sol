// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

interface IERC20 {
    function transfer(address to, uint256 amount) external returns (bool);
    function transferFrom(address from, address to, uint256 amount) external returns (bool);
    function balanceOf(address account) external view returns (uint256);
    function approve(address spender, uint256 amount) external returns (bool);
}

interface ISmartMaster {
    function startArbMultiDexPancakeV3(
        address tokenA, address tokenB, uint256 amountIn, uint256 minProfitBps, uint256 deadline
    ) external;
}

/// @title AgencyExecutor (AgenciesHub, propuesta futura)
/// @notice Contrato de las agencias ejecutivas: ejecuta ordenes de arbitraje via SmartMaster
///         y paga un fee en REYNA al tesoro. Rol EXECUTOR_ROLE en SmartMaster.
contract AgencyExecutor {
    address public admin;
    address public smartMaster;
    address public feeToken; // REYNA
    address public feeTreasury;
    uint16 public feeBps = 100; // 1% del monto de la orden

    struct Order {
        address agency;
        bytes32 strategy;
        address tokenA;
        address tokenB;
        uint256 amountIn;
        uint256 minProfitBps;
        uint256 deadline;
        bool executed;
    }
    mapping(bytes32 => Order) public orders;
    uint256 public orderCount;

    event OrderPlaced(bytes32 indexed orderId, address indexed agency, bytes32 strategy, uint256 amountIn);
    event OrderExecuted(bytes32 indexed orderId, uint256 feePaid);
    event FeePaid(address indexed agency, uint256 amount);

    modifier onlyAdmin() { require(msg.sender == admin, "not admin"); _; }

    constructor(address _smartMaster, address _feeToken, address _feeTreasury) {
        admin = msg.sender; smartMaster = _smartMaster; feeToken = _feeToken; feeTreasury = _feeTreasury;
    }

    function setSmartMaster(address _sm) external onlyAdmin { smartMaster = _sm; }
    function setFee(uint16 _feeBps, address _treasury) external onlyAdmin { feeBps = _feeBps; feeTreasury = _treasury; }

    /// @notice La agencia deposita una orden; el executor (EXECUTOR_ROLE) la ejecuta.
    function placeOrder(bytes32 strategy, address tokenA, address tokenB, uint256 amountIn, uint256 minProfitBps, uint256 deadline) external returns (bytes32 orderId) {
        orderId = keccak256(abi.encodePacked(msg.sender, block.timestamp, orderCount++));
        orders[orderId] = Order(msg.sender, strategy, tokenA, tokenB, amountIn, minProfitBps, deadline, false);
        emit OrderPlaced(orderId, msg.sender, strategy, amountIn);
    }

    /// @notice Ejecuta la orden via SmartMaster y paga el fee en REYNA al tesoro.
    function executeOrder(bytes32 orderId) external {
        Order storage o = orders[orderId];
        require(!o.executed, "already executed");
        require(block.timestamp <= o.deadline, "expired");
        o.executed = true;
        ISmartMaster(smartMaster).startArbMultiDexPancakeV3(o.tokenA, o.tokenB, o.amountIn, o.minProfitBps, o.deadline);
        uint256 fee = o.amountIn * feeBps / 10000;
        if (fee > 0) {
            require(IERC20(feeToken).transferFrom(o.agency, feeTreasury, fee), "fee transfer failed");
            emit FeePaid(o.agency, fee);
        }
        emit OrderExecuted(orderId, fee);
    }
}

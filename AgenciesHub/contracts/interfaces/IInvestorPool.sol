// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @notice Interfaz del InvestorPool / token AIT para la app y otros contratos.
interface IInvestorPool {
    function onDeposit(address investor, uint256 amount) external;
    function onWithdraw(address investor, uint256 amount) external;
    function depositedOf(address investor) external view returns (uint256);
    function totalDeposited() external view returns (uint256);
    function aitToken() external view returns (address);
    function setFund(address fund) external;
}

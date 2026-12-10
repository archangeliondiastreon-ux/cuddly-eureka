// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @notice Interfaz externa del ConvertibilityFund para integraciones (app, otros contratos).
interface IConvertibilityFund {
    function deposit(address token, uint256 amount) external returns (uint256 shares);
    function withdraw(uint256 shares) external;
    function swapToStable(address fromToken, address toToken, uint256 amountIn, uint256 minOut) external returns (uint256 amountOut);
    function claimDividends(uint256 usdProfit) external;
    function sharesOf(address investor) external view returns (uint256);
    function totalShares() external view returns (uint256);
    function totalAssetsUsd() external view returns (uint256);
    function dividendBps() external view returns (uint16);
    function reserveBps() external view returns (uint16);
    function treasuryBps() external view returns (uint16);
    function supportedTokens(address token) external view returns (bool);
    function grantRole(bytes32 role, address account) external;
}

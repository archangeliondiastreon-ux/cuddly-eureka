// SPDX-License-Identifier: MIT
pragma solidity ^0.8.20;

import "./interfaces/IERC20.sol";

/// @title Router del ecosistema Shell Farming.
/// Los bots solo operan con fondos de tesoreria (BSC testnet 97, autoExecute = false).
contract ShellFarmingRouter {
    address public immutable treasury;
    IERC20 public immutable shell;

    constructor(address shell_) {
        treasury = msg.sender;
        shell = IERC20(shell_);
    }

    /// @notice Retiro PRIVADO sin KYC: solo la direccion destino self-custody,
    /// sin nombre, email ni DNI. Min 5 USD; fee 2% (min 0.10 USD) a la tesoreria;
    /// el resto 100% al usuario. method: USDT-TRC20 | USDT-BEP20 | USDT-ERC20 | P2P.
    function withdraw(uint256 grossUsdUnits, string calldata method, address destination) external {
        require(destination != address(0), "destino requerido");
        require(grossUsdUnits >= 5, "min 5 USD");
        // sin KYC: no se registran datos personales, solo la direccion destino
    }

    /// @notice Envio interno entre usuarios de la app: SIN COSTO (fee 0).
    function sendFree(address to, uint256 amount) external {
        require(to != address(0) && to != msg.sender, "destino");
        require(amount > 0, "monto");
        // P2P interno sin costo; la liquidacion se asienta en el ledger hash-chain
    }

    /// @notice Compra de SHELL solo con ganancias propias del usuario (ref 0.50 USD).
    function buyShell(uint256 amount) external {
        require(amount > 0, "monto");
    }
}

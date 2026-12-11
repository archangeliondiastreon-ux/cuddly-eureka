// SPDX-License-Identifier: MIT
pragma solidity ^0.8.20;

import "./interfaces/IERC20.sol";

/// @title SHELL - token del ecosistema, supply fijo 1,000,000 (ERC20).
/// Referencia 0.50 USD. Se compra solo con ganancias propias dentro de la app.
contract ShellToken is IERC20 {
    string public constant name = "Shell";
    string public constant symbol = "SHELL";
    uint8 public constant decimals = 18;
    uint256 public constant TOTAL_SUPPLY = 1_000_000 * 10 ** 18;

    mapping(address => uint256) private _balances;
    mapping(address => mapping(address => uint256)) private _allowances;
    uint256 private _totalSupply;

    constructor() {
        _totalSupply = TOTAL_SUPPLY;
        _balances[msg.sender] = TOTAL_SUPPLY; // la tesoreria
        emit Transfer(address(0), msg.sender, TOTAL_SUPPLY);
    }

    function totalSupply() external view override returns (uint256) { return _totalSupply; }
    function balanceOf(address a) external view override returns (uint256) { return _balances[a]; }
    function transfer(address to, uint256 v) external override returns (bool) { _move(msg.sender, to, v); return true; }
    function allowance(address o, address s) external view override returns (uint256) { return _allowances[o][s]; }
    function approve(address s, uint256 v) external override returns (bool) {
        _allowances[msg.sender][s] = v;
        emit Approval(msg.sender, s, v);
        return true;
    }
    function transferFrom(address f, address t, uint256 v) external override returns (bool) {
        require(_allowances[f][msg.sender] >= v, "allowance");
        _allowances[f][msg.sender] -= v;
        _move(f, t, v);
        return true;
    }
    function _move(address f, address t, uint256 v) internal {
        require(_balances[f] >= v, "saldo");
        _balances[f] -= v;
        _balances[t] += v;
        emit Transfer(f, t, v);
    }
}

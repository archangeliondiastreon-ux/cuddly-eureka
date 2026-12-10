// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @title ReynaToken (REYNA) - token BEP-20 de publicidad/utilidad de DeFi Arb App
/// @notice NO es una inversion: no promete retorno, ni revalorizacion, ni dividendos.
///         Utilidad prevista (todo on-chain y verificable):
///         1) Parte de los ingresos por publicidad de la app se destina a la tesoreria
///            del token (recompra+quema o fondos del proyecto).
///         2) Pagos entre usuarios (incl. envios de grandes sumas) usando el contrato
///            P2PEscrow, nunca Custodia de fondos por la app.
///         3) Recompensas por ver anuncios rewarded de forma voluntaria (opt-in).
///         Invertir en tokens es de alto riesgo. DYOR. Nada de aca es consejo financiero.
contract ReynaToken {
    string public constant name = "Reyna Ad Token";
    string public constant symbol = "REYNA";
    uint8 public constant decimals = 18;

    uint256 public totalSupply;
    address public owner;

    mapping(address => uint256) public balanceOf;
    mapping(address => mapping(address => uint256)) public allowance;

    event Transfer(address indexed from, address indexed to, uint256 value);
    event Approval(address indexed owner, address indexed spender, uint256 value);
    event OwnershipTransferred(address indexed previousOwner, address indexed newOwner);

    modifier onlyOwner() {
        require(msg.sender == owner, "solo owner");
        _;
    }

    constructor(uint256 initialSupply) {
        owner = msg.sender;
        _mint(msg.sender, initialSupply);
    }

    function transfer(address to, uint256 amount) external returns (bool) {
        _transfer(msg.sender, to, amount);
        return true;
    }

    function approve(address spender, uint256 amount) external returns (bool) {
        allowance[msg.sender][spender] = amount;
        emit Approval(msg.sender, spender, amount);
        return true;
    }

    function transferFrom(address from, address to, uint256 amount) external returns (bool) {
        uint256 allowed = allowance[from][msg.sender];
        require(allowed >= amount, "allowance insuficiente");
        if (allowed != type(uint256).max) {
            allowance[from][msg.sender] = allowed - amount;
        }
        _transfer(from, to, amount);
        return true;
    }

    /// @notice Emite nuevos tokens solo al owner (tesoreria). Emision inicial en el constructor.
    function mint(address to, uint256 amount) external onlyOwner {
        _mint(to, amount);
    }

    function burn(uint256 amount) external {
        _burn(msg.sender, amount);
    }

    function transferOwnership(address newOwner) external onlyOwner {
        require(newOwner != address(0), "owner cero");
        emit OwnershipTransferred(owner, newOwner);
        owner = newOwner;
    }

    function _transfer(address from, address to, uint256 amount) internal {
        require(to != address(0), "destino cero");
        require(balanceOf[from] >= amount, "saldo insuficiente");
        balanceOf[from] -= amount;
        balanceOf[to] += amount;
        emit Transfer(from, to, amount);
    }

    function _mint(address to, uint256 amount) internal {
        totalSupply += amount;
        balanceOf[to] += amount;
        emit Transfer(address(0), to, amount);
    }

    function _burn(address from, uint256 amount) internal {
        require(balanceOf[from] >= amount, "saldo insuficiente");
        balanceOf[from] -= amount;
        totalSupply -= amount;
        emit Transfer(from, address(0), amount);
    }
}

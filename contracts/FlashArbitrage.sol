// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @title FlashArbitrage - Arbitraje atomico en PancakeSwap (BNB Smart Chain)
/// @notice Pide un flash loan de un pool V3, ejecuta swaps en pools V2,
///         devuelve el prestamo + fee y se queda con la ganancia.
///         Toda la operacion ocurre en UNA sola transaccion: si no se puede
///         devolver el prestamo, la transaccion entera revierte.

interface IERC20 {
    function transfer(address to, uint256 amount) external returns (bool);
    function approve(address spender, uint256 amount) external returns (bool);
    function balanceOf(address account) external view returns (uint256);
    function decimals() external view returns (uint8);
}

interface IPancakeV3Pool {
    function flash(address recipient, uint256 amount0, uint256 amount1, bytes calldata data) external;
    function token0() external view returns (address);
    function token1() external view returns (address);
    function fee() external view returns (uint24);
}

interface IPancakeV2Pair {
    function token0() external view returns (address);
    function token1() external view returns (address);
    function getReserves() external view returns (uint112 reserve0, uint112 reserve1, uint32 blockTimestampLast);
    function swap(uint256 amount0Out, uint256 amount1Out, address to, bytes calldata data) external;
}

/// @notice El contrato debe implementar el callback del flash loan de PancakeSwap V3
interface IPancakeV3FlashCallback {
    function pancakeV3FlashCallback(uint256 fee0, uint256 fee1, bytes calldata data) external;
}

contract FlashArbitrage is IPancakeV3FlashCallback {
    address public immutable owner;
    address public immutable v3Pool;      // pool V3 de donde se toma el flash loan
    address public immutable pairA;       // pool V2 donde el token prestado esta CARO (vende A -> B)
    address public immutable pairB;       // pool V2 donde el token prestado esta BARATO (compra A con B)
    address public immutable tokenA;      // token que se presta y se devuelve
    address public immutable tokenB;

    struct ArbParams {
        uint256 amountIn;    // cantidad de tokenA a pedir prestada
        uint256 minProfit;   // ganancia minima aceptable en tokenA (revert si no se cumple)
    }

    error OnlyOwner();
    error OnlyPool();
    error NotProfitable(uint256 expected, uint256 required);

    modifier onlyOwner() {
        if (msg.sender != owner) revert OnlyOwner();
        _;
    }

    constructor(address _v3Pool, address _pairA, address _pairB) {
        owner = msg.sender;
        v3Pool = _v3Pool;
        pairA = _pairA;
        pairB = _pairB;
        tokenA = IPancakeV3Pool(_v3Pool).token0();
        tokenB = IPancakeV3Pool(_v3Pool).token1();
    }

    /// @notice Punto de entrada: inicia el flash loan. Solo el owner.
    function startArbitrage(ArbParams calldata params) external onlyOwner {
        // amount0 = tokenA, amount1 = 0 (asumimos tokenA == token0 del pool V3)
        uint256 amount0 = tokenA == IPancakeV3Pool(v3Pool).token0() ? params.amountIn : 0;
        uint256 amount1 = tokenA == IPancakeV3Pool(v3Pool).token0() ? 0 : params.amountIn;
        IPancakeV3Pool(v3Pool).flash(address(this), amount0, amount1, abi.encode(params));
    }

    /// @notice Callback ejecutado por el pool V3 despues de prestarnos los tokens
    function pancakeV3FlashCallback(uint256 fee0, uint256 fee1, bytes calldata data) external override {
        if (msg.sender != v3Pool) revert OnlyPool(); // seguridad critica

        ArbParams memory params = abi.decode(data, (ArbParams));
        uint256 amountOwed = params.amountIn + fee0 + fee1;

        // 1) Leer reservas de los dos pools V2
        (uint112 rA0, uint112 rB0,) = IPancakeV2Pair(pairA).getReserves();
        (uint112 rA1, uint112 rB1,) = IPancakeV2Pair(pairB).getReserves();

        // 2) Swap 1: vender tokenA por tokenB en pairA (donde A esta caro)
        uint256 amountB = _getAmountOut(params.amountIn, rA0, rB0);
        IERC20(tokenA).transfer(pairA, params.amountIn);
        IPancakeV2Pair(pairA).swap(0, amountB, address(this), "");

        // 3) Swap 2: comprar tokenA con tokenB en pairB (donde A esta barato)
        uint256 amountAOut = _getAmountOut(amountB, rB1, rA1);
        IERC20(tokenB).transfer(pairB, amountB);
        IPancakeV2Pair(pairB).swap(amountAOut, 0, address(this), "");

        // 4) Devolver el prestamo + fee al pool V3
        if (amountAOut < amountOwed + params.minProfit) {
            revert NotProfitable(amountAOut, amountOwed + params.minProfit);
        }
        IERC20(tokenA).transfer(v3Pool, amountOwed);

        // 5) La ganancia restante se envia directo al owner
        uint256 profit = IERC20(tokenA).balanceOf(address(this));
        if (profit > 0) {
            IERC20(tokenA).transfer(owner, profit);
        }
    }

    /// @notice Retirar cualquier token acumulado (por seguridad / emergencias)
    function withdraw(address token) external onlyOwner {
        uint256 bal = IERC20(token).balanceOf(address(this));
        if (bal > 0) IERC20(token).transfer(owner, bal);
    }

    /// @notice Retirar BNB nativo acumulado
    function withdrawBNB() external onlyOwner {
        uint256 bal = address(this).balance;
        if (bal > 0) payable(owner).transfer(bal);
    }

    receive() external payable {}

    /// @dev formula standard x*y=k con fee del 0.3%
    function _getAmountOut(uint256 amountIn, uint256 reserveIn, uint256 reserveOut)
        internal
        pure
        returns (uint256)
    {
        uint256 amountInWithFee = amountIn * 997;
        uint256 numerator = amountInWithFee * reserveOut;
        uint256 denominator = reserveIn * 1000 + amountInWithFee;
        return numerator / denominator;
    }
}

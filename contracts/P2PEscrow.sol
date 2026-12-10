// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

interface IERC20 {
    function transfer(address to, uint256 amount) external returns (bool);
    function transferFrom(address from, address to, uint256 amount) external returns (bool);
}

/// @title P2PEscrow - escrow on-chain para trading P2P de cripto
/// @notice El fiat queda SIEMPRE off-chain (transferencia bancaria, billetera, etc.);
///         la app NUNCA custodia fondos. Flujo:
///         1) Vendedor crea el escrow y deposita el token (createAndFund, una sola tx).
///         2) Comprador lo acepta (accept) antes de pagar.
///         3) Comprador paga el fiat por fuera y confirma (confirmFiatPaid): el contrato
///            libera los tokens al comprador.
///         4) Si nadie aceptó, el vendedor cancela y recupera su depósito (cancel).
///         5) Ante disputa, solo el arbitrador (owner) resuelve (resolve).
///         Cada paso emite un evento: el track record queda verificable on-chain.
contract P2PEscrow {
    enum Status { Open, Funded, Released, Cancelled, Disputed }

    struct Escrow {
        address seller;
        address buyer;
        address token;
        uint256 amount;
        uint256 fiatPrice;   // precio acordado en la moneda fiat, en sus unidades minimas
        string fiatCurrency; // ej. "ARS", "USD"
        Status status;
        uint256 createdAt;
    }

    address public owner; // arbitrador
    uint256 public nextId = 1;
    mapping(uint256 => Escrow) public escrows;

    event Created(uint256 indexed id, address indexed seller, address token, uint256 amount, uint256 fiatPrice, string fiatCurrency);
    event Funded(uint256 indexed id, address indexed seller);
    event Accepted(uint256 indexed id, address indexed buyer);
    event Released(uint256 indexed id, address indexed to);
    event Cancelled(uint256 indexed id);
    event Disputed(uint256 indexed id);
    event Resolved(uint256 indexed id, bool toBuyer);

    modifier onlyOwner() {
        require(msg.sender == owner, "solo arbitrador");
        _;
    }

    constructor() {
        owner = msg.sender;
    }

    /// @notice Crea y financia el escrow en una sola transaccion (requiere approve previo del token).
    function createAndFund(
        address token,
        uint256 amount,
        uint256 fiatPrice,
        string calldata fiatCurrency
    ) external returns (uint256 id) {
        require(amount > 0, "monto cero");
        id = nextId++;
        require(IERC20(token).transferFrom(msg.sender, address(this), amount), "deposito fallo");
        escrows[id] = Escrow({
            seller: msg.sender,
            buyer: address(0),
            token: token,
            amount: amount,
            fiatPrice: fiatPrice,
            fiatCurrency: fiatCurrency,
            status: Status.Funded,
            createdAt: block.timestamp
        });
        emit Created(id, msg.sender, token, amount, fiatPrice, fiatCurrency);
        emit Funded(id, msg.sender);
    }

    /// @notice El comprador reclama el escrow antes de pagar el fiat.
    function accept(uint256 id) external {
        Escrow storage e = escrows[id];
        require(e.status == Status.Funded, "estado invalido");
        require(e.buyer == address(0), "ya aceptado");
        e.buyer = msg.sender;
        emit Accepted(id, msg.sender);
    }

    /// @notice El comprador confirma que pago el fiat por fuera: libera los tokens.
    function confirmFiatPaid(uint256 id) external {
        Escrow storage e = escrows[id];
        require(e.status == Status.Funded, "estado invalido");
        require(msg.sender == e.buyer, "solo comprador");
        e.status = Status.Released;
        require(IERC20(e.token).transfer(e.buyer, e.amount), "liberacion fallo");
        emit Released(id, e.buyer);
    }

    /// @notice El vendedor cancela y recupera su deposito si nadie acepto.
    function cancel(uint256 id) external {
        Escrow storage e = escrows[id];
        require(e.status == Status.Funded, "estado invalido");
        require(msg.sender == e.seller, "solo vendedor");
        require(e.buyer == address(0), "ya fue aceptado");
        e.status = Status.Cancelled;
        require(IERC20(e.token).transfer(e.seller, e.amount), "reembolso fallo");
        emit Cancelled(id);
    }

    /// @notice Vendedor o comprador abre una disputa.
    function dispute(uint256 id) external {
        Escrow storage e = escrows[id];
        require(e.status == Status.Funded, "estado invalido");
        require(msg.sender == e.seller || msg.sender == e.buyer, "solo parte");
        e.status = Status.Disputed;
        emit Disputed(id);
    }

    /// @notice Solo el arbitrador resuelve la disputa.
    function resolve(uint256 id, bool toBuyer) external onlyOwner {
        Escrow storage e = escrows[id];
        require(e.status == Status.Disputed, "sin disputa");
        e.status = Status.Released;
        address to = toBuyer ? e.buyer : e.seller;
        require(IERC20(e.token).transfer(to, e.amount), "transfer fallo");
        emit Resolved(id, toBuyer);
        emit Released(id, to);
    }
}

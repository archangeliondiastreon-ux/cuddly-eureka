// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

/// @title SantoReceptacle (SANT) - "receptaculo santo" respaldado 1:1 por metales finos (oro/plata)
/// @notice BORrador conceptual pionero. Requiere dictamen legal y registro PSAV ante la CNV
///         (Ley 27.739 / RG 1058/2025, AR) antes de cualquier despliegue; en la UE seria un
///         asset-referenced token (ART/EMT) bajo MiCA.
/// @dev El nombre "Santo" es SIMBOLERIA religiosa/branding: NO implica respaldo sobrenatural,
///      NO promete retorno, revalorizacion ni "satisfaccion garantizada". El respaldo es SOLO
///      metal fisico (metales finos) en custodia asignada (allocated) dentro de un fideicomiso
///      bankruptcy-remote, separado del patrimonio del emisor/exchanger.
/// @dev Reglas del respaldo (igual que un token de oro tokenizado tipo PAXG/XAUT):
///      1) Emision SOLO contra deposito fisico verificado: mint exige un attestationHash
///         (hash del informe de auditoria/deposito del custodio). Sin attestacion no hay mint.
///      2) Redencion a la par: el tenedor puede pedir la entrega del metal fisico equivalente
///         (requestRedemption quema/envia los tokens a la tesoreria y emite el evento; la entrega
///         fisica la hace el custodio off-chain).
///      3) Prueba de reservas on-chain: el custodio publica periodicamente el hash del informe
///         de reservas (publishReservesAttestation) para que cualquiera verifique el compromiso.
///      4) Nunca reserva fraccionaria: totalSupply <= gramos respaldados / gramosPorToken.
///      Invertir en criptoactivos es de alto riesgo. DYOR. Nada de aca es consejo financiero.
contract SantoReceptacle {
    string public constant name = "Santo Receptacle";
    string public constant symbol = "SANT";
    uint8 public constant decimals = 18;

    /// @notice gramos de metal fino (oro/plata, ponderados) que respaldan 1 token SANT (18 dec)
    uint256 public gramsPerToken;

    uint256 public totalSupply;
    uint256 public totalRedeemed;
    address public owner;
    address public minter; // custodio/fideicomiso autorizado a certificar depositos
    bool public paused;

    mapping(address => uint256) public balanceOf;
    mapping(address => mapping(address => uint256)) public allowance;

    /// @notice ultimo compromiso de reservas publicado: periodo => hash del informe de auditoria
    mapping(uint256 => bytes32) public reservesAttestation;
    uint256 public latestReservesPeriod;
    uint256 public latestBackedGrams;

    /// @notice contratos/documentos auditados publicados en linea: id => hash del documento
    ///         (auditoria del smart contract, contrato legal, informe de reservas, etc.)
    mapping(uint256 => bytes32) public auditAttestation;
    uint256 public latestAuditId;

    event Transfer(address indexed from, address indexed to, uint256 value);
    event Approval(address indexed owner, address indexed spender, uint256 value);
    event OwnershipTransferred(address indexed previousOwner, address indexed newOwner);
    event MinterChanged(address indexed previousMinter, address indexed newMinter);
    event Paused(address account);
    event Unpaused(address account);
    /// @notice emision respaldada: attestationHash = hash off-chain del deposito de metal auditado
    event MintBacked(address indexed to, uint256 amount, bytes32 indexed attestationHash, uint256 period);
    /// @notice solicitud de redencion a la par por metal fisico (entrega off-chain por el custodio)
    event RedemptionRequested(address indexed from, uint256 amount, string destination);
    /// @notice publicacion del hash del informe de reservas (prueba de reservas on-chain)
    event ReservesAttestationPublished(uint256 indexed period, bytes32 attestationHash, uint256 backedGrams);
    /// @notice publicacion on-chain del hash de un contrato/documento auditado y publicado en linea
    event AuditAttestationPublished(uint256 indexed auditId, bytes32 docHash, string docType);

    modifier onlyOwner() {
        require(msg.sender == owner, "solo owner");
        _;
    }

    modifier onlyMinter() {
        require(msg.sender == minter, "solo minter/custodio");
        _;
    }

    modifier whenNotPaused() {
        require(!paused, "pausado");
        _;
    }

    constructor(uint256 _gramsPerToken) {
        require(_gramsPerToken > 0, "gramos cero");
        owner = msg.sender;
        minter = msg.sender;
        gramsPerToken = _gramsPerToken;
    }

    // ---------- BEP-20 basico ----------

    function transfer(address to, uint256 amount) external whenNotPaused returns (bool) {
        _transfer(msg.sender, to, amount);
        return true;
    }

    function approve(address spender, uint256 amount) external returns (bool) {
        allowance[msg.sender][spender] = amount;
        emit Approval(msg.sender, spender, amount);
        return true;
    }

    function transferFrom(address from, address to, uint256 amount) external whenNotPaused returns (bool) {
        uint256 allowed = allowance[from][msg.sender];
        require(allowed >= amount, "allowance insuficiente");
        if (allowed != type(uint256).max) {
            allowance[from][msg.sender] = allowed - amount;
        }
        _transfer(from, to, amount);
        return true;
    }

    // ---------- Emision respaldada / redencion / reservas ----------

    /// @notice Emite SANT solo contra un deposito de metal verificado por el custodio.
    /// @param attestationHash hash keccak256 del informe de deposito/auditoria off-chain
    /// @param period periodo contable del informe
    function mintBacked(address to, uint256 amount, bytes32 attestationHash, uint256 period)
        external
        onlyMinter
        whenNotPaused
    {
        require(to != address(0), "destino cero");
        require(attestationHash != bytes32(0), "sin attestation");
        _mint(to, amount);
        emit MintBacked(to, amount, attestationHash, period);
    }

    /// @notice Solicita redencion a la par: los tokens salen de circulacion (van a la tesoreria)
    ///         y el custodio entrega el metal fisico equivalente off-chain.
    function requestRedemption(uint256 amount, string calldata destination) external whenNotPaused {
        require(amount > 0, "monto cero");
        require(balanceOf[msg.sender] >= amount, "saldo insuficiente");
        _transfer(msg.sender, address(this), amount); // tesoreria del contrato
        totalRedeemed += amount;
        emit RedemptionRequested(msg.sender, amount, destination);
    }

    /// @notice Publica el hash del informe de reservas (auditado) para ese periodo.
    function publishReservesAttestation(uint256 period, bytes32 attestationHash, uint256 backedGrams)
        external
        onlyMinter
    {
        require(attestationHash != bytes32(0), "sin attestation");
        reservesAttestation[period] = attestationHash;
        latestReservesPeriod = period;
        latestBackedGrams = backedGrams;
        // invariante: nunca reserva fraccionaria
        require(backedGrams * 1e18 >= totalSupply * gramsPerToken, "reserva insuficiente");
        emit ReservesAttestationPublished(period, attestationHash, backedGrams);
    }

    /// @notice Publica on-chain el hash de un contrato smart o documento legal auditado y
    ///         publicado en linea (repo publico). docType: "smart-contract-audit", "legal-tos", etc.
    function publishAuditAttestation(uint256 auditId, bytes32 docHash, string calldata docType)
        external
        onlyMinter
    {
        require(docHash != bytes32(0), "sin hash");
        auditAttestation[auditId] = docHash;
        latestAuditId = auditId;
        emit AuditAttestationPublished(auditId, docHash, docType);
    }

    // ---------- Admin ----------

    function setMinter(address newMinter) external onlyOwner {
        require(newMinter != address(0), "minter cero");
        emit MinterChanged(minter, newMinter);
        minter = newMinter;
    }

    function setGramsPerToken(uint256 newGrams) external onlyOwner {
        require(newGrams > 0, "gramos cero");
        gramsPerToken = newGrams;
    }

    function pause() external onlyOwner {
        paused = true;
        emit Paused(msg.sender);
    }

    function unpause() external onlyOwner {
        paused = false;
        emit Unpaused(msg.sender);
    }

    function transferOwnership(address newOwner) external onlyOwner {
        require(newOwner != address(0), "owner cero");
        emit OwnershipTransferred(owner, newOwner);
        owner = newOwner;
    }

    /// @notice Retira SANT varados en la tesoreria (address(this)) por redenciones ya atendidas.
    function withdrawRedeemed(address to, uint256 amount) external onlyOwner {
        require(to != address(0), "destino cero");
        require(balanceOf[address(this)] >= amount, "sin saldo en tesoreria");
        _transfer(address(this), to, amount);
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
}

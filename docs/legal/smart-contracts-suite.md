# Suit ejecutiva del set de contratos smart (4 estilos)

Documento de presentación del set de contratos de DeFi Arb App / Santuario en **cuatro estilos distintos**, para cuatro audiencias distintas. Mismo contenido, cuatro registros: ejecutivo, legal, técnico y llano.

**Alcance**: `contracts/FlashArbitrage.sol`, `contracts/P2PEscrow.sol`, `contracts/ReynaToken.sol`, `contracts/SantoReceptacle.sol`.

**Disclaimer común a los cuatro estilos**: son borradores pioneros; **ningún contrato promete retornos**; antes de ofrecer cualquier token al público en Argentina hay que registrarse como PSAV ante la CNV (Ley 27.739 / RG 1058/2025) y obtener dictamen legal; en la UE el análisis es bajo MiCA (ART/EMT). Toda auditoría externa se publica con hash on-chain vía `publishAuditAttestation`. Empezar siempre en BSC testnet (chainId 97) y verificar el contrato desplegado en el explorador antes de enviar fondos.

---

## Estilo A: Vista ejecutiva (dirección, inversores, prensa)

| Contrato | Qué resuelve | Valor de negocio | Riesgo principal | Estado |
|---|---|---|---|---|
| `FlashArbitrage.sol` | Ejecuta arbitraje entre dos pools V2 de PancakeSwap con flash loan de un pool V3, en UNA transacción atómica | Monetiza diferencias de precio sin capital propio (solo gas) | Bug de contrato = pérdida de fondos; por eso testnet + auditoría | Borrador, testnet |
| `P2PEscrow.sol` | Escrow on-chain para compraventa P2P de tokens: el vendedor deposita, el comprador acepta, el fiat se paga off-chain y el vendedor confirma | Da confianza a operaciones P2P (el token queda bloqueado hasta el pago) | Disputas de "ya pagué"; se mitiga con estados y árbitro (`resolve`) | Borrador, testnet |
| `ReynaToken.sol` | Token BEP-20 REYNA, modelo EMT fiat 1:1 (ver `docs/reynas-concept.md`); **rechaza reserva fraccionaria** | Medio de pago estable dentro del ecosistema | Regulación (PSAV) y liquidez del respaldo fiat | Concepto + borrador |
| `SantoReceptacle.sol` | Token BEP-20 SANT respaldado 1:1 en metales finos en fideicomiso *bankruptcy-remote*; emisión solo con attestation, redención a la par, prueba de reservas on-chain | Activo respaldado por metal físico verificable, no por promesas | Fraude de reservas; se mitiga con el invariante anti-fraccionario y attestations públicas | Borrador, requiere PSAV + dictamen |

**Mensaje clave para dirección**: los contratos son herramientas, no productos de inversión. Lo que se garantiza son **procesos** (atomicidad, escrow, reservas auditables, pausa de emergencia), nunca resultados económicos.

---

## Estilo B: Vista legal (estilo contrato marco)

Cada contrato se encuadra así (las cláusulas legales de verdad viven en `docs/legal/terms-of-service.md`; el código es la ejecución automática de parte de ellas):

1. **Objeto**: `FlashArbitrage` ejecuta arbitraje atómico; `P2PEscrow` custodia tokens hasta confirmar el pago fiat; `ReynaToken` y `SantoReceptacle` son emisiones de tokens respaldados (fiat 1:1 y metales 1:1 respectivamente).
2. **Partes**: el desplegador (`owner`) y los usuarios interactuantes. `owner` en `P2PEscrow` es además árbitro (`resolve`); en `SantoReceptacle` hay `owner` + `minter` (custodio).
3. **Garantías**: ninguna contractural promete rendimiento. `SantoReceptacle` incorpora la **invariante anti-reserva-fraccionaria** (`backedGrams * 1e18 >= totalSupply * gramsPerToken`) como garantía técnica del respaldo 1:1; el respaldo patrimonial real (garantía registrada a 1 año, cuotas pagas) es capa legal aparte (ver Estandarte del Meta-Dominio Dimensional).
4. **Ejecución**: ante fraude comprobado la vía es judicial (estafa, art. 172 CP); la plataforma y los contratos nunca confiscan bienes por sí mismos. El `pause` de `SantoReceptacle` es un freno de emergencia, no una confiscación.
5. **Resolución de disputas**: `P2PEscrow` incluye estados `Disputed` y resolución por el árbitro (`resolve(id, toBuyer)`); off-chain, arbitraje según TOS.
6. **Ley aplicable y jurisdicción**: Argentina (Ley 24.240 consumidor, Ley 25.326 datos personales, art. 172 CP, PSAV CNV Ley 27.739 / RG 1058/2025); UE: MiCA ART/EMT. Los contratos se despliegan en BSC (chainId 56), pero la ley aplicable es la del domicilio de las partes y de la plataforma.
7. **Auditoría**: cada informe de auditoría (smart y legal) se publica con hash on-chain (`publishAuditAttestation`) y en el repo, verificable en línea.

---

## Estilo C: Vista técnica

- **`FlashArbitrage.sol`**: `startArbitrage(ArbParams)` solo `owner`; callback `pancakeV3FlashCallback` verifica que el llamante es el pool V3, ejecuta los swaps en pairA/pairB y devuelve préstamo + fee; si no alcanza, revierte toda la tx (atomicidad). `withdraw`/`withdrawBNB` solo `owner`. Riesgos: reentrancia (mitigada: checks-effects-interactions, sin llamadas externas antes de actualizar estado), oráculos de precio (usa precios spot de los pools, TWAP solo como referencia en el escáner off-chain), claves del owner (multisig recomendado).
- **`P2PEscrow.sol`**: estados `Created → Funded → Accepted → Released / Cancelled / Disputed → Resolved`. `createAndFund` hace `transferFrom` del token al contrato (el vendedor deposita primero). `confirmFiatPaid` (vendedor) + `release` (a comprador) o `cancel` (devuelve al vendedor); `dispute` + `resolve` solo árbitro. El fiat nunca entra al contrato. Eventos completos para trazabilidad on-chain.
- **`ReynaToken.sol`**: BEP-20 mínimo (transfer/approve/transferFrom/mint solo owner/burn), sin mécanismes de reserva fraccionaria (ver `docs/reynas-concept.md`: EMT fiat 1:1, sin interés prometido).
- **`SantoReceptacle.sol`**: BEP-20 con `gramsPerToken`; `mintBacked` solo `minter` y exige `attestationHash != 0`; `requestRedemption` mueve los tokens a la tesorería del contrato y emite evento (canje a la par off-chain por metal); `publishReservesAttestation` solo `owner` con el invariante anti-fraccionario; `publishAuditAttestation(auditId, docHash, docType)` deja públicos los informes de auditoría; `pause/unpause` como circuit breaker; roles `owner`/`minter` con `setMinter`/`transferOwnership` (multisig recomendado antes de mainnet).
- **Despliegue**: BSC testnet (97) primero, verificación del bytecode en BscScan, auditoría externa, recién entonces mainnet (56). Ver `docs/legal/audit-checklist-uniswap-pancakeswap.md` y `docs/legal/audit-checklist-santo-receptacle.md`.

---

## Estilo D: Vista llana (usuario final)

- **FlashArbitrage**: "El bot ejecuta la operación de arbitraje completa en una sola transacción; si no sale bien, no se ejecuta nada y no se pierde el dinero (solo se paga el gas si la tx falla)."
- **P2PEscrow**: "Cuando comprás P2P, tus tokens quedan bloqueados en el contrato hasta que el vendedor confirme que recibió el pago; si hay quilombo, un árbitro decide. El dinero fiat nunca pasa por el contrato."
- **REYNA**: "Token de pago del ecosistema respaldado 1:1 en fiat; no es una inversión, no promete ganancias."
- **SANT**: "Token respaldado 1:1 en oro/plata físicos guardados en un fideicomiso. Podés pedir la redención a la par (te entregan el metal vía el custodio). La prueba de reservas es pública y verificable on-chain. No promete retornos."
- **Qué NO hace ninguno**: no garantiza ganancias, no custodia tu clave (eso es tuyo), y la plataforma nunca se queda con tus bienes: cualquier ejecución es solo por vía judicial.

---

## Matriz de riesgos (común a los cuatro estilos)

| Riesgo | Dónde | Mitigación |
|---|---|---|
| Bug/exploit de contrato | los 4 | testnet primero, auditoría externa con hash on-chain, bug bounty, `pause` donde existe |
| Clave del owner comprometida | los 4 | multisig (Gnosis Safe) antes de mainnet, sin claves en texto plano |
| Fraude de reservas (emisión sin respaldo) | SANT / REYNA | invariante anti-fraccionario on-chain + attestations públicas + auditoría del custodio |
| Disputa P2P "ya pagué / no pagué" | P2PEscrow | estados explícitos, árbitro, trazabilidad on-chain, reputación pública |
| Regulación (PSAV/UIF, MiCA) | REYNA / SANT | registro PSAV CNV + dictamen legal antes de ofrecer al público; UE: ART/EMT |
| Error humano (dirección equivocada) | los 4 | la app advierte y pide confirmación; on-chain no hay vuelta atrás: verificar en el explorador |

## Gobernanza

- Roles separados (`owner` vs `minter`/árbitro), eventos en cada cambio de estado, `pause` como freno de emergencia, y toda auditoría publicable on-chain con `publishAuditAttestation`. Cambios de contrato = nuevo despliegue + nuevo hash publicado, nunca upgrade opaco.

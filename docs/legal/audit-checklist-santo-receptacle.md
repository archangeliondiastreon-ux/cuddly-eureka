# Checklist de auditoría: `contracts/SantoReceptacle.sol` (SANT)

Auditoría estilo RWA (real-world asset) para un token respaldado 1:1 en metales finos, igual que se audita PAXG/XAUT ([PAXG vs XAUT, Coinpaprika](https://coinpaprika.com/education/paxg-vs-xaut-how-tokenized-gold-tokens-work), [tokenized gold, Legal Bison](https://legalbison.com/blog/tokenized-gold/)). El contrato es BEP-20 escrito a mano (sin OpenZeppelin), así que cada chequeo es manual.

**Regla de oro**: SANT nunca promete retornos; solo declara un respaldo. La emisión sin respaldo verificado es fraude y reserva fraccionaria (patrón UST), así que el checklist prioriza el invariante anti-fraccionario.

## 1. Compilación y dependencias

- [ ] Versión de Solidity fijada (pragma exacta, ej. `^0.8.24`) y misma versión en Hardhat/Foundry que en despliegue.
- [ ] Sin dependencias externas (el contrato es autocontenido: verificar que no haya imports riesgosos).
- [ ] Compilar con optimizador activado y verificar el bytecode en el explorador (BscScan) tras desplegar.

## 2. Emisión respaldada (`mintBacked`)

- [ ] Solo el `minter` (custodio) puede llamar `mintBacked`; `owner` no puede mintear directo salvo que sea minter.
- [ ] `attestationHash != bytes32(0)`: no se emite nada sin una attestation firmada del custodio (hash del informe de metales depositados).
- [ ] Evento `MintBacked(to, amount, attestationHash, period)` emitido con el hash publicable off-chain.
- [ ] Test: `mintBacked` revierte sin attestation, con `to == address(0)` y desde una cuenta que no es minter.
- [ ] El `attestationHash` corresponde a un documento público (informe de bóveda/custodio) cuyo hash anyone puede recalcular.

## 3. Invariante anti-reserva-fraccionaria (`publishReservesAttestation`)

- [ ] `require(backedGrams * 1e18 >= totalSupply * gramsPerToken)`: la reserva declarada debe cubrir todo el supply, siempre.
- [ ] Solo `owner` publica attestations de reservas; evento `ReservesAttestationPublished(period, attestationHash, backedGrams)`.
- [ ] Frecuencia mínima de publicación definida (ej. mensual) y documentada; período (`period`) trazable.
- [ ] Test: con supply emitido, publicar una attestation con `backedGrams` menor al necesario revierte.
- [ ] El documento de reservas (informe del custodio de metales) es público y su hash verificable on-chain contra el evento.

## 4. Redención (`requestRedemption` + `withdrawRedeemed`)

- [ ] `requestRedemption` transfiere los tokens a la tesorería del contrato (no los quema sin respaldo) y emite `RedemptionRequested(from, amount, destination)`.
- [ ] El canje físico/off-chain se liquida fuera del contrato y lo retira `owner` con `withdrawRedeemed` (solo owner, evento asociado si lo hay).
- [ ] No se promete liquidez ni tipo de cambio; la redención es contra entrega de metal por el custodio, documentado.
- [ ] Test: redimir más del saldo revierte; redimir 0 revierte; `withdrawRedeemed` solo owner.

## 5. Auditoría en línea de contratos (`publishAuditAttestation`)

- [ ] Cualquier informe de auditoría externa (smart contract y legal) se publica on-chain con `publishAuditAttestation(auditId, docHash, docType)`.
- [ ] `auditId` único e incremental; mapping público permite consultar `auditId => (docHash, docType, publisher, timestamp)`.
- [ ] El `docHash` corresponde al PDF público del informe en el repo (`docs/legal/`), verificable por cualquiera (igual que la §13 del concepto Santuario).
- [ ] Test: `docHash == bytes32(0)` revierte; solo owner publica; auditId duplicado revierte.

## 6. Roles y access control

- [ ] `owner` y `minter` son direcciones distintas y documentadas; idealmente multisig (Gnosis Safe) para `owner` antes de mainnet.
- [ ] `setMinter`, `setGramsPerToken`, `transferOwnership`, `pause`, `unpause`, `withdrawRedeemed` son solo `owner` y emiten eventos.
- [ ] `setGramsPerToken` no puede usarse para licuar el respaldo: si sube `gramsPerToken`, el invariante de reservas debe seguir cumpliéndose (verificar que la próxima attestation lo valide).
- [ ] Test: cada función privilégiada revierte desde cuentas no autorizadas.

## 7. Pausa (circuit breaker)

- [ ] `pause()` bloquea `transfer`, `transferFrom` y `requestRedemption` (`whenNotPaused`); `unpause()` los restaura.
- [ ] Política documentada: durante la pausa la redención queda en cola (no se pierde), y `publishReservesAttestation` debería seguir publicándose para no opacar el respaldo.
- [ ] Eventos `Paused`/`Unpaused` con `account`.

## 8. Seguridad general del BEP-20

- [ ] `transfer`/`transferFrom` con chequeos de saldo y allowance; `approve` no tiene race condition grave (documentar el patrón estándar o usar increase/decrease si se reescribe).
- [ ] Sin llamadas externas en funciones de estado salvo las ya previstas; chequeos-effects-interactions respetados (el estado se actualiza antes de cualquier interacción externa).
- [ ] Sin división antes de multiplicación que redondee a favor del usuario en `publishReservesAttestation` (verificar orden `backedGrams * 1e18 >= totalSupply * gramsPerToken`).
- [ ] Sin funciones que devuelvan valores no inicializados; `totalSupply`, `gramsPerToken`, `paused` inicializados en constructor.

## 9. Pruebas

- [ ] Unit tests de cada require de cada función (happy path y cada reversión).
- [ ] Tests del invariante: para cualquier secuencia de mints, la attestation de reservas siempre cubre el supply.
- [ ] Fuzz test sobre `mintBacked` + `publishReservesAttestation` (ninguna secuencia rompe el invariante).
- [ ] Despliegue y verificación en BSC testnet (chainId 97) antes de mainnet; verificar el contrato en BscScan.

## 10. Auditoría externa y publicación

- [ ] Al menos una firma especializada en smart contracts y RWA revisa el contrato; informe público en `docs/legal/` y su hash publicado vía `publishAuditAttestation`.
- [ ] Bug bounty público antes de mainnet.
- [ ] Hallazgos críticos cerrados y re-auditados; el informe final referencia el commit exacto auditado.

## 11. Marco legal (obligatorio antes de ofrecer SANT al público)

- [ ] En Argentina: registro como PSAV ante la CNV (Ley 27.739, RG 1058/2025) y análisis UIF; dictamen legal previo ([CNV PSAV](https://www.argentina.gob.ar/noticias/regulacion-de-los-proveedores-de-servicios-de-activos-virtuales-psav), [RG 1058/2025, Boletín Oficial](https://www.boletinoficial.gov.ar/detalleAviso/primera/322539/20250314)).
- [ ] En la UE: análisis bajo MiCA (ART o EMT según el diseño); ver merkblatt de BaFin sobre EMT ([BaFin EMT](https://www.bafin.de/SharedDocs/Veroeffentlichungen/DE/Merkblatt/mb_250103_zulassung_art_emt.html)).
- [ ] El fideicomiso de metales es bankruptcy-remote (ver `docs/santuario-concept.md` §11): los metales no son patrimonio del emisor ni de la plataforma.
- [ ] Los documentos legales (TOS, política de redención, informe de reservas) son públicos y sus hashes auditables on-chain.
- [ ] Nada de lenguaje de "retornos garantizados": el token es un receptáculo respaldado, no una inversión.

## 12. Monitoreo post-despliegue

- [ ] Alertas sobre eventos grandes (`MintBacked`, `RedemptionRequested`, `Paused`) vía BscScan o nodo propio.
- [ ] Procedimiento de pausa de emergencia documentado y probado en testnet.
- [ ] Revisión periódica del invariante de reservas contra attestations públicas.

## Rechazos explícitos (red lines)

- [ ] No emitir sin attestation de respaldo verificado.
- [ ] No permitir que `totalSupply * gramsPerToken` supere los gramos declarados en la última attestation.
- [ ] No prometer rendimientos, ni recompra garantizada a precio de mercado, ni "seguridad total": solo procesos (attestations, auditoría, fideicomiso).

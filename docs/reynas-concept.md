# Reynas — concepto desglosado (COMING SOON, prototipo conceptual)

> ⚠️ Documento conceptual educativo. **No es asesoramiento legal ni financiero**, no es una oferta de valores y no habilita a emitir nada. Cualquier token referenciado a fiat requiere **asesoramiento legal y licencias previas** antes de existir. Nada de esto garantiza valor. DYOR.

## 1. La idea que planteás

Un "billete DeFi" llamado **Reynas**: un token on-chain referenciado a pesos argentinos (ARS, "reales") que sirva para pagar entre usuarios y comercios usando los contratos de la app (escrow P2P), financiado en parte con los fees de publicidad que pagan startups y proyectos serios.

## 2. Lo que NO puede ser (y por qué) — parte descartada del diseño

Estas tres ideas del planteo original se descartan porque son el patrón de los esquemas que colapsan y son ilícitas en la mayoría de las jurisdicciones:

1. **"Dinero impreso de las pools"** (emitir respaldado por la liquidez de las pools): la liquidez de una pool es un activo volátil, no un pasivo a la par. Cuando el mercado cae, el "respaldo" se evapora y el token pierde la paridad (depeg). El caso paradigmático es UST/Terra: sin reservas reales, un bank run llevó el token a cero en días de mayo de 2022 ([Anatomy of a run: The Terra Luna crash](https://www.sciencedirect.com/science/article/pii/S0304405X26001303), [UST Death Spiral deep dive](https://digital-ai-finance.github.io/Cryptoeconomics-Blockchain/lectures/ust_deep_dive/ust_algorithmic_stablecoin.pdf)).
2. **"Impresión valuada en el patrimonio del exchanger"**: el patrimonio contable no es dinero disponible para redimir. Usarlo como respaldo es una reserva fraccionaria disfrazada: alcanza con una corrida de retiros para que el emisor no pueda pagar.
3. **"Retirar sin usar las reservas de la gente"**: eso es banca de reserva fraccionaria sin licencia bancaria. Es ilegal sin autorización y es exactamente el mecanismo de las corridas bancarias.

Por eso MiCA (UE, Reglamento 2023/1114) directamente **prohíbe los algostables sin respaldo y exige reservas líquidas ≥ 100%**, y en EE.UU. proyectos como Lummis-Gillibrand exigen respaldo 1:1 ([BaFin: requisitos ART/EMT bajo MiCA](https://www.bafin.de/SharedDocs/Veroeffentlichungen/DE/Merkblatt/mb_250103_zulassung_art_emt.html)).

## 3. La versión legítima (la innovación real): token fiat-referenciado 1:1 con reservas verificables

El "primer billete DeFi" sí es posible si se hace como un **e-money token (EMT) bien diseñado**:

1. **Reservas 1:1 en fiat real**, depositadas en un **fideicomiso (trust) "bankruptcy-remote"**, jurídicamente separado del patrimonio del exchanger. El exchanger nunca puede usar esas reservas para otra cosa.
2. **Emisión solo contra depósito verificado**: el usuario ingresa pesos por transferencia bancaria; el área de compliance concilia el depósito; solo entonces el contrato emite (`mint`) los Reynas 1:1. Cada emisión queda trazada (`depositId`).
3. **Redención siempre a la par, desde las reservas**: el usuario quema (`burn`) Reynas y recibe pesos por transferencia bancaria. Nunca se redime "con otras reservas" ni con plata de otros usuarios: cada token emitido tiene su peso detrás.
4. **Prueba de Reservas (Proof of Reserves) on-chain**: publicación periódica de un árbol de Merkle con los saldos de usuarios y una **attestation mensual de un auditor externo** sobre los fondos fiat del fideicomiso. Cualquiera puede verificar que activos on-chain ≤ reservas fiat.
5. **Contratos de retiro sincustodia para P2P**: los retiros entre usuarios usan `P2PEscrow.sol` (escrow on-chain); el retiro a fiat es siempre la redención 1:1 del paso 3.
6. **Licencias y registros**: en Argentina, el exchange debe estar inscripto como **PSAV ante la CNV** (Ley 27.739, RG 1058/2025, con vigencia plena desde el 31/12/2025) ([argentina.gob.ar](https://www.argentina.gob.ar/noticias/regulacion-de-los-proveedores-de-servicios-de-activos-virtuales-psav), [RG 1058 en Boletín Oficial](https://www.boletinoficial.gov.ar/detalleAviso/primera/322539/20250314)); el BCRA mantiene la prohibición de que bancos operen con cripto (Com. A 7506) y un instrumento de pago referenciado a pesos requiere análisis específico del BCRA. En la UE, bajo MiCA sería un **E-Money Token**: autorización previa, reservas 100% líquidas, redención a la par y prohibición de pagar intereses.
7. **Gobernanza del contrato**: proxy upgradeable con **timelock + multisig**, auditoría externa obligatoria antes de mainnet, límites de emisión por usuario/día en la etapa piloto.

## 4. Esquema técnico del prototipo (conceptual, no desplegar)

- `ReynasToken` (BEP-20, como `contracts/ReynaToken.sol`) con `minter` autorizado y `redeem()` que quema y emite evento para la conciliación fiat.
- `minter.mint(to, amount, depositId)` solo llamable por la wallet de conciliación de compliance, con `depositId` único conciliado off-chain.
- `redeem(amount)`: quema del usuario y evento `RedeemRequested` que el backend paga por transferencia bancaria.
- Contrato aparte `ProofOfReserves.sol`: publica raíz Merkle de saldos + hash del último reporte de reservas fiat.
- Todo esto es un **boceto**: requiere auditoría de seguridad y dictamen legal antes de cualquier despliegue.

## 5. Roadmap del concepto

1. Dictamen legal (AR: PSAV/CNV + opinión sobre BCRA; UE: EMT/MiCA) → 2. Constitución del fideicomiso y cuentas dedicadas → 3. Contratos + auditoría externa → 4. Proof of Reserves on-chain + attestation mensual → 5. Registro/licencia → 6. Piloto en BSC testnet con límites de emisión → 7. Lanzamiento gradual con monitoreo de liquidez.

## 6. Riesgos a mostrar siempre al usuario

- Riesgo de depeg y de liquidez; riesgo regulatorio (cambios de norma); riesgo de contraparte del fideicomiso; comisiones y límites de retiro; impuestos (Bienes Personales/Ganancias en AR según corresponda).
- Nunca prometer que el token "mantiene valor" o que "está respaldado por el exchange": el respaldo son las reservas fiat del fideicomiso, verificables on-chain.

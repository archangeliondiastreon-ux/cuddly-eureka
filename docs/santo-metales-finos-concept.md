# Receptáculo Santo respaldado en metales finos — concepto y legalidad

**Idea:** un token (borrador pionero `contracts/SantoReceptacle.sol`, símbolo SANT) respaldado 1:1 por **metales finos (oro/plata) físicos** en custodia asignada dentro de un fideicomiso *bankruptcy-remote*, usable como medio de pago en el marketplace Santuario y en el ecosistema DeFi Arb App. Estado: **diseño conceptual + contrato borrador**. Requiere dictamen legal y registro PSAV ante la CNV antes de cualquier despliegue.

---

## 1. Por qué los países invirtieron en investigación psíquica (respuesta factual)

La pregunta "por qué países elitistas invirtieron cientos de miles de millones" tiene una respuesta documentada y más modesta en cifras: el programa Stargate de EE.UU. costó en total **unos USD 20 millones en 20 años** (1972-1995), no cientos de miles de millones ([resumen del programa](https://zipdo.co/project-stargate-statistics/); registro desclasificado en [CIA FOIA](https://www.cia.gov/readingroom/document/cia-rdp96-00791r000200180006-4)). La razón de la inversión no fue que funcionara, sino el **miedo asimétrico de la Guerra Fría**: si el adversario desarrollaba una ventaja psíquica, había que investigarlo aunque no hubiera pruebas. La revisión científica externa (AIR, 1995) concluyó que el fenómeno no quedó demostrado ([informe AIR](https://www.cia.gov/readingroom/document/cia-rdp96-00791r000200180006-4)). Lo mismo pasó con los programas soviéticos (psicotrónica del KGB/MOD), chinos (EFHB/qigong) y británicos (SPR/Koestler): ver `docs/santuario-concept.md` sección 2 con todas las fuentes.

**Lección para el producto:** el respaldo de un activo no puede ser "lo paranormal" (no verificable). El respaldo verificable es **metal físico auditado**. Por eso el receptáculo se respalda en metales finos y no en afirmaciones sobrenaturales.

## 2. Cómo se estructura un token respaldado en metales (modelo PAXG/XAUT)

Los tokens de oro tokenizados existentes (PAXG de Paxos, XAUt de Tether) funcionan así, y nuestro borrador replica esa estructura ([cómo funcionan PAXG/XAUT, CoinPaprika](https://coinpaprika.com/education/paxg-vs-xaut-how-tokenized-gold-tokens-work); [análisis legal-técnico, LegalBison](https://legalbison.com/blog/tokenized-gold/); [RWA Tracker](https://www.rwatracker.app/learn/tokenized-gold/)):

1. **Custodia asignada (allocated)**: el oro/plata está a nombre del tenedor en una bóveda auditada, separado del patrimonio del emisor.
2. **Emisión solo contra depósito verificado**: cada emisión de tokens va contra un depósito de metal certificado (en nuestro contrato, `mintBacked` exige el `attestationHash` del informe de depósito).
3. **Redención a la par**: el tenedor puede canjear el token por el metal físico equivalente (`requestRedemption`).
4. **Prueba de reservas**: informes de auditoría periódicos cuyo hash publicamos on-chain (`publishReservesAttestation`), con invariante de no reserva fraccionaria (`backedGrams * 1e18 >= totalSupply * gramsPerToken`).
5. **Congelamiento posible**: los emisores regulados pueden congelar saldos por sanciones/AML; nuestro borrador incluye `pause` como circuit breaker.

## 3. Marco legal ("legacity")

- **Argentina**: el emisor/prestador de servicios con criptoactivos debe registrarse como **PSAV ante la CNV** (Ley 27.739 / RG 1058/2025; [CNV](https://www.argentina.gob.ar/noticias/regulacion-de-los-proveedores-de-servicios-de-activos-virtuales-psav), [Boletín Oficial](https://www.boletinoficial.gov.ar/detalleAviso/primera/322539/20250314)) con prevención de lavado (UIF). Un token respaldado 1:1 por un commodity y redimible a la par se estructura como activo referenciado a un bien, pero **cada jurisdicción lo tipifica distinto: dictamen legal obligatorio**.
- **Unión Europea**: sería un *asset-referenced token* (ART, y EMT si referencia a fiat) bajo **MiCA** ([BaFin, ficha EMT art. 48](https://www.bafin.de/SharedDocs/Veroeffentlichungen/DE/Merkblatt/mb_250103_zulassung_art_emt.html)).
- **Estructura de fideicomiso bankruptcy-remote**: el metal no es patrimonio del exchanger; está en un trust separado, con auditorías trimestrales de firma independiente y prueba de reservas on-chain.
- **Nombre religioso ("Santo")**: se permite como simbología/branding (libertad de culto, art. 14 CN), **pero el contrato y toda la publicidad deben dejar explícito que el nombre no implica respaldo sobrenatural, ni retorno, ni resultados garantizados**.

## 4. Seguridad y satisfacción: qué se puede y qué no se puede garantizar

**No se puede garantizar legalmente** (sería publicidad engañosa, Ley 24.240, y en cripto directamente ilegal): resultados, ganancias, ni "satisfacción" subjetiva de cada comprador. Ningún contrato puede prometer eso.

**Lo que sí se garantiza son PROCESOS** (y eso es lo que da seguridad real):

- **Escrow en todos los pagos** del marketplace (fiat interno u on-chain vía `P2PEscrow.sol`).
- **Fondo de compensación** + **garantía patrimonial del vendedor registrada por 1 año** (hipoteca/prenda ejecutable solo por vía judicial) + fianza/seguro: ver `docs/santuario-concept.md` sección 6.
- **Redención a la par** del token SANT por metal físico verificado, con prueba de reservas on-chain y auditorías.
- **Política de devoluciones** (7 días en objetos con entrega comprobada), **resolución de disputas** con árbitro y **strikes/baneos** anti-homescammers.
- **KYC de vendedores** y verificación de matrícula en categorías de salud.

## 5. Integración con Santuario y la app

- SANT como medio de pago opcional en el marketplace (además de fiat y de REYNA vía escrow on-chain).
- En la landing (`landing/index.html`) se listan los **terrenos etéricos espirituales** disponibles (cada uno con vendedor verificado, plano dimensional declarado como metadato de creencia, precio desde, y badge coming soon), todos con escrow y disclaimer de que la atribución dimensional es creencia, no hecho verificable.
- Acceso: email verificado con número de seguridad de 9 dígitos; operaciones grandes con 2FA TOTP.

## 6. Dos capas: simbólica (plano metadimensional) vs legal (metal + fideicomiso), trust ante quiebra y auditoría en línea

- **Tangibilizar en el plano metadimensional = capa simbólica**: declarar el respaldo "en el plano metadimensional" es un metadato de creencia (sirve para representar el valor en terrenos/objetos etéricos), pero **no es ejecutable judicialmente**. Lo que respalda de verdad es la capa legal: metal físico + fideicomiso + contratos + PSAV.
- **"Declarar tu soberanía"**: en sentido legal no es una declaración metafísica; tu protección viene de la ley (Ley 24.240, contratos, PSAV CNV) y de la estructura del trust. Las teorías "sovereign citizen" no eximen de la ley y los tribunales las rechazan; no las usamos ni las recomendamos.
- **Trust ante quiebra del emisor**: fideicomiso *bankruptcy-remote* con trustee independiente; si el emisor quiebra, el metal del trust no entra en la masa concursal y los tenedores de SANT reclaman el metal físico (redención a la par). Auditoría trimestral + prueba de reservas on-chain (`publishReservesAttestation`).
- **Contratos smart y legales auditados en línea**: auditorías externas del contrato publicadas en el repo y su hash asentado on-chain con `publishAuditAttestation` (docType "smart-contract-audit", "legal-tos", etc.); los contratos legales viven versionados en `docs/legal/`. Cualquiera puede verificar online que el hash on-chain corresponde al documento público.

## 7. Riesgos

- Riesgo de mercado del metal (el token hereda la volatilidad del oro/plata: **no es estable en precio, aunque sí está 1:1 respaldado en cantidad**).
- Riesgo regulatorio (cambia por jurisdicción; PSAV/UIF en AR, MiCA en UE).
- Riesgo de custodia (mitigado con allocated storage, auditorías y prueba de reservas on-chain).
- Riesgo reputacional del nicho (mitigado con las reglas anti-estafa de Santuario).

## 8. Fuentes

- Costo real de Stargate (~USD 20M / 20 años): [ZipDo statistics](https://zipdo.co/project-stargate-statistics/), registro CIA en [FOIA](https://www.cia.gov/readingroom/document/cia-rdp96-00791r000200180006-4), informe AIR 1995.
- Tokens de oro (PAXG/XAUT): [CoinPaprika](https://coinpaprika.com/education/paxg-vs-xaut-how-tokenized-gold-tokens-work), [LegalBison](https://legalbison.com/blog/tokenized-gold/), [RWA Tracker](https://www.rwatracker.app/learn/tokenized-gold/), [Vault Capital](https://vaultcapital.com.br/en/blog/tokenized-gold-what-paxg-and-xaut-are-and-what-backs-them).
- Regulación: [CNV PSAV Ley 27.739](https://www.argentina.gob.ar/noticias/regulacion-de-los-proveedores-de-servicios-de-activos-virtuales-psav), [RG 1058/2025](https://www.boletinoficial.gov.ar/detalleAviso/primera/322539/20250314), [BaFin MiCA EMT](https://www.bafin.de/SharedDocs/Veroeffentlichungen/DE/Merkblatt/mb_250103_zulassung_art_emt.html).

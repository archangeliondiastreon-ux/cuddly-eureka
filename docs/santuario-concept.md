# Proyecto Santuario — diseño conceptual

**Un marketplace estilo Mercado Libre para servicios holísticos y "objetos etéricos", con regulaciones estrictas anti-estafa, contrato legal, habilitación comercial y garantía patrimonial del vendedor. Solo gente seria. Cero homescammers.**

Estado: **proyecto de diseño conceptual** (coming soon). Nada de esto está operativo. Requiere dictamen legal obligatorio antes de cualquier lanzamiento.

---

## 1. Propuesta y alcance

Santuario es una plataforma de compraventa (estilo Mercado Libre / Alibaba) donde:

- **Vendedores verificados** publican **servicios holísticos** (reiki, meditación guiada, tarot y astrología como práctica espiritual de entretenimiento, coaching de bienestar no clínico, ceremonias, retiros) y **objetos etéricos** (objetos espirituales, artefactos religiosos, artesanías "curadas", y "terrenos etéricos espirituales" asociados a un **plano dimensional elegido** declarado por el vendedor).
- Los pagos se cursan por **escrow** (interno en fiat y, opcionalmente, on-chain via `contracts/P2PEscrow.sol` del ecosistema DeFi Arb App), con liberación al confirmar recepción.
- Cada vendedor debe constituir, como condición para operar, una **garantía patrimonial por 1 año** (ver sección 6) que respalda a los compradores ante fraude comprobado.
- La app DeFi Arb App y su landing (`landing/index.html`) son el canal de acceso: perfil con **email verificado por número de seguridad de 9 dígitos** y, para operaciones grandes, **2FA TOTP activo**.

**Qué NO es:** no es un servicio de salud, no promete curar nada, no promete efectos paranormales, y no permite "magia negra" ni prácticas destinadas a dañar a terceros.

## 2. Referencia empírica internacional: programas de psiquismo y "magia" en las principales potencias

La investigación sobre videntes/psíquicos no fue exclusiva de EE.UU.: varias potencias top la encararon durante la Guerra Fría y después, y la "magia" también se estudió científicamente (como psicología de la atención y el engaño, no como poder sobrenatural).

### 2.1 Estados Unidos

- **SRI International (Stanford Research Institute), 1972-1991**: programa de parapsicología con contratos de CIA/DIA; de ahí salieron los primeros protocolos de "remote viewing" con Ingo Swann, Hal Puthoff y Russell Targ ([Parapsychology research at SRI](https://en.wikipedia.org/wiki/Parapsychology_research_at_SRI), [cuenta de Puthoff](https://www.newdualism.org/papers/H.Puthoff/CIA-Initiated%20Remote%20Viewing%20At%20Stanford%20Research%20Institute.htm)).
- **Proyecto Stargate (CIA/DIA, 1972-1995)**: desclasificado en 1995; más de 200 tareas operativas entre 1986 y FY1995 ([resumen operativo](https://www.cia.gov/readingroom/docs/CIA-RDP96-00791R000200300006-8.pdf)). La revisión científica externa contratada por la CIA, el informe de **American Institutes for Research (AIR), 1995**, concluyó que *"it remains unclear whether the existence of a paranormal phenomenon, remote viewing, has been demonstrated"* y que la información era *"vague and ambiguous"* ([informe AIR](https://www.cia.gov/readingroom/document/cia-rdp96-00791r000200180006-4)); el [memorando final](https://www.cia.gov/readingroom/docs/CIA-RDP96-00791R000100150004-8.pdf) recomendó terminar el programa.
- **PEAR (Princeton Engineering Anomalies Research), 1979-2007**: 28 años midiendo interacción mente-máquina (RNG) y percepción remota; los efectos eran sutiles y **nadie los replicó fuera del laboratorio** al cerrar ([Psi Encyclopedia, SPR](https://psi-encyclopedia.spr.ac.uk/articles/princeton-engineering-anomalies-research-pear/)).

### 2.2 Unión Soviética / Rusia

- Programas de **psicotrónica** financiados por el Ministerio de Defensa y el KGB: laboratorios que evaluaban personas "con habilidades psi" en toda la URSS. Un informe de la CIA de 1992 documenta que la investigación orientada a aplicaciones tenía respaldo del MOD, el KGB y altos cargos del Partido Comunista ([CIA-RDP96-00792R000500830002-0, vía archive.org](https://archive.org/details/CIA-RDP96-00792R000500830002-0)).
- Caso emblemático: **Nina (Ninel) Kulagina**, investigada académicamente por telequinesis, con acusaciones de fraude entre científicos soviéticos y contra-afirmaciones de sus defensores ([Psi Encyclopedia, SPR](https://psi-encyclopedia.spr.ac.uk/articles/ninel-kulagina/)).

### 2.3 China

- Investigación estatal sobre las llamadas **"funciones excepcionales del cuerpo humano" (EFHB)** y qigong con supuestas capacidades paranormales entre 1979 y 1989, con científicos de alto nivel involucrados (incluido el padre del programa espacial chino, **Qian Xuesen**), y un debate público pro/contra que llegó a foros políticos ([CIA: Parapsychology in the PRC 1979-1989, vía archive.org](https://archive.org/details/cia-readingroom-document-cia-rdp96-00792r000400430012-4); [perfil de Qian Xuesen, CIA vía archive.org](https://archive.org/details/CIA-RDP96-00792R000200390002-2)).

### 2.4 Reino Unido

- La **Society for Psychical Research (SPR)**, fundada en 1882, sigue investigando afirmaciones psíquicas con método experimental y publica en revistas con revisión de pares; en la Universidad de Edimburgo funcionó la **Koestler Parapsychology Unit** (cátedra Koestler), famosa por los experimentos ganzfeld ([SPR](https://psi-encyclopedia.spr.ac.uk/articles/society-psychical-research/), [KPU](https://psi-encyclopedia.spr.ac.uk/articles/koestler-parapsychology-unit/), [psi research en UK](https://psi-encyclopedia.spr.ac.uk/articles/experimental-parapsychology-uk/)).

### 2.5 La "magia" estudiada como ciencia (psicología, no sobrenatural)

- Kuhn, Olson y Raz propusieron "towards a science of magic": la magia funciona manipulando atención y expectativa, no por poderes ocultos ([Trends in Cognitive Sciences, Cell](https://www.cell.com/trends/cognitive-sciences/fulltext/S1364-6613(08)00177-0)).
- Estudios experimentales muestran cómo el **desvío de atención (misdirection)** y las señales sociales hacen que la gente no vea el mecanismo del truco ([estudio cups-and-balls, PMC](https://pmc.ncbi.nlm.nih.gov/articles/PMC4885884/); [Nature Reviews Neuroscience sobre atención y magia](https://www.nature.com/articles/nrn2473-c1)).
- Lamont y Wiseman, ambos con formación en psicología y en magia de escenario, descompusieron los trucos en sus elementos psicológicos ([Magic in Theory, Google Books](https://books.google.com/books/about/Magic_in_Theory.html?id=JbLIAwAAQBAJ)).

**Conclusión que sacamos para el diseño:** potencias top (EE.UU., URSS/Rusia, China, Reino Unido) investigaron en serio fenómenos psíquicos durante décadas, y la "magia" se estudió como psicología de la atención y el engaño. Las revisiones científicas controladas (el propio AIR de la CIA, el cierre de PEAR sin replicación externa, los metaanálisis de la SPR) **no demostraron efectos paranormales replicables**. Por eso Santuario **no vende "poderes paranormales" ni resultados sobrenaturales garantizados**: vende servicios espirituales/holísticos y objetos como bienes de creencia, artísticos o religiosos, con responsable, precio y términos declarados, y con el "plano dimensional" como metadato de creencia (ver sección 3).

## 3. Catálogo: servicios holísticos, objetos etéricos y "plano dimensional elegido"

- **Servicios holísticos** (bienestar espiritual y emocional): identidad verificada del prestador, descripción clara, duración, modalidad y precio. **Prohibido** prometer diagnóstico, cura o tratamiento de enfermedades físicas o mentales.
- **Objetos etéricos**: cada listing declara su **"plano dimensional elegido"** (p. ej. "plano astral", "etérico", "akasha") como **metadato de creencia del vendedor**, con disclaimer visible en la ficha: *"la atribución dimensional es una creencia declarada del vendedor, no un hecho verificable; no se garantizan efectos sobrenaturales"*. Así se venden "terrenos etéricos" y objetos sin magia negra ni afirmaciones engañosas.
- **Prohibido directamente:** magia negra, rituales para dañar a terceros, amarres coercitivos, promesas de salud o riqueza garantizada, sustancias ilegales, armas, contenido sexual, servicios médicos o psicológicos sin matrícula habilitante verificada, y cualquier práctica que alegue control mental sobre terceros.

## 4. Listing papers: documentación obligatoria de cada publicación

Cada listing debe adjuntar su "paper" (ficha técnica pública + documentación interna):

1. **Ficha pública**: título, categoría, descripción, precio, duración/entrega, responsable con insignia de verificado, reputación, plano dimensional declarado (si aplica) + disclaimer, términos propios del listing.
2. **Documentación interna (KYC del vendedor)**: identidad, CUIT/CUIL, domicilio, CBU, matrícula profesional verificada cuando la categoría lo exige.
3. **Garantía patrimonial constituida** (ver sección 6): tipo, bien afectado, monto, vigencia (1 año).
4. **Comprobantes de la operación**: factura electrónica, comprobante de entrega o de servicio prestado, y en la parte on-chain el tx hash verificable.
5. **Registro de auditoría**: cada cambio de la ficha queda versionado; nada se borra, se tacha con traza.

### 4.1 KYC con documento y minimización de datos: el cliente deja SOLO el DNI, el vendedor KYC completo

**Sin biometría**: no se usa huella dactilar ni reconocimiento facial. El cliente se verifica solo con su **documento (DNI argentino)**. Diseño de privacidad por defecto (detalle completo en [`docs/kyc-documento-minimizacion.md`](./kyc-documento-minimizacion.md)):

| Rol | Datos que deja | Detalle |
|-----|----------------|---------|
| **Cliente (comprador)** | **Solo el documento (DNI)**, y nada más | No selfie, no domicilio, no teléfono, no datos biométricos. La imagen del DNI se procesa on-device (OCR) y **se descarta**; en el servidor queda solo un **hash no reversible del número de documento** + estado "verificado" + fecha. Dato disociado: la plataforma no puede identificar al cliente salvo que reidentificarlo exija medidas desproporcionadas (Res. AAIP 4/2019). |
| **Vendedor** | **KYC completo** | Identidad, CUIT/CUIL, domicilio, CBU, matrícula verificada cuando la categoría lo exige, garantía real registrada por 1 año (sección 6) y listing papers (sección 4). |

Reglas duras del KYC con documento del cliente:

1. **Sin biometría**: no se captura ni almacena huella, rostro ni ningún dato biométrico (Res. AAIP 4/2019 trata la biometría como dato sensible; acá directamente no se usa).
2. **Nunca se guarda la imagen del DNI.** Se lee on-device (foto o chip NFC del DNI cuando esté disponible), se extraen los datos con OCR local y la imagen se destruye; no hay base de datos de fotos de documentos.
3. **En el servidor solo queda el hash** (no reversible) del número de documento + metadatos mínimos (tipo de documento, estado verificado, fecha de alta, versión del consentimiento). Sin ese hash no hay forma de reconstruir el DNI.
4. **Consentimiento libre, expreso e informado** (Ley 25.326 art. 5), por escrito o firma digital con traza de versión; el alta con documento es opcional para compras chicas (basta email verificado con código de 9 dígitos) y se exige solo para montos grandes o paraameritar una denuncia.
5. **Registro de la base de datos ante la AAIP** (Ley 25.326 arts. 21 y 24) y medidas de seguridad según Res. AAIP 47/2018.
6. **Conservación atada a la finalidad** y derechos del titular (acceso, rectificación, supresión, hábeas data art. 43 CN): el cliente puede pedir la baja y el hash se elimina.
7. El vendedor, al ser KYC completo, es el único actor fully identificable ante un juez; el cliente queda seudónimo salvo delito grave, que se ventila por denuncia penal con evidencia on-chain, no con datos de identidad.

## 5. Modelo de negocio (estilo Mercado Libre / Alibaba)

1. **Listing** con ficha, fotos, responsable, términos propios y reputación.
2. **Pago con escrow**: el comprador paga a la plataforma (fiat via procesador registrado; cripto solo via PSAV registrado ante CNV) o, opcionalmente, on-chain via `P2PEscrow.sol`. Los fondos quedan retenidos hasta confirmar recepción o resolver la disputa.
3. **Comisión** por venta (configurable, p. ej. 10-15%) que alimenta el **fondo de compensación** (sección 6), la tesorería REYNA y el cashback a usuarios verificados de la app (`CashbackBps`).
4. **Reputación**: reviews verificadas por compra real, score público, insignias.
5. **Disputas**: mediación humana + árbitro; resolución con reembolso parcial/total desde el escrow/fondo.
6. **Devoluciones**: política por categoría (servicios: no reembolsables salvo incumplimiento; objetos: 7 días con entrega comprobada).

## 6. Trust del cliente y garantía patrimonial del vendedor (1 año)

**Aviso legal clave:** una plataforma privada **no puede confiscar ni quedarse con bienes de nadie por su cuenta**. Lo que sí puede hacer, y lo que proponemos, es un respaldo contractual y judicial:

1. **Fondo de compensación** (alimentado por las comisiones): es el que **reembolsa de inmediato** al cliente perjudicado por un vendedor fraudulento, sin esperar juicios.
2. **Retención en escrow**: primera línea de defensa; los fondos del vendedor quedan bloqueados hasta resolver la disputa.
3. **Fianza / seguro de caución**: el vendedor contrata un seguro o deposita una fianza por un monto definido como condición para operar.
4. **Garantía real registrada por 1 año**: el vendedor, al adherir, constituye ante escribano una **hipoteca o prenda sobre un bien declarado de su patrimonio** (inmueble ante el Registro de la Propiedad, vehículo ante el registro automotor, etc.) a favor de la plataforma/fideicomiso, con tope de monto y **vigencia de 12 meses renovables**. Esa garantía **solo se ejecuta por vía judicial** cuando hay fraude comprobado (denuncia penal por estafa, art. 172 del Código Penal, más acción civil de daños); la plataforma no toca el bien por sí misma. **Condición obligatoria: el bien debe estar con TODAS LAS CUOTAS PAGAS** (100% cancelado, libre de embargos, prendas, hipotecas previas y deudas de expensas), acreditado con informe de dominio registral vigente + constancia de libre deuda + declaración jurada. Estas reglas son ley del proyecto y están solemnizadas en el [Estandarte de la Ley de Propiedad del Meta-Dominio Dimensional](./legal/estandarte-propiedad-meta-dominio-dimensional.md) (Art. 3: garantía mínima 1 año; Art. 4: todas las cuotas pagas).
5. **Acción legal**: denuncia penal y civil contra el vendedor; la garantía registrada respalda la sentencia de cobro.

**Lo que ve cada cliente (trust profile público por vendedor):** trust score, insignia KYC, tipo y estado de la garantía patrimonial (vigente/vencida, bien afectado, monto, fecha de vencimiento a 1 año), fianza/seguro, saldo del fondo de compensación, historial de disputas y reputación. Transparencia total: el comprador sabe exactamente qué respalda a cada vendedor antes de pagar.

## 7. Marco legal y habilitación comercial ("despensa y contrato legal")

- **Habilitación comercial municipal** y, si vende consumibles (hierbas, sahumos, alimentos, aceites), **despensa habilitada** (bromatología).
- **Contratos marco**: Términos de Servicio del marketplace, Contrato de compraventa con escrow, Contrato de prestación de servicios holísticos, contrato de constitución de garantía real a 1 año, DPA/privacidad (Ley 25.326, AR), Política de devoluciones y Resolución de disputas.
- **Defensa del consumidor**: Ley 24.240 (información clara, publicidad no engañosa, derecho de arrepentimiento).
- **Libertad de culto** (art. 14 Constitución Argentina) con límites: no habilita ejercicio ilegal de profesiones de la salud (leyes de ejercicio profesional de psicología/medicina; Ley 26.657 de salud mental) ni conductas delictivas.
- **Cripto como medio de pago**: solo vía PSAV registrados ante la CNV (Ley 27.739 / RG 1058/2025; [CNV PSAV](https://www.argentina.gob.ar/noticias/regulacion-de-los-proveedores-de-servicios-de-activos-virtuales-psav), [Boletín Oficial RG 1058/2025](https://www.boletinoficial.gov.ar/detalleAviso/primera/322539/20250314)) con prevención de lavado (UIF). En la UE, token fiat sería EMT bajo MiCA.
- **Tributario**: ARCA (monotributo o RI), factura electrónica por comisiones y ventas.
- **Dictamen legal obligatorio** antes de lanzar cualquier categoría.

### 7.1 Delitos vinculados al discurso (insulto, desprestigio, deslegitimación, odio): verificación honesta con fuentes

La afirmación "ofender o desprestigiar es delito en todos los países" **no es exacta en bloque**: cada país regula distinto y existen defensas (verdad, interés público, opiniones y juicios de valor). Lo verificado con fuentes:

- **España**: desde la reforma LO 1/2015 solo es delito la injuria *grave* (art. 208 CP) y la calumnia (art. 205 CP), ambos de acción privada (querella del ofendido) y agravados por publicidad; las injurias leves quedaron en la vía civil (LO 1/1982, derecho al honor). La prueba de la verdad (*exceptio veritatis*) exime en la calumnia (art. 207) ([Código Penal arts. 205-216](https://noticias.juridicas.com/base_datos/Penal/r47-lo10-1995.l2t11.html), [análisis de la reforma LO 1/2015](https://eldiariodederecho.com/injurias-y-calumnias-delitos-contra-el-honor/)).
- **Grecia**: el art. 361 del Código Penal (Ley 4619/2019, modificado por la Ley 5090/2024, vigente desde 1.5.2024) tipifica el insulto (εξύβριση) con hasta 6 meses de prisión o multa; hasta 1 año si es público u online; hasta 2 años si afecta la vida privada/familiar; la difamación calumniosa es el art. 363; se persiguen por denuncia del ofendido (έγκληση) dentro de 3 meses; la difamación ordinaria (ex art. 362) fue derogada en 2024 ([art. 361 ΠΚ](https://deep-law.io/nomothesia-poinikos-kodikas/arthro-361), [resumen de la reforma 2024](https://www.recordinglaw.com/world-laws/world-defamation-laws/greece-defamation-laws/)).
- **Unión Europea**: la Decisión Marco 2008/913/JAI obliga a todos los Estados miembros a tipificar como delito la incitación pública a la violencia u odio por motivos de raza, color, religión, origen nacional o étnico, con penas efectivas, proporcionadas y disuasivas ([EUR-Lex, Decisión Marco 2008/913/JAI](https://eur-lex.europa.eu/legal-content/EN/TXT/?uri=celex:32008F0913)).
- **CEDH (art. 10 CEDH)**: la libertad de expresión protege incluso lo que "ofende, conmociona o inquieta" ([Handyside c. Reino Unido, 1976](https://ks.echr.coe.int/documents/37821/7237693/Guide+-+Article+10+-+ENG.pdf)); solo se sanciona la incitación a la violencia u odio (art. 10.2 y art. 17 CEDH) ([ECHR, tema hate speech](https://ks.echr.coe.int/documents/d/echr-ks/hate-speech)).
- **Argentina**: delitos contra el honor (arts. 109-117 CP, de acción privada); amenazas (art. 149 CP); hostigamiento; discriminación (Ley 23.592); estafa (art. 172 CP). En particular, el art. 111 CP (Ley 26.551) impide al acusado de injuria probar la verdad de la imputación salvo en casos limitados cuando no media interés público ([Ley 26.551, texto oficial](https://www.argentina.gob.ar/normativa/nacional/ley-26551-160774/texto)).
- **Carga de la prueba en derecho comparado ("sin evidencia")**: en *common law* (EE.UU./Reino Unido) el demandante suele tener que probar la falsedad de la afirmación dañosa (p. ej. *Philadelphia Newspapers, Inc. v. Hepps*, 475 U.S. 767 (1986), para discurso de interés público contra medios), mientras que en sistemas de derecho civil el demandado carga con probar la verdad como defensa (*exceptio veritatis*) ([Legivio, defamation and burden of proof](https://legivio.com/defamation-and-the-burden-of-proof/), [Recording Law, elementos de la difamación y carga de probar la falsedad](https://www.recordinglaw.com/us-laws/defamation-laws/elements-of-defamation/), [Kutner, "Truth in the Law of Defamation", JSTOR](https://www.jstor.org/stable/pdf/48762134.pdf)). En **España**, la calumnia (art. 205 CP) exige "conocimiento de la falsedad o temerario desprecio hacia la verdad", de modo que acusar sin evidencia puede configurar por sí mismo el elemento de culpabilidad, y el art. 207 CP exime solo si el acusado prueba la verdad ([art. 205 CP comentado](https://www.recordinglaw.com/es/spain/defamation-law/slander/), [Alonso Sala, art. 205 CP](https://alonsosala.com/en/blog/slander-criminal-defamation-spain-art-205)).

**Conclusión operativa del Santuario**: no dependemos de que un insulto sea delito en cada país. La regla es más estricta y neutral: insultos, desprestigio, deslegitimación u odio hacia cualquier persona (por credo o sin credo) están prohibidos; se aplican 9 strikes, banneo, pérdida de fianza y penalidad contractual al fondo de compensación, y **denuncia penal cuando la conducta configura delito** (amenazas, incitación al odio, estafa). Decir algo falso que daña la reputación de otro puede ser civil y penalmente accionable; decir la verdad, opinar o criticar con base no lo es. En cuanto a la evidencia: la carga de la prueba varía por sistema legal (en *common law* el actor prueba la falsedad; en derecho civil el demandado suele probar la verdad), pero en ambos sistemas **afirmar hechos falsos que dañan a otro sin ninguna evidencia es accionable**, y en España directamente puede configurar el "temerario desprecio hacia la verdad" del art. 205 CP. Por eso el Santuario impone una regla propia más estricta: **toda afirmación sobre un vendedor o comprador debe fundarse en evidencia verificable** (listing papers, capturas de pantalla fechadas, transacciones on-chain, facturas, informes de dominio); el desprestigio o la deslegitimación sin evidencia es sancionable (strikes hasta 9, banneo, pérdida de fianza, penalidad contractual al fondo y **denuncia penal** cuando configura delito contra el honor, arts. 109-110 CP, o responsabilidad civil).

## 8. Monetización del marketplace y de la app (ad networks)

- **Amazon Ads (APS / TAM / UAM)**: monetización del lado publicador, solo con aprobación y revisión de content governance ([docs APS de Amazon](https://developer.amazon.com/docs/vega/0.21/amazon-publisher-services), [ficha del protocolo APS](https://advertisingprotocols.com/protocols/amazon-aps)). Ojo: varias redes restringen creativos paranormales/ocultos; los listings son contenido de usuarios, no anuncios, pero los anuncios servidos deben cumplir las políticas de cada red.
- **AdMob** (Android, self-serve, banner/intersticial/rewarded opt-in) vía `Jc.AdMob.Avalonia.Android`.
- **Redes crypto nativas**: Coinzilla, A-ADS, Bitmedia, AdsGram, Adsun ([comparativa Adsun 2026](https://adsun.io/crypto-ad-network-comparison-2026)).
- Regla de oro ([política AdMob](https://support.google.com/admob/answer/7313578)): nunca disfrazar un anuncio de captcha; el captcha con anuncio es rewarded **opt-in** y siempre etiquetado.

## 9. Integración con el ecosistema DeFi Arb App

- La landing (`landing/index.html`) incluye la sección **"🛕 Santuario (coming soon)"** con las reglas resumidas y link a este documento.
- La app muestra la feature como **coming soon** en TrackRecord (tarjeta 🛕).
- Acceso: perfil con **email verificado por número de seguridad de 9 dígitos**; operaciones grandes exigen **2FA TOTP** activo.
- Pagos grandes opcionales con el token del ecosistema via escrow on-chain (`contracts/P2PEscrow.sol`); cashback a usuarios verificados según `CashbackBps`.

## 10. Dos capas: simbólica (plano metadimensional) y legal (metal + fideicomiso + contratos)

- **Capa simbólica**: el "plano metadimensional elegido" es un metadato de creencia del vendedor/tenedor. Sirve para "tangibilizar" simbólicamente el respaldo (un terreno etérico como representación del valor, un objeto etérico como amuleto de creencia). **No es verificable ni ejecutable ante un tribunal**: ningún juez puede ordenar la entrega de algo en un "plano metadimensional". La propiedad sobre ese meta-dominio dimensional se declara en el [Estandarte de la Ley de Propiedad del Meta-Dominio Dimensional](./legal/estandarte-propiedad-meta-dominio-dimensional.md), que fija la separación de capas y las condiciones de la garantía (mínimo 1 año registrada, todas las cuotas pagas, ejecución exclusivamente judicial).
- **Capa legal**: lo que respalda y se ejecuta es el metal físico en el fideicomiso, los contratos y el registro PSAV. "Declarar tu soberanía" en sentido legal NO es una declaración metafísica: la protección del comprador/vendedor viene de la ley (defensa del consumidor Ley 24.240, contratos, PSAV CNV) y de la estructura del trust. Aclaración honesta: las teorías "sovereign citizen" que dicen que una declaración personal te exime de la ley **no tienen respaldo jurídico** y los tribunales las rechazan sistemáticamente. La soberanía real acá la dan los contratos firmados y el fideicomiso, no una frase.

## 11. Trust ante quiebra del emisor

- El metal físico está a nombre de un **fideicomiso bankruptcy-remote** (trustee independiente), NO del emisor/exchanger. Si el emisor quiebra, los activos del trust **no entran en la masa concursal**: los tenedores de SANT tienen un claim sobre el metal físico, no sobre el patrimonio general del emisor.
- Controles: auditoría trimestral por firma independiente, prueba de reservas on-chain (hash del informe publicado vía `publishReservesAttestation` en `contracts/SantoReceptacle.sol`), redención a la par siempre disponible, y prohibición de reserva fraccionaria (invariante on-chain).

## 12. Acceso: SOLO GENTE SERIA (compradores y vendedores) + aceptación obligatoria de Términos anti-scammers/anti-fakers + lugar privado del santuario

> **REGLA DE ORO DEL SANTUARIO: SOLO GENTE SERIA.** Quien publica u opera acepta expresamente los Términos y Condiciones **anti-scammers y anti-fakers** (anti estafadores y anti falsos legítimos/homescammers). Cero tolerancia: **9 strikes** = banneo definitivo + denuncia penal ante fraude; el fraude grave (estafa) se denuncia de inmediato, sin esperar strikes.

- **Vendedores**: KYC obligatorio, garantía patrimonial registrada por 1 año con todas las cuotas pagas (ver Estandarte, Art. 3 y 4), listing papers, matrícula verificada cuando la categoría lo exige, y **checkbox de aceptación de los T&C anti-scam por cada publicación** (quedada registrada con traza).
- **Compradores**: email verificado con número de seguridad de 9 dígitos para operar; **2FA TOTP obligatorio para montos grandes**; reputación mínima y aceptación expresa de los términos.
- **Conductas prohibidas (anti-scammers / anti-fakers)**: estafas; hacerse pasar por legítimo (homescammers que simulan ser terapeutas, instituciones o vendedores verificados); promesas de resultados paranormales o de salud garantizados; pagos por fuera de la plataforma; magia negra/dañina (daño a terceros, amarres coercitivos, promesas de control mental); suplantación de identidad. Sanción: strikes hasta 9, suspensión, banneo definitivo a las 9 y denuncia penal (estafa, art. 172 CP).
- **Odio y acoso (regla NEUTRAL)**: está prohibido el discurso de odio, el acoso o la discriminación contra cualquier persona por su credo **o su ausencia de credo**. La regla aplica igual a ateos y a creyentes (art. 14 CN libertad de culto, con sus límites; Ley 23.592 anti-discriminación): la plataforma **no puede imponer multas a nadie** (solo el Estado puede, por vía judicial), así que ante odio grave se hace **denuncia penal** (amenazas, art. 149 CP; hostigamiento) y se aplican los 9 strikes con banneo; además el infractor pierde la fianza y su penalidad contractual va al fondo de compensación. No se persigue a ningún grupo religioso o antirreligioso: se persigue la conducta de odio, no la creencia.
- **Lugar privado del santuario**: espacio físico y digital con acceso solo con invitación + verificación de identidad, sin acceso a practicantes de magia negra o dañina. La moderación aplica dentro del lugar privado igual que en la plataforma: 9 strikes, banneos y denuncia penal ante fraude u odio grave.

### 12.1 Ejemplos de publicaciones admitidas y cómo se tratan (capa simbólica honesta)

Se admiten listings llamativos o simbólicos siempre como **metadato de creencia del vendedor**, con listing papers, escrow y garantía registrada, y sin promesas engañosas (Ley 24.240):

- **"Dominio de lujo en la cuarta dimensión"**: se publica como terreno etérico con el plano dimensional elegido declarado (ej. "4.ª dimensión, plano de lujo"). Es **puramente simbólico**: no hay registro físico de otra dimensión ni juez que la ejecute (Art. 2 del Estandarte). Lo que respalda la operación es la capa legal: escrow, fondo de compensación y garantía real registrada a 1 año con cuotas pagas.
- **"Casa de oro puro y marfil fino"**: si el listing describe un objeto físico, los listing papers deben acreditarlo (peso y ley del oro, factura de compra, y certificado CITES si el marfil es de elefante, que solo puede ser marfil antiguo legal). Si es una "casa etérica de oro y marfil", vale como símbolo de creencia, no como objeto físico verificable. Nunca se promete que el oro, el marfil o el "plano" produzcan resultados, salud o efectos sobrenaturales: se venden servicios y objetos con responsable, precio y términos declarados.

En ambos ejemplos: el vendedor declara, el comprador ve el trust profile público antes de pagar, y lo único ejecutable en justicia es la garantía real registrada (mínimo 1 año, todas las cuotas pagas, ejecución exclusivamente judicial).

## 13. Contratos smart y legales auditados en línea

- **Smart contracts** públicos en el repo, con auditoría externa publicada y su hash asentado on-chain vía `publishAuditAttestation` (docType "smart-contract-audit") en `contracts/SantoReceptacle.sol`; idem para prueba de reservas. El set completo (`FlashArbitrage`, `P2PEscrow`, `ReynaToken`, `SantoReceptacle`) se presenta en la [Suit ejecutiva del set de contratos smart](./legal/smart-contracts-suite.md) en cuatro estilos: ejecutivo, legal, técnico y llano.
- **Contratos legales** (TOS del marketplace, compraventa con escrow, garantía real a 1 año, DPA/privacidad) publicados y versionados en `docs/legal/`; cada operación exige aceptación expresa y queda registrada con traza.
- Todo auditable en línea: cualquiera puede verificar que el hash publicado on-chain corresponde al documento público del repo.

## 14. Referencias anecdóticas en informes desclasificados (CIA/KGB/China) y su peso real

- Existen testimonios anecdóticos en los informes desclasificados: evaluaciones operativas de Stargate con puntajes de videntes describiendo "lugares" remotos ([CIA](https://www.cia.gov/readingroom/docs/CIA-RDP96-00791R000200300006-8.pdf)), casos soviéticos como Kulagina ([SPR](https://psi-encyclopedia.spr.ac.uk/articles/ninel-kulagina/)), e informes sobre EFHB/qigong en China con videntes de alto nivel ([CIA sobre China 1979-1989](https://archive.org/details/cia-readingroom-document-cia-rdp96-00792r000400430012-4)).
- **Peso real**: son anécdotas dentro de programas estatales; las revisiones científicas controladas (AIR 1995, cierre de PEAR sin replicación, metaanálisis de la SPR) concluyeron que **no hay evidencia replicable** de percepción remota ni de "lugares espirituales altos" verificables. Por eso en Santuario esos relatos se citan como referencia histórica, **nunca como prueba ni como promesa de lo que el producto hace**.

### 14.1 Preguntas frecuentes (FAQ)

- **¿Por qué la CIA, la NSA y otros servicios entrenaron videntes si el fenómeno no está demostrado?** Por temor a una "brecha psíquica" (psi gap) con la URSS durante la Guerra Fría, no por evidencia. Stargate costó unos USD 20 millones a lo largo de 20 años (no cientos de miles de millones); la revisión científica independiente AIR de 1995 concluyó que el fenómeno no estaba demostrado y el programa se cerró ese año ([informe AIR](https://www.cia.gov/readingroom/document/cia-rdp96-00791r000200180006-4), [memorando final](https://www.cia.gov/readingroom/docs/CIA-RDP96-00791R000100150004-8.pdf)). Documentos internos de la NSA desclasificados desaconsejaban desarrollar capacidades propias ([NSA-RDP96X00790R000100030008-7](https://www.cia.gov/readingroom/document/nsa-rdp96x00790r000100030008-7)). Invertir dinero en investigar un posible riesgo no equivale a que el riesgo exista.
- **¿Y los dibujos de bases enemigas hechos en sesiones de Stargate?** Existen informes operativos con sesiones y dibujos ([resumen operativo CIA](https://www.cia.gov/readingroom/docs/CIA-RDP96-00791R000200300006-8.pdf)), pero la evaluación AIR concluyó que no había evidencia de utilidad para inteligencia replicable; los aparentes "aciertos" se explican por azar, información previa, sesgo de confirmación y efecto Forer (las descripciones vagas "encajan" con cualquier cosa).
- **¿Hay casos policiales resueltos por videntes?** Se publican anécdotas (videntes de renombre usado por policías en casos de personas desaparecidas en EE.UU., [Psychology Today 2024](https://www.psychologytoday.com/gb/blog/the-forensic-view/202403/are-there-really-psychic-detectives)), pero el estudio controlado más grande, Schouten 2025 con 418 casos de desaparecidos en Países Bajos, concluyó que los videntes no acertaron más que el azar ([Anomalistik, JAnom25](https://www.anomalistik.de/images/pdf/zfa/JAnom25-2_306_Schouten.pdf)).
- **¿Por qué otros países (URSS, China, Reino Unido) no lo admiten públicamente porque "sería un escándalo"?** Porque no hay nada demostrado que admitir: el programa de EE.UU. se cerró en 1995, PEAR cerró en 2007 sin replicación externa, y las unidades soviética, china y británica fueron programas estatales pequeños y secretos (prestigio militar e inercia institucional), no pruebas de eficacia. El secreto rodea a la unidad, no a un poder comprobado.
- **¿Qué peso tiene un testimonio de un vidente o de un "lugar espiritual alto" mencionado en un informe?** Un testimonio es una anécdota, no una prueba: puede deberse a memoria selectiva, sugestión, efecto placebo o directamente fraude. Por eso en Santuario esos relatos se citan como referencia histórica y cultural, nunca como prueba ni como promesa de resultados del producto.

## 15. Roadmap y riesgos

1. Dictamen legal y habilitaciones (despensa, municipal, PSAV si hay cripto); modelo de contrato de garantía real a 1 año.
2. MVP del marketplace con KYC de vendedores, listing papers y escrow interno fiat + fondo de compensación.
3. Constitución de garantías patrimoniales registradas por vendedores.
4. Integración on-chain opcional (P2PEscrow + REYNA).
5. Monetización: AdMob + APS (aprobación) + redes crypto.
6. Riesgos: fraude de vendedores (mitigado con KYC + escrow + fondo + garantía registrada + denuncia penal), claims de salud (matrícula verificada), regulación cripto (PSAV/UIF), reputación del nicho (moderación anti-homescammers).

## 16. Fuentes

- EE.UU.: [SRI parapsychology research](https://en.wikipedia.org/wiki/Parapsychology_research_at_SRI), [cuenta de Puthoff](https://www.newdualism.org/papers/H.Puthoff/CIA-Initiated%20Remote%20Viewing%20At%20Stanford%20Research%20Institute.htm), Stargate: [evaluación operativa](https://www.cia.gov/readingroom/docs/CIA-RDP96-00791R000200300006-8.pdf), [informe AIR 1995](https://www.cia.gov/readingroom/document/cia-rdp96-00791r000200180006-4), [memorando final](https://www.cia.gov/readingroom/docs/CIA-RDP96-00791R000100150004-8.pdf), [PEAR según SPR](https://psi-encyclopedia.spr.ac.uk/articles/princeton-engineering-anomalies-research-pear/).
- URSS: [CIA 1992 sobre psicotrónica del KGB (archive.org)](https://archive.org/details/CIA-RDP96-00792R000500830002-0), [Nina Kulagina, SPR](https://psi-encyclopedia.spr.ac.uk/articles/ninel-kulagina/).
- China: [CIA Parapsychology in the PRC 1979-1989 (archive.org)](https://archive.org/details/cia-readingroom-document-cia-rdp96-00792r000400430012-4), [Qian Xuesen, CIA (archive.org)](https://archive.org/details/CIA-RDP96-00792R000200390002-2).
- Reino Unido: [SPR](https://psi-encyclopedia.spr.ac.uk/articles/society-psychical-research/), [Koestler Parapsychology Unit](https://psi-encyclopedia.spr.ac.uk/articles/koestler-parapsychology-unit/), [psi research en UK](https://psi-encyclopedia.spr.ac.uk/articles/experimental-parapsychology-uk/).
- Magia como ciencia: [Kuhn/Olson/Raz, Trends in Cognitive Sciences](https://www.cell.com/trends/cognitive-sciences/fulltext/S1364-6613(08)00177-0), [misdirection cups-and-balls, PMC](https://pmc.ncbi.nlm.nih.gov/articles/PMC4885884/), [Nature Rev Neurosci](https://www.nature.com/articles/nrn2473-c1), [Lamont & Wiseman, Magic in Theory](https://books.google.com/books/about/Magic_in_Theory.html?id=JbLIAwAAQBAJ).
- Amazon Ads: [docs APS](https://developer.amazon.com/docs/vega/0.21/amazon-publisher-services), [protocolo APS](https://advertisingprotocols.com/protocols/amazon-aps).
- Regulación cripto AR: [CNV PSAV Ley 27.739](https://www.argentina.gob.ar/noticias/regulacion-de-los-proveedores-de-servicios-de-activos-virtuales-psav), [RG 1058/2025](https://www.boletinoficial.gov.ar/detalleAviso/primera/322539/20250314).
- Anuncios: [AdMob rewarded opt-in](https://support.google.com/admob/answer/7313578), [redes crypto, Adsun](https://adsun.io/crypto-ad-network-comparison-2026).

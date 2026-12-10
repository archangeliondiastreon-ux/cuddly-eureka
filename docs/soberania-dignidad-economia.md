# Soberanía de la dignidad y la economía (principio de diseño del ecosistema)

Principio: **tus fondos, tus claves y tus datos son tuyos.** Ningún actor privado (ni la plataforma, ni un vendedor, ni un hacker) puede tocarlos sin sentencia judicial, y el diseño también apunta a que el propio Estado encuentre barreras constitucionales, no atajos. No es una teoría "sovereign citizen": es derecho vigente.

## 1. Base constitucional argentina

- **Art. 17 CN**: "La propiedad es inviolable, y ningún habitante de la Nación puede ser privado de ella, sino en virtud de sentencia fundada en ley... Sólo el Congreso impone las contribuciones... **La confiscación de bienes queda borrada para siempre del Código Penal argentino**" ([Constitución Nacional, texto oficial](https://www.argentina.gob.ar/normas-nacionales-de-valuacion/constitucion-de-la-nacion-argentina), [SAIJ](https://www.saij.gob.ar/legislacion/constitucion-nacional-1994.htm)).
- **Art. 14 CN**: derecho de "usar y disponer de su propiedad". **Art. 43 CN**: hábeas data (acceso, rectificación y supresión de tus datos).
- Consecuencias prácticas: la confiscación está abolida; la expropiación exige ley del Congreso + indemnización previa; los impuestos nacionales solo los puede crear el Congreso; la ejecución de cualquier garantía es **exclusivamente judicial**.

## 2. Tener dólares (o cripto) NO es delito: no hay cárcel por ahorrar

Verificado a diciembre de 2026:

- **No existe ningún delito de "tener dólares".** Comprar dólar blue no es delito para quien lo adquiere; opera fuera del circuito cambiario regulado, pero la tenencia y el ahorro en divisas son lícitos ([Rankia, guía 2026](https://www.rankia.com.ar/blog/analisis-merval/6434278-dolar-blue-solidario-cual-compro)).
- Desde el **fin del cepo (abril 2025)** no hay tope mensual para comprar dólar ahorro al tipo de cambio oficial; el **impuesto PAIS venció el 23/12/2024** y el recargo del 30% a cuenta de Ganancias/Bienes Personales sobre el dólar ahorro se eliminó en abril 2025 (sigue solo para dólar tarjeta/turista) ([Rankia](https://www.rankia.com.ar/blog/analisis-merval/6434278-dolar-blue-solidario-cual-compro)).
- La **Ley de Inocencia Fiscal (Ley 27.799, dic 2025; reforma Ley 27.826 y Decreto 93/2026, 2026)** invierte la carga de la prueba: ARCA debe presumir tu buena fe salvo prueba en contrario, y sube los umbrales para que haya delito penal tributario; el depósito de dólares en efectivo dejó de ser tratado como indicio de delito ([TN](https://tn.com.ar/economia/2026/07/22/inocencia-fiscal-punto-por-punto-las-medidas-que-presento-caputo-para-incentivar-el-uso-de-dolares-no-declarados/), [La Voz](https://www.lavoz.com.ar/politica/reglamentan-la-inocencia-fiscal-las-claves-para-usar-los-dolares-del-colchon-y-los-cambios-para-monotributistas/), [El Economista](https://eleconomista.com.ar/economia/inocencia-fiscal-ii-ya-ley-cambia-dolares-colchon-quienes-quedan-afuera-n98258)).
- Lo que sí existe es **obligación de declarar**: Bienes Personales grava los activos en el exterior y Ganancias grava la renta financiera; no declarar puede ser infracción tributaria (multa) y, por encima de umbrales altos, delito penal tributario. Tener y declarar, lícito; tener y no declarar, riesgo fiscal, no cárcel automática.
- **Ningún gobernador puede criminalizar el ahorro en dólares**: el derecho penal es federal (lo dicta el Congreso) y los impuestos nacionales solo los impone el Congreso (art. 17 CN); una provincia no puede confiscar ni meter presa a nadie por sus divisas.

## 3. El riesgo histórico real: el decreto de emergencia, no la cárcel

El episodio que sí tocó el ahorro fue el **corralito y la pesificación forzada de 2001** (Decretos de emergencia: congelamiento de depósitos y conversión a pesos). La lección de diseño: el danger no es un juez, es una norma de emergencia. Por eso el ecosistema se estructura así:

1. **Auto-custodia (no custodial)**: tus claves privadas nunca salen de tu dispositivo (vault AES-256-GCM + ML-KEM-768, clave derivada de tu contraseña maestra con PBKDF2). Ningún servidor puede mover tus fondos.
2. **Fideicomiso bankruptcy-remote** para SANT: el metal físico queda fuera de la masa concursal del emisor ante quiebra.
3. **Ejecución solo judicial**: cualquier garantía (real registrada, escrow, fianza) se ejecuta únicamente por sentencia fundada en ley (art. 17 CN); la plataforma nunca confisca por sí misma.
4. **Datos mínimos**: KYC del cliente = solo documento DNI, sin biometría (imagen descartada tras procesar on-device; en el servidor solo hash no reversible del número); hábeas data art. 43 CN.
5. **Operación dentro de la ley**: cripto solo vía PSAV registrados ante la CNV (Ley 27.739 / RG 1058/2025) con prevención de lavado UIF; contratos auditados publicados con hash on-chain; arranque siempre en BSC testnet 97.
6. **Diversificación multi-chain/multi-DEX**: nada depende de una sola red, un solo router o una sola jurisdiction on-chain.

## 4. Límites honestos (lo que el diseño NO puede hacer)

- **Ningún contrato inteligente ni empresa privada puede frenar al Estado.** Si el Congreso dicta una norma de emergencia, la defensa es constitucional (art. 17, 14, 43 CN) y judicial (amparo, medidas cautelares, Corte Suprema), no un smart contract.
- La app no milita políticamente ni promueve la evasión: promueve **declarar y operar lícitamente** (PSAV, factura electrónica, Bienes Personales/Ganancias declarados) y protegerse de la confiscación arbitraria con estructura legal y auto-custodia.
- Ante un atropello estatal, la ruta es: art. 17 CN + amparo + hábeas data + denuncia si hay abuso de autoridad (art. 248 CP), con asesoramiento legal propio. Este documento es diseño de producto, no asesoramiento legal.

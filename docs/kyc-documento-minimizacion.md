# KYC con documento y minimización de datos (Santuario / DeFi Arb App)

Regla de diseño: **sin biometría; el cliente se verifica SOLO con su documento (DNI argentino) y no deja nada más; el vendedor hace KYC completo.**
Esto aplica al marketplace Santuario (y a cualquier operación P2P de montos grandes dentro de la app).

## 1. Principio: minimización y datos disociados, sin biometría

- No se usa **huella dactilar ni reconocimiento facial**: la biometría es dato sensible según la Resolución AAIP 4/2019 y acá directamente se descarta.
- El objetivo del KYC del cliente no es identificarlo, es **evitar cuentas múltiples y vincular un fraude grave a una denuncia penal**.
- Por eso alcanza con un identificador unívoco del documento, no con la identidad completa: el cliente queda como **dato disociado** (Resolución AAIP 4/2019: la persona no es identificable salvo que reidentificarla exija medidas o plazos desproporcionados).
- La app principal (no custodial) sigue sin KYC: sign up opcional con email verificado (código de 9 dígitos) + 2FA TOTP opcional. El KYC con documento entra solo en el Santuario y en montos grandes.

## 2. Qué deja cada rol

| Dato | Cliente | Vendedor |
|------|---------|----------|
| Imagen del DNI | se procesa on-device y **se descarta**, nunca se almacena | sí (parte del KYC, en base cifrada) |
| Hash no reversible del número de documento (servidor) | sí | sí |
| Email verificado (código 9 dígitos) | sí | sí |
| 2FA TOTP | opcional (obligatorio para montos grandes) | obligatorio |
| Nombre, domicilio, teléfono | **no** | sí |
| CUIT/CUIL, CBU | no | sí |
| Matrícula profesional (categorías de salud) | no | sí, verificada |
| Garantía real registrada 1 año + listing papers | no | sí, obligatorios |

## 3. Flujo técnico del documento del cliente

1. **Captura on-device**: el cliente fotografía el frente y dorso del DNI, o lee el chip NFC del DNI cuando el dispositivo lo permita.
2. **OCR local**: los datos (nombre, número de documento, fecha de vencimiento) se extraen en el dispositivo.
3. **La imagen se destruye** inmediatamente después del procesamiento; no se guarda en el celular, no se sube, no va a backups.
4. **Verificación**: validación de formato y, cuando esté disponible, verificación contra el registro oficial (RENAPER) o lectura del chip NFC; también se puede exigir coincidencia con el email/teléfono ya verificados de la cuenta.
5. **Al servidor llega solo un hash** (p. ej. SHA-256 del número de documento + salt de cuenta), no reversible, suficiente para detectar cuentas duplicadas y dejar traza en una denuncia penal.
6. **Baja/supresión**: a pedido del titular (hábeas data, art. 43 CN; Ley 25.326 derechos de acceso, rectificación y supresión), el hash y los metadatos se eliminan; queda solo la traza inmutable on-chain de las operaciones (tx hash), que no contiene datos personales.

## 4. Marco legal argentino (verificar con dictamen antes de lanzar)

- **Ley 25.326 art. 5**: consentimiento libre, expreso e informado, por escrito o equivalente, con la información del art. 6 (finalidad, consecuencias, derechos).
- **Sin datos sensibles**: al no usar biometría no se trata dato sensible del art. 7; el número de documento es dato personal común, igualmente protegido (arts. 5, 6, 11 seguridad).
- **Registro de bases**: inscribir ante la AAIP toda base con datos personales (arts. 21 y 24, Decreto 1558/2001).
- **Seguridad**: Resolución AAIP 47/2018 (medidas de seguridad de base), cifrado en tránsito y en reposo, conservación atada a la finalidad.
- **Hábeas data**: art. 43 CN; derechos de acceso, rectificación y supresión con plazos cortos.
- **Cripto**: si el pago es en cripto, el prestador debe ser PSAV registrado ante la CNV (Ley 27.739 / RG 1058/2025) con prevención de lavado (UIF); el KYC con documento del cliente no reemplaza el KYC/AML del PSAV cuando la norma lo exige.

## 5. Qué NO hace la plataforma

- No guarda imágenes de documentos, rostros ni huellas; no hay base de datos biométricos ni de fotos de DNI.
- No vende ni cede datos; la base del cliente contiene solo hashes y estado de verificación.
- No puede obligar a dar el documento: siempre hay alternativa (email + 2FA) para operaciones chicas.
- No ejecuta garantías ni impone multas: ante fraude comprobado deriva a denuncia penal (art. 172 CP) con la evidencia on-chain; la ejecución es exclusivamente judicial.

## 6. Trazabilidad

- Cada alta con documento queda registrada con: hash del número de documento, tipo de documento, estado verificado, fecha, versión del consentimiento aceptado y canal (app/dispositivo), sin datos identificatorios del cliente.
- El vendedor sí queda fully trazable (KYC completo + garantía registrada), que es donde la ley pone la responsabilidad.

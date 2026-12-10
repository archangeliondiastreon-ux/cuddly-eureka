# KYC biométrico con minimización de datos (Santuario / DeFi Arb App)

Regla de diseño: **el cliente deja solo la huella y nada más; el vendedor hace KYC completo.**
Esto aplica al marketplace Santuario (y a cualquier operación P2P de montos grandes dentro de la app).

## 1. Principio: minimización y datos disociados

- El objetivo del KYC del cliente no es identificarlo, es **evitar cuentas múltiples y vincular un fraude grave a una denuncia penal**.
- Por eso alcanza con un identificador biométrico unívoco, no con la identidad: el cliente queda como **dato disociado** (Resolución AAIP 4/2019: la persona no es identificable salvo que reidentificarla exija medidas o plazos desproporcionados).
- La app principal (no custodial) sigue sin KYC: sign up opcional con email verificado (código de 9 dígitos) + 2FA TOTP opcional. El KYC biométrico entra solo en el Santuario y en montos grandes.

## 2. Qué deja cada rol

| Dato | Cliente | Vendedor |
|------|---------|----------|
| Huella dactilar (template biométrico, on-device) | **sí, único dato biométrico** | sí (parte del KYC) |
| Hash no reversible de la huella (servidor) | sí | sí |
| Email verificado (código 9 dígitos) | sí | sí |
| 2FA TOTP | opcional (obligatorio para montos grandes) | obligatorio |
| Nombre/DNI, domicilio, teléfono | **no** | sí |
| CUIT/CUIL, CBU | no | sí |
| Matrícula profesional (categorías de salud) | no | sí, verificada |
| Garantía real registrada 1 año + listing papers | no | sí, obligatorios |

## 3. Flujo técnico de la huella del cliente

1. **Captura on-device**: el sensor del celular lee la huella; el sistema operativo genera el template dentro del hardware seguro (Android Keystore / iOS Secure Enclave).
2. **Cifrado local**: el template se cifra con AES-256-GCM con una clave que nunca abandona el dispositivo.
3. **El template no sale del dispositivo** salvo para una comparación 1:1 durante el alta (prueba de vida / unicidad).
4. **Al servidor llega solo un hash** (p. ej. SHA-256 del template + salt de cuenta), no reversible, suficiente para detectar cuentas duplicadas y paraselladas como traza en una denuncia penal.
5. **Nunca se almacena la imagen cruda** de la huella ni en el dispositivo ni en el servidor ni en backups.
6. **Baja/supresión**: a pedido del titular (hábeas data, art. 43 CN; Ley 25.326 derechos de acceso, rectificación y supresión), el hash y los metadatos se eliminan; queda solo la traza inmutable on-chain de las operaciones (tx hash), que no contiene datos personales.

## 4. Marco legal argentino (verificar con dictamen antes de lanzar)

- **Ley 25.326 art. 5**: consentimiento libre, expreso e informado, por escrito o equivalente, con la información del art. 6 (finalidad, consecuencias, derechos).
- **Ley 25.326 art. 7**: datos sensibles; nadie puede ser obligado a proporcionarlos. La **Resolución AAIP 4/2019** trata la biometría como dato sensible cuando permite identificar unívocamente a la persona y exige acreditar el consentimiento con mecanismos de validación de identidad. Los proyectos de reforma de la ley enumeran expresamente los datos biométricos como categoría sensible.
- **Registro de bases**: inscribir ante la AAIP toda base con datos personales (arts. 21 y 24, Decreto 1558/2001).
- **Seguridad**: Resolución AAIP 47/2018 (medidas de seguridad de base), más cifrado de la huella y conservación atada a la finalidad.
- **Hábeas data**: art. 43 CN; derechos de acceso, rectificación y supresión con plazos cortos.
- **Cripto**: si el pago es en cripto, el prestador debe ser PSAV registrado ante la CNV (Ley 27.739 / RG 1058/2025) con prevención de lavado (UIF); el KYC biométrico del cliente no reemplaza el KYC/AML del PSAV cuando la norma lo exige.
- **Laboral/otros usos**: la biometría nunca se usa para fichaje de empleados ni con fines distintos a los declarados (art. 4: licitud y finalidad).

## 5. Qué NO hace la plataforma

- No guarda imágenes de huellas, rostros ni documentos del cliente.
- No vende ni cede datos biométricos; no hay base de datos biométricos centralizada identificable (solo hashes).
- No puede obligar a dar la huella: siempre hay alternativa (email + 2FA) para operaciones chicas.
- No ejecuta garantías ni impone multas: ante fraude comprobado deriva a denuncia penal (art. 172 CP) con la evidencia on-chain; la ejecución es exclusivamente judicial.

## 6. Trazabilidad

- Cada alta biométrica queda registrada con: hash, fecha, versión del template, versión del consentimiento aceptado y canal (app/dispositivo), sin datos identificatorios del cliente.
- El vendedor sí queda fully trazable (KYC completo + garantía registrada), que es donde la ley pone la responsabilidad.

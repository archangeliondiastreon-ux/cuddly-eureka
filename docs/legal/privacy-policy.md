# Política de Privacidad — DeFi Arb App

**Última actualización**: [FECHA] · Contacto: [EMAIL PRIVACIDAD]

## 1. Principio general: local primero

La app funciona **100% en tu dispositivo**. No tenemos servidores que reciban tus claves, tu contraseña o tu actividad de trading. No vendemos datos.

## 2. Qué se guarda y dónde

| Dato | Dónde | Cifrado |
| --- | --- | --- |
| Clave privada | archivo local `secrets/privateKey.enc` | AES-256-GCM (PBKDF2 210k) con tu contraseña maestra |
| Verificador de contraseña | archivo local `secrets/verifier.enc` | AES-256-GCM con tu contraseña maestra |
| Claves PQC del vault | archivos locales `secrets/pqc-*.enc` | AES-256-GCM con tu contraseña maestra |
| Contratos del vault | archivos locales `vault/*.vault` | **PQC híbrido**: ML-KEM-768 (FIPS 203) + AES-256-GCM, firma ML-DSA-3 (FIPS 204) |
| Configuración (settings.json) | carpeta de datos local | sin secretos (la clave jamas va ahí) |
| Ledgers (sponsored.json, reyna_ads.json) | carpeta de datos local | en texto (solo montos/publicidad, sin claves) |

## 3. Qué datos salen del dispositivo

- **Nada automático.** Solo se abren URLs externas (GitHub, redes, exchangers, sitios patrocinados) **cuando vos lo pedís** (se abren en el navegador del sistema).
- **AdMob** (solo en Android): el SDK de Google puede recolectar el Advertising ID y datos de uso del anuncio según la [política de privacidad de Google](https://policies.google.com/privacy). Podes limitarlo desde los ajustes de Android (opt-out de personalización de anuncios).
- Los RPC públicos (publicnode, etc.) ven las consultas on-chain públicas (direcciones, pools), que ya son públicas en la blockchain.

## 4. Retención y borrado

Todo se borra desinstalando la app o borrando la carpeta de datos. Para "olvidar" la clave, alcanza con borrar la app (la clave cifrada queda inaccesible sin la contraseña).

## 5. Menores

La app no está dirigida a menores de 18 años.

## 6. Cambios

Publicamos los cambios en el repo. Fecha de vigencia: la de este documento.

## 7. Contacto

[EMAIL PRIVACIDAD] — también podés ejercer tus derechos (acceso, rectificación, borrado) escribinos; como no tenemos base de datos central, el borrado lo hacés vos desinstalando.

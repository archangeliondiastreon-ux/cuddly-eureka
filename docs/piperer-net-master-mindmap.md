# Piperer Net Master - mapa mental de la red de publicidad self-serve

Estado: **documento conceptual** (coming soon). La idea: una red donde **cualquiera se publicita sin depender de una agencia**, con una red propia de publicistas y editores. Nada de esto es consejo financiero ni promesa de ingresos.

## 1. El mapa mental

```mermaid
mindmap
  root((Piperer Net Master))
    Publicistas red propia
      Campaña self-serve en dashboard
      Deposito fiat o cripto BTC USDT TON
      Creatividades banner nativo pop push
      Targeting geo dispositivo wallet on-chain
      Presupuesto CPM CPC
      Sin agencia intermediaria
    Editores
      App DeFi Arb App con placement ID
      Landing propia
      Cobro por impresiones y clicks reales liquidados
      Fiat USD mensual o cripto segun red
    Redes opcionales conectables
      AdMob Google Ads
      Amazon APS
      Web3 Coinzilla A-ADS Bitmedia Cointraffic Adsun
      La red corre la subasta y sirve el anuncio
    Smart Master arbitraje
      Flash loans sin capital propio
      Revert atomico si no alcanza
      Comision del protocolo en REYNA
      Gas en BNB reserva fondeada con ads
    Tokens del ecosistema
      REYNA token de publicidad
      Cashback 20 por ciento a email verificado
      Tesoreria recompra quema
      SANT metales 1 a 1 fondo separado
    Confianza y seguridad
      Brand safety sin auto click
      Captcha rewarded opt-in etiquetado
      Eventos on-chain verificables
      9 strikes banneo y denuncia penal
      App no custodia claves
    Legal y compliance
      PSAV CNV Ley 27.739 RG 1058 2025
      MiCA en UE
      Ley 25.326 datos personales
      Ley 24.240 defensa del consumidor
      Politicas de cada red de ads
```

## 2. Qué es cada rama (paso a paso)

1. **Publicistas (la red de publicistas)**: el anunciante entra al dashboard de la red, crea su campaña, deposita (fiat o cripto según la red), sube creatividades, elige segmentación (geo, dispositivo; algunas redes web3 hacen *wallet targeting* on-chain) y pone presupuesto por CPM/CPC. **No hay agencia intermediaria que cobre comisión extra**: el publicista trata directo con la red. Verificado con fuentes en 2026: el flujo es crear campaña, subir assets, definir objetivo y presupuesto, y la red sirve el anuncio en las propiedades de editores ([Blockchain-Ads, crear campaña](https://www.blockchain-ads.com/help-articles/create-a-campaign), [Cointraffic FAQ, primera campaña](https://faq.cointraffic.com/en/articles/3062475-how-to-create-your-first-crypto-ad-campaign), [Adgora, guía 2026](https://adgora.net/blog/crypto-advertising-guide-2026/)).
2. **Editores**: la app (y la landing) son propiedades de editor con su placement ID; cobran por impresiones/clics **reales y liquidados** (AdMob paga fiat USD mensual tras el umbral, p. ej. USD 100 ([AdMob Help, umbrales](https://support.google.com/admob/answer/2772208)); las redes crypto pagan en fiat o BTC/USDC según la red).
3. **Redes opcionales conectables**: AdMob integrado en Android; Amazon APS y redes web3 (Coinzilla, A-ADS, Bitmedia, Cointraffic, Adsun) como **red opcional configurable**. La red corre la subasta; la app no elige anunciante ni precio.
4. **Smart Master**: los ingresos por publicidad fondean la tesorería en REYNA (comisiones del protocolo), la reserva de BNB para gas y el cashback; el master arbitra con flash loans sin capital propio (ver `docs/smart-master-network.md`).
5. **Tokens**: REYNA es el token de publicidad (comisiones, cashback del 20% a usuarios con email verificado, tesorería con recompra/quema); SANT es el fondo separado respaldado 1:1 en metales.
6. **Confianza**: brand safety (sin auto-click, contenedor etiquetado), captcha con anuncio rewarded opt-in, eventos on-chain verificables, 9 strikes + denuncia penal en el Santuario, y la app nunca custodia claves (vault cifrado AES-256-GCM + ML-KEM-768).
7. **Legal**: PSAV ante CNV (Ley 27.739, RG 1058/2025) y UIF en Argentina; MiCA en la UE; Ley 25.326 de datos; Ley 24.240 de defensa del consumidor; y las políticas de cada red de publicidad.

## 3. Cómo te publicitás vos sin agencia (flujo del publicista)

1. Entrás al dashboard de la red elegida (web3: Coinzilla, A-ADS, Cointraffic, etc.; mainstream: AdMob/APS si tu categoría lo permite).
2. Depositás el presupuesto (fiat o cripto: BTC/USDT/TON según la red).
3. Subís creatividades que cumplan las políticas de la red (nada de promesas de ganancias garantizadas ni contenido engañoso).
4. Elegís segmentación y presupuesto CPM/CPC; la red hace la subasta en tiempo real.
5. Ves métricas en el dashboard (impresiones, clics, gasto) y cobrás/pagás según corresponda; en la app, los ingresos liquidados se reparten: tesorería REYNA, reserva BNB, cashback.

## 4. Honestidad (qué puede fallar)

- Los ingresos de publicidad son **variables** (subasta, geografía, consentimiento ATT/GDPR, fill rate) y varias redes restringen contenido paranormal/oculto o cripto en mainstream (Google Ads solo admite exchanges/billeteras certificadas en regiones habilitadas ([Google Ads Policy](https://support.google.com/adspolicy/answer/14009787?hl=es-419))).
- En redes poco moderadas pueden aparecer anuncios de estafas: por eso brand safety, contenedor etiquetado y reporte a la red.
- "Sin agencia" no significa "sin reglas": cada red tiene políticas propias y el ecosistema propio sigue exigiendo términos anti-scammers, 9 strikes y denuncia penal cuando configura delito.
- Regulación: PSAV/CNV (Ley 27.739, RG 1058/2025) y UIF en Argentina; MiCA en la UE. Dictamen legal obligatorio antes de lanzar.

## 5. Fuentes

- Flujo de campañas en redes crypto 2026: [Blockchain-Ads](https://www.blockchain-ads.com/help-articles/create-a-campaign), [Cointraffic FAQ](https://faq.cointraffic.com/en/articles/3062475-how-to-create-your-first-crypto-ad-campaign), [Adgora 2026](https://adgora.net/blog/crypto-advertising-guide-2026/), [Coinzilla formatos](https://coinzilla.com/blog/crypto-ad-formats-explained/).
- Comparativas de redes y precios 2026: [adbench.io web3 networks](https://adbench.io/web3-ad-networks/), [adbench.io CPM/CPC](https://adbench.io/crypto-cpm-cpc-rates/), [Adsun comparativa](https://adsun.io/crypto-ad-network-comparison-2026).
- Pagos a editores AdMob: [AdMob Help, pasos para cobrar](https://support.google.com/admob/answer/3001017), [umbrales](https://support.google.com/admob/answer/2772208).
- Restricciones mainstream a cripto: [Google Ads Policy, criptomonedas](https://support.google.com/adspolicy/answer/14009787?hl=es-419), [cryptoinfrastructure.io](https://cryptoinfrastructure.io/crypto-ad-networks/).
- Regulación: Ley 27.739 / RG CNV 1058/2025 (AR), MiCA (UE).

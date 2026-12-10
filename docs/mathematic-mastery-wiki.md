# Mathematic Mastery - Wiki de "poderes matemáticos" (estilo Superpower Listing, versión Premium/Prime/Deluxe/Pro)

Estado: **contenido gamificado de la app** (coming soon). Aviso honesto primero: esto es un
catálogo estilo wiki **ficticio y cosmético**, como la Superpower Listing de Fandom lista
superpoderes de ficción. Acá los "poderes" son **etiquetas sobre temas reales de matemática**
que desbloqueás según tu tier VIP (Free / Premium / Prime / Deluxe / Pro / VIP). **No son
poderes sobrenaturales, no hay efectos paranormales y los beneficios VIP son servicios reales
del propio producto** (fees reducidos, alertas, soporte), nunca promesas de ganancia.

Estructura al estilo wiki: índice por categorías, cada "poder" con nombre, tier mínimo,
descripción, equivalente real (el tema matemático de verdad) y uso en la app.

## Índice de categorías

1. [Sentido numérico](#1-sentido-numérico)
2. [Álgebra](#2-álgebra)
3. [Cálculo y análisis](#3-cálculo-y-análisis)
4. [Geometría y topología](#4-geometría-y-topología)
5. [Probabilidad y estadística](#5-probabilidad-y-estadística)
6. [Lógica y computación](#6-lógica-y-computación)
7. [Matemática financiera / quant](#7-matemática-financiera--quant)

---

## 1. Sentido numérico

| Poder | Tier mínimo | Descripción (ficción) | Equivalente real |
| --- | --- | --- | --- |
| Conteo relámpago | Free | "Contar de un vistazo" | Aritmética mental y estimación de órdenes de magnitud |
| Precisión decimal | Premium | "Decimales infinitos" | Manejo de precisión y redondeo (crucial en wei/decimales de tokens) |
| Proporción áurea | Prime | "Ver la proporción dorada en todo" | Razones, porcentajes y spreads expresados en bps |

## 2. Álgebra

| Poder | Tier mínimo | Descripción (ficción) | Equivalente real |
| --- | --- | --- | --- |
| Despeje instantáneo | Free | "Despejar x sin pensar" | Ecuaciones lineales y sistemas simples |
| Factorización | Premium | "Romper polinomios de un soplo" | Factorización y productos notables |
| Inducción completa | Deluxe | "Demostrar para todo n" | Inducción matemática (base de invariantes de contratos) |

## 3. Cálculo y análisis

| Poder | Tier mínimo | Descripción (ficción) | Equivalente real |
| --- | --- | --- | --- |
| Derivada mental | Prime | "La pendiente en la punta de los dedos" | Derivadas y sensibilidad (delta) de precios |
| Límite al borde | Deluxe | "Acercarse al infinito" | Límites y comportamiento asintótico |
| Integral de área | Pro | "Sumar infinitesimales" | Integración (exposición acumulada, TWAP) |

## 4. Geometría y topología

| Poder | Tier mínimo | Descripción (ficción) | Equivalente real |
| --- | --- | --- | --- |
| Ángulo de visión | Premium | "Ver las curvas desde otro ángulo" | Gráficos de precios, soportes y resistencias |
| Curvatura del mercado | Prime | "Medir la curva x*y=k" | Curvas de liquidez de pools AMM |
| Topología del flujo | Deluxe | "Ver cómo se dobla el capital" | Flujos de liquidez entre pools y rutas multi-hop |

## 5. Probabilidad y estadística

| Poder | Tier mínimo | Descripción (ficción) | Equivalente real |
| --- | --- | --- | --- |
| Suerte cuantificada | Premium | "Ponerle número a la suerte" | Probabilidad básica y valor esperado |
| Distribución del riesgo | Prime | "Ver la campana de Gauss" | Distribuciones, varianza y drawdown |
| Correlación | Deluxe | "Ver patrones ocultos" | Correlación entre pares y stablecoins |

## 6. Lógica y computación

| Poder | Tier mínimo | Descripción (ficción) | Equivalente real |
| --- | --- | --- | --- |
| Verdad booleana | Free | "Siempre la condición justa" | Lógica proposicional (condiciones del bot) |
| Complejidad medida | Pro | "Saber cuánto cuesta cada operación" | Notación Big-O y costo de gas |
| Criptografía | VIP | "Cifrado impenetrable" | Hashing, firmas y cifrado (vault AES-256-GCM + ML-KEM-768) |

## 7. Matemática financiera / quant

| Poder | Tier mínimo | Descripción (ficción) | Equivalente real |
| --- | --- | --- | --- |
| Interés compuesto | Premium | "Que el tiempo trabaje solo" | Interés compuesto y reinversión de ganancias |
| Valor presente | Prime | "Traer el futuro al presente" | Discounted cash flow / valor presente |
| Ratio de Sharpe | Deluxe | "Ganancia por unidad de riesgo" | Rendimiento ajustado al riesgo (Sharpe) |
| Black-Scholes | VIP | "La fórmula maestra" | Precios de opciones (Black-Scholes) |

---

## Cómo se desbloquea

- Los tiers son `VipTier` en `src/DefiArbApp.Core/Models/VipPlan.cs`: `Free, Pro, Vip` (existentes)
  + `Premium, Prime, Deluxe` (nuevos, agregados sin renumerar para no romper settings guardados).
- Cada poder muestra su badge en la pantalla **Incentivos** según `BotSettings.VipTier`.
- El desbloqueo es **cosmético + beneficios reales del servicio**; nunca una promesa de retorno.

## Reglas del wiki (estilo Fandom, versión honesta)

- Cada entrada tiene: nombre del poder, tier, descripción ficcional, equivalente real y fuente sugerida para estudiarlo.
- Prohibido: afirmar que los poderes son reales o sobrenaturales, o usarlos para prometer ganancias.
- Las ediciones del catálogo pasan por revisión del equipo (igual que una wiki), con historial público.

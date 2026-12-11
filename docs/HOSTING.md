# Hosting gratis del landing (sin pagar nada)

La landing es 100% estática (`landing/`), así que se hostea gratis en cualquier
plataforma de static hosting. Recomendada: **GitHub Pages**, porque vive con el repo.

## Opción A: GitHub Pages (recomendada, URL propia del repo)

El repo ya incluye `.github/workflows/pages.yml`, que publica la carpeta
`landing/` automáticamente en cada push a `main`.

Pasos (una sola vez, 30 segundos):

1. Abrí el repo en GitHub → **Settings** → **Pages**.
2. En **Build and deployment** → **Source**, elegí **GitHub Actions**.
3. Guardá. En ~1 minuto queda publicado en:

```
https://archangeliondiastreon-ux.github.io/cuddly-eureka/
```

Cada vez que hagas push a `main` tocando `landing/`, se redespliega solo.

## Opción B: sin tocar settings (ya funciona hoy)

Abrir directamente el archivo servido por GitHub:

```
https://raw.githubusercontent.com/archangeliondiastreon-ux/cuddly-eureka/main/landing/index.html
```

Y desde el navegador del celular: "Agregar a pantalla de inicio".

## Opción C: otras plataformas gratis (sin tarjeta)

- **Netlify Drop**: entrá a [app.netlify.com/drop](https://app.netlify.com/drop), arrastrá la carpeta `landing/` y te da una URL `.netlify.app` al instante.
- **Cloudflare Pages**: [pages.cloudflare.com](https://pages.cloudflare.com) → "Create a project" → conectás el repo (o subís la carpeta) → URL `.pages.dev`.
- **Vercel**: [vercel.com/new](https://vercel.com/new) → importá el repo, elegí `landing/` como root → URL `.vercel.app`.

Todas con HTTPS automático, CDN global y dominio propio opcional si algún día comprás uno.

## Recomendación

Usá la **Opción A**: dominio limpio, HTTPS, deploy automático con cada push y costo cero. La landing ya es instalable como PWA (manifest + meta tags), así que desde el celular se agrega a la pantalla de inicio y se usa como app nativa.

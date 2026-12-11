# Deploy en un server (VPS barato) con Ollama

Esquema recomendado: un VPS chico corriendo `ShellFarming.Api` + Ollama local,
con HTTPS gratis vía Caddy. El front (landing) puede servirse desde la misma API
(o seguir en GitHub Pages apuntando a la API por CORS).

## 0. Opción rápida: Docker Compose (API + Ollama con un comando)

El repo incluye `docker-compose.yml` y `src/ShellFarming.Api/Dockerfile`:

```bash
git clone https://github.com/archangeliondiastreon-ux/cuddly-eureka
cd cuddly-eureka
docker compose up -d --build
# la primera vez baja el modelo solo: docker compose exec ollama ollama pull llama3.2
```

- API + landing en `http://localhost:5000` (en server: `http://TU_IP:5000` o tu dominio).
- Ollama adentro de la red de compose (`http://ollama:11434`), no expuesto salvo que lo pidas.
- En server público, cambiá el puerto de Ollama a `127.0.0.1:11434:11434`.
- Variables sensibles (ej. `MISTRAL_API_KEY`) van en un `.env` junto al compose, nunca en el repo.

## 1. Elegir server

Cualquier VPS Linux de 2 vCPU / 4 GB RAM anda (ej. Hetzner CX22, DigitalOcean,
Linode, Oracle Cloud free tier). Sistema: Ubuntu 24.04 LTS.

## 2. Instalar dependencias

```bash
sudo apt update && sudo apt install -y git curl nginx
# .NET 8 runtime/SDK
curl -fsSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 8.0
# Ollama
curl -fsSL https://ollama.com/install.sh | sh
ollama pull llama3.2
```

## 3. Publicar la app

```bash
git clone https://github.com/archangeliondiastreon-ux/cuddly-eureka
cd cuddly-eureka
dotnet publish src/ShellFarming.Api -c Release -o /opt/shellfarming
export OLLAMA_ENDPOINT="http://localhost:11434"
export OLLAMA_MODEL="llama3.2"
# (opcional) export MISTRAL_API_KEY="..."
```

## 4. Servicio systemd (que arranque solo)

`/etc/systemd/system/shellfarming.service`:

```ini
[Unit]
Description=Shell Farming API
After=network.target

[Service]
WorkingDirectory=/opt/shellfarming
Environment=OLLAMA_ENDPOINT=http://localhost:11434
Environment=OLLAMA_MODEL=llama3.2
ExecStart=/root/.dotnet/dotnet /opt/shellfarming/ShellFarming.Api.dll --urls http://127.0.0.1:5000
Restart=always

[Install]
WantedBy=multi-user.target
```

```bash
sudo systemctl enable --now shellfarming
```

## 5. HTTPS gratis con Caddy (recomendado, más simple que nginx+certbot)

```bash
sudo apt install -y caddy
```

`/etc/caddy/Caddyfile`:

```
tu-dominio.example {
    reverse_proxy 127.0.0.1:5000
}
```

```bash
sudo systemctl reload caddy
```

Caddy saca certificado HTTPS solo. Abrí `https://tu-dominio.example` y vas a ver la
landing servida por la API, con la API REST en `/api/...`.

## 6. Firewall

```bash
sudo ufw allow 22 80 443
sudo ufw enable
# Ollama (11434) NO se expone: queda solo en localhost
```

## Reglas que se mantienen en el server

- Retiro privado SIN KYC; envíos internos sin costo; 100% de las ganancias al usuario.
- Bots/IA solo tesorería, testnet 97, `autoExecute = false`.
- Sin divisa propia (docs/LEGAL.md).
- Todo con try/catch: la API no se cae; el systemd la levanta de nuevo si falla.

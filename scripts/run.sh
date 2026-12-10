#!/usr/bin/env bash
# DeFi Arb App - lanzador de un solo comando (Linux/macOS)
# Uso:
#   ./scripts/run.sh            -> compila y lanza la app Desktop (Avalonia)
#   ./scripts/run.sh desktop    -> idem
#   ./scripts/run.sh trader     -> lanza el CLI master (trader help)
#   ./scripts/run.sh test       -> corre los tests
#   ./scripts/run.sh build      -> solo compila la solucion
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

if ! command -v dotnet >/dev/null 2>&1; then
  echo "ERROR: no esta instalado el .NET SDK. Instalalo desde https://dotnet.microsoft.com (se requiere .NET 10)." >&2
  exit 1
fi

MODE="${1:-desktop}"

case "$MODE" in
  build)
    dotnet build DeFiArbApp.sln -v minimal
    ;;
  test)
    dotnet test src/DefiArbApp.Tests/DefiArbApp.Tests.csproj
    ;;
  trader)
    dotnet run --project src/DefiArbApp.Trader -c Debug -- help
    ;;
  desktop|*)
    dotnet build DeFiArbApp.sln -v minimal
    dotnet run --project src/DefiArbApp.Desktop -c Debug --no-build
    ;;
esac

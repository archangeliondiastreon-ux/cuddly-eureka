#!/usr/bin/env bash
# Requiere .NET 8 SDK instalado en tu maquina (con internet).
set -e
cd "$(dirname "$0")/.."
dotnet restore ShellFarming.sln
dotnet build ShellFarming.sln -c Release
echo "OK. Trader CLI: ./scripts/run.sh   |   Landing: cd landing && python3 -m http.server 8080"

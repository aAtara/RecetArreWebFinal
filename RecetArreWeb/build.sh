#!/bin/bash
# Instala .NET SDK en el entorno de Vercel y publica el proyecto Blazor WASM
curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel 10.0
export PATH="$HOME/.dotnet:$PATH"
dotnet publish RecetArreWeb.csproj -c Release -o release

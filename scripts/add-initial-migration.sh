#!/usr/bin/env bash
set -euo pipefail
dotnet tool install --global dotnet-ef --version 10.0.0 2>/dev/null || dotnet tool update --global dotnet-ef --version 10.0.0
dotnet ef migrations add InitialCreate --project src/Erp.Infrastructure --startup-project src/Erp.Api --output-dir Persistence/Migrations

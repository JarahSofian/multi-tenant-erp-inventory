#!/usr/bin/env bash
set -euo pipefail
dotnet restore MultiTenantErp.slnx
dotnet build MultiTenantErp.slnx --no-restore --configuration Release
dotnet test MultiTenantErp.slnx --no-build --configuration Release

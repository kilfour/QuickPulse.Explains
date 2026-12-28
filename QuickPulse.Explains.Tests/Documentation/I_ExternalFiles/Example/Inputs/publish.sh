#!/usr/bin/env sh
set -eu
dotnet build QuickPulse.Explains.WriteDocs
dotnet run --project QuickPulse.Explains.WriteDocs --no-build
echo "Documentation generated"

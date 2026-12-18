#!/usr/bin/env bash
set -euo pipefail
export PATH="$HOME/.dotnet:$HOME/flutter/bin:$PATH"
dotnet restore NextGenPos.slnx
dotnet build NextGenPos.slnx --no-restore
dotnet test NextGenPos.slnx --no-restore
( cd frontend/nextgen_pos_flutter && flutter pub get && flutter analyze && flutter test )

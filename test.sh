#!/bin/sh
set -eu
export DOTNET_USE_POLLING_FILE_WATCHER=1
cd "$(dirname "$0")"
if [ -x .sandbox/sdk/dotnet ]; then
    export DOTNET_ROOT="$PWD/.sandbox/sdk"
    export PATH="$DOTNET_ROOT:$PATH"
fi
dotnet run --project tests
dotnet format src --no-restore --verify-no-changes
dotnet format tests --no-restore --verify-no-changes

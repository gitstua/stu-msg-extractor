#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
EXAMPLES_DIR="$ROOT/examples"
OUT_DIR="$ROOT/examples-out"

if ! command -v dotnet >/dev/null 2>&1; then
  echo "dotnet command not found; install the .NET SDK first." >&2
  exit 1
fi

rm -rf "$OUT_DIR"
mkdir -p "$OUT_DIR"

shopt -s nullglob
msgs=("$EXAMPLES_DIR"/*.msg)
if [ ${#msgs[@]} -eq 0 ]; then
  echo "No .msg files found in $EXAMPLES_DIR" >&2
  exit 1
fi

status=0
for msg in "${msgs[@]}"; do
  name="$(basename "$msg")"
  echo "Extracting $name -> $OUT_DIR"
  if ! (cd "$ROOT" && dotnet run -- "$msg" "$OUT_DIR"); then
    echo "Failed to extract $name" >&2
    status=1
  fi
done

exit $status

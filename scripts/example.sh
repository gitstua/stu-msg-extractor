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


# extract a single file example.msg which is in the root folder
echo "Extracting example.msg -> $OUT_DIR"
(cd "$ROOT" && dotnet run -- "$ROOT/example.msg" "$OUT_DIR")
echo "Done extracting example.msg"

# extract example2.msg from root
echo "Extracting example2.msg -> $OUT_DIR"
(cd "$ROOT" && dotnet run -- "$ROOT/example2.msg" "$OUT_DIR")
echo "Done extracting example2.msg"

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

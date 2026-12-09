#!/usr/bin/env bash
set -e

ROOT="$(cd "$(dirname "$0")" && pwd)"
PROJECT="$ROOT/src/GeometryRaysLevelConverter.Cli/GeometryRaysLevelConverter.Cli.csproj"
NAME="GeometryRaysLevelConverter"

RIDS=(
  win-x64
  win-x86
  win-arm64
  linux-x64
  linux-arm64
  osx-x64
  osx-arm64
)

rm -rf "$ROOT/publish" "$ROOT/dist"
mkdir -p "$ROOT/publish" "$ROOT/dist"

for rid in "${RIDS[@]}"; do
  echo "==> Publishing $rid"
  dotnet publish "$PROJECT" \
    -c Release \
    -r "$rid" \
    -o "$ROOT/publish/$rid"

  echo "==> Zipping $rid"
  (cd "$ROOT/publish/$rid" && 7z a -tzip -mx=9 "$ROOT/dist/$NAME-$rid.zip" ./* > /dev/null)
done

echo
echo "Done! Zips are in: $ROOT/dist"
ls -lh "$ROOT/dist"

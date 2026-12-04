#!/usr/bin/env bash
# Checks the packed NuGet packages before they are released.
# Usage: scripts/validate-packages.sh <artifacts-dir> <version>
set -euo pipefail
dir=${1:?artifacts directory}
version=${2:?version}
ids=(Tickwright.Core Tickwright.Authority Tickwright.Networking Tickwright.Diagnostics)
fail() { echo "validate-packages: $*" >&2; exit 1; }

count=$(find "$dir" -maxdepth 1 -name '*.nupkg' | wc -l)
[ "$count" -eq 4 ] || fail "expected 4 .nupkg files, found $count"

declare -A deps=(
  [Tickwright.Core]=""
  [Tickwright.Authority]="Tickwright.Core"
  [Tickwright.Networking]="Tickwright.Authority"
  [Tickwright.Diagnostics]="Tickwright.Authority"
)

for id in "${ids[@]}"; do
  pkg="$dir/$id.$version.nupkg"
  [ -f "$pkg" ] || fail "missing $pkg"
  [ -f "$dir/$id.$version.snupkg" ] || fail "missing symbols package for $id"
  files=$(unzip -Z1 "$pkg")
  for f in README.md NOTICE "$id.nuspec" \
           "lib/netstandard2.1/$id.dll" "lib/netstandard2.1/$id.xml" \
           "lib/net8.0/$id.dll" "lib/net8.0/$id.xml"; do
    grep -qxF "$f" <<<"$files" || fail "$id: $f missing from package"
  done
  nuspec=$(unzip -p "$pkg" "$id.nuspec")
  check() { grep -qF -- "$1" <<<"$nuspec" || fail "$id: nuspec lacks $1"; }
  check "<id>$id</id>"
  check "<version>$version</version>"
  check '<license type="expression">Apache-2.0</license>'
  check '<authors>The Tickwright Authors</authors>'
  check '<projectUrl>https://github.com/charliebrock2004/tickwright</projectUrl>'
  check '<repository type="git" url="https://github.com/charliebrock2004/tickwright"'
  check '<readme>README.md</readme>'
  check '<copyright>Copyright 2026 The Tickwright Authors</copyright>'
  # Dependencies: only the expected Tickwright package, at exactly this version, for both targets.
  found=$( (grep -oP '<dependency id="\K[^"]+' <<<"$nuspec" || true) | sort -u | tr '\n' ' ' | sed 's/ $//')
  [ "$found" = "${deps[$id]}" ] || fail "$id: dependencies are '$found', expected '${deps[$id]}'"
  if [ -n "${deps[$id]}" ]; then
    n=$(grep -c "<dependency id=\"${deps[$id]}\" version=\"$version\"" <<<"$nuspec")
    [ "$n" -eq 2 ] || fail "$id: expected ${deps[$id]} $version for both target frameworks"
  fi
  echo "ok  $id $version"
done

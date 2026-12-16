#!/usr/bin/env bash
# Computes the package version for a build.
#
#   version.sh stable  -> 1.0.21           (merges to master)
#   version.sh beta    -> 1.0.21-beta.7    (merges to develop, and PR validation)
#
# The base version is the latest *stable* tag (vX.Y.Z, no prerelease suffix) in the
# repository, bumped once. A commit message in the range containing "(MAJOR)" or
# "(MINOR)" bumps that part instead of the patch. The beta number is the count of
# commits since that stable tag, so it grows with every merge to develop and starts
# over after each stable release.
#
# Stable tags are looked up across the whole repository, not only the ones reachable
# from HEAD, so develop picks up a new stable release even if master has not been
# merged back into develop.
set -euo pipefail

channel="${1:?usage: version.sh stable|beta}"

latest="$(git tag --list 'v*' --sort=-v:refname | grep -Ev -- '-' | head -n1 || true)"
if [[ -z "$latest" ]]; then
  range="HEAD"
  base="0.0.0"
else
  range="$latest..HEAD"
  base="${latest#v}"
fi

IFS=. read -r major minor patch <<< "$base"
count="$(git rev-list --count "$range")"

if [[ "$channel" == "stable" && "$count" == "0" ]]; then
  # Re-run on a commit that is already released: keep its version.
  echo "$major.$minor.$patch"
  exit 0
fi

messages="$(git log --format=%B "$range")"
if grep -qF '(MAJOR)' <<< "$messages"; then
  major=$((major + 1)); minor=0; patch=0
elif grep -qF '(MINOR)' <<< "$messages"; then
  minor=$((minor + 1)); patch=0
else
  patch=$((patch + 1))
fi

case "$channel" in
  stable) echo "$major.$minor.$patch" ;;
  beta)   echo "$major.$minor.$patch-beta.$count" ;;
  *) echo "unknown channel: $channel" >&2; exit 1 ;;
esac

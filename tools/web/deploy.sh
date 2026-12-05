#!/usr/bin/env bash
# Puts the WebGL build live on oeds.space/play/demolition-men (README.md beside this script).
#
#   tools/web/deploy.sh [--build] <ssh-target>
#
# Sends Builds/WebGL's Build/ and StreamingAssets/ next to the live game folder on the VPS,
# copies the live index.html (the site's own page, not Unity's) with every ?v=YYYYMMDD-HHMM
# changed to the build's version (Builds/WebGL.version), swaps the folders in one move and
# keeps the old one in ~/demolition-web-backups. --build first runs the editor in batch mode
# (UNITY=path to the Unity binary). Settings, all optional:
#   GAME_DIR  the game's folder on the VPS, from the login's home
#   SITE      where the page is served, checked after the swap
#   KEEP      how many old builds to keep on the VPS
set -euo pipefail

GAME_DIR=${GAME_DIR:-oeds-portfolio/data/games/e5301a23-9d9b-4791-8b13-7ff2bc1a19c8}
SITE=${SITE:-https://oeds.space/play/demolition-men}
KEEP=${KEEP:-5}

ROOT=$(cd "$(dirname "$0")/../.." && pwd)
PROJECT="$ROOT/Demolition Men"
BUILD="$PROJECT/Builds/WebGL"
VERSION_FILE="$PROJECT/Builds/WebGL.version"

die() { echo "deploy: $*" >&2; exit 1; }

build=0
if [[ ${1:-} == --build ]]; then build=1; shift; fi
[[ $# -eq 1 ]] || die "usage: $0 [--build] <ssh-target>"
TARGET=$1

if (( build )); then
  [[ -x ${UNITY:-} ]] || die "--build needs UNITY set to the Unity editor binary"
  "$UNITY" -batchmode -quit -projectPath "$PROJECT" -buildTarget WebGL \
    -executeMethod WebBuild.BuildCli -logFile - || die "the build failed, the log is above"
fi

[[ -f $VERSION_FILE ]] || die "no Builds/WebGL.version: build with Tools > Demolition > Build > WebGL for oeds.space, or pass --build"
V=$(tr -d '[:space:]' < "$VERSION_FILE")
[[ $V =~ ^[0-9]{8}-[0-9]{4}$ ]] || die "Builds/WebGL.version holds '$V', not YYYYMMDD-HHMM"
for f in WebGL.loader.js WebGL.data.unityweb WebGL.framework.js.unityweb WebGL.wasm.unityweb; do
  [[ -f $BUILD/Build/$f ]] || die "Builds/WebGL/Build/$f is missing (gzip compression with the decompression fallback makes .unityweb)"
done
[[ $GAME_DIR != */ && $GAME_DIR != /* ]] || die "GAME_DIR is relative to the login's home, without a trailing /"

echo "deploy: v=$V to $TARGET:$GAME_DIR"
ssh -o BatchMode=yes "$TARGET" "set -e; test -f '$GAME_DIR/index.html' || { echo 'no live $GAME_DIR/index.html to copy the page from' >&2; exit 1; }; rm -rf '$GAME_DIR.new'; mkdir -p '$GAME_DIR.new/Build'"
rsync -a --chmod=D755,F644 "$BUILD/Build/" "$TARGET:$GAME_DIR.new/Build/"
if [[ -d $BUILD/StreamingAssets ]]; then
  rsync -a --chmod=D755,F644 "$BUILD/StreamingAssets" "$TARGET:$GAME_DIR.new/"
fi

# On the VPS: the page with the new version, then the swap. Nothing is live until the last mv.
ssh -o BatchMode=yes "$TARGET" bash -s -- "$GAME_DIR" "$V" "$KEEP" <<'REMOTE'
set -euo pipefail
dir=$1 v=$2 keep=$3
old=$(grep -oE '\?v=[0-9]{8}-[0-9]{4}' "$dir/index.html" | head -n1 | cut -c4-) || true
[[ -n $old ]] || { echo "the live index.html has no ?v=YYYYMMDD-HHMM to bump" >&2; exit 1; }
sed -E "s/\?v=[0-9]{8}-[0-9]{4}/?v=$v/g" "$dir/index.html" > "$dir.new/index.html"
[[ $old != "$v" ]] || echo "v=$v is already live: same version, so browsers may keep their cached copy"
backups=~/demolition-web-backups
mkdir -p "$backups"
name=$(basename "$dir")
backup="$backups/$name-$old"
[[ ! -e $backup ]] || backup="$backup-$(date +%s)"
mv "$dir" "$backup" && mv "$dir.new" "$dir"
echo "live: v=$v (was v=$old, kept in $backup)"
ls -1dt "$backups/$name"-* | tail -n +$((keep + 1)) | xargs -r rm -rf
REMOTE

fail=0
for f in "index.html" "Build/WebGL.loader.js?v=$V" "Build/WebGL.data.unityweb?v=$V" \
         "Build/WebGL.framework.js.unityweb?v=$V" "Build/WebGL.wasm.unityweb?v=$V"; do
  code=$(curl -sS -o /dev/null --max-time 120 -w '%{http_code}' "$SITE/$f") || code=000
  printf '%-45s %s\n' "$f" "$code"
  [[ $code == 200 ]] || fail=1
done
curl -sS --max-time 20 "$SITE/index.html" | grep -q "?v=$V" || { echo "the served page doesn't carry v=$V"; fail=1; }
(( ! fail )) || die "live, but not everything is served as it should: check $SITE"
echo "deploy: $SITE is v=$V"

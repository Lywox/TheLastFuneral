#!/usr/bin/env bash
# Run the same Windows playtest as the host using Wine.
set -euo pipefail
if [[ $(uname -m) != x86_64 ]]; then
    echo 'Bu buraxılış üçün x86-64 lazımdır.' >&2
    exit 1
fi
for tool in curl unzip sha256sum wine; do
    command -v "$tool" >/dev/null || {
        echo "Çatışmayan proqram: $tool. sudo apt install curl unzip wine wine64" >&2
        exit 1
    }
done
dir="${XDG_DATA_HOME:-$HOME/.local/share}/the-last-funeral"
mkdir -p "$dir"
cd "$dir"
if [[ ! -f v0.1.0-test/TheLastFuneral.exe ]]; then
    tmp=$(mktemp -d ./download.XXXXXXXX)
    trap 'rm -rf -- "$tmp"' EXIT
    curl --fail --location --retry 2 --output "$tmp/game.zip" \
        https://github.com/Lywox/TheLastFuneral/releases/download/v0.1.0-test/TheLastFuneral-Windows-test.zip
    echo "4d93ed395c1e7c0c652ccba0bc75319b424e6383dd8cd7e71136e1c5f01ab5d5  $tmp/game.zip" | sha256sum -c -
    unzip -q "$tmp/game.zip" -d "$tmp/game"
    mv -T "$tmp/game" v0.1.0-test
    rm -rf -- "$tmp"
    trap - EXIT
fi
export WINEPREFIX="$PWD/wine"
cd v0.1.0-test
exec wine ./TheLastFuneral.exe -force-d3d11

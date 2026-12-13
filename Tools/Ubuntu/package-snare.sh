#!/usr/bin/env bash
set -euo pipefail
out="$PWD/TheLastFuneral-Snare-Ubuntu-x86_64-FontFix.tar.gz"
dir=$(mktemp -d)
trap 'rm -rf -- "$dir"' EXIT
cd "$dir"
curl -fsSL --retry 2 https://github.com/Lywox/TheLastFuneral/releases/download/v0.19.0-snare/TheLastFuneral-Snare-Ubuntu-x86_64.tar.gz -o original.tar.gz
echo '44aaf4f5861279e71ca3b574fd29959af13d187571ddfc7ee4e8d7aa59b1b1e8  original.tar.gz' | sha256sum -c -
tar xzf original.tar.gz
dll=TheLastFuneral/TheLastFuneral_Data/Managed/Assembly-CSharp.dll
echo "d5457e6bf9facc9d916153fe481997598457b72e70110eba1d237f34a25b9112  $dll" | sha256sum -c -
# Reproduce the tested font changes in the exact Snare player, without Unity.
python3 - "$dll" <<'PY'
import sys
from pathlib import Path
path = Path(sys.argv[1])
data = bytearray(path.read_bytes())
for old, new in [('Bahnschrift', 'Noto Sans'), ('Segoe UI Semibold', 'Liberation Sans')]:
    encoded = new.encode('utf-16-le')
    offset = data.index(old.encode('utf-16-le')) - 1
    data[offset:offset+2+2*len(old)] = bytes([len(encoded)+1]) + encoded + b'\0' + b'\x01\x00'*(len(old)-len(new))
# Use the Liberation Sans entry in PreparePrint and MakeStock.
for offset in [107200,107208,107235,192075,192091,192099]:
    assert data[offset] == 0x72
    data[offset+1:offset+4] = (44593).to_bytes(3, 'little')
path.write_bytes(data)
PY
echo "1820ddeceaad49612d895d5fdea7c2f689517d9a4160b751998fe81109b4b694  $dll" | sha256sum -c -
cat > TheLastFuneral/Ubuntu.txt <<'TXT'
The Last Funeral v0.19.0-snare | Ubuntu x86-64 | Protocol 19
Extract the whole folder. Run ./TheLastFuneral.x86_64 without Wine.
This repack of the native Ubuntu release changes only the font choices
in Assembly-CSharp.dll (PreparePrint and MakeStock) to Liberation Sans.
If menu text is missing install fonts-liberation or fonts-liberation2.
Use the matching Snare Win64 build for Windows players.

Arxivi tam açın. TheLastFuneral.x86_64 faylını işə salın.
Yazılar görünmürsə, Liberation Sans şriftini quraşdırın.
Eyni şəbəkədə LAN, uzaqdan oynamaq üçün Internet seçin.
TXT
tar --sort=name --mtime=@0 --owner=0 --group=0 --numeric-owner --mode='u+rwX,go+rX' -czf "$out" TheLastFuneral
tar tzf "$out" >/dev/null
sha256sum "$out"

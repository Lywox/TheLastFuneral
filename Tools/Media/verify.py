"""Validate exported audio files, import metadata and all synchronized arrangements."""
from pathlib import Path
import hashlib
import re
import wave
import numpy as np

base=Path(__file__).resolve().parents[2]
folder=base/'Assets/_TheLastFuneral/Media/Resources/Night'
beds={k:32 for k in ('waltz','ceremony','suspense','chase','chaos')}
beds.update(overtime=8,payday=8,hearth=12,yardAir=16)
keys=set(beds)
keys.update("bell water escape catch dig drop seal pickup bury click bless start win lose net candle mistake lock knock wind organ speech".split())
for names,n in [('stepMud stepWood stepStone',8),('boneStep rattle',4),
                ('laugh guest panic crow creak door',3)]:
    keys.update(f'{name}{k}' for name in names.split() for k in range(n))
assert {p.stem for p in folder.glob('*.wav')}==keys
guids=set()
hashes=set()
for key in sorted(keys):
    path=folder/(key+'.wav')
    guid=re.search(r'^guid: ([a-f0-9]{32})$',Path(str(path)+'.meta').read_text(),re.M).group(1)
    assert guid not in guids, key
    guids.add(guid)
    raw=path.read_bytes()
    digest=hashlib.sha256(raw).digest()
    assert digest not in hashes,key
    hashes.add(digest)
    with wave.open(str(path),'rb') as f:
        assert (f.getnchannels(),f.getsampwidth(),f.getframerate())==(1,2,24000),key
        frames=f.getnframes()
        samples=np.frombuffer(f.readframes(frames),'<i2')/32768.
        assert len(samples)==frames and max(samples.max(),-samples.min())<.95,key
        assert abs(samples[0]-samples[-1])<.01, key
        if key in beds:
            assert frames==beds[key]*24000 and abs(np.std(samples)-.075)<.0001,key
        else:
            assert .4999<=np.max(np.abs(samples))<=.5001 and np.std(samples)>.014,key
print(f'{len(keys)} unique WAV files and GUIDs, {len(beds)} loops, lengths, seam and headroom verified')

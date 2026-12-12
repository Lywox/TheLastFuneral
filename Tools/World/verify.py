"""Standalone format and route checks. Python 3, no third-party modules."""
from pathlib import Path
from struct import unpack, iter_unpack
import math
import json

here = Path(__file__).resolve().parent
assets = here.parents[1]/"Assets/_TheLastFuneral/World"
data = assets/"Resources/Midnight.bytes"
audit = json.loads((here/"audit.json").read_text())
with data.open('rb') as f:
    def integer():
        return unpack('<i',f.read(4))[0]
    lights = [unpack('<3f',f.read(12)) for _ in range(integer())]
    assert 0<len(lights)<=24
    trunks = [unpack('<6f',f.read(24)) for _ in range(integer())]
    # Check 1.75 m radius swept along the three lanes and the south approach.
    for x,y,z,w,h,d in trunks:
        assert all(abs(x-lane) > 1.75+w/2 or z > 12+d/2+1.75 or z < -10-d/2-1.75
                   for lane in (-5,0,5))
    n = integer()
    assert n==3*sum(o["triangles"] for o in audit.values())
    mesh = f.read()
    assert len(mesh)==n*16
    for x,y,z,r,g,b,a in iter_unpack('<3f4B',mesh):
        assert all(math.isfinite(c) for c in (x,y,z)) and a in (0,255)
for item in [assets,*assets.rglob('*')]:
    if item.suffix!='.meta': assert Path(str(item)+'.meta').exists()
print("OK:",n//3,"triangles,",len(trunks),"trunks,",len(lights),"lamps, lane clearances, Unity sidecars")

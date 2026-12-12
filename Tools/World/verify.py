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
    assert 24<len(lights)<200
    trunks = [unpack('<6f',f.read(24)) for _ in range(integer())]
    groups=integer()
    assert groups==len(audit)
    n=0
    for district in audit.values():
        count=integer()
        assert count==3*district["triangles"]
        n+=count
        for x,y,z,r,g,b,a in iter_unpack('<3f4B',f.read(count*16)):
            assert all(math.isfinite(c) for c in (x,y,z)) and a in (0,128,255)
    assert not f.read()
def height(x,z):
    return max(-3.25,min(0,(abs(z-37)-10)*.5)) if abs(x)<4 else 0
def obstacles(x,z,r):
    floor=height(x,z)
    return [box for box in trunks if abs(box[0]-x)<box[3]*.5+r and abs(box[2]-z)<box[5]*.5+r
            and box[1]-box[4]*.5<floor+2.14 and box[1]+box[4]*.5>floor+.19]
stops=[(-30,-22),(-21,-22),(30,-22),(21,-22),(0,-30),(0,37),(30,15),(12,39),(0,-40)]
plots=[(x,7) for x in (-22,-12,-5,0,5,12,22)]+[(-22,-7),(22,-7)]
for x,z in plots+stops:
    assert not obstacles(x,z,.86),(x,z,obstacles(x,z,.86))
    if (x,z) in plots:
        for t in (-1,1):
            assert not obstacles(x,z+t,.86),(x,z+t,obstacles(x,z+t,.86))
# Sample 1.5m wide carrying routes at quarter-metre intervals.
for h in (-10.5,0,10.5):
    for j in range(-172,173):
        assert not obstacles(j/4,h,.745),(j/4,h,obstacles(j/4,h,.745))
for x in (-12,12):
    for j in range(42,160):
        assert not obstacles(x,j/4,.735),(x,j/4,obstacles(x,j/4,.735))
for j in range(108,192):
    assert not obstacles(0,j/4,.82),(j/4,obstacles(0,j/4,.82))
for x in (-30,-21,21,30):
    for j in range(-100,-62):
        assert not obstacles(x,j/4,.89),(x,j/4,obstacles(x,j/4,.89))
# All eight houses have a clear centre corridor, even at the two door frames.
for side in (-1,1):
    for x,z,lane in ((41,-21,-10.5),(41,17,10.5),(30,30,23.6),(21,32,23.6)):
        x*=side
        for j in range(81):
            for y in (z-4+8*j/80,lane+(z-lane)*j/80):
                assert not obstacles(x,y,.88),(x,y,obstacles(x,y,.88))
        for dx in (-1.65,1.91):
            for dz in (-1.64,1.65):
                assert not obstacles(x+dx,z+dz,.37)
    for j in range(-42,96):
        assert not obstacles(side*22,j/4,1.12)
    for j in range(84,121):
        assert not obstacles(side*j/4,23.6,1.12)
for j in range(68):
    assert not obstacles(0,j/4,.72)
for item in [assets,*assets.rglob('*')]:
    if item.suffix!='.meta': assert Path(str(item)+'.meta').exists()
print("OK:",n//3,"triangles,",len(trunks),"obstacles,",len(lights),"lamps, 9 plots, 9 district stops, 8 house calls, lane clearances, Unity sidecars")

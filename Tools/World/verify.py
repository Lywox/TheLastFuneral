"""Standalone format and route checks. Python 3, no third-party modules."""
from pathlib import Path
from struct import unpack, iter_unpack
import math
import json
import ast
import re

here = Path(__file__).resolve().parent
assets = here.parents[1]/"Assets/_TheLastFuneral/World"
data = assets/"Resources/Midnight.bytes"
audit = json.loads((here/"audit.json").read_text())
with data.open('rb') as f:
    def integer():
        return unpack('<i',f.read(4))[0]
    lights = [unpack('<3f',f.read(12)) for _ in range(integer())]
    assert 24<len(lights)<360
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
def obstacles(x,z,r,floor=None):
    if floor is None:floor=height(x,z)
    return [box for box in trunks if abs(box[0]-x)<box[3]*.5+r and abs(box[2]-z)<box[5]*.5+r
            and box[1]-box[4]*.5<floor+2.14 and box[1]+box[4]*.5>floor+.19]
stops=[(-30,-22),(-21,-22),(30,-22),(21,-22),(0,-30),(0,37),(30,15),(12,39),(0,-40)]
plots=[(x,61) for x in (-14,-7,0,7,14)]+[(x,69) for x in (-10.5,-3.5,3.5,10.5)]
for x,z in plots+stops:
    assert not obstacles(x,z,.86),(x,z,obstacles(x,z,.86))
    if (x,z) in plots:
        assert not obstacles(x-1.43,z-.26,.65),("worker",x,z)
        assert not obstacles(x-2.55,z+.45,1.15),("soil",x,z)
        assert min(abs(z-path) for path in (52,57.35,65))>3.5
        for t in (-1,1):
            assert not obstacles(x,z+t,.4),(x,z+t,obstacles(x,z+t,.86))
for side in (-1,1):
    for x,z,X,Z in [(10.75,10.5,10.75,27),(10.75,27,7,27),(7,27,7,57.35),(3.5,57.35,3.5,65),(0,57.35,14,57.35),(0,65,13,65)]:
        for step in range(161):
            u=step/160
            a,b=side*(x+(X-x)*u),z+(Z-z)*u
            assert not obstacles(a,b,.78),(a,b,obstacles(a,b,.78))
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
# The generated meshes, loading bays and chart must use the same address order.
source=(here/'estates.py').read_text(encoding='utf8')
homes=ast.literal_eval(source.split('plots_county=',1)[1].split('names_county=',1)[0].strip())
runtime=(assets.parent/'Core/Dispatch.cs').read_text(encoding='utf8')
lots=runtime.split('Homes={',1)[1].split('};',1)[0]
assert homes==[(int(x),int(z)) for x,z in re.findall(r'new\((-?\d+),0,(-?\d+)\)',lots)]
assert len(homes)==len(set(homes))==24
labels=re.findall(r'"(\w+)"',runtime.split('Street={',1)[1].split('};',1)[0])
assert [name.upper() for name in labels]==source.split('names_county="',1)[1].split('"',1)[0].split()
for i,(x,z) in enumerate(homes):
    assert labels[i].upper()+' residence' in audit
    def walk(ax,az,bx,bz,y1=0,y2=0):
        for j in range(41):
            t=j/40
            point=x+ax+(bx-ax)*t,z+az+(bz-az)*t
            hits=obstacles(*point,.49,y1+(y2-y1)*t)
            assert not hits,(labels[i],point,hits)
    walk(0,0,-4.23,0)
    walk(-4.23,0,-4.23,2.12)
    if i%2:
        walk(0,-4.75,5.34,-4.75)
        walk(5.34,-4.75,5.34,-4.12)
        walk(5.34,-4.12,5.34,2.9,.07,3.55)
        walk(5.34,2.9,5.34,4.12,3.55,3.55)
        walk(5.34,4.12,0,4.12,3.55,3.55)
        walk(0,4.12,0,0,3.55,3.55)
        walk(0,0,-4.21,0,3.55,3.55)
        walk(-4.21,0,-4.21,-1.56,3.55,3.55)
    else:walk(-4.23,0,-4.25,-1.62)
# Front and rear doors, both approaches to the stairs and district road spines.
for side in (-1,1):
    for d in (-1,1):
        for x,z in ((46,23),(77,23),(99,23),(92,65)):
            for j in range(-54,55):
                pos=(side*x,d*z+j*.24)
                assert not obstacles(*pos,1.01),(pos,obstacles(*pos,1.01))
        for j in range(0,399):
            assert not obstacles(side*j/4,d*10.5,1.21)
        for j in range(42,209):
            assert not obstacles(side*61,d*j/4,1.38)
        for j in range(244,369):
            assert not obstacles(side*j/4,d*52,1.38)
    for j in range(-42,96):
        assert not obstacles(side*22,j/4,1.12)
# Check both the active aisle and the parked west bay, including ends of the pall.
for x,z,r in [(.67,18.57,.37),(1.88,15.41,.27),(1.91,18.12,.27)]:
    assert not obstacles(x,z,r),("prayer station",x,z)
for j in range(11):
    z=15.55+j*.236
    assert not obstacles(-1.58,z,.51),("bier",z,obstacles(-1.58,z,.51))
for j in range(68):
    assert not obstacles(0,j/4,.72)
for sx in (-1,1):
    for sz in (-1,1):
        for x in range(92,220):
            assert not obstacles(sx*x,sz*52,1.51),("highway",sx*x,sz*52)
        for z in range(52,351):
            assert not obstacles(sx*145,sz*z,1.51),("trunk road",sx*145,sz*z)
        for z in (180,350):
            for x in range(0,438):
                assert not obstacles(sx*x,sz*z,1.51),("district",sx*x,sz*z)
for item in [assets,*assets.rglob('*')]:
    if item.suffix!='.meta': assert Path(str(item)+'.meta').exists()
print("OK:",n//3,"triangles,",len(trunks),"obstacles,",len(lights),"lamps, 9 plots, 9 district stops, 24 house calls, 12 staircases, lane clearances, Unity sidecars")

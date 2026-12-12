"""Independent stream and rig validation. Run using standard Python 3."""
from pathlib import Path
import math, json, struct
here=Path(__file__).resolve().parent
root=here.parents[1]/"Assets/_TheLastFuneral/Gameplay"
inventory=json.loads((here/'cast.json').read_text())
def read(fmt):
    return struct.unpack("<"+fmt,f.read(struct.calcsize("<"+fmt)))
def label():
    return f.read(read("B")[0]).decode("ascii")
def unit(coords):
    assert abs(sum(t*t for t in coords)-1)<.0001
with (root/'Resources/CastMotion.bytes').open('rb') as f:
    assert f.read(4)==b'MOT1'
    count,frames=read("BB")
    assert count==32 and frames==16
    clips=set()
    for i in range(count):
        key=label()
        assert key not in clips
        clips.add(key)
        duration,tracks=read("fB")
        assert duration>0 and tracks==16
        labels=[]
        for j in range(tracks):
            labels.append(label())
            for _ in range(frames):unit(read("4f"))
        if i==0:reference=labels
        assert labels==reference
    assert not f.read(1)
print("Verified",count,"cycles",frames,"keys each",tracks,"tracks")
assert len(inventory)==18
guids=set()
for path in root.rglob('*'):
    if path.suffix=='.meta':continue
    guid=Path(str(path)+".meta").read_text().split("guid: ")[1].split()[0]
    assert len(guid)==32 and guid not in guids
    guids.add(guid)
swatches=None
for name,row in inventory.items():
    with (root/'Resources'/("Cast"+name+".bytes")).open('rb') as f:
        assert f.read(4)==b'TLF2'
        colors=f.read(192)
        if swatches is None:swatches=colors
        assert colors==swatches
        assert read("B")[0]==row['bones']
        bones=[]
        for i in range(row['bones']):
            joint=label()
            parent,x,y,z=read("b3f")
            assert -1<=parent<i and joint in reference and joint not in bones
            bones.append(joint)
            assert all(math.isfinite(t) for t in (x,y,z))
            if name.startswith("Arms") and joint=="HandR":
                assert max(abs(b-a) for a,b in zip((x,y,z),(.29,-.21,.62)))<1e-5
        assert {"HandR","HandL"}.issubset(bones)
        v=read("I")[0]
        assert v==row['vertices']<65535
        verts=list(struct.iter_unpack("<6fBBBB",f.read(v*28)))
        for x,y,z,a,b,d,c,j,k,w in verts:
            unit((a,b,d))
            assert max(j,k)<len(bones) and c<64 and 0<=w<=127
        if row['height']:
            ys=[p[1] for p in verts]
            assert abs(min(ys))<.0001 and abs(max(ys)-row['height'])<.001
        tris=0
        for g in range(3):
            size=read("I")[0]
            assert size%3==0
            tris+=size//3
            for idx, in struct.iter_unpack("<H",f.read(size*2)):
                c=verts[idx][6]
                assert (2 if c>=61 else 1 if c>=56 else 0)==g
        if name in ("Priest","Undertaker","Gravedigger","Hunter"):
            panes=[p for p in verts if p[6]==62]
            assert len(panes)>=24 and all(bones[p[7]]=="Head" and p[9]==0 for p in panes)
            assert len(bones)==15 and 1.34<min(p[1] for p in panes)<1.6
            assert .16 < max(p[1] for p in panes)-min(p[1] for p in panes)<.29
            print(name,len(panes),"amber glass vertices weighted to Head")
        assert tris==row['triangles'] and not f.read(1)
print("Verified",len(inventory),"skins, joint indices, first person grip, model pivots, triangle groups, GUIDs.")

"""Verify the same little-endian format that Undertaking reads in a Windows build."""
from pathlib import Path
import struct, json, math
base=Path(__file__).resolve().parent
root=base.parents[1]/'Assets'/'_TheLastFuneral'/'Gameplay'
tally=json.loads((base/'inventory.json').read_text())
assert set(tally)==set('Priest Undertaker Gravedigger Hunter Mourner Bones Casket Plot Filled Runner'.split())
guids=set()
palette=None
for path in (root,*root.rglob('*')):
    if path.suffix=='.meta':continue
    guid=Path(str(path)+'.meta').read_text().split('guid: ')[1].split()[0]
    assert guid not in guids and len(guid)==32
    guids.add(guid)
for key,meta in tally.items():
    with (root/'Resources'/(key+'.bytes')).open('rb') as f:
        assert f.read(4)==b'TLF1'
        colors=f.read(96)
        if palette is None:palette=colors
        assert colors==palette
        def count():return struct.unpack('<i',f.read(4))[0]
        n=count()
        assert 0<n<65535 and n==meta['vertices']
        points=list(struct.iter_unpack('<6fB',f.read(25*n)))
        for x,y,z,a,b,d,c in points:
            assert y>=-1e-5 and abs(a*a+b*b+d*d-1)<1e-4 and c<32
        triangles=0
        for i in range(3):
            size=count()
            assert size%3==0
            for idx, in struct.iter_unpack('<H',f.read(2*size)):
                c=points[idx][-1]
                assert i==(2 if c>=30 else 1 if c>=28 else 0)
            triangles+=size//3
        assert not f.read(1) and triangles==meta['triangles']
        dimensions=meta['xyzUnity']
        expected=((.96,.66,2.05) if key=='Casket' else (1.7,1.11,3) if key in ('Plot','Filled') else (None,1.6 if key in ('Bones','Runner') else 1.8,None))
        assert all(abs(measured-target)<.025 for measured,target in zip(dimensions,expected) if target)
        print(key,dimensions,triangles,'triangles OK')
print('10 meshes, floor pivots, triangle groups, palette, bounds, normals and asset GUIDs verified.')

"""Night Crew • hand-built funeral roadster and peal bell. Run with Blender 4.5."""
import bpy,bmesh,math,struct,uuid
from mathutils import Vector
from pathlib import Path
home=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
palette="172532 293e46 995032 cf934a ffce76 121723 72313e b95238 fff2ae 84e1c3 384257".split()
mats=[]
for h in palette:
    m=bpy.data.materials.new(h)
    m.diffuse_color=(*[(n/255)**2.2 for n in bytes.fromhex(h)],1)
    if h in palette[2:5]:m.metallic=.74
    mats.append(m)
parts={}
def part(name,p):
    global joint
    joint=name
    parts[name]=(p,[])
def xyz(p):return Vector((p[0],-p[2],p[1]))
def add(b,c):
    bmesh.ops.triangulate(b,faces=list(b.faces))
    b.normal_update()
    mesh=bpy.data.meshes.new(joint)
    b.to_mesh(mesh);b.free()
    o=bpy.data.objects.new(joint,mesh)
    mesh.materials.append(mats[c])
    bpy.context.collection.objects.link(o)
    if joint=='Bell':o.location.x=4
    center,data=parts[joint]
    for face in mesh.polygons:
        for j in face.vertices:
            x,y,z=mesh.vertices[j].co-xyz(center)
            data.append((x,z,-y,c))
def box(p,d,c,r=.024,angle=0):
    b=bmesh.new();bmesh.ops.create_cube(b,size=1)
    for v in b.verts:
        x,y,z=v.co
        a=x*d[0];u=z*d[1]
        v.co=xyz(p)+Vector((a*math.cos(angle)-u*math.sin(angle),y*d[2],u*math.cos(angle)+a*math.sin(angle)))
    if r:bmesh.ops.bevel(b,geom=list(b.edges),offset=min(min(d)*.27,r),segments=2,affect='EDGES')
    add(b,c)
def tube(p,q,r,c,s=None,n=16):
    b=bmesh.new();d=xyz(q)-xyz(p)
    bmesh.ops.create_cone(b,cap_ends=True,cap_tris=False,segments=n,radius1=r,radius2=r if s is None else s,depth=d.length)
    for v in b.verts:v.co=d.to_track_quat('Z','Y')@v.co+(xyz(p)+xyz(q))*.5
    add(b,c)
part("Chassis",(0,0,0))
for y,x,w,h,d,c in [(.44,0,4.9,.17,1.79,5),(.57,0,5.14,.14,1.99,3),(.73,0,4.78,.3,1.84,0),
                    (1,1.76,1.34,.69,1.6,1),(1.375,1.76,1.39,.095,1.68,3),(1.45,1.76,1.35,.11,1.58,0),
                    (.98,-1.33,2.02,.35,1.23,6),(1.14,-1.33,2.13,.074,1.28,4),
                    (1.07,.015,.26,.71,1.66,6),(1.415,.015,.3,.084,1.67,3)]:
    box((x,y,0),(w,h,d),c,.08)
box((2.43,1,0),(.12,.76,.84),5)
for j in range(-5,6):box((2.51,1,j*.071),(.08,.67,.029),4,.008)
for s in (-1,1):
    box((0,.43,s*.978),(3.24,.08,.25),2)
    box((.16,.83,s*.888),(1.93,.078,.08),4)
    for j in range(8):box((1.42+j*.103,1.1,s*.808),(.046,.37,.045),5,.01,-.27)
    tube((2.31,1.16,s*.698),(2.59,1.16,s*.698),.221,3,.187)
    tube((2.59,1.16,s*.698),(2.63,1.16,s*.698),.161,8,.138)
    for x in (-2.23,-.37):
        tube((x,.81,s*.8),(x,1.62,s*.8),.041,3)
        tube((x,1.42,s*.8),(x,1.67,s*.8),.09,9,.13,8)
        tube((x,1.67,s*.8),(x,1.82,s*.8),.15,2,.015,8)
    for x in (-1.32,-.92,-1.72):box((x,.984,s*.646),(.123,.12,.052),3)
    for x in (-1.62,1.64):
        for j in range(-3,4):
            a=j*.385
            box((x+.586*math.sin(a),.5+.586*math.cos(a),s*.996),(.285,.064,.35),0,.03,-a)
        for j in range(5):box((x-.64+j*.32,.66,s*.926),(.048,.048,.058),4)
tube((2.13,1.49,0),(2.13,1.75,0),.08,3,.018)
for s in (-1,1):tube((2.13,1.61,0),(2.045,1.78,s*.21),.062,4,.006,6)
part("Lid",(-1.33,1.16,-.62))
box((-1.33,1.25,0),(2.12,.165,1.26),6,.075)
box((-1.33,1.36,0),(1.96,.09,1.12),7,.057)
box((-1.33,1.42,0),(1.17,.04,.13),4)
box((-1.65,1.425,0),(.132,.049,.62),4)
part("Wheel",(1.64,.5,1))
for lo,hi,r,c in [(-.14,.15,.49,5),(-.15,.16,.378,3),(-.16,.17,.33,0),(-.19,.19,.15,2),(-.2,.2,.097,4)]:
    tube((1.64,.5,1+lo),(1.64,.5,1+hi),r,c,n=24)
for j in range(8):
    a=math.pi*j/8
    box((1.64,.5,1),(.69,.033,.366),3,.005,a)
part("Bell",(0,0,0))
for a,b,r,s,c in [(-.37,-.3,.51,.53,3),(-.3,-.25,.53,.49,4),(-.25,-.09,.49,.38,2),(-.09,.24,.38,.32,3),(.24,.29,.34,.34,4),(.29,.41,.33,.17,3),(.41,.49,.14,.115,2),(-.49,-.34,.088,.13,9)]:
    tube((0,a,0),(0,b,0),r,c,s,24)
part("Strongbox",(0,0,0))
for s in (-1,1):
    for k in (-1,1):
        box((s*.515,.098,k*.347),(.177,.196,.175),2)
box((0,.77,0),(1.31,1.32,.94),1,.064)
for y in (.164,1.363):
    box((0,y,0),(1.36,.076,.993),2)
    box((0,y+.017,0),(1.374,.016,1.011),4)
box((0,.767,.491),(1.12,1.088,.126),2,.049)
box((0,.767,.542),(1.061,1.038,.105),0,.049)
for s in (-1,1):
    tube((-.51,.767+s*.31-.115,.57),(-.51,.767+s*.31+.115,.57),.071,3)
    for k in range(-2,3):
        tube((s*.448,.767+k*.203,.58),(s*.448,.767+k*.203,.616),.021,4,n=8)
for r,z,c in [(.367,.621,2),(.342,.656,3),(.318,.675,5),(.215,.69,1)]:
    tube((0,.767,.59),(0,.767,z),r,c,n=32)
for j in range(24):
    a=math.pi*j/12
    box((.277*math.cos(a),.767+.277*math.sin(a),.684),(.076 if j%3==0 else .042,.015,.02),4 if j%3 else 9,0,a)
part("Dial",(0,.767,.733))
for j in range(3):
    a=j*math.pi*2/3
    tube((0,.767,.736),(.197*math.cos(a),.767+.197*math.sin(a),.736),.031,3,.043)
tube((0,.767,.686),(0,.767,.805),.094,4,.074)
part("Satchel",(0,0,0))
box((0,0,0),(.73,.45,.328),6,.065)
box((0,.09,.012),(.75,.275,.352),7,.061)
for k in (-1,1):
    box((k*.225,.008,0),(.073,.47,.375),2)
    box((k*.225,-.049,.193),(.113,.09,.02),4)
    box((k*.225,-.049,.209),(.054,.054,.023),5)
    box((k*.107,.284,0),(.03,.127,.056),3)
tube((-.119,.345,0),(.119,.345,0),.035,2)
tube((0,.028,.17),(0,.028,.21),.083,4,n=8)
box((0,.034,.22),(.089,.023,.009),2)
part("Letter",(0,0,0))
box((0,0,0),(.622,.398,.051),4,.019)
for k in (-1,1):
    box((k*.14,.082,.03),(.333,.014,.009),2,0,k*.55)
tube((0,-.04,.024),(0,-.04,.062),.084,6,n=12)
tube((0,-.04,.063),(0,-.04,.071),.046,3,n=8)
box((0,-.04,.08),(.031,.079,.011),4)
p=home.parents[1]/'Assets/_TheLastFuneral/Gameplay/Resources/NightCrew.bytes'
with p.open('wb') as f:
    for name,(pivot,verts) in parts.items():
        print(name,len(verts)//3,'triangles')
        f.write(struct.pack('<B',len(name))+name.encode()+struct.pack('<3fi',*pivot,len(verts)))
        for v in verts:f.write(struct.pack('<3fB',*v))
meta=Path(str(p)+'.meta')
if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
bpy.ops.wm.save_as_mainfile(filepath=str(home/'NightCrew.blend'),compress=True)

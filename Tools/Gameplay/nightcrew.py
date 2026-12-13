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
    if 'Gurney' in parts:o.location.x=7+(len(parts)-1-list(parts).index('Gurney'))*2.25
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
                    (1,2.035,.79,.69,1.6,1),(1.375,2.035,.84,.095,1.68,3),(1.45,2.035,.79,.11,1.58,0),
                    (.98,-1.33,2.02,.35,1.23,6),(1.14,-1.33,2.13,.074,1.28,4),
                    (1.28,-.285,.085,.87,1.88,0),(1.745,-.285,.105,.063,1.91,3)]:
    box((x,y,0),(w,h,d),c,.08)
box((2.43,1,0),(.12,.76,.84),5)
for j in range(-5,6):box((2.51,1,j*.071),(.08,.67,.029),4,.008)
for s in (-1,1):
    box((0,.43,s*.978),(3.24,.08,.25),2)
    box((.16,.83,s*.888),(1.93,.078,.08),4)
    for j in range(8):box((1.76+j*.079,1.1,s*.808),(.046,.37,.045),5,.01,-.27)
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
# Four fitted seats. Coach local X points forward. Local +Z is the left side.
for row,x in enumerate((1.08,.055)):
    for side in (-1,1):
        z=.485*side
        box((x,1.015,z),(.66,.27,.81),0,.06)
        box((x,1.163,z),(.68,.067,.826),3,.025)
        box((x,1.24,z),(.655,.155,.803),6,.067)
        box((x-.30,1.54,z),(.139,.678,.803),2,.041,.085)
        box((x-.24,1.546,z),(.116,.645,.768),6,.048,.085)
        for band in range(-2,3):
            box((x-.18,1.56,z+band*.134),(.028,.522,.107),7,.013,.085)
        for r in (-1,1):
            tube((x-.12,1.08,z+r*.38),(x-.12,1.42,z+r*.38),.021,3,n=8)
            box((x-.045,1.44,z+r*.38),(.335,.058,.057),2)
        box((x,1.015,side*.925),(.89,.295,.088),1)
        box((x,1.17,side*.925),(.90,.042,.10),3)
        box((x+.19,1.028,side*.989),(.166,.05,.04),4)
# Brass three-spoke wheel and a pair of gauges over the shortened hood.
hub=Vector((1.50,1.665,.485))
tube((1.83,1.31,.485),hub,.055,0)
def rim(a):
    return hub+Vector((math.cos(a)*.082,math.cos(a)*.195,math.sin(a)*.211))
for j in range(18):
    tube(rim(j*math.tau/18),rim((j+1)*math.tau/18),.022,2,n=8)
    if j%6==0:tube(hub,rim(j*math.tau/18),.015,3,n=8)
tube(hub-Vector((.042,0,0)),hub,.046,4)
for z in (.22,.72):tube((1.68,1.435,z),(1.62,1.5,z),.081,3)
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
# Mobile trestle, brass rail handles and a detachable field coffin. Long axis is Z.
part("Gurney",(0,0,0))
box((0,.768,0),(.85,.097,2.04),1)
box((0,.853,0),(.76,.116,1.98),6,.075)
box((0,.942,.724),(.64,.114,.352),4,.048)
for s in (-1,1):
    tube((s*.366,.844,-1.32),(s*.366,.844,1.32),.041,3)
    tube((s*.29,.206,-.81),(s*.29,.206,.81),.034,2)
    for d in (-1,1):
        tube((s*.29,.2,d*.76),(s*.352,.731,-d*.76),.043,3)
        tube((s*.366,.844,d*1.02),(s*.366,.844,d*1.34),.054,0)
        tube((s*.32,.14,d*.75),(s*.32,.29,d*.75),.046,2)
        tube((s*.28,.14,d*.75),(s*.37,.14,d*.75),.143,5)
        tube((s*.37,.14,d*.75),(s*.39,.14,d*.75),.074,4)
    tube((s*.3,.463,0),(s*.369,.463,0),.078,4)
    tube((-.341,.231,s*.72),(.341,.231,s*.72),.034,3)
part("Pall",(0,0,0))
for w,y,h,c in ((.88,.05,.1,3),(.82,.245,.32,6),(.9,.445,.09,4),(.835,.53,.108,0),(.7,.6,.05,1)):
    box((0,y,0),(w,h,2+w-.86),c)
for s in (-1,1):
    for d in (-1,1):
        tube((s*.469,.23,d*.352),(s*.469,.23,d*.797),.035,4)
        for z in (.35,.8):tube((s*.405,.23,d*z),(s*.47,.23,d*z),.033,2)
    box((0,.645,s*.643),(.79,.045,.085),3)
box((0,.66,.188),(.067,.05,.49),4)
box((0,.66,.245),(.284,.05,.077),4)

part("Organ",(0,0,0))
for size,y,c in [((2.42,.17,.98),.11,2),((2.21,1.15,.74),.76,6),((2.35,.18,.81),1.43,3),((2.31,.1,.8),1.555,0)]:
    box((0,y,0),size,c)
for j in range(-5,6):
    x=j*.19;h=1.92+.252*abs(j)
    tube((x,1.55,0),(x,h,0),.085,3)
    tube((x,h-.07,0),(x,h+.02,0),.098,4)
    box((x,1.7,-.084),(.091,.09,.031),5,.003)
    box((x,1.105,-.53),(.18,.075,.41),8 if j%3==0 else 4)
    if j%3:box((x-.09,1.156,-.459),(.081,.06,.281),5)
for j in (-1,0,1):
    x=.62*j
    box((x,.599,-.394),(.55,.69,.121),2)
    for k in range(5):box((x,.386+k*.102,-.473),(.412,.062,.076),1)
    tube((x,1.316,-.351),(x,1.316,-.479),.083,(9,7,8)[j+1])
part("Cap",(0,0,0))
tube((0,0,0),(0,.08,0),.249,5,.26)
tube((0,.072,0),(0,.172,0),.255,1,.309)
tube((0,.024,0),(0,.047,0),.26,4)
tube((0,.103,.257),(0,.103,.291),.056,4,n=8)
box((0,.009,.201),(.392,.029,.29),0)
part("Ticket",(0,0,0))
box((0,0,0),(.63,.394,.041),4)
for x in (-.244,.244):box((x,0,0),(.031,.36,.057),6)
for y in (-.08,0,.08):box((0,y,0),(.34 if y==0 else .22,.035,.061),2)
part("Football",(0,0,0))
for j in range(10):
    a,b=[math.pi*(k/10-.5) for k in (j,j+1)]
    tube((0,.29*math.sin(a),0),(0,.29*math.sin(b),0),.29*math.cos(a),4 if 1<j<8 else 5,.29*math.cos(b))
for j in range(6):
    x,z=math.cos(j*math.pi/3),math.sin(j*math.pi/3)
    tube((x*.24,0,z*.24),(x*.298,0,z*.298),.136,0,.083,5)
part("Camera",(0,0,0))
box((0,0,0),(.55,.351,.199),0)
box((0,.138,0),(.561,.082,.215),3)
box((-.133,.24,0),(.176,.16,.15),1)
box((-.133,.24,.081),(.132,.12,.029),8)
for j in range(3):tube((0,0,.09+j*.063),(0,0,.158+j*.063),.149-j*.027,[2,5,9][j])
part("Mic",(0,0,0))
tube((0,-.32,0),(0,.096,0),.059,0,.091)
tube((0,.062,0),(0,.35,0),.154,3,.147)
for j in range(5):tube((0,.087+j*.052,0),(0,.107+j*.052,0),.159,5)
part("Clock",(0,0,0))
tube((0,0,-.09),(0,0,.08),.318,2)
tube((0,0,.08),(0,0,.096),.274,8)
for j in range(12):
    a=j*math.pi/6
    box((.235*math.cos(a),.235*math.sin(a),.112),(.061,.018,.027),1,0,a)
box((0,.085,.143),(.019,.21,.031),5)
box((.056,0,.148),(.154,.029,.036),5)
part("Key",(0,0,0))
tube((0,-.33,0),(0,.16,0),.043,4)
for y in (-.19,-.29):box((.07,y,0),(.169,.052,.078),3)
tube((0,.17,-.036),(0,.17,.036),.156,4,n=8)
tube((0,.17,-.042),(0,.17,.042),.083,1,n=8)
part("Topper",(0,0,0))
tube((0,0,0),(0,.042,0),.378,1)
tube((0,.042,0),(0,.398,0),.229,0,.274)
tube((0,.057,0),(0,.148,0),.247,7)
tube((0,.389,0),(0,.42,0),.297,1)
part("Fiddle",(0,0,0))
for y,r in ((-.194,.194),(.027,.14)):
    tube((0,y,-.073),(0,y,.071),r,2,n=10)
    tube((0,y,.071),(0,y,.092),r*.91,3,n=10)
box((0,.219,0),(.119,.551,.088),1)
for x in (-.025,.025):box((x,.087,.109),(.011,.632,.018),4)
for y in (.31,.4):box((0,y,0),(.229,.035,.065),3)
import json
report={}
for key,(pivot,vs) in parts.items():
    assert 0<len(vs)<65535 and len(vs)%3==0 and all(math.isfinite(x) for v in vs for x in v)
    report[key]=dict(triangles=len(vs)//3,bounds=[[round(f(col),4) for col in list(zip(*vs))[:3]] for f in (min,max)])
(home/'NightCrew.json').write_text(json.dumps(report,indent=2)+'\n')
p=home.parents[1]/'Assets/_TheLastFuneral/Gameplay/Resources/NightCrew.bytes'
with p.open('wb') as f:
    for name,(pivot,verts) in parts.items():
        print(name,len(verts)//3,'triangles')
        f.write(struct.pack('<B',len(name))+name.encode()+struct.pack('<3fi',*pivot,len(verts)))
        for v in verts:f.write(struct.pack('<3fB',*v))
meta=Path(str(p)+'.meta')
if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
bpy.ops.wm.save_as_mainfile(filepath=str(home/'NightCrew.blend'),compress=True)

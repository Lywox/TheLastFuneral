"""Run from project root using Blender -b --factory-startup -P Tools/Gameplay/parade.py."""
import bpy, math, random, struct, hashlib, json
from pathlib import Path
from mathutils import Vector, Quaternion
from math import sin,cos,tau

base=Path(__file__).resolve().parent
out=base.parents[1]/'Assets'/'_TheLastFuneral'/'Gameplay'/'Resources'
out.mkdir(exist_ok=True,parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
rng=random.Random(195)
palette='181624 293045 434863 645269 9b5942 ca7453 f1a477 f7be8d 572f34 784339 b15e3b dc8655 6a8568 437373 25474f 7e3241 b8493d 294c77 e9d9af fff3d1 abb5ac 687786 435063 524039 755744 90674a 56804e 92af57 dfa33f ffdb7a 90ffcd e0ffed'.split()
ink,mid,light,violet,blush,darkskin,skin,peach,mahogany,brown,oak,honey,sage,teal,forest,wine,red,blue,bone,white,silver,rock,shade,dirt,earth,sand,leaf,lime,gold,shine,mint,spark=range(32)
mats=[]
for col in palette:
    m=bpy.data.materials.new('Finish_'+col)
    m.diffuse_color=(*[(int(col[i:i+2],16)/255)**2.2 for i in (0,2,4)],1)
    mats.append(m)

def shape(points,faces,color,soft=False):
    off=len(verts)
    verts.extend(points)
    for face in faces:
        polys.append(tuple(off+i for i in face))
        colors.append(color)
        smooth.append(soft)

def ring(p,layers,c,sides=16,soft=False,tilt=0,axis=None,outline=None):
    pts=[]; faces=[]
    outline=outline or [(cos(tau*i/sides),sin(tau*i/sides)) for i in range(sides)]
    n=len(outline)
    q=axis or Quaternion((0,1,0),tilt)
    for j,(z,x,y) in enumerate(layers):
        pts.extend([Vector(p)+q@Vector((u*x,v*y,z)) for u,v in outline])
        if j:
            for i in range(n):
                a=(j-1)*n+i; b=(j-1)*n+(i+1)%n
                faces.append((a,b,b+n,a+n))
    faces.extend([tuple(reversed(range(n))),tuple(range(len(pts)-n,len(pts)))])
    shape(pts,faces,c,soft)

def ball(p,r,c,tilt=0,n=12):
    x,y,z=r if isinstance(r,tuple) else (r,r,r)
    angles=[(k/8-.5)*math.pi*.95 for k in range(9)]
    ring(p,[(z*sin(a),x*cos(a),y*cos(a)) for a in angles],c,n,True,tilt)

def box(p,size,c,tilt=0,b=.01):
    x,y,z=(v*.5 for v in size)
    b=min(b,x*.4,y*.4,z*.4)
    ring(p,[(-z,x-b,y-b),(-z+b,x,y),(z-b,x,y),(z,x-b,y-b)],c,tilt=tilt,
         outline=[(1,.87),(.87,1),(-.87,1),(-1,.87),(-1,-.87),(-.87,-1),(.87,-1),(1,-.87)])
def rod(p,q,r,c,end=None,n=10):
    d=Vector(q)-Vector(p)
    t=end or r
    ring(p,[(0,r,r),(d.length,t,t)],c,n,axis=d.to_track_quat('Z','Y'))

def hat(z,s,angle=0):
    def stack(layers,color):
        ring((0,0,z),[(s*h,s*r,s*r*.86) for h,r in layers],color,20,tilt=angle)
    stack([(0,.31),(.013,.33),(.038,.31)],mid)
    stack([(.03,.22),(.22,.243),(.245,.233)],ink)
    stack([(.032,.224),(.105,.233)],wine)
    stack([(.095,.233),(.104,.234)],gold)
    stack([(.23,.249),(.247,.249)],light)
def bow(y,z):
    for i in [-1,1]:
        rod((0,y,z),(i*.116,y,z+i*.012),.021,wine,.07,6)
    ball((0,y-.036,z),.038,red)
def badge(x,y,z,s):
    box((x,y,z),(.125*s,.03*s,.125*s),gold,.785)
    box((x,y-.02,z),(.065*s,.03*s,.065*s),teal,.785)
def person(key):
    priest=key=='Priest'; mourn=key=='Mourner'; undertaker=key=='Undertaker'; hunter=key=='Hunter'
    cloth,trim,flesh,hair={'Priest':(mid,gold,skin,silver),'Mourner':(ink,violet,peach,mid),
      'Undertaker':(mid,red,darkskin,ink),'Gravedigger':(forest,sage,skin,brown),'Hunter':(wine,honey,peach,oak)}[key]
    for i in [-1,1]:
        x=.123*i
        rod((x,0,.13),(x,0,.58),.093,mid,.118)
        ring((x,-.04,0),[(0,.105,.17),(.035,.12,.18),(.105,.117,.176),(.168,.087,.105),(.229,.087,.095)],ink)
        box((x,-.153,.13),(.091,.034,.045),gold)
    ring((0,0,0),[(.21 if priest or mourn else .42,.332,.255),(.64,.30,.24),(.8,.265,.22),(.961,.31,.194),(1.04,.14,.134)],cloth,18)
    ring((0,0,0),[(.644,.307,.25),(.721,.294,.24)],brown if hunter else ink)
    badge(0,-.25,.68,.7)
    for i in [-1,1]:
        x=.315*i
        rod((x*.78,0,.91),(x,-.02,.632),.119,cloth,.095)
        ball((x*.78,0,.91),.115,cloth)
        hand=(.082*i,-.31,.755) if mourn else (x,-.157,.483)
        rod((x,-.02,.65),hand,.103,trim,.079)
        ball(hand,(.097,.095,.115),ink)
        ball((hand[0]-.062*i,hand[1]-.045,hand[2]+.05),.044,mid)
        rod((.18*i,-.15,1),(.052*i,-.223,.81),.052,trim,.017,5)
    for z in [.771,.587,.52]:ball((0,-.24,z),.017,gold,n=8)
    ring((0,0,0),[(.971,.191,.175),(1.062,.18,.17)],ink)
    if priest:
        box((0,-.172,1),(.102,.036,.086),white)
        for i in [-1,1]:
            box((i*.175,-.22,.619),(.096,.038,.68),wine)
            box((i*.175,-.244,.338),(.095,.023,.026),gold)
    else: bow(-.194,.987)
    ball((0,0,1.268),(.28,.247,.271),flesh,n=20)
    ball((0,.06,1.365),(.288,.244,.215),hair,n=18)
    for i in [-1,1]:
        ball((i*.266,0,1.252),(.067,.06,.084),flesh)
        ball((i*.237,-.09,1.367),(.044,.064,.098),hair,-i*.17)
        ball((i*.149,-.189,1.225),(.072,.029,.033),blush if undertaker else darkskin)
        if priest or hunter:ball((i*.098,-.235,1.311),(.098,.043,.091),gold if priest else brown)
        ball((i*.098,-.245,1.306),(.073,.048,.078),white)
        ball((i*.083,-.286,1.298),(.027,.018,.041),ink)
        ball((i*.078,-.302,1.321),.011,white,n=8)
        ball((i*.104,-.225,1.399),(.086,.04,.025),hair,i*(.32 if mourn or undertaker else -.28))
    ball((0,-.268,1.222),(.086,.085,.071),flesh)
    ball((0,-.22,1.13),(.067,.025,.033),ink)
    if priest or undertaker or key=='Gravedigger':
        for i in [-1,1]:ball((.082*i,-.233,1.164),(.104,.051,.047),hair,i*.33)
    if undertaker:hat(1.465,1.17,.04)
    elif hunter or mourn:
        ring((0,0,1.436),[(0,.3,.257),(.041,.325,.285),(.12,.295,.257),(.205,.198,.17),(.24,.03,.03)],cloth,18)
        ring((0,0,1.448),[(0,.325,.293),(.047,.336,.308)],trim)
        if hunter: ball((0,0,1.688),.075,honey)
        else:
            for i in [-1,1]:ball((.265*i,-.112,1.51),(.084,.072,.085),violet)
    elif priest:
        ring((0,0,1.445),[(0,.244,.232),(.125,.257,.203),(.273,.04,.081)],bone,8)
        ring((0,0,1.46),[(0,.256,.244),(.043,.261,.235)],gold,8)
        badge(0,-.209,1.578,.85)
    else:
        ring((0,0,1.443),[(0,.324,.32),(.039,.358,.335),(.096,.274,.247),(.188,.164,.145),(.208,.052,.052)],sage,16,tilt=.125)
        badge(.045,-.277,1.535,.86)

def bones(dancer):
    for i in [-1,1]:
        foot=(.132*i,i*.141,.112); knee=(.173*i,-.13,.353)
        hip=(.129*i,0,.635); arm=(i*.222,0,.965)
        elbow=(i*.33,-.047,.955+.124*i)
        hand=(i*.423,-.092,1.061+.217*i)
        for p,q in [(foot,knee),(knee,hip),(arm,elbow),(elbow,hand)]:
            rod(p,q,.036,bone,.03)
            for v in [p,q]:ball(v,.051,bone,n=8)
        ball((foot[0],foot[1]-.064,.073),(.087,.153,.071),bone)
        ball(hand,.065,bone)
        for j in [-1,0,1]:
            rod(hand,(hand[0]+.073*j,hand[1]-.03,hand[2]+.138-abs(j)*.035),.025,bone,.02)
        for j in range(4):
            a=(0,.044,.731+j*.074);b=(i*(.142+j*.014),-.03,a[2]-.015)
            rod(a,b,.03,bone);rod(b,(i*.037,-.123,a[2]-.032),.027,white)
        ball((i*.079,0,.627),(.115,.1,.074),bone,tilt=-i*.45)
    rod((0,.05,.628),(0,.032,1.18),.053,bone)
    bow(-.108,1.021)
    ball((0,0,1.287),(.276,.214,.224),bone,n=20)
    box((0,-.072,1.121),(.321,.219,.154),bone,b=.03)
    box((0,-.182,1.115),(.272,.032,.069),ink)
    for i in range(-2,3):box((i*.049,-.195,1.129),(.043,.025,.043),white)
    for i in [-1,1]:
        ball((i*.113,-.183,1.303),(.089,.049,.099),ink)
        ball((i*.109,-.231,1.306),(.025,.012,.036),mint)
    ball((0,-.211,1.218),(.032,.021,.042),ink)
    if dancer: hat(1.459,.687,-.26)

def casket():
    # Tapered shoulders, panelled lid, brass along the mouldings
    outline=[(.57,-1),(.925,.359),(.716,.964),(.634,1),(-.634,1),(-.716,.964),(-.925,.359),(-.57,-1)]
    def plank(z,h,s,c):
        ring((0,0,z),[(0,.48*s,.996*s),(h*.28,.493*s,1.024*s),(h*.84,.493*s,1.024*s),(h,.48*s,.996*s)],c,outline=outline)
    plank(0,.092,.963,mahogany);plank(.082,.034,.958,gold)
    plank(.107,.327,.913,brown);plank(.396,.026,.941,honey)
    plank(.424,.056,.871,ink);plank(.476,.08,1,oak)
    plank(.55,.023,.972,gold);plank(.57,.038,.939,brown)
    plank(.604,.013,.776,honey);plank(.617,.01,.732,oak)
    for i in [-1,1]:
        ball((i*.094,-.823,.446),(.034,.025,.024),mint)
        for j in range(3):
            y=.365-.51*j
            x=(.381-.063*j)*i
            for d in [-1,1]:
                p=(x+.013*d*i,y+.108*d,.261)
                box(p,(.065,.074,.096),mahogany)
                rod(p,(x+.071*i,p[1],.261),.026,gold)
            rod((x+.071*i,y-.108,.261),(x+.071*i,y+.108,.261),.024,shine)
        for y in [-.77,.33,.79]:
            ball((i*(.215 if y<0 else .319),y,.61),(.017,.017,.016),gold,n=8)
    for y in [-.58,.667]:
        box((0,y,.628),(.54 if y<0 else .716,.085,.019),mahogany)
        for i in [-1,1]:box((.151*i,y,.638),(.037,.1,.021),gold)
    # Compass rose
    for i in range(8):
        a=tau*i/8
        d=.167 if i%2 else (.337 if i%4==2 else .236)
        rod((0,.159,.625),(d*cos(a),.159+d*sin(a),.625),.029,gold,.002,4)
    for r,z,c in [(.116,.629,gold),(.094,.641,forest),(.053,.649,mint)]:
        ring((0,.159,z),[(0,r,r),(.011,r*.934,r*.934)],c,8)

def grave(filled):
    box((0,0,.024),(1.694,2.99,.047),earth,b=.02)
    box((0,-.159,.048),(1.481,2.519,.044),dirt if filled else ink)
    for i in [-1,1]:
        for j in range(7):
            box((i*.781,j*.403-1.246,.064),(.125,.39,.117),rng.choice([shade,rock,light]),rng.uniform(-.06,.06))
        for j in range(4):
            box((.386*j-.58,i*1.434,.063),(.364,.121,.121),rock)
    if filled:
        ring((0,-.185,0),[(.041,.63,1.17),(.147,.65,1.147),(.23,.495,1.031),(.266,.36,.82),(.276,.15,.625)],earth,22,True)
        for i in range(47):
            x,y=rng.uniform(-.535,.535),rng.uniform(-1.15,.917)
            ball((x,y,.263-.158*x*x-.112*(y+.185)**4),(rng.uniform(.032,.102),rng.uniform(.052,.147),rng.uniform(.032,.08)),rng.choice([earth,sand,dirt]),n=7)
    else:
        for i in [-1,1]:
            for j in range(3):box((i*.679,-1+j*.412,.112),(.065,.317,.037),honey)
    box((0,1.19,.164),(1.048,.412,.224),shade)
    box((0,1.19,.281),(.901,.383,.107),rock)
    ring((0,1.19,0),[(.289,.335,.109),(.817,.392,.132),(.932,.371,.12),(1.067,.176,.088),(1.106,.052,.08)],rock,outline=[(1,1),(-1,1),(-1,-1),(1,-1)])
    box((0,1.055,.63),(.55,.061,.488),shade,b=.023)
    badge(0,1.015,.759,1)
    for j in range(3):
        box((0,1.014,.481+.067*j),(.227 if j!=1 else .371,.028,.019),silver)
    for i in [-1,1]:
        for j in range(3):
            x=i*(.465+.103*j);y=.964+.114*j
            for a in [-.5,.45,0]:
                rod((x,y,.084),(x+a*.21,y+.061,.25+rng.uniform(-.061,.088)),.045,leaf,.006,5)
            ball((x,y,.287),(.063,.066,.069),red if filled else bone,n=7)

def save(key,index):
    mesh=bpy.data.meshes.new(key)
    mesh.from_pydata(verts,[],polys)
    for mat in mats:mesh.materials.append(mat)
    assert not mesh.validate()
    for f,c,s in zip(mesh.polygons,colors,smooth):
        f.material_index=c;f.use_smooth=s
    mesh.update()
    obj=bpy.data.objects.new(key,mesh)
    bpy.context.scene.collection.objects.link(obj)
    # Author floor origins at zero and normalize to the gameplay footprint.
    low=min(v.co.z for v in mesh.vertices)
    height=max(v.co.z for v in mesh.vertices)-low
    scale=1 if key in ('Plot','Filled','Casket') else (1.6 if key in ('Bones','Runner') else 1.8)/height
    for v in mesh.vertices:
        v.co.z-=low
        v.co*=scale
    mesh.update()
    obj.location=(index*1.41 if index<6 else (index-6)*2.14+1.31,0 if index<6 else -3.49,0)
    data=bytearray()
    lookup={}
    triangles=[[],[],[]]
    for t in mesh.loop_triangles:
        c=t.material_index
        batch=2 if c>=mint else 1 if c>=gold else 0
        for v in t.vertices:
            vertex=mesh.vertices[v]
            x,y,z=vertex.co
            a,b,d=vertex.normal if t.use_smooth else t.normal
            blob=struct.pack('<6fB',x,z,-y,a,d,-b,c)
            if blob not in lookup:
                lookup[blob]=len(lookup)
                data.extend(blob)
            triangles[batch].append(lookup[blob])
    assert len(lookup)<65535
    with (out/(key+'.bytes')).open('wb') as f:
        f.write(b'TLF1'+bytes.fromhex(''.join(palette)))
        f.write(struct.pack('<i',len(lookup)))
        f.write(data)
        for batch in triangles:
            f.write(struct.pack('<i',len(batch)))
            f.write(struct.pack('<%dH'%len(batch),*batch))
    tally[key]={'triangles':len(mesh.loop_triangles),'vertices':len(lookup),'xyzUnity':[round(x,3) for x in [obj.dimensions.x,obj.dimensions.z,obj.dimensions.y]]}
    print(key,tally[key])

tally={}
for i,key in enumerate(('Priest','Undertaker','Gravedigger','Hunter','Mourner','Bones','Casket','Plot','Filled','Runner')):
    verts=[];polys=[];colors=[];smooth=[]
    if i<5:person(key)
    elif i in (5,9):bones(i==5)
    elif i==6:casket()
    else:grave(i==8)
    save(key,i)
for asset in [out.parent, out, *out.glob('*.bytes'), out.parent/'Undertaking.cs']:
    meta=Path(str(asset)+'.meta')
    guid=hashlib.md5(('Funeral/Gameplay/'+asset.name).encode()).hexdigest()
    if not meta.exists():
        meta.write_text('fileFormatVersion: 2\nguid: '+guid+'\n'+('folderAsset: yes\n' if asset.is_dir() else ''),encoding='utf8')
(base/'inventory.json').write_text(json.dumps(tally,indent=2)+'\n',encoding='utf8')
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Parade.blend'),compress=True)

# Optional local turntable line-up for model review
import sys
if '--review' in sys.argv:
    scene=bpy.context.scene
    scene.render.engine='CYCLES'
    scene.cycles.samples=3
    scene.render.resolution_x,scene.render.resolution_y=1344,942
    scene.render.resolution_percentage=100
    scene.world=bpy.data.worlds.new('Twilight')
    scene.world.color=(.19,.27,.4)
    bpy.ops.object.camera_add(location=(3.5,-12,6.73))
    cam=bpy.context.object
    cam.rotation_euler=(Vector((3.5,-1.92,.77))-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.type='ORTHO';cam.data.ortho_scale=8.76
    scene.camera=cam
    for p,c,s in [((1,-4,6),(1,.84,.6),439),((5,2,4),(.68,.88,1),562)]:
        bpy.ops.object.light_add(type='AREA',location=p)
        l=bpy.context.object;l.data.color=c;l.data.energy=s;l.data.size=4
        l.rotation_euler=(Vector((3.5,-1,.5))-l.location).to_track_quat('-Z','Y').to_euler()
    bpy.ops.mesh.primitive_plane_add(size=120)
    bpy.context.object.data.materials.append(mats[mid])
    scene.render.filepath=str(base/'Parade.png')
    bpy.ops.render.render(write_still=True)

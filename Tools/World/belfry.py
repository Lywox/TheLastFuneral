"""Run blender -b --factory-startup -P Tools/World/belfry.py. Units are metres."""
import bpy, random, math, struct, json
from math import pi, cos, sin, sqrt
from pathlib import Path
from mathutils import Vector

here = Path(__file__).resolve().parent
out = here.parents[1]/"Assets/_TheLastFuneral/World/Resources"
out.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
rnd = random.Random(3741)
u, pick = rnd.uniform, rnd.choice
tau = 2*pi
stone = ["92969a", "848894", "858f91", "969a9b", "898e91"]
dark, trim, iron, wood, gold = "5e6975", "bebaa9", "242331", "603f35", "e4ad5d"
slate = ["374359", "324259", "43526a", "47546a"]
glow, amber = "ffdb86!", "ff912c!"
moss = ["3c6351", "597148", "497358", "75824c"]
v, f, cols, mats, report, objects = [], [], [], {}, {}, []
lights, blockers = [], []
def part(pts,faces,c):
    i = len(v)
    v.extend((-x,z,y) for x,y,z in pts)
    f.extend(tuple(i+j for j in face) for face in faces)
    cols.extend([c]*len(faces))

def block(c, p, size, yaw=0, roll=0):
    x,y,z = p
    w,h,d = [q*.5 for q in size]
    pos = []
    for i,j,k in [(-1,-1,-1),(1,-1,-1),(1,1,-1),(-1,1,-1),(-1,-1,1),(1,-1,1),(1,1,1),(-1,1,1)]:
        a,b = i*w*cos(roll)-j*h*sin(roll), i*w*sin(roll)+j*h*cos(roll)
        pos.append((x+a*cos(yaw)+k*d*sin(yaw), y+b, z-a*sin(yaw)+k*d*cos(yaw)))
    part(pos, [(3,2,1,0),(4,5,6,7),(0,1,5,4),(3,7,6,2),(0,4,7,3),(1,2,6,5)],c)

def pole(c,a,b,r,s=None,n=8,phase=0):
    s = r if s is None else s
    a,b = Vector(a),Vector(b)
    axis = (b-a).normalized()
    dx = axis.cross(Vector((0,0,1)) if abs(axis.z)<.95 else Vector((1,0,0))).normalized()
    dz = axis.cross(dx)
    ring = [dx*cos(i*tau/n+phase)+dz*sin(i*tau/n+phase) for i in range(n)]
    pos = [a+r*e for e in ring]+[b+s*e for e in ring]
    sides = [(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)]
    part(pos,sides+[tuple(reversed(range(n))),tuple(range(n,n*2))],c)

def cone(c,x,y,z,r,h,s=.01,n=8):
    pole(c,(x,y,z),(x,y+h,z),r,s,n,pi/n)

def arch(c,x,y,z,r,h,d):
    # Narrow lancet, flat bottom, two-centred arch
    pts = [(-r,0),(r,0),(r,h),(.86*r,h+.6*r),(.52*r,h+1.1*r),(0,h+1.55*r),
           (-.52*r,h+1.1*r),(-.86*r,h+.6*r),(-r,h)]
    pos = [(x+a,y+b,z+e) for e in (-d*.5,d*.5) for a,b in pts]
    part(pos,[tuple(reversed(range(9))),tuple(range(9,18))]+[(i,(i+1)%9,9+(i+1)%9,9+i) for i in range(9)],c)

def finish(name):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(v,[],f)
    assert not mesh.validate(), name
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    palette = list(dict.fromkeys(cols))
    for col in palette:
        if col not in mats:
            mat = bpy.data.materials.new(col)
            mat.diffuse_color = [float(n/255)**2.2 for n in bytes.fromhex(col[:6])] + [1.]
            mats[col] = mat
        mesh.materials.append(mats[col])
    for face,col in zip(mesh.polygons,cols):
        face.material_index = palette.index(col)
    mesh.update()
    # Real-world scale box projection for retouching or texture bakes.
    uv=mesh.uv_layers.new(name="Riverhill")
    for face in mesh.polygons:
        axis=max(range(3),key=lambda i:abs(face.normal[i]))
        for j in face.loop_indices:
            pt=mesh.vertices[mesh.loops[j].vertex_index].co
            uv.data[j].uv=(pt[(axis+1)%3]/2,pt[(axis+2)%3]/2)
    mesh.calc_loop_triangles()
    objects.append(mesh)
    report[name] = {"triangles":len(mesh.loop_triangles), "materials":len(palette),
                    "bounds":[[round(fn(p[i] for p in v),3) for i in range(3)] for fn in (min,max)]}
    v.clear()
    f.clear()
    cols.clear()

def window(x,y,z,r,h):
    arch(trim,x,y-.15,z,r+.17,h+.1,.32)
    arch(iron,x,y-.08,z-.15,r+.07,h,.25)
    arch(amber,x,y,z-.29,r,h,.1)
    for side in (-1,1):
        arch(glow,x+side*r*.48,y+.05,z-.36,.4*r,h-.08,.05)
    block(iron,(x,y+h*.5,z-.4),(.07,h*1.25,.07))
    for j in (.33,.76):
        block(iron,(x,y+h*j,z-.41),(2*r,.05,.06))
    block(trim,(x,y-.15,z-.12),(r*2+.64,.26,.74))

def cross(x,y,z,s,c):
    block(c,(x,y+s*.5,z),(.142*s,s,.148*s))
    block(c,(x,y+s*.65,z),(.66*s,.128*s,.154*s))
    block(c,(x,y+s*.65,z),(.23*s,.23*s,.17*s),roll=.785)

# Slate roof and limestone nave
block(dark,(0,5.9,20),(13,1.2,10))
# Rear arcade
block(dark,(0,2.65,20.24),(6.2,5.3,.48))
block(dark,(0,4.38,20.24),(13,1.84,.48))

for s in (-1,1):
    block(dark,(s*6.16,2.65,20.24),(.68,5.3,.48))
    for j in (3.07,5.85):
        block(trim,(s*j,1.72,20),(.26,3.45,.62))
    block(wood,(s*4.48,3.51,20),(3.04,.24,.82))
    # Shallow vault to frame the bell tower and the organ
    for j in range(8):
        block("b69971",(s*(1.12+j*.28),3.82+j*.024,17.84),(.12,.19,5.85))
# Pipe organ, pedalboard and layered ivory keys
block("492837",(-3.4,1.08,19.75),(2.3,2.16,.49))
block(wood,(-3.4,.62,19.39),(2.1,1.24,.62))
for i in range(15):
    x=-3.4+(i-7)*.139
    h=1.12+.91*abs(i-7)/7+.16*math.cos(i*2.25)
    cone("bc9363",x,1.31,19.375,.061,h,.057,8)
    cone(gold,x,1.26+h,19.375,.071,.1,.071,8)
    block(iron,(x,1.4,19.315),(.058,.12,.028))
for i in range(24):
    x=-4.18+.068*i
    block("e6ddcb",(x,1.1,18.99),(.065,.062,.35))
    if i%7 not in (2,6):
        block(iron,(x+.039,1.15,19.045),(.051,.075,.24))
for i in range(8):
    block("c8a46c",(-4.08+.19*i,.15,18.91),(.13,.13,.38))
# Hanging bronze ring and wax candles
for i in range(12):
    a=i*pi/6
    p=(1.05*sin(a),3.85,17.54+1.05*cos(a))
    pole(gold,p,(1.05*sin(a+pi/6),3.85,17.54+1.05*cos(a+pi/6)),.067)
    cone(trim,p[0],3.9,p[2],.055,.19,.049)
    cone(glow,p[0],4.09,p[2],.052,.113)
    if i%4==0:pole(iron,p,(0,5,17.5),.027)

block("726863",(0,.016,17.2),(12.8,.06,5.6))
block("8d3440",(0,.054,16.64),(3.4,.024,6.5))
block(wood,(0,.105,16.5),(2.2,.11,2.85))
for side in (-1,1):
    block(gold,(side*1.61,.07,16.64),(.054,.02,6.5))
    block(dark,(side*6.3,2.65,17.6),(.4,5.3,5.6))
    window(side*1.23,1.85,19.94,.68,1.8)
    for z in (15.8,17.35):
        block(wood,(side*4,.49,z),(3.3,.15,.52))
        block(wood,(side*4,.84,z-.27),(3.3,.58,.12))
        for dx in (-1.53,1.53):
            block(wood,(side*4+dx,.43,z),(.18,.86,.5))
    for z in (15,17.4,19.7):
        block(wood,(side*5.86,2.7,z),(.35,5.4,.38))
        block(wood,(side*4.58,4.56,z),(3.4,.32,.34),roll=-side*.48)
cross(0,2.2,19.56,2.5,gold)
for j in range(15):
    for i in range(-6,7):
        if abs(i+(j%2)*.5)<2.3 and j<11: continue
        block(pick(stone),(i+(j%2)*.5,.22+j*.426,15+u(-.025,.025)),(.99,.41,.26))
for side in (-1,1):
    a = side*math.atan(4/7)
    block(pick(slate),(side*3.46,8.43,19.9),(8.18,.35,11.9),roll=-a)
    for j in range(11):
        for k in range(12):
            block(pick(slate),(side*(.35+j*.64),10.65-j*.366,14.4+k),(.86,.14,.99),roll=-a+.04*side)
    block(wood,(side*3.53,8.32,13.82),(8.4,.37,.34),roll=-a)
    block(trim,(side*3.54,8.48,13.75),(8.45,.11,.38),roll=-a)
    for i in (2.6,6.13):
        x=side*i
        block(dark,(x,3.5,14.66),(.65,7,1.06))
        for j in range(8):
            block(pick(stone),(x,.4+j*.82,14.47),(.7-j*.018,.78,1.12-j*.045))
        for y in (.45,1.12,4.55,6.44):
            block(trim,(x,y,14.5),(.87,.21,1.24))
        cone(slate[1],x,6.55,14.5,.66,2,.04,4)
        cone(gold,x,8.51,14.5,.097,.32)
    window(side*4.32,2.12,14.78,.91,2.45)
    block(trim,(side*4.29,.44,14.84),(4.31,.88,.55))
    block(trim,(side*4.29,6.3,14.84),(4.31,.28,.55))
    for j in range(8):
        block(dark,(side*(2.86+j*.42),6.03,14.76),(.19,.37,.5))
    # infill under eaves
    for j in range(8):
        block(pick(stone),(side*3.29,6.52+j*.28,15.14),(max(.1,6.5-j*.94),.26,.32))
# belfry
block(dark,(0,7.16,16.67),(4.83,4.66,5.36))
for y in (4.85,5.42,8.61,9.05,12.17,12.47):
    block(trim,(0,y,16.67),(5.26,.24,5.85))
for side in (-1,1):
    for j in range(13):
        block(pick(stone),(side*2.18,.39+j*.68,13.99),(.59,.65,.64))
    for z in (14,19.41):
        block(stone[0],(side*2.08,10.62,z),(.62,3.25,.68))
        block(trim,(side*2.08,11.83,z),(.78,.33,.83))
        block(trim,(side*2.08,9.52,z),(.78,.33,.83))
    window(side*.86,9.45,14.13,.56,1.56)
for j in range(8):
    cone(pick(slate),0,12.58+j*.7,16.63,(3.98-j*.44),.87,max(.05,3.37-j*.44),4)
cone(gold,0,18.18,16.63,.29,.49,.08)
cross(0,18.56,16.63,1.52,gold)
# Clock, gold hands and twelve markers
for i,(r,c) in enumerate([(1.37,trim),(1.27,iron),(1.16,amber),(1.08,glow)]):
    pole(c,(0,7.02,13.95-i*.09),(0,7.02,13.83-i*.09),r,r,32)
for i in range(12):
    a = i*tau/12
    block(iron,(.95*cos(a),7.02+.95*sin(a),13.53),(.19,.048,.06),roll=a)
for a,h in [(1.77,.84),(.72,.54)]:
    pole(iron,(0,7.02,13.48),(cos(a)*h,7.02+sin(a)*h,13.48),.065,.025)
# Open doors flank the processional lane
for side in (-1,1):
    for j in range(8):
        block(wood,(side*1.97,2,13.74-j*.21),(.17,4,.2))
    for y in (.64,3.14):
        block(iron,(side*1.85,y,13),(.08,.16,1.63))
    block(gold,(side*1.8,1.48,12.5),(.14,.25,.12))
# brass service bell with oak suspension
for side in (-1,1):
    block(wood,(3.35+side*.83,1.23,18.9),(.19,2.46,.22))
    block(iron,(3.35+side*.83,.26,18.9),(.26,.52,.27))
block(wood,(3.35,2.49,18.9),(2.23,.24,.32))
for y,r,h,t in [(1.14,.64,.12,.63),(1.26,.63,.17,.46),(1.43,.46,.56,.34),(1.99,.34,.21,.12),(2.2,.12,.21,.08)]:
    cone(gold,3.35,y,18.9,r,h,t,16)
cone(iron,3.35,1,18.9,.13,.16,.09)
cone(iron,3.35,1.48,18.9,.465,.056,.46,16)
# North cloister stands on paired cross-braced pillars. The crypt lane passes beneath.
for side in (-1,1):
    for x in (2.61,6.14):
        x*=side
        block(dark,(x,3.16,24.98),(.61,6.32,.68))
        blockers.append((x,3.2,24.98,.76,6.4,.76))
        for y in (.37,2.91,5.36):
            block(trim,(x,y,24.98),(.86,.27,.97))
        for q in (-1,1):
            block(wood,(x+q*.66,5.38,24.98),(2.14,.27,.42),roll=q*.79)
    for x in (2.61,6.14):
        block(wood,(x*side,5.95,22.74),(.36,.43,5.29))
    for y in (4.1,4.92):
        block(wood,(side*4.41,y,24.98),(4.13,.16,.26))
    for j in range(7):
        block("9c6645",(side*(2.92+j*.475),4.49,24.98),(.14,.9,.15))
    for j in range(8):
        block(pick(stone),(side*3.29,6.52+j*.28,24.82),(max(.1,6.5-j*.94),.26,.32))
    block(wood,(side*3.53,8.32,25.86),(8.4,.37,.34),roll=-side*math.atan(4/7))
block(wood,(0,5.92,24.98),(13.2,.31,.4))
block("8c6748",(0,4.01,22.55),(12.8,.245,4.96))
blockers.append((0,4.01,22.55,12.8,.245,4.96))
finish("Midnight chapel")

def lantern(x,z,h=2.24):
    if h>1:
        cone(iron,x,0,z,.096,h,.058)
        for y,r,s in [(0,.25,.34),(.36,.14,.32),(h-.48,.124,.11)]:
            cone(dark,x,y,z,r,s,r*.8)
        cone(iron,x,h-.27,z,.095,.2,.31)
    cone(iron,x,h-.06,z,.35,.08,.35,4)
    cone(glow,x,h,z,.233,.55,.285,4)
    for i in (-1,1):
        for k in (-1,1):
            pole(iron,(x+i*.17,h,z+k*.17),(x+i*.209,h+.55,z+k*.209),.024,n=5)
    cone(iron,x,h+.55,z,.397,.26,.06,4)
    cone(gold,x,h+.81,z,.075,.14)
    lights.append((x,h+.25,z))

for k in (-1,1):
    lantern(k*2.24,12.94)
    for z in (-12,-5,1.4,7.1,12.2):
        lantern(k*8.15,z)
    for z in (-6.3,6.8):
        lantern(k*2.54,z,.04)
    lantern(k*3,-17.6)
# Covered receiving bay and tool stores
for side in (-1,1):
    lantern(side*2.14,19.3)
    lantern(side*6,-13.3)
    x=side*4
    for j in range(18):
        block(wood,(x-2.55+.3*j,1.6,-16),(.285,3.2,.16))
    for dx in (-2.62,2.62):
        for z in (-16,-13):
            block(dark,(x+dx,1.6,z),(.26,3.2,.28))
        block(wood,(x+dx*.5,3.65,-14.55),(3.06,.23,4),roll=-.32*(1 if dx>0 else -1))
    block(wood,(x,.87,-15.3),(4.7,.18,1))
    for dx in (-1.95,1.95):
        block(wood,(x+dx,.42,-15.3),(.27,.84,.85))
# walls and iron finials
for side in (-1,1):
    for i in range(-5,6):
        for a,x,z in [(0,i*4,side*20.3),(pi/2,side*16.3,i*4)]:
            if not a and abs(i)>4: continue
            # Four processional crossings and a clear north and south exit
            if not a and ((side>0 and abs(i)<=3) or (side<0 and i==0)): continue
            if a and abs(i) in (0,3): continue
            block(stone[0],(x,1.1,z),(.73,2.2,.73))
            block(trim,(x,2.2,z),(.92,.19,.92))
            cone(dark,x,2.29,z,.47,.74,.04,4)
            if i==(5 if a else 4): continue
            if (a and i in (-4,-1,2)) or (not a and (side>0 or i==-1)):continue
            blockers.append((x+2*cos(a),1.43,z+2*sin(a),.72 if a else 4.4,2.86,4.4 if a else .72))
            def post(t,y):
                return (x+t*cos(a),y,z+t*sin(a))
            block(dark,post(2,.48),(4,.96,.47),yaw=-a)
            block(stone[0],post(2,.99),(4,.19,.57),yaw=-a)
            block(iron,post(2,1.75),(4,.087,.054),yaw=-a)
            for j in range(1,10):
                p=post(.4*j,1.51)
                block(iron,p,(.055,1.08,.055))
                cone(iron,p[0],2,p[2],.094,.28,.004,4)
finish("Lamplighters wall")

# Paths of broken flagstones
# Dry deck, interrupted by the river bed and the open crypt trench
for x,z,w,d in [(0,-5.25,240,64.5),(-62,37,116,20),(62,37,116,20),(0,69.5,240,45),(0,-66.25,240,47.5),(-85,-40,70,5),(85,-40,70,5)]:
    block("46604b",(x,-.22,z),(w,.43,d))
for i in range(-12,13):
    for j in range(-17,15):
        x=i*.83+(.38 if j%2 else 0)
        z=j*.89
        if abs(x)>1.18 and abs(z+.2)>1.2 and abs(z+8)>1.01 and abs(z-10.74)>1.1:
            if abs(abs(x)-5)>1.11 or z>5.42 or z<-8.7: continue
        if abs(x)<1.44 and 5.4<z<8.45: continue
        if u(0,1)<.048: continue
        r=pick(["797b78","6e706d","7f827c","858886","757471"])
        block(r,(x,u(-.046,-.023),z),(u(.67,.8),.1,u(.73,.85)),u(-.066,.066))
for _ in range(3050):
    x,z=u(-15.9,15.9),u(-19.6,14.8)
    if min(abs(x),abs(abs(x)-5))<1.4 or min(abs(z+.2),abs(z+8),abs(z-10.74))<1.4: continue
    if abs(z)<1.8 or abs(abs(z)-10.5)<1.5 or abs(abs(x)-12)<1.38:continue
    h=u(.09,.27)
    if abs(x)>9: h*=1.68
    for j in (-1,0,1):
        a=x+j*.06
        part([(a-.04,0,z),(a+h*j*.6,h*u(.7,1.34),z+u(-.06,.06)),(a+.04,0,z+.029)],[(0,1,2)],pick(moss))
memorial_count={-1:0,1:0}
for side in (-1,1):
    for i in range(3):
        for j in range(10):
            x,z=side*(9.6+i*2.15)+u(-.52,.52),-15+j*3.15+u(-.48,.48)
            if min(abs(z),abs(abs(z)-10.5))<1.72 or abs(abs(x)-12)<1.5: continue
            if abs(z-7)<2.4:continue
            # Retain the worn stones in rows against the far cemetery wall.
            slot=memorial_count[side]
            memorial_count[side]+=1
            x=side*(1+(slot%9)*1.87)
            z=73.2+1.65*(slot//9)
            s=u(.67,1.25)
            blockers.append((x,.71,z,.98*s,1.42,.52))
            block(dark,(x,.12,z),(1.27*s,.24,.6))
            if rnd.random()<.3:
                cross(x,.2,z,1.45*s,pick(stone))
            else:
                arch(pick(stone),x,.21,z,.43*s,.83*s,.26)
                cross(x,.66*s,z-.14,.55*s,dark)
                for k in range(2):
                    block(dark,(x,.39*s+k*.084,z-.146),(.46*s,.034,.04))
            if rnd.random()<.4:
                for k in range(3):
                    h=u(.16,.42)
                    cone(trim,x+k*.13,0,z-.48,.056,h,.056)
                    cone(glow,x+k*.13,h,z-.48,.035,.13)
finish("Old cemetery")

# Bent, forked hawthorns and layered spruce silhouettes
def branch(p,d,r,k):
    q=p+d
    pole("44343a",p,q,r,r*.68,7)
    if k:
        for side in (-1,1):
            turn=Vector((u(.34,.88)*side,u(.07,.67),u(-.7,.7)))
            branch(q,(d.normalized()*.73+turn).normalized()*d.length*u(.56,.84),r*.675,k-1)
for side in (-1,1):
    for x,z in [(8.9,13),(9.2,-2.2),(14,-6.1),(7,-16),(15,16)]:
        branch(Vector((x*side,0,z)),Vector((u(-.67,.67),u(2.32,3.23),u(-.64,.64))),.48,5)
        blockers.append((x*side,1.1,z,.68,2.2,.68))
finish("Hawthorns")
exec(compile((here/"village.py").read_text(encoding="utf8"),"village.py","exec"))
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(here/'Midnight.blend'), compress=True)
# Deterministic unindexed flat-shaded vertex stream for a single draw.
with (out/'Midnight.bytes').open("wb") as fp:
    fp.write(struct.pack("<i",len(lights)))
    for p in lights: fp.write(struct.pack("<3f",*p))
    fp.write(struct.pack("<i",len(blockers)))
    for p in blockers: fp.write(struct.pack("<6f",*p))
    fp.write(struct.pack("<i",len(objects)))
    for mesh in objects:
        fp.write(struct.pack("<i",len(mesh.loop_triangles)*3))
        for tri in mesh.loop_triangles:
            col=mesh.materials[tri.material_index].name
            rgb=bytes.fromhex(col[:6])+bytes([255 if col.endswith("!") else 128 if col.endswith("~") else 0])
            for i in tri.vertices:
                x,y,z=mesh.vertices[i].co
                fp.write(struct.pack("<3f", -x,z,y)+rgb)
(here/'audit.json').write_text(json.dumps(report,indent=2)+"\n")
print(report)

"""The Season Room. Use a fresh background Blender 4.5 process.

    blender -b --factory-startup --python-exit-code 1 -P Tools/World/season_room.py -- --review

Rebuilds SeasonRoom.blend and Resources/RiverhillHall.bytes. The optional review
renders a still with the baked colour on its own. FuneralHall.Build adds motion,
layered candle glows, dust and boot shadows in the player's camera at runtime.
All authoring calls below use Unity x,y,z in metres. Blender exchanges y and z.
"""
from pathlib import Path
import math
from math import pi, sin, cos, sqrt, exp
import random, struct, bpy, sys
from mathutils import Vector

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
home=Path(__file__).resolve().parent
out=home.parents[1]/'Assets/_TheLastFuneral/World/Resources'
rng=random.Random(32162)
u,pick=rng.uniform,rng.choice
tau=pi*2
# Paint codes are sRGB. * marks stained glass and ~ marks candle flame.
brass='db9c50'; edge='ffdc8b'; antique='8e592e'; black='151623'
iron='293145'; stone='707593'; bone='aea695'
oak='5f342d'; plum='391e29'; brick='683042'; blue='425375'
mint='8ed9d5*'; flame='ffbb45~'; hot='fff5b1~'
wax=['f5d49f','ffe7b5','dbaf7c','eed29f']
leads='18263b'
tiles=['38435c','3c4258','303953','383c4d','514963']
glass=['486aa7*','42639c*','4b77ad*','6586be*','719ed1*','5784ba*']
frame=['665364','6b6276','555d75','666780','766670','55485d']
dist=[];elements=[]; candles=[]
v,f,paint=[],[],[]
def mesh(points,polys,c):
    k=len(v)
    v.extend(points)
    f.extend(tuple(k+i for i in poly) for poly in polys)
    paint.extend([c]*len(polys))
def box(c,x,y,z,w,h,d,slope=0):
    points=[]
    for i,j,k in [(-1,-1,-1),(1,-1,-1),(1,1,-1),(-1,1,-1),(-1,-1,1),(1,-1,1),(1,1,1),(-1,1,1)]:
        points.append((x+i*w*.5*cos(slope)-j*h*.5*sin(slope),y+j*h*.5*cos(slope)+i*w*.5*sin(slope),z+k*d*.5))
    mesh(points,[(3,2,1,0),(4,5,6,7),(0,1,5,4),(3,7,6,2),(0,4,7,3),(1,2,6,5)],c)
def shaft(c,p,q,r,s=None,n=8):
    p,q=Vector(p),Vector(q)
    d=(q-p).normalized()
    a=d.cross(Vector((0,0,1)) if abs(d.z)<.9 else Vector((0,1,0))).normalized()
    b=d.cross(a)
    ring=[a*cos(tau*j/n+pi/n)+b*sin(tau*j/n+pi/n) for j in range(n)]
    pts=[p+r*t for t in ring]+[q+t*(r if s is None else s) for t in ring]
    mesh(pts,[(j,(j+1)%n,(j+1)%n+n,j+n) for j in range(n)]+[tuple(reversed(range(n))),tuple(range(n,2*n))],c)
def spindle(c,x,y,z,r,h,end=None,n=8):
    shaft(c,(x,y,z),(x,y+h,z),r,end,n)
def profile(x,y,z,tiers,n=10):
    for (r,h,c),(s,l,_) in zip(tiers,tiers[1:]):
        spindle(c,x,y+h,z,r,l-h,s,n)
def line(c,path,r=.02,n=5):
    for p,q in zip(path,path[1:]):shaft(c,p,q,r,n=n)
def circle(c,x,y,z,r,w,n=24):
    rim=[(x+r*cos(i*tau/n),y+r*sin(i*tau/n),z) for i in range(n+1)]
    line(c,rim,w)
def flat(c,points,z):
    # Convex faces ordered around their perimeter.
    mesh([(x,y,z) for x,y in points],[tuple(reversed(range(len(points))))],c)
def ellipse(c,x,y,z,rx,ry,n=24):
    flat(c,[(x+rx*cos(tau*i/n),y+ry*sin(tau*i/n)) for i in range(n)],z)
def diamond(c,x,y,z,w,h):
    flat(c,[(x+w,y),(x,y+h),(x-w,y),(x,y-h)],z)
def finish(name):
    # Keep every district cut into editable Blender objects before final batching.
    elements.append((name,v.copy(),f.copy(),paint.copy()))
    v.clear(); f.clear(); paint.clear()

# The vestibule. Deep stone faces are framed in alternating shell limestone mouldings.
box(black,0,2.8,4.38,15,7,.41)
for row in range(11):
    for i in range(-7,8):
        x=i*.911+(row%2)*.45
        box(pick(frame),x,.29+row*.54,4.14+u(-.014,.014),.897,.527,.19)
# Oak wainscot and raised back choir.
for j,(z,y,w) in enumerate([(1.24,.063,2.93),(1.62,.183,2.65),(2,.303,2.36),(2.38,.423,2.1)]):
    box(plum,0,y,3.1,w*2,.12,(3.1-z)*2)
    box(oak,0,y+.044,z,w*2+.07,.039,.08)
    box(brass,0,y+.052,z-.046,w*2+.07,.009,.01)
    box("701d35",0,y+.067,z+.189,1.4,.012,.378)
    box("521929",0,y,z-.048,1.4,.118,.013)
    for s in (-1,1):box(antique,s*.62,y+.075,z+.19,.022,.008,.369)
for i in range(-6,7):
    x=i*.91
    box(plum,x,.75,3.97,.907,1.5,.23)
    box(oak,x,.845,3.815,.796,.89,.051)
    box('482330',x,.845,3.788,.733,.823,.025)
    box('613336',x,.845,3.769,.66,.762,.032)
    box(antique,x,.861,3.748,.158,.158,.039,.785)
    for yy in (.4,1.29):
        box(antique,x,yy,3.79,.796,.028,.041)
for y,d,c in ((.15,.24,oak),(.21,.048,antique),(1.37,.12,oak),(1.47,.057,antique),(1.53,.071,brass)):
    box(c,0,y,3.76,12,d,.22)
finish('Choir • steps and panelling')

# Leaded glass. Three ogee frames, ribbed arches, small lancets and circular tracery.
def ogive(x,y,z,r,h,c,outline=None,weight=.027):
    pts=[(x-r,y),(x+r,y)]
    for side in (1,-1):
        for j in (range(9) if side==1 else range(7,-1,-1)):
            t=j/8
            pts.append((x+side*r*(1-t*t),y+h+r*(1.52*t+.07*sin(t*pi))))
    if c: flat(c,pts,z)
    if outline:line(outline,[(a,b,z-.012) for a,b in pts+[pts[0]]],weight)
def rose(x,y,z,r):
    ellipse(leads,x,y,z,r,r)
    for k in range(12):
        a=k*pi/6
        def around(rx,ry):return (x+r*(rx*cos(a)-ry*sin(a)),y+r*(rx*sin(a)+ry*cos(a)))
        flat(pick(glass),[around(.22,0),around(.641,-.125),around(.903,0),around(.641,.125)],z-.009)
        flat('dcb583*',[around(.81,-.155),around(.84,-.197),around(.91,-.194)],z-.012)
    circle(antique,x,y,z-.017,r,.022,32)
    circle(brass,x,y,z-.022,r*.92,.017,32)
    ellipse('addce1*',x,y,z-.023,r*.245,r*.245)
    ellipse('426294*',x+.061,y+.033,z-.024,r*.216,r*.216)
for index,x in enumerate((-2.87,0,2.87)):
    w=1.045 if index==1 else .876
    y=1.59
    h=1.64 if index==1 else 1.41
    ogive(x,y-.1,3.83,w+.179,h+.12,iron,bone,.044)
    ogive(x,y,3.812,w+.08,h,black,stone,.079)
    ogive(x,y,3.77,w,h,leads,antique,.027)
    for small in (-1,0,1):
        cx=x+small*w*.633
        r=w*.288
        rise=h-.28 if small else h-.57
        ogive(cx,y+.05,3.746,r,rise,pick(glass),blue,.012)
        for j in range(3):
            t=y+.045+j*.38
            if t+.38>y+.045+rise:continue
            diamond(pick(glass),cx,t+.202,3.735,r*.93,.184)
            for s in (-1,1):
                line(leads,[(cx,t,3.72),(cx+s*r,t+.195,3.72),(cx,t+.39,3.72)],.009,4)
            diamond('d6bb88*',cx,t+.195,3.705,.034,.063)
        diamond(mint,cx,y+rise+.126,3.702,.066,.148)
        for sign in (-1,1):
            line(leads,[(cx+sign*r*.815,y+.06,3.713),(cx+sign*r*.815,y+rise,3.713)],.012)
    rose(x,y+h+.243,3.665,w*.548)
    diamond('e2c397*',x,y+h+1.08*w,3.727,.085,.178)
    for sign in (-1,1):diamond('90bcda*',x+.62*w*sign,y+h+.608*w,3.746,.116,.156)
    for yy,thick,width,c in ((1.56,.13,.3,stone),(1.65,.074,.19,bone)):
        box(c,x,yy,3.78,w*2+width,thick,.47)
finish("Crescent lancets • leaded panels")

# Stylized clustered pillars and transverse timber vaults
for s in (-1,1):
    box("42333e",s*5.53,2.86,1.84,.26,5.84,5.16)
    for x,z,r in ((1.46,3.6,.265),(4.28,3.39,.327),(3.96,1.07,.326)):
        x*=s
        profile(x,0,z,[(r*1.52,0,iron),(r*1.52,.29,blue),(r*1.31,.42,stone),(r*1.31,.49,iron),
                       (r,.64,black),(r,.734,antique),(r*1.1,.778,iron),(r*1.04,.82,blue),
                       (r*.916,3.57,antique),(r,3.64,iron),(r,3.75,stone),(r*1.45,3.93,brick),
                       (r*1.53,4.1,antique),(r*1.53,4.15,iron),(r*1.23,5.41,iron)],12)
        for j in range(6):
            a=j*pi/3
            dx,dz=x+r*.98*sin(a),z+r*.98*cos(a)
            spindle("62667f",dx,.84,dz,.053,2.724,.043)
            spindle(antique,dx,1.14,dz,.063,.079,.063)
            spindle(antique,dx,3.34,dz,.063,.049,.063)
    for depth in (1.31,3.55):
        line(antique,[(s*3.94,3.2,depth),(s*3.58,3.48,depth),(s*3.03,3.79,depth),(s*2.08,4.27,depth),(s*.78,4.93,depth)],.11,8)
finish("Clustered columns")

# Pleated velvet is shaped as cloth. Gold tiebacks open up the stage.
for side in (-1,1):
    for rear in (False,True):
        rows=25
        folds=40
        base=3.76 if not rear else 1.47
        for j in range(folds):
            pts=[]
            for row in range(rows+1):
                t=row/rows
                y=.014+t*5.16 if not rear else .41+t*4.94
                gathered=exp(-((t-.32)/.21)**2)
                width=(1.74 if not rear else 1.53)*(1-.74*gathered)
                for edgeIndex in (j,j+1):
                    k=edgeIndex/folds
                    a=k*tau*7+.32*sin(t*4.71+k*pi/6)
                    x=side*(base+width*(k-.5))
                    z=(.34 if not rear else 3.31)+cos(a)*(.068+.098*(1-gathered))+.096*sin(t*pi*3)
                    pts.append((x,y+.061*cos(a)*exp(-t*20),z))
            c=pick(["891c39","741b38","8a2541","a73347"]) if not rear else pick(["6c1836","722039","601631"])
            mesh(pts,[(i*2,i*2+1,i*2+3,i*2+2) for i in range(rows)],brass if j==0 else c)
        y=1.66 if not rear else 1.98
        z=.16 if not rear else 3.11
        for r in (-.07,0,.07):
            box(brass,side*base,y+r,z,.64,.066,.12,-side*.156)
        for j in range(2):
            x=side*(base-.21+j*.18)
            end=y-.41-.16*j
            shaft(edge,(x,y,z-.05),(x-.12*side,end,z-.1),.018)
            spindle(brass,x-.12*side,end-.22,z-.1,.074,.22,.039)
            spindle(edge,x-.12*side,end-.07,z-.1,.055,.04)
finish("Tied brocade velvet • hand pleats")
# Wrought chandeliers, powder candles and runnels of old wax.
def candle(x,y,z,h,r):
    cc=pick(wax)
    spindle(cc,x,y,z,r,h,r*.958)
    spindle(antique,x,y+h-.01,z,r*.61,.014,r*.78)
    for j in range(2):
        a=u(-1.24,1.24)
        l=h*u(.14,.42)
        spindle(cc,x+r*.929*sin(a),y+h-l,z-r*.936*cos(a),r*.219,l,r*.242,5)
    shaft(black,(x,y+h,z),(x+.006,y+h+.045,z),.007,n=4)
    size=u(.071,.136)
    spindle(flame,x,y+h+.021,z,r*.32,size*.26,r*.62,6)
    shaft(hot,(x,y+h+.021+size*.26,z),(x+.017,y+h+.021+size,z),r*.62,.002,6)
    candles.append((x,y+h+.036,z-.015,size))
def candlestick(x,y,z,s):
    profile(x,y,z,[(s*.22,0,antique),(s*.22,s*.04,brass),
                   (s*.12,s*.097,iron),(s*.061,s*.231,brass),
                   (s*.084,s*.287,antique),(s*.046,s*.396,iron),
                   (s*.041,s*.863,brass),(s*.114,s*.928,iron),
                   (s*.178,s*.97,edge),(s*.178,s,antique)])
    for side in (-1,1):
        x1=x+side*s*.258
        line(brass,[(x,s*.48+y,z),(x1-side*.062,s*.544+y,z),(x1,s*.73+y,z)],.021)
        spindle(antique,x1,y+s*.71,z,.038,s*.072,.067)
        candle(x1,y+s*.778,z,u(.183,.29),.044)
    candle(x,y+s,z,.291,.054)
def chandelier(x,y,z,r,n):
    spindle(iron,x,y,z,.025,4.45-y)
    profile(x,y-.41,z,[(.015,0,brass),(.14,.19,antique),(.06,.22,brass),(.21,.366,iron),(.15,.54,brass),(.05,.617,brass)])
    for i in range(n):
        a=i*tau/n
        def tip(t,rise=0):return(x+r*cos(t),y+rise,z+r*sin(t))
        dx,dy,dz=tip(a)
        shaft(antique,tip(a),tip(a+tau/n),.052,n=6)
        shaft(brass,tip(a,-.054),tip(a+tau/n,-.054),.018,n=5)
        shaft(iron,(x,y-.146,z),tip(a),.029)
        spindle(brass,dx,dy,dz,.037,.073,.081)
        candle(dx,y+.074,dz,u(.16,.284),.039)
        if i%3==0:shaft(antique,tip(a),(x,y+.85,z),.019)
        if i%2==0:spindle(edge,dx,y-.202,dz,.018,.18,.066,5)
chandelier(0,3.012,1.87,.65,12)
for s in (-1,1):
    chandelier(s*2.368,3.209,2.32,.44,9)
    candlestick(2.36*s,.122,1.457,.93)
    candlestick(s*3.368,0,.388,1.076)
    for j in range(6):
        x=s*(3.027+j*.113)
        z=u(.67,1.18) if j%2 else u(.074,.236)
        candle(x,0,z,u(.142,.442),u(.046,.069))
    for j in range(5):
        candle(s*(.48+.124*j),1.687,3.62,u(.108,.41),.047)
    for j in range(4):
        candle(s*(1.66+.178*j),.37,2.217,u(.19,.45),.056)
    # Railed end of the steps with a ball finial
    profile(s*2.697,.122,1.375,[(.141,0,oak),(.144,.164,antique),(.081,.24,oak),
                        (.085,.749,antique),(.118,.806,brass),(.129,.88,brass),(.044,.97,brass)])
    box(oak,s*3.45,.87,1.37,1.52,.098,.104)
    for j in range(7):
        spindle(oak,s*(2.832+.19*j),0,1.37,.045,.829)
finish("Tapers and candelabras")

# Large patterned floor runner with tarnished gold selvedges.
for j in range(16):
    for k in range(19):
        x=(k-9)*.762+.38*(j%2)
        z=-4.99+.658*j
        box(pick(tiles),x,-.098,z,.757,.125,.651)
box("633139",0,-.027,-.132,7.94,.032,2.71)
def rug(c,points,y):
    mesh([(x,y,z) for x,z in points],[tuple(reversed(range(len(points))))],c)
for s in (-1,1):
    for z,t,c in ((1.29,.027,"c99754"),(1.208,.09,"302539"),(1.105,.048,"a0674b"),
                  (1.021,.03,"b79562"),(.814,.033,"c69458"),(.766,.035,"3c2539")):
        box(c,0,-.01,-.132+s*z,7.84,.006,t)
    for i in range(-21,22):
        x=i*.18;z=-.132+s*.915
        rug("b58056" if i%2 else "965447",[(x-.082,z),(x,z+.085),(x+.082,z),(x,z-.085)],-.006)
    for j in range(-47,48):
        box("a89067",.083*j,-.013,-.132+s*1.398,.032,.01,.108)
for i in (-3,-2,-1,0,1,2,3):
    x=.875*i
    for k in range(8):
        a=k*pi*.25
        def petal(dx,dz):return (x+dx*cos(a)-dz*sin(a),dz*cos(a)+dx*sin(a))
        rug("99574b",[petal(.125,0),petal(.256,.071),petal(.39,0),petal(.256,-.071)],-.007)
        rug("57303f",[petal(.144,0),petal(.243,.039),petal(.324,0),petal(.243,-.039)],-.006)
    for r,c,y in ((.142,"b27851",-.007),(.094,"513545",-.005)):
        rug(c,[(x+r*cos(i*tau/8),r*sin(i*tau/8)) for i in range(8)],y)
finish('Riverhill runner • woven border')
# Bake soft pools of light to a vertex stream. No dependence on scene lights,
# shadow maps or the world fog around the remote portrait camera.
lights=[(abs(x),y,z,scale) for x,y,z,scale in (
    (3.33,1.13,.36,1.23),(2.39,1.25,1.38,.79),(1.98,.89,2.31,.6),
    (.813,1.96,3.5,.61),(2.38,3.56,2.22,.46),(0,3.16,1.7,.31))]
def lit(color,p,normal):
    x,y,z=p
    r,g,b=[(q/255)**2.2 for q in bytes.fromhex(color[:6])]
    if color.endswith('~'):return (r,g,b,255)
    if color.endswith('*'):
        fade=.56+.26*(y-2.33)+.1*sin(7*y+x*9)
        return (r*fade,g*fade,b*fade,190)
    ax=abs(x)
    nx,ny,nz=normal
    warm=0.
    for lx,ly,lz,power in lights:
        dx=lx-ax; dy=ly-y; dz=lz-z
        d2=dx*dx+dy*dy+dz*dz
        if d2>=6:continue
        cosine=max(0,((dx if x>=0 else -dx)*nx+dy*ny+dz*nz)/sqrt(.031+d2))
        warm+=power*(.33+cosine*.732)*max(0,1-d2/6)**2/(.29+d2)
    warm=min(warm,3.16)
    moon=exp(-((y-2.57)*.88)**2)*(.32+.37*ny+.24*abs(nx))
    shade=.086+.042*ny-.022*nz
    if y<.11:shade+=.089
    if color in [brass,edge,antique]:warm+=.163
    if y<.04:
        moon+=.164
        warm+=.263
    if color in ["891c39","741b38","8a2541","a73347"]:
        warm=.43*warm+.19
    r=r*(shade+.26*moon+warm)
    g=g*(shade*1.36+.63*moon+.496*warm)
    b=b*(shade*2.17+1.25*moon+.179*warm)
    return (r+.003,g+.004,b+.012,min(145,int(warm*64)))
def quantize(value):return min(255,round(max(0,value)**(1/2.2)*255))
def paint_mat():
    material=bpy.data.materials.new("Copper and moonlight")
    material.use_nodes=True
    tree=material.node_tree
    tree.nodes.clear()
    col=tree.nodes.new('ShaderNodeVertexColor')
    col.layer_name="Moonlight"
    emit=tree.nodes.new("ShaderNodeEmission")
    dest=tree.nodes.new("ShaderNodeOutputMaterial")
    tree.links.new(col.outputs[0],emit.inputs[0])
    tree.links.new(emit.outputs[0],dest.inputs[0])
    col.location=(-470,0);emit.location=(-235,0)
    return material
mat=paint_mat()
with (out/"RiverhillHall.bytes").open('wb') as handle:
    handle.write(b'RHL1')
    handle.write(struct.pack('<i',len(candles)))
    for lamp in candles:handle.write(struct.pack('<4f',*lamp))
    handle.write(struct.pack('<i',len(elements)))
    for label,points,faces,paints in elements:
        data=bpy.data.meshes.new(label)
        data.from_pydata([(x,z,y) for x,y,z in points],[],[tuple(reversed(face)) for face in faces])
        assert not data.validate(),label
        data.update()
        data.calc_loop_triangles()
        data.materials.append(mat)
        ob=bpy.data.objects.new(label,data)
        bpy.context.scene.collection.objects.link(ob)
        colors=data.color_attributes.new(name="Moonlight",type="FLOAT_COLOR",domain="CORNER")
        uv=data.uv_layers.new(name="Hand finish")
        colors=data.color_attributes["Moonlight"]
        raw=[]
        for face,c in zip(data.polygons,paints):
            a,d,b=face.normal
            normal=(a,b,d)
            axis=max(range(3),key=lambda i:abs(normal[i]))
            for k in face.loop_indices:
                point=points[data.loops[k].vertex_index]
                r,g,b,w=lit(c,point,normal)
                colors.data[k].color=(r,g,b,1)
                raw.append(bytes((quantize(r),quantize(g),quantize(b),w)))
                uv.data[k].uv=point[(axis+1)%3],point[(axis+2)%3]
        count=len(data.loop_triangles)
        dist.append((label,count))
        handle.write(struct.pack('<i',count*3))
        for tri in data.loop_triangles:
            for k in tri.loops:
                handle.write(struct.pack('<3f',*points[data.loops[k].vertex_index])+raw[k])

print("Hall",sum(c for label,c in dist),"triangles",len(candles),"candles",dist)
scene=bpy.context.scene
scene.render.engine="CYCLES"
scene.cycles.samples=4
scene.cycles.max_bounces=1
scene.cycles.use_denoising=False
scene.render.resolution_x=1536
scene.render.resolution_y=864
scene.render.resolution_percentage=100
scene.world=bpy.data.worlds.new("Night")
scene.world.color=(.007,.009,.02)
scene.view_settings.view_transform="Standard"
bpy.ops.object.camera_add(location=(0,-6.1,.86))
cam=scene.camera=bpy.context.object
cam.data.sensor_fit='VERTICAL'
cam.data.lens=cam.data.sensor_height/(2*math.tan(math.radians(37/2)))
cam.rotation_euler=(pi/2,0,0)
scene.render.filepath=str(home/"SeasonRoom.jpg")
scene.render.image_settings.file_format='JPEG'
scene.render.image_settings.quality=94
bpy.ops.wm.save_as_mainfile(filepath=str(home/'SeasonRoom.blend'),compress=True)
if '--review' in sys.argv:bpy.ops.render.render(write_still=True)

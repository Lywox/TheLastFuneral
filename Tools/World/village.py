# Riverhill outer districts. Called by belfry.py using the same indexed Blender helpers.
def solid(c,p,size):
    block(c,p,size)
    blockers.append((*p,*size))

def sign(label,x,y,z,width,front=True):
    # Bake Bfont contours onto an inlaid timber plaque. The runtime needs no fonts.
    face=-1 if front else 1
    block("492834",(x,y,z),(width,.81,.15))
    for i in (-1,1):
        block("e0ab5a",(x,y+.356*i,z+face*.078),(width,.044,.047))
        block(gold,(x+i*(width*.5-.081),y,z+face*.078),(.052,.69,.03))
        for k in (-1,1):
            block(gold,(x+i*(width*.5-.178),y+k*.251,z+face*.11),(.093,.093,.046),roll=.785)
    font=bpy.data.curves.new('Inscription','FONT')
    font.body=label
    font.align_x='CENTER'
    font.align_y='CENTER'
    font.resolution_u=3
    obj=bpy.data.objects.new("Carving",font)
    bpy.context.scene.collection.objects.link(obj)
    bpy.context.view_layer.update()
    mesh=obj.to_mesh()
    mesh.calc_loop_triangles()
    scale=min((width-.65)/obj.dimensions.x,.43/max(obj.dimensions.y,.01))
    # Centre using the evaluated outline to avoid clipping on ascenders.
    off=(min(pt.co.y for pt in mesh.vertices)+max(pt.co.y for pt in mesh.vertices))*.5
    pts=[(x-face*pt.co.x*scale,y+(pt.co.y-off)*scale,z+face*.093) for pt in mesh.vertices]
    part(pts,[tuple(t.vertices) for t in mesh.loop_triangles],"ebc280!")
    obj.to_mesh_clear()
    bpy.data.objects.remove(obj,do_unlink=True)
    bpy.data.curves.remove(font)

def paving(x,z,w,d):
    # The second level of the road sits above the first at junctions, preventing z fighting.
    rise=.012 if w>d else (.009 if w>4.3 else 0)
    if w>70:rise=.018
    if x==0 and z==25.9:rise=.003
    block("746e67",(x,.006+rise,z),(w,.021,d))
    stride=max(1,int(max(w,d)/1.63))
    for j in range(stride):
        t=(j+.5)/stride-.5
        for side in (-1,1):
            dx,dz=(w*t,side*d*.49) if w>d else (w*.49*side,d*t)
            block(pick(stone),(x+dx,.018+rise,z+dz),
                  (w/stride-.07,.06,.17) if w>d else (.17,.06,d/stride-.07),yaw=u(-.04,.04))
    for _ in range(int(w*d*.42)):
        dx,dz=x+u(-w*.44,w*.44),z+u(-d*.44,d*.44)
        block(pick(["877f71","81786f","5e5b59"]),(dx,u(.019,.022)+rise,dz),
              (u(.17,.5),.012,u(.10,.39)),yaw=u(-.28,.28))

for s in (-1,1):
    for z in (-10.5,0,10.5):
        paving(27*s,z,35,3.16)
    for x in (12,22,39):
        paving(s*x,-4.5 if x!=12 else -11,2.68,16 if x!=12 else 12)
        paving(s*x,17 if x!=12 else 24,2.68,17 if x!=12 else 27)
    # Coach routes, including the missing north approach links. Preserve village RNG.
    before=rnd.getstate()
    paving(s*22,4.1,4.36,8.6)
    paving(s*22,-5.6,4.36,10.5)
    paving(s*22,17.1,4.36,13)
    paving(s*26,23.6,12,4.22)
    rnd.setstate(before)
    for z in (-8,2.28,12.72):
        lantern(s*18,z)
    for z in (-12.6,2.43,8,22.4):
        lantern(s*37,z)
    for x in (12,22,39):
        paving(s*x,-27.3,2.8,5.3)
paving(0,-18,2.3,18.5)
paving(0,-31.95,86,11)
paving(0,23.8,29,3.3)
paving(0,25.9,4.1,2)
paving(0,-45,67,3.65)
finish("Riverhill cobbled lanes")

def cask(x,z):
    cone("714833",x,.06,z,.34,.56,.42,10)
    cone("875639",x,.62,z,.42,.56,.34,10)
    for y,r in ((.19,.37),(.57,.431),(1.03,.38)):
        cone(iron,x,y,z,r,.087,r,10)
    blockers.append((x,.62,z,.73,1.24,.73))

def case(x,z,w=1):
    solid("9c6742",(x,w*.5,z),(w,w,w))
    for s in (-1,1):
        for q in (-1,1):
            block(wood,(x+s*w*.44,.5*w,z+q*w*.44),(.14,w+.04,.14))
            block(wood,(x,w*.5*(1+s*.86),z+q*w*.49),(w,.133,.09))
        block(wood,(x,.5*w,z+w*.51*s),(1.23*w,.1,.075),roll=.785)

def roof(x,z,y,w,d,palette):
    for side in (-1,1):
        block(palette[0],(x+side*w*.25,y+.154*w,z),(.61*w,.21,d),roll=-side*.55)
        for j in range(6):
            for k in range(4):
                block(pick(palette),(x+side*(.5+j)*w/12,y+(.5+5-j)*w*.051+.11,z+d*((k+.5)/4-.5)),
                      (w*.114,.115,d*.247),roll=-side*.5)
        for end in (-1,1):
            block("704632",(x+side*w*.25,y+.154*w,z+end*d*.5),(.63*w,.29,.31),roll=-side*.55)
            block("976a45",(x+side*w*.25,y+.154*w+.16,z+end*d*.5),(.64*w,.081,.33),roll=-side*.55)
    block("65402b",(x,y+.313*w,z),(.34,.34,d+.58),roll=.7)

def painted_window(x,y,z,face):
    block("412e2f",(x,y,z),(1.31,1.68,.2))
    block(pick(["ffbe69!","e9925a!","ffc980!"]),(x,y,z+face*.12),(1.05,1.43,.07))
    block(wood,(x,y,z+face*.17),(.08,1.49,.09))
    block(wood,(x,y+.19,z+face*.17),(1.09,.088,.1))
    block("ab8462",(x,y-.82,z+face*.078),(1.52,.16,.46))

def workplace(x,z,name,pigment,tiles,open_hall=True):
    # Timbers and stucco infill. The wide central doors connect two streets.
    if not open_hall:
        solid(pigment,(x,2.71,z),(7.56,5.43,7.12))
    if open_hall:
        block("895942",(x,.04,z),(7.39,.07,7.08))
    for side in (-1,1):
        if open_hall:
            solid(pigment,(x+side*3.72,2.8,z),(.25,5.6,7))

        for i in (-1,0,1):
            block(wood,(x+side*3.76,2.77,z+3.52*i),(.29,5.54,.31))
        for h in (.23,3.47,5.38):
            block(wood,(x+side*3.75,h,z),(.28,.24,7.27))
    for face in (-1,1):
        front=z+face*3.5
        if open_hall:
            for side in (-1,1):
                solid(pigment,(x+side*2.65,1.68,front),(2.3,3.36,.21))
            block(pigment,(x,4.46,front),(7.54,2.26,.21))
            block(wood,(x,3.28,front+face*.1),(3.39,.24,.25))
        else:
            block("5d352c",(x,1.4,front+face*.11),(2.66,2.8,.19))
        for side in (-1,1):
            for dx in (1.47,3.61):
                block("51343a",(x+dx*side,2.76,front+face*.12),(.21,5.5,.24))
            painted_window(x+side*2.57,1.82,front+face*.16,face)
            for j in range(2):
                block("543434",(x+side*2.52,4.4,front+face*.14),(2.64,.124,.157),roll=(1-j*2)*.65)
        for h in (3.39,5.43):
            block("603935",(x,h,front+face*.13),(7.74,.23,.28))
        for j in range(9):
            block(pigment,(x,5.64+j*.254,front),(7.53-.833*j,.26,.228))
        painted_window(x,6.16,front+face*.13,face)
        if open_hall:
            sign(name,x,3.99,front+face*.19,3.53,face<0)
            lantern(x+face*1.97,front+face*.81)
    roof(x,z,5.28,8.39,8.32,tiles)
    block("836352",(x+2,7.4,z-.9),(.91,3.9,.83))
    for j in range(3):
        block(pick(stone),(x+2,9.15-.18*j,z-.9),(1.12,.14,1.02))
    if open_hall:
        # Counter and wall racks flank a through aisle.
        solid("6e422e",(x-2.71,.53,z),(1.12,1.06,3.93))
        block("b98b5e",(x-2.71,1.11,z),(1.29,.13,4.12))
        for j in range(4):
            block("654033",(x+3.18,.52+j*.61,z),(.75,.114,4.08))
        blockers.append((x+3.18,1.22,z,.75,2.5,4.08))
        for j in range(3):
            for k in range(7):
                q=z+.49*(k-3)
                if name not in ("WORKSHOP","TAVERN","MAPLE","IRIS","PIPER"):
                    block(pick(["486773","9c5045","605e43","b79e79"]),(x+3.1,.78+j*.61,q),(.51,.4,.37))
                    block("e8d7aa",(x+2.835,.78+j*.61,q),(.033,.107,.22))
                else:
                    cone("507b68",x+3.14,.59+j*.61,q,.108,.26,.12)
                    cone("507b68",x+3.14,.85+j*.61,q,.12,.13,.046)
                    cone(gold,x+3.14,.98+j*.61,q,.047,.08,.047)
        if name not in ("OFFICE","MORGUE","TAVERN","WORKSHOP"):
            stripe=("7e3642","325f5c","343550","a05334")[int(abs(x)+z+(x>0))%4]
            block(stripe,(x,.084,z),(3.14,.015,5.78))
            for d in (-1,1):
                for k in (0,1):
                    block(gold,(x+d*(1.49-k*.12),.096,z),(.044,.012,5.64))
                    block(gold,(x,.096,z+d*(2.77-k*.12)),(2.87,.01,.044))
                for j in range(13):
                    block("c59e6b",(x+.23*(j-6),.088,z+d*2.944),(.09,.014,.138))
                block("6b392d",(x-3.54,2.7,z+d*.91),(.112,1.78,1.34))
                block(gold,(x-3.475,2.7,z+d*.91),(.044,1.59,1.17))
                block(stripe,(x-3.44,2.7,z+d*.91),(.045,1.48,1.06))
                block("dbb690",(x-3.41,2.83,z+d*.91),(.064,.57,.37))
                block(wood,(x-3.39,3.127,z+d*.91),(.067,.22,.51))
                block("282938",(x-3.40,2.27,z+d*.91),(.06,.52,.81))
                for k in range(3):
                    q=z+1.45*d+.19*k
                    cone(gold,x-2.65,1.18,q,.13,.12,.055)
                    cone("ffebc1",x-2.65,1.3,q,.057,.19+k*.1,.056)
                    cone(glow,x-2.65,1.49+k*.1,q,.057,.16)
            for j in range(5):
                block("d4ab79",(x,.098,z+(j-2)*1.02),(.68,.011,.68),yaw=.785)
                block(stripe,(x,.107,z+(j-2)*1.02),(.48,.01,.48),yaw=.785)
        elif name=="OFFICE":
            for j in range(6):
                block("eee1b9",(x-2.57,1.2+j*.025,z+u(-.12,.12)),(.63,.02,.42),yaw=u(-.23,.23))
            cone(iron,x-2.52,1.18,z+.8,.18,.09,.18)
            cone(gold,x-2.52,1.27,z+.8,.16,.16,.051)
            sign("NO REFUNDS",x,3.1,z-2.08,3.1,False)
            block(wood,(x,3.64,z-2.08),(7.22,.34,.22))
        elif name=="MORGUE":
            block("433037",(x-2.71,1.24,z),(.95,.16,2.28))
            for side in (-1,1):
                block("754638",(x-2.71+side*.43,1.46,z),(.11,.55,2.28))
                block("754638",(x-2.71,1.46,z+side*1.09),(.81,.55,.098))
                block(gold,(x-2.71+side*.5,1.48,z),(.12,.12,.64))
        elif name=="WORKSHOP":
            for j in range(4):
                block("996c41",(x-2.81,1.98,z+j-1.5),(.1,1.58,.1))
                block("958d83",(x-2.8,1.51,z+j-1.5),(.095,.52,.38))
                block(gold,(x-2.81,2.66,z+j-1.5),(.13,.115,.28))
        else:
            for j in range(3):
                cone("ccb38a",x-2.24,1.18,z+j-1,.148,.26,.15)
                cone("fff5d0",x-2.24,1.43,z+j-1,.156,.07,.155)
            for j in (-1,1):
                cask(x+2.79,z+j*2.56)
        lights.append((x,2.6,z))
        block(wood,(x,3.51,z),(7.5,.23,.24))
        pole(iron,(x,3.6,z),(x,2.91,z),.04)
        cone(glow,x,2.55,z,.19,.4,.23)
        cone(iron,x,2.91,z,.31,.23)
    finish(name+" house "+str(x)+" "+str(z))

russet=["86413a","984539","a45442","763439"]
green=["3c6161","426c5a","48716a","365751"]
for pos,name,tone,tiles in [(-30,"OFFICE","dfba87",russet),(-21,"MORGUE","bdbaaa",slate),
                            (21,"WORKSHOP","b0b999",green),(30,"TAVERN","ce946d",russet)]:
    workplace(pos,-22,name,tone,tiles)
exec(compile((here/"estates.py").read_text(encoding="utf8"),"estates.py","exec"))

# Cemetery gates and paired mausoleums
for s in (-1,1):
    x=s*30
    z=15
    solid("707579",(x,2,18.9),(7.53,4,.3))
    for dx in (-3.55,3.55):
        solid(dark,(x+dx,2,15.7),(.38,4,6.45))
        for j in range(6):
            block(trim,(x+dx,.36+j*.673,12.67),(.72,.633,.76))
        cross(x+dx,4,12.67,.84,gold)
    for j in (-1,1):
        solid(pick(stone),(x+j*2.65,2,12.75),(1.7,4,.41))
        block("6d4342",(x+j*2.47,.62,16),(.97,1.22,2.63))
        block(trim,(x+j*2.47,1.28,16),(1.05,.23,2.72))
        blockers.append((x+j*2.47,.7,16,1,1.42,2.68))
        lantern(x+j*2.57,12.04)
    for j in range(4):
        block(slate[j],(x,4.14+j*.42,15.51),(8.33-j*1.76,.43,7.36-j*1.56))
    cone(gold,x,5.92,15.51,.33,.44,.13)
    cross(x,6.3,15.51,1.32,trim)
    block(dark,(x,3.62,12.75),(3.87,.82,.44))
    sign("MAUSOLEUM" if s==1 else "EVERMORE",x,3.62,12.44,3.86)
    window(x,1,18.79,.76,1.41)
    lights.append((x,1.85,17.5))
    for lane in (17.85,26.45,29,33):
        for j in (-2,-1,1,2):
            x=lane*s+u(-.14,.14)
            z=(j*3.65+u(-.42,.42)) if lane>=29 else ((4.29 if abs(j)==1 else 6.33)*(1 if j>0 else -1)+u(-.09,.09))
            # Family monuments flank the cemetery instead of the coach lanes.
            x=s*18.63
            z=57.3+(17.85,26.45,29,33).index(lane)*4.64+(-2,-1,1,2).index(j)*1.16
            h=u(.78,1.26)
            solid("73777a",(x,.14,z),(1.3,.28,.74))
            if rnd.random()>.32:
                arch(pick(stone),x,.24,z,.48,h,.31)
                cross(x,.48,z-.19,h*.91,trim)
                for k in range(2):
                    block(dark,(x,.4+k*.095,z-.163),(.41,.046,.025))
            else:cross(x,.19,z,h*1.34,trim)
            blockers.append((x,.82,z,.94,1.64,.42))
            if lane==29:
                cone("cab797",x-.43,.25,z-.45,.08,.24,.08)
                cone(glow,x-.43,.49,z-.45,.043,.123)
    finish(("East" if s==1 else "West")+" family tombs")
# Market well and half-timbered stalls
for i in range(16):
    a=i*tau/16
    block(pick(stone),(1.12*sin(a),.54,-32+1.12*cos(a)),(.45,1.08,.33),yaw=a)
    block(trim,(1.12*sin(a),1.09,-32+1.12*cos(a)),(.49,.14,.41),yaw=a)
cone("396074",0,.68,-32,1.12,.04,1.12,16)
blockers.append((0,1.63,-32,2.86,3.26,2.16))
for s in (-1,1):
    block(wood,(1.31*s,1.76,-32),(.21,3.52,.23))
    lantern(2.23*s,-32)
roof(0,-32,3.06,4.2,3.4,green)
sign("RIVERHILL",0,2.64,-33.48,3.22)
sign("MARKET",0,2.64,-30.52,3.22,False)
pole(wood,(-1.71,2.04,-32),(1.71,2.04,-32),.131)
pole(gold,(0,1.27,-32),(0,2.14,-32),.035)
cone(wood,0,.92,-32,.26,.41,.31)
for s in (-1,1):
    for index in range(3):
        x=(10+7*index)*s
        z=-31.9
        solid(wood,(x,.52,z),(4.318,1.04,1.38))
        block("ae7952",(x,1.1,z),(4.38,.12,1.49))
        for dx in (-2.08,2.08):
            block(wood,(x+dx,1.67,z),(.18,3.34,.17))
        for j in range(11):
            c=["98474b","526274","578070"][index] if j%2 else "e7bf87"
            block(c,(x+(j-5)*.466,3.13,z),(.47,.12,2.84))
            for dz in (-1.41,1.41):
                block(c,(x+(j-5)*.466,2.96,z+dz),(.46,.32,.113))
        case(x-2.99*s,z,.85)
        cask(x+2.72*s,z-.21)
        for k in range(3):
            block("795038",(x-1.11+k*1.11,1.23,z),(.94,.22,1.12))
            for j in range(8):
                cone(["c85532","adb958","e0ab53"][k],x-1.11+k*1.11+u(-.32,.32),1.29,z+u(-.42,.42),.116,.19,.14,5)
        lights.append((x,2.47,z))
        cone(glow,x,2.41,z,.18,.46,.117,6)
    # Small hand cart
    x=33*s
    solid(wood,(x,.69,-32),(1.48,.32,3.51))
    for side in (-1,1):
        for j in range(3):
            block("9b673d",(x+side*.71,1.01+j*.19,-32),(.13,.168,3.53))
        for k in range(12):
            a=k*pi/6
            def rim(t):return(x+side*.92,.72+.72*sin(t),-32+.72*cos(t))
            pole(iron,rim(a),rim(a+pi/6),.096)
            pole("996c4a",(x+side*.92,.72,-32),rim(a),.051)
        block(wood,(x+side*.55,.71,-34.61),(.1,.139,2.14))
    # Street lamps
    for dx in (7,20,30,43):
        lantern(dx*s,-35.85)
finish("Market square")
# Southern river and three footbridges
block("42748a",(0,-.68,-40),(121,.12,5.42))
for _ in range(152):
    block("6ca3b2",(u(-49,49),-.613,-40+u(-2.3,2.3)),(u(.41,1.78),.019,.055))
for x in (0,-30,30):
    for i in range(19):
        block(pick(["906043","a8754c","754c38"]),(x,.012,-42.79+i*.31),(4.63,.11,.294))
    for side in (-1,1):
        for h in (.44,1.18):
            block("714635",(x+side*2.11,h,-40),(.14,.16,6.28))
        blockers.append((x+side*2.11,1.2,-40,.2,2.6,5.98))
        for i in (-1,0,1):
            block(wood,(x+side*2.11,.76,-40+i*3),(.26,1.56,.24))
        lantern(x+side*2.11,-42.96,1.66)
for x,w in [(-41,18),(-15,26),(15,26),(41,18)]:
    for side in (-1,1):
        z=-40+2.5*side
        block(dark,(x,-.26,z),(w,1.54,.42))
        block(trim,(x,.55,z),(w,.21,.53))
        block(iron,(x,1.41,z),(w,.17,.16))
        for i in range(int(w)):
            block(iron,(x-w*.5+i+.5,.93,z),(.095,1.26,.1))
    blockers.append((x,1.46,-40,w,5.46,5.25))
finish("River and footbridges")
# Underground ossuary. Entry at z=27, flat hall at -3.25 and second exit at z=47.
for side in (-1,1):
    solid(dark,(4.17*side,-.11,37),(.38,6.87,20))
    block(trim,(4.17*side,3.34,37),(.61,.24,20.54))
    for end in (-1,1):
        z=37+end*9.88
        solid("78757b",(side*2.95,1.6,z),(2.18,3.6,.57))
        lantern(side*2.71,z+end*.85)
        for j in range(4):
            block(trim,(side*1.97,.38+j*.81,z),(.48,.74,.86))
    for q in (33.8,36.94,40.14):
        solid("837f7e",(side*3.56,-1.55,q),(.83,3.4,.61))
        block(trim,(side*3.56,-.24,q),(1.08,.21,.74))
        for j in range(4):
            y=-3.21+j*.7
            block("867a6a",(side*3.54,y,q+1.42),(.94,.13,2.27))
            if j<3:
                block("744e39",(side*3.64,y+.29,q+1.42),(.74,.39,1.95))
                block(gold,(side*3.21,y+.29,q+1.42),(.15,.15,.22))
    blockers.append((side*3.51,-1.7,37.55,.97,3.73,9.28))
    for z in (33.66,36.97,40.1):
        for dx in range(3):
            h=u(.2,.67)
            x=side*(2.48+dx*.14)
            cone(trim,x,-3.25,z,.065,h,.065)
            cone(glow,x,-3.25+h,z,.048,.13)
        lights.append((side*2.5,-2.13,z))
    front=side<0
    z=37+side*9.88
    solid(dark,(0,3.64,z),(8.21,.85,.58))
    sign("OSSUARY",0,3.64,z+side*.38,3.97,front)
    sign("OLD CRYPT",0,-.07,37+side*4.67,3.31,front)
    for i in range(26):
        block(pick(stone),(0,-3.25+i*.125-.07,37+side*(3.5+i*.25+.125)),(8,.13,.26))
    for i in range(6):
        z=37+side*(4.8+i*.91)
        block(slate[i%4],(0,.34+.375*i,z),(8.4,.14,1.03))
for i in range(14):
    block(pick(stone),(0,-3.31,33.75+i*.5),(8,.122,.489))
solid(dark,(0,.26,37),(8.68,.59,9.27))
for j in range(6):
    block(pick(moss),(0,.61+j*.26,37),(8.36-j*1.28,.34,9.4-j*.64))
finish("The underground ossuary")

# Pilgrims' shrine
for s in (-1,1):
    lantern(12+s*2.1,39)
    solid(pick(stone),(12+s*1.84,1.58,41),(.56,3.18,.56))
    block(trim,(12+s*1.84,3.14,41),(.83,.29,.83))
block(dark,(12,3.49,41),(4.5,.64,.76))
sign("THE GROVE",12,3.48,40.51,3.72)
cross(12,3.85,41,1.83,gold)
solid("7a868d",(12,.56,41),(2.43,1.12,.88))
for i in range(6):
    cone(glow,11.2+i*.31,1.13,41,.09,u(.13,.46),.04)
finish("Grove shrine")

def pine(x,z,h):
    # Preserve tree generation order while clearing the cemetery and chapel walk.
    if z>54 and abs(x)<21:
        z=max(z,80.4)
    if 23<z<51 and 4.5<abs(x)<9.3:
        x=14.8 if x>0 else -14.8
    cone("43373b",x,-.23,z,.042*h,h*.73,.016*h,7)
    for k in range(4):
        cone(pick(["284947~","254e42~","24403f~","36604f~"]),x,h*(.255+.157*k),z,h*(.23-.033*k),h*.38,.028*h,7)
    if abs(x)<114 and abs(z)<82:
        blockers.append((x,h*.31,z,.067*h,.62*h,.067*h))
# County roads and wooded boundaries.
for s in (-1,1):
    for d in (-1,1):
        paving(75*s,10.5*d,66,5.32)
        paving(61*s,31.25*d,5.26,46.54)
        paving(78*s,52*d,39.6,5.11)
        paving(90*s,36.83*d,39.8,3.45)
        for a in (46,77,99):paving(a*s,d*14.08,3.35,6.03)
        paving(s*92,d*56.72,3.31,5.17)
        for a,b in ((57,14.61),(65.2,29),(79,48.23),(87,13.86),(65,56)):lantern(s*a,d*b)
        for a in (40,68):
            for k in range(2):
                for j in range(7):
                    q=s*(a+j*2.25);t=d*(58.48+k*8.57)
                    cone("533a32",q,0,t,.24,2.48,.21)
                    cone("45673d",q,1.95,t,1.83,2.67,.66)
                    cone("678048",q,3.31,t,1.34,1.61,.23)
                    blockers.append((q,1.16,t,.39,2.33,.39))
        # Dry stone paddock and the turning mill tower.
        mx=s*34;mz=d*65
        cone("ac9577",mx,0,mz,3.14,10.9,2.14,12)
        blockers.append((mx,5.4,mz,5.3,10.8,5.3))
        cone("884236",mx,10.72,mz,2.71,4.07,.14,12)
        for k in range(4):
            r=.35+k*pi/2
            block(wood,(mx+cos(r)*3.33,8+sin(r)*3.33,mz-d*3.18),(6.69,.19,.22),roll=r)
            block("d2b688",(mx+cos(r)*4.38,8+sin(r)*4.38,mz-d*3.33),(4.24,1.02,.12),roll=r)
            for j in range(6):
                q=2.58+j*.67
                block(wood,(mx+cos(r)*q,8+sin(r)*q,mz-d*3.41),(.097,1.16,.13),roll=r)
        for k in range(5):
            block(pick(stone),(s*(35+3*k),.46,d*72),(2.86,.93,.62))
        finish("Orchards "+str(s)+" "+str(d))
    paving(61*s,0,5.31,20.25)
    paving(70*s,0,75,4.43)
    paving(105*s,0,4.45,25.32)
    paving(22*s,47.8,3.74,47.28)
    paving(38*s,52,49,4.06)
    paving(s*31,-49,56.28,3.81)
    finish("Turnpike "+str(s))
paving(0,52,28.75,4.05)
finish("Mill lane")
for side in (-1,1):
    for x in (-1,1):
        for i in range(68):
            dx,dz=(u(108.9,125),u(0,84)) if i%2 else (u(1,108),u(76.5,93))
            pine(x*dx,side*(62 if dx>103 and abs(dz-52)<7 else dz),u(6.52,16.4))
        for _ in range(27):
            a,b=pick([(u(9,17),u(28,35)),(u(38,55),u(33,46)),(u(67,101),u(40,46)),(u(8,25),u(59,74))])
            if side<0 and 32<b<46 and a<50 or abs(a-12)<2 or abs(a-22)<2.5 or abs(a-61)<3:continue
            pine(x*a,side*b,u(5.21,10.87))
        finish("Woods "+str(x)+" "+str(side))
    for k in range(2):
        for j in range(38):
            a=-518+j*28
            x,z=(a,side*u(511,527)) if not k else (side*u(512,530),a)
            cone(pick(["575c6d","586576","485664"]),x,-1,z,9.8,u(5.8,16),2.2,7)
            h=u(23.73,54)
            cone("495875",x*1.22,-2,z*1.22,u(13,29),h,.65,6)
            cone("a9bbc8",x*1.22,h*.79-2,z*1.22,3.92,h*.21,.69,6)
        blockers.append((0 if not k else 501*side,4.4,501*side if not k else 0,1004 if not k else 2,11,2 if not k else 1004))
    finish("Highlands "+str(side))
for j in range(6):
    for _ in range(2150):
        x,z=u(-112,112),u(-80,80)
        if abs(x)<20 and 54<z<79:continue
        if abs(x)<16 and abs(z)<20:continue
        if -52<z<-26 and abs(x)<55 or (z>26 and abs(x)<4.6):continue
        if min(abs(z),abs(abs(z)-10.5),abs(abs(z)-52),abs(abs(z)-36.8))<2.95:continue
        if min(abs(abs(x)-22),abs(abs(x)-39),abs(abs(x)-12),abs(abs(x)-61),abs(abs(x)-105))<2.9:continue
        if abs(z+22)<4.36 and (15<abs(x)<35 or abs(x)<1.9):continue
        if 11<z<20 and abs(abs(x)-30)<4:continue
        if any(abs(x-a)<7.5 and abs(z-b)<10.36 for a,b in plots_county):continue
        h=u(.15,.52)
        for k in (-1,0,1):
            dx=x+k*.081
            part([(dx-.07,0,z),(dx+h*k*.51,h*u(.57,1.43),z+u(-.14,.14)),(dx+.06,0,z+.05)],[(0,1,2)],pick(moss)+"~")
    finish("Wild meadow "+str(j))

# North Rest. Both gates line up with the paths either side of the crypt.
for s in (-1,1):
    paving(s*7,40,2.35,32)
    for x,w in [(s*2.42,4.84),(s*14.53,10.84)]:
        solid("76695e",(x,.33,55.35),(w,.66,.42))
        block(trim,(x,.71,55.35),(w,.14,.49))
        block(iron,(x,1.23,55.35),(w,.071,.058))
        for j in range(int(w/.32)):
            q=x-w/2+(j+.5)*.32
            block(iron,(q,1.08,55.35),(.044,.77,.044))
            cone(gold,q,1.45,55.35,.066,.18,.001,4)
    for a in (4.92,9.08):
        solid(dark,(s*a,1.1,55.35),(.56,2.2,.61))
        block(trim,(s*a,2.23,55.35),(.78,.19,.79))
        lantern(s*a,55.35,2.34)
    sign("NORTH REST",s*7,3.21,55.35,4.65,True)
    solid("645e52",(s*19.9,.6,66.25),(.39,1.2,22))
    block(trim,(s*19.9,1.23,66.25),(.51,.14,22))
    for z in (58,65,72):
        lantern(15.85*s,z)
solid("645e52",(0,.6,77.25),(40,1.2,.44))
block(trim,(0,1.23,77.25),(40,.15,.58))
for z in (57.35,65):
    for j in range(-13,14):
        block(pick(stone),(j*1.09,.009,z),(1.048,.06,1.29),yaw=u(-.018,.018))
for x,z in [(-14,61),(-7,61),(0,61),(7,61),(14,61),(-10.5,69),(-3.5,69),(3.5,69),(10.5,69)]:
    # Leave the centre open for the moving earth.
    solid("63594e",(x,.15,z+1.73),(1.58,.3,.55))
    arch(pick(stone),x,.3,z+1.73,.57,.94,.32)
    cross(x,.62,z+1.54,.81,trim)
    for k in (-1,1):
        block("8e7760",(x+k*.86,.048,z),(.13,.12,2.91))
        cone(trim,x+k*.61,.32,z+1.64,.091,.24,.084)
        cone(glow,x+k*.61,.56,z+1.64,.068,.16,.013)
    lantern(x+1.24,z+1.95)
finish("North Rest burial ground")


# The long parish roads. Keep a wide verge for a stalled hearse.
def highway(x,z,w,d):
    block("79716a",(x,.009,z),(w,.031,d))
    for side in (-1,1):
        if w>d:block("999080",(x,.031,z+side*(d/2-.14)),(w,.012,.115))
        else:block("999080",(x+side*(w/2-.14),.03,z),(.115,.012,d))
    for j in range(int(max(w,d)/8)):
        a=(j+.5)*8-max(w,d)/2
        block("c0b291",(x+(a if w>d else 0),.032,z+(a if d>w else 0)),(2 if w>d else .125,.025,.125 if w>d else 2))
for s in (-1,1):
    block("46604b",(s*310,-.22,0),(380,.43,1000))
    block("46604b",(0,-.22,s*(296 if s>0 else 295)),(240,.43,408 if s>0 else 410))
    highway(s*145,0,7.8,708)
    for z in (-350,-180,180,350):
        highway(s*295,z,308,7.25)
    for z in (-52,52):
        highway(s*162,z,130,7.25)
    highway(0,s*350,284,7.19)
    highway(0,s*180,284,7.19)
    finish("District roads "+str(s))
for i,(x,z) in enumerate(plots_county[16:]):
    side=1 if z>0 else -1
    paving(x,z-side*9.34,3.75,6.32)
    for dx in [-9,9]:lantern(x+dx,z-side*7.6)
    for j in (-1,1):
        cx=x+24*j
        if i==0:
            solid("d7ddd3",(cx,5.5,z),(20,11,12))
            for level in range(3):
                for k in range(7):painted_window(cx+2.6*(k-3),1.8+3.3*level,z-6.12,-1)
            block("943734",(cx,12.7,z),(1,4,.6));block("943734",(cx,12.7,z),(4,1,.6))
        elif i==1:
            cone("b9a28b",cx,0,z,4.8,12,4.8,12)
            cone("483247",cx,12,z,5.2,9,.1,12)
            blockers.append((cx,6,z,8.9,12,8.9))
        elif i==2:
            block("416579",(cx,.05,z+12),(27,.16,31))
            for k in (-1,1):
                block("73412f",(cx+k*6,.43,z+10),(2,.64,6))
                pole(wood,(cx+k*6,.64,z+10),(cx+k*6,6,z+10),.09,.08,8)
                block("e2d1a1",(cx+k*6+1.24,4,z+10),(2.42,3,.14))
        elif i==3:
            for k in range(30):pine(cx+u(-12,12),z-u(-5,25),u(8,23))
        elif i in (4,5):
            for k in range(3):
                h=u(15,42)
                solid("62545a" if i==5 else "78767b",(cx+j*14*k,h/2,z),(12,h,11))
                if i==5:cone("9a5746",cx+j*14*k,h,z,2.1,15,1.4)
                else:
                    for m in range(1,int(h/3.1)):block("d1ac76!",(cx+j*14*k,m*3.1,z-5.55),(9,.9,.14))
        elif i==6:
            for k in range(12):
                q=cx+(k%4)*2.25
                solid("85827f",(q,.65,z-(k//4)*4),(.86,1.3,.45))
                cross(q,1.26,z-(k//4)*4,.71,wood)
        else:
            workplace(cx,z,"INN","ba8a65",russet,False)
            cone("59667a",cx,-2,z+58,42,79,3,7)
            cone("d6dcdf",cx,62,z+58,10,16,2,7)
    finish("Outpost "+str(i))
for s in (-1,1):
    for d in (-1,1):
        for k in range(440):
            x,z=u(10,496),u(8,495)
            if x<128 and z<100 or abs(x-145)<8 or min(abs(z-a) for a in (52,180,350))<9:continue
            if any(abs(x*s-a)<49 and abs(z*d-b)<24 for a,b in plots_county):continue
            pine(s*x,d*z,u(6,19))
        finish("Backcountry "+str(s)+" "+str(d))

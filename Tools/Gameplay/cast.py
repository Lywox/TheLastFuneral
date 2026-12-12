"""Original Riverhill cast. Author in Unity axes. Blender export and inspection via -P."""
from pathlib import Path
import bpy, sys, math, json, struct, hashlib
from math import pi, cos, sin
from mathutils import Vector as V, Quaternion

home=Path(__file__).resolve().parent
dest=home.parents[1]/"Assets/_TheLastFuneral/Gameplay/Resources"
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
palette="""181822 262139 403047 302026 64352b a4562b d88e42 87858b
e5d9a8 f7eace fffdf1 af7865 ffc590 d98069 b67855 804431
442b34 733f3c 9e5440 bc7552 efab6f f3cc8b 86444b d0664a
23293b 323955 4a5571 69738e 283d42 32615d 438576 93bf9a
481e35 832d42 b8454c ed794d 332744 694575 96628a cf92ad
44352b 635238 877345 b59f64 4c322f 6d4533 995938 d08a4d
172f47 265275 307d91 7ac3be 696460 9b9a8a cbcbb8 e4dbc6
9b6134 eab35e fff0a3 90a2ad bdccd7 defff5 ffd66a 5bfeda""".split()
materials=[]
for i,col in enumerate(palette):
    m=bpy.data.materials.new(col)
    rgb=[(c/255)**2.2 for c in bytes.fromhex(col)]
    m.diffuse_color=(*rgb,1)
    if 56<=i<=60:m.metallic=.6
    if i>=61:
        m.use_nodes=True
        bsdf=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
        bsdf.inputs['Base Color'].default_value=(*rgb,1)
        bsdf.inputs['Emission Color'].default_value=(*rgb,1)
        bsdf.inputs['Emission Strength'].default_value=1.8
    materials.append(m)
def blender(p):return (p[0],-p[2],p[1])
def xyz(p):return (p.x,p.z,-p.y)
def joint(label,p,base=None):
    global current
    current=len(joints)
    joints.append((label,V(p),base))
    return current
def skin(i):
    global current
    current=i
def loft(pos,levels,color,n=12,spin=0,rotation=None,smooth=True):
    first=len(points)
    q=rotation or Quaternion((0,0,1),spin)
    for y,w,d in levels:
        for i in range(n):
            angle=(i+.5)*2*pi/n
            p=V(pos)+q@V((cos(angle)*w,y,sin(angle)*d))
            points.append(blender(p));weights.append(current)
    def add(face,s):faces.append(face);tones.append(color);rounded.append(s)
    add(tuple(range(first,first+n)),False)
    for j in range(len(levels)-1):
        for i in range(n):
            a=first+j*n+i;b=first+j*n+(i+1)%n
            add((a,a+n,b+n,b),smooth)
    add(tuple(range(len(points)-1,len(points)-n-1,-1)),False)
def orb(pos,r,c,spin=0,n=10):
    a,b,d=r if isinstance(r,tuple) else (r,r,r)
    loft(pos,[(b*sin(t),a*cos(t),d*cos(t)) for t in (-1.38,-.83,-.31,.31,.83,1.38)],c,n,spin)
def pipe(p,q,r,c,s=None,n=8):
    vec=V(q)-V(p); h=vec.length; s=s if s is not None else r
    loft(p,[(0,r,r),(h,s,s)],c,n,rotation=V((0,1,0)).rotation_difference(vec))
def tile(p,w,h,d,c,a=0):
    w*=.7;d*=.7;h*=.5
    b=min(w,d,h)*.19
    loft(p,[(-h,w-b,d-b),(-h+b,w,d),(h-b,w,d),(h,w-b,d-b)],c,4,a,smooth=False)
def oval(p,r,h,d,c,a=0):
    loft(p,[(-h/2,r*.95,d*.95),(-h*.32,r,d),(h*.32,r,d),(h/2,r*.95,d*.95)],c,16,a)
def loop(p,r,t,c,squish=1,n=14):
    def at(i):
        u=i*2*pi/n
        return V(p)+V((r*cos(u),r*sin(u)*squish,0))
    for i in range(n):pipe(at(i),at(i+1),t,c,n=6)
def flower(p,c):
    for k in range(5):
        a=2*pi*k/5
        orb(V(p)+V((.031*cos(a),.031*sin(a),.0)),(.031,.019,.017),c,a,n=6)
    orb(V(p)+V((0,0,.018)),.019,59,n=6)
def bow(y,z,c):
    for side in (-1,1):
        tile((side*.055,y,z),.078,.082,.049,c,side*.19)
    tile((0,y,z+.01),.044,.052,.053,56,.14)
def sleeve(a,b,r,c):
    v=V(b)-V(a)
    pipe(a,b,r,c,r*.85,10)
    orb(a,(r,r,r),c)
    pipe(V(a)+v*.75,b,r*1.02,44,r*.93)
    pipe(V(a)+v*.76,V(a)+v*.8,r*1.04,57)
def fist(p,side,c,fp=False):
    v=V(p)
    if fp:
        orb(v,(.069,.073,.081),c)
        for k in range(4):
            root=v+V((-.027*side,.039-k*.028,.048))
            tip=root+V((-.061*side,-.005,-.013))
            pipe(root,tip,.017,c,.015)
            orb(tip,.016,c,n=6)
        orb(v+V((-.041*side,.046,-.022)),(.05,.032,.038),c,side*.4)
    else:
        orb(v,(.07,.078,.075),c)
        for k in range(4):
            root=v+V((side*(.046-k*.029),-.032,.02))
            pipe(root,root+V((0,-.047,.007)),.017,c)
            orb(root+V((0,-.047,.007)),.017,c,n=6)
        orb(v+V((-.034*side,-.005,.067)),(.032,.049,.031),c,side*.41)
def face(role,hair,skinTone,guest):
    # Faces differ in shape, expression, grooming, age and spectacles.
    heavy=role==1 and guest<0
    wide=.249 if heavy else .223 if role==2 else .205
    haircap=hair
    loft((0,1.4,0),[(-.202,wide*.51,.122),(-.172,wide*.85,.151),(-.065,wide,.193),(.08,wide*.97,.19),(.153,wide*.77,.154),(.191,.129,.113)],skinTone,18)
    orb((0,1.47,-.058),(wide*1.07,.16,.175),haircap,n=14)
    for side in (-1,1):
        orb((side*wide,1.365,.004),(.05,.069,.043),skinTone,side*-.36)
        orb((side*(wide+.006),1.36,.034),(.026,.032,.018),11)
        orb((side*(wide-.035),1.462,.078),(.044,.094,.056),hair,-.22*side)
        for j in range(3):
            orb((side*(.119+j*.029),1.531-j*.028,.124-j*.016),(.052,.076,.045),hair,side*.37)
        x=side*.085
        orb((x,1.407,.165),(.064,.075,.048),10,n=12)
        orb((x-side*.009,1.404,.207),(.03,.044,.015),0)
        orb((x-.012,1.423,.222),.009,10,n=6)
        orb((side*.092,1.492,.181),(.078,.02,.024),haircap,side*[-.27,.25,.14,-.42][role])
        if role==3:
            loop((x,1.41,.207),.079,.014,57,1.055)
            pipe((side*.155,1.428,.2),(side*wide,1.433,-.015),.013,44)
        if guest>=0 and guest%3==0:
            pipe((side*wide,1.326,.025),(side*wide,1.281,.027),.008,57)
            orb((side*wide,1.276,.027),.014,10)
    orb((0,1.359,.202),(.059 if heavy or role==2 else .041,.054,.059),skinTone)
    if guest>=0:
        orb((0,1.276,.169),(.051,.024,.012),22)
        for side in (-1,1):
            orb((side*wide,1.378,-.051),(.065,.166,.095),haircap)
        if guest==0:
            oval((0,1.57,.0),.317,.035,.269,24)
            oval((0,1.622,.0),.214,.107,.19,36)
            for j in range(3):flower((.14+j*.035,1.632-j*.022,.155),34+j)
        elif guest==1:
            for side in [-1,1]:orb((side*.067,1.303,.178),(.083,.025,.026),hair,side*-.21)
            orb((0,1.217,.144),(.067,.064,.052),hair)
            for x in [-.08,.08]:loop((x,1.389,.228),.062,.007,56,.68)
        elif guest==2:
            for j in range(5):
                orb((-.139+j*.068,1.544,.124),(.062,.076,.058),hair,-.51)
            oval((0,1.626,0),.219,.065,.206,48)
            tile((0,1.624,.213),.053,.053,.022,57,.74)
        elif guest==3:
            for side in (-1,1):
                for j in range(4):orb((side*.198,1.469-.08*j,.098),(.069,.068,.069),hair)
            flower((-.186,1.537,.143),35)
        elif guest==4:
            loft((0,1.292,.072),[(-.164,.061,.086),(-.078,.176,.142),(.022,.201,.096)],hair)
            for j in [-1,1]:orb((j*.072,1.308,.178),(.093,.033,.028),hair)
            oval((0,1.569,.0),.227,.042,.234,16)
            loft((0,1.589,0),[(0,.211,.203),(.164,.19,.182)],28)
            oval((0,1.625,0),.214,.043,.204,45)
        elif guest==5:
            orb((0,1.566,-.123),(.213,.157,.186),hair)
            for j in [-1,1]:flower((j*.177,1.549,.144),34)
        elif guest==6:
            oval((0,1.57,.0),.271,.034,.249,36)
            orb((.031,1.589,0),(.223,.109,.206),38,-.211)
            pipe((-.167,1.581,.12),(-.293,1.798,.118),.019,57,.004)
            orb((-.264,1.739,.121),(.044,.107,.021),39,.494)
        else:
            for j in range(-3,4):
                orb((j*.053,1.567-j*j*.004,.141),(.046,.059,.061),hair,-.53)
            oval((0,1.588,.0),.203,.024,.189,57)
            orb((0,1.609,-.041),(.124,.114,.137),hair)
        return
    if role==0:
        # Silver tonsure and high, furrowed brow.
        for j in range(6):orb((-.14+j*.045,1.548+.01*cos(j),.136),(.052,.057,.043),haircap,-.55)
        orb((0,1.266,.164),(.04,.035,.014),3)
        tile((0,1.28,.179),.049,.013,.013,9)
        for side in (-1,1):loop((side*.084,1.353,.219),.061,.006,59,.68)
        pipe((-.025,1.353,.224),(.025,1.353,.224),.006,59)
    elif role==1:
        for side in (-1,1):
            orb((side*.081,1.304,.204),(.11,.049,.047),haircap,side*-.22)
            pipe((side*.139,1.289,.19),(side*.214,1.345,.182),.039,haircap,.008)
        oval((0,1.543,0),.319,.043,.293,3)
        loft((0,1.56,0),[(0,.248,.226),(.113,.215,.197),(.144,.235,.205)],24,16)
        oval((0,1.604,0),.244,.045,.224,34)
        tile((0,1.603,.227),.081,.057,.016,57)
    elif role==2:
        loft((0,1.3,.089),[(-.172,.043,.029),(-.105,.166,.11),(-.034,.209,.115),(.01,.198,.087)],hair,14)
        for j in range(-2,3):orb((j*.05,1.225+abs(j)*.012,.171),(.052,.074,.041),hair,.14*j)
        orb((0,1.275,.217),(.081,.031,.017),0)
        tile((0,1.285,.229),.101,.021,.011,9)
        orb((.015,1.559,.018),(.258,.128,.246),29,-.05)
        orb((0,1.528,.15),(.256,.035,.174),28)
        tile((-.148,1.58,.19),.066,.047,.023,42,.27)
    else:
        pipe((-.015,1.417,.215),(.015,1.417,.215),.009,56)
        orb((0,1.27,.17),(.049,.018,.01),0,-.25)
        for j in range(-3,4):
            orb((j*.052,1.564-abs(j)*.015,.134),(.062,.085,.062),hair,.13*j)
        orb((-.025,1.601,-.01),(.242,.151,.233),34,.19,n=14)
        oval((0,1.587,0),.243,.061,.232,35,.035)
        orb((-.082,1.754,-.01),.059,58)
def body(role,guest=-1):
    priest,worker,digger,hunter=[guest<0 and role==k for k in range(4)]
    cloth=[24,48,29,35][role] if guest<0 else [36,24,48,32,28,25,37,50][guest]
    vest=[1,50,45,33][role] if guest<0 else cloth
    lining=[8,34,8,49][role] if guest<0 else [26,37,51,35,42,27,39,57][guest]
    hair=[54,3,5,4][role] if guest<0 else [46,53,3,5,7,3,44,54][guest]
    skinTone=[12,14,20,12][role] if guest<0 else [12,14,20,15,14,12,20,12][guest]
    w=[.208,.317,.254,.212][role] if guest<0 else [.225,.248,.249,.206,.238,.203,.252,.222][guest]
    hip=joint("Pelvis",(0,.678,0))
    loft((0,.655,0),[(-.133,w*.69,.103),(-.013,w*.89,.143),(.087,w*.78,.121)],24,14)
    torso=joint("Spine",(0,.736,0),hip)
    loft((0,.738,0),[(-.057,w*.97,.149),(.049,w*.91,.15),(.208,w*1.04,.185),(.345,w,.156),(.384,w*.73,.123),(.407,.1,.087)],vest,14)
    if priest or guest in (0,3,5,6,7):
        skin(hip)
        loft((0,.38,0),[(-.104,w*1.24,.204),(.008,w*1.1,.187),(.37,w*.92,.149)],cloth,14)
        oval((0,.298,0),w*1.24,.027,.207,lining)
        skin(torso)
    oval((0,.718,0),w*.995,.088,.166,44)
    tile((0,.722,.172),.104,.072,.022,57)
    tile((0,.722,.186),.057,.039,.013,3)
    oval((0,1.159,0),.112,.116,.112,skinTone)
    oval((0,1.163,0),.14,.072,.135,9 if priest else lining)
    for s in (-1,1):
        tile((s*w*.42,1.048,.143),.069,.224,.039,cloth,-s*.52)
        if worker or digger or hunter:
            pipe((s*w*.69,1.119,.11),(s*w*.55,.763,.16),.033,44 if hunter else lining,.028)
            tile((s*w*.6,.89,.181),.069,.058,.025,57)
            tile((s*w*.6,.89,.196),.032,.022,.009,3)
        if priest:
            tile((s*.127,.925,.163),.072,.48,.04,33,s*.087)
            tile((s*.108,.705,.183),.066,.035,.03,57)
            tile((s*.127,.88,.19),.042,.042,.009,58,.78)
    if guest in (1,2,4) or worker:bow(1.131,.152,lining)
    if guest in (0,3,5,6,7):
        for k in range(-5,6):orb((.028*k,1.018+k*k*.0047,.187-abs(k)*.011),.017,9,n=6)
        tile((0,.994,.204),.043,.057,.021,57,.72)
    if worker or guest in (1,2,4):
        for k in range(8):orb((.036+k*.021,.903-.059*sin(k*pi/7),.191-.005*k),.011,57,n=6)
        tile((.179,.925,.139),.1,.032,.021,34,.18)
    if hunter or digger:
        for k in range(4):tile((-.122+k*.018,.946,.197),.019,.028,.016,57,.78)
    if priest:
        for side in (-1,1):
            for j in range(5):tile((side*(.121+j*.004),.805+j*.064,.188),.023,.023,.011,57,.785)
            for j in range(4):pipe((side*(.091+j*.012),.696,.174),(side*(.091+j*.012),.628,.174),.005,57)

    if hunter:
        oval((0,1.122,0),.192,.073,.175,49)
        tile((.125,1.028,.181),.084,.209,.048,49,.26)
        tile((0,.977,-.217),.441,.428,.202,44)
        tile((0,1.114,-.301),.455,.147,.061,46)
        for s in (-1,1):
            tile((s*.144,.976,-.326),.049,.37,.028,16)
            tile((s*.144,.991,-.343),.048,.055,.018,57)
    for j in range(3):orb((0,.828+j*.087,.183),.014,57,n=6)
    if digger or hunter:
        for j in (-1,1):
            tile((j*w*.865,.692,.139),.102,.134,.071,45)
            tile((j*w*.865,.725,.184),.111,.045,.029,46)
            orb((j*w*.865,.702,.201),.011,57,n=6)
    head=joint("Head",(0,1.18,0),torso)
    face(role,hair,skinTone,guest)
    for side,label in ((-1,"L"),(1,"R")):
        x=side*(w+.03)
        shoulder=(x,1.067,0);elbow=(side*(w+.112),.86,.014)
        wrist=(side*(w+.15),.661,.084)
        ua=joint("Arm"+label,shoulder,torso)
        size=.104 if worker else .081
        sleeve(shoulder,elbow,size,8 if worker else cloth)
        if worker:oval(elbow,.104,.074,.104,9)
        fore=joint("Forearm"+label,elbow,ua)
        sleeve(elbow,wrist,size*.9,skinTone if worker else cloth)
        joint("Hand"+label,wrist,fore)
        fist(wrist,side,17 if worker or digger else 3 if guest<0 else skinTone)
        x=side*(.142 if worker else .102)
        thigh=(x,.631,0); knee=(x,.379,.026); ankle=(x,.131,0)
        leg=joint("Thigh"+label,thigh,hip)
        pipe(thigh,knee,.102,25,.087,10)
        orb(knee,.084,24)
        calf=joint("Shin"+label,knee,leg)
        pipe(knee,ankle,.082,25,.068)
        oval((x,.198,0),.102,.169,.101,44 if digger else 3)
        oval((x,.275,0),.11,.05,.109,45)
        if digger:
            for j in range(4):orb((x+.048*cos(j*2),.163+.017*j,.091),.019,41,n=6)
        joint("Foot"+label,ankle,calf)
        tile((x,.026,.054),.212,.052,.352,0)
        orb((x,.094,.06),(.115,.081,.177),44 if digger else 16)
        for j in range(2):tile((x,.165-j*.014,.132+j*.039),.095,.011,.013,56 if worker else 45)

def bones(dancer):
    hip=joint("Pelvis",(0,.674,0))
    for s in (-1,1):
        orb((s*.083,.665,0),(.092,.081,.064),8,s*.37)
        orb((s*.099,.663,.061),(.033,.027,.01),2,s*.37)
    spine=joint("Spine",(0,.726,0),hip)
    for j in range(7):
        oval((0,.732+j*.056,-.055),.046,.043,.049,9)
        tile((0,.734+j*.056,-.106),.046,.026,.065,8)
    for s in (-1,1):
        for j in range(5):
            y=.791+.056*j
            w=(.11,.151,.174,.181,.17)[j]
            chain=[(0,y,-.057),(s*w*.69,y+.017,-.059),(s*w,y+.003,.015),(s*w*.76,y-.029,.091),(s*.03,y-.042,.121)]
            for a,b in zip(chain,chain[1:]):pipe(a,b,.019,9,.016,n=7)
        pipe((.0,1.026,.084),(s*.203,1.051,0),.022,8)
    tile((0,.901,.115),.047,.239,.035,9)
    if dancer:bow(1.058,.103,34)
    else:
        oval((0,1.046,0),.131,.067,.116,29)
        tile((.102,.954,.145),.088,.188,.041,30,.35)
    head=joint("Head",(0,1.084,0),spine)
    loft((0,1.319,0),[(-.177,.153,.144),(-.102,.215,.183),(-.059,.258,.211),(.073,.28,.221),(.16,.241,.193),(.226,.139,.124),(.237,.09,.086)],9,18)
    for s in (-1,1):
        x=s*.117
        orb((x,1.326,.193),(.102,.106,.044),0,s*.27,n=14)
        orb((x,1.328,.237),(.039,.05,.023),63 if dancer else 62,n=12)
        orb((x-.009,1.352,.26),.012,61,n=6)
        orb((s*.18,1.223,.114),(.067,.041,.069),8)
        if not dancer:orb((x,1.423,.203),(.105,.021,.027),8,-s*.28)
        orb((s*.017,1.244,.211),(.024,.039,.01),0,s*.33)
    tile((0,1.158,.108),.267,.109,.121,1)
    for k in range(-3,4):tile((k*.038,1.177,.187-abs(k)*.009),.034,.057,.042,10)
    if dancer:
        oval((-.024,1.502,-.034),.314,.04,.299,1,.14)
        loft((-.024,1.51,-.034),[(0,.201,.2),(.166,.221,.222),(.213,.235,.23)],24,16,.14)
        oval((-.032,1.566,-.034),.212,.064,.214,33,.14)
        tile((-.031,1.56,.184),.054,.054,.014,57,.9)
        flower((-.188,1.589,.136),35)
    else:
        for j in range(3):pipe((-.065+j*.025,1.534-j*.02,.131+j*.014),(-.036+j*.024,1.513-j*.03,.149+j*.015),.005,45)
    joint("Jaw",(0,1.176,.014),head)
    tile((0,1.088,.103),.276,.054,.135,8)
    for s in (-1,1):pipe((s*.117,1.095,.091),(s*.125,1.169,.02),.024,9)
    for k in range(-3,4):tile((k*.038,1.124,.181-abs(k)*.009),.035,.037,.044,9)
    def limb(a,b,double=False):
        pipe(a,b,.031,9,.024)
        if double:pipe(V(a)+V((.026,0,0)),V(b)+V((.026,0,0)),.012,8)
        for p in (a,b):orb(p,.045,8,n=8)
    for s,label in ((-1,"L"),(1,"R")):
        a=(.194*s,1.05,0);b=(.313*s,.847,.02);d=(.361*s,.69,.144)
        upper=joint("Arm"+label,a,spine);limb(a,b)
        lower=joint("Forearm"+label,b,upper);limb(b,d,True)
        joint("Hand"+label,d,lower)
        orb(d,(.049,.023,.069),8)
        for j in range(5):
            start=V(d)+V((.02*(j-2),0,.018))
            end=start+V((.016*(j-2),-.027,.071-.013*abs(j-2)))
            pipe(start,end,.013,9);pipe(end,end+V((0,-.032,.031)),.011,9,.008)
        a,b,d=(s*.102,.634,.0),(s*.139,.362,.03),(s*.15,.093,.0)
        upper=joint("Thigh"+label,a,hip);limb(a,b)
        lower=joint("Shin"+label,b,upper);limb(b,d,True)
        joint("Foot"+label,d,lower)
        orb((s*.15,.053,0),(.068,.055,.097),8)
        for j in range(-2,3):
            tip=(s*.15+j*.031,.024,.173-abs(j)*.018)
            pipe(d,tip,.018,9)
            orb(tip,(.019,.024,.026),9,n=6)
def arms(role):
    joint("Pelvis",(0,0,0))
    for side,label in ((-1,"L"),(1,"R")):
        a=(side*.354,-.32,.02)
        b=(side*.316,-.286,.444)
        d=(side*.29,-.21,.62) if side>0 else (side*.23,-.274,.558)
        fore=joint("Forearm"+label,a,0)
        sleeve(a,b,.102,[24,48,29,35][role])
        pipe(b,d,.078,3 if role==0 else 17,.063)
        pipe(b,V(b).lerp(V(d),.19),.085,57,.084)
        for i in range(3):
            orb((side*.312,-.211,.228+.048*i),.012,57,n=6)
        joint("Hand"+label,d,fore)
        fist(d,side,17 if role in (1,2) else 3,True)
def build(key,index,height):
    me=bpy.data.meshes.new(key)
    me.from_pydata(points,[],faces)
    for m in materials:me.materials.append(m)
    assert not me.validate(), key
    for poly,c,r in zip(me.polygons,tones,rounded):
        poly.material_index=c;poly.use_smooth=r
    me.update()
    lo=min(p.co.z for p in me.vertices)
    if height:
        scale=height/(max(p.co.z for p in me.vertices)-lo)
        for p in me.vertices:
            p.co.z-=lo;p.co*=scale
        for label,p,parent in joints:p.y-=lo;p*=scale
    me.update()
    uv=me.uv_layers.new(name="Fabric swatches")
    for poly in me.polygons:
        for i in poly.loop_indices:uv.data[i].uv=((poly.material_index+.5)/len(palette),.5)
    body=bpy.data.objects.new(key,me);bpy.context.collection.objects.link(body)
    arm=bpy.data.armatures.new(key+" bones")
    rig=bpy.data.objects.new(key+" rig",arm)
    bpy.context.collection.objects.link(rig)
    bpy.context.view_layer.objects.active=rig
    bpy.ops.object.mode_set(mode='EDIT')
    refs=[]
    # Uniform local frames mean the Blender curves and exported animation use the same spins.
    for label,p,parent in joints:
        b=arm.edit_bones.new(label)
        b.head=blender(p); b.tail=V(b.head)+V((0,.083,0))
        if parent is not None:b.parent=refs[parent]
        refs.append(b)
    bpy.ops.object.mode_set(mode='OBJECT')
    for i,(label,_,_) in enumerate(joints):
        group=body.vertex_groups.new(name=label)
        indices=[k for k,q in enumerate(weights) if q==i]
        if indices:group.add(indices,1.,'REPLACE')
    # Blend the belt and waist around the spine. Bones, head, armour and buckles stay rigid.
    blend=[(idx,0) for idx in weights]
    if height and key not in ("Runner","Bones"):
        for k,v in enumerate(me.vertices):
            j=weights[k]
            if j not in (0,1):continue
            distance=abs(v.co.z-joints[1][1].y)
            if distance>.107:continue
            factor=round(119*(1-distance/.107))
            blend[k]=(1-j,factor)
            body.vertex_groups[j].add([k],1-factor/255,'REPLACE')
            body.vertex_groups[1-j].add([k],factor/255,'REPLACE')
    modifier=body.modifiers.new(name='Cast joints', type='ARMATURE');modifier.object=rig
    body.parent=rig
    rig.location=((index%5)*1.174,(index//5)*2.7,0)
    if not height:body.hide_render=True
    # TLF2 skin weights, shared topology, local joint rest offsets.
    me.calc_loop_triangles()
    data=bytearray();lookup={};batches=[[],[],[]]
    for tri in me.loop_triangles:
        c=tri.material_index; group=0 if c<56 else 1 if c<61 else 2
        for vi in tri.vertices:
            p=me.vertices[vi]
            raw=struct.pack('<6fBBBB',*xyz(p.co),*xyz(p.normal if tri.use_smooth else tri.normal),c,weights[vi],*blend[vi])
            if raw not in lookup:lookup[raw]=len(lookup);data.extend(raw)
            batches[group].append(lookup[raw])
    assert len(lookup)<65535
    file=dest/("Cast"+key+".bytes")
    with file.open('wb') as f:
        f.write(b'TLF2'+bytes.fromhex(''.join(palette)))
        f.write(bytes([len(joints)]))
        for label,p,parent in joints:
            raw=label.encode("ascii")
            f.write(bytes([len(raw)])+raw)
            f.write(struct.pack('<b3f',-1 if parent is None else parent,*p))
        f.write(struct.pack('<I',len(lookup)));f.write(data)
        for batch in batches:f.write(struct.pack('<I'+'H'*len(batch),len(batch),*batch))
    manifest[key]=dict(height=height,bones=len(joints),vertices=len(lookup),triangles=len(me.loop_triangles))
    print(key,manifest[key],flush=True)
    return rig

def make_meta(p):
    sidecar=Path(str(p)+'.meta')
    if not sidecar.exists():
        guid=hashlib.sha256(("Riverhill/Gameplay/"+p.name).encode()).hexdigest()[:32]
        sidecar.write_text("fileFormatVersion: 2\nguid: "+guid+"\n",encoding='utf-8')
manifest={}; rigs=[]
for index,key in enumerate(["Priest","Undertaker","Gravedigger","Hunter","Bones","Runner"]+["Guest"+str(i) for i in range(8)]+["Arms"+str(i) for i in range(4)]):
    points=[];faces=[];tones=[];rounded=[];weights=[];joints=[]
    if index<4:body(index);height=[1.86,1.9,1.61,1.72][index]
    elif index<6:bones(index==4);height=1.7 if index==4 else 1.51
    elif index<14:body((index-6)%4,index-6);height=round(1.58+.053*(index%5),3)
    else:arms(index-14);height=0
    rigs.append(build(key,index,height))

from mathutils import Euler
import runpy
library=runpy.run_path(str(home/"motion.py"))
clips=library["clips"]
sample=library["sample"]
# The same keyframes drive the Blender actions and compact Unity motion library.
frames=16
with (dest/'CastMotion.bytes').open('wb') as f:
    f.write(b'MOT1'+bytes([len(clips),frames]))
    for name,duration in clips.items():
        f.write(bytes([len(name)])+name.encode('ascii')+struct.pack('<f',duration))
        pose=sample(name,0)
        f.write(bytes([len(pose)]))
        for label in pose:
            f.write(bytes([len(label)])+label.encode('ascii'))
            for k in range(frames):
                q=Euler([v*pi/180 for v in sample(name,k/frames)[label]],'XYZ').to_quaternion()
                f.write(struct.pack('<4f',q.x,q.y,q.z,q.w))
        rig=rigs[4]
        rig.animation_data_create()
        act=bpy.data.actions.new(name)
        act.use_fake_user=True
        rig.animation_data.action=act
        for k in range(frames+1):
            for label,angles in sample(name,k/frames).items():
                q=Euler([v*pi/180 for v in angles],'XYZ').to_quaternion()
                b=rig.pose.bones[label];b.rotation_mode='QUATERNION'
                b.rotation_quaternion=(q.w,q.x,-q.z,q.y)
                b.keyframe_insert("rotation_quaternion",frame=1+round(k*duration*30/frames))
        rig.animation_data.action=None
        for bone in rig.pose.bones:bone.rotation_quaternion=(1,0,0,0)
for asset in dest.glob('Cast*.bytes'):make_meta(asset)
(home/'cast.json').write_text(json.dumps(manifest,indent=2)+'\n',encoding='utf8')
scene=bpy.context.scene
scene.render.fps=30
bpy.ops.wm.save_as_mainfile(filepath=str(home/'Cast.blend'),compress=True)
if '--review' in sys.argv:
    scene.render.engine='CYCLES'
    scene.cycles.samples=4
    scene.render.resolution_x=1450;scene.render.resolution_y=885;scene.render.resolution_percentage=100
    scene.world=bpy.data.worlds.new('Dawn');scene.world.color=(.14,.17,.22)
    bpy.ops.object.camera_add(location=(3,-12,2.68))
    cam=bpy.context.object;cam.data.type='ORTHO';cam.data.ortho_scale=7.8
    cam.rotation_euler=(V((3,0,1.07))-cam.location).to_track_quat('-Z','Y').to_euler()
    scene.camera=cam
    for p,c,v in [((2,-4,5),(1,.86,.64),550),((6,-2,3),(.68,.88,1),230),((4,2,4),(.78,.89,1),610)]:
        bpy.ops.object.light_add(type='AREA',location=p)
        l=bpy.context.object; l.data.color=c;l.data.energy=v;l.data.size=4
        l.rotation_euler=(V((3,0,1))-l.location).to_track_quat('-Z','Y').to_euler()
    for i,r in enumerate(rigs):
        if i<6:r.location=(i*1.19,0,0)
        elif i<14:r.location=((i-6)*.95-.31,3,-2.47)
    cam.location.z-=1.06
    scene.render.filepath=str(home/'Cast.png')
    bpy.ops.render.render(write_still=True)

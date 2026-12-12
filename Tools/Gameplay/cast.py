"""Original Riverhill cast. Author in Unity axes. Blender export and inspection via -P."""
from pathlib import Path
import bpy, sys, math, json, struct, hashlib
from math import pi, cos, sin
from mathutils import Vector as V, Quaternion

home=Path(__file__).resolve().parent
dest=home.parents[1]/"Assets/_TheLastFuneral/Gameplay/Resources"
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
palette="""10111a 252435 403047 241b21 512e27 7d452c bb8354 585663
d9c6a1 f4e4c5 fff9eb 96705f d2ad86 b46758 927155 694334
372229 5d3f3a 925741 aa7454 edb078 e8ba86 733341 97553b
242a40 30384b 4a5566 616e7f 213636 395553 557876 88ac8f
4e1d2a 552a31 843339 8c4542 312339 5b425d 745b6a a88490
39352b 685746 86774e b59f64 41302c 724533 925e3c b48959
202c3d 344650 304856 65938c 675f56 9e967e c2bda9 e1d9c2
ac7845 e4bc73 ffdb95 74848e bec9ca fffff0 ffc863 8ef9d6""".split()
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
    pipe(V(a)+v*.75,b,r*1.02,44,r*.93)
    pipe(V(a)+v*.76,V(a)+v*.8,r*1.04,57)
# Tailored garments are lofted on directional seams. Shapes are authored y-up, facing +z.
TAU=2*pi
def contour(rows,color,n=16,sharp=False,folds=0,ripple=0,offset=None):
    """Blend elliptical horizontal sections, optionally hand shaping individual levels."""
    first=len(points)
    for level,(x,y,z,w,d) in enumerate(rows):
        for k in range(n):
            a=(k+.5)*TAU/n
            fr=1+ripple*(cos(a*folds+.27*level)+.31*sin(a*2*folds))
            p=(x+w*cos(a)*fr,y,z+d*sin(a)*fr)
            if offset:p=offset(level,a,p)
            points.append(blender(p));weights.append(current)
    def face(verts,shade,soft):
        faces.append(tuple(first+i for i in verts)); tones.append(shade); rounded.append(soft)
    face(range(n),color,False)
    for j in range(len(rows)-1):
        for k in range(n):
            i=j*n+k;v=j*n+(k+1)%n
            face((i,i+n,v+n,v),color,not sharp)
    last=n*(len(rows)-1)
    face(range(last+n-1,last-1,-1),color,False)

def leaf(pts,c,depth=.009,crest=.006):
    """Carved pointed panel with recessed sides, slightly ridged face."""
    if sum(a[0]*b[1]-a[1]*b[0] for a,b in zip(pts,pts[1:]+pts[:1]))<0:pts=pts[::-1]
    p=sum([V(p) for p in pts],V())/len(pts)
    front=V((0,0,crest))
    first=len(points); n=len(pts)
    for v in pts+[tuple(V(q)-V((0,0,depth))) for q in pts]+[tuple(p+front)]:
        points.append(blender(v)); weights.append(current)
    def face(v):
        faces.append(tuple(first+j for j in v));tones.append(c);rounded.append(False)
    for i in range(n):
        b=(i+1)%n
        face((i,b,n*2));face((b,i,i+n,b+n))
    face(range(n*2-1,n-1,-1))
def wire(path,r,c):
    for a,b in zip(path,path[1:]):pipe(a,b,r,c,n=6)
def flare(p,w,h,c):
    x,y,z=p
    leaf([(x,y+h,z),(x+w*.22,y+.2*h,z),(x+w,y,z),(x+w*.22,y-h*.21,z),
          (x,y-h,z),(x-w*.22,y-h*.21,z),(x-w,y,z),(x-w*.22,y+.2*h,z)],c,.004,.005)
def gem(x,y,z,s,c=57):
    tile((x,y,z),s,s,.008,c,.7854)
    tile((x,y,z+.007),s*.58,s*.58,.006,0,.7854)
    tile((x,y,z+.012),s*.24,s*.24,.006,58,.7854)
def strand(p,q,dip,c=57,links=13,r=.003):
    path=[]
    for j in range(links+1):
        t=j/links
        v=V(p).lerp(V(q),t)
        v.y-=dip*sin(t*pi);v.z+=.016*sin(t*pi)
        path.append(v)
        if j%2==0:orb(v,r*1.49,c,n=5)
    wire(path,r*.64,c)
def feather(base,tip,width,c,c2,side=1):
    # Swept vanes and split notches emphasize the bird motif even in silhouette.
    a,b=V(base),V(tip);v=b-a;n=V((-v.y,v.x,0)).normalized()*width*side
    def at(f,r):
        return tuple(a+v*f+n*(r+.28*sin(f*pi)))
    edge=[at(.0,0),at(.18,.55),at(.39,.82),at(.31,.29),at(.45,.71),
          at(.69,.61),at(.59,.18),at(.76,.4),at(1,0),at(.68,-.64),
          at(.41,-.84),at(.21,-.53)]
    leaf(edge,c,.011,.012)
    p=[V(at(t,0))+V((0,0,.012)) for t in (0,.33,.66,.95)]
    wire(p,width*.064,c2)
def glove(p,s,c,fp):
    # Tapered palm across the back of the hand, bent finger segments and separate thumb.
    v=V(p)
    if fp:
        def local(x,y,z):return v+V((x*s,y,z))
        tile(v,.112,.121,.116,c,.08*s)
        for k in range(4):
            y=.044-k*.028
            a=local(.023,y,.048); b=local(-.027,y,.067);d=local(-.069,y,.033)
            e=local(-.076,y,-.011)
            pipe(a,b,.017,c,.015);pipe(b,d,.015,c,.014);pipe(d,e,.014,c,.012)
            pipe(local(.047,y,.032),local(.052,y,-.034),.0036,46)
        pipe(local(.009,.056,-.041),local(-.043,.073,-.008),.027,c,.023)
        pipe(local(-.043,.073,-.008),local(-.071,.048,.021),.023,c,.017)
        gem(v.x+s*.008,v.y+.034,v.z+.071,.027)
        return
    def local(x,y,z):return v+V((x*s,y,z))
    contour([(v.x,v.y-.047,v.z,.04,.044),(v.x,v.y-.019,v.z,.043,.055),
             (v.x,v.y+.047,v.z-.007,.04,.046),(v.x,v.y+.071,v.z-.014,.037,.041)],c,10)
    for j in range(4):
        z=.034-.023*j
        a=local(.019,-.026,z);b=local(.026,-.072+j*.003,z);d=local(.005,-.103+j*.005,z)
        e=local(-.018,-.097+j*.005,z)
        pipe(a,b,.014,c,.012);pipe(b,d,.012,c,.011);pipe(d,e,.011,c,.009)
        pipe(local(.04,.029,z*.75),local(.041,-.025,z),.002,46,n=5)
    pipe(local(-.011,.011,.029),local(-.032,-.024,.047),.019,c,.016)
    pipe(local(-.032,-.024,.047),local(-.031,-.058,.027),.016,c,.013)
    if c in (3,16,44):
        pipe(local(-.029,.016,.043),local(.031,.016,.043),.006,56)
def eye(s,x,y,z,r,ang=.19,c=61):
    leaf([(s*(x-r),y-r*ang,z),(s*(x-.3*r),y+.28*r,z+.002),
          (s*(x+r),y+r*ang*1.5,z-.012),(s*(x+.31*r),y-.37*r,z),
          (s*x,y-.45*r,z)],0,.012)
    leaf([(s*(x-r*.69),y-.19*r,z+.006),(s*(x+r*.73),y+.18*r,z-.001),
          (s*(x+.23*r),y-.19*r,z+.006),(s*(x-.18*r),y-.22*r,z+.006)],c,.002,.001)
def medallion(p,r,c=34):
    q=V(p)
    pipe(q-V((0,0,.011)),q,r,56,r*.99,12)
    pipe(q,q+V((0,0,.007)),r*.9,57,r*.85,12)
    pipe(q+V((0,0,.007)),q+V((0,0,.011)),r*.74,c,r*.74,12)
    flare(q+V((0,0,.014)),r*.51,r*.65,58)
def mitre():
    # A dented ivory funerary mask beneath a two-panel embroidered mitre.
    contour([(0,1.467,.055,.034,.038),(0,1.49,.041,.077,.074),
             (0,1.558,.036,.111,.108),(0,1.599,.007,.137,.133),
             (0,1.67,.002,.141,.14),(0,1.735,-.005,.126,.121)],9,14,True)
    leaf([(-.017,1.627,.141),(.017,1.627,.141),(.027,1.564,.147),(0,1.553,.179),(-.027,1.564,.147)],8)
    leaf([(-.035,1.519,.122),(0,1.525,.128),(.035,1.519,.122),(0,1.514,.13)],3,.003,.001)
    for s in (-1,1):
        eye(s,.059,1.621,.142,.047)
        poly=[(s*.014,1.643,.146),(s*.079,1.655,.131),(s*.133,1.677,.065),
              (s*.109,1.648,.092),(s*.055,1.645,.142)]
        leaf(poly,57)
        leaf([(s*.104,1.605,.116),(s*.052,1.586,.139),(s*.08,1.526,.101)],54)
        wire([(s*.055,1.595,.143),(s*.059,1.565,.144),(s*.055,1.536,.131)],.0035,56)
        for q in range(3):tile((s*.127,1.58-q*.058,.05),.018,.042,.024,57,.06*s)
        gem(s*.126,1.411,.063,.039)
        wire([(s*.106,1.693,.089),(s*.143,1.595,.031),(s*.126,1.435,.052)],.004,57)
    flare((0,1.678,.147),.022,.038,57)
    contour([(0,1.685,0,.149,.147),(0,1.739,0,.162,.159),(0,1.857,-.009,.203,.124),
             (0,2.046,-.021,.036,.055),(0,2.079,-.02,.012,.019)],1,16,True)
    for s in (-1,1):
        path=[(s*.144,1.712,.057),(s*.198,1.856,.012),(0,2.086,.039)]
        wire(path,.011,57)
        leaf([(s*.144,1.712,.058),(s*.198,1.856,.015),(0,2.087,.043),(0,1.733,.159)],24,.053,.026)
        wire([(s*.102,1.744,.125),(s*.149,1.844,.105),(0,2.037,.074)],.005,57)
        leaf([(s*.043,1.796,.165),(s*.08,1.86,.143),(s*.059,1.912,.139),(s*.034,1.868,.169)],57)
        for j in range(4):
            gem(s*(.135-.026*j),1.857+.036*j,.123-.008*j,.013)
        leaf([(s*.084,1.72,-.124),(s*.145,1.737,-.089),(s*.166,1.207,-.207),
              (s*.114,1.275,-.218)],32)
    wire([(0,1.721,.163),(0,1.884,.155),(0,2.058,.068)],.012,57)
    oval((0,1.714,0),.165,.04,.153,56)
    oval((0,1.717,0),.167,.021,.155,57)
    medallion((0,1.737,.17),.031)
    gem(0,1.852,.177,.063)
    flare((0,2.076,.039),.033,.05,58)
def top_hat(y,base,band,tilt=0):
    def twist(i,a,p):return (p[0]+tilt*(p[1]-y),p[1]+tilt*p[0]+.037*cos(a)**4*(p[1]-y<.011),p[2])
    contour([(0,y-.014,0,.216,.213),(0,y,.001,.227,.227),(0,y+.009,0,.221,.221),
             (0,y+.016,0,.147,.158),(0,y+.114,0,.148,.16),
             (0,y+.23,0,.179,.184),(0,y+.25,0,.182,.188),(0,y+.263,0,.163,.17)],base,22,True,offset=twist)
    for dy,w,h,c in [(.021,.158,.014,57),(.023,.157,.062,band),(.076,.159,.009,56),(.234,.182,.006,56)]:
        contour([(0,y+dy,0,w,w+.011),(0,y+dy+h,0,w,w+.011)],c,22,offset=twist)
    medallion((-.051,y+.058,.169),.031,0)
    for j in range(3):
        feather((-.09,y+.034,.15),(-.226+.044*j,y+.178+.053*j,.119),.032,25+j%2,57,-1)
def doctor():
    contour([(0,1.454,.011,.085,.09),(0,1.538,.013,.137,.132),
             (0,1.629,0,.15,.151),(0,1.719,-.015,.135,.149)],3,16,True)
    # Continuous ivory bill. The sides draw down sharply to a brass ferrule.
    for s in (-1,1):
        leaf([(0,1.651,.154),(s*.111,1.651,.133),(s*.134,1.576,.085),(s*.094,1.504,.124),
              (s*.043,1.487,.249),(0,1.609,.228)],8,.017,.017)
    contour([(0,1.36,.373,.007,.012),(0,1.414,.343,.021,.024),
             (0,1.49,.257,.055,.068),(0,1.534,.205,.086,.095),(0,1.581,.152,.082,.093),
             (0,1.627,.138,.036,.053)],9,10,True)
    wire([(0,1.622,.199),(0,1.584,.249),(0,1.537,.304),(0,1.494,.327),
          (0,1.411,.374),(0,1.362,.386)],.007,57)
    for s in (-1,1):
        wire([(s*.136,1.602,.061),(s*.085,1.515,.153),(s*.052,1.491,.265),
              (s*.022,1.42,.343),(s*.007,1.358,.373)],.006,56)
        for j in range(5):
            orb((s*(.076-.008*j),1.535-j*.011,.251+j*.017),(.005,.006,.009),3,n=6)
        pipe((0,1.598,.19),(s*.137,1.611,.079),.012,56)
        for k in (0,1,2):
            x=s*.071
            pipe((x,1.615,.117+k*.021),(x,1.615,.148+k*.021),
                 [.065,.063,.052][k],[56,57,0][k])
        loop((x,1.615,.193),.05,.005,58)
        eye(s,.072,1.615,.199,.038,.24,62)
        leaf([(s*.014,1.659,.19),(s*.134,1.7,.114),(s*.129,1.667,.135),(s*.071,1.653,.195)],56)
        oval((s*.135,1.558,-.013),.031,.112,.058,16)
        for h in range(4):orb((s*.142,1.595-h*.024,.077),.005,57,n=6)
    top_hat(1.719,48,32,-.08)
def miner():
    # A segmented brass jaw plate and heavy hammered iron cap.
    contour([(0,1.459,.032,.083,.086),(0,1.526,.018,.142,.148),(0,1.644,-.003,.161,.154),
              (0,1.709,-.012,.147,.142)],44,12,True)
    for s in [-1,1]:
        leaf([(s*.014,1.646,.173),(s*.132,1.645,.116),(s*.148,1.601,.076),
              (s*.106,1.531,.144),(s*.067,1.552,.178),(s*.018,1.54,.174)],53)
        eye(s,.069,1.606,.173,.051,.32,62)
        leaf([(s*.014,1.626,.19),(s*.128,1.668,.113),(s*.144,1.635,.115),
              (s*.09,1.634,.17)],56)
        leaf([(s*.135,1.58,.121),(s*.064,1.557,.175),(s*.085,1.526,.177),(s*.136,1.506,.121)],59)
        for j in range(3):
            pipe((s*.14,1.639-j*.047,.038),(s*.16,1.612-j*.047,.05),.018,56,.016)
        pipe((s*.147,1.571,0),(s*.174,1.57,0),.061,26)
    leaf([(0,1.66,.172),(.034,1.547,.201),(0,1.527,.224),(-.034,1.547,.201)],56)
    contour([(0,1.383,.088,.043,.035),(0,1.43,.08,.092,.089),(0,1.486,.08,.131,.113),
             (0,1.528,.077,.113,.115)],26,12,True)
    for k in range(-4,5):
        x=.024*k;z=.198-.0021*k*k
        leaf([(x-.011,1.512,z),(x+.011,1.515,z),(x+.009,1.447+.01*abs(k),z-.014),
              (x-.008,1.439+.01*abs(k),z-.015)],0)
        tile((x,1.511,z+.006),.015,.015,.014,57)
    for h in (1.52,1.439):
        wire([(k*.024,h+.009*abs(k)*(h<1.5),.204-.002*k*k-.018*(h<1.5)) for k in range(-5,6)],.008,56)
    loft((0,1.642,0),[(0,.185,.182),(.048,.186,.181),(.129,.132,.141),(.165,.065,.059)],28,14,smooth=False)
    oval((0,1.657,.031),.204,.024,.213,26)
    oval((0,1.681,0),.196,.038,.202,46)
    for s in [-1,1]:
        wire([(s*.117,1.681,.166),(s*.091,1.761,.119),(s*.023,1.814,0),(s*.108,1.693,-.146)],.011,56)
    for i,shade in enumerate([3,56,57,62]):
        pipe((0,1.726,.139+i*.03),(0,1.726,.171+i*.03),[.085,.078,.072,.056][i],shade,n=16)
    for j in [-1,1]:pipe((j*.018,1.673,.265),(j*.018,1.777,.265),.004,56)
def owl():
    contour([(0,1.37,-.037,.205,.162),(0,1.478,-.027,.158,.139),(0,1.612,-.022,.173,.164),
            (0,1.73,-.039,.153,.138),(0,1.804,-.081,.091,.095),
            (0,1.825,-.172,.03,.052)],33,18,True,5,.043)
    leaf([(0,1.767,.109),(.136,1.704,.097),(.156,1.557,.063),
          (0,1.456,.121),(-.156,1.557,.063),(-.136,1.704,.097)],0,.033)
    for s in (-1,1):
        path=[(0,1.766,.144),(s*.137,1.7,.111),(s*.17,1.627,.065),
              (s*.161,1.529,.09),(s*.111,1.461,.147),(s*.056,1.443,.158)]
        wire(path,.014,35);wire([V(p)+V((0,0,.013)) for p in path],.004,57)
        leaf([(s*.075,1.696,.14),(s*.193,1.797,.01),(s*.159,1.602,.08)],35,.026,.023)
        for k in range(3):
            feather((s*(.037+k*.023),1.574,.131),(s*(.051+k*.043),1.464+.02*k,.142),.025,25+k,56,s)
        for j,c in enumerate((44,56,57,49)):
            x=s*.072;r=[.081,.074,.069,.057][j]
            pipe((x,1.624,.106+j*.021),(x,1.624,.132+j*.021),r,c,n=14)
        eye(s,.072,1.627,.209,.053,.34,63)
        loop((x,1.624,.198),.055,.004,58)
        leaf([(s*.012,1.649,.211),(s*.056,1.693,.199),(s*.187,1.751,.101),
              (s*.111,1.679,.178)],56)
        wire([(s*.014,1.648,.219),(s*.081,1.692,.194),(s*.184,1.751,.108)],.005,58)
    leaf([(0,1.647,.214),(.041,1.581,.206),(0,1.495,.204),(-.041,1.581,.206)],57,.047,.048)
    flare((0,1.706,.177),.023,.045,58)

def mourner(guest):
    hair=[12,53,3,46,52,3,17,54][guest]
    hat=[36,25,48,32,28,26,37,29][guest]
    face=[9,54,8,55,53,8,9,54][guest]
    contour([(0,1.452,.037,.041,.043),(0,1.484,.021,.089,.095),(0,1.551,.018,.124,.117),
             (0,1.616,.0,.137,.142),(0,1.695,-.025,.124,.124),(0,1.726,-.03,.081,.061)],face,14,True)
    leaf([(-.014,1.621,.136),(.014,1.621,.136),(.022,1.544,.132),(0,1.537,.155),(-.022,1.544,.132)],8)
    wire([(-.034,1.506,.117),(0,1.512,.127),(.034,1.506,.117)],.005,3)
    for s in [-1,1]:
        eye(s,.056,1.603,.143,.039,-.23,54)
        wire([(s*.021,1.638,.138),(s*.068,1.644,.122),(s*.112,1.627,.081)],.005,hair)
        wire([(s*.066,1.58,.139),(s*.079,1.552,.121)],.003,56)
        for j in range(3):
            x=.124+j*.011
            leaf([(s*.071,1.696,.093-j*.041),(s*x,1.7,.04-j*.044),
                (s*(x+.016),1.56,.047-j*.04),(s*(x+.019),1.424-.032*j,.036-j*.04),
                (s*.102,1.49,.042-j*.04)],hair,.051,.013)
    # The widow, notary, councillor and three generations of the same family.
    if guest==0:
        # Diamond mourning net. Draw individual threads rather than a translucent quad.
        for i in range(9):
            for sign in (-1,1):
                path=[]
                for j in range(11):
                    x=-.155+i*.039+sign*j*.009
                    if abs(x)>.155:break
                    path.append((x,1.652-j*.013,.198-.023*(x/.155)**2))
                wire(path,.0018,1)
        for s in (-1,1):
            leaf([(s*.12,1.657,.121),(s*.19,1.687,.047),(s*.222,1.314,-.089),
                (s*.129,1.15,-.194)],36,.083)
    if guest==2:
        loop((.058,1.6,.157),.044,.006,57)
        wire([(.093,1.568,.16),(.103,1.44,.127),(.131,1.397,.148)],.003,57)
    if guest==4:
        # The elderly councillor.
        oval((0,1.699,0),.193,.069,.186,28)
        contour([(0,1.715,0,.193,.189),(0,1.797,-.04,.215,.193),
                 (0,1.819,-.038,.189,.174)],28,22)
        oval((0,1.685,.101),.17,.027,.156,0,-.057)
        medallion((0,1.753,.181),.04,28)
        for s in (-1,1):
            wire([(0,1.697,.189),(.094*s,1.697,.172),(.175*s,1.715,.082)],.005,57)
            for k in range(4):
                x=s*(.017+k*.023)
                leaf([(x,1.517,.137),(x+s*.026,1.521,.124),
                    (x+s*.012,1.397+k*.017,.137),(x-s*.022,1.449,.13)],53+k%2,.024,.015)
        return
    if guest==5:
        for k in range(-3,4):
            x=k*.036
            y=1.816-abs(k)*.032
            leaf([(x-.031,1.671,.127),(x+.031,1.671,.127),
                  (x*1.21,y,.129)],59,.017)
            gem(x*1.21,y,.024+.119,.025,60)
    if guest==7:
        for k in range(3):
            for s in (-1,1):
                feather((s*.107,1.655,.089),(s*(.179+.042*k),1.841-.06*k,.012),.041,49+k,57,s)
    if guest==2:
        top_hat(1.689,hat,44,-.13)
    elif guest==1:
        for s in [-1,1]:
            loop((s*.056,1.594,.151),.047,.005,57,.78)
            leaf([(s*.006,1.517,.14),(s*.089,1.501,.108),(s*.111,1.537,.079),
                  (s*.098,1.491,.114),(s*.041,1.489,.127)],52)
        loft((0,1.706,-.046),[(-.065,.117,.084),(.013,.136,.115),(.06,.084,.074)],hair,12)
        leaf([(-.042,1.482,.107),(0,1.435,.116),(.042,1.482,.107)],hair)
    elif guest in (0,6):
        oval((0,1.664,.0),.247,.038,.237,hat,.12)
        oval((0,1.71,.0),.164,.109,.159,hat,.12)
        oval((0,1.699,.0),.169,.025,.165,36,.12)
        if guest==0:
            for j in range(3):flower((-.12+j*.044,1.702,.154),34+j)
        else:
            for j in range(3):feather((.089,1.692,.139),(.193+j*.043,1.935-j*.067,.041),.03,37+j,57)
    else:
        contour([(0,1.641,-.056,.149,.134),(0,1.718,-.062,.168,.155),
                 (0,1.778,-.088,.084,.091)],hair,12,True,5,.12)
        for s in [-1,1]:
            flower((s*.124,1.658,.081),hat+1)
            strand((s*.101,1.668,.112),(0,1.683,.133),.012)
            gem(s*.132,1.47,.067,.019)
            if guest==3:
                for k in range(4):orb((s*.144,1.593-.056*k,.044),(.033,.043,.049),hair)
def cutaway(w,shade,lining,hem,cut,pleats,ragged=False):
    # Open front, hem dipping between shoulder blades and folded over a contrasting facing.
    n=36
    def pos(j,k):
        a=(k/n-.5)*(TAU-2*cut)
        side=sin(a); front=-cos(a)
        rise=(front+1)*.5
        delta=.01*cos(a*pleats+.11*j)
        y=hem+.11*rise
        if ragged:y+=.04*sin(a*9)+.026*sin(a*13)
        else:y+=.23*rise**5
        factor=(1,.965,.65,.17,0)[j]
        width=w*(1.43-.52*(1-factor))
        depth=.247-.101*(1-factor)
        return (side*(width+delta),.946+factor*(y-.946),front*(depth+delta)-.058*factor)
    grid=[[pos(j,k) for k in range(n+1)] for j in range(5)]
    for k in range(n):
        for j in range(4):
            # Offset double-faced fabric
            section=[grid[j][k],grid[j][k+1],grid[j+1][k+1],grid[j+1][k]]
            for back,seq in enumerate(((0,3,2,1),(0,1,2,3))):
                first=len(points)
                for x,y,z in section:
                    scale=1-.007*back
                    points.append(blender((x*scale,y,z*scale)));weights.append(current)
                faces.append(tuple(first+q for q in seq))
                tones.append(lining if j==0 else shade);rounded.append(False)
    for k in (0,n):wire([row[k] for row in grid],.006,lining)
def mantle(w,shade,trim,y,scallop=0):
    def adjust(j,a,p):
        return (p[0],p[1]-(.068*abs(sin(a))+.023*cos(a*8)*scallop)*(1-j*.28),p[2])
    contour([(0,y,-.008,w,.214),(0,y+.048,-.008,w*.951,.201),(0,1.402,0,w*.695,.163),
             (0,1.445,0,.135,.142)],shade,36,True,8,.035,adjust)
    contour([(0,y-.003,-.008,w+.006,.219),(0,y+.014,-.008,w+.002,.219)],trim,36,True,8,.036,adjust)
def sash(s,w,c):
    # Bias-cut leather overcoat strap with brass clasps.
    for j in range(9):
        t=j/8
        x=s*(.162-.31*t);y=1.384-.404*t;z=.151+.047*sin(pi*t)
        tile((x,y,z),.085,.094,.023,c,-s*.64)
        if j in (2,3,4,5,6):
            tile((x,y,z+.024),.063,.03,.022,56,-s*.64)
            tile((x+s*.018,y-.013,z+.038),.014,.027,.014,57,-s*.64)
        if j==1:gem(x,y,z+.028,.059)
def coat(role,w,cloth,lining,guest):
    priest,worker,digger,hunter=[guest<0 and role==k for k in range(4)]
    if priest:
        mantle(.324,24,57,1.317,.45)
        mantle(.31,1,56,1.356)
        for s in [-1,1]:
            # Long asymmetric velvet panels with embroidered sun symbols and tassels
            path=[(s*.113,1.439,.117),(s*.133,1.318,.186),(s*.117,1.172,.164),
                  (s*.096,.944,.163),(s*.136,.692,.21),(s*.163,.313,.228)]
            for j,(a,b) in enumerate(zip(path,path[1:])):
                border=[]
                for sign in (-1,1):
                    u=V(a)+V((.049*sign,0,0));v=V(b)+V((.049*sign,0,0))
                    border.extend((u,v))
                    pipe(u,v,.005,57)
                leaf([border[i] for i in [0,1,3,2]],32,.015,.003)
            for j in range(7):
                t=j/6
                x=s*(.097+.064*t);y=.919-.539*t;z=.19+.063*t
                if j%2==0:flare((x,y,z),.023,.042,57)
                else:gem(x,y,z,.026)
            for j in range(-2,3):
                x=s*.163+j*.015
                pipe((x,.326,.231),(x,.231+.012*abs(j),.247),.005,57)
            strand((s*.147,1.331,.193),(s*.038,1.269,.224),.05)
            strand((s*.154,1.314,.194),(s*.014,1.153,.193),.064)
            gem(s*.147,1.331,.208,.044)
            for k in range(3):
                flare((s*(.19+.041*k),1.332+.014*k,.174-.032*k),.014,.026,57)
        medallion((0,1.261,.233),.056)
        flare((0,1.133,.205),.038,.082,58)
        oval((0,1.444,0),.155,.069,.142,24)
        tile((0,1.452,.152),.088,.042,.023,9)
    if worker or guest in (1,2,4):
        leaf([(-.14,1.399,.101),(0,1.124,.176),(.14,1.399,.101)],8)
        for s in [-1,1]:
            leaf([(s*.124,1.436,.122),(s*.216,1.389,.085),(s*.146,1.336,.162),
                  (s*.19,1.32,.112),(s*.021,1.063,.18)],cloth,.021,.021)
            wire([(s*.14,1.427,.146),(s*.158,1.346,.175),(s*.021,1.065,.186)],.004,56)
            for j in range(4):orb((s*.057,.969+j*.054,.16+j*.008),.011,57,n=6)
        for j in range(4):
            leaf([(-.06,1.41-j*.032,.15),(0,1.336-j*.035,.191),(.06,1.41-j*.032,.15)],32,.014,.017)
        medallion((0,1.296,.19),.023)
        strand((-.161,1.007,.111),(-.042,.95,.163),.079)
        strand((-.161,1.007,.11),(.049,.994,.157),.099)
        medallion((-.165,1.006,.146),.029,9)
        if worker:
            for s in [-1,1]:
                leaf([(s*.091,1.348,.012),(s*.186,1.537,-.024),(s*.213,1.388,.022)],24,.105)
                wire([(s*.123,1.366,.097),(s*.188,1.535,-.023),(s*.213,1.392,.027)],.006,56)
            for i in range(3): feather((-.174,1.302,.121),(-.26-.035*i,1.425-.052*i,.045),.022,25+i,57)
            flower((-.179,1.304,.142),34)
    if digger:
        for s in (-1,1):
            leaf([(s*.151,1.419,.095),(s*.083,1.318,.166),(s*.18,1.283,.146)],28,.02,.019)
            p=(s*.182,1.396,.12);q=(s*.122,1.222,.188)
            pipe(p,q,.034,44,n=6)
            tile((s*.139,1.265,.194),.061,.05,.017,56,s*-.33)
            tile((s*.139,1.265,.209),.037,.03,.011,3,s*-.33)
        leaf([(-.142,1.244,.191),(.142,1.244,.191),(.221,.894,.145),(.191,.503,.221),
              (.089,.483,.235),(.037,.52,.222),(-.146,.471,.227),(-.213,.513,.221),
              (-.239,.904,.139)],45,.016,.052)
        wire([(-.138,1.237,.194),(.138,1.237,.194),(.202,.899,.176),(.173,.521,.228)],.008,47)
        wire([(-.143,1.237,.194),(-.2,.903,.175),(-.189,.532,.228)],.007,47)
        tile((.021,1.095,.23),.172,.112,.019,44,.062)
        for k in range(3):pipe((k*.032-.036,1.14,.223),(k*.032-.026,1.199,.22),.011,59 if k==0 else 46)
        for j in range(9):
            x=.13*sin(j*2.72);y=.535+j*.022
            leaf([(x-.021,y,.255),(x+.059,y+.027,.258),(x+.016,y+.012,.263)],46)
        tile((0,.931,.226),.422,.081,.027,3)
        gem(.012,.93,.258,.073)
        for j in range(-3,4):orb((j*.051,.927,.247),.01,56,n=5)
    if hunter:
        mantle(.287,33,47,1.302,1)
        for k in range(11):
            t=k/10
            feather((-t*.246,1.426,.144-.027*t),(-.122-.312*t,1.252-.179*t+.046*cos(k*1.51),.173-.061*t),
                    .044, [48,28,25,33][k%4],56,-1)
        for s in [-1,1]:
            leaf([(s*.074,1.472,.113),(s*.199,1.495,.011),(s*.149,1.393,.124),
                  (s*.039,1.32,.196)],35)
        sash(1,w,44)
        medallion((-.131,1.337,.211),.041)
        tile((0,1.224,-.188),.348,.389,.161,44)
        tile((0,1.302,-.267),.364,.131,.073,45)
        for s in (-1,1):
            tile((s*.108,1.232,-.297),.038,.377,.025,3)
            tile((s*.108,1.206,-.319),.041,.06,.014,57)
        pipe((-.234,1.381,-.261),(.218,1.381,-.261),.061,28)
    if guest>=0 and guest not in (1,2,4):
        mantle(w*1.25,cloth,lining,1.278)
        strand((-.164,1.317,.169),(.164,1.317,.169),.165,8,15,.006)
        medallion((0,1.163,.192),.026)
        flower((.127,1.326,.203),34)
    if hunter or digger or worker:
        for side in [-1,1]:
            x=side*(w*.88)
            tile((x,.877,.156),.137,.149,.077,44,side*.23)
            tile((x,.914,.192),.141,.063,.035,46,side*.23)
            tile((x,.873,.213),.033,.036,.013,57,side*.23)
        if hunter:
            loop((.202,.818,.168),.047,.007,57)
            for j in [-1,1]:
                wire([(.202,.794,.168),(.203+j*.032,.7,.194),(.218+j*.032,.705,.19)],.007,57)
    if hunter or digger or guest>=0:
        for s in (-1,1):
            for j in range(3):
                pipe((s*(.05+.025*j),1.223-j*.047,.166),(s*.155,1.25-j*.047,.127),.005,lining)
def limb(a,b,w,shade,variant=0):
    # Shape the elbow, knee and gathered fabric, tapering into cuffs and boots.
    v=V(b)-V(a);d=v.length
    def at(t):return V(a)+v*t
    levels=[(-.06,.77),(.061,1.04),(.161,1.09),(.51,.95),(.675,.81),(.74,.92),(.794,.78),(.86,.89),(1.065,.72)]
    if variant==1:levels=[(-.12,.7),(.08,.93),(.27,1),(.75,.69),(1.07,.63)]
    if variant==2:levels=[(-.04,.86),(.26,.77),(.37,.88),(.92,.64),(1.04,.58)]
    loft(a,[(d*t,w*k,w*k*.95) for t,k in levels],shade,12,rotation=V((0,1,0)).rotation_difference(v))
def boot(s,label,x,big,tint,worker):
    knee=(x,.486,.019);ankle=(x+s*.014,.121,0)
    shin=joint("Shin"+label,knee,len(joints)-1)
    limb(knee,ankle,.1 if big else .082,24,1)
    w=.1 if big else .082
    contour([(x,.064,0,w*.8,.09),(x,.17,0,w*.71,.079),(x,.237,0,w*.91,.088),
             (x,.295,-.016,w*.88,.101),(x,.359,-.008,w*1.04,.114),(x,.402,0,w,.112)],tint)
    for j,(y,r) in enumerate(((.179,.91),(.206,.88),(.365,1.1),(.408,1.08))):
        oval((x,y,.0),r*w,.023 if j!=2 else .043,.114 if j>=2 else .089,44 if j!=3 else 46)
    if big:
        leaf([(x-.088,.414,.078),(x-.067,.511,.099),(x,.54,.115),
              (x+.079,.508,.092),(x+.084,.426,.081),(x,.373,.139)],26,.021,.026)
        gem(x,.457,.151,.044)
    for j in range(4):
        tile((x,.226+j*.033,.091),.067,.007,.012,56,.25*(-1)**j)
    tile((x+s*w*.67,.356,.087),.036,.044,.024,57)
    joint("Foot"+label,ankle,shin)
    contour([(x,0,.059,w*.88,.149),(x,.031,.058,w*1.03,.168),
             (x,.061,.069,w*.99,.166),(x,.094,.045,w*.91,.145),
             (x,.146,0,w*.82,.086)],tint,14,True)
    oval((x,.031,.059),w*1.055,.021,.175,0)
    tile((x,.023,-.047),w*1.56,.046,.112,0)
    if worker or big:
        contour([(x,.036,.171,w*.91,.077),(x,.074,.164,w*.9,.069),(x,.091,.134,w*.81,.056)],26 if big else 16)
def dress(role,guest=-1):
    priest,worker,digger,hunter=[guest<0 and role==k for k in range(4)]
    cloth=[24,48,29,35][role] if guest<0 else [36,24,48,32,28,25,37,50][guest]
    vest=[1,50,45,33][role] if guest<0 else cloth
    lining=[57,56,28,46][role] if guest<0 else [26,37,51,35,42,27,39,57][guest]
    w=[.197,.256,.274,.186][role] if guest<0 else [.179,.206,.225,.206,.236,.183,.205,.176][guest]
    hip=joint("Pelvis",(0,.84,0))
    loft((0,.793,0),[(-.069,w*.71,.096),(.008,w,.146),(.163,w*.77,.121)],24,14)
    if priest:cutaway(w,1,57,.064,.064,10)
    if worker:cutaway(w,48,26,.174,.763,6)
    if hunter:cutaway(w,33,47,.432,.734,8,True)
    if guest in (0,3,5,6,7):cutaway(w,cloth,lining,.051,.029,12)
    if guest in (1,2,4):cutaway(w,cloth,lining,.427,.481,8)
    torso=joint("Spine",(0,.927,0),hip)
    contour([(0,.784,.0,w*.979,.153),(0,.929,0,w*.781,.138),(0,1.029,0,w*.798,.129),
            (0,1.269,.008,w*1.084,.161),(0,1.345,0,w*1.181,.132),
            (0,1.399,0,w*.873,.119),(0,1.434,0,.091,.097)],vest,24,True,7,.03)
    oval((0,.924,.0),w*.83,.074,.159,3)
    tile((0,.924,.164),.109,.06,.02,56)
    tile((0,.924,.183),.068,.039,.019,16)
    for j in range(4):
        orb((0,.981+j*.056,.148+j*.007),.008,57,n=6)
    oval((0,1.455,0),.099,.146,.096,0)
    oval((0,1.426,0),.132,.061,.128,cloth)
    coat(role,w,cloth,lining,guest)
    if guest==1:
        bow(1.4,.163,37)
        for j in range(3):
            tile((-.184+j*.035,1.26,.163),.031,.066,.024,32+j)
            medallion((-.184+j*.035,1.217,.171),.018,52)
    if guest==4:
        for s in (-1,1):
            tile((s*.227,1.373,.039),.16,.037,.172,56)
            for j in range(7):
                x=s*(.163+.021*j)
                pipe((x,1.37,.125),(x,1.28-.023*cos(pi*j/7),.13),.006,57)
        for j in range(3):strand((-.14,1.29,.158),(.148,1.334,.152),.136+.029*j)
    if guest==7:
        for s in (-1,1):
            for j in range(7):
                x=s*(.128+j*.029)
                feather((s*.103,1.382,.163),(x,1.069+j*.027,.197-j*.013),.038,49+j%3,57,s)
    if guest==3:
        mantle(.332,32,56,1.292,.24)
        strand((-.183,1.334,.194),(.183,1.334,.194),.157,9,15,.009)
        medallion((0,1.154,.219),.034)
    head=joint("Head",(0,1.487,0),torso)
    contour([(0,1.43,-.021,.074,.068),(0,1.56,-.029,.139,.134),
             (0,1.653,-.017,.136,.143),(0,1.712,-.011,.113,.105)],0)
    if guest<0:[mitre,doctor,miner,owl][role]()
    else:mourner(guest)
    for s,label in ((-1,"L"),(1,"R")):
        x=s*(w+.032)
        shoulder=(x,1.335,0);elbow=(s*(w+.104),1.056,.006)
        wrist=(s*(w+.135),.819,.096)
        ua=joint("Arm"+label,shoulder,torso)
        size=.099 if worker or digger else .079
        limb(shoulder,elbow,size,cloth)
        # Tailored top sleeve and layered folded seam.
        contour([(x,1.24,0,size*1.09,size*.971),(x,1.312,0,size*1.161,size*1.107),
                 (x,1.373,0,size*.877,size*.925),(x-s*.024,1.396,0,size*.514,size*.589)],cloth,12,True)
        if digger or worker:
            for j in range(2):
                oval((x+s*.014,1.288-.046*j,0),size*1.155,.04,.118,26 if digger else 24,s*-.16)
        if guest<0:
            oval((x+s*.042,1.198,0),size,.025,size,56 if not digger else 44,s*.23)
        fore=joint("Forearm"+label,elbow,ua)
        limb(elbow,wrist,size*.87,44 if digger or hunter else cloth,2)
        for j in range(3):
            t=.492+j*.115;v=V(elbow).lerp(V(wrist),t)
            pipe(v,v+V((0,-.018,.005)),size*(.9-j*.04),56 if j==1 else 3,n=10)
        pipe(V(wrist)+V((0,.05,-.015)),wrist,.058,3,.051)
        joint("Hand"+label,wrist,fore)
        glove(wrist,s,16 if worker or digger else 3,False)
        x=s*(.141 if worker or digger else .107)
        thigh=(x,.822,0);knee=(x,.486,.019)
        leg=joint("Thigh"+label,thigh,hip)
        limb(thigh,knee,.107 if worker or digger else .091,25)
        boot(s,label,x,digger,44 if digger or hunter else 3,worker)

def bones(dancer):
    hip=joint("Pelvis",(0,.674,0))
    for s in (-1,1):
        leaf([(s*.009,.647,.063),(s*.054,.717,.023),(s*.16,.748,.004),
             (s*.163,.693,.018),(s*.126,.646,.028),(s*.076,.622,.034)],54,.073,.017)
        wire([(s*.018,.68,.01),(s*.089,.587,.03),(s*.136,.659,.031)],.016,8)
    tile((0,.679,.042),.082,.083,.051,44)
    gem(0,.681,.078,.056)
    for j in range(2):strand((-.121,.712,.063),(.111,.721,.053),.102+j*.029,56)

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
    # Their formal clothes have mostly rotted away. Let the ribs show through.
    for s in (-1,1):
        leaf([(s*.038,1.063,.117),(s*.22,1.058,.036),(s*.23,.799,.008),
              (s*.169,.921,.084),(s*.142,.736,.108),(s*.086,.932,.113)],24 if dancer else 28)
        leaf([(s*.048,1.067,.138),(s*.126,1.08,.083),(s*.146,1.024,.079),
              (s*.089,.905,.14)],26 if dancer else 30)
        wire([(s*.047,1.067,.142),(s*.089,.905,.144),(s*.124,1.008,.105)],.004,56)
        for i in range(4):
            leaf([(s*.196,1.042,.014-i*.033),(s*.157,.83,.044-i*.037),
                  (s*(.205+.024*i),.421+.068*sin(i*3.9),-.069-i*.038)],24 if dancer else 28)
    if dancer:
        bow(1.053,.152,34)
        strand((-.095,.936,.147),(.137,.974,.141),.132)
    else:
        oval((0,1.072,0),.137,.069,.124,32)
        for i in range(3):
            feather((.101,1.066,.011),(.304+i*.041,.863+i*.123,-.18),.047,33+i%2,32)
        medallion((0,1.044,.134),.038)
    head=joint("Head",(0,1.084,0),spine)
    contour([(0,1.161,.069,.084,.082),(0,1.219,.018,.111,.143),
        (0,1.252,.006,.149,.141),(0,1.32,-.009,.163,.164),
        (0,1.387,-.024,.174,.177),(0,1.447,-.023,.139,.156),
        (0,1.49,-.023,.072,.084)],54,16,True)
    for s in (-1,1):
        def panel(verts,c,r=.004):
            leaf([(s*x,y,z) for x,y,z in verts],c,.012,r)
        panel([(.016,1.321,.162),(.135,1.36,.119),(.138,1.283,.124),
               (.1,1.25,.164),(.045,1.262,.183)],0)
        panel([(.005,1.315,.17),(.076,1.387,.155),(.153,1.384,.087),
               (.123,1.334,.138),(.047,1.309,.186)],9,.02)
        panel([(.067,1.246,.164),(.133,1.284,.133),(.162,1.263,.121),
               (.139,1.229,.137),(.087,1.202,.147)],8,.009)
        panel([(.028,1.292,.186),(.106,1.307,.169),(.087,1.294,.177),
               (.065,1.288,.187)],63 if dancer else 62)
        panel([(.0,1.274,.172),(.029,1.222,.166),(.009,1.227,.179)],0)
        panel([(.005,1.217,.176),(.069,1.223,.159),(.098,1.183,.145),(.0,1.176,.169)],9)
    tile((0,1.154,.109),.156,.067,.093,0)
    for k in range(-3,4):
        if k==-2 and not dancer: continue
        tile((k*.022,1.17,.169-abs(k)**2*.003),.021,.031+.006*cos(k*3),.03,57 if k==2 else 9,k*.026)
    if dancer:
        top_hat(1.417,1,33,-.13)
    else:
        wire([(-.048,1.472,.09),(-.07,1.449,.126),(-.056,1.422,.141),
              (-.083,1.383,.152)],.004,40)
        flare((0,1.371,.162),.022,.044,56)
    joint("Jaw",(0,1.176,.014),head)
    contour([(0,1.091,.111,.06,.038),(0,1.117,.109,.093,.057),
             (0,1.131,.115,.097,.047)],8,10,True)
    for s in (-1,1):pipe((s*.079,1.123,.091),(s*.114,1.206,.017),.021,54,.024)
    for k in range(-3,4):tile((k*.022,1.143,.162-abs(k)**2*.003),.02,.024,.024,9,k*-.048)
    def limb(a,b,double=False):
        d=V(b)-V(a)
        loft(a,[(d.length*t,r,r*.92) for t,r in [(0,.033),(.17,.023),(.37,.019),
            (.69,.016),(.88,.027),(1,.033)]],54,9,rotation=V((0,1,0)).rotation_difference(d))
        if double:pipe(V(a)+V((.025,0,0)),V(b)+V((.029,0,0)),.011,8)
        for p in (a,b):
            for j in (-1,1):orb(V(p)+V((j*.013,0,.005)),(.024,.032,.028),8,n=7)
        if dancer and double:
            for f in (.69,.82):pipe(V(a)+d*f,V(a)+d*(f+.065),.043,56,.04)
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
        glove(d,side,17 if role in (1,2) else 3,True)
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
    if index<4:dress(index);height=[2.12,2.07,1.90,1.97][index]
    elif index<6:bones(index==4);height=1.7 if index==4 else 1.51
    elif index<14:dress((index-6)%4,index-6);height=round(1.71+.036*(index%5),3)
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
    scene.render.resolution_x=1450;scene.render.resolution_y=1050;scene.render.resolution_percentage=100
    scene.world=bpy.data.worlds.new('Dawn');scene.world.color=(.046,.055,.08)
    bpy.ops.object.camera_add(location=(3,-12,2.68))
    cam=bpy.context.object;cam.data.type='ORTHO';cam.data.ortho_scale=7.8
    cam.rotation_euler=(V((3,0,1.07))-cam.location).to_track_quat('-Z','Y').to_euler()
    scene.camera=cam
    for p,c,v in [((2,-4,5),(1,.86,.64),550),((6,-2,3),(.68,.88,1),230),((4,2,4),(.78,.89,1),610),((3,0,1),(1,.91,.84),230)]:
        bpy.ops.object.light_add(type='AREA',location=p)
        l=bpy.context.object; l.data.color=c;l.data.energy=v;l.data.size=4
        l.rotation_euler=(V((3,3,-1) if p==(3,0,1) else (3,0,1))-l.location).to_track_quat('-Z','Y').to_euler()
    for i,r in enumerate(rigs):
        if i<6:r.location=(i*1.19,0,0);r.rotation_euler.z=([-.22,-.56,.1,.31,.17,.1][i])
        elif i<14:r.location=((i-6)*.95-.31,3,-2.47)
    cam.location.z-=1.06
    scene.render.filepath=str(home/'Cast.png')
    bpy.ops.render.render(write_still=True)

"""No. 06 / The Lamplighters. Profiled metalwork, leaded glass and period work clothes.
Executed by cast.py in its authoring coordinates. All dimensions in metres.
"""
def lathe(rows,colour,n=24,sharp=False):
    loft((0,0,0),[(y,r,r) for y,r in rows],colour,n,rotation=Quaternion((0,1,0),pi/n if n%4==2 else 0),smooth=not sharp)

def step_ring(y,r,h,c,n=24):
    lathe([(y-h/2,r*.947),(y-h*.26,r),(y+h*.26,r),(y+h/2,r*.947)],c,n)

def radial(a,y,r):
    return V((sin(a)*r,y,cos(a)*r))

def rim_bolts(n,y,r,size=.005):
    for j in range(n):
        orb(radial(TAU*(j+.5)/n,y,r),size,57,n=5)

def lantern(role):
    # Metal socket and wick adjuster visible above the collars.
    lathe([(1.422,.071),(1.454,.074),(1.485,.058),(1.51,.099)],44)
    step_ring(1.475,.078,.014,56)
    step_ring(1.495,.095,.013,3)
    if role==2:
        hurricane()
        return
    n=[6,10,0,8][role]
    r0,r1=[(.112,.133),(.112,.154),(0,0),(.103,.145)][role]
    a,b=1.535,1.755
    lathe([(1.492,.073),(1.505,r0*.94),(1.522,r0+.009),(a+.005,r0+.002)],3,n,True)
    step_ring(a-.002,r0+.013,.014,56,n)
    step_ring(a-.021,r0+.005,.008,57,n)
    # Separate glass faces, each bordered by brass mullions.
    lathe([(a,r0),(b,r1)],62,n,True)
    for j in range(n):
        angle=TAU*j/n
        u=radial(angle+pi/n,a,r0+.001)
        v=radial(angle+pi/n,b,r1+.001)
        pipe(u,v,.010,44,.013)
        pipe(u+radial(angle+pi/n,0,.009),v+radial(angle+pi/n,0,.011),.0029,56)
        for t in (.06,.933):
            p=u.lerp(v,t)
            pipe(p,p+V((0,.014,0)),.014,56,n=8)
        def window(x,t):
            # Follow the sloping glass in the polygon's local tangent frame.
            r=r0+(r1-r0)*t
            return radial(angle,a+(b-a)*t,r*cos(pi/n)+.0037)+radial(angle+pi/2,0,x*r*sin(pi/n))
        if role==0:
            for s in (-1,1):
                wire([window(s*x,t) for x,t in ((.86,.03),(.86,.63),(.74,.76),(.48,.84),(0,.92))],.0055,44)
                wire([window(s*.77,.84),window(s*.03,.96)],.0035,56)
            if j in (0,3):
                pipe(window(0,.012),window(0,.69),.009,44)
                pipe(window(-.56,.469),window(.56,.469),.009,44)
                orb(window(0,.469)+radial(angle,0,.008),.011,57,n=6)
        if role==1:
            for x in (-.48,.48):
                pipe(window(x,.01),window(x,.99),.0029,56,n=6)
        if role==3:
            for s in (-1,1):
                wire([window(s,.05),window(0,.45),window(-s,.91)],.0048,44)
            orb(window(0,.45)+radial(angle,0,.004),.008,57,n=6)
    step_ring(b-.008,r1+.012,.019,44,n)
    step_ring(b-.012,r1+.017,.006,56,n)
    rim_bolts(n,a-.006,r0+.014)
    if role==0:
        # Raised, hollow hood. The cowl has a real opening to keep the window visible in profile.
        lathe([(b-.006,.15),(b+.045,.111),(b+.082,.03)],3,6,True)
        hood()
    if role==1:
        # Wide beaver hat with curled brim, ribbon and a small cockade.
        def curl(i,a,p):return (p[0],p[1]+.042*cos(a)**4-.013*sin(a),p[2])
        contour([(0,y,0,r,r*.95) for y,r in [(1.744,.147),(1.745,.24),(1.753,.284),
                   (1.765,.285),(1.769,.253),(1.774,.156)]],0,36,offset=curl)
        contour([(0,y,0,r,r*.95) for y,r in [(1.758,.286),(1.762,.286)]],45,36,offset=curl)
        lathe([(1.75,.149),(1.797,.151),(1.891,.159),(1.907,.151),(1.919,.111)],48,32)
        step_ring(1.8,.156,.053,3,32)
        step_ring(1.781,.156,.006,56,32)
        tile((-.048,1.8,.15),.058,.039,.017,56,.01)
        tile((-.048,1.8,.161),.044,.029,.015,3,.01)
        tile((-.048,1.8,.17),.007,.033,.004,57)
    if role==3:
        # Sloping brim with a creased, weatherbeaten peak.
        def bent(i,a,p):return (p[0]-.06*max(0,i-4)*.25,p[1]+.035*cos(a*2+.64)-.028*cos(a),p[2])
        contour([(0,y,0,r,r) for y,r in [(1.758,.145),(1.699,.234),(1.704,.254),(1.712,.255),
           (1.721,.233),(1.798,.15),(1.883,.134),(1.903,.105),(1.889,.048)]],44,28,True,5,.044,bent)
        contour([(0,y,0,r,r) for y,r in [(1.705,.256),(1.712,.257)]],46,28,True,5,.044,bent)
        contour([(-.016,y,0,r,r) for y,r in [(1.801,.155),(1.828,.15)]],35,28,offset=bent)
        for i in range(5):
            tile((.103+i*.018,1.807-.014*i,.149-i*.012),.009,.025,.009,57,-.53)

def hurricane():
    # An ovoid glass reservoir held between spun caps and eight curved stays.
    profile=[(1.516,.074),(1.54,.105),(1.582,.137),(1.631,.154),(1.68,.153),(1.724,.127),(1.751,.094)]
    lathe(profile,62,32)
    for j in range(8):
        a=(j+.5)*TAU/8
        wire([radial(a,y,r+.003) for y,r in profile],.007,44)
        wire([radial(a,y,r+.008) for y,r in profile],.0027,56)
    for y,r,h,c in ((1.519,.099,.026,44),(1.532,.109,.011,56),(1.642,.16,.014,44),
                    (1.647,.161,.004,57),(1.732,.155,.016,44),(1.742,.171,.012,56)):
        step_ring(y,r,h,c,32)
    rim_bolts(8,1.641,.16,.006)
    lathe([(1.739,.166),(1.75,.186),(1.769,.19),(1.78,.166),(1.804,.147),
           (1.836,.098),(1.85,.062)],45,20,True)
    step_ring(1.75,.191,.011,44)
    step_ring(1.837,.096,.015,56)
    step_ring(1.856,.058,.024,3)
    step_ring(1.875,.038,.014,56)
    for j in range(10):
        a=j*TAU/10
        wire([radial(a,y,r) for y,r in [(1.771,.18),(1.806,.145),(1.842,.081)]],.006,44)
        pipe(radial(a,1.785,.159),radial(a,1.807,.142),.011,3,n=6)

def hood():
    # Cowl flares over the shoulders, then falls to the back.
    rows=[(1.408,.21,.185,-.04,1.04),(1.485,.177,.183,-.015,1.1),
          (1.62,.18,.19,-.007,.847),(1.748,.179,.194,-.005,.694),
          (1.82,.151,.182,-.017,.4),(1.89,.073,.126,-.019,.16),(1.932,.002,.047,-.034,.02)]
    start=len(points);n=24
    for j,(y,w,d,z,cut) in enumerate(rows):
        for k in range(n+1):
            t=k/n
            a=cut+(TAU-2*cut)*t
            edge=abs(t*2-1)**10
            f=1+.037*cos(a*9+.16*j)
            points.append(blender((w*sin(a)*f,y+edge*(.044 if j>=4 else -.02),z+d*cos(a)*f+edge*.056)))
            weights.append(current)
    for j in range(len(rows)-1):
        for k in range(n):
            i=start+j*(n+1)+k
            faces.append((i,i+1,i+n+2,i+n+1));tones.append(24);rounded.append(True)
    inner=len(points)
    for idx in range(start,inner):
        x,depth,z=points[idx]
        points.append((x*.98,depth*.98,z-.002));weights.append(current)
    for j in range(len(rows)-1):
        for k in range(n):
            i=inner+j*(n+1)+k
            faces.append((i,i+n+1,i+n+2,i+1));tones.append(1);rounded.append(True)
    for edge in (0,n):
        line=[xyz(V(points[start+j*(n+1)+edge])) for j in range(len(rows))]
        wire(line,.012,1)
        wire([V(p)+V((0,0,.009)) for p in line],.004,56)


def scout_coat(w):
    # Scarf with two unequal tails and a side satchel under a bandolier.
    mantle(.292,33,44,1.285,.18)
    for i in range(3):
        oval((0,1.361+i*.042,.006),.19-i*.018,.075,.187-i*.013,35 if i!=1 else 34,.1*(-1)**i)
    for j in (-1,1):
        x=.093+j*.036
        y=.918+.08*j
        leaf([(x-.046,1.391,.171),(x+.037,1.39,.174),(x+.09,1.211,.22),
              (x+.122,y+.014,.191),(x+.042,y,.222),(x+.02,1.178,.249)],35,.016,.014)
        for k in range(5):
            a=x+.048+k*.016
            pipe((a,y+.009,.22-.006*k),(a+.006,y-.05-.012*cos(k*3),.217-.006*k),.0036,34)
    sash(-1,w,44)
    tile((-.021,1.222,-.179),.325,.332,.168,44)
    tile((-.021,1.298,-.266),.342,.13,.056,45)
    for s in (-1,1):
        tile((s*.104,1.24,-.296),.033,.343,.025,3)
        tile((s*.104,1.22,-.313),.043,.058,.016,56)
    tile((-.206,.797,.109),.225,.245,.126,44,-.13)
    tile((-.206,.842,.178),.244,.13,.021,45,-.13)
    tile((-.206,.795,.202),.043,.165,.018,3,-.13)
    gem(-.206,.787,.217,.047)


def watch():
    # Open enamel pocket watch and draped double chain.
    for j in range(2):
        strand((-.171,1.016,.145),(.063,.994,.183),.063+j*.047,56,17,.004)
    x,y,z=-.155,.898,.205
    pipe((x,y,z-.021),(x,y,z),.052,56,.052,18)
    pipe((x,y,z),(x,y,z+.004),.044,9,.044,20)
    loop((x,y+.064,z),.012,.004,57,n=10)
    wire([(x-.018,y+.016,z+.008),(x,y,z+.008),(x+.013,y+.028,z+.008)],.003,0)
    for j in range(12):
        ang=j*pi/6
        tile((x+.036*sin(ang),y+.036*cos(ang),z+.006),.003,.007,.003,44,-ang)

def night_shift(role):
    # The wick shines through the windows of a dark enamel half-mask.
    # Give each employee a different optical instrument and a different expression.
    y=1.652
    r=[.037,.033,.047,.039][role]
    z=[.139,.155,.17,.143][role]
    for s in (-1,1):
        x=s*(r+.009)
        h=y+(.009*s if role==3 else 0)
        p=(x,h,z)
        orb(p,(r*1.19,r*1.13,.022),25,n=14)
        loop((x,h,z+.015),r,.006,57 if role!=3 else 56,n=12)
        if role==2 or role==1 and s==1:
            loop((x,h,z+.022),r*.83,.004,59,n=10)
            wire([(x-r*.7,h,z+.024),(x-r*.18,h+r*.59,z+.025)],.0035,60)
        if role!=3 or s<0:
            orb((x+.004,h,z+.023),(.008,.016 if role!=2 else .011,.005),63 if role==1 else 61,n=8)
        else:
            pipe((x-.015,h-.004,z+.022),(x+.015,h+.006,z+.022),.004,61)
        brow=[-.009,.012,0,.017][role]*s
        pipe((x-r*.84,h+r-brow,z+.02),(x+r*.84,h+r+brow,z+.02),.009,44,.006)
    pipe((-.016,y+.005,z+.018),(.016,y+.005,z+.018),.005,56)
    if role==1:
        strand((.066,1.626,z+.014),(.13,1.545,.014),.049,57,11,.003)
    if role==2:
        # Plume of battered copper tubing on the cap.
        pipe((0,1.80,.116),(0,1.80,.189),.042,44,.049)
        pipe((0,1.80,.184),(0,1.80,.199),.038,57)
        orb((0,1.80,.198),(.032,.032,.012),61)
    if role==3:
        feather((.124,1.819,-.031),(.303,2.027,-.182),.046,21,23)
    if role==0:
        gem(0,1.773,.159,.027)

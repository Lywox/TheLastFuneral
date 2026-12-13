# Authored in metres. Called by village.py inside Blender, coordinates are Unity X/Y/Z.
plots_county=[(-46,-23),(-46,23),(-77,23),(-99,-23),(46,-23),(46,23),(77,23),(99,-23),
              (-77,-23),(-99,23),(-92,65),(-92,-65),(77,-23),(99,23),(92,65),(92,-65),
              (-181, 65),(197, -65),(224, 193),(-234, -193),(-307, 193),(323, -193),(-398, -363),(416, 363)]
names_county="WILLOW HAZEL PIPER LARCH MAPLE IRIS ROSE FOX ALDER REED BARROW LINDEN BRIAR JUNIPER ASH CEDAR MERCY HILLCREST RIVERSIDE BLACKWOOD MARKET FOUNDRY CAIRN SUMMIT".split()
def manor(index,x,z):
    name=names_county[index]
    floors=2 if index%2 else 1
    height=floors*3.5
    plaster=["d7b686","c0b2a0","debb95","c39c82","b4b397","b7bab5"][index%6]
    fabric=["355756","7c333b","415374","805447","574470"][index%5]
    rafters="493231"
    def box(t,a,b,c,w,h,d,hard=False):
        (solid if hard else block)(t,(x+a,b,z+c),(w,h,d))
    def rug(a,y,b,w,d):
        box(fabric,a,y,b,w,.022,d)
        for s in (-1,1):
            for f in (0,.103):
                box("d6ac77",a+s*(w/2-.11-f),y+.018,b,.041,.009,d-.18)
                box("d6ac77",a,y+.017,b+s*(d/2-.11-f),w-.19,.009,.046)
        for j in range(-1,2):
            block(gold,(x+a,y+.018,z+b+j*d*.255),(.64,.012,.64),yaw=.785)
            block(fabric,(x+a,y+.027,z+b+j*d*.255),(.47,.013,.47),yaw=.785)
    def bookshelf(a,y,b):
        box(rafters,a,y+1.32,b,.71,2.54,3.12,True)
        for j in range(5):
            box(wood,a+.076,y+.24+j*.485,b,.84,.096,3.19)
            for k in range(13):
                h=u(.23,.414);d=b+(k-6)*.222
                box(pick(["643738","365567","345b54","b28f65","a26343"]),a+.416,y+.287+j*.485+h/2,d,.125,h,.193)
                if k%3==1:box(gold,a+.48,y+.36+j*.485,d,.018,.023,.16)
    def bed(a,y,b):
        box(wood,a,y+.39,b,2.16,.72,2.8,True)
        box("e4d2aa",a,y+.8,b,2.21,.23,2.76)
        box(fabric,a,y+.93,b-.39,2.27,.14,1.96)
        box(gold,a,y+1.01,b-.96,2.24,.033,.075)
        for d in (-1,1):
            box("f4dcb6",a+d*.52,y+1.03,b+.89,.85,.2,.51)
            for k in (-1,1):
                cone(rafters,x+a+d*1.05,y+.06,z+b+k*1.38,.082,1.43,.068)
                cone(gold,x+a+d*1.05,y+1.49,z+b+k*1.38,.094,.24,.009)
        box(wood,a,y+1.12,b+1.38,2.07,.81,.15)
    def desk(a,y,b):
        box(wood,a,y+.58,b,2.36,1.12,.99,True)
        box("b58358",a,y+1.16,b,2.52,.12,1.14)
        for k in range(5):
            block("efdaa9",(x+a+u(-.09,.09),y+1.24+k*.017,z+b),(.57,.019,.44),yaw=u(-.23,.23))
        for j in (-1,1):
            cone(iron,x+a+j*.82,y+1.23,z+b,.154,.38,.043)
            cone(glow,x+a+j*.82,y+1.61,z+b,.176,.28,.112)
            cone(gold,x+a+j*.82,y+1.89,z+b,.13,.073,.031)
    def hearth(a,b):
        box("6d5f56",a,1.39,b,.85,2.78,2.92,True)
        box(iron,a+.441,.79,b,.057,1.41,1.96)
        box("a58059",a,1.63,b,1.17,.19,3.33)
        for k in range(-3,4):
            cone("ff8c42!",x+a+.53,.07,z+b+.215*k,.147,u(.34,.92),.012)
        for k in (-1,0,1):
            cone(trim,x+a+.21,1.73,z+b+k*.71,.1,.44,.045)
            cone(glow,x+a+.21,2.17,z+b+k*.71,.06,.143)
    def seat(a,b):
        box(fabric,a,.405,b,1.2,.79,2.95,True)
        box(rafters,a+.81,1.02,b,.115,1.73,3)
        for j in (-1,0,1):
            box(fabric,a+.56,1.29,b+j*.93,.46,1.1,.89)
            box("c79b70" if index%2 else "718588",a,.83,b+j*.93,1.11,.24,.89)
        for j in (-1,1):box(wood,a,1.02,b+j*1.41,1.26,.24,.21)
    # Two open doors, deep lintels, projecting porches and exposed framing.
    box("744937",0,.02,0,14,.05,12)
    for j in range(-8,9):box("916344",j*.807,.05,0,.785,.022,11.98)
    for s in (-1,1):
        box(plaster,s*7,height*.5,0,.27,height,12,True)
        for a in (-4.4,4.4):
            box(plaster,a,1.75,6*s,5.2,3.5,.23,True)
            for n in range(floors):
                for off in (-1,1):
                    painted_window(x+a+off*1.04,1.81+n*3.5,z+6.15*s,s)
                    painted_window(x+a+off*1.04,1.81+n*3.5,z+5.86*s,-s)
        box(wood,0,3.22,6*s,3.82,.55,.34)
        if floors>1:
            box(plaster,0,5.25,s*6,13.98,3.5,.24,True)
            painted_window(x,5.26,z+s*6.23,s)
        for a in (-6.87,-4.42,-1.85,1.85,4.42,6.87):
            box(rafters,a,height*.5,6*s,.188,height,.42)
        for d in (-4,-2,0,2,4):box(wood,7*s,height*.5,d,.42,height,.19)
        for n in range(floors+1):
            y=.14 if n==0 else n*3.5
            box(rafters,0,y,6*s,14.3 if n else .01,.18 if n else .01,.42)
            box(wood,7*s,y,0,.41,.24,12.58)
        for j in range(13):
            box(plaster,0,height+.166+j*.326,6*s,14-j*1.07,.334,.225)
        painted_window(x,height+1.51,z+6.19*s,s)
        box(wood,0,3.13,s*6.94,4.93,.24,2.26)
        box(gold,0,3.23,s*7.98,5.09,.084,.16)
        for d in (-1,1):
            box(rafters,2.18*d,1.57,s*7.55,.22,3.14,.22,True)
            box(gold,2.18*d,2.77,s*7.55,.32,.2,.32)
            box(dark,2.18*d,.26,s*7.55,.44,.55,.44)
        sign(name,x,3.37,z+s*8.11,3.93,s<0)
        lantern(x+2.7*s,z+s*7.9)
    roof(x,z,height,15.31,13.79,[russet,green,slate][index%3])
    box("856052",-4.2,height+1.9,-2.38,.99,4.47,.96)
    box(trim,-4.2,height+4.06,-2.38,1.24,.24,1.21)
    box(rafters,0,height+.07,0,13.95,.14,11.95)
    for n in range(floors):
        y=n*3.5
        for s in (-1,1):
            box(wood,0,y+3.29,s*3.07,13.95,.19,.17)
            box(rafters,-2.35,y+1.56,s*4.04,.16,3.1,3.72,True)
            for k in range(7):
                box(fabric,-2.35,y+1.5,s*4.04+.51*(k-3),.185,2.58,.046)
            box(gold,-2.35,y+1.22,s*4.04,.19,.061,3.61)
        box(rafters,-2.35,y+3.02,0,.26,.32,4.94)
        rug(0,y+.086,0,3.42,9.83)
        for d in (-1,1):
            pole(iron,(x,y+3.41,z+d*2.94),(x,y+2.83,z+d*2.94),.025)
            cone(glow,x,y+2.59,z+d*2.94,.19,.27,.27)
            cone(wood,x,y+2.82,z+d*2.94,.4,.14)
            lights.append((x,y+2.61,z+d*2.94))
    bookshelf(-6.36,0,3.71)
    hearth(-6.35,-.4)
    desk(-4.69,0,-4.88)
    seat(2.86,1.46)
    rug(-4.35,.086,.19,2.58,5.77)
    # Dining room and bedroom or an open staircase to a private study.
    if floors==1:
        bed(5.16,0,3.6)
        desk(4.9,0,-4.28)
        rug(5.1,.086,-.77,2.67,4.32)
        box("986246",4.95,1.32,-.15,3.93,2.65,.18,True)
        box("513535",4.95,1.69,-.29,1.31,1.43,.098)
        box(gold,4.95,1.69,-.37,1.19,1.31,.04)
        box(fabric,4.95,1.69,-.41,1.04,1.19,.04)
    else:
        # Full width landing at +Z and an unobstructed opening over all 18 risers.
        box("996c4b",-1.61,3.46,0,10.76,.17,12,True)
        box("996c4b",5.39,3.46,4.45,3.22,.17,3.1,True)
        box("996c4b",5.39,3.46,-5.06,3.22,.17,1.88,True)
        for j in range(18):
            q=-4.12+(j+.5)*7.02/18
            y=.061+(j+1)*3.48/18
            box(wood,5.4,y-.105,q,3.09,.205,.397)
            box("a77853",5.4,y-.017,q,3.06,.033,.391)
            box(fabric,5.4,y+.006,q,1.48,.025,.387)
            if j%2==0:box(rafters,3.93,y+.46,q,.107,.99,.111)
        pole(wood,(x+3.93,1.16,z-4.12),(x+3.93,4.65,z+2.9),.074)
        box(wood,3.73,4.09,-.81,.12,1.1,6.46,True)
        for j in range(9):box(gold,3.64,4.12,-3.68+j*.71,.106,.49,.102)
        box(wood,3.73,4.67,-.79,.22,.132,6.73)
        box(wood,5.35,4.07,-4.22,3.12,1.03,.16,True)
        bookshelf(-6.36,3.5,-2.14)
        bed(-4.67,3.5,3.83)
        desk(.45,3.5,-4.83)
        rug(-4.5,3.587,-1.5,2.82,4.53)
        sign("STUDY",x+5.38,3.24,z-5.73,2.29,False)
        lights.append((x+5.25,3,z-.3))
    finish(name+" residence")
for idx,(x,z) in enumerate(plots_county):manor(idx,x,z)

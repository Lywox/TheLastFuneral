"""The Midnight Register. Sampled acoustic chamber score in D minor."""
import numpy as np


def arrange(takes,master,piece,hz):
    bank={'p':{41:'p10',53:'p16',65:'p22',77:'p28'}}
    for k in 'czoh':
        bank[k]={int(n[1:]):n for n in takes if n[0]==k and n[1:].isdigit()}
    def add(t,vol,note,duration,ins='p',attack=None):
        pitch=min(bank[ins],key=lambda m:abs(note-m))
        bowed=ins in 'co'
        speed=2**((note-pitch)/12)
        y=piece(bank[ins][pitch],0,duration*speed,speed,
                attack or (.32 if bowed else .002),min(.61,duration*.37))
        y*=vol*min(.15/y.std(),1.1)
        put(t,y)
    def put(t,y):
        n=round(t*hz)
        stop=min(len(x)-n,len(y))
        x[n:n+stop]+=y[:stop]
        if loop and stop<len(y):x[:len(y)-stop]+=y[stop:]

    # Held bass, fifths and restrained appoggiaturas. Each mode shares the
    # harmonic plan so a danger cue can replace exploration in mid-phrase.
    loop=True
    changes=[(38,53,57),(34,53,58),(41,53,60),(36,52,55),
             (31,50,58),(38,53,57),(34,50,53),(33,52,61)]
    for mood in ['foyer','waltz','ceremony','suspense','chase','chaos']:
        x=np.zeros(32*hz)
        for bar,(root,third,high) in enumerate(changes):
            t=bar*4
            if mood=='foyer':
                # A distant upright under soft bowed cellos, breathing between phrases.
                add(t,.42,root,4.85,'c',.79)
                add(t+.06,.76,root+12,3.93)
                add(t+.12,.47,third+12,3.59)
                if bar not in (1,4):
                    add(t+1.38,.49,high+12,2.85)
                if bar in (1,3,5,6):
                    add(t+2.76,.26,third+12,2.18,'h')
                if bar==7:add(t+3.25,.36,64,2.21)
            elif mood=='ceremony':
                for j,m in enumerate([root,third,high]):
                    add(t+.04*j,.31 if not j else .25,m,4.28,'o')
                add(t+.62,.22,high+12,3.32,'c')
                add(t+2.57,.58,third+12,2.81,'h')
            elif mood=='waltz':
                add(t,.4,root,4.35,'c')
                for beat,m in enumerate([root+12,third,high,root+19,third,high+12]):
                    add(t+beat*2/3,.6 if beat in (0,3) else .32,m,2.34,'p' if beat%3 else 'h')
                if bar%2==0:add(t+.74,.22,third+12,3.04,'c')
            elif mood=='suspense':
                add(t,.45,root,4.17,'c')
                add(t+.28,.26,root+19,3.8,'c')
                for k in range(3):
                    add(t+k*4/3,.53,root,.52,'z')
                    add(t+k*4/3+.22,.29,root+7,.34,'z')
                if bar%2:add(t+2.34,.31,high+12,2.3,'p')
            else:
                add(t,.27,root,4.2,'c')
                for j,m in enumerate([root,third,high,root+7,third,high,root,high,third,root+7,high,third]):
                    b=t+j/3
                    add(b,.78 if not j%3 else .43,m,.64,'z')
                    if j in (1,4,7,10):add(b,.37,third+12,1.07,'h')
                    if mood=='chaos' and j%3:
                        add(b+.085,.61,m+12,.49,'p')
                        put(b+.153,.064*piece('clock',.265,.064,1.19))
                if mood=='chaos':
                    for j,m in enumerate([high,third,root+19,third]):
                        add(t+j+.11,.28,m+12,.92,'c',.096)
                else:add(t+.46,.22,third+12,2.19,'c')
        master(mood,x,3550 if mood=='foyer' else 4970,.44 if mood=='foyer' else .29,.55,True)

    for name,major in [('payday',True),('overtime',False)]:
        x=np.zeros(8*hz)
        for j,(root,a,b) in enumerate([(38,54,57),(43,55,59),(33,52,61),(38,54,57)] if major
                                        else [(38,53,57),(34,50,53),(31,50,58),(33,52,61)]):
            add(j*2,.4,root,2.62,'c')
            add(j*2+.07,.35,a,2.38,'o')
            add(j*2+.15,.59,b+12,2.5,'p')
        master(name,x,4190,.36,.55,True)
    # A circular crossfade keeps the night field recording continuous.
    for key,duration in [('yardAir',12),('hearth',8)]:
        n=duration*hz
        x=takes['garden'][:n].copy()
        fad=np.arange(hz)/(hz-1)
        x[:hz]=x[:hz]*fad+takes['garden'][n:n+hz]*(1-fad)
        x/=np.max(abs(x))
        if key=='hearth':
            for j in range(8):put(j+.27,.28*piece('clock',.242+(j%2),.28,.83))
        master(key,x,4750 if key=='yardAir' else 2100,.08,.43,True)
    loop=False
    for key,notes in [('start',[38,50,57]),('bless',[50,57,65,69]),('win',[38,54,57,66,69]),
                      ('lose',[38,57,53,52,49]),('mistake',[39,52,50]),('organ',[38,50,53,57,65])]:
        x=np.zeros(round(hz*(4.15 if key=='organ' else 3.35)))
        for j,m in enumerate(notes):
            add(.139*j,.83,m,2.54,'o' if key=='organ' else 'c' if j==0 else 'p',.06 if j==0 else None)
        if key=='mistake':put(.01,.25*piece('Close03',0,.8,.73))
        if key=='bless':put(.13,.076*piece('bell',.074,.63,.61))
        master(key,x,3880,.43,.4)
    # Cathedral strike made from layered, transposed recorded bells and organ.
    x=np.zeros(5*hz)
    for speed,g in ((.132,.31),(.167,.26),(.265,.18)):
        put(0,g*piece('bell',.118,.63,speed,.007,.81))
    add(.08,.57,38,4.15,'o',.11)
    add(.12,.29,50,3.35,'c',.19)
    put(.04,.26*piece('Close08',0,.47,.75))
    x*=np.exp(-np.arange(len(x))/(2.06*hz))
    master('bell',x,3290,.48,.49)

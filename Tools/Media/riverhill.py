"""Additional Riverhill cues. Run through render.py to share the source instruments."""

def produce(Sound, pitch, hz, rng):
    import numpy as np
    tau = 2*np.pi

    def syllable(a, start, duration, hz0, hz1, gain, vowel, rough=.025):
        # A sung glide through a pair of broad resonances. No recorded speech.
        n = round(duration*hz)
        t = np.arange(n)/hz
        q = t/duration
        pitch_curve = hz0+(hz1-hz0)*q+.16*hz0*np.sin(q*np.pi)
        pitch_curve *= 1+rough*np.sin(43*t)+.5*rough*np.cos(89*t)
        phase = tau*np.cumsum(pitch_curve)/hz
        shape = np.sin(np.pi*q)**.8
        shape *= .81+.19*np.sin(152*t)
        stream = np.zeros(n)
        for partial in range(1,min(25,int(8700/max(hz0,hz1)))):
            resonances = sum(np.exp(-.5*((pitch_curve*partial-f)/w)**2) for f,w in vowel)
            stream += np.sin(phase*partial)*(.24+resonances)/partial**.68
        at = round(start*hz)
        a.x[at:at+n] += gain*stream*shape
        a.tap(start, duration, 1500, gain*.032,duration,attack=.03,grit=780)

    def organ(a, s, m, level, duration):
        f=pitch(m)
        for partial, gain in [(1,1),(1.004,.33),(2,.45),(3,.17),(4,.06),(6,.04)]:
            a.tap(s,duration,f*partial,level*gain,duration,attack=.11)

    def pluck(a,s,m,g):
        f=pitch(m)
        for h in (1,2,3,4):
            a.tap(s,.42,h*f,g/h,.115/h**.4,-f*.038*h,attack=.004)
        a.tap(s,.11,1800,g*.13,.015,grit=780)

    # All modes share the original 16-bar D minor waltz harmony. A downbeat
    # remains a downbeat when the player changes room, including during a chase.
    roots = [38,38,34,33,38,41,36,33,38,41,43,36,34,31,33,33]
    for part in ('ceremony','chase','chaos','suspense'):
        a=Sound(32,True)
        for bar,root in enumerate(roots):
            t=bar*2
            third=3 if root in (38,43,31) else 4
            chord=[0,third,7,12,12+third,19]
            if part=='ceremony':
                organ(a,t,root,.67,2.4)
                for j,n in enumerate(chord[:3]):
                    organ(a,t+.046*j,root+12+n,.42,2.15)
                for j,k in enumerate([(3,2),(1,2),(4,3),(2,1)][bar%4]):
                    organ(a,t+j*4/3,root+12+chord[k],.31,1.45 if not j else .82)
                if bar%4==0:
                    a.chime(t+.04,root+36,.12,.67)
            elif part=='suspense':
                a.tap(t,2.85,pitch(root),.64,1.7,attack=.29)
                for h in (1.0,1.015):
                    a.tap(t+.03,2.25,pitch(root+19)*h,.15,1.15,attack=.48)
                for step in range(3):
                    beat=t+step*2/3
                    for d,g in ((0,.9),(.17,.58)):
                        a.tap(beat+d,.19,85,g,.057,-40,attack=.008)
                        a.tap(beat+d,.24,170,g*.15,.049,attack=.008,grit=93)
                if bar%2:
                    a.tap(t+.4,2.1,630,.04,.82,attack=.81,grit=210)
                    a.chime(t+1.33,root+43,.065,.82)
            elif part=='chase':
                for j,k in enumerate([0,0,2,1,2,1] if bar%2==0 else [0,2,3,2,1,2]):
                    b=t+j/3
                    pluck(a,b,root+chord[k]+(0 if not j else 12),.85 if not j else .47)
                    a.tap(b,.15,3900,.053,.037,grit=1550)
                    if j%2==0:
                        a.tap(b,.22,123,.61,.083,-63)
                        a.tap(b,.22,330,.14,.083,grit=190)
                    else:
                        a.clonk(b+.14,415,.11)
                for j in (2,4):
                    a.tap(t+j/3,.24,1300,.13,.071,grit=930)
            else:
                pattern=([2,3,4,3,2,1],[4,2,1,3,2,1],[1,2,5,4,2,3],[3,2,4,2,1,2])[bar%4]
                for j,k in enumerate(pattern):
                    b=t+j/3
                    f=pitch(root+24+chord[k])
                    for h in (1,3,5):
                        a.tap(b,.245,f*h,.34/h,.132,-14*h,attack=.014)
                    a.clonk(b+.16,pitch(root+12+chord[(k+2)%4]),.25)
                    if not j%2:
                        pluck(a,b,root+(0 if not j else 7),.83)
                        a.tap(b,.18,140,.54,.064,-67)
                    else:
                        a.tap(b,.21,1950,.12,.066,grit=850)
                if bar%4==3:
                    a.chime(t+1.83,86,.19,.21)
        a.save(part,.37 if part=='ceremony' else .12)

    for won in (True,False):
        a=Sound(8,True)
        for j,root in enumerate([38,43,33,38] if won else [38,34,31,33]):
            t=j*2
            third=4 if won or root in (33,34) else 3
            organ(a,t,root,.49,2.3)
            for offset in (0,third,7):
                organ(a,t+.04,root+12+offset,.27,2.28)
            for n,m in enumerate((12,12+third,19) if won else (19,12+third,12)):
                b=t+n*2/3
                if won:
                    a.chime(b,root+m+12,.54,.32)
                    pluck(a,b+.26,root+m,.59)
                else:
                    a.clonk(b,pitch(root+m),.42)
                    for h in range(1,6):
                        a.tap(b,.55,h*pitch(root+m),.31/h,.22,-42*h,attack=.045)
        a.save('overtime' if not won else 'payday',.29)

    # Low wind, whisper of leaves and a separate loop of interior fire and drafts.
    a=Sound(16,True)
    for j in range(8):
        a.tap(j*2,6,rng.uniform(175,345),.27,2.1,attack=1.1,grit=145)
        a.tap(j*2+.57,5,rng.uniform(710,1040),.072,2.22,attack=1.3,grit=420)
        a.tap(j*2+.27,4,1700,.049,2.14,attack=1,grit=620)
        if not j%3:
            a.tap(j*2+.15,4,394,.087,1.2,49,attack=.68)
    a.save('yardAir')
    a=Sound(12,True)
    for j in range(6):
        a.tap(j*2,5,235,.33,2.5,attack=1.24,grit=146)
        a.tap(j*2,5,2000,.045,1.6,attack=.6,grit=920)
    for j in range(45):
        a.tap(rng.uniform(0,12),.094,rng.uniform(760,3300),.15,.015,grit=680)
    a.save('hearth',.12)

    for surface in ('Wood','Stone','Mud'):
        for variant in range(8):
            a=Sound(.47)
            for t,g in [(0,1),(rng.uniform(.084,.14),.59)]:
                # Heel and toe occupy different frequencies and timings.
                a.tap(t,.22,rng.uniform(75,103),.74*g,.059,-29,attack=.006)
                a.tap(t,.26,230,.4*g,.054,grit=103)
                if surface=='Wood':
                    a.clonk(t,rng.uniform(133,187),.46*g)
                    a.tap(t,.27,rng.uniform(318,389),.27*g,.066,-17)
                    a.tap(t+.025,.18,655,.08*g,.063,grit=460)
                elif surface=='Stone':
                    a.tap(t,.13,1765,.45*g,.023,grit=1430)
                    a.clonk(t,rng.uniform(310,425),.17*g)
                    for d in rng.uniform(.025,.093,10):
                        a.tap(t+d,.065,rng.uniform(1600,3000),.072*g,.017,grit=610)
                else:
                    a.tap(t,.27,710,.24*g,.09,attack=.018,grit=490)
                    for d in rng.uniform(.021,.137,12):
                        f=rng.uniform(235,770)
                        a.tap(t+d,.074,f,.15*g,.027,f*rng.uniform(.22,.98),attack=.005)
            a.save('step'+surface+str(variant),.1 if surface=='Stone' else .035)
    for j in range(4):
        a=Sound(.41)
        for t in (0,.041,.114):
            a.clonk(t,rng.uniform(375,717),rng.uniform(.47,.98))
        a.save('boneStep'+str(j),.075)
        a=Sound(.78)
        for t in rng.uniform(.01,.49,14):
            a.clonk(t,rng.uniform(284,901),rng.uniform(.24,.85))
        a.tap(.019,.37,117,.29,.16,-31)
        a.save('rattle'+str(j),.22)

    for j in range(3):
        a=Sound(1.09)
        for k,f in enumerate((428,368,496,322)):
            syllable(a,.04+k*.197,.119+k*.018,f+21*j,f*.67,.62,[(880,220),(1860,310)],.067)
        a.save('laugh'+str(j),.24)
        a=Sound(1.16)
        for t in (0,.11,.28):
            f=rng.uniform(130,273)
            syllable(a,t,rng.uniform(.49,.72),f,f*1.38,.52,[(710,176),(1350,249)])
            a.tap(t,.55,1811,.074,.16,attack=.044,grit=1140)
        a.save('guest'+str(j),.31)
        a=Sound(1.89)
        for t in rng.uniform(.02,.69,7):
            f=rng.uniform(250,502)
            syllable(a,t,rng.uniform(.54,.93),f,f*rng.uniform(.5,1.2),.49,[(840,243),(1720,185)],.056)
        a.save('panic'+str(j),.31)
        a=Sound(1.72)
        for t in (0,.54,.97):
            f=rng.uniform(360,490)
            syllable(a,t,.36,f,f*.69,.47,[(1180,422),(2300,751)],.17)
            a.tap(t,.44,1650,.082,.167,attack=.053,grit=718)
        a.save('crow'+str(j),.21)
        a=Sound(1.33)
        for i in range(26):
            tick=i*.022+i*i*.00047
            f=(310+28*j)+62*np.sin(i*.31)
            a.tap(tick,.13,f,rng.uniform(.12,.38),.036,33)
            a.tap(tick,.11,f*2.54,.09,.035,57)
            a.tap(tick,.043,443,.07,.023,grit=197)
        a.save('creak'+str(j),.14)
        a.clonk(.941,108,.71)
        a.clonk(.986,176,.35)
        a.save('door'+str(j),.16)

    a=Sound(.61)
    a.tap(0,.44,820,.24,.138,attack=.081,grit=737)
    for j in range(6):
        a.tap(.1+j*.014,.26,1230+j*145,.048,.081,-540,attack=.02)
    a.clonk(.295,330,.099)
    a.save('net')
    a=Sound(.68)
    a.tap(.02,.43,1450,.18,.12,attack=.047,grit=840)
    for j in range(8):
        a.tap(rng.uniform(.05,.31),.062,2740,.21,.013,grit=960)
    a.chime(.06,91,.148,.124)
    a.save('candle',.09)
    a=Sound(1.25)
    for t,m in [(0,51),(.14,49),(.28,43)]:
        for h in range(1,8):
            a.tap(t,.75,h*pitch(m),1/h,.21,-19*h,attack=.012)
        a.tap(t,.23,675,.096,.12,grit=520)
    a.save('mistake',.26)
    a=Sound(.62)
    a.clonk(.012,982,.61)
    a.clonk(.08,1225,.46)
    a.clonk(.23,336,.91)
    a.tap(.245,.18,2370,.17,.057,grit=1340)
    a.save('lock',.12)
    a=Sound(1.54)
    for t in (.02,.21,.72):
        a.clonk(t,108,.89)
        a.tap(t,.48,67,.54,.129,-13)
    a.save('knock',.24)
    a=Sound(2.87)
    for f in (221,367,815,1580):
        a.tap(.03,2.58,f,.26,.95,attack=.56,grit=.42*f)
    a.tap(.08,2.36,367,.42,1.64,-142,attack=.62)
    a.save('wind',.18)
    a=Sound(3.6)
    for t,m in [(0,38),(0,57),(.26,65),(.49,69),(1.35,64),(1.35,61),(1.95,62)]:
        organ(a,t,m,.73,1.29)
    a.save('organ',.47)
    a=Sound(1.72)
    for t,n,f in [(0,.19,120),(.22,.32,157),(.59,.19,122),(.78,.19,102),(1.1,.39,117)]:
        syllable(a,t,n,f,f*.82,.6,[(510,135),(890,142)])
    a.save('speech',.25)

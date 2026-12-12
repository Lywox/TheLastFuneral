"""Riverhill cycles. Rotations in degrees around local x, y and z."""
from math import pi, cos, sin
clips=dict(idle=3.45, walk=.86, run=.52, jump=.76, crouch=1.86, carry=.93,
           net=.61, dig=.59, book=2.65, water=.71, bell=.94, wave=1.3, dance=.93,
           stun=1.06, captured=1.49, sit=3.1, panic=.46, victory=1.42, hide=1.33, escape=.55,
           point=2, pickup=.96, drop=.65, slip=.72, seal=.65, whisper=2.2, laugh=1.16,
           alert=1.85, kneel=1.6, sprint=.44, lower=1.8, shiver=.32)
def sample(name,f):
    t=2*pi*f; swing=sin(t);cross=cos(t);kick=sin(t*2)
    step=name in ('walk','run','sprint','panic','escape')
    dash=name in ('run','sprint','panic','escape')
    upper=3+1.6*cross
    tilt=0
    yaw=5*swing
    nod=2*cross
    jaw=1+2*swing
    if step:
        tilt=8*swing
        nod=7*kick
        yaw=11*cross
    if dash:upper=19+6*cross
    if name in ('crouch','hide','kneel'):upper=31
    if name in ('dig','lower','seal','pickup','drop'):upper=26-19*cross
    if name=='dance':tilt=14*swing;yaw=21*cross;upper=-8+6*kick;jaw=9+8*swing
    if name in ('panic','escape','laugh','victory'):jaw=14+10*kick
    if name=='laugh':nod=-28+6*swing;upper=-12+7*kick
    if name in ('stun','captured'):nod=34;tilt=13*cross;upper=16
    if name=='book':nod=20+2*swing
    if name in ('sit','alert','whisper'):yaw=(11 if name=='sit' else 31)*swing
    if name=='whisper':nod=7+5*kick
    if name=='shiver':tilt=5*swing
    offsets=dict(Pelvis=(0,0,0),Spine=(upper,0,tilt),Head=(nod,yaw,0),Jaw=(jaw,0,0))
    for s,label in ((-1,'L'),(1,'R')):
        front=s*swing
        hip=knee=ankle=0
        arm=-3-2*cross;fore=-12;side=0
        if step:
            hip=-front*(36 if dash else 24)
            arm=front*(62 if dash else 43);side=12+8*kick
            fore=-39+22*cross if dash else -18+12*cross
            knee=max(0,s*cross)*(58 if dash else 32)
            ankle=-.65*(knee+hip)
        if name=='jump':hip=-26+18*s;knee=47;arm=-58;side=15
        if name in ('carry','lower'):arm=-40;fore=-48;side=-10
        if name=='sit' or name=='whisper':
            hip=-86;knee=91;ankle=-5;arm=-19;fore=-59
        if name=='whisper' and s>0:fore=-115;side=17
        if name in ('crouch','hide','kneel'):hip=-64;knee=103;ankle=-39;fore=-50
        if name in ('dig','seal','pickup','drop'):arm=-46-34*cross;fore=-45-24*swing
        if name in ('book','laugh'):arm=-13;fore=-94+4*swing;side=-9
        if name=='dance':
            hip=-31-44*front;knee=39+34*front;ankle=-13;arm=-45+63*front
            fore=-64-46*front;side=72+61*s*cross
        if name=='stun':arm=8;fore=5;side=3
        if name=='captured':arm=-71;fore=-42;side=-15;hip=-48;knee=43+10*front
        if name in ('panic','victory','escape'):arm=-94+18*front;side=84+23*s*cross;fore=-31
        if name=='slip':arm=-11;side=68+23*front;hip=63*s
        if name=='alert':arm=-19;fore=-71;side=19+6*swing
        if s>0:
            if name=='net':arm=-75+68*cross;fore=-26-21*swing
            if name=='water':arm=-81+53*cross;fore=-33+34*swing
            if name=='bell':arm=-96+41*cross;fore=-43+25*swing
            if name=='point':arm=-72;fore=-14
            if name=='wave':arm=-27;side=89+23*swing;fore=-92
        offsets["Arm"+label]=(arm,0,side*s)
        offsets["Forearm"+label]=(fore,0,0)
        offsets["Hand"+label]=(0,0,0)
        offsets["Thigh"+label]=(hip,0,0)
        offsets["Shin"+label]=(knee,0,0)
        offsets["Foot"+label]=(ankle,0,0)
    return offsets

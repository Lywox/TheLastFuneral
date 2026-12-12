"""Render the midnight register. Only NumPy and the CC0 excerpts in Takes.npz are needed."""
from pathlib import Path
import hashlib
import wave

import numpy as np

from riverhill import arrange

HERE=Path(__file__).resolve().parent
DEST=HERE.parents[1]/'Assets/_TheLastFuneral/Media/Resources/Night'
HZ=24000
rng=np.random.default_rng(1890)
levels=["| Cue | s | Peak dBFS | RMS dBFS |", "|---|---:|---:|---:|"]
with np.load(HERE/'Takes.npz',allow_pickle=False) as source:
    takes={k:v.astype(float)/32768 for k,v in source.items()}

def shape(x,attack=.002,release=.028):
    for ramp,seconds in ((x,attack),(x[::-1],release)):
        n=min(len(ramp)//2,max(2,round(seconds*HZ)))
        ramp[:n]*=np.sin(np.linspace(0,np.pi*.5,n))**2
    return x

def norm(x):
    return x/max(np.max(abs(x)),1e-7)

def piece(k, at=0, span=None, speed=1., attack=.001, release=.035):
    x=takes[k][round(at*HZ):]
    if span is not None:x=x[:round(span*HZ)]
    out=np.interp(np.arange(0,len(x)-1,speed),np.arange(len(x)),x)
    return norm(shape(out,attack,release))

def air(x,cut):
    # Smooth offline low pass, padding avoids circular convolution at transients.
    n=len(x)+4096
    spectrum=np.fft.rfft(x,n)
    filt=1/np.sqrt(1+(np.fft.rfftfreq(n,1/HZ)/cut)**6)
    return np.fft.irfft(spectrum*filt,n)[:len(x)]

def room(x,amount,loop=False):
    if not amount:return x
    # Short reflection cluster then a dark diffuse tail. All music tails wrap.
    ir=np.zeros(round(1.35*HZ))
    ir[np.array([389,674,953,1357,2134,3107])]=[.48,-.28,.17,.24,-.12,.135]
    ir[2050:]+=rng.normal(0,.022,len(ir)-2050)*np.exp(-np.arange(len(ir)-2050)/(HZ*.27))
    n=len(x)+len(ir)
    y=np.fft.irfft(np.fft.rfft(x,n)*np.fft.rfft(ir,n),n)
    if loop:y[:len(ir)]+=y[len(x):]
    return x+amount*air(y[:len(x)],3100)

def write(path,x):
    with wave.open(str(path),'wb') as w:
        w.setparams((1,2,HZ,0,'NONE','uncompressed'))
        w.writeframes(np.rint(32767*x).astype('<i2').tobytes())

def master(key,x,cut=6100,wet=.14,peak=.47,loop=False):
    x=room(x,wet,loop)
    if loop:
        # Keep the filter periodic with overlap at the seam.
        x=air(np.pad(x,4096,mode='wrap'),cut)[4096:-4096]
    else:x=shape(air(x,cut),.0008,.031)
    x=norm(x)
    factor=np.clip(.18/x.std(),.68,3.2)
    x=norm(np.tanh(factor*x))
    x*=min(peak,.068/x.std()) if loop else peak
    assert np.isfinite(x).all() and abs(x[-1]-x[0])<.025 and np.std(x)>.006, key
    p=DEST/(key+'.wav')
    write(p,x)
    meta=Path(str(p)+'.meta')
    if not meta.exists():
        guid=hashlib.md5(p.relative_to(HERE.parents[1]).as_posix().encode()).hexdigest()
        meta.write_text(f'fileFormatVersion: 2\nguid: {guid}\n')
    levels.append(f'| {key} | {len(x)/HZ:.2f} | {20*np.log10(max(abs(x))):.1f} | {20*np.log10(np.std(x)):.1f} |')

def cue(name,sec,cut,*takes,wet=.14,peak=.47):
    x=np.zeros(round(sec*HZ))
    for t,g,k,*params in takes:
        y=piece(k,*params)
        # Protect foley with high transient-to-body ratio.
        y*=g*min(.2/y.std(),1.55)
        start=round(t*HZ)
        end=min(len(x),start+len(y))
        x[start:end]+=y[:end-start]
    master(name,x,cut,wet,peak)

# Ledger surface. Use dry, short, resonant taps, no oscillator tones on UI.
cue('hover',.12,3450,(0,.64,'clock',.263,.08,.73),(.003,.25,'BookFlip8',.16,.054,1.15),wet=.04,peak=.19)
cue('click',.19,3260,(0,.79,'typewriter',.003,None,.84),(.015,.55,'wood02',.02,.14,.91),peak=.35)
cue('select',.24,3620,(0,.85,'lightclunk2',.095,.17,1.14),(.016,.68,'wood01',.006,.15,1.03),peak=.38)
cue('accept',.4,3800,(0,.82,'typewriter',.004,None,.96),(.037,.34,'Close08',.002,.29,1.42),
    (.042,.62,'lightclunk1',.211,.15,1.14),peak=.4)
cue('back',.31,2450,(0,.78,'BookFlip11',.082,.26,1.1),(.032,.8,'wood03',.016,.2,.74),peak=.34)
cue('paper',.68,6100,(0,1,'BookFlip11',.058,.75,1.31),(.064,.18,'paper_rustling',.21,.42,.96),peak=.37)
cue('ready',.58,4390,(0,.8,'lightclunk1',.086,.182,.9),(.039,.63,'Close03',0,.45,1.38),
    (.098,.52,'typewriter',.001,None,.84),peak=.45)
cue('cancel',.37,2900,(0,.89,'Open07',.3,.31,1.25),
    (.043,.66,'wood01',.006,.184,.88),peak=.38)
cue('depart',1.78,3800,(0,.77,'mechanical1',.095,.46,.96),(.21,.43,'cloth',.16,.86,.78),
    (.39,1,'Close09',0,.87,.76),(.51,.39,'p16',.001,1.65,2**(-3/12),.008,.55),wet=.4)
for i in range(8):
    t=[.127,.58,1.07,1.59,2.1,2.66,3.13,.12][i]
    cue('stepWood'+str(i),.51,3900,(0,.74,'floor',t,.35,.96+.018*i),(.008,.64,'wood0'+str(i%3+1),.003,None,.85+.031*i),peak=.41)
    cue('stepStone'+str(i),.56,5500,(0,.91,'concrete'+str(i%6+1),0,.5,.87+.018*i),
        (.018,.47,'hard'+str(i%4+1),.09,.36,1.04-.017*i),peak=.42)
    cue('stepMud'+str(i),.52,4310,(0,.87,'grass'+str(i%4+1),.012,.45,.92+.028*i),
        (.023,.64,'mud02',0,None,.76+.048*i),(.06,.19,'water',.23+.04*i,.194,.93),peak=.41)
for i in range(4):
    cue('boneStep'+str(i),.35,5260,(0,.81,'lightclunk2',.076,.19,.95+.14*i),(.024,.81,'wood01',0,.19,1.17+.09*i),peak=.38)
    cue('rattle'+str(i),.88,3980,(0,.9,'rattle1',.016,.58,.8+.13*i),
        (.04,.56,'lightclunk1',.081,.29,.8+.11*i),(.29,.46,'wood02',.026,.22,.71+.1*i))
for i in range(3):
    cue('laugh'+str(i),1.43,2850,(0,1,'laugh',[.023,2.08,.13][i],1.18,[1.08,1.12,.94][i]),wet=.4,peak=.39)
    cue('guest'+str(i),1.34,2840,(0,1,'breath',[.01,.68,1.38][i],.76,.83+.13*i),
        (.12,.43,'cloth',.15,.8,.92),wet=.29,peak=.36)
    cue('panic'+str(i),1.78,3310,*[(.15*j,1/(1+j*.23),'breath',.69*((j+i)%3),1,.8+.13*j) for j in range(4)],wet=.39)
    cue('crow'+str(i),1.81,3740,(0,.9,'crow_0',0,None,.85+.09*i),(.71+.13*i,.69,'crow_0',0,None,.93+.05*i),wet=.4,peak=.31)
    cue('creak'+str(i),1.6,2760,(0,1,['Open03','Open04','Open07'][i],.007,.81,.64+.07*i),wet=.28)
    cue('door'+str(i),1.71,3720,(0,1,['Open03','Open04','Open07'][i],.002,.85,.88),
        (.79,.98,['Close03','Close08','Close09'][i],0,.65,.84),wet=.32)
cue('water',1.6,6450,(0,1,'water',.03,1.45,1.01))
cue('pickup',.61,3320,(0,.8,'cloth',.21,.64,1.34),(.021,.73,'wood02'),(.069,.4,'mechanical1',.22,.33,.76))
cue('drop',1.32,3370,(0,.94,'Close03',0,.78,.67),(.056,.54,'Close09',0,.5,.72),(.09,.39,'rattle1',.013,.52,.82),wet=.27)
cue('seal',.78,3640,(0,.83,'Close09',0,.52,.97),(.13,1,'mechanical1',.225,.53,1.12))
cue('lock',.62,4580,(0,.76,'mechanical2',.042,.49,1.07),(.074,.6,'clank1',.013,.36,1.19))
cue('dig',.92,3950,(0,.82,'gravel',0,.72,.87),(.05,.37,'clank1',.07,.45,.54),(.072,.87,'grass2',0,.44,.74))
cue('bury',1.4,3310,(0,.82,'gravel',0,.7,.65),(.12,.95,'leaves01',0,.42,.74),(.51,.76,'grass2',0,.44,.65),(.77,.36,'Close08'))
cue('net',.71,4800,(0,.63,'cloth',.24,.7,1.32),(.056,.95,'paper_rustling',.69,.46,1.25),(.34,.18,'wood03'))
cue('candle',.55,6100,(0,.37,'typewriter',.005,.085,1.33),(.019,.87,'leaves01',.007,.26,1.06),(.03,.56,'breath',.01,.41,1.1))
cue('knock',1.72,1850,*[(t,g,'Close08',0,.43,s) for t,g,s in [(0,1,.72),(.215,.61,.68),(.8,.96,.66)]],wet=.45)
cue('wind',2.89,3680,(0,.84,'garden',3.21,1.85,.65,.45,.58),(.2,.43,'cloth',.08,.84,.37,.31,.51),wet=.45,peak=.29)
cue('speech',1.55,1800,(0,.63,'BookFlip8',.05,.53,1.08),(.11,.82,'breath',1.42,1.1,.82),(.2,.3,'cloth',.18,.8,.72),wet=.34)
cue('escape',1.26,3950,(0,.92,'Open07',0,.83,1.1),(.08,.77,'rattle1'),(.19,.41,'laugh',0,.94,1.17),wet=.29)
cue('catch',.84,4850,(0,.67,'cloth',.18,.65,1.38),(.051,.93,'wood01'),(.123,.58,'rattle1',.042,.39,1.17))
arrange(takes,master,piece,HZ)
(HERE/'Levels.md').write_text('# Mixed mono PCM at 24 kHz\n\n'+'\n'.join(levels)+'\n')
print(len(levels)-2,'rendered')

# A standalone audition, with a master gain lift for listening outside Unity.
def read(key):
    with wave.open(str(DEST/(key+'.wav')),'rb') as w:
        return np.frombuffer(w.readframes(w.getnframes()),'<i2')/32768.

t=np.arange(18*HZ)/HZ
mix=.21*read('foyer')[:len(t)]+.082*np.resize(read('hearth'),len(t))
mix*=1-.62*np.clip((t-8.01)*5,0,1)*np.clip((9.97-t)*2,0,1)
for at,key,gain in [
        (.55,'hover',.22),(.88,'accept',.35),(1.71,'paper',.31),(2.58,'select',.31),
        (3.26,'back',.31),(3.98,'ready',.35),(5.29,'cancel',.31),(6.81,'ready',.35),
        (8.01,'depart',.46),(10.15,'stepWood1',.28),(10.59,'stepWood2',.28),
        (11.08,'door1',.46),(12.83,'stepStone0',.28),(13.28,'stepStone1',.28),
        (13.88,'stepMud3',.28),(14.42,'stepMud4',.28),(15.11,'seal',.46)]:
    y=read(key)
    n=round(at*HZ)
    mix[n:n+len(y)]+=gain*y
write(HERE/'Preview.wav',.76*norm(shape(mix,.04,1.5)))


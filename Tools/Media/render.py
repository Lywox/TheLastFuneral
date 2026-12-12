"""Original score and Foley. Run with Python 3 and NumPy. All times in seconds."""
from pathlib import Path
from hashlib import md5
import wave
import numpy as np

base = Path(__file__).resolve().parents[2]
media = base / "Assets/_TheLastFuneral/Media"
out = media / "Resources/Night"
out.mkdir(parents=True, exist_ok=True)
rng = np.random.default_rng(1890)
hz = 24000
tau = 2 * np.pi
levels = ["| Cue | s | Peak dBFS | RMS dBFS |", "|---|---:|---:|---:|"]
def pitch(m):
    return 440 * 2**((m-69)/12)

class Sound:
    def __init__(self, sec, loop=False):
        self.x = np.zeros(round(hz*sec))
        self.loop = loop

    def tap(self, start, duration, freq, volume, fall, bend=0, attack=.002, grit=0):
        n = round(duration*hz)
        t = np.arange(n)/hz
        env = volume * (1-np.exp(-t/attack)) * np.exp(-t/fall)
        env *= np.minimum(1, (duration-t)/min(.08,duration*.2))
        if grit:
            # Smooth band of noise around the chosen centre frequency.
            axis = np.fft.rfftfreq(n, 1/hz)
            band = np.exp(-.5*((axis-freq)/grit)**2)
            band *= np.minimum(1, axis/90)
            wavelet = np.fft.irfft(band * np.exp(1j*rng.uniform(0,tau,len(axis))), n=n)
            wavelet /= np.std(wavelet)
        else:
            wavelet = np.sin(tau*(freq*t + bend*t*t/(2*duration)))
        first = round(start*hz)
        ids = first+np.arange(n)
        if self.loop:
            self.x[ids%len(self.x)] += wavelet*env
        else:
            used = ids < len(self.x)
            self.x[ids[used]] += (wavelet*env)[used]

    def clonk(self, s, f, gain=1):
        for ratio, a, d in [(1,1,.055),(2.24,.63,.026),(3.57,.4,.023),(5.48,.28,.016)]:
            self.tap(s,.25,f*ratio,gain*a,d,attack=.0004)
        self.tap(s,.05,2600,gain*.34,.008,grit=2000)

    def chime(self, s, m, gain=1, decay=.45):
        f = pitch(m)
        for ratio, a, d in [(1,.82,1), (1.003,.31,1.1),(2,.55,.69),(2.41,.32,.43),
                            (3.02,.26,.39),(4.07,.25,.26),(5.5,.22,.19),(6.74,.13,.1)]:
            self.tap(s,decay*5,ratio*f,gain*a,decay*d,attack=.007)

    def save(self, key, room=0):
        x = self.x.copy()
        if room:
            for lag in [.063,.096,.123,.193,.216,.262,.313,.474,.51,.635]:
                offset = round(hz * lag)
                x[offset:] += self.x[:-offset]*room*np.exp(-lag*4)
                if self.loop:
                    x[:offset] += self.x[-offset:]*room*np.exp(-lag*4)
        if not self.loop:
            x[-1000:] *= np.linspace(1,0,1000)
        x = np.tanh(1.55*x/np.max(np.abs(x)))
        x *= .5/np.max(np.abs(x))
        if self.loop:
            x *= .075/np.std(x)
            if key in ('yardAir','hearth'):
                # Put the joint of the wind loops on a quiet low-slope sample.
                pivot=np.argmin(np.abs(x[:hz])+np.abs(np.roll(x,1)[:hz]))
                x=np.roll(x,-pivot)
        assert np.isfinite(x).all() and np.max(abs(x)) < .95
        with wave.open(str(out/(key+'.wav')), 'wb') as w:
            w.setparams((1,2,hz,0,'NONE','not compressed'))
            w.writeframes(np.rint(x*32767).astype('<i2').tobytes())
        peak = 20*np.log10(np.max(abs(x)))
        rms = 20*np.log10(np.std(x))
        assert rms > -37 and abs(x[-1]-x[0]) < .01
        levels.append(f'| {key} | {len(x)/hz:.2f} | {peak:.1f} | {rms:.1f} |')
        print(levels[-1])

# The graveyard waltz. Wrap every live tail into bar one, including room reflections.
a = Sound(32,True)
for i in range(16):
    t = i*2
    root = [38,38,34,33,38,41,36,33,38,41,43,36,34,31,33,33][i]
    f = pitch(root)
    for j in range(3):
        a.tap(t+j*.01,4,f*(j+1),.62/(j+1),1.05,attack=.1)
    for h in (1,1.004,1.5):
        a.tap(t,4,f*2*h,.16,1.1,attack=.43)
    a.tap(t,5.2,420,.09,2.2,attack=1,grit=250)
    a.tap(t+.1,4.3,2200,.025,1.6,attack=.8,grit=970)
    if i%4 != 3:
        a.clonk(t+2/3, f*3, .25)
        a.clonk(t+4/3, f*4, .18)
    if i in (0,6,10,13):
        for j in range(6):
            a.tap(t+.14*j,.12,3520,.029,.07,140)
for beat,note in [(0,74),(2,69),(3,65),(6,65),(7.5,62),(9,64),(12,69),
                  (14,74),(15,77),(17,76),(18,72),(20,67),(21,64),
                  (27,69),(28.5,72),(30,74),(31,70),(32,69),(33,67),
                  (36,65),(38,62),(39,58),(42,61),(43,64),(44,69)]:
    a.chime(beat*2/3,note,.34,.52)
a.save('waltz',.38)

a=Sound(5)
a.chime(0,50,1,1.4)
a.chime(.037,38,.54,1.12)
a.clonk(.002,265,.41)
a.save('bell',.34)

a=Sound(.91)
a.tap(0,.61,2600,.28,.19,attack=.035,grit=1950)
for s in rng.uniform(.04,.64,45):
    f=rng.uniform(550,2700)
    a.tap(s,.095,f,.28,.018,f*.95)
a.save('water',.14)

for name,notes in [('escape',[60,65,69,77]),('catch',[77,69,57])]:
    a=Sound(.82)
    for j,m in enumerate(notes):
        a.clonk(j*.102,pitch(m))
        a.clonk(j*.102+.04,pitch(m+4),.39)
    a.tap(.13,.44,345 if name=='escape' else 850,.48,.19,595 if name=='escape' else -770,attack=.036)
    a.save(name,.16)

for name,freqs in [('dig',[190,118]),('drop',[105,180,125]),('seal',[360,510,220]),('pickup',[185,298]),
                   ('bury',[142,107,90,85]),('click',[712])]:
    a=Sound(.17 if name=='click' else len(freqs)*.125+.35)
    for j,f in enumerate(freqs):
        a.clonk(.125*j,f)
    if name in ('bury','dig'):
        a.tap(.02,.56,950,.39,.24,attack=.08,grit=810)
        for s in rng.uniform(.085,.46,55):
            a.clonk(s,rng.uniform(175,750),rng.uniform(.02,.09))
    if name=='seal':
        a.chime(.112,89,.24,.18)
    if name=='pickup':
        a.tap(.04,.12,238,.3,.094,174)
    a.save(name,.09)

for name,notes in [('bless',[62,69,74,77,81]),('start',[50,57,62]),
                   ('win',[62,65,69,74,78,81]), ('lose',[58,57,53,49,38])]:
    a=Sound(2.8 if name in ('win','lose') else 1.65)
    tempo = {'bless':.094,'start':.14,'win':.163,'lose':.232}[name]
    for j,m in enumerate(notes):
        s=j*tempo
        if name=='lose':
            for h in range(1,9):
                a.tap(s,.78,h*pitch(m),1/h,.23,-30*h,attack=.03)
            a.clonk(s, pitch(m),.37)
        else:
            a.chime(s,m,.85,.41)
            if name=='win':
                a.chime(s+.02,m-12,.66,.53)
    a.save(name,.29)

# Keep the old cues byte-stable by adding all new sounds after the original render.
from riverhill import produce
produce(Sound,pitch,hz,rng)

# Stable GUIDs for generated files, including parent folders. Unity fills in import defaults.
for p in [media,media/'Resources',out,media/'NightAudio.cs',*out.glob('*.wav')]:
    meta = Path(str(p)+'.meta')
    if not meta.exists():
        guid = md5(p.relative_to(base).as_posix().encode()).hexdigest()
        meta.write_text('fileFormatVersion: 2\nguid: '+guid+'\n'+('folderAsset: yes\n' if p.is_dir() else ''))
(base/'Tools/Media/Levels.md').write_text('# Original mono PCM at 24 kHz\n\n'+'\n'.join(levels)+'\n')

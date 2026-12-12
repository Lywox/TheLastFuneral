"""Edit screenshots recorded by the QA host. Run from the repository root."""
import subprocess, sys, os
from pathlib import Path

root = Path.cwd()
frames = root/"EvidenceLocal/Frames"
music = root/"Assets/_TheLastFuneral/Media/Resources/Night"
out = root/"Docs/Riverhill.mp4"
# Endpoints are inclusive, in capture order.
cuts = [tuple(map(int, s.split("-"))) for s in sys.argv[1:]]
assert len(cuts)==8
lengths = [4,5,5,5,5,5,5,5]
work = root/"EvidenceLocal"
def run(*args):
    subprocess.run(["ffmpeg","-loglevel","error","-y",*map(str,args)],cwd=work,check=True)
def caption(text, y, size):
    return f"drawtext=fontfile=georgiab.ttf:text='{text}':fontsize={size}:fontcolor=0xFFE5B1:x=(w-tw)/2:y={y}:shadowx=2:shadowy=3:shadowcolor=black"
import shutil
shutil.copy(Path(os.environ["WINDIR"])/"Fonts/georgiab.ttf",work/"georgiab.ttf")
for j,((a,b),length) in enumerate(zip(cuts,lengths)):
    filters=["scale=1280:720","setsar=1"]
    if j==7:
        filters.extend(["drawbox=color=0x061225@0.73:t=fill","drawbox=x=0:y=634:w=iw:h=86:color=0x061225:t=fill",caption("Four employees. Three coffins. Zero peace.",489,32),caption("2–4 PLAYER CO-OP",553,25)])
    filters.extend(["fade=in:d=0.17",f"fade=out:st={length-.21}:d=.2".replace("d=.2","d=0.2"),"fps=30","format=yuv420p"])
    source=["-framerate",f"{b-a+1}/{length}","-start_number",a,"-i",frames/"%05d.jpg"]
    effect=["-vf",",".join(filters)]
    if j==7:
        source+=["-i",root/"Assets/_TheLastFuneral/Core/Resources/RiverhillTitle.png"]
        effect=["-filter_complex","[0:v]"+",".join(filters[:-4])+"[base];[1:v]scale=698:-1[logo];[base][logo]overlay=x=(W-w)/2:y=152,"+",".join(filters[-4:])]
    run(*source,"-t",length,*effect,"-c:v","libx264","-threads",3,"-preset","veryfast","-crf",19,f"clip{j}.mp4")
(work/"clips.txt").write_text("".join(f"file clip{j}.mp4\n" for j in range(8)))
audio=["-stream_loop","-1","-i",music/"waltz.wav"]
mix=["[1:a]volume=0.38,atrim=duration=39[bed]"]
sources="[bed]"
for k,(sound,t) in enumerate([("paper",.2),("ready",1.6),("laugh1",1.2),("depart",7),("bell",9),("escape",10),("catch",12),("seal",17),("pickup",19),("stepStone2",20.1),("stepStone1",20.57),("stepWood0",22.29),("water",25),("bless",27),("dig",30),("bury",33),("win",34)],2):
    audio+=["-i",music/(sound+".wav")]
    mix.append(f"[{k}:a]adelay={int(t*1000)}:all=1[a{k}]")
    sources+=f"[a{k}]"
mix.append(sources+f"amix=inputs={k}:normalize=0,alimiter=limit=0.85,loudnorm=I=-17:TP=-1.8:LRA=9,aresample=48000,afade=out:st=37:d=2[sound]")
run("-f","concat","-safe",0,"-i","clips.txt",*audio,"-filter_complex",";".join(mix),"-map","0:v","-map","[sound]","-c:v","copy","-c:a","aac","-movflags","+faststart","-t",39,out)

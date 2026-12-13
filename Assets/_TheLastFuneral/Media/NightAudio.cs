using System.Collections.Generic;
using UnityEngine;

/// <summary>Local score, ambience and pooled sound emitters. No network or game state.</summary>
public static class NightAudio
{
    static readonly string[] Beds = { "waltz", "suspense", "chase", "chaos", "ceremony", "payday", "overtime", "yardAir", "hearth", "foyer" };
    const int Yard=7, Hearth=8, Foyer=9;
    static readonly AudioSource[] loops = new AudioSource[Beds.Length];
    static readonly float[] blends = new float[Beds.Length];
    static readonly AudioSource[] voices = new AudioSource[16];
    static readonly float[] voiceGains = new float[voices.Length];
    static readonly Dictionary<string, AudioClip> clips = new();
    static readonly Dictionary<string, float> lastPlayed = new();
    static readonly Dictionary<string, AudioClip[]> variants = new();
    static readonly Dictionary<string, int> previous = new();
    static readonly System.Random random = new System.Random(442);
    static GameObject bus;
    static bool muted;
    static float master=1, music=1, effects=1;
    static int voiceIndex;
    static float crowAt, duckUntil, hoverAfter;

    static AudioSource motor;
    static AudioClip idle;
    public static void Engine(bool running,float speed){
        if(!bus || Application.isBatchMode)return;
        if(!running){if(motor && motor.isPlaying)motor.Stop();return;}
        if(!motor){
            motor=NewSource("Coach engine");
            // A one-second seamless four-stroke idle with faint drivetrain overtones.
            const int rate=24000;
            var pcm=new float[rate];
            for(int i=0;i<rate;i++){
                float t=2*Mathf.PI*i/rate;
                float phase=39*t+.13f*Mathf.Sin(7*t)+.08f*Mathf.Sin(13*t);
                float pulse=.64f+.17f*Mathf.Sin(19*t)+.1f*Mathf.Sin(11*t);
                pcm[i]=pulse*(.34f*Mathf.Sin(phase)+.35f*Mathf.Sin(2*phase)+.18f*Mathf.Sin(3*phase+.71f)+.056f*Mathf.Sin(6*phase)+.024f*Mathf.Sin(11*phase));
            }
            if(idle)Object.Destroy(idle);
            idle=AudioClip.Create("Hearse idle",rate,1,rate,false);
            idle.SetData(pcm,0);motor.clip=idle;motor.loop=true;motor.volume=0;
        }
        if(!motor.isPlaying)motor.Play();
        float load=Mathf.Clamp01(Mathf.Abs(speed)/9);
        motor.pitch=Mathf.Lerp(motor.pitch,.92f+load*1.13f,1-Mathf.Exp(-7*Time.deltaTime));
        motor.volume=Mathf.MoveTowards(motor.volume,(.15f+.14f*load)*master*effects,Time.deltaTime*1.4f);
    }
    public static void Begin()
    {
        if (bus || Application.isBatchMode) return;
        clips.Clear();
        lastPlayed.Clear();
        variants.Clear();
        previous.Clear();
        foreach (var clip in Resources.LoadAll<AudioClip>("Night"))
            clips[clip.name]=clip;
        foreach (string key in new[]{"stepMud","stepWood","stepStone","rattle","boneStep","guest","panic","laugh","crow","door","creak"})
        {
            var set=new List<AudioClip>();
            for (int i=0;clips.TryGetValue(key+i,out var take);i++) set.Add(take);
            if (set.Count>0) variants.Add(key,set.ToArray());
            else Debug.LogWarning("Missing night sound "+key);
        }
        bus=new GameObject("Riverhill score and effects");
        voiceIndex=0;
        crowAt=Time.unscaledTime+7;
        duckUntil=hoverAfter=0;
        for(int i=0;i<voices.Length;i++)
        {
            var source=NewSource("Voice "+i);
            source.dopplerLevel=0;
            source.rolloffMode=AudioRolloffMode.Linear;
            source.minDistance=2;
            voices[i]=source;
            voiceGains[i]=0;
        }
        // All arrangements use the same 2-second bars and start on one DSP sample.
        double downbeat=AudioSettings.dspTime+.18;
        for(int i=0;i<loops.Length;i++)
        {
            var source=NewSource(Beds[i]);
            loops[i]=source;
            source.loop=true;
            source.priority=80;
            blends[i]=i==Foyer?.21f:i==Hearth?.082f:0;
            source.volume=LoopGain(i);
            if (clips.TryGetValue(Beds[i],out var bed))
            {
                source.clip=bed;
                source.PlayScheduled(downbeat);
            }
            else Debug.LogWarning("Missing Riverhill bed "+Beds[i]);
        }
    }

    static AudioSource NewSource(string label)
    {
        var go=new GameObject(label);
        go.transform.SetParent(bus.transform,false);
        var source=go.AddComponent<AudioSource>();
        source.playOnAwake=false;
        source.mute=muted;
        return source;
    }

    static float LoopGain(int i)=>master*blends[i]*(i is Yard or Hearth?effects:music);

    public static void Levels(float master,float music,float sfx)
    {
        NightAudio.master=Mathf.Clamp01(master);
        NightAudio.music=Mathf.Clamp01(music);
        effects=Mathf.Clamp01(sfx);
        if(!bus)return;
        for(int i=0;i<loops.Length;i++)loops[i].volume=LoopGain(i);
        for(int i=0;i<voices.Length;i++)voices[i].volume=voiceGains[i]*NightAudio.master*effects;
    }

    public static void Mute(bool muted)
    {
        NightAudio.muted=muted;
        if(!bus)return;
        if(motor)motor.mute=muted;
        foreach(var source in loops)source.mute=muted;
        foreach(var source in voices)source.mute=muted;
    }

    /// <summary>Call each frame with the current local mood and listener position.</summary>
    public static void UpdateMix(string mood,Vector3 listener,bool indoors)
    {
        Begin();
        if(!bus)return;
        int active=mood switch
        {
            "suspense"=>1, "chase"=>2, "chaos"=>3, "ceremony"=>4,
            "win"=>5, "lose"=>6, "foyer"=>Foyer, _=>0
        };
        indoors|=active==Foyer;
        float now=Time.unscaledTime;
        float ease=1-Mathf.Exp(-Time.unscaledDeltaTime*(now<duckUntil?7:2.7f));
        for(int i=0;i<loops.Length;i++)
        {
            float target=i==Yard?(indoors?.012f:.11f):i==Hearth?(indoors?.082f:0):
                i==active?(active==Foyer?.21f:active is 2 or 3?.31f:.27f):0;
            if(now<duckUntil && i==active)target*=.38f;
            blends[i]=Mathf.Lerp(blends[i],target,ease);
            if (Mathf.Abs(blends[i]-target)<.0001f)blends[i]=target;
            loops[i].volume=LoopGain(i);
        }
        if (now>=crowAt)
        {
            crowAt=now+random.Next(13,26);
            if(!indoors && active<5)
            {
                float angle=(float)random.NextDouble()*Mathf.PI*2;
                At("crow",listener+new Vector3(Mathf.Cos(angle)*13,6,Mathf.Sin(angle)*13));
            }
        }
    }

    public static void Play(string cue)=>Emit(cue,false,Vector3.zero);
    public static void At(string cue,Vector3 point)=>Emit(cue,true,point);

    public static void Pipe(int note)=>Emit("organ",false,Vector3.zero,note);
    static void Emit(string cue,bool spatial,Vector3 point,int pipe=-1)
    {
        if(muted || master<=0 || effects<=0 || string.IsNullOrEmpty(cue))return;
        Begin();
        if(!bus)return;
        float now=Time.unscaledTime;
        if(cue=="hover" && now<hoverAfter)return;
        if(!spatial && lastPlayed.TryGetValue(cue,out var when) && now-when<.085f)return;
        AudioClip clip;
        if(variants.TryGetValue(cue,out var bank))
        {
            int index=random.Next(bank.Length);
            if(previous.TryGetValue(cue,out var prev) && index==prev) index=(index+1)%bank.Length;
            previous[cue]=index;
            clip=bank[index];
        }
        else if (!clips.TryGetValue(cue,out clip))return;
        bool step=cue is "stepWood" or "stepStone" or "stepMud" or "boneStep";
        bool transient=step || cue=="hover";

        // Reserve a separate range for local UI and result sounds. Recycle a
        // playing voice only on saturation, never let a footstep steal a bell.
        int first=spatial?0:12,count=spatial?12:4;
        int slot=-1;
        for(int j=0;j<count;j++)
        {
            int k=first+(voiceIndex+j)%count;
            if(!voices[k].isPlaying){slot=k;break;}
            if(voices[k].priority>=128 && (slot<0 || voices[k].priority>voices[slot].priority))slot=k;
        }
        if(slot<0 || (transient && voices[slot].isPlaying))return;
        if(!spatial)
        {
            lastPlayed[cue]=now;
            hoverAfter=now+.145f;
        }
        if(cue is "win" or "lose" or "bless" or "bell" or "mistake" or "depart")duckUntil=now+1.45f;
        voiceIndex=(slot-first+1)%count;
        var source=voices[slot];
        source.Stop();
        source.spatialBlend=spatial?1:0;
        if (spatial)source.transform.position=point;
        source.clip=clip;
        source.maxDistance=step?12:cue is "bell" or "crow" or "organ"?40:21;
        source.priority=transient?200:cue is "win" or "lose" or "bell" or "depart"?64:128;
        source.pitch=pipe>=0?(pipe==0?.83f:pipe==1?1:1.25f):bank==null?1:.948f+.104f*(float)random.NextDouble();
        voiceGains[slot]=step?.28f:cue switch
        {
            "hover" => .22f,
            "guest" or "crow" => .25f,
            "click" or "select" or "back" or "paper" or "cancel" => .31f,
            "ready" or "accept" => .35f,
            "rattle" or "creak" or "net" or "laugh" => .34f,
            "bell" or "win" or "lose" or "escape" => .51f,
            _=>.46f
        };
        source.volume=voiceGains[slot]*master*effects;
        source.Play();
    }
}

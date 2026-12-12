using System;

// Server simulation. This value type is also the complete late-join snapshot.
public struct Shift : IEquatable<Shift>, Unity.Netcode.INetworkSerializeByMemcpy
{
    public const int Blessed=1, Sealed=2, Dug=4, Loose=8, Buried=16;
    public const int Waiting=0, Active=1, Won=2, Expired=3, Exposed=4;
    public int phase, remaining, cases, suspicion, distraction, bell, water, escapes, round;
    public int score0, score1, score2, score3;
    public int Count => (Has(0,Buried)?1:0)+(Has(1,Buried)?1:0)+(Has(2,Buried)?1:0);
    public int Score(int i) => i==0?score0:i==1?score1:i==2?score2:score3;
    public bool Has(int i,int flag) => (cases & (flag << (6*i)))!=0;
    public void Begin() { this=new Shift { phase=Active, remaining=300, round=round+1 }; }

    public string Tick()
    {
        if(phase!=Active) return null;
        if(--remaining<=0) { phase=Expired; return "lose"; }
        if(bell>0) bell--;
        if(water>0) water--;
        if(distraction>0) distraction--;
        else
        {
            if(remaining%6==0) suspicion++;
            for(int i=0;i<3;i++) if(Has(i,Loose)) suspicion+=2;
            if(suspicion>=100) { suspicion=100; phase=Exposed; return "lose"; }
        }
        if((300-remaining)%32==13 && distraction==0)
        {
            for(int n=0;n<3;n++)
            {
                int i=(escapes+n)%3;
                if(Has(i,Buried|Loose)) continue;
                if(Has(i,Sealed)) { cases &= ~(Sealed<<(6*i)); escapes++; return "rattle"; }
                cases |= Loose<<(6*i);
                escapes++;
                return "escape";
            }
        }
        return null;
    }

    public bool Apply(int i,string cue,int slot,int role)
    {
        if(phase!=Active || i<0 || i>=3 || slot<0 || slot>3) return false;
        int add=0;
        if(cue=="bell" && bell==0) { bell=45; distraction=role==0?20:12; suspicion-=10; }
        else if(cue=="water" && water==0) { water=26; suspicion-=role==0?16:8; distraction=Math.Max(distraction,5); }
        else if(Has(i,Buried)) return false;
        else if(cue=="catch" && Has(i,Loose)) { cases &= ~(Loose<<(6*i)); suspicion-=role==3?12:5; }
        else if(cue=="dig" && !Has(i,Dug)) add=Dug;
        else if(Has(i,Loose)) return false;
        else if(cue=="bless" && !Has(i,Blessed)) add=Blessed;
        else if(cue=="seal" && Has(i,Blessed) && !Has(i,Sealed)) add=Sealed;
        else if(cue=="bury" && Has(i,Blessed) && Has(i,Sealed) && Has(i,Dug)) { add=Buried; suspicion-=10; }
        else return false;
        cases |= add<<(6*i);
        suspicion=Math.Max(0,suspicion);
        switch(slot){case 0: score0++;break; case 1: score1++;break; case 2: score2++;break; default: score3++;break;}
        if(Count==3) phase=Won;
        return true;
    }
    public bool Equals(Shift x) => phase==x.phase && remaining==x.remaining && cases==x.cases &&
        suspicion==x.suspicion && distraction==x.distraction && bell==x.bell && water==x.water &&
        escapes==x.escapes && round==x.round && score0==x.score0 && score1==x.score1 && score2==x.score2 && score3==x.score3;
}


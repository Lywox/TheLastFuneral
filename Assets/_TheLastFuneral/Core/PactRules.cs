using System;

// Only the host mutates this state. Client.deal is a permanent receipt for this register.
public partial struct Shift
{
    public const int Spent=1, LitPact=2, Saved=3;
    public int pact, caller, wick, rush, trouble, offers, paid, award, rescues;
    public int echoUsed, callSerial, lured;
    public float reach,block,slow;
    public bool CanOffer(int i)=>!Heist && phase==Active && level!=0 && pact==0 && i>=0 && i<3 &&
        Has(i,Sealed) && !Has(i,Buried|Blessed|Loose|Sleeping) && platform!=i+1 && Get(i).deal==0;
    public bool OfferPact(int i,int seat,int seconds){
        if(!CanOffer(i) || seat<0 || seat>3 || seconds<=0)return false;
        var v=Get(i);v.deal=Spent;Set(i,v);
        pact=i+1;caller=seat+1;wick=v.lamp;offers++;rush=seconds;
        return true;
    }
    public void Dismiss(){pact=caller=rush=trouble=lured=0;}
    public bool LightPact(int seat,bool alone){
        if(phase!=Active || pact==0 || rush<=0 || seat<0 || seat>3 || (!alone && seat+1==caller))return false;
        int i=pact-1;
        var v=Get(i);v.deal=LitPact;v.warning=0;v.stability=100;Set(i,v);
        Dismiss();Credit(seat,"lamp");return true;
    }
    public void Trouble(int seconds){
        if(pact==0 || rush==0)return;
        rush=lured=0;trouble=Math.Max(1,seconds);
    }
    public bool Rescue(int seat,bool alone){
        if(phase!=Active || trouble<=0 || pact==0 || seat<0 || seat>3 || (!alone && caller==seat+1))return false;
        if(alone){if(bottles==0)return false;bottles--;}
        var v=Get(pact-1);v.deal=Saved;v.warning=0;v.stability=100;Set(pact-1,v);
        if(!alone){Credit(seat,"save");rescues++;}
        Dismiss();return true;
    }
    public bool CanAnswer(int seat)=>phase==Active && platform>0 && called>0 && echoUsed==0 &&
        seat>=0 && seat<4 && seat+1!=reader && Carry(seat)<0 && Flame(seat)<0;
    public void PactClock(int seconds){
        if(pact==0 || phase!=Active)return;
        if(rush>0){if(rush==1)Trouble(seconds);else rush--;}
        else if(trouble>0 && --trouble==0){Alert(6);Dismiss();}
    }
}

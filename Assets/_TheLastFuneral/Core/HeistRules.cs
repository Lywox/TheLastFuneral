using System;
using UnityEngine;

public partial struct Shift
{
    public const int HeistMode=6, Roundup=0, Theft=1, Procession=2, EscapeRun=3;
    public int pursuit, mark, feint, dazed, tell, tags, stolenSeal;
    public Vector3 decoy;
    public bool Heist=>level==HeistMode || Odd;
    int Number(int flag)=>(Has(0,flag)?1:0)+(Has(1,flag)?1:0)+(Has(2,flag)?1:0);
    public int Locked=>Number(Sealed);
    public int Lit=>Number(Blessed);
    public int ActIndex=>Locked<3?Roundup:Lit<3?Theft:Count<3?Procession:EscapeRun;
    public int Vault(int i)=>(siteOffset+i*stride)%9;
    public const int HeistPrize=120;
    public bool Relic(int i)=>Heist && Job==0 && phase==Active && i>=0 && i<3 &&
        (ActIndex==Theft && !Has(i,Blessed) || ActIndex==EscapeRun && i==0);
    public bool CanRun(int seat)=>Heist && phase==Active && seat>=0 && seat<4 && Stats(seat).snared==0;
    public bool LiftLight(int i,int seat){
        if(!Relic(i) || !CanRun(seat) || Get(i).courier!=0 || Carry(seat)>=0 || Flame(seat)>=0)return false;
        var v=Get(i);v.courier=seat+1;v.transfer++;Set(i,v);return true;
    }
    public bool ThrowLight(int i,int seat,int to){
        if(!Relic(i) || !CanRun(seat) || !CanRun(to) || Flame(seat)!=i || Flame(to)>=0 || Carry(to)>=0)return false;
        var v=Get(i);v.courier=to+1;v.transfer++;Set(i,v);Credit(seat,"pass");return true;
    }
    public void LoseLight(int i,Vector3 where){
        var v=Get(i);v.courier=0;v.landed=where;v.onGround=1;v.transfer++;Set(i,v);
    }
    public bool Relight(int i,int seat){
        if(!Relic(i) || ActIndex!=Theft || !CanRun(seat) || Flame(seat)!=i)return false;
        var v=Get(i);v.courier=v.onGround=0;v.stability=100;
        v.outcome=v.wish==Early?(Has(i,Dug)?Met:Missed):v.wish==Flawless?(v.tainted==0?Met:Missed):v.outcome;
        v.transfer++;Set(i,v);cases|=Blessed<<(i*6);Credit(seat,"lamp");Alert(-4);
        return true;
    }
    public bool Depart(int seat,bool seal){
        if(!Relic(0) || ActIndex!=EscapeRun || !CanRun(seat) || Flame(seat)!=0)return false;
        if(seal){
            if(stolenSeal!=0)return false;
            stolenSeal=1;
        }else{phase=Won;ReturnLight(0);}
        Credit(seat,"field");return true;
    }
    public bool Snatch(int seat,Vector3 point){
        if(!CanRun(seat) || dazed>0 || feint>0)return false;
        int i=Flame(seat);
        if(i<0 || !Relic(i))return false;
        var v=Get(i);v.tainted=1;Set(i,v);LoseLight(i,point);
        var r=Stats(seat);r.snared=5;r.boost=0;SetRecord(seat,r);
        tags++;dazed=5;pursuit=tell=0;Alert(12);return true;
    }
    public bool Untie(int seat,int who){
        if(!CanRun(seat) || who<0 || who>3 || Stats(who).snared==0)return false;
        var r=Stats(who);r.snared=0;SetRecord(who,r);
        Credit(seat,"save");rescues++;Alert(-6);return true;
    }
    public bool Trick(int seat,Vector3 where,bool dash){
        if(!CanRun(seat) || ActIndex==Roundup)return false;
        var r=Stats(seat);
        if(dash){
            if(r.recover!=0)return false;
            r.boost=2;r.recover=10;
        }else{
            if(r.whistle!=0 || feint>0 || dazed>0)return false;
            r.whistle=16;feint=5;decoy=where;tell=pursuit=0;r.distracted++;
        }
        SetRecord(seat,r);return true;
    }
    void HeistTick(){
        if(Odd)TickJobs();
        for(int j=0;j<4;j++){
            var r=Stats(j);
            if(r.boost>0)r.boost--;
            if(r.recover>0)r.recover--;
            if(r.snared>0)r.snared--;
            if(r.whistle>0)r.whistle--;
            SetRecord(j,r);
        }
        if(feint>0)feint--;
        if(dazed>0)dazed--;
        if(mark>0)mark--;
    }
}

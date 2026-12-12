using System;

// The three physical coffins are reused. The host archives each register once.
public partial struct Shift
{
    public const int LongMode=5, Sleeping=32;
    public int sideJobs;
    public int Extras=>(sideJobs&1)+((sideJobs>>1)&1)+((sideJobs>>2)&1);
    public int watch, firstRegister, siteOffset, stride, bankWishes, bankRelays;
    public bool Long=>level==LongMode;
    public int Total=>watch*3+Count;
    public int Goal=>Long?9:3;
    public bool LastCall=>Long && Total==9;
    public int Site(int i)=>(siteOffset+stride*((LastCall?6:(watch-1)*3)+i)+9*7)%9;
    public int Flame(int slot){
        for(int i=0;i<3;i++)if(Get(i).courier==slot+1)return i;
        return -1;
    }
    public int PlotIndex(int chapter,int index)=>chapter*3+(index+firstRegister+chapter)%3;
    public int Bells=>a.tuned/2+b.tuned/2+c.tuned/2;
    public bool Advance(){
        if(!Long || phase!=Active || Count!=3 || watch>=2)return false;
        bankWishes=Wishes;bankRelays=Relays;
        Dismiss();watch++;register=(firstRegister+watch)%4;
        cases=lit=platform=called=step=dance=stolen=storm=eventKind=0;
        bottles=3;water=bell=0;nextEvent=36;
        for(int i=0;i<3;i++){
            Set(i,new Client{stability=100});
            cases|=Sleeping<<(i*6);
        }
        return true;
    }

    // Each tower swings through the target twice per cycle. Time comes from the host.
    public static double Needle(int i,double now)=>1-Math.Abs((now*.67+i*.37)%2-1);
    public bool Strike(int i,double now){
        var v=Get(i);
        if(phase!=Active || !LastCall || i<0 || i>2 || v.tuned>=2 ||
           now-v.struck<.8 || Math.Abs(Needle(i,now)-.5)>.19)return false;
        v.struck=now;v.tuned++;Set(i,v);return true;
    }
    public bool Toll(){
        if(phase!=Active || !LastCall || Bells!=3)return false;
        phase=Won;return true;
    }
    public bool TakeLight(int i,int seat){
        if(!Long || phase!=Active || watch!=2 || i<0 || i>2 || !Has(i,Sleeping) ||
           seat<0 || seat>3 || Get(i).courier!=0 || Flame(seat)>=0 || Carry(seat)>=0)return false;
        var v=Get(i);v.courier=seat+1;Set(i,v);return true;
    }
    public void ReturnLight(int i){
        var v=Get(i);v.courier=0;Set(i,v);
    }
    public bool DeliverLight(int i,int seat){
        if(phase!=Active || i<0 || i>2 || seat<0 || seat>3 || Flame(seat)!=i || !Has(i,Sleeping))return false;
        ReturnLight(i);Wake(i);return true;
    }
    void Wake(int i){
        cases=(cases & ~(Sleeping<<(6*i))) | (Loose<<(6*i));
        var v=Get(i);v.stun=5;Set(i,v);Alert(-5);
    }
    public bool Remember(int i,int digit,double now,int expected){
        if(phase!=Active || !Long || watch!=1 || i<0 || i>2 || !Has(i,Sleeping))return false;
        var v=Get(i);
        if(digit==0){
            if(now<v.revealUntil)return false;
            v.revealUntil=now+3;Set(i,v);return true;
        }
        if(digit<1 || digit>4 || v.revealUntil==0 || now<v.revealUntil)return false;
        if(digit!=expected){
            v.notes=0;v.revealUntil=now+3;
            Alert(3);
        }else v.notes++;
        Set(i,v);if(v.notes==4)Wake(i);
        return true;
    }
}

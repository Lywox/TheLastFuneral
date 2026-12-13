using System;
using Unity.Netcode;

// One authoritative snapshot. Zero means an empty seat reference, otherwise seat + 1.
public partial struct Shift : INetworkSerializeByMemcpy
{
    public const int Blessed=1, Sealed=2, Dug=4, Loose=8, Buried=16;
    public const int YardMode=9;
    public bool Yard=>level==YardMode;
    public const int Waiting=0, Active=1, Won=2, Expired=3, Exposed=4;
    public struct Client {
        public int carrier, helper, stun, stability, warning, seen, dig, plot, kind, fill;
        public double lowered;
        public int deal, lamp;
        public int onGround,tainted,transfer,shouting,resting;
        public UnityEngine.Vector3 landed;
        public int wish, outcome, capturedAt, relay, courier, splashed, melody, notes, tuned;
        public double revealUntil, struck;
    }
    public struct Record {
        public int snared,boost,recover,whistle,fright;
        public int caught, carried, dropped, rituals, errors, dug, buried, distracted, supplied, seconds, paired, skills, cooldown, passes, errands, lamps, saves, answers;
    }
    Record r0,r1,r2,r3;
    public Record Stats(int slot)=>slot==0?r0:slot==1?r1:slot==2?r2:r3;
    public void Credit(int slot,string action){
        var r=Stats(slot);
        switch(action){
            case "lamp":r.lamps++;break;
            case "save":r.saves++;break;
            case "answer":r.answers++;break;
            case "field":r.errands++;break;
            case "pass":r.passes++;break;
            case "catch":r.caught++;break;
            case "pickup":case "assist":r.carried++;break;
            case "mistake":r.errors++;break;
            case "dig":r.dug++;break;
            case "bury":r.buried++;break;
            case "organ":case "speech":r.distracted++;break;
            case "supply":r.supplied++;break;
            case "drop":r.dropped++;break;
            case "bless":r.rituals++;break;
            case "carry":r.seconds++;break;
            case "pair":r.paired++;r.seconds++;break;
        }
        SetRecord(slot,r);
    }
    void SetRecord(int slot,Record r){
        switch(slot){case 0:r0=r;break;case 1:r1=r;break;case 2:r2=r;break;case 3:r3=r;break;}
    }
    public const int Express=0,Flawless=1,Early=2,Met=1,Missed=2;
    public const int Deadline=18;
    public int sanctuary,convoy,tracked,called;
    public int Wishes => bankWishes+ (Has(0,Buried)&&a.outcome==Met?1:0)+(Has(1,Buried)&&b.outcome==Met?1:0)+(Has(2,Buried)&&c.outcome==Met?1:0);
    public int Relays => bankRelays+ (a.relay==2?1:0)+(b.relay==2?1:0)+(c.relay==2?1:0);
    public int Bonus => Wishes*20+Relays*10+Extras*15+paid*award+JobPay+(Heist && phase==Won && stolenSeal!=0?HeistPrize:0);
    public static int Recharge(int role)=>role switch{0=>36,1=>28,2=>24,_=>26};
    public bool InvokeSkill(int seat,int role,int target=-1,int visible=0){
        if(phase!=Active || seat<0 || seat>3 || role<0 || role>3 || Carry(seat)>=0)return false;
        var record=Stats(seat);
        if(record.cooldown!=0)return false;
        switch(role){
            case 0:
                sanctuary=12;distraction=Math.Max(distraction,10);Alert(-10);break;
            case 1:
                convoy=10;
                for(int i=0;i<3;i++){
                    if(!Has(i,Sealed) || Has(i,Buried))continue;
                    var v=Get(i);v.stability=100;v.warning=0;Set(i,v);
                }
                break;
            case 2:
                if(target<0 || target>2 || Has(target,Dug|Buried|Sleeping))return false;
                var plot=Get(target);plot.dig=100;Set(target,plot);
                cases|=Dug<<(6*target);digs++;record.dug++;break;
            case 3:
                bool found=false;
                for(int i=0;i<3;i++){
                    if(!Has(i,Loose) || Get(i).carrier!=0)continue;
                    found=true;
                    if((visible & (1<<i))==0)continue;
                    var v=Get(i);v.stun=Math.Max(v.stun,5);Set(i,v);
                }
                if(!found)return false;
                tracked=10;break;
        }
        record.skills++;record.cooldown=Recharge(role);
        SetRecord(seat,record);return true;
    }
    public bool Pass(int i,int from,int to){
        if(phase!=Active || i<0 || i>=3 || from<0 || from>3 || to<0 || to>3 || from==to ||
           !Has(i,Loose) || Get(i).carrier!=from+1 || Carry(to)>=0)return false;
        var v=Get(i);v.carrier=to+1;v.relay=Math.Max(1,v.relay);Set(i,v);
        Credit(from,"pass");return true;
    }
    public int register,level,duration,errand,nextEvent,stolen,organ,eventKind,storm,deliveries;
    Client a,b,c;
    public Client Get(int i)=>i==0?a:i==1?b:c;
    public void Set(int i,Client v){ if(i==0)a=v;else if(i==1)b=v;else c=v; }
    public int phase, remaining, cases, suspicion, distraction, speech, bell, water, escapes, round;
    public int lit, platform, step, dance, reader, captures, drops, mistakes, digs, bottles;
    public int score0, score1, score2, score3;
    public int Count => (Has(0,Buried)?1:0)+(Has(1,Buried)?1:0)+(Has(2,Buried)?1:0);
    public int Score(int i) => i==0?score0:i==1?score1:i==2?score2:score3;
    public bool Has(int i,int flag) => (cases & (flag << (6*i)))!=0;
    public int Carry(int slot) {
        for(int i=0;i<3;i++) if(Get(i).carrier==slot+1) return i;
        return -1;
    }
    public void Begin() {
        this=new Shift { phase=Active, level=1, duration=300, remaining=300, round=round+1, bottles=3 };
        for(int i=0;i<3;i++){ cases|=Loose<<(6*i); Set(i,new Client{stability=100}); }
    }
    public void Alert(int amount) {
        if(amount>0 && level==0)amount=(amount+1)/2;
        suspicion=Math.Clamp(suspicion+amount,0,100);
        if(suspicion>=100) phase=Exposed;
    }
    public void Escape(int i) {
        if(Has(i,Buried|Sleeping)) return;
        cases=(cases & ~((Blessed|Sealed)<<(6*i))) | (Loose<<(6*i));
        if(platform==i+1) platform=step=called=0;
        var v=Get(i); if(v.relay==1)v.relay=0; v.carrier=v.stun=v.warning=0; v.stability=80; Set(i,v);
        if(pact==i+1)Dismiss();
        escapes++;
    }
    public string Tick() {
        if(Yard || phase!=Active) return null;
        if(Heist)HeistTick();
        if(chorus>0)chorus--;
        if(--remaining<=0) { phase=Expired; return "lose"; }
        for(int j=0;j<4;j++){
            var r=Stats(j);
            if(r.fright>0)r.fright--;
            if(r.cooldown>0)r.cooldown--;
            SetRecord(j,r);
        }
        if(sanctuary>0)sanctuary--;
        if(convoy>0)convoy--;
        if(tracked>0)tracked--;
        if(bell>0) bell--;
        if(water>0) water--;
        if(speech>0) speech--;
        if(distraction>0) distraction--;
        if(dance>0) dance--;
        if(organ>0) organ--;
        if(storm>0) storm--;
        for(int i=0;i<3;i++){
            var v=Get(i);
            if(v.wish==Express && v.outcome==0 && v.capturedAt>0 && v.capturedAt-remaining>Deadline)v.outcome=Missed;
            if(v.resting>0)v.resting--;
            if(v.stun>0) v.stun--;
            if(v.splashed>0)v.splashed--;
            if(v.seen>0) v.seen--;
            Set(i,v);
        }
        return null;
    }
    public bool Apply(int i,string cue,int slot,int role,int expected=0) {
        if(phase!=Active || i<0 || i>=3 || slot<0 || slot>3) return false;
        var v=Get(i);
        int add=0;
        if(cue=="bell" && bell==0) {
            bell=15; dance=10;
            for(int n=0;n<3;n+=2){ var r=Get(n); r.stun=5; Set(n,r); }
            return true;
        }
        if(cue=="speech" && speech==0) {
            speech=35; distraction=role==0?14:8; Alert(-8); return true;
        }
        if(cue=="organ" && organ==0){
            sideJobs|=1;organ=48; dance=12; distraction=18;Alert(-9);return true;
        }
        if(cue=="supply"){
            bottles=3; water=bell=speech=0; Alert(-12); deliveries++;if(deliveries>=2)sideJobs|=2;return true;
        }
        if(cue=="refill"){ bottles=3; return true; }
        if(Has(i,Buried|Sleeping)) return false;
        if(cue=="water" && water==0 && bottles>0 && Has(i,Loose) && v.carrier==0) {
            water=3; bottles--;v.shouting=0; v.splashed=v.stun=4; Set(i,v); return true;
        }
        if(cue=="catch" && Has(i,Loose) && v.carrier==0 && Carry(slot)<0) {
            if(v.stun>0 && v.splashed>0)sideJobs|=4;
            if(v.capturedAt==0)v.capturedAt=remaining;
            v.shouting=0;v.carrier=slot+1; captures++; if(v.kind==3){bottles=Math.Min(3,bottles+stolen);stolen=0;} if(i==1)dance=0;
        }
        else if(cue=="place" && Has(i,Loose) && v.carrier==slot+1) {
            v.carrier=0; v.stun=0; cases &= ~(Loose<<(6*i));
            if(Heist){
                add=Sealed;v.stability=100;v.warning=0;
                if(v.relay==1)v.relay=2;
                if(v.wish==Express && v.outcome==0)v.outcome=v.capturedAt-remaining<=Deadline?Met:Missed;
            }
        }
        else if(cue=="dig" && !Has(i,Dug)) {
            v.dig=Math.Min(100,v.dig+(role==2?50:25));
            if(v.dig==100){add=Dug; digs++;}
            else {Set(i,v); return true;}
        }
        else if(Has(i,Loose)) return false;
        else if(cue=="seal" && !Has(i,Sealed)) {add=Sealed; v.stability=100; v.warning=0;if(v.relay==1)v.relay=2;}
        else if(!Heist && cue=="stage" && platform==0 && Has(i,Sealed) && !Has(i,Blessed)){
            if(pact==i+1){
                if(trouble>0)Alert(6);
                Dismiss();
            }
            platform=i+1;lit=called=echoUsed=0;
            step=v.deal==LitPact?3:v.deal==Saved?2:0;
            if(v.wish==Express && v.outcome==0)v.outcome=v.capturedAt>0 && v.capturedAt-remaining<=Deadline?Met:Missed;
        }
        else if(cue.StartsWith("rite") && platform==i+1 && Has(i,Sealed) && !Has(i,Blessed)){
            if(expected<1 || expected>4) return false;
            if(cue!="rite"+expected){
                if(sanctuary>0){sanctuary=0;return true;}
                mistakes++;lit=called=0;step=Math.Max(0,step-1);Alert(15);dance=10;
                if(v.wish==Flawless){v.outcome=Missed;Set(i,v);}
                return true;
            }
            called=0;
            if(expected==1) lit|=1;
            if(expected==3) lit|=2;
            if(expected==4) {
                bell=0; Apply(i,"bell",slot,role);
                v=Get(i);
            }
            if(++step==4){
                if(v.wish==Flawless && v.outcome==0)v.outcome=Met;
                if(v.wish==Early && v.outcome==0)v.outcome=Has(i,Dug)?Met:Missed;
                add=Blessed;platform=step=0;Alert(-10);v.stability=100;
            }
        }
        else if(cue=="bury" && Has(i,Blessed) && Has(i,Sealed) && Has(i,Dug)) {
            v.fill=Math.Min(100,v.fill+(role==2?50:34));
            if(v.fill<100){Set(i,v);return true;}
            add=Buried;if(v.deal==LitPact){paid++;bottles=Math.Min(3,bottles+1);} Alert(-15);
        }
        else return false;
        Set(i,v);
        cases |= add<<(6*i);
        switch(slot){case 0: score0++;break; case 1: score1++;break; case 2: score2++;break; default: score3++;break;}
        if(Count==3 && !Long && !Heist) phase=Won;
        return true;
    }
}

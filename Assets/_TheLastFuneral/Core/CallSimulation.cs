using UnityEngine;
public partial class Funeral {
    void TickCalls(){
        if(!OnDuty || !IsServer || Run.Desk)return;
        float dt=Time.time-callSim;
        if(dt<.033f)return;
        callSim=Time.time;dt=Mathf.Min(dt,.105f);
        var c=Run;
        c.clock+=dt;c.span+=dt;
        c.hold=Mathf.Max(0,c.hold-dt);c.guard=Mathf.Max(0,c.guard-dt);c.penalty=Mathf.Max(0,c.penalty-dt);
        if(c.Trip)RideToClient(ref c,dt);
        else if(c.step==Duty.Catch)RestlessClient(ref c,dt);
        else if(c.Haul)WheelCot(ref c,dt);
        else if(c.step==Duty.Dig || c.step==Duty.Fill){
            for(int i=0;i<4;i++){
                if(Time.time>workUntil[i] || !Seat(i) || !Within(Seat(i).transform.position,c.cot))continue;
                c.work+=dt*(Role(i)==2?26:18);
                if(scoopAt[i]<=Time.time){CallCueRpc("dig",i);scoopAt[i]=Time.time+.56f;}
            }
            if(c.work>=100){
                Change(ref c,c.step==Duty.Dig?Duty.Lower:Duty.Receipt);
                CallCueRpc(c.step==Duty.Receipt?"win":"drop",-1);
            }
        }
        slip.Value=c;
    }
    static float WarningAt(CallSheet c)=>c.offer.Miles*(1-(c.roadHits+1f)/(2+c.offer.risk+(c.offer.rule==2?1:0)));
    static bool BendAhead(CallSheet c)=>Mathf.Min(Mathf.Abs(c.miles-c.offer.Bend),Mathf.Abs(c.miles-c.offer.Bend-Mathf.Abs(c.offer.Lane)))<3.5f;
    void RideToClient(ref CallSheet c,float dt){
        for(int i=0;i<4;i++)if(c.Riding(i) && !Seat(i))c.riders&=~(1<<i);
        if(!c.Riding(c.driver)){
            c.driver=-1;gasUntil=0;
            for(int i=0;i<4;i++)if(c.Riding(i)){c.driver=i;break;}
        }
        bool loaded=c.step==Duty.Back,live=gasUntil>=Time.time && c.driver>=0;
        bool skilled=c.driver>=0 && Role(c.driver)==1;
        int steer=live?turnInput:0;
        c.speed=Mathf.MoveTowards(c.speed,live && throttle>0 && !brake?6.8f:0,dt*(!live || brake?13:throttle<=0?7:3.4f));
        c.offset=Mathf.MoveTowards(c.offset,steer*.53f,dt*1.28f);
        c.miles=Mathf.Clamp(c.miles+(loaded?-1:1)*dt*c.speed,0,c.offer.Miles);
        if(loaded){
            if(c.timeLeft>0){
                c.timeLeft-=dt;
                if(steer==c.Signal && Mathf.Abs(c.offset)>.36f || brake && live && c.speed<2){
                    c.roadHits++;c.timeLeft=0;CallCueRpc("lock",c.driver);
                }else if(c.timeLeft<=0){
                    c.roadHits++;c.noise+=c.offer.rule==2?52:42;ErrorFee(ref c,11);
                }
            }else if(c.miles<=WarningAt(c) && WarningAt(c)>0 && c.speed>1){
                c.timeLeft=1.13f+(c.kit==1?.4f:0);CallCueRpc("rattle",c.driver);
            }
            if(c.speed>4.8f && BendAhead(c))c.noise+=dt*(skilled?11:18)*(c.kit==0?.68f:1);
            if(c.speed<2)c.noise=Mathf.Max(0,c.noise-dt*6);
            if(c.noise>=100){
                c.spill++;c.noise=c.guard=c.lure=0;c.offset=0;
                c.patient=c.Car;
                Change(ref c,Duty.Catch);ErrorFee(ref c,24);return;
            }
        }
        if(loaded?c.miles<=0:c.miles>=c.offer.Miles){
            c.offset=0;
            if(loaded){c.cot=c.Tail;c.axis=Vector3.forward;}
            Change(ref c,loaded?Duty.Chapel:Duty.Find);CallCueRpc("bell",-1);
        }
    }
    static Vector3 Wander(CallSheet c){
        float phase=c.clock*(1.32f+.13f*c.offer.risk)*(c.offer.rule==4?1.34f:1);
        float swing=Mathf.Sin(phase);
        int job=c.offer.kind;
        float x=job switch{0=>0,1=>1.15f*Mathf.Sin(phase*2),3=>1.27f*swing,5=>Mathf.Sign(swing),7=>Mathf.Cos(2*phase),_=>.82f*swing};
        float z=job switch{0=>2.67f*Mathf.Sign(swing),1=>1.18f*Mathf.Cos(phase),2=>2.14f*Mathf.Sign(Mathf.Sin(phase*.45f)),4=>Mathf.Round(swing*2),6=>2.23f*Mathf.Sign(swing),_=>2.18f*Mathf.Cos(phase)};
        return (c.spill==0?c.offer.House:c.Car)+new Vector3(x,0,z)*(c.spill==0?1:.46f);
    }
    void RestlessClient(ref CallSheet c,float dt){
        c.lure=Mathf.Max(0,c.lure-dt);
        var mark=Wander(c);
        if(c.lure>0 && c.hold<=0){
            float dive=c.offer.kind==1?4:c.offer.kind==5?2.25f:c.offer.kind==7 && !CanCatch(c)?3:0;
            var origin=c.spill>0?c.Car:c.offer.House;
            var dest=c.patient+c.axis*dive*dt;
            dest.x=Mathf.Clamp(dest.x,origin.x-1.31f,origin.x+1.31f);
            dest.z=Mathf.Clamp(dest.z,origin.z-2.3f,origin.z+2.3f);
            c.patient=dest;
        }else c.patient=Vector3.MoveTowards(c.patient,mark,dt*(c.hold>0?7:2.25f+.38f*c.offer.risk));
    }
    void WheelCot(ref CallSheet c,float dt){
        if(c.mate>=0 && !Seat(c.mate))c.mate=-1;
        if(!Seat(c.lead)){c.lead=c.mate;c.mate=-1;}
        if(c.lead<0){c.lean=Mathf.Max(0,c.lean-20*dt);return;}
        var a=Seat(c.lead);var p=a.transform.position;p.y=0;
        if(Distance(p,c.cot)>4.45f || !Clear(p,c.cot)){
            c.lead=c.mate;c.mate=-1;return;
        }
        if(c.mate>=0 && !Within(Seat(c.mate).transform.position,c.cot,3.47f))c.mate=-1;
        Vector3 dir=p-c.cot;
        bool pair=c.mate>=0;
        var aim=p;
        if(pair){
            Vector3 b=Seat(c.mate).transform.position;b.y=0;
            if(Distance(p,b)>4.65f){c.mate=-1;return;}
            dir=p-b;aim=(p+b)*.5f;
        }
        var axis=dir.sqrMagnitude>.08f?dir.normalized:c.axis;
        if(!pair)aim=Vector3.MoveTowards(p,c.cot,1.49f);
        var old=c.axis;
        c.axis=Vector3.RotateTowards(c.axis,axis,dt*3.9f,0).normalized;
        var move=Vector3.MoveTowards(c.cot,aim,dt*(pair?7.8f:6.8f));
        var side=Vector3.Cross(c.axis,Vector3.up)*.38f;
        if(Clear(c.cot,move) && Clear(move,move+side) && Clear(move,move-side))c.cot=move;
        float tilt=Vector3.Angle(old,c.axis)*.24f+(Distance(c.cot,p)>2.1f?dt*28:0);
        float mass=c.offer.rule==5 || c.offer.rule==1?1.45f:1;
        if(c.hold<=0)c.lean=Mathf.Clamp(c.lean+tilt*mass*(pair?.45f:Role(c.lead)==2?.63f:1)-dt*(c.kit==0?18:11),0,100);
        if(c.lean>=100){
            c.lead=c.mate=-1;c.lean=25;ErrorFee(ref c,13);
        }
    }
}

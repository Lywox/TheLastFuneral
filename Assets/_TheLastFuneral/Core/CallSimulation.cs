using UnityEngine;
public partial class Funeral {
    void TickCalls(){
        if(!OnDuty || !IsServer || Run.Desk || Run.Trip)return;
        float dt=Time.time-callSim;
        if(dt<.033f)return;
        callSim=Time.time;dt=Mathf.Min(dt,.105f);
        var c=Run;
        c.clock+=dt;c.span+=dt;
        c.hold=Mathf.Max(0,c.hold-dt);c.guard=Mathf.Max(0,c.guard-dt);c.penalty=Mathf.Max(0,c.penalty-dt);
        if(c.step==Duty.Catch)RestlessClient(ref c,dt);
        else if(c.Haul)WheelCot(ref c,dt);
        else if(c.Earthwork)TickShovel(ref c,dt);
        slip.Value=c;
    }

    void TickShovel(ref CallSheet c,float dt){
        EnsurePorter();
        if(c.digger<0)return;
        int seat=c.digger;
        var worker=Seat(seat);
        // A partly lifted load stays at its source when interrupted.
        if(Time.time>shovelUntil || !worker || Role(seat)!=Porter || Gear(seat)!=Shovel || !AtWorkSpot(worker.transform.position,c)){
            c.digger=-1;
            c.stroke=0;
            shovelUntil=0;
            return;
        }
        float previous=c.stroke;
        c.stroke+=dt/StrokeSeconds;
        if(previous<.25f && c.stroke>=.25f)CallCueRpc("dig",seat);
        if(c.stroke<1)return;
        c.stroke=0;
        c.work++;
        if(c.work<SpadeLoads)return;

        bool ready=c.step==Duty.Dig;
        Change(ref c,ready?Duty.Grave:Duty.Receipt);
        CallCueRpc(ready?"drop":"win",-1);
    }
    static Vector3 Wander(CallSheet c){
        float phase=c.clock*(1.32f+.13f*c.offer.risk)*(c.offer.rule==4?1.34f:1);
        float swing=Mathf.Sin(phase);
        int job=c.offer.kind;
        float x=job switch{0=>0,1=>1.15f*Mathf.Sin(phase*2),3=>1.27f*swing,5=>Mathf.Sign(swing),7=>Mathf.Cos(2*phase),_=>.82f*swing};
        float z=job switch{0=>4.15f*Mathf.Sign(swing),1=>1.18f*Mathf.Cos(phase),2=>3.67f*Mathf.Sign(Mathf.Sin(phase*.45f)),4=>Mathf.Round(swing*2),6=>2.23f*Mathf.Sign(swing),_=>3.8f*Mathf.Cos(phase)};
        return (c.spill==0?c.offer.House:c.Car)+new Vector3(x,0,z)*(c.spill==0?1:.46f);
    }
    void RestlessClient(ref CallSheet c,float dt){
        c.lure=Mathf.Max(0,c.lure-dt);
        var origin=c.spill>0?c.Car:c.offer.House;
        Vector3 target=Wander(c);
        float speed=3.13f+.33f*c.offer.risk+.28f*c.work;
        Vector3 closest=origin;float dist=10;
        for(int i=0;i<4;i++){
            var person=Seat(i);if(!person)continue;
            var pos=person.transform.position;
            float d=Distance(pos,c.patient);
            if(d<dist && Clear(pos,c.patient)){closest=pos;closest.y=0;dist=d;}
        }
        if(c.hold>0 || c.lure<=0 && dist<2.85f){
            // Break away to the far end of the gallery between casts.
            float end=(closest.z>origin.z?-1:1);
            target=origin+new Vector3(Mathf.Sign(origin.x-closest.x)*1.35f,0,end*4.8f)*(c.spill>0?.34f:1);
            speed+=1.46f;
        }else if(c.lure>0){
            if(CanCatch(c))return;
            float dart=c.offer.kind switch{1=>4.65f,2=>.2f,5=>-2.6f,7=>3.62f,_=>1.9f};
            target=c.patient+c.axis*dart;
            speed=Mathf.Abs(dart);
        }else if(c.offer.kind==4 && (int)(c.clock*2)%2==0)speed*=.23f;
        float reach=c.spill>0?1.42f:4.72f;
        target.x=Mathf.Clamp(target.x,origin.x-1.34f,origin.x+1.34f);
        target.z=Mathf.Clamp(target.z,origin.z-reach,origin.z+reach);
        Vector3 next=Vector3.MoveTowards(c.patient,target,dt*speed);
        if(Clear(c.patient,next))c.patient=next;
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

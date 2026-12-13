using UnityEngine;
public partial class Funeral {
    void TickCalls(){
        if(!OnDuty || !IsServer || Run.Desk || Run.Trip)return;
        float dt=Time.time-callSim;
        if(dt<.033f)return;
        callSim=Time.time;dt=Mathf.Min(dt,.105f);
        var c=Run;
        TickJoke(ref c,dt);
        c.clock+=dt;c.span+=dt;
        c.hold=Mathf.Max(0,c.hold-dt);c.guard=Mathf.Max(0,c.guard-dt);c.penalty=Mathf.Max(0,c.penalty-dt);
        if(c.step==Duty.Committal)TickCommittal(ref c,dt);
        else if(c.step==Duty.Play)TickPrayer(ref c,dt);
        else if(c.step==Duty.Catch)RestlessClient(ref c,dt);
        else if(c.Haul)WheelCot(ref c,dt);
        else if(c.Earthwork)TickShovel(ref c,dt);
        slip.Value=c;
    }

    void TickShovel(ref CallSheet c,float dt){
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
        c.stroke+=dt*(c.HasKit(3)?1.32f:1)*(c.incident==5?.78f:1)/StrokeSeconds;
        if(previous<.25f && c.stroke>=.25f)CallCueRpc("dig",seat);
        if(c.stroke<1)return;
        c.stroke=0;
        c.work++;c.shovels++;
        if(c.work<SpadeLoads)return;

        bool ready=c.step==Duty.Dig;
        Change(ref c,ready?Duty.Grave:Duty.Committal);
        CallCueRpc(ready?"drop":"bell",-1);
    }
    static Vector3 Wander(CallSheet c){
        float phase=c.clock*(1.32f+.13f*c.offer.risk)*(c.offer.rule==4?1.34f:1);
        float swing=Mathf.Sin(phase);
        int job=c.offer.kind;
        float x=job switch{0=>0,1=>1.15f*Mathf.Sin(phase*2),3=>1.27f*swing,5=>Mathf.Sign(swing),7=>Mathf.Cos(2*phase),_=>.82f*swing};
        float z=job switch{0=>4.15f*Mathf.Sign(swing),1=>1.18f*Mathf.Cos(phase),2=>3.67f*Mathf.Sign(Mathf.Sin(phase*.45f)),4=>Mathf.Round(swing*2),6=>2.23f*Mathf.Sign(swing),_=>3.8f*Mathf.Cos(phase)};
        return (c.spill==0?c.offer.House:c.escapeOrigin)+new Vector3(x,0,z)*(c.spill==0?1:.46f);
    }
    void RestlessClient(ref CallSheet c,float dt){
        c.lure=Mathf.Max(0,c.lure-dt);
        var origin=c.spill>0?c.escapeOrigin:c.offer.House;
        Vector3 target=Wander(c);
        float speed=3.13f+.33f*c.offer.risk+.28f*c.work;
        Vector3 closest=origin;float dist=10;
        for(int i=0;i<4;i++){
            var person=Seat(i);if(!person)continue;
            var pos=person.transform.position;
            float d=Distance(pos,c.patient);
            if(d<dist && Clear(pos,c.patient)){closest=pos;closest.y=0;dist=d;}
        }
        int nature=c.offer.nature;
        if(c.offer.contract==0 || c.incident==8)speed*=1.21f;
        if(c.lure<=0 && c.hold<=0){
            if(Feign(c))return;
            if(nature==0 && dist<5.6f)speed*=1.45f;
            if(nature==3 && dist<9)target=2*origin-closest;
            if(nature==5)speed*=dist<3?1.4f:.34f;
            if(nature==6 && dist<5.5f)target=closest;
            if(nature==7)speed*=.77f;
            if(nature==9)speed*=1.28f;
            if(nature is 1 or 6 && c.harried==0 && dist<1.3f && c.guard<=0 && c.span>3){
                int targetSeat=OwnerOf(3);
                var worker=Seat(targetSeat);
                if(worker && Within(worker.transform.position,c.patient,1.32f)){
                    c.harried=1;c.guard=nature==1?2.41f:1.69f;c.span=0;
                    CallCueRpc(nature==6?"tumble":"paper",targetSeat);
                }
            }
        }
        if(c.hold>0 || c.lure<=0 && dist<(nature==0?5.6f:nature is 3 or 6?0:2.85f)){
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
        if(c.spill>0){
            Vector3 offset=next-c.Car;
            if(Mathf.Abs(Vector3.Dot(offset,c.Facing))<2.92f && Mathf.Abs(Vector3.Dot(offset,Vector3.Cross(Vector3.up,c.Facing)))<1.58f)return;
        }
        if(Clear(c.patient,next))c.patient=next;
    }
    void WheelCot(ref CallSheet c,float dt){
        if(c.lead>=0 && (!Seat(c.lead) || Role(c.lead)!=Porter))c.lead=-1;
        if(c.lead<0){c.lean=Mathf.Max(0,c.lean-20*dt);return;}
        var p=Seat(c.lead).transform.position;p.y=0;
        if(Distance(p,c.cot)>4.45f || !Clear(p,c.cot)){c.lead=-1;return;}
        Vector3 dir=p-c.cot;
        var aim=Vector3.MoveTowards(p,c.cot,1.49f);
        var axis=dir.sqrMagnitude>.08f?dir.normalized:c.axis;
        var old=c.axis;
        c.axis=Vector3.RotateTowards(c.axis,axis,dt*3.9f,0).normalized;
        var move=Vector3.MoveTowards(c.cot,aim,dt*6.8f);
        var side=Vector3.Cross(c.axis,Vector3.up)*.38f;
        if(Clear(c.cot,move) && Clear(move,move+side) && Clear(move,move-side))c.cot=move;
        float tilt=Vector3.Angle(old,c.axis)*.24f+(Distance(c.cot,p)>2.1f?dt*28:0);
        float mass=c.incident==3 || c.offer.contract is 2 or 8 || c.offer.rule==5 || c.offer.rule==1?1.45f:1;
        if(c.hold<=0)c.lean=Mathf.Clamp(c.lean+tilt*mass*(c.HasKit(1)?.61f:1)*.63f-dt*(c.kit==0?18:11),0,100);
        if(c.lean>=100){
            CallCueRpc("tumble",c.lead);c.breakdown=2;
            c.lead=-1;c.lean=25;ErrorFee(ref c,13);
        }
    }
}

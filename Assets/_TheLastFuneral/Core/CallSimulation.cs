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

using UnityEngine;

// Kinematic bicycle at the vehicle midpoint. The road is a navigation hint only.
public static class HearseDrive {
    public const float Bay=3.15f;
    public const float Wheelbase=3.26f;
    public const float TowSeconds=.85f;
    static readonly Collider[] nearby=new Collider[48];
    public static Vector3 Heading(float degrees){
        float a=degrees*Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
    }
    public static float Bearing(Vector3 v)=>Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg;
    public static float Along(Dispatch.Offer a,Vector3 car){
        float best=float.MaxValue,at=0;
        for(int i=0;i<a.Corners;i++){
            float m=a.Station(i);
            var start=a.Road(m);
            var delta=a.Road(a.Station(i+1))-start;
            float u=Mathf.Clamp01(Vector3.Dot(car-start,delta)/delta.sqrMagnitude);
            float err=(start+u*delta-car).sqrMagnitude;
            if(err<best){best=err;at=m+delta.magnitude*u;}
        }
        return at;
    }
    public static Vector3 Ahead(CallSheet c,float look){
        var a=c.offer;float at=Along(a,c.Car);
        return a.Road(Mathf.Clamp(at+(c.step==Duty.Out?look:-look),0,a.Miles));
    }
    public static bool Open(Vector3 point,float yaw){
        // Do not take the hearse over the footbridges or into the crypt.
        if(Mathf.Abs(point.x)>497 || Mathf.Abs(point.z)>497 || (Mathf.Abs(point.x)<52.8f && Mathf.Abs(point.z+40)<5.5f) || (Mathf.Abs(point.x)<6.75f && point.z>24.2f && point.z<49.9f))return false;
        int n=Physics.OverlapBoxNonAlloc(point+Vector3.up*1.19f,new Vector3(.993f,.92f,2.51f),
            nearby,Quaternion.Euler(0,yaw,0),~0,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++)if(nearby[i].GetComponentInParent<Churchyard>())return false;
        return n<nearby.Length;
    }
    public static bool Straighten(ref CallSheet c){
        // A deliberate stationary manoeuvre. Only move across a short, clear shoulder.
        var a=c.offer;
        float m=Along(a,c.Car);
        Vector3 shoulder=a.Road(m);
        var f=Ahead(c,1.6f)-shoulder;
        if(f.sqrMagnitude<.01f)f=shoulder-Ahead(c,-1.6f);
        float direction=Bearing(f);
        bool shortTrip=(shoulder-c.Car).sqrMagnitude<3.25f*3.25f;
        if(shortTrip){
            for(int i=1;i<=10;i++)if(!Open(Vector3.Lerp(c.Car,shoulder,i*.1f),direction)){shortTrip=false;break;}
        }
        if(shortTrip)c.point=shoulder;
        else direction=c.yaw+180;
        if(!Open(c.point,direction))return false;
        c.yaw=Mathf.Repeat(direction,360);c.helm=c.speed=c.tow=0;c.realign++;
        return true;
    }
    public static float Integrate(ref CallSheet c,int pedal,int steer,bool brake,float dt){
        bool loaded=c.step==Duty.Back;
        float abs=Mathf.Abs(c.speed);
        bool opposing=pedal*c.speed<0;
        float rate=brake?13.5f:opposing?9.4f:pedal==0?2.55f:pedal<0?3.3f:loaded?3.85f:4.5f;
        float goal=brake || opposing?0:pedal<0?-3.65f:pedal>0?(loaded?8.3f:9.15f)*(c.offer.home>=16?1.62f:1)*(c.HasKit(0)?1.16f:1):0;
        float v=Mathf.MoveTowards(c.speed,goal,rate*dt);
        c.tailLights=brake || opposing?1:v<-.02f?2:0;
        float limit=Mathf.Lerp(47f,24f,Mathf.InverseLerp(4.6f,9.2f,abs));
        c.helm=Mathf.MoveTowards(c.helm,limit*steer,dt*(steer==0?245f:194f));
        float advance=(c.speed+v)*.5f*dt;
        float curvature=Mathf.Tan(c.helm*Mathf.Deg2Rad)/Wheelbase;
        float yawStep=advance*curvature*Mathf.Rad2Deg;
        float lateral=Mathf.Atan(.5f*Wheelbase*curvature)*Mathf.Rad2Deg;
        float next=Mathf.Repeat(c.yaw+yawStep,360);
        var p=c.point+Heading(c.yaw+yawStep*.5f+lateral)*advance;
        if(Mathf.Abs(advance)>.00001f && !Open(p,next)){
            c.speed=0;c.tailLights=1;
            return Mathf.Max(abs,Mathf.Abs(v));
        }
        c.yaw=next;c.point=p;c.speed=v;c.travel+=advance;c.odometer+=Mathf.Abs(advance);c.runDistance+=Mathf.Abs(advance);
        return 0;
    }
}

public partial class Funeral {
    bool recoveryHeld;
    int lastPedals=-1;
    float lastCrash;
    void FixedUpdate(){
        if(!IsSpawned || !IsServer || !OnDuty || !Run.Trip)return;
        var c=Run;
        float dt=Time.fixedDeltaTime;
        c.clock+=dt;c.span+=dt;c.impact=Mathf.Max(0,c.impact-dt);
        for(int i=0;i<4;i++)if(c.Riding(i) && !Seat(i))c.riders&=~(1<<i);
        if(!c.Riding(c.driver) || Role(c.driver)!=1){
            c.driver=-1;gasUntil=0;
            for(int i=0;i<4;i++)if(c.Riding(i) && Role(i)==1){c.driver=i;break;}
        }
        if(c.driver>=0 || c.speed!=0)RideToClient(ref c,dt);
        slip.Value=c;
    }
    void RideToClient(ref CallSheet c,float dt){
        bool live=c.driver>=0 && Time.time<gasUntil;
        bool loaded=c.step==Duty.Back;
        bool skilled=c.driver>=0 && Role(c.driver)==1;
        bool stop=!live || brake;
        int turn=live?turnInput:0;
        float hit=HearseDrive.Integrate(ref c,live?throttle:0,turn,stop,dt);
        float speed=Mathf.Abs(c.speed);
        if(hit>1.25f && Time.time>lastCrash){
            lastCrash=Time.time+.7f;c.impact=.5f;
            CallCueRpc("knock",c.driver);
            if(loaded)c.noise+=hit*3;
            if(hit>4.5f)ErrorFee(ref c,6);
        }
        if(live && recoveryHeld && speed<.2f && !c.InBay){
            if(c.tow>=0)c.tow+=dt;
            if(c.tow>=HearseDrive.TowSeconds){
                if(HearseDrive.Straighten(ref c))CallCueRpc("ready",c.driver);
                c.tow=-1;
            }
        }else c.tow=0;
        if(loaded){
            if(c.timeLeft>0){
                c.timeLeft-=dt;
                if(live && brake && speed<2.3f){
                    c.roadHits++;c.timeLeft=0;CallCueRpc("lock",c.driver);
                }else if(c.timeLeft<=0){
                    c.roadHits++;c.noise+=(c.BadLatch?52:42)*(c.HasKit(2)?.5f:1);ErrorFee(ref c,11);
                }
            }else if(c.roadHits<1+c.offer.risk+(c.BadLatch?1:0) &&
                c.runDistance>=(c.roadHits+1)*c.offer.Miles/(2+c.offer.risk+(c.BadLatch?1:0)) && speed>1){
                c.timeLeft=1.64f+(c.kit==1?.46f:0);CallCueRpc("rattle",c.driver);
            }
            if(c.HardTurn)c.noise+=dt*(skilled?12:21)*(c.kit==0?.68f:1);
            if(speed<2)c.noise=Mathf.Max(0,c.noise-dt*6);
            if(c.noise>=100){
                c.spill++;c.noise=c.guard=c.lure=0;
                c.timeLeft=0;
                c.patient=c.escapeOrigin=ExitPoint(c.Car,Vector3.Cross(Vector3.up,c.Facing),c.Facing,c.spill%2==0?1:-1,2)-Vector3.up*1.1f;
                Change(ref c,Duty.Catch);ErrorFee(ref c,24);return;
            }
        }
        // Do not award a delivery for crossing the marker at full speed.
        if(!c.InBay || speed>.72f || c.driver<0){c.park=0;return;}
        c.park+=dt;
        if(c.park<.22f)return;
        if(loaded){c.cot=c.Tail;c.axis=Vector3.forward;}
        Change(ref c,loaded?Duty.Chapel:Duty.Find);CallCueRpc("bell",-1);
    }
}

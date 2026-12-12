using UnityEngine;
using Unity.Netcode;
using UnityEngine.Rendering.Universal;

public partial class Funeral
{
    readonly int[] bit=new int[4];
    readonly double[] beat=new double[4],serverBeat=new double[4];
    readonly Vector3[] atMark=new Vector3[4];
    readonly double[] bowUntil=new double[4];
    readonly float[] bend=new float[4],sway=new float[4],lastYaw=new float[4],landing=new float[4];
    readonly bool[] inAir=new bool[4];
    static readonly float[] durations={0,1.65f,4.1f,3.2f,2.5f};
    static readonly string[] stageActs={"idle","wave","dance","slip","laugh"};
    float cameraReach;
    bool follow,showFull,wasFront;
    Camera chaseView;
    Camera MainView=>chaseView && chaseView.enabled?chaseView:eyes;
    double duoAfter;
    const float CrewRange=5.7f;
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void AnticRpc(int kind,RpcParams rpc=default){
        if(kind<1 || kind>4 || Intro || (S.phase!=Shift.Active && !LobbyOpen) ||
           !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client))return;
        var actor=client.PlayerObject;
        int seat=Slot(actor);
        if(seat<0 || seat>3)return;
        double t=net.ServerTime.Time;
        if((S.Heist && (S.Flame(seat)>=0 || !S.CanRun(seat))) || t<serverBeat[seat] || (!LobbyOpen && (Held(actor.OwnerClientId)>=0 || S.Carry(seat)>=0)))return;
        var pos=actor.transform.position;
        serverBeat[seat]=t+1.1;
        bool duo=false;
        if(kind==2 && t>=duoAfter && !LobbyOpen && S.Has(1,Shift.Loose) && S.Get(1).carrier==0 && Distance(pos,Bones(1))<9 && Clear(pos,Bones(1))){
            for(int i=0;i<4;i++){
                if(i==seat || Act(i)!=2 || !Seat(i))continue;
                if(Distance(pos,Seat(i).transform.position)>CrewRange || !Clear(pos,Seat(i).transform.position))continue;
                var s=S;
                s.dance=Mathf.Max(7,s.dance);s.distraction=Mathf.Max(7,s.distraction);
                s.Alert(-5);s.Credit(seat,"speech");s.Credit(i,"speech");
                duoAfter=t+12;duo=true;state.Value=s;break;
            }
        }
        if(kind==1 && !LobbyOpen)PingRpc(pos+Vector3.up*1.8f,seat);
        PerformRpc(seat,kind,t,pos,duo);
        OnStage(seat,kind,pos);
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void PerformRpc(int seat,int kind,double start,Vector3 p,bool duo){
        bit[seat]=kind;beat[seat]=start;atMark[seat]=p;
        bowUntil[seat]=start+durations[kind];
        string sound=kind==2 || kind==4?"laugh":kind==3?"drop":"paper";
        if(LobbyOpen)NightAudio.Play(sound);else NightAudio.At(sound,p);
        if(duo){
            Say("Dance-off! The guests are distracted. Grab B!");
            NightAudio.Play("bell");
        }
    }
    void ClearActs(){
        for(int i=0;i<4;i++){bit[i]=0;serverBeat[i]=bowUntil[i]=0;landing[i]=sway[i]=bend[i]=0;}
        duoAfter=0;showFull=false;
        if(chaseView)chaseView.enabled=false;
        if(eyes && !eyes.enabled)eyes.enabled=true;
    }
    int Act(int seat){
        if(bit[seat]==0 || bowUntil[seat]<=net.ServerTime.Time)return 0;
        if(!LobbyOpen){
            var actor=Seat(seat);
            if(!actor || Distance(actor.transform.position,atMark[seat])>.72f || Held(actor.OwnerClientId)>=0 || S.Carry(seat)>=0){
                bit[seat]=0;return 0;
            }
        }
        return bit[seat];
    }
    void PerformKeys(){
        var k=UnityEngine.InputSystem.Keyboard.current;
        if(k==null || paused || typing || mapOpen || invite || wardrobe || confirmLeave || !Local)return;
        if(LobbyOpen && PickerKeys(k))return;
        if(k.zKey.wasPressedThisFrame)AnticRpc(1);
        if(k.xKey.wasPressedThisFrame)AnticRpc(2);
        if(k.cKey.wasPressedThisFrame)AnticRpc(3);
        if(!LobbyOpen && k.tKey.wasPressedThisFrame){
            follow=!follow;
            NightAudio.Play("select");
            Say(follow?"Follow camera    /    T to return":"First person");
        }
    }
    void Picture(int seat){
        if(!eyes || Application.isBatchMode)return;
        int pose=Act(seat);
        bool front=pose!=0;
        bool down=pose==3;
        bool ride=InCoach;
        bool rear=ride && !typing && UnityEngine.InputSystem.Keyboard.current?.cKey.isPressed==true;
        Vector3 look=rear?-rideDir:rideDir;
        bool graveView=OnDuty && Run.step>=Duty.Dig && Run.step<=Duty.Fill && Distance(Local.transform.position,Run.cot)<3.45f;
        bool poseView=OnDuty && Run.step==Duty.Play && Run.offer.Wish==Dispatch.Finale.Pose && Distance(Local.transform.position,serviceDesk)<3.95f;
        bool third=(ride || graveView || poseView || follow || front || OnDuty && Run.Carrying(seat)) && S.phase==Shift.Active && !Intro;
        Vector3 focus=Local.transform.position+Vector3.up*(down?-.57f:front?-.09f:.35f);
        Vector3 direction=down?Local.transform.forward*3.12f+Local.transform.right*1.67f+Vector3.up*1.47f:
            front?Local.transform.forward*3.55f+Vector3.up*.37f:
            -eyes.transform.forward*3.4f+Local.transform.right*.6f+Vector3.up*.72f;
        if(graveView){
            focus=Run.cot+Vector3.up*.5f;
            direction=Vector3.back*2.94f+Vector3.right*1.84f+Vector3.up*3.12f;
        }else if(poseView){
            focus=stage+Vector3.up*1.2f;
            direction=Vector3.forward*1.72f+Vector3.up*.64f;
        }else if(ride){
            focus=ridePos+Vector3.up*1.23f;
            direction=-look*(5.46f+.086f*Mathf.Abs(Run.speed))+Vector3.up*3.85f;
        }
        if(third){
            float length=direction.magnitude;
            int n=Physics.SphereCastNonAlloc(focus,.16f,direction.normalized,hits,length,~0,QueryTriggerInteraction.Ignore);
            for(int i=0;i<n;i++)if(hits[i].collider.GetComponentInParent<Churchyard>())length=Mathf.Min(length,hits[i].distance-.1f);
            if(ride && length<4.1f){
                direction=-look*.84f+Vector3.up*5.15f;
                length=direction.magnitude;
            }
            if(length<1.06f)third=false;
            else{
                if(!chaseView){
                    chaseView=new GameObject("Crew camera").AddComponent<Camera>();
                    chaseView.CopyFrom(eyes);chaseView.depth=12;chaseView.nearClipPlane=.075f;
                }
                chaseView.GetUniversalAdditionalCameraData().renderPostProcessing=settings.post;
                var tr=chaseView.transform;
                // Retract immediately at a wall, ease back out without overshooting it.
                if(!showFull || wasFront!=front)cameraReach=length;
                cameraReach=Mathf.Min(length,Mathf.Lerp(cameraReach,length,1-Mathf.Exp(-8*Time.deltaTime)));
                wasFront=front;
                tr.position=focus+direction.normalized*cameraReach;
                tr.LookAt(graveView || poseView?focus:ride?focus+look*1.86f:front?focus:focus+eyes.transform.forward*4.8f);
                chaseView.fieldOfView=ride?61+Mathf.Abs(Run.speed)*.62f:front?43:Mathf.Clamp(settings.fov-9,54,85);
            }
        }
        if(chaseView)chaseView.enabled=third;
        if(third!=showFull){eyes.enabled=!third;showFull=third;}
    }
    void LooseLimbs(int seat,Transform actor,Transform player,bool airborne,bool moving,float clock,int act,bool carrying){
        float dt=Mathf.Clamp(Time.deltaTime,.001f,.05f);
        float turning=Mathf.DeltaAngle(lastYaw[seat],player.eulerAngles.y);
        lastYaw[seat]=player.eulerAngles.y;
        float rate=Mathf.Clamp(turning/dt,-340,340);
        float speed=Mathf.Min(7,stepSpeed[seat]);
        float lean=(moving && !airborne?Mathf.Sin(clock*(speed>5?15:11))*4:0)-rate*.025f;
        if(inAir[seat] && !airborne)landing[seat]=1;
        inAir[seat]=airborne;
        landing[seat]=Mathf.Max(0,landing[seat]-dt*3.5f);
        float bounce=landing[seat]*Mathf.Sin(landing[seat]*Mathf.PI*2);
        float force=(lean-sway[seat])*155-bend[seat]*14;
        bend[seat]+=force*dt;
        sway[seat]=Mathf.Clamp(sway[seat]+bend[seat]*dt,-15,15);
        float age=Mathf.Max(0,(float)(net.ServerTime.Time-beat[seat]));
        float flop=act==3?Mathf.SmoothStep(0,1,age/.46f)*Mathf.SmoothStep(0,1,(3.2f-age)/.55f):0;
        float tilt=act==2?Mathf.Sin(clock*7)*10:0;
        float lift=moving && !airborne?Mathf.Abs(Mathf.Sin(clock*(speed>5?10:7)))*.063f:0;
        float pitch=(moving && !carrying?4:0)+bounce*16+flop*(87+6*Mathf.Sin(19*age)*Mathf.Exp(-1.3f*age));
        actor.localPosition=Vector3.down*(1.07f-lift-.28f*flop-.055f*bounce)-Vector3.forward*(flop*.74f);
        actor.localRotation=Quaternion.Euler(pitch,act==2?Mathf.Sin(clock*4.6f)*26:0,tilt+sway[seat]);
    }
}

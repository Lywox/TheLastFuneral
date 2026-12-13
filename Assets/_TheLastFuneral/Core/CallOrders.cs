using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    readonly NetworkVariable<CallSheet> slip=new();
    CallSheet Run=>slip.Value;
    bool OnDuty=>S.Yard && S.phase==Shift.Active;
    bool InCoach=>OnDuty && Local && Run.Riding(Slot(Local));
    bool DeskOpen=>OnDuty && Run.Desk;
    float callSim,gasUntil,sendAt;
    int throttle,turnInput;
    bool brake;
    readonly float[] useAt=new float[4];
    float shovelUntil;
    const int SpadeLoads=8;
    const float StrokeSeconds=1.04f;
    static Vector3 GraveSite(CallSheet c)=>plots[c.offer.plot];
    static Vector3 WorkSpot(CallSheet c)=>GraveSite(c)+new Vector3(-1.43f,0,-.26f);
    static Vector3 SoilHeap(CallSheet c)=>GraveSite(c)+new Vector3(-2.55f,0,.45f);
    static bool AtWorkSpot(Vector3 p,CallSheet c)=>Mathf.Abs(p.y-1.08f)<.68f && Within(p,WorkSpot(c),1.08f);
    static readonly Vector3 serviceDesk=new(0,0,18.55f);
    static Vector3 Souvenir(CallSheet c)=>c.offer.House+(c.offer.Study?
        new Vector3(-4.21f,3.55f,-1.56f):new Vector3(-4.25f,0,-1.62f));
    static Vector3 LetterAt(CallSheet c)=>c.offer.House+new Vector3(-4.23f,0,2.12f);
    static Vector3 StairFoot(CallSheet c)=>c.offer.House+new Vector3(5.34f,0,-4.75f);
    static Vector3 StairTop(CallSheet c)=>c.offer.House+new Vector3(5.34f,3.55f,4.12f);
    static int NetCount(CallSheet c)=>c.spill>0?2:2+(c.offer.risk>=2?1:0)+(c.offer.risk==4 || c.offer.rule==4?1:0);
    static float OpenTime(CallSheet c)=>1.45f-.108f*c.offer.risk+(c.kit==2?.49f:0);
    static bool CanCollect(CallSheet c)=>c.heirloom==0 && c.spill==0 && c.step>=Duty.Find && c.step<=Duty.Strap;
    static Vector3 DropSpot(CallSheet c)=>c.step==Duty.Lift?c.Tail:c.step==Duty.Chapel?stage:plots[c.offer.plot];
    static bool Within(Vector3 p,Vector3 q,float r=2.72f)=>Distance(p,q)<=r && Clear(p,q);
    void StartCalls(){
        callSim=Time.time;sendAt=gasUntil=0;
        System.Array.Clear(useAt,0,4);
        var c=new CallSheet{seed=UnityEngine.Random.Range(1,99999999),lastHome=-1,lastKind=-1,lastPlot=-1};
#if PARISH_QA
        c.seed=CrewCount()>1?1219:1221;
#endif
        DealNext(ref c);
        slip.Value=c;
    }
    void DealNext(ref CallSheet c){
        int n=c.serial+1;
        c=new CallSheet{seed=c.seed,serial=n,lastHome=c.lastHome,lastKind=c.lastKind,lastPlot=c.lastPlot,
            completed=c.completed,perfect=c.perfect,cash=c.cash,profit=c.profit,night=(n-1)%3==0?0:c.night,
            driver=-1,lead=-1,mate=-1,lastHand=-1,digger=-1,axis=Vector3.forward};
        c.offer=c.Choice(0);
    }
    void Change(ref CallSheet c,Duty step){
        c.step=step;c.clock=c.work=c.hold=c.lean=0;c.lead=c.mate=c.lastHand=-1;c.beat=0;
        c.digger=-1;c.stroke=0;shovelUntil=0;
        gasUntil=0;lastPedals=-1;c.speed=c.helm=c.park=c.tow=0;c.tailLights=0;
        if(step==Duty.Out || step==Duty.Back)c.runDistance=0;
        if(!c.Trip){c.driver=-1;c.riders=0;}
        if(step==Duty.Receipt){
            c.paid=Mathf.Max(35,c.offer.price-c.damage)+(c.damage==0?35:0)+c.rescues*5+c.heirloom*30;
            c.night+=c.paid;c.completed++;if(c.damage==0)c.perfect++;
            int rent=c.serial%3==0?490:0;
            c.profit=c.night-rent;c.cash+=c.paid-rent;
            c.lastHome=c.offer.home;c.lastKind=c.offer.kind;c.lastPlot=c.offer.plot;
        }
#if PARISH_QA
        Debug.Log($"QA CALL {c.serial} {step} seat={c.driver} damage={c.damage} cash={c.cash}");
#endif
    }
    void ErrorFee(ref CallSheet c,int points){
        c.damage+=points;c.slips++;
        CallCueRpc("mistake",-1);
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void CallCueRpc(string sound,int seat){
        if(Application.isBatchMode)return;
        if(sound=="dig"){NightAudio.At("dig",WorkSpot(Run));return;}
        if(sound=="net" && Local && seat==Slot(Local))swingUntil=Time.time+.41f;
        if(sound=="note"){NightAudio.Pipe(seat);return;}
        NightAudio.Play(sound);
    }
    enum OrderKey:byte { Take,Other,Pack,Use,Grip,Special,One,Two,Three,Work,Drive,Letter }
    void RequestCall(OrderKey action,int input=0){
        var c=Run;
        CallRpc(c.seed,c.serial,c.step,c.beat,action,input);
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void CallRpc(int seed,int serial,Duty expected,int beat,OrderKey action,int input,RpcParams rpc=default){
        var c=Run;
        if(!OnDuty || seed!=c.seed || serial!=c.serial || expected!=c.step || beat!=c.beat ||
            !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client))return;
        var actor=client.PlayerObject;int i=Slot(actor);
        if(i<0 || i>=4)return;
        var p=actor.transform.position;
        if(action==OrderKey.Drive){
            if(!c.Trip || c.driver!=i || !c.Riding(i) || input<0 || input>35)return;
            throttle=input%3-1;turnInput=input/3%3-1;brake=input%18>=9;recoveryHeld=input>=18;gasUntil=Time.time+.28f;return;
        }
        if(action==OrderKey.Work){
            if(!c.Earthwork || Role(i)!=Porter || Gear(i)!=Shovel || !AtWorkSpot(p,c))return;
            if(c.digger>=0 && c.digger!=i)return;
            if(c.step==Duty.Fill && c.clock<.55f)return;
            shovelUntil=Time.time+.29f;
            if(c.digger<0){
                c.digger=i;
                slip.Value=c;
            }
            return;
        }
        if(useAt[i]>Time.time)return;
        useAt[i]=Time.time+.13f;
        bool use=action==OrderKey.Use,special=action==OrderKey.Special;
        if(action==OrderKey.Letter && CanCollect(c) && Within(p,LetterAt(c),1.96f)){
            c.heirloom=1;CallCueRpc("paper",i);
        }else if(c.Desk){
            if(i!=0)return;
            if(c.step==Duty.Receipt){
                if(!use)return;
                DealNext(ref c);
            }else if(action==OrderKey.Pack)c.kit=input>=1 && input<=3?input-1:(c.kit+1)%3;
            else if(action==OrderKey.Take || action==OrderKey.Other){
                c.offer=c.Choice(action==OrderKey.Take?0:1);c.yaw=c.offer.House.x>0?90:270;Change(ref c,Duty.Out);
            }else return;
            CallCueRpc("paper",i);
        }else if(c.Trip){
            if(c.Riding(i)){
                if(use && Mathf.Abs(c.speed)<.25f && !c.InBay){
                    c.riders&=~(1<<i);
                    if(c.driver==i){c.driver=-1;gasUntil=0;}
                }else if(special && c.step==Duty.Back && c.timeLeft>0){
                    c.timeLeft=0;c.roadHits++;c.rescues++;
                    c.noise=Mathf.Max(0,c.noise-16);CallCueRpc("lock",i);
                }else if(action==OrderKey.Grip && Role(i)==1 && Mathf.Abs(c.speed)<.25f && c.driver!=i){c.driver=i;gasUntil=0;}
            }else if(use && Mathf.Abs(c.speed)<.55f && Within(p,c.Car,4.25f)){
                c.riders|=1<<i;if(c.driver<0 || Role(i)==1 && Mathf.Abs(c.speed)<.2f){c.driver=i;gasUntil=0;}
                CallCueRpc("accept",i);
            }
        }else if(c.step==Duty.Find && use && Within(p,Souvenir(c))){
            Change(ref c,Duty.Catch);c.patient=c.offer.House;CallCueRpc("knock",i);
        }else if(c.step==Duty.Catch){
            if(special && c.guard<=0 && c.hold<=0 && Within(p,c.patient,Role(i)==3?7.5f:6.25f)){
                // A dive, a pose, a rush toward the voice or a delayed bow.
                c.guard=3.85f;c.span=0;
                c.lure=OpenTime(c)+.56f+(c.offer.kind==7?.41f:0)+(Role(i)==3?.24f:0);
                c.lastHand=i;c.axis=(p-c.patient);c.axis.y=0;c.axis=c.axis.normalized;
                CallCueRpc("bell",i);
            }else if(use && Within(p,c.patient,Role(i)==3?2.94f:2.38f)){
                var to=c.patient-p;to.y=0;
                if(to.magnitude>.62f && Vector3.Dot(actor.transform.forward,to.normalized)<.78f)return;
                CallCueRpc("net",i);useAt[i]=Time.time+.52f;
                if(!CanCatch(c)){
                    ErrorFee(ref c,6);c.hold=1.27f;c.lure=0;c.guard=2.38f;c.span=0;
                }else{
                    c.work+=1;
                    c.lure=0;c.hold=1.25f;c.guard=i==c.lastHand?2.67f:1.82f;c.span=0;
                    if(i!=c.lastHand)c.rescues++;
                    CallCueRpc("lock",i);
                    if(c.work>=NetCount(c)){
                        c.cot=c.patient;c.axis=Vector3.forward;
                        c.guard=0;Change(ref c,Duty.Lift);CallCueRpc("ready",i);
                    }
                }
            }
        }else if(c.Haul){
            if(action==OrderKey.Grip){
                if(i==c.lead){c.lead=c.mate;c.mate=-1;c.axis=-c.axis;}
                else if(i==c.mate)c.mate=-1;
                else if(Within(p,c.cot,2.55f)){
                    if(c.lead<0)c.lead=i;
                    else if(c.mate<0)c.mate=i;
                    CallCueRpc("accept",i);
                }
            }else if(special && Within(p,c.cot,3.4f) && c.guard<=0){
                c.guard=1.8f;if(c.lean>40)c.rescues++;
                c.lean=0;c.hold=1;CallCueRpc("lock",i);
            }else if(use && Within(p,c.cot,3.4f) && Within(c.cot,DropSpot(c),3.55f)){
                c.cot=DropSpot(c);c.axis=Vector3.forward;
                Change(ref c,c.step==Duty.Lift?Duty.Strap:c.step==Duty.Chapel?Duty.Play:Duty.Lower);
                CallCueRpc("drop",i);
            }
        }else if(c.step==Duty.Strap && use && Within(p,c.Tail,3.8f)){
            if(!c.Green){ErrorFee(ref c,5);useAt[i]=Time.time+.34f;}
            else{
                c.beat++;CallCueRpc("lock",i);useAt[i]=Time.time+.44f;
                if(c.beat==2){Change(ref c,Duty.Back);c.noise=0;c.timeLeft=0;}
            }
        }else if(c.step==Duty.Play && Within(p,serviceDesk,3.85f)){
            if(special && c.guard<=0){
                c.guard=Role(i)==0?1.8f:5;c.hold=Role(i)==0?6:2;c.penalty=0;CallCueRpc("bless",i);
            }
            if(action>=OrderKey.One && action<=OrderKey.Three && c.penalty<=0 && !WaitHand(c,i)){
                int key=(int)action-(int)OrderKey.One;
                if(key==c.offer.Note(c.beat) && c.OnBeat){
                    c.beat++;c.lastHand=i;c.span=0;
                    if(c.offer.Wish==Dispatch.Finale.Pose)PhotoCallRpc(i,key);
                    else CallCueRpc("note",key);
                    if(c.beat==c.offer.Beats){Change(ref c,Duty.Dig);CallCueRpc("bless",i);}
                }else{
                    c.beat=c.beat/3*3;c.lastHand=-1;c.penalty=.58f;ErrorFee(ref c,8);
                }
            }
        }else if(c.step==Duty.Lower && Within(p,c.cot,3.25f) && (use || special)){
            int h=c.head+(special?1:0),f=c.foot+(use?1:0);
            if(h>5 || f>5)return;
            if(Mathf.Abs(h-f)>1){ErrorFee(ref c,7);c.head=c.foot=Mathf.Max(0,Mathf.Min(h,f)-1);}
            else{
                c.head=h;c.foot=f;CallCueRpc("creak",i);
                if(h+f==10)Change(ref c,Duty.Fill);
            }
        }
        slip.Value=c;
    }
    float flashAt=-10;
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void PhotoCallRpc(int seat,int key){
        gesture[seat]=key==0?"wave":key==1?"dance":"slip";
        gestureEnd[seat]=Time.time+1.15f;flashAt=Time.time;
        NightAudio.Play("click");
    }
    bool WaitHand(CallSheet c,int i)=>c.lastHand==i && c.span<2.4f && c.hold<=0 && CrewCount()>1;
    static bool CanCatch(CallSheet c)=>c.lure>0 && c.hold<=0 && c.lure<=OpenTime(c) &&
        (c.offer.kind!=4 || c.lure<OpenTime(c)*.81f);
    void HandleCallKeys(Keyboard k){
        if(!OnDuty)return;
        var c=Run;
        if(c.Desk){
            if(k.digit1Key.wasPressedThisFrame)RequestCall(OrderKey.Take);
            if(k.digit2Key.wasPressedThisFrame)RequestCall(OrderKey.Other);
            if(k.qKey.wasPressedThisFrame)RequestCall(OrderKey.Pack);
            if(k.eKey.wasPressedThisFrame)RequestCall(OrderKey.Use);
            return;
        }
        if(k.rKey.wasPressedThisFrame && !c.Trip)RequestCall(OrderKey.Letter);
        if(k.fKey.wasPressedThisFrame)RequestCall(OrderKey.Grip);
        if(k.qKey.wasPressedThisFrame)RequestCall(OrderKey.Special);
        if(k.eKey.wasPressedThisFrame || c.step==Duty.Catch && Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame)RequestCall(OrderKey.Use);
        if(c.step==Duty.Play){
            for(int j=0;j<3;j++)if(k[(Key)((int)Key.Digit1+j)].wasPressedThisFrame)RequestCall((OrderKey)((int)OrderKey.One+j));
        }
        if(c.driver==Slot(Local) && c.Trip){
            int gas=(k.wKey.isPressed || k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed || k.downArrowKey.isPressed?1:0);
            int wheel=(k.dKey.isPressed || k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed || k.leftArrowKey.isPressed?1:0);
            int pedals=gas+1+3*(wheel+1)+(k.spaceKey.isPressed?9:0)+(k.rKey.isPressed?18:0);
            if(lastPedals!=pedals || Time.time>=sendAt){
                lastPedals=pedals;sendAt=Time.time+.065f;RequestCall(OrderKey.Drive,pedals);
            }
            return;
        }
        lastPedals=-1;
        if(Time.time<sendAt)return;
        sendAt=Time.time+.075f;
        if(k.eKey.isPressed && c.Earthwork)RequestCall(OrderKey.Work);
    }
}

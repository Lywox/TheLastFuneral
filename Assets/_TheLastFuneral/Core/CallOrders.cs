using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    readonly NetworkVariable<CallSheet> slip=new();
    CallSheet Run=>slip.Value;
    bool OnDuty=>S.Yard && S.phase==Shift.Active;
    bool InCoach=>OnDuty && Local && Run.Riding(Slot(Local));
    bool DeskOpen=>OnDuty && Run.Desk && (!touring || ledger);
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
    static readonly Vector3 serviceDesk=new(.67f,0,18.57f),bier=new(-1.58f,0,16.73f);
    static Vector3 Souvenir(CallSheet c)=>c.offer.House+(c.offer.Study?
        new Vector3(-4.21f,3.55f,-1.56f):new Vector3(-4.25f,0,-1.62f));
    static Vector3 LetterAt(CallSheet c)=>c.offer.House+new Vector3(-4.23f,0,2.12f);
    static Vector3 StairFoot(CallSheet c)=>c.offer.House+new Vector3(5.34f,0,-4.75f);
    static Vector3 StairTop(CallSheet c)=>c.offer.House+new Vector3(5.34f,3.55f,4.12f);
    static int NetCount(CallSheet c)=>c.spill>0 || c.second>0?2:2+(c.offer.contract==0?1:0)+(c.offer.risk>=2?1:0)+(c.offer.risk==4 || c.offer.rule==4?1:0);
    static float OpenTime(CallSheet c)=>1.45f-.108f*c.offer.risk+(c.kit==2?.49f:0);
    static bool CanCollect(CallSheet c)=>!OnCase(c) && c.heirloom==0 && c.spill==0 && c.step>=Duty.Find && c.step<=Duty.Strap;
    static Vector3 DropSpot(CallSheet c)=>c.step==Duty.Lift?c.Tail:c.step==Duty.Chapel?stage:plots[c.offer.plot];
    static bool Within(Vector3 p,Vector3 q,float r=2.72f)=>Distance(p,q)<=r && Clear(p,q);
    void StartCalls(){
        callSim=Time.time;sendAt=gasUntil=0;
        System.Array.Clear(useAt,0,4);
        var c=new CallSheet{seed=UnityEngine.Random.Range(1,99999999),lastHome=-1,lastKind=-1,lastPlot=-1};
#if PARISH_QA
        c.seed=CrewCount()>1?1219:1221;
#endif
        RestoreBooks(ref c);
        DealNext(ref c);
        slip.Value=c;
    }
    void DealNext(ref CallSheet c){
        int n=c.serial+1;
        c=new CallSheet{seed=c.seed,serial=n,lastHome=c.lastHome,lastKind=c.lastKind,lastPlot=c.lastPlot,
            standing=c.standing,clues=c.clues,equipment=c.equipment,
            completed=c.completed,perfect=c.perfect,cash=c.cash,profit=c.profit,night=(n-1)%3==0?0:c.night,
            driver=-1,lead=-1,lastHand=-1,digger=-1,axis=Vector3.forward};
        c.offer=c.Choice(0);
    }
    void Change(ref CallSheet c,Duty step){
        EndJoke(ref c);
        prayerUntil=0;
        c.step=step;c.clock=c.work=c.hold=c.lean=0;c.lead=c.lastHand=-1;c.beat=0;
        c.digger=-1;c.stroke=0;shovelUntil=0;
        gasUntil=0;lastPedals=-1;c.speed=c.helm=c.park=c.tow=0;c.tailLights=0;
        if(step==Duty.Out || step==Duty.Back)c.runDistance=0;
        if(step==Duty.Catch)c.harried=0;
        if(c.Haul)c.handled=0;
        if(!c.Trip){c.driver=-1;c.riders=0;}
        if(step==Duty.Strap && c.repairs<3 && (c.incident==1 || c.offer.contract==2) && (c.extra&2)==0)c.breakdown=1;
        if(step==Duty.Receipt){
            c.paid=Mathf.Max(35,c.offer.price-c.damage)+(c.damage==0?35:0)+c.rescues*5+c.heirloom*30;
            c.night+=c.paid;c.completed++;if(c.damage==0)c.perfect++;
            int rent=c.serial%3==0?490:0;
            c.profit=c.night-rent;c.cash+=c.paid-rent;
            c.lastHome=c.offer.home;c.lastKind=c.offer.kind;c.lastPlot=c.offer.plot;
            c.standing+=Rating(c);
            if(c.heirloom>0)c.clues=Mathf.Min(8,c.clues+1);
            SaveBooks(c);
            roles.Value=preShiftRoles;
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
        if(sound=="tumble"){
            gesture[seat]="slip";gestureEnd[seat]=Time.time+1.49f;NightAudio.Play("drop");return;
        }
        if(sound=="dig"){NightAudio.At("dig",WorkSpot(Run));return;}
        if(sound=="net" && Local && seat==Slot(Local))swingUntil=Time.time+.41f;
        NightAudio.Play(sound);
    }
    enum OrderKey:byte { Take,Other,Pack,Use,Grip,Special,One,Two,Three,Work,Drive,Letter,Pray,Buy,Joke,Cover }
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
        if(action==OrderKey.Cover){
            if(i==0)CoverVacancy(c);
            return;
        }
        if(action==OrderKey.Joke){
            JokeInput(ref c,i,p,input);
            slip.Value=c;
            return;
        }
        if(c.friend==i+1)return;
        // Only boarding and leaving are public. Validate the sender before any cooldown or penalty.
        if(action==OrderKey.Letter && ExtraWork(c,Role(i),out var station,out _,out int bit)){
            if(Within(p,station,2.75f)){
                c.extra|=bit;c.rescues+=3;
                if(bit==2)c.breakdown=0;
                slip.Value=c;CallCueRpc("ready",i);
            }
            return;
        }
        if(!c.Desk && !(c.Trip && action==OrderKey.Use) && Role(i)!=JobFor(c))return;
        if(action==OrderKey.Pray){
            if(c.step==Duty.Committal && Role(i)==0 && AtGraveside(p,c)){
                prayerUntil=Time.time+.31f;
                return;
            }
            if(c.step==Duty.Play && PrayerHold(c) && AtPrayer(p,c))prayerUntil=Time.time+.31f;
            return;
        }
        if(action==OrderKey.Drive){
            if(!c.Trip || Role(i)!=1 || c.driver!=i || !c.Riding(i) || input<0 || input>35)return;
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
        if(action==OrderKey.Letter && Role(i)==3 && CanCollect(c) && Within(p,LetterAt(c),1.96f)){
            c.heirloom=1;if(c.incident==7)c.rescues+=5;CallCueRpc("paper",i);
        }else if(c.Desk){
            if(i!=0)return;
            if(c.step==Duty.Receipt){
                if(!use)return;
                DealNext(ref c);
            }else if(action==OrderKey.Buy){
                if(!Purchase(ref c,input))return;
            }else if(action==OrderKey.Pack)c.kit=input>=1 && input<=3?input-1:(c.kit+1)%3;
            else if(action==OrderKey.Take || action==OrderKey.Other){
                c.offer=c.Choice(action==OrderKey.Take?0:1);c.incident=(c.seed/3+c.serial*7+c.offer.rule)%9;c.yaw=c.offer.House.x>0?90:270;Change(ref c,Duty.Out);
            }else return;
            CallCueRpc("paper",i);
        }else if(c.Trip){
            if(c.Riding(i)){
                if(use && Mathf.Abs(c.speed)<.25f && !c.InBay){
                    c.riders&=~(1<<i);
                    if(c.driver==i){c.driver=-1;gasUntil=0;}
                }else if(special && Role(i)==1 && c.step==Duty.Back && c.timeLeft>0){
                    c.timeLeft=0;c.roadHits++;c.rescues++;
                    c.noise=Mathf.Max(0,c.noise-16);CallCueRpc("lock",i);
                }else if(action==OrderKey.Grip && Role(i)==1 && Mathf.Abs(c.speed)<.25f && c.driver!=i){c.driver=i;gasUntil=0;}
            }else if(use && Mathf.Abs(c.speed)<.55f && Within(p,c.Car,4.25f)){
                c.riders|=1<<i;if(Role(i)==1 && Mathf.Abs(c.speed)<.55f){c.driver=i;gasUntil=0;}
                CallCueRpc("accept",i);
            }
        }else if(OnCase(c)){
            CaseInput(ref c,i,p,action);
        }else if(c.step==Duty.Find && use && Within(p,Souvenir(c))){
            if(c.incident==6 && c.clock<=65)c.rescues+=6;
            Change(ref c,Duty.Catch);c.patient=c.offer.House;CallCueRpc("knock",i);
        }else if(c.step==Duty.Catch){
            if(Role(i)!=3 || Gear(i)!=3)return;
            if(special && c.guard<=0 && c.hold<=0 && Within(p,c.patient,LureRange(c))){
                // A dive, a pose, a rush toward the voice or a delayed bow.
                c.guard=3.85f;c.span=0;
                c.lure=OpenTime(c)+.56f+(c.offer.nature==4?.8f:0)+(c.offer.kind==7?.41f:0)+.24f;
                c.lastHand=i;c.axis=(p-c.patient);c.axis.y=0;c.axis=c.axis.normalized;
                CallCueRpc("bell",i);
            }else if(use && Within(p,c.patient,2.94f)){
                var to=c.patient-p;to.y=0;
                if(to.magnitude>.62f && Vector3.Dot(actor.transform.forward,to.normalized)<.78f)return;
                CallCueRpc("net",i);useAt[i]=Time.time+.52f;
                if(!CanCatch(c)){
                    ErrorFee(ref c,6);c.hold=1.27f;c.lure=0;c.guard=2.38f;c.span=0;
                }else{
                    c.work+=1;c.harried=0;
                    c.lure=0;c.hold=1.25f;c.guard=i==c.lastHand?2.67f:1.82f;c.span=0;
                    if(i!=c.lastHand)c.rescues++;
                    CallCueRpc("lock",i);
                    c.casts++;
                    if(c.work>=NetCount(c)){
                        if(c.offer.contract is 3 or 10 && c.second==0 && c.spill==0){
                            c.second=1;c.work=0;c.beat++;c.guard=1.6f;
                            c.patient=c.offer.House+Vector3.forward*3.66f;
                            c.offer.nature=(c.offer.nature+5)%10;
                            CallCueRpc("knock",i);slip.Value=c;return;
                        }
                        c.cot=c.patient;c.axis=Vector3.forward;
                        c.guard=0;Change(ref c,Duty.Lift);CallCueRpc("ready",i);
                    }
                }
            }
        }else if(c.Haul){
            if(Role(i)!=Porter)return;
            if(c.breakdown==2){
                if(special && Within(p,c.cot,3.15f)){
                    c.breakdown=0;c.lean=0;c.hold=2;CallCueRpc("lock",i);
                }
                slip.Value=c;return;
            }
            if(action==OrderKey.Grip){
                if(i==c.lead)c.lead=-1;
                else if(Within(p,c.cot,2.55f)){
                    if(c.lead<0){c.lead=i;c.handled=1;}
                    else return;
                    CallCueRpc("accept",i);
                }
            }else if(special && Within(p,c.cot,3.4f) && c.guard<=0){
                c.guard=1.8f;if(c.lean>40)c.rescues++;
                c.lean=0;c.hold=1;CallCueRpc("lock",i);
            }else if(use && c.handled!=0 && Within(p,c.cot,3.4f) && Within(c.cot,DropSpot(c),3.55f)){
                c.cot=c.step==Duty.Chapel?bier:DropSpot(c);c.axis=Vector3.forward;
                Change(ref c,c.step==Duty.Lift?Duty.Strap:c.step==Duty.Chapel?Duty.Play:Duty.Lower);
                CallCueRpc("drop",i);
            }
        }else if(c.step==Duty.Strap && c.breakdown>0){
            if(use && Within(p,c.Car+c.Facing*2.45f,2.51f)){
                c.repairs++;c.beat++;useAt[i]=Time.time+.42f;CallCueRpc("lock",i);
                if(c.repairs==3){c.breakdown=c.beat=0;c.rescues++;}
            }
        }else if(c.step==Duty.Strap && use && Within(p,c.Tail,3.8f)){
            if(!c.Green){ErrorFee(ref c,5);useAt[i]=Time.time+.34f;}
            else{
                c.beat++;CallCueRpc("lock",i);useAt[i]=Time.time+.44f;
                if(c.beat==2){Change(ref c,Duty.Back);c.noise=0;c.timeLeft=0;}
            }
        }else if(c.step==Duty.Play){
            Pray(ref c,p,i,action);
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
    static bool CanCatch(CallSheet c)=>c.lure>0 && c.hold<=0 && c.lure<=OpenTime(c) &&
        (c.offer.kind!=4 || c.lure<OpenTime(c)*.81f);
    void HandleCallKeys(Keyboard k){
        if(!OnDuty)return;
        var c=Run;
        if(c.Desk){
            if(OfficeKeys(k,c))return;
            if(k.digit1Key.wasPressedThisFrame)RequestCall(OrderKey.Take);
            if(k.digit2Key.wasPressedThisFrame)RequestCall(OrderKey.Other);
            if(k.qKey.wasPressedThisFrame)RequestCall(OrderKey.Pack);
            if(k.eKey.wasPressedThisFrame)RequestCall(OrderKey.Use);
            return;
        }
        if(k.f5Key.wasPressedThisFrame && IsServer && Vacant(c)){RequestCall(OrderKey.Cover);return;}
        if(k.rKey.wasPressedThisFrame && !c.Trip)RequestCall(OrderKey.Letter);
        if(k.fKey.wasPressedThisFrame){
            if(BreakTime(c))RequestCall(OrderKey.Joke,Act(Slot(Local))==3 && Within(Local.transform.position,c.Tail,2.08f)?1:0);
            else RequestCall(OrderKey.Grip);
        }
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
        if(k.eKey.isPressed && (c.step==Duty.Committal || c.step==Duty.Play && PrayerHold(c)))RequestCall(OrderKey.Pray);
        if(k.eKey.isPressed && c.Earthwork)RequestCall(OrderKey.Work);
    }
}

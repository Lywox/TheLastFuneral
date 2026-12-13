#if PARISH_QA
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public partial class Funeral {
    IEnumerator CallsSolo(){
        pad=InputSystem.AddDevice<Keyboard>();
        if(Mouse.current==null)InputSystem.AddDevice<Mouse>();
        yield return null;yield return Proof("HouseMenu");Connect(true);
        yield return ExpectPact(()=>Local && Slot(Local)==0,"solo connection");
        yield return new WaitForSeconds(1.2f);yield return Proof("HouseLobby");CheckDrive();Begin();
        yield return CallsTest(0,1);
    }
    IEnumerator Proof(string frame){
        if(Application.isBatchMode || Run.serial>1)yield break;
        yield return new WaitForSeconds(.25f);NightShot(frame);
        yield return new WaitForSeconds(.28f);
    }
    // Steer with the same buttons a human has. No transform or arrival writes.
    static void Pilot(CallSheet c,out int pedal,out int steering,out bool braking){
        float dist=Distance(c.Car,c.Parking);
        Vector3 aim=HearseDrive.Ahead(c,4.12f)-c.Car;
        float turn=Mathf.DeltaAngle(c.yaw,HearseDrive.Bearing(aim))-c.helm*.19f;
        steering=turn>4?1:turn< -4?-1:0;
        braking=dist<1.75f+c.speed*c.speed/27;
        pedal=braking || c.speed>4.15f?0:1;
    }
    void CheckDrive(){
        var c=new CallSheet{step=Duty.Out,yaw=90};
        for(int j=0;j<50;j++)HearseDrive.Integrate(ref c,1,0,false,.02f);
        if(c.speed<3 || c.Car.x<1)throw new Exception("Throttle");
        for(int j=0;j<28;j++)HearseDrive.Integrate(ref c,0,0,true,.02f);
        if(c.speed!=0)throw new Exception("Braking");
        for(int j=0;j<43;j++)HearseDrive.Integrate(ref c,-1,1,false,.02f);
        if(c.speed>=-1 || c.yaw>=89)throw new Exception("Reverse lock");
        c=new CallSheet{step=Duty.Out,point=new Vector3(4,0,5)};
        bool hit=false;
        for(int j=0;j<145;j++)if(HearseDrive.Integrate(ref c,1,0,false,.02f)>0){hit=true;break;}
        if(!hit || c.point.z>=12 || c.speed!=0)throw new Exception("Chapel wall collision "+c.Car);
        float stopZ=c.Car.z;
        for(int j=0;j<55;j++)HearseDrive.Integrate(ref c,-1,0,false,.02f);
        if(c.Car.z>stopZ-.5f)throw new Exception("Reverse from wall");
        Debug.Log("QA STEER BRAKE REVERSE COLLISION PASS");
        for(int h=0;h<Dispatch.Homes.Length;h++){
            c=new CallSheet{offer=new Dispatch.Offer{home=h},step=Duty.Out,yaw=Dispatch.Homes[h].x<0?270:90};
            foreach(var leg in new[]{Duty.Out,Duty.Back}){
                c.step=leg;
                if(leg==Duty.Back && !HearseDrive.Straighten(ref c))throw new Exception("Turnaround "+h);
                for(int j=0;j<1050 && (!c.InBay || c.speed>.1f);j++){
                    Pilot(c,out int gas,out int steer,out bool brakeNow);
                    for(int n=0;n<3;n++)HearseDrive.Integrate(ref c,gas,steer,brakeNow,.02f);
                }
                if(!c.InBay || c.speed>.1f)throw new Exception($"Route {h} {leg} stalled at {c.Car} yaw {c.yaw}");
            }
        }
        Debug.Log("QA ALL 32 LEGS PASS");
    }
    IEnumerator RoadTrial(int seat,int crew,Duty section){
        yield return ExpectPact(()=>Run.step==section,"boarding "+section,105);
        yield return Visit(ExitPoint(Run.Car,Vector3.Cross(Vector3.up,Run.Facing),Run.Facing,seat%2==0?-1:1,seat)-Vector3.up*1.1f);
        yield return Tap(Key.E,.36f);
        yield return ExpectPact(()=>Run.Riding(seat),"board "+seat);
        yield return ExpectPact(()=>Run.riders==(1<<crew)-1,"all passengers");
        if(seat==0)Debug.Log("QA ALL ABOARD "+Run.riders);
        yield return new WaitForSeconds(.56f);
        if(section==Duty.Back && Run.driver==seat){
            int old=Run.realign;
            Keys(Key.R);yield return ExpectPact(()=>Run.realign!=old,"turn around",5);Keys();
            yield return new WaitForSeconds(.18f);
        }
        float deadline=Time.time+75,nextInfo=0;
        bool shot=false,corner=false;
        while(Run.step==section && Time.time<deadline){
            if(Run.driver==seat){
                Pilot(Run,out int gas,out int steer,out bool brakeNow);
                if(brakeNow)Keys(Key.Space);
                else if(steer==0){if(gas==1)Keys(Key.W);else Keys();}
                else if(gas==1)Keys(Key.W,steer==1?Key.D:Key.A);
                else Keys(steer==1?Key.D:Key.A);
                if(Time.time>=nextInfo){
                    Debug.Log($"QA WHEEL {Run.step} at={Run.Car} yaw={Run.yaw:0.0} gas={gas} steer={steer} speed={Run.speed:0.0}");
                    nextInfo=Time.time+1;
                }
            }
            if(Run.timeLeft>0 && (seat==2 || crew==1))RequestCall(OrderKey.Special);
            if(seat==0 && Run.clock>4 && !shot && Run.serial==1){
                NightShot(section==Duty.Out?"Outbound":"Load");shot=true;
            }
            if(seat==0 && Mathf.Abs(Run.helm)>31 && !corner && Run.serial==1){
                NightShot(section==Duty.Out?"Bend":"ReturnBend");corner=true;
            }
            yield return null;
        }
        Keys();
        if(Run.step==section)throw new Exception("Stalled on route "+Run.Car);
        if(Run.step!=(section==Duty.Out?Duty.Find:Duty.Chapel))throw new Exception("Unexpected arrival "+Run.step);
        Debug.Log("QA PARK PASS "+section+" at "+Run.Car);
        yield return new WaitForSeconds(.32f);
    }
    IEnumerator PushTrial(Duty job){
        yield return Visit(Run.cot+Vector3.back*.71f);
        yield return Tap(Key.F,.29f);
        yield return ExpectPact(()=>Run.lead==0,"take handle "+job);
        if(job==Duty.Lift && CrewCount()>1){
            yield return ExpectPact(()=>Run.mate==1,"second grip");
            yield return ExpectPact(()=>Run.mate<0,"release grip");
            Debug.Log("QA TWO HANDLES PASS");
        }
        var target=DropSpot(Run);
        if(job==Duty.Lift){
            var a=Run.offer;
            yield return Walk(a.House,.57f,true);
            yield return Walk(new Vector3(a.House.x,0,a.Lane),.6f,true);
        }
        if(job==Duty.Chapel)yield return Walk(new Vector3(0,0,5),.61f,true);
        if(job==Duty.Grave){
            var route=CemeteryWalk(Run.offer.plot);
            for(int j=1;j<route.Length-1;j++)yield return Walk(route[j],.48f,true);
            yield return Walk(target+Vector3.back*1.46f,.44f,true);
        }else yield return Walk(target,.74f,true);
        // Setting a stretcher down in the loading area is legal. Test delivery with the
        // grip released as well as delivery by a carrier. Never skip the server checks.
        if(Run.serial==6 && job==Duty.Lift && Run.lead==0)yield return Tap(Key.F,.3f);
        if(!Within(Run.cot,target,3.55f) || !Within(Local.transform.position,Run.cot,3.4f))
            throw new Exception($"Failed to haul {job} at {Run.cot} to {target}, lead {Run.lead}");
        if(Run.lead<0)Debug.Log("QA DELIVER FROM REST "+job);
        if(job==Duty.Chapel)yield return Proof("Service");
        yield return Tap(Key.E,.27f);
        if(Run.step==job)throw new Exception("Failed to deliver "+job);
    }
    IEnumerator CallsTest(int seat,int crew){
        bool solo=crew==1;
        if(solo)Time.timeScale=Application.isBatchMode?3:1.5f;
        yield return new WaitForSeconds(1.2f);
        for(int call=1;call<=(solo && Array.IndexOf(Environment.GetCommandLineArgs(),"-callsQuick")<0?6:1);call++){
            if(seat==0){
                yield return Proof("Dispatch");
                yield return Tap(call%2==1?Key.Digit1:Key.Digit2,.33f);
            }
            yield return RoadTrial(seat,crew,Duty.Out);
            if(seat==0){
                if(Run.step!=Duty.Find)throw new Exception("No arrival");
                yield return Visit(Run.offer.House+Vector3.back*2.47f);
                yield return Proof("Inside");
                if(call==1 && !Application.isBatchMode){Keys(Key.M);yield return Proof("Atlas");Keys();}
                yield return Visit(LetterAt(Run)+Vector3.back*.39f);
                yield return Tap(Key.R,.23f);
                if(Run.heirloom!=1)throw new Exception("Missing letter");
                if(Run.offer.Study){
                    var floor=Souvenir(Run)-Vector3.up*3.55f;
                    if(Within(floor, Souvenir(Run)))throw new Exception("Reach through ceiling");
                    yield return Visit(StairFoot(Run));
                    yield return Proof("Stair");
                    yield return Walk(StairTop(Run),.48f,true);
                    if(Local.transform.position.y<4)throw new Exception("Blocked stair "+Local.transform.position);
                    yield return Walk(Run.offer.House+new Vector3(0,3.55f,4.12f),.5f,true);
                    yield return Walk(Run.offer.House+Vector3.up*3.55f,.5f,true);
                    yield return Walk(Run.offer.House+new Vector3(-4.23f,3.55f,0),.56f,true);
                    if(!Within(Local.transform.position,Souvenir(Run)))throw new Exception("Study path "+Local.transform.position);
                    Debug.Log("QA STAIR AND STUDY PASS");
                    yield return Proof("Study");
                }else yield return Visit(Souvenir(Run)+Vector3.back*.39f);
                yield return Tap(Key.E,.25f);
                if(Run.step!=Duty.Catch)throw new Exception("No keepsake");
                if(Run.offer.Study){
                    yield return Walk(Run.offer.House+Vector3.up*3.55f,.48f,true);
                    yield return Walk(Run.offer.House+new Vector3(0,3.55f,4.12f),.43f,true);
                    yield return Walk(StairTop(Run),.48f,true);
                    yield return Walk(StairFoot(Run),.48f,true);
                    if(Local.transform.position.y>1.55f || Distance(Local.transform.position,StairFoot(Run))>.65f)
                        throw new Exception("Stair descent "+Local.transform.position);
                    Debug.Log("QA STAIR DESCENT PASS");
                }
                yield return Visit(Run.offer.House+Vector3.back*2.44f);
                yield return Proof("Lure");
                if(call==1 && !Application.isBatchMode){Keys(Key.Tab);yield return Proof("Ledger");Keys();}
                if(call==1){
                    // Cast within arm's reach before offering the lure.
                    var motor=Local.GetComponent<CharacterController>();
                    motor.enabled=false;Local.transform.position=Run.patient+Vector3.up*1.1f;motor.enabled=true;
                    int damage=Run.damage;
                    RequestCall(OrderKey.Use);
                    yield return new WaitForSeconds(.2f);
                    if(Run.damage!=damage+6 || Run.work!=0 || Run.guard<=0)throw new Exception("Early cast accepted");
                    Debug.Log("QA EARLY CAST PENALTY PASS");
                }
                int needed=NetCount(Run);
                for(int i=0;i<needed && Run.step==Duty.Catch;i++){
                    yield return ExpectPact(()=>Run.guard<=0 && Run.hold<=0,"recharge");
                    yield return Visit(Run.offer.House+Vector3.back*.12f);
                    yield return Tap(Key.Q,.17f);
                    if(CanCatch(Run))throw new Exception("No windup");
                    yield return ExpectPact(()=>CanCatch(Run),"catch window");
                    yield return Visit(Run.patient+Vector3.back*.43f);
                    yield return Tap(Key.E,.25f);
                    if(i+1<needed && (Run.step!=Duty.Catch || Run.work!=i+1 || Run.guard<=0 || CanCatch(Run)))
                        throw new Exception("Cast count or cooldown "+Run.work);
                }
                Debug.Log("QA NET PASSES "+needed);
                if(Run.step!=Duty.Lift)throw new Exception("No catch");
                yield return Visit(Run.cot+Vector3.back*2.94f);
                yield return Proof("Bed");
                yield return PushTrial(Duty.Lift);
                yield return Proof("Strap");
                while(Run.step==Duty.Strap){
                    yield return ExpectPact(()=>Run.Green && Mathf.Abs(Run.Needle-.5f)<.1f,"needle");
                    yield return Tap(Key.E,.54f);
                }
            }
            if(seat==1){
                yield return ExpectPact(()=>Run.step==Duty.Lift && Run.lead==0,"porter",62);
                yield return Visit(Run.cot+Vector3.forward*.86f);
                yield return Tap(Key.F,.62f);yield return Tap(Key.F,.29f);
                yield return Visit(Run.Car+Vector3.right*2);
            }
            yield return RoadTrial(seat,crew,Duty.Back);
            if(seat==0){
                yield return PushTrial(Duty.Chapel);
                yield return Visit(stage+Vector3.back*.67f);
                yield return Proof("Organ");
                RequestCall((OrderKey)((int)OrderKey.One+(Run.offer.Note(0)+1)%3));
                yield return new WaitForSeconds(.85f);
                if(Run.damage<8 || Run.beat!=0)throw new Exception("Missed key did not register");
                Debug.Log("QA WRONG NOTE PASS");
            }else{
                yield return ExpectPact(()=>Run.step==Duty.Play,"service",50);
                yield return Visit(stage+Vector3.right*seat*.46f);
            }
            float limit=Time.time+25;
            while(Run.step==Duty.Play && Time.time<limit){
                if(seat==Run.beat%crew && Run.OnBeat)yield return Tap((Key)((int)Key.Digit1+Run.offer.Note(Run.beat)),.28f);
                else yield return null;
            }
            yield return ExpectPact(()=>Run.step==Duty.Dig,"dig before delivery",55);
            bool porter=Role(seat)==Porter;
            if(solo && !porter)throw new Exception("Solo porter missing");
            if(seat==0){
                yield return Tap(Key.F,.25f);
                if(Run.lead>=0 || Run.cot!=stage)throw new Exception("Early coffin pickup");
            }
            if(!porter){
                yield return Visit(WorkSpot(Run));
                GearRpc(Shovel);
                yield return Tap(Key.Digit3,.38f);
                RequestCall(OrderKey.Work);
                if(Gear(seat)==Shovel || Run.digger==seat)throw new Exception("Shovel access");
                yield return Visit(stage+Vector3.right*seat*.52f);
                Debug.Log("QA SHOVEL DENIED seat="+seat);
            }else{
                if(!solo)yield return new WaitForSeconds(2.5f);
                yield return Visit(WorkSpot(Run));
                yield return Tap(Key.Digit1,.34f);
                Keys(Key.E);yield return new WaitForSeconds(1.24f);Keys();
                if(Run.digger>=0 || Run.work>0 || Gear(seat)==Shovel)throw new Exception("Dug without shovel");
                Debug.Log("QA DIG FIRST AND TOOL GATE PASS");
                yield return Tap(Key.Digit3,.34f);
                if(Gear(seat)!=Shovel)throw new Exception("Cannot equip shovel");
                yield return Tap(Key.G,.31f);
                if(Rack(seat).Value.w>0)throw new Exception("Duplicate shovel");
                Keys(Key.E);
                yield return ExpectPact(()=>Run.digger==seat && Run.work>=1,"first load",5);
                Keys();
                yield return ExpectPact(()=>Run.digger<0,"release shovel",4);
                if(Run.work!=1)throw new Exception("Interrupted stroke counted");
                Keys(Key.E);
                yield return ExpectPact(()=>Run.work>=5 && Run.stroke>.72f,"dig motion");
                NightShot("Digging");
            }
            yield return ExpectPact(()=>Run.step==Duty.Grave,"ready for coffin",30);Keys();
            if(Run.cot!=stage)throw new Exception("Coffin left chapel");
            if(seat==0){
                yield return Proof("EmptyPlot");
                yield return PushTrial(Duty.Grave);
                yield return ExpectPact(()=>Run.step==Duty.Lower,"coffin over plot");
                yield return Proof("Lower");
                for(int j=0;j<10;j++)yield return Tap(j%2==0?Key.Q:Key.E,.23f);
            }
            yield return ExpectPact(()=>Run.step==Duty.Fill,"lower before filling",100);
            if(porter){
                yield return Visit(WorkSpot(Run));
                yield return Proof("Lowered");
                yield return Tap(Key.Digit2,.34f);
                Keys(Key.E);yield return new WaitForSeconds(1.18f);Keys();
                if(Run.digger>=0 || Run.work>0)throw new Exception("Filled without shovel");
                yield return Tap(Key.Digit3,.31f);
                Keys(Key.E);
                yield return ExpectPact(()=>Run.work>=3 && Run.stroke>.72f,"fill motion");
                NightShot("ReturningSoil");
            }
            yield return ExpectPact(()=>Run.step==Duty.Receipt,"fill",32);Keys();
            Debug.Log("QA LOWER AND BACKFILL PASS seat="+seat);
            if(seat==0){
                yield return Proof("Receipt");
                int money=Run.cash;
                RequestCall(OrderKey.Work);
                yield return new WaitForSeconds(.87f);
                if(Run.completed!=call || Run.cash!=money)throw new Exception("Repeat payment");
                yield return Tap(Key.E,.42f);
            }
            yield return ExpectPact(()=>Run.step==Duty.Phone && Run.serial==call+1,"next call");
            Debug.Log($"QA CALL PASS {call} seat={seat} total={Run.cash} next={Run.serial}");
        }
        if(seat==0){yield return new WaitForSeconds(.64f);ReturnToLobby();}
        yield return ExpectPact(()=>LobbyOpen,"lobby");
        Debug.Log("QA HOUSE CALLS PASS seat="+seat);
        yield return new WaitForSeconds(seat==0?1.2f:.23f);Application.Quit();
    }
}
#endif

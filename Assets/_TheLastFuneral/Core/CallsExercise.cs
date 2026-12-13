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
        yield return new WaitForSeconds(1.2f);yield return Proof("HouseLobby");CheckDrive();CheckCompany();Begin();
        yield return CallsTest(0,1);
    }
    void CheckCompany(){
        var seen=new System.Collections.Generic.HashSet<int>();
        for(int n=1;n<=30;n++){
            var a=Dispatch.Deal(183,n,0,-1,-1,-1);
            var b=Dispatch.Deal(183,n,1,-1,-1,-1);
            if(a.contract==b.contract || a.nature==b.nature)throw new Exception("Repeated offer");
            seen.Add(a.contract);
        }
        if(seen.Count!=15)throw new Exception("Incomplete set");
        var books=new CallSheet{cash=500,standing=0};
        if(Purchase(ref books,0) || !Purchase(ref books,3) || Purchase(ref books,3) || books.cash!=390)
            throw new Exception("Upgrade check");
        for(int k=0;k<15;k++){
            for(int h=0;h<Dispatch.Homes.Length;h++){
                var test=new CallSheet{step=Duty.Find,offer=new Dispatch.Offer{home=h,contract=k},yaw=90};
                test.point=test.Parking;
                for(;OnCase(test);test.errand++){
                    var p=CaseStop(test);
                    if(JobFor(test)<0 || JobFor(test)>3 || !Within(p,p+Vector3.back*.24f,1.7f))
                        throw new Exception("Inaccessible objective "+k+" house "+h+" step "+test.errand+" "+p);
                }
            }
        }
        Debug.Log("QA CONTRACT MATRIX PASS 15 x 24 and upgrade checks");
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
                for(int j=0;j<4300 && (!c.InBay || c.speed>.1f);j++){
                    Pilot(c,out int gas,out int steer,out bool brakeNow);
                    for(int n=0;n<3;n++)HearseDrive.Integrate(ref c,gas,steer,brakeNow,.02f);
                }
                if(!c.InBay || c.speed>.1f)throw new Exception($"Route {h} {leg} stalled at {c.Car} yaw {c.yaw}");
            }
        }
        Debug.Log("QA ALL 48 LEGS PASS");
    }
    IEnumerator RoadTrial(int seat,int crew,Duty section){
        yield return ExpectPact(()=>Run.step==section,"boarding "+section,105);
        yield return StaffVacancy(seat);
        yield return Visit(ExitPoint(Run.Car,Vector3.Cross(Vector3.up,Run.Facing),Run.Facing,seat%2==0?-1:1,seat)-Vector3.up*1.1f);
        yield return Tap(Key.E,.36f);
        yield return ExpectPact(()=>Run.Riding(seat),"board "+seat);
        yield return ExpectPact(()=>Run.riders==(1<<crew)-1,"all passengers");
        if(Role(Run.driver)!=1)throw new Exception("Passenger promoted");
        if(seat==0)Debug.Log("QA ALL ABOARD "+Run.riders);
        yield return new WaitForSeconds(.56f);
        if(section==Duty.Back && Run.driver==seat){
            int old=Run.realign;
            Keys(Key.R);yield return ExpectPact(()=>Run.realign!=old,"turn around",5);Keys();
            yield return new WaitForSeconds(.18f);
        }
        float deadline=Time.time+248,nextInfo=0;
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
            if(Run.timeLeft>0 && Run.driver==seat)RequestCall(OrderKey.Special);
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
        yield return ExpectPact(()=>Run.lead==Slot(Local),"take handle "+job);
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
        if(Run.serial==6 && job==Duty.Lift && Run.lead==Slot(Local))yield return Tap(Key.F,.3f);
        if(!Within(Run.cot,target,3.55f) || !Within(Local.transform.position,Run.cot,3.4f))
            throw new Exception($"Failed to haul {job} at {Run.cot} to {target}, lead {Run.lead}");
        if(Run.lead<0)Debug.Log("QA DELIVER FROM REST "+job);
        if(job==Duty.Chapel)yield return Proof("Service");
        yield return Tap(Key.E,.27f);
        if(Run.step==job)throw new Exception("Failed to deliver "+job);
    }
    IEnumerator StaffVacancy(int seat){
        if(!Vacant(Run))yield break;
        if(seat==0)yield return Tap(Key.F5,.25f);
        yield return ExpectPact(()=>!Vacant(Run),"claim vacant role");
    }
    // Start the focused multiplayer check at the last straight before the church.
    IEnumerator EscapeDrill(int seat){
        if(IsServer){
            var c=Run;
            c.offer.home=0;c.offer.nature=9;c.point=new Vector3(-9,0,0);c.yaw=90;
            Change(ref c,Duty.Back);slip.Value=c;
        }
        yield return ExpectPact(()=>Run.step==Duty.Back,"return");
        int initial=Role(seat);
        GearRpc((initial+1)%4);
        RequestCall(OrderKey.Cover);
        yield return Visit(Run.Car+Vector3.back*1.78f);
        if(Gear(seat)!=initial || Role(seat)!=initial)throw new Exception("Role or tool takeover");
        if(initial==1)yield return new WaitForSeconds(1.4f);
        yield return Tap(Key.E,.26f);
        if(initial!=1){
            RequestCall(OrderKey.Drive,5);
            yield return new WaitForSeconds(.4f);
            if(Run.driver==seat || Run.speed!=0)throw new Exception("Passenger at wheel");
        }
        yield return ExpectPact(()=>Run.riders==15,"four occupants");
        yield return new WaitForSeconds(.45f);
        if(Run.driver!=OwnerOf(1))throw new Exception("Wrong driver");
        for(int j=0;j<4;j++){
            var spot=SeatCentre(Run.Car,Run.Facing,CoachPlace(Role(j)));
            if(!Seat(j) || Vector3.Distance(spot,Seat(j).transform.position)>.34f)throw new Exception("Seat "+j+" expected "+spot+" actual "+Seat(j).transform.position);
        }
        Debug.Log("QA FOUR FIXED SEATS PASS "+seat);
        if(IsServer){
            yield return new WaitForSeconds(.7f);
            var c=Run;c.noise=105;slip.Value=c;
        }
        yield return ExpectPact(()=>Run.step==Duty.Catch && Run.spill==1,"escape");
        yield return Visit(Run.escapeOrigin);
        if(initial!=3){
            RequestCall(OrderKey.Special);
            yield return new WaitForSeconds(.38f);
            if(Run.lure>0 || Run.work>0)throw new Exception("Stolen net");
            Debug.Log("QA NET DENIED "+seat);
        }else{
            yield return new WaitForSeconds(1.4f);
            for(int j=0;j<2;j++){
                yield return ExpectPact(()=>Run.guard<=0 && Run.hold<=0,"lure recharge");
                yield return Tap(Key.Q,.18f);
                yield return ExpectPact(()=>CanCatch(Run),"escape window");
                yield return Visit(Run.patient);
                yield return Tap(Key.E,.32f);
            }
        }
        yield return ExpectPact(()=>Run.step==Duty.Lift,"recapture",30);
        yield return Visit(Run.cot);
        if(initial!=Porter){
            RequestCall(OrderKey.Grip);
            yield return new WaitForSeconds(.35f);
            RequestCall(OrderKey.Use);
            yield return new WaitForSeconds(.4f);
            if(Run.step!=Duty.Lift || Run.handled!=0)throw new Exception("Stolen cargo");
            Debug.Log("QA GRIP DENIED seat="+seat);
        }else{
            yield return new WaitForSeconds(1.65f);
            yield return Tap(Key.F,.32f);
            if(Run.lead!=seat)throw new Exception("Lost handle");
            yield return Walk(Run.Tail,.5f,true);
            yield return Tap(Key.E,.35f);
        }
        yield return ExpectPact(()=>Run.step==Duty.Strap,"porter reload",20);
        Debug.Log("QA ROADSIDE RELOAD PASS "+seat);
    }
    IEnumerator CallsTest(int seat,int crew){
        bool solo=crew==1;
        bool drill=crew==4 && Array.IndexOf(Environment.GetCommandLineArgs(),"-posts")>=0;
        if(solo)Time.timeScale=Application.isBatchMode?3:1.5f;
        yield return new WaitForSeconds(1.2f);
        for(int call=1;call<=(solo && Array.IndexOf(Environment.GetCommandLineArgs(),"-callsQuick")<0?6:1);call++){
            if(drill){
                yield return EscapeDrill(seat);
            }else{
            if(seat==0){
                if(call==1){
                    yield return Tap(Key.U,.27f);yield return Proof("Books");
                    if(!ledger)throw new Exception("Company books");
                    yield return Tap(Key.U,.23f);
                    yield return Tap(Key.H,.34f);
                    if(!touring || DeskOpen)throw new Exception("Office");
                    yield return Proof("Office");yield return Tap(Key.H,.31f);
                    if(touring || !DeskOpen)throw new Exception("Leave office");
                }
                yield return Proof("Dispatch");
                yield return Tap(call%2==1?Key.Digit1:Key.Digit2,.33f);
            }
            yield return RoadTrial(seat,crew,Duty.Out);
            yield return StaffVacancy(seat);
            if(crew==4 && call==1){
                if(seat==0 || seat==2){
                    yield return Visit(Run.offer.House+Vector3.back*(seat==0?1.2f:2.2f));
                    if(seat==0)yield return Tap(Key.C,.42f);
                    else{
                        yield return ExpectPact(()=>Act(0)==3,"volunteer",5);
                        yield return Tap(Key.F,.32f);
                    }
                    yield return ExpectPact(()=>Run.friend==1 && Run.hiddenPassenger==0,"carry guest",5);
                    if(seat==0){
                        yield return new WaitForSeconds(.67f);
                        yield return Tap(Key.F,.25f);
                    }
                    yield return ExpectPact(()=>Run.friend==0,"release guest",3);
                    Debug.Log("QA VOLUNTEER PASS seat="+seat);
                }else if(seat==1){
                    yield return Visit(Run.Car+Run.Facing*2.35f);
                    yield return Tap(Key.R,.45f);
                    if((Run.extra&2)==0)throw new Exception("Driver early service");
                    Debug.Log("QA BONUS PASS");
                }else yield return new WaitForSeconds(4.75f);
            }
            if(solo && call==1){
                yield return Visit(Run.Tail);
                yield return Tap(Key.C,.43f);yield return Tap(Key.F,.42f);
                if(Run.friend!=seat+1 || Run.hiddenPassenger!=1)throw new Exception("Coffin joke");
                yield return Proof("CheckIn");
                yield return Tap(Key.F,.26f);
                if(Run.friend>0)throw new Exception("Cannot leave joke");
                Debug.Log("QA EARLY CHECK IN PASS");
            }
            if(OnCase(Run) && JobFor(Run)==Role(seat)){
                int contract=Run.offer.contract;
                for(int k=0;k<stopsPerCase[contract];k++){
                    var at=CaseStop(Run);
                    yield return Visit(at+Vector3.back*.19f);
                    if(contract==12)yield return Visit(CaseStop(Run)+Vector3.right*(Mathf.PingPong(Run.clock*3.9f,14)<7?1:-1));
                    if(TimedCase(Run))yield return ExpectPact(()=>Mathf.Abs(Run.Needle-.5f)<.08f,"case centre");
                    if(k==0)yield return Proof("CaseWork");
                    if(TimedCase(Run))yield return ExpectPact(()=>Mathf.Abs(Run.Needle-.5f)<.08f,"case ready");
                    yield return Tap(contract==5?Key.Q:Key.E,.33f);
                    if(Run.errand!=k+1)throw new Exception("Case step "+contract+" / "+k);
                }
                Debug.Log("QA CONTRACT PASS "+cases[contract]);
            }
            yield return ExpectPact(()=>!OnCase(Run),"case work",50);
            yield return StaffVacancy(seat);
            if(solo || Role(seat)==3){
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
                if(call==1 && solo){
                    // Cast within arm's reach before offering the lure.
                    var motor=Local.GetComponent<CharacterController>();
                    motor.enabled=false;Local.transform.position=Run.patient+Vector3.up*1.1f;motor.enabled=true;
                    int damage=Run.damage;
                    RequestCall(OrderKey.Use);
                    yield return new WaitForSeconds(.2f);
                    if(Run.damage!=damage+6 || Run.work!=0 || Run.guard<=0)throw new Exception("Early cast accepted");
                    Debug.Log("QA EARLY CAST PENALTY PASS");
                }
                do{
                int needed=NetCount(Run);
                for(int i=0;i<needed && Run.step==Duty.Catch;i++){
                    for(int retry=0;retry<4 && Run.lure<=0;retry++){
                        yield return ExpectPact(()=>Run.guard<=0 && Run.hold<=0,"recharge");
                        yield return Visit(Run.offer.nature==7?Run.patient:Run.offer.House+Vector3.back*.12f);
                        if(Run.guard>0)continue;
                        yield return Tap(Key.Q,.17f);
                    }
                    if(Run.lure<=0)throw new Exception("Lure blocked "+Run.guard+" range "+Distance(Local.transform.position,Run.patient));
                    if(CanCatch(Run))throw new Exception("No windup");
                    yield return ExpectPact(()=>CanCatch(Run),"catch window");
                    yield return Visit(Run.patient+Vector3.back*.29f);
                    yield return Tap(Key.E,.25f);
                    if(i+1<needed && (Run.step!=Duty.Catch || Run.work!=i+1 || Run.guard<=0 || CanCatch(Run)))
                        throw new Exception("Cast count or cooldown "+Run.work);
                }
                Debug.Log("QA NET PASSES "+needed);
                }while(Run.step==Duty.Catch && Run.second==1);
                if(Run.step!=Duty.Lift)throw new Exception("No catch");
            }
            yield return ExpectPact(()=>Run.step==Duty.Lift,"tracker finished",95);
            yield return StaffVacancy(seat);
            if(Role(seat)!=Porter){
                yield return Visit(Run.cot+Vector3.back*.71f);
                RequestCall(OrderKey.Grip);
                yield return new WaitForSeconds(.41f);
                if(Run.Carrying(seat))throw new Exception("Non-porter grip");
                Debug.Log("QA GRIP DENIED seat="+seat);
            }else{
                if(!solo)yield return new WaitForSeconds(1.7f);
                yield return Visit(Run.cot+Vector3.back*2.94f);
                yield return Proof("Bed");
                yield return PushTrial(Duty.Lift);
            }
            yield return ExpectPact(()=>Run.step==Duty.Strap,"load",72);
            }
            yield return StaffVacancy(seat);
            if(Role(seat)==1){
                if(Run.breakdown==1){
                    yield return Visit(Run.Car+Run.Facing*2.47f);
                    for(int r=0;r<3;r++)yield return Tap(Key.E,.54f);
                    if(Run.breakdown!=0)throw new Exception("Engine repair");
                }
                yield return Visit(Run.Tail+Vector3.back*.56f);
                yield return Proof("Strap");
                while(Run.step==Duty.Strap){
                    yield return ExpectPact(()=>Run.Green && Mathf.Abs(Run.Needle-.5f)<.1f,"needle");
                    yield return Tap(Key.E,.54f);
                }
            }
            yield return RoadTrial(seat,crew,Duty.Back);
            yield return StaffVacancy(seat);
            if(Role(seat)==Porter)yield return PushTrial(Duty.Chapel);
            yield return ExpectPact(()=>Run.step==Duty.Play,"service",55);
            yield return StaffVacancy(seat);
            if(Run.cot!=bier || Distance(bier,serviceDesk)<2.6f)throw new Exception("West bay");
            yield return Visit(PrayerAt(Run)+Vector3.left*.63f);
            if(Role(seat)!=0){
                Keys(Key.E);yield return new WaitForSeconds(.84f);Keys();
                if(Run.work>0 || Run.beat>0)throw new Exception("Non-priest lit candle");
                Debug.Log("QA PRAYER DENIED seat="+seat);
                yield return Visit(stage+Vector3.back*2.4f);
            }else{
                if(!solo)yield return new WaitForSeconds(1.8f);
                float start=Time.time;
                for(int j=0;j<vigilChapters.Length;j++){
                    if(Run.beat!=j)throw new Exception("Unexpected verse "+Run.beat);
                    var place=PrayerAt(Run);
                    yield return Visit(j>=8?place:place+(place==serviceDesk?Vector3.back:Vector3.left)*.95f);
                    if(j==2){
                        yield return Proof("Prayer");
                        int before=Run.damage;
                        RequestCall((OrderKey)((int)OrderKey.One+(Answer(Run)+1)%3));
                        yield return new WaitForSeconds(.53f);
                        if(Run.damage!=before+5 || Run.beat!=j)throw new Exception("Prayer correction");
                        yield return new WaitForSeconds(1.93f);
                    }
                    if(j==8){
                        for(int beatIndex=0;beatIndex<3;beatIndex++){
                            yield return ExpectPact(()=>KnockPhase(Run)>.53f && KnockPhase(Run)<.68f,"quiet");
                            yield return Tap(Key.Q,.34f);
                            if(Run.calm!=beatIndex+1)throw new Exception("Calming");
                        }
                    }else if(PrayerHold(Run)){
                        Keys(Key.E);
                        if(j==3)yield return Proof("Verse");
                    }else if(j==6)yield return Tap(Key.Q,.22f);
                    else yield return Tap((Key)((int)Key.Digit1+Answer(Run)),.22f);
                    yield return ExpectPact(()=>Run.beat!=j || Run.step!=Duty.Play,"prayer "+j,22);Keys();
                }
                if(Time.time-start<25)throw new Exception("Prayer too short");
                Debug.Log("QA VIGIL PASS seconds="+(Time.time-start));
            }
            yield return ExpectPact(()=>Run.step==Duty.Dig,"dig before delivery",100);
            if(Run.seals!=3 || Run.calm!=3)throw new Exception("Unsealed burial");
            Debug.Log("QA QUIET AND BOTH SEALS PASS "+seat);
            yield return StaffVacancy(seat);
            bool porter=Role(seat)==Porter;
            if(solo && !porter)throw new Exception("Solo porter missing");
            if(seat==0){
                yield return Tap(Key.F,.25f);
                if(Run.lead>=0 || Run.cot!=bier)throw new Exception("Early coffin pickup");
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
                GearRpc(0);
                yield return new WaitForSeconds(.31f);
                if(Gear(seat)!=Shovel)throw new Exception("Foreign tool");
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
            if(Run.cot!=bier)throw new Exception("Coffin left chapel");
            if(porter){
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
                GearRpc(1);
                yield return new WaitForSeconds(.31f);
                if(Gear(seat)!=Shovel)throw new Exception("Foreign tool");
                Debug.Log("QA DIG FIRST AND TOOL GATE PASS");
                yield return Tap(Key.Digit3,.31f);
                Keys(Key.E);
                yield return ExpectPact(()=>Run.work>=3 && Run.stroke>.72f,"fill motion");
                NightShot("ReturningSoil");
            }
            yield return ExpectPact(()=>Run.step==Duty.Committal,"await priest",32);Keys();
            yield return StaffVacancy(seat);
            if(Run.completed!=call-1 || Run.paid!=0)throw new Exception("Paid before the graveside prayer");
            yield return Visit(Graveside(Run));
            if(Role(seat)!=0){
                RequestCall(OrderKey.Pray);
                yield return new WaitForSeconds(.48f);
                if(Run.work>0 || Run.step!=Duty.Committal)throw new Exception("Wrong officiant");
                Debug.Log("QA FINAL PRAYER DENIED "+seat);
            }else{
                yield return new WaitForSeconds(1.46f);
                Keys(Key.E);
                yield return ExpectPact(()=>Run.work>1,"start committal",6);Keys();
                yield return new WaitForSeconds(1.6f);
                if(Run.work>0 || Run.step!=Duty.Committal || Run.paid!=0)throw new Exception("Interrupted prayer");
                Keys(Key.E);
            }
            yield return ExpectPact(()=>Run.step==Duty.Receipt,"priest finishes",32);Keys();
            Debug.Log("QA FINAL PRAYER BEFORE RECEIPT PASS seat="+seat);
            Debug.Log("QA LOWER AND BACKFILL PASS seat="+seat);
            if(seat==0){
                yield return Proof("Receipt");
                int money=Run.cash;
                RequestCall(OrderKey.Work);
                yield return new WaitForSeconds(.87f);
                if(Run.shovels!=16 || Run.verses!=vigilChapters.Length+1 || Run.casts<2)throw new Exception("Incomplete service");
                // The roadside drill starts nine metres from the church and skips the house.
                if(Run.odometer<(drill?5:30) || Run.clues!=(drill?0:Mathf.Min(call,8)))throw new Exception("Route or letter count");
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

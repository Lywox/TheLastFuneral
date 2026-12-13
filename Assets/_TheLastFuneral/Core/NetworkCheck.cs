#if PARISH_QA
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public partial class Funeral
{
    partial void SmokeStart() {
        string[] args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"-callsSolo")>=0 || Array.IndexOf(args,"-calls")>=0 || Array.IndexOf(args,"-heistSolo")>=0 || Array.IndexOf(args,"-heist")>=0 || Array.IndexOf(args,"-walkJobs")>=0)
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        if(Array.IndexOf(args,"-callsSolo")>=0){StartCoroutine(CallsSolo());return;}
        if(Array.IndexOf(args,"-walkJobs")>=0){StartCoroutine(WalkingTrial());return;}
        if(Array.IndexOf(args,"-film")>=0) StartCoroutine(Film());
        if(Array.IndexOf(args,"-parishHost")>=0) StartCoroutine(Exercise(true));
        else if(Array.IndexOf(args,"-parishJoin")>=0) StartCoroutine(Exercise(false));
        else if(Array.IndexOf(args,"-heistSolo")>=0)StartCoroutine(SoloHeist());
        else if(Array.IndexOf(args,"-pactSolo")>=0)StartCoroutine(SoloPactExercise());
        else if(Array.IndexOf(args,"-tour")>=0)StartCoroutine(Tour());
        else if(Array.IndexOf(args,"-parishShots")>=0) StartCoroutine(Photos());
    }
    IEnumerator Film(){
        System.IO.Directory.CreateDirectory("Frames");
        Application.targetFrameRate=30;
        int frame=0;
        while(frame<4100){
            yield return new WaitForEndOfFrame();
            var image=ScreenCapture.CaptureScreenshotAsTexture();
            System.IO.File.WriteAllBytes($"Frames/{frame:D5}.jpg",image.EncodeToJPG(90));
            Destroy(image);
            if(frame%15==0) Debug.Log($"FILM {frame} tick {S.remaining} held {(Local?Held(Local.OwnerClientId):-1)} platform {S.platform} caught {S.captures} buried {S.Count}");
            frame++;
        }
    }
    IEnumerator Tour(){
        pad=InputSystem.AddDevice<Keyboard>();
        if(Mouse.current==null)InputSystem.AddDevice<Mouse>();
        yield return null;
        Connect(true);
        yield return new WaitUntil(()=>Local && Slot(Local)>=0);
        yield return new WaitForSeconds(.35f);
        SelectOutfit(1);
        if(Look(0)!=1)throw new Exception("Outfit not synchronized");
        difficulty.Value=4;Begin();
        yield return new WaitForSeconds(1);
        yield return Tap(Key.Space);
        if(Intro || S.remaining!=720)throw new Exception("Expedition intro or clock");
        yield return Tap(Key.Escape,1.6f);
        if(!paused || S.remaining!=720)throw new Exception("Solo clock ran during pause");
        yield return Tap(Key.Escape);
        if(paused || BlockInput)throw new Exception("Solo pause did not release");
        Debug.Log("QA SOLO PAUSE PASS");
        yield return Tap(Key.Digit4);yield return Tap(Key.G);
        if(rackA.Value.w!=4)throw new Exception("Missing spare");
        yield return Tap(Key.B);
        if(rackA.Value.w!=0 || Gear(0)!=3)throw new Exception("Spare collection failed");
        ChatRpc(new Unity.Collections.FixedString128Bytes("Meet at the market"));
        if(!line.EndsWith("Meet at the market"))throw new Exception("No chat echo");
        Debug.Log("QA OUTFIT / CHAT / GEAR PASS");
        var path=new UnityEngine.AI.NavMeshPath();
        foreach(int j in new[]{4,8,0,1,2,3,6,7,5}){
            var from=Local.transform.position;
            var goal=stops[j];
            if(!UnityEngine.AI.NavMesh.SamplePosition(from,out var spot,2.5f,-1) ||
               !UnityEngine.AI.NavMesh.CalculatePath(spot.position,goal,-1,path) ||
               path.status!=UnityEngine.AI.NavMeshPathStatus.PathComplete) {
                Debug.LogError("QA TOUR NO PATH "+places[j]);continue;
            }
            foreach(var corner in path.corners){
                if(Distance(Local.transform.position,corner)<.5f)continue;
                yield return Walk(corner,.46f,true);
                if(Distance(Local.transform.position,corner)>1.1f)break;
            }
            var here=Local.transform.position;
            if(Distance(here,goal)<2 && Mathf.Abs(here.y-1-goal.y)<1.3f)Debug.Log("QA TOUR PASS "+places[j]+" "+here);
            else Debug.LogError("QA TOUR FAILED "+places[j]+" "+here);
        }
        Debug.Log("QA TOUR FINISHED");
        Application.Quit();
    }
    IEnumerator Photos() {
        pad=InputSystem.AddDevice<Keyboard>();
        if(Mouse.current==null)InputSystem.AddDevice<Mouse>();
        yield return new WaitForSeconds(2);
        ScreenCapture.CaptureScreenshot("TownMenu.png");
        yield return new WaitForSeconds(.55f);
        guide=true;
        yield return new WaitForSeconds(.4f);
        ScreenCapture.CaptureScreenshot("Guide.png");
        yield return new WaitForSeconds(.6f);
        guide=false;
        policies=true;yield return new WaitForSeconds(.35f);
        ScreenCapture.CaptureScreenshot("Settings.png");
        yield return new WaitForSeconds(.52f);
        policies=false;
        Connect(true);
        yield return new WaitUntil(()=>Local && Slot(Local)>=0);
        yield return new WaitForSeconds(.8f);
        ScreenCapture.CaptureScreenshot("Solo.png");
        yield return new WaitForSeconds(.58f);
        invite=true;
        yield return new WaitForSeconds(.42f);
        ScreenCapture.CaptureScreenshot("Invite.png");
        yield return new WaitForSeconds(.51f);
        invite=false;inspect=2;wardrobe=true;
        yield return new WaitForSeconds(.45f);
        ScreenCapture.CaptureScreenshot("Coat.png");
        yield return new WaitForSeconds(.52f);
        wardrobe=false;inspect=-1;
        difficulty.Value=4; Begin();
        yield return new WaitForSeconds(1.4f);
        ScreenCapture.CaptureScreenshot("Overlook.png");
        yield return new WaitUntil(()=>!Intro);
        yield return new WaitForSeconds(1.2f);
        ScreenCapture.CaptureScreenshot("VillageHUD.png");
        yield return new WaitForSeconds(.6f);
        Keys(Key.Tab);yield return new WaitForSeconds(.35f);
        ScreenCapture.CaptureScreenshot("Wishes.png");
        yield return new WaitForSeconds(.55f);Keys();
        yield return new WaitForSeconds(.2f);
        yield return Tap(Key.H,.3f);
        if(S.sanctuary==0)throw new Exception("Sanctuary key");
        ScreenCapture.CaptureScreenshot("Sanctuary.png");
        yield return new WaitForSeconds(.8f);
        yield return Tap(Key.M);
        ScreenCapture.CaptureScreenshot("Chart.png");
        if(!mapOpen || !mapTexture)throw new Exception("Map did not open");
        Debug.Log("QA MAP PASS");
        yield return new WaitForSeconds(.8f);
        yield return Tap(Key.M);
        yield return Tap(Key.T,.8f);
        if(!follow || !showFull)throw new Exception("Missing follow camera");
        ScreenCapture.CaptureScreenshot("Follow.png");
        yield return new WaitForSeconds(.72f);
        yield return Tap(Key.T);
        yield return Tap(Key.X,.65f);
        if(Act(Slot(Local))!=2)throw new Exception("Dance input lost");
        ScreenCapture.CaptureScreenshot("Dance.png");
        yield return new WaitForSeconds(1.2f);
        yield return Tap(Key.C,1.08f);
        if(Act(Slot(Local))!=3)throw new Exception("Play dead input lost");
        ScreenCapture.CaptureScreenshot("Pratfall.png");
        yield return new WaitForSeconds(2.36f);
        if(showFull)throw new Exception("First person did not resume");
        Debug.Log("QA CAMERA / DANCE / PRATFALL PASS");
        int frame=Time.frameCount;
        float start=Time.realtimeSinceStartup;
        yield return new WaitForSecondsRealtime(7);
        Debug.Log($"QA PERF {Screen.width}x{Screen.height} Medium fps {(Time.frameCount-frame)/(Time.realtimeSinceStartup-start):F1}");
        Application.Quit();
    }
    Keyboard pad;
    void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(pad,new KeyboardState(keys));
    IEnumerator Tap(Key key,float wait=.45f){
        Keys(key); yield return null; Keys(); yield return new WaitForSeconds(wait);
    }
    IEnumerator Walk(Vector3 point,float range=.58f,bool followLine=false) {
        var t=Local.transform;
        float start=Time.time;
        var origin=t.position;
        var segment=point-origin; segment.y=0;
        var axis=segment.normalized;
        while(Distance(t.position,point)>range && Time.time-start<14){
            // Follow the straight NavMesh edge using short alternating keyboard steps.
            // A sustained W+D would diverge from all edges except 45-degree diagonals.
            var aim=point;
            if(followLine){
                float along=Vector3.Dot(t.position-origin,axis);
                aim=origin+axis*Mathf.Clamp(along+.7f,0,segment.magnitude);
            }
            Vector3 d=t.InverseTransformDirection(aim-t.position);
            var keys=new System.Collections.Generic.List<Key>();
            if(Mathf.Abs(d.x)>.28f) keys.Add(d.x>0?Key.D:Key.A);
            if(Mathf.Abs(d.z)>.28f) keys.Add(d.z>0?Key.W:Key.S);
            if(Time.time-start>3 && Time.time-start<3.2f && Distance(t.position,point)>2.5f)keys.Add(Key.Space);
            Keys(keys.ToArray());yield return null;
        }
        Keys(); yield return new WaitForSeconds(.24f);
        Debug.Log($"QA WALK {t.position} goal {point} target {Target(Local,false)}");
    }
    IEnumerator RelayExercise(int seat){
        // Only this fixture fixes a runaway's location. All actions use input and the regular RPCs.
        if(seat==2)yield return Walk(new Vector3(1,1,1),.52f,true);
        yield return Tap(Key.H,.62f);
        if(seat==0 || seat==1)yield return Walk(new Vector3(-5,1,seat==0?-10.65f:-8f),.41f,true);
        float deadline=Time.time+17;
        while((S.Stats(0).skills+S.Stats(1).skills+S.Stats(2).skills+S.Stats(3).skills!=4 ||
            Distance(Seat(1).transform.position,new Vector3(-5,1,-8))>.65f) && Time.time<deadline)yield return null;
        for(int j=0;j<4;j++)if(S.Stats(j).skills!=1)throw new Exception("Missing skill "+j);
        Debug.Log("QA FOUR SKILLS PASS");
        if(seat==0){
            // Portal collision spans z=14..15.2 at x=3. The doorway at x=0 is open.
            var outside=new Vector3(3,1.25f,12.5f);
            var inside=new Vector3(3,1.25f,16.5f);
            if(Clear(outside,inside) || PassLane(outside,inside))throw new Exception("Pass crossed chapel wall");
            outside.x=inside.x=0;
            if(!Clear(outside,inside) || !PassLane(outside,inside))throw new Exception("Pass blocked by open doorway");
            Debug.Log("QA BLOCKED ARC PASS");
            MoveBone(0,new Vector3(-5,0,-9.33f));
            var s=S;var v=s.Get(0);v.stun=6;s.Set(0,v);state.Value=s;
            yield return new WaitForSeconds(.45f);
            yield return Tap(Key.E,.7f);
            if(S.Carry(0)!=0 || Receiver(Local,0)!=1)throw new Exception("Pass setup "+S.Carry(0)+" target "+Receiver(Local,0));
            if(!Application.isBatchMode)ScreenCapture.CaptureScreenshot("Pass.png");
            yield return new WaitForSeconds(.5f);
            yield return Tap(Key.H,.23f);
            if(!Application.isBatchMode)ScreenCapture.CaptureScreenshot("Flight.png");
        }
        if(seat==1){
            while(S.Carry(1)!=0 && Time.time<deadline)yield return null;
            yield return new WaitForSeconds(.85f);
            if(S.Carry(1)!=0 || Receiver(Local,0)!=CoffinReceiver)throw new Exception("Pass not received");
            yield return Tap(Key.H,.94f);
            if(S.Has(0,Shift.Loose))throw new Exception("Coffin did not receive");
            yield return Tap(Key.E,.74f);
        }
        while(S.Relays!=1 && Time.time<deadline)yield return null;
        if(S.Relays!=1 || S.Bonus!=10 || !S.Has(0,Shift.Sealed) || S.Stats(0).passes!=1)
            throw new Exception("Missing relay payout "+S.Relays);
        Debug.Log("QA PASS AND SEAL 10 PASS");
        yield return new WaitForSeconds(seat==0?2:1);Application.Quit();
    }
    IEnumerator Exercise(bool host) {
        pad=InputSystem.AddDevice<Keyboard>();
        if(Mouse.current==null)InputSystem.AddDevice<Mouse>();
        string[] args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"-callsSolo")>=0 || Array.IndexOf(args,"-calls")>=0 || Array.IndexOf(args,"-heistSolo")>=0 || Array.IndexOf(args,"-heist")>=0 || Array.IndexOf(args,"-walkJobs")>=0)
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        int crew=Array.IndexOf(args,"-four")>=0?4:Array.IndexOf(args,"-three")>=0?3:2;
        yield return null;
        if(host && Array.IndexOf(args,"-film")>=0)yield return new WaitForSeconds(2);
        if(host && !Application.isBatchMode){
            yield return new WaitForSeconds(.6f);
            nickname="Rowan";
            friends.entries.Clear();
            alias="Mira"; friendIP="invalid"; AddFriend();
            if(friends.entries.Count!=0)throw new Exception("Accepted invalid address");
            friendIP="127.0.0.1"; AddFriend();
            friends.entries.Clear(); LoadFriends();
            if(friends.entries.Count!=1 || friends.entries[0].alias!="Mira")throw new Exception("Friend missing");
            Debug.Log("QA FRIEND BOOK PASS");
            contacts=true;
            yield return new WaitForSeconds(.28f);
            ScreenCapture.CaptureScreenshot("FriendsMenu.png");
            yield return new WaitForSeconds(.7f);
            contacts=false;
        }
        Connect(host);
        yield return new WaitUntil(()=>IsSpawned && Local && Slot(Local)>=0);
        int seat=Slot(Local);
        Debug.Log("QA SPAWN "+seat);
        yield return new WaitUntil(()=>CrewCount()==crew);
        yield return new WaitForSeconds(1);
        RegisterRpc(new Unity.Collections.FixedString64Bytes(new[]{"Rowan","Mira","Felix","Nora"}[seat]));
        bool wager=Array.IndexOf(args,"-pact")>=0;
        bool hunt=Array.IndexOf(args,"-heist")>=0;
        bool full=wager || Array.IndexOf(args,"-longNight")>=0;
        if(host){difficulty.Value=JobsTrial?Shift.OddMode:hunt?Shift.HeistMode:full?Shift.LongMode:0; JobRpc(1);}
        if(seat==2)SelectOutfit(1);
        if(seat==1){
            yield return new WaitUntil(()=>Request(0)==1);
            JobRpc(0);
        }
        yield return new WaitUntil(()=>Role(0)==1 && Role(1)==0);
        Debug.Log("QA SWAP PASS");
        // Swap back so the host reads the ritual book in the movement test.
        yield return new WaitForSeconds(.7f);
        if(host){JobRpc(0);NightShot("FirstCrew");}
        if(seat==1){
            yield return new WaitUntil(()=>Request(0)==1);
            JobRpc(1);
        }
        yield return new WaitUntil(()=>Role(0)==0 && Role(1)==1);
        bool encore=Array.IndexOf(args,"-encore")>=0;
        if(encore || Array.IndexOf(args,"-four")>=0){
            yield return new WaitForSeconds(.25f);
            AnticRpc(seat==0?1:seat==2?3:2);
            yield return new WaitForSeconds(.86f);
            if(Act(0)!=1 || Act(1)!=2)throw new Exception("Missing lobby emote on seat "+seat);
            if(host && !Application.isBatchMode)ScreenCapture.CaptureScreenshot("Antics.png");
            Debug.Log("QA LOBBY EMOTES PASS");
            yield return new WaitForSeconds(3.4f);
        }
        if(!host)ReadyRpc(true);
        else{
            if(Ready(0))ReadyRpc(false);
            yield return new WaitUntil(()=>readyMask.Value==(1<<crew)-2);
            yield return new WaitForSeconds(1);
            if(departure.Value!=0 || S.phase!=Shift.Waiting)throw new Exception("Early departure");
            ReadyRpc(true);
            yield return new WaitUntil(()=>departure.Value>0);
            ReadyRpc(false);
            yield return new WaitForSeconds(.6f);
            if(departure.Value!=0 || S.phase!=Shift.Waiting)throw new Exception("Cancel failed");
            Debug.Log("QA READY CANCEL PASS");
            if(!Application.isBatchMode)ScreenCapture.CaptureScreenshot("CrewLobby.png");
            yield return new WaitForSeconds(.7f);
            ReadyRpc(true);
        }
        yield return new WaitUntil(()=>S.phase==Shift.Active);
        Debug.Log("QA ALL READY START "+crew);
        if(Array.IndexOf(args,"-calls")>=0){yield return CallsTest(seat,crew);yield break;}
        if(Array.IndexOf(args,"-yard")>=0){
            yield return new WaitForSeconds(1.2f);
            if(!S.Yard || S.Job!=0 || S.Heist || S.remaining!=0 || Intro || S.cases!=0 || S.suspicion!=0)throw new Exception("Unexpected mission");
            if(host)NightShot("Yard");
            UseRpc(9);UseRpc(0);yield return new WaitForSeconds(host?3.2f:.7f);
            if(S.captures!=0 || S.cases!=0 || S.Job!=0 || S.phase!=Shift.Active)throw new Exception("Quest input");
            if(host)ReturnToLobby();
            yield return ExpectPact(()=>LobbyOpen,"return to lobby");
            Debug.Log("QA YARD PASS no quests / no clock / return seat="+seat);
            yield return new WaitForSeconds(host?1:.35f);Application.Quit();yield break;
        }
        if(Array.IndexOf(args,"-lobbyOnly")>=0){
            yield return new WaitForSeconds(host?2:1);
            Application.Quit();yield break;
        }
        yield return new WaitUntil(()=>!Intro);
        yield return new WaitForSeconds(.8f);
        if(hunt){yield return HeistExercise(seat);yield break;}
        if(wager){yield return PactExercise(seat);yield break;}
        if(full){yield return NightExercise(seat);yield break;}
        if(Array.IndexOf(args,"-relay")>=0){
            yield return RelayExercise(seat);yield break;
        }
        if(encore){
            yield return Walk(new Vector3(seat==0?-1:1,1,.8f),.38f,true);
            // Unequal walking times are normal. Allow the other dancer to arrive during this clip.
            yield return Tap(Key.X,.28f);
            double limit=net.ServerTime.Time+3.8;
            while(S.distraction==0 && net.ServerTime.Time<limit)yield return null;
            if(S.distraction<1 || S.dance<1 || S.Stats(0).distracted==0 || S.Stats(1).distracted==0)
                throw new Exception($"Dance missing on {seat}, acts {Act(0)}/{Act(1)}, D {S.dance}/{S.distraction}, B {Bones(1)}");
            Debug.Log("QA DANCE DUO PASS");
            yield return new WaitForSeconds(host?2:1);Application.Quit();yield break;
        }
        if(seat==1){
            yield return Walk(new Vector3(0,1,-7.2f));
            yield return Tap(Key.F);
            Debug.Log("QA CLIENT CARRY "+Held(Local.OwnerClientId));
            yield return Tap(Key.F);
            Debug.Log("QA CLIENT DROP "+Held(Local.OwnerClientId));
            yield return Walk(new Vector3(0,1,-12));
        }
        if(host){
            yield return new WaitUntil(()=>boxes[1].HeldBy.Value!=Empty);
            Debug.Log("QA HOST SAW CLIENT PICKUP");
            yield return new WaitUntil(()=>boxes[1].HeldBy.Value==Empty);
            Debug.Log("QA HOST SAW CLIENT DROP");
            for(int count=0;count<3;count++){
                float start=Time.time;
                while(S.Carry(seat)<0 && Time.time-start<28){
                    int n=-1;float min=100;
                    for(int j=0;j<3;j++) if(S.Has(j,Shift.Loose)){
                        float d=Distance(Local.transform.position,Bones(j));
                        if(d<min){ min=d;n=j; }
                    }
                    if(n<0)break;
                    var goal=Bones(n);
                    if(goal.z>12 && Local.transform.position.z<11.4f)goal=new Vector3(0,0,12.6f);
                    if(goal.z<12 && Local.transform.position.z>12)goal=new Vector3(0,0,10.5f);
                    var delta=goal-Local.transform.position;
                    var keys=new System.Collections.Generic.List<Key>();
                    if(Mathf.Abs(delta.x)>.33f)keys.Add(delta.x>0?Key.D:Key.A);
                    if(Mathf.Abs(delta.z)>.33f)keys.Add(delta.z>0?Key.W:Key.S);
                    if((Time.time-start)%4>3.84f && min>2)keys.Add(Key.Space);
                    if(Target(Local,false).Item1=="catch" && !pad.eKey.isPressed)keys.Add(Key.E);
                    Keys(keys.ToArray());yield return null;
                }
                Keys();yield return new WaitForSeconds(.55f);
                int i=S.Carry(seat);
                Debug.Log($"QA CATCH {i} at {Local.transform.position}");
                if(i<0)break;
                if(Local.transform.position.z>12)yield return Walk(new Vector3(0,1,11));
                var dock=boxes[i].transform.position;
                var approach=Local.transform.position-dock; approach.y=0;
                yield return Walk(dock+approach.normalized*1.68f,.56f);
                if(Target(Local,false).Item1!="place")yield return Walk(dock,2.1f);
                yield return Tap(Key.E);yield return Tap(Key.E,.88f);
                yield return Tap(Key.F);
                Debug.Log($"QA SEALED {S.Has(i,Shift.Sealed)} held {Held(0)}");
                yield return Walk(new Vector3(0,1,10));
                yield return Walk(new Vector3(0,1,15.15f));
                yield return Tap(Key.E);
                Debug.Log("QA PLATFORM "+S.platform+" book "+bookOrder);
                if(S.platform==0 || bookOrder<0)break;
                yield return Tap(Key.V,.42f);
                if(S.called!=Orders[bookOrder][0])throw new Exception("Wrong sign broadcast");
                if(!Application.isBatchMode && count==0){
                    ScreenCapture.CaptureScreenshot("Called.png");
                    yield return new WaitForSeconds(.25f);
                }
                Debug.Log("QA READER CALL PASS");
                while(S.platform!=0 && S.phase==Shift.Active){
                    yield return Tap((Key)((int)Key.Digit1+Orders[bookOrder][S.step]-1),.57f);
                }
                yield return Tap(Key.F);
                yield return Walk(new Vector3(0,1,10));
                yield return Walk(Plot(i)+Vector3.back*1.9f);
                Keys(Key.E);yield return new WaitForSeconds(5.2f);Keys();
                yield return new WaitForSeconds(.56f);yield return Tap(Key.E);
                Debug.Log($"QA BURIAL {i} count={S.Count} flags={S.cases} held={Held(0)}");
                if(S.Count!=count+1)break;
            }
        }
        if(host && S.phase!=Shift.Won) {Debug.LogError("QA INCOMPLETE"); Application.Quit(2);yield break;}
        yield return new WaitUntil(()=>S.phase==Shift.Won);
        Debug.Log("QA WIN "+S.Count);
        if(host) {
            yield return new WaitForSeconds(4.3f);
            if(!Application.isBatchMode)ScreenCapture.CaptureScreenshot("Report.png");
            yield return new WaitForSeconds(.85f);
            ReturnToLobby();
        }
        yield return new WaitUntil(()=>S.phase==Shift.Waiting);
        yield return new WaitForSeconds(.5f);
        ReadyRpc(true);
        yield return new WaitUntil(()=>S.round==2 && S.remaining>295 && S.Count==0);
        if(S.Bonus!=0 || S.called!=0 || S.Stats(seat).cooldown!=0)throw new Exception("Stale reward");
        Debug.Log("QA RESTART PASS");
        yield return new WaitForSeconds(host?2:1); Application.Quit();
    }
}
#endif

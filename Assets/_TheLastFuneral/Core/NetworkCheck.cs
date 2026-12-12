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
        if(Array.IndexOf(args,"-film")>=0) StartCoroutine(Film());
        if(Array.IndexOf(args,"-parishHost")>=0) StartCoroutine(Exercise(true));
        else if(Array.IndexOf(args,"-parishJoin")>=0) StartCoroutine(Exercise(false));
        else if(Array.IndexOf(args,"-parishShots")>=0) StartCoroutine(Photos());
    }
    IEnumerator Film(){
        System.IO.Directory.CreateDirectory("Frames");
        Application.targetFrameRate=30;
        int frame=0;
        while(frame<3600){
            yield return new WaitForEndOfFrame();
            var image=ScreenCapture.CaptureScreenshotAsTexture();
            System.IO.File.WriteAllBytes($"Frames/{frame:D5}.jpg",image.EncodeToJPG(90));
            Destroy(image);
            if(frame%30==0) Debug.Log($"FILM {frame} tick {S.remaining} held {(Local?Held(Local.OwnerClientId):-1)}");
            frame++;
        }
    }
    IEnumerator Photos() {
        yield return new WaitForSeconds(3);
        ScreenCapture.CaptureScreenshot("Reception.png");
        yield return new WaitForSeconds(1);
        Connect(true);
        yield return new WaitUntil(()=>Local);
        yield return new WaitForSeconds(1);
        ScreenCapture.CaptureScreenshot("Lobby.png");
        yield return new WaitForSeconds(1);
        Begin();
        yield return new WaitForSeconds(3);
        ScreenCapture.CaptureScreenshot("Shift.png");
        yield return new WaitForSeconds(1);
        yield return new WaitForSeconds(12);
        ScreenCapture.CaptureScreenshot("Escape.png");
        yield return new WaitForSeconds(1);
        Application.Quit();
    }
    Keyboard pad;
    void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(pad,new KeyboardState(keys));
    IEnumerator Tap(Key key,float wait=.45f){
        Keys(key); yield return null; Keys(); yield return new WaitForSeconds(wait);
    }
    IEnumerator Walk(Vector3 point,float range=.58f) {
        var t=Local.transform;
        float start=Time.time;
        while(Distance(t.position,point)>range && Time.time-start<10){
            Vector3 d=t.InverseTransformDirection(point-t.position);
            var keys=new System.Collections.Generic.List<Key>();
            if(Mathf.Abs(d.x)>.28f) keys.Add(d.x>0?Key.D:Key.A);
            if(Mathf.Abs(d.z)>.28f) keys.Add(d.z>0?Key.W:Key.S);
            if(Time.time-start>3 && Time.time-start<3.2f && Distance(t.position,point)>2.5f)keys.Add(Key.Space);
            Keys(keys.ToArray());yield return null;
        }
        Keys(); yield return new WaitForSeconds(.24f);
        Debug.Log($"QA WALK {t.position} goal {point} target {Target(Local,false)}");
    }
    IEnumerator Exercise(bool host) {
        pad=Keyboard.current ?? InputSystem.AddDevice<Keyboard>();
        if(Mouse.current==null)InputSystem.AddDevice<Mouse>();
        string[] args=Environment.GetCommandLineArgs();
        int crew=Array.IndexOf(args,"-four")>=0?4:Array.IndexOf(args,"-three")>=0?3:2;
        yield return null;
        if(host && Array.IndexOf(args,"-film")>=0)yield return new WaitForSeconds(5);
        if(host && Array.IndexOf(args,"-lobbyOnly")>=0 && !Application.isBatchMode){
            yield return new WaitForSeconds(.6f);
            nickname="Rowan";
            friends.entries.Clear();
            alias="Mira"; friendIP="invalid"; AddFriend();
            if(friends.entries.Count!=0)throw new Exception("Accepted invalid address");
            friendIP="127.0.0.1"; AddFriend();
            friends.entries.Clear(); LoadFriends();
            if(friends.entries.Count!=1 || friends.entries[0].alias!="Mira")throw new Exception("Friend missing");
            Debug.Log("QA FRIEND BOOK PASS");
            ScreenCapture.CaptureScreenshot("FriendsMenu.png");
            yield return new WaitForSeconds(.7f);
        }
        Connect(host);
        yield return new WaitUntil(()=>IsSpawned && Local && Slot(Local)>=0);
        int seat=Slot(Local);
        Debug.Log("QA SPAWN "+seat);
        yield return new WaitUntil(()=>CrewCount()==crew);
        yield return new WaitForSeconds(1);
        RegisterRpc(new Unity.Collections.FixedString64Bytes(new[]{"Rowan","Mira","Felix","Nora"}[seat]));
        if(host) JobRpc(1);
        if(seat==1){
            yield return new WaitUntil(()=>Request(0)==1);
            JobRpc(0);
        }
        yield return new WaitUntil(()=>Role(0)==1 && Role(1)==0);
        Debug.Log("QA SWAP PASS");
        // Swap back so the host reads the ritual book in the movement test.
        yield return new WaitForSeconds(.7f);
        if(host)JobRpc(0);
        if(seat==1){
            yield return new WaitUntil(()=>Request(0)==1);
            JobRpc(1);
        }
        yield return new WaitUntil(()=>Role(0)==0 && Role(1)==1);
        if(!host)ReadyRpc(true);
        else{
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
        if(Array.IndexOf(args,"-lobbyOnly")>=0){
            yield return new WaitForSeconds(host?2:1);
            Application.Quit();yield break;
        }
        yield return new WaitForSeconds(.8f);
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
                while(S.platform!=0 && S.phase==Shift.Active){
                    yield return Tap((Key)((int)Key.Digit1+Orders[bookOrder][S.step]-1),.57f);
                }
                yield return Tap(Key.F);
                yield return Walk(new Vector3(0,1,10));
                yield return Walk(Plot(i)+Vector3.back*1.9f);
                Keys(Key.E);yield return new WaitForSeconds(2.7f);Keys();
                yield return new WaitForSeconds(.56f);yield return Tap(Key.E);
                Debug.Log($"QA BURIAL {i} count={S.Count} flags={S.cases} held={Held(0)}");
                if(S.Count!=count+1)break;
            }
        }
        if(host && S.phase!=Shift.Won) {Debug.LogError("QA INCOMPLETE"); Application.Quit(2);yield break;}
        yield return new WaitUntil(()=>S.phase==Shift.Won);
        Debug.Log("QA WIN "+S.Count);
        if(host) {yield return new WaitForSeconds(2); ReturnToLobby();}
        yield return new WaitUntil(()=>S.phase==Shift.Waiting);
        yield return new WaitForSeconds(.5f);
        ReadyRpc(true);
        yield return new WaitUntil(()=>S.round==2 && S.remaining>295 && S.Count==0);
        Debug.Log("QA RESTART PASS");
        yield return new WaitForSeconds(host?2:1); Application.Quit();
    }
}
#endif

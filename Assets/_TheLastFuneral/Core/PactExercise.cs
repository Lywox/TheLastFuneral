#if PARISH_QA
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    IEnumerator ExpectPact(Func<bool> condition,string detail,float limit=18){
        float stop=Time.realtimeSinceStartup+limit;
        while(!condition() && Time.realtimeSinceStartup<stop)yield return null;
        if(!condition())throw new Exception($"Pact QA {detail} phase={S.phase} race={S.rush} trouble={S.trouble} step={S.step}");
    }
    IEnumerator LiftForTest(int i,bool sealOnly=false){
        var dock=Dock(i);dock.y=0;
        yield return Visit(dock+Vector3.back*1.85f);
        MoveBone(i,dock+Vector3.back);
        var s=S;var v=s.Get(i);v.stun=5;s.Set(i,v);state.Value=s;
        yield return new WaitForSeconds(.2f);
        yield return Tap(Key.E);
        Keys(Key.E);yield return new WaitForSeconds(1.28f);Keys();
        yield return new WaitForSeconds(.22f);
        if(sealOnly)yield break;
        yield return Tap(Key.F);
        if(!S.CanOffer(i) || !Lead(i,Local))throw new Exception("Pact QA lift "+i);
        NightShot("Offer"+i);
        yield return new WaitForSeconds(.3f);
        yield return Tap(Key.Q);
        if(S.pact!=i+1)throw new Exception("Pact QA offer "+i);
    }
    IEnumerator SoloPactExercise(){
        pad=Keyboard.current ?? InputSystem.AddDevice<Keyboard>();
        if(Mouse.current==null)InputSystem.AddDevice<Mouse>();
        yield return null;Connect(true);
        yield return ExpectPact(()=>Local && Slot(Local)>=0,"solo login");
        yield return new WaitForSeconds(.5f);
        difficulty.Value=Shift.LongMode;Begin();
        yield return new WaitForSeconds(1);yield return Tap(Key.Space);
        yield return Visit(new Vector3(0,0,-12));
        var start=Local.transform.position;
        Keys(Key.W);yield return new WaitForSeconds(.55f);
        Keys();var release=Local.transform.position;
        yield return new WaitForSeconds(.25f);
        float walk=Distance(start,release),brake=Distance(release,Local.transform.position);
        Debug.Log($"QA FOOTWORK travel={walk:F3} stopping={brake:F3}");
        if(walk<.75f || brake>.48f)throw new Exception("Pact QA movement");
        var s=S;
        var v=s.Get(0);v.lamp=0;s.Set(0,v);
        for(int j=1;j<3;j++){v=s.Get(j);v.stun=25;s.Set(j,v);}
        state.Value=s;
        yield return LiftForTest(0);
        if(S.rush!=13)throw new Exception("Pact QA solo grace");
        yield return Tap(Key.Escape,1.2f);
        if(!paused || S.rush!=13)throw new Exception("Pact QA pause");
        yield return Tap(Key.Escape);
        yield return Walk(Wick,1.42f,true);
        int left=S.rush;
        if(PactAction(Local)!=LightIt)throw new Exception("Pact QA solo approach");
        NightShot("Lantern");
        yield return Tap(Key.E);
        if(S.Get(0).deal!=Shift.LitPact || S.pact!=0 || !Lead(0,Local))throw new Exception("Pact QA solo light");
        Debug.Log("QA SOLO LANTERN PASS spare="+left);
        yield return Tap(Key.F);
        yield return LiftForTest(1);
        int water=S.bottles;
        yield return Tap(Key.F);
        if(S.trouble!=6)throw new Exception("Pact QA rescue window");
        yield return Tap(Key.E);
        if(S.Get(1).deal!=Shift.Saved || S.bottles!=water-1 || S.rescues!=0)throw new Exception("Pact QA solo recovery");
        Debug.Log("QA SOLO RESCUE PASS");
        Application.Quit();
    }
    IEnumerator PactExercise(int seat){
        int startFrame=Time.frameCount;
        float started=Time.realtimeSinceStartup;
        Debug.Log("QA PACT SPAWN "+seat);
        if(seat==0){
            // Isolate a single hearing response at a known distance, off the carrier's approach.
            var s=S;var v=s.Get(0);v.lamp=1;s.Set(0,v);state.Value=s;
            MoveBone(1,new Vector3(7,0,3));
            MoveBone(2,new Vector3(-15,0,-4));
            yield return LiftForTest(0);
            NightShot("Rush");
            Debug.Log("QA LURED "+S.lured);
            yield return ExpectPact(()=>S.Get(0).deal==Shift.LitPact,"light");
            yield return Visit(stage+Vector3.back*1.85f);
            yield return Tap(Key.E);
            if(S.step!=3)throw new Exception("Pact QA first three verses");
            NightShot("QuickRite");
            yield return Tap(Key.V);
            yield return ExpectPact(()=>S.Has(0,Shift.Blessed),"answer");
            yield return Tap(Key.F);
            yield return Visit(Plot(0)+Vector3.back*1.85f);
            Keys(Key.E);yield return new WaitForSeconds(5.2f);Keys();
            yield return new WaitForSeconds(.55f);
            if(S.paid!=1 || S.Total!=1)throw new Exception("Pact QA payment");
            yield return LiftForTest(1);
            yield return Tap(Key.F);
            yield return ExpectPact(()=>S.trouble>0,"stowaway");
            NightShot("Stowaway");
        }else if(seat==1){
            yield return ExpectPact(()=>S.rush>0,"open");
            PactRpc(LightIt,0,S.round,S.watch,S.offers);
            yield return new WaitForSeconds(.35f);
            if(S.rush<=0)throw new Exception("Pact QA accepted distant action");
            yield return Visit(Wick+Vector3.back*1.8f);
            yield return ExpectPact(()=>Guarded,"hearing",4);
            Debug.Log("QA BLOCKED LANTERN PASS");
            yield return Tap(Key.Q);
            if(Guarded)throw new Exception("Pact QA splash");
            yield return Tap(Key.E);
            yield return ExpectPact(()=>S.called>0,"reading");
            int ticket=S.callSerial;int round=S.round;
            yield return Tap(Key.V);
            UseRpc(10,ticket,round);
            yield return ExpectPact(()=>S.Get(0).deal==Shift.LitPact && S.Total==1,"payroll");
            yield return Visit(new Vector3(1.5f,0,-6.7f));
            yield return ExpectPact(()=>S.trouble>0,"dropped");
            yield return new WaitForSeconds(1.3f);
            yield return Tap(Key.E);
        }
        yield return ExpectPact(()=>S.rescues==1,"rescue",45);
        if(S.Stats(1).answers!=1 || S.Stats(1).lamps!=1 || S.Stats(1).saves!=1 || S.paid!=1 ||
            S.Get(1).deal!=Shift.Saved || S.offers!=2 || S.pact!=0)throw new Exception("Pact QA accounting");
        if(S.Bonus!=S.award+S.Wishes*20+S.Extras*15+S.Relays*10)throw new Exception("Pact QA bonus breakdown");
        Debug.Log("QA PACT LIGHT ANSWER SAVE PASS "+S.paid*S.award+" total "+S.Bonus);
        if(seat==0){Keys(Key.Tab);yield return new WaitForSeconds(.2f);NightShot("PactLedger");yield return new WaitForSeconds(.3f);Keys();}
        if(!Application.isBatchMode)Debug.Log($"QA PACT FPS {(Time.frameCount-startFrame)/(Time.realtimeSinceStartup-started):F1} {Screen.width}x{Screen.height} in {Time.realtimeSinceStartup-started:F2}s");
        if(seat==0){
            yield return new WaitForSeconds(.85f);
            var s=S;s.remaining=1;state.Value=s;
        }
        yield return ExpectPact(()=>S.phase==Shift.Expired,"deadline");
        Debug.Log("QA TIMEOUT PASS");
        if(seat==0){yield return new WaitForSeconds(1.4f);ReturnToLobby();}
        yield return ExpectPact(()=>LobbyOpen,"lobby");
        yield return new WaitForSeconds(.6f);ReadyRpc(true);
        yield return ExpectPact(()=>S.phase==Shift.Active && S.round==2,"restart");
        if(S.paid!=0 || S.Stats(1).saves!=0 || S.pact!=0 || S.Bonus!=0)throw new Exception("Pact QA restart");
        if(seat==0){
            yield return new WaitForSeconds(.3f);SkipRpc();yield return new WaitForSeconds(.45f);
            var s=S;s.suspicion=99;state.Value=s;
            MoveBone(0,stage);s=S;var v=s.Get(0);v.stun=4;s.Set(0,v);state.Value=s;
        }
        yield return ExpectPact(()=>S.phase==Shift.Exposed,"witness loss");
        Debug.Log("QA RESTART EXPOSURE PASS");
        if(seat==0){
            yield return new WaitForSeconds(1.5f);
            NightShot("PactReport");yield return new WaitForSeconds(.4f);
            ReturnToLobby();
        }
        yield return ExpectPact(()=>LobbyOpen,"second lobby");
        yield return new WaitForSeconds(.65f);ReadyRpc(true);
        yield return ExpectPact(()=>S.phase==Shift.Active && S.round==3,"third shift");
        if(seat==0){yield return new WaitForSeconds(.5f);SkipRpc();}
        yield return ExpectPact(()=>!Intro,"third opening");
        if(seat==0){
            yield return LiftForTest(0,true);
            yield return ExpectPact(()=>boxes[0].HeldBy.Value!=Empty,"guest lift");
            yield return Tap(Key.F);
            yield return ExpectPact(()=>S.Get(0).helper==1 && S.rush>0,"paired offer");
            if(Eligible(Local,0) || Held(Local.OwnerClientId)!=0)throw new Exception("Pact QA helper ownership");
            Debug.Log("QA PAIRED LIFT PASS");
            yield return ExpectPact(()=>Alone && S.pact==0 && S.Get(0).helper==0 && boxes[0].HeldBy.Value==Empty,"disconnect");
            if(S.suspicion!=0 || S.paid!=0 || S.trouble!=0)throw new Exception("Pact QA disconnect penalty");
            yield return new WaitForSeconds(.38f);yield return Tap(Key.F);
            if(!Lead(0,Local))throw new Exception("Pact QA reclaim");
            yield return Visit(stage+Vector3.back*1.85f);yield return Tap(Key.E);
            if(S.platform!=1 || S.step!=0)throw new Exception("Pact QA restage");
            Debug.Log("QA DISCONNECT RECOVERY PASS");
        }else{
            yield return ExpectPact(()=>S.Has(0,Shift.Sealed),"third seal");
            // Stand beside the host facing the same way. After the lead lifts,
            // the forward anchor stays within the second bearer's reach.
            yield return Visit(new Vector3(-3.45f,0,-6.85f));
            yield return Tap(Key.F);
            yield return ExpectPact(()=>S.Get(0).helper==1 && Lead(0,Local),"host assisting");
            yield return Tap(Key.Q);
            yield return ExpectPact(()=>S.rush>0,"client led");
            Debug.Log("QA CLIENT LED PASS");
            yield return new WaitForSeconds(.85f);
            // Suppress the normal return to the main menu, which would restart this fixture.
            leaving=true;
            net.Shutdown();
            yield return new WaitForSeconds(.35f);
        }
        Application.Quit();
    }
}
#endif

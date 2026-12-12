#if PARISH_QA
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    void NightShot(string label){
        if(!Application.isBatchMode)ScreenCapture.CaptureScreenshot(label+".png");
    }
    // Integration fixture. Skip travel, never write progress or force a result.
    IEnumerator Visit(Vector3 point){
        var motor=Local.GetComponent<CharacterController>();
        motor.enabled=false;
        Local.transform.SetPositionAndRotation(point+Vector3.up*1.1f,Quaternion.identity);
        motor.enabled=true;
        yield return new WaitForSeconds(.55f);
    }
    IEnumerator NightExercise(int seat){
        if(!S.Long || S.duration!=1440)throw new Exception("Default mode");
        if(seat==0){
            var wall=new Vector3(5.5f,1,11);
            var goal=stage;
            Vector3 turn=TurnToward(wall,goal);
            if(Clear(wall,goal) || Distance(turn,goal)<1)throw new Exception("QA TURN FAILED "+turn);
            Debug.Log("QA CHAPEL TURN "+turn);
            NightShot("NightHud");yield return new WaitForSeconds(.4f);
            yield return Tap(Key.I);
            if(picker!=Tools || !BlockInput)throw new Exception("Tool menu");
            NightShot("Satchel");yield return Tap(Key.Digit3);
            if(picker!=0 || Gear(seat)!=2 || BlockInput)throw new Exception("Tool change");
            yield return Tap(Key.Y);NightShot("Faces");
            yield return Tap(Key.Escape);
            if(picker!=0 || paused)throw new Exception("Escape menu");
            yield return Tap(Key.Y);yield return Tap(Key.Digit4);
            if(Act(0)!=4)throw new Exception("Laugh");
            yield return new WaitForSeconds(2.35f);
            Keys(Key.Tab);yield return new WaitForSeconds(.4f);NightShot("Jobs");yield return new WaitForSeconds(.4f);Keys();
            Debug.Log("QA PICKERS PASS");
        }else{
            yield return new WaitUntil(()=>Act(0)==4);
            Debug.Log("QA LAUGH RECEIVED");
        }
        for(int w=0;w<3;w++){
            for(int i=0;i<3;i++){
                int start=w*3+i;
                yield return new WaitUntil(()=>S.Total>=start || S.phase!=Shift.Active);
                if(S.phase!=Shift.Active)throw new Exception("Lost during chapter "+w);
                if(w>0 && seat==i%2){
                    yield return Visit(stops[S.Site(i)]+Vector3.back*1.55f);
                    if(i==0){
                        yield return Tap(Key.M);NightShot("District"+w);yield return Tap(Key.M);
                    }
                    Debug.Log("QA SITE "+S.Site(i)+" "+Target(Local,false));
                    yield return Tap(Key.E);
                    if(w==1){
                        var v=S.Get(i);
                        if(v.revealUntil==0)throw new Exception("No echo "+i);
                        if(i==0)NightShot("Echo");
                        yield return new WaitUntil(()=>net.ServerTime.Time>=v.revealUntil+.15);
                        foreach(int digit in Orders[v.melody])yield return Tap((Key)((int)Key.Digit1+digit-1));
                    }else{
                        if(S.Flame(seat)!=i)throw new Exception("Missing flame "+i);
                        if(i==0){NightShot("Ember");yield return new WaitForSeconds(.45f);}
                        yield return Visit(Plot(i)+Vector3.back*1.5f);
                        yield return Tap(Key.E);
                    }
                    if(S.Has(i,Shift.Sleeping))throw new Exception("Dormant "+i);
                    Debug.Log("QA FIELD PASS "+w+" / "+i);
                }
                if(seat!=0)continue;
                yield return new WaitUntil(()=>!S.Has(i,Shift.Sleeping));
                yield return Visit(Dock(i)+Vector3.back*1.88f-Vector3.up*.38f);
                MoveBone(i,Local.transform.position+Vector3.forward*.75f);
                var s=S;var client=s.Get(i);client.stun=4;s.Set(i,client);state.Value=s;
                yield return new WaitForSeconds(.27f);
                if(start==0)yield return Tap(Key.Q);
                yield return Tap(Key.E);
                if(S.Carry(0)!=i)throw new Exception("Net "+i+" got "+S.Carry(0)+" at "+Local.transform.position);
                Keys(Key.E);yield return new WaitForSeconds(1.35f);Keys();yield return new WaitForSeconds(.25f);
                yield return Tap(Key.F);
                if(!S.Has(i,Shift.Sealed) || Held(0)!=i)throw new Exception("Seal "+i);
                yield return Visit(stage+Vector3.back*1.85f);
                yield return Tap(Key.E);
                if(S.platform!=i+1)throw new Exception("Stage "+i+" box "+boxes[i].transform.position);
                while(S.platform>0 && S.phase==Shift.Active)yield return Tap((Key)((int)Key.Digit1+Orders[bookOrder][S.step]-1));
                yield return Tap(Key.F);
                yield return Visit(Plot(i)+Vector3.back*1.85f);
                Keys(Key.E);yield return new WaitForSeconds(3.5f);Keys();
                yield return new WaitForSeconds(.2f);
                if(S.Total!=start+1)throw new Exception("Burial "+start+" got "+S.Total+" target "+Target(Local,false)+" box "+boxes[i].transform.position);
                Debug.Log("QA NIGHT BURIAL "+S.Total);
            }
        }
        yield return new WaitUntil(()=>S.LastCall);
        for(int i=0;i<3;i++){
            if(i%2!=seat)continue;
            yield return Visit(stops[S.Site(i)]+Vector3.back*1.55f);
            if(i==0){NightShot("Tower");yield return new WaitForSeconds(.37f);}
            for(int tries=0;tries<5 && S.Get(i).tuned<2;tries++){
                yield return new WaitUntil(()=>Math.Abs(Shift.Needle(i,net.ServerTime.Time)-.5)<.05);
                yield return Tap(Key.E,.98f);
            }
            if(S.Get(i).tuned!=2)throw new Exception("Tower "+i);
            Debug.Log("QA TOWER PASS "+i);
        }
        yield return new WaitUntil(()=>S.Bells==3);
        if(seat==0){
            yield return Visit(bellPoint+Vector3.back*1.4f);
            yield return Tap(Key.E);
        }
        yield return new WaitUntil(()=>S.phase==Shift.Won);
        if(S.Total!=9 || S.Stats(1).errands!=3 || S.Stats(0).errands!=7 || S.Extras<1)throw new Exception("Night accounting");
        Debug.Log("QA NINE WIN "+S.Total+" bonus "+S.Bonus);
        if(seat==0){
            yield return new WaitForSeconds(4.1f);NightShot("NightReport");
            yield return new WaitForSeconds(.7f);ReturnToLobby();
        }
        yield return new WaitUntil(()=>LobbyOpen);
        yield return new WaitForSeconds(.58f);ReadyRpc(true);
        yield return new WaitUntil(()=>S.round==2 && S.phase==Shift.Active);
        if(S.Total!=0 || S.Bonus!=0 || S.Stats(1).errands!=0)throw new Exception("Night reset");
        Debug.Log("QA NIGHT RESTART PASS");
        yield return new WaitForSeconds(seat==0?2:1);Application.Quit();
    }
}
#endif

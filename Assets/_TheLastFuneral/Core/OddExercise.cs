#if PARISH_QA
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    static bool JobsTrial=>Array.IndexOf(Environment.GetCommandLineArgs(),"-odd")>=0;
    IEnumerator TestPortraits(){
        if(S.Job!=1 || S.Relic(0))throw new Exception("Expected portraits");
        Keys(Key.Tab);yield return new WaitForSeconds(.32f);NightShot("JobList");Keys();
        yield return Tap(Key.M);NightShot("JobPins");yield return Tap(Key.M);
        for(int i=0;i<3;i++){
            var subject=Subject(i);
            yield return Visit(subject+Vector3.back*3.2f);
            if(!Framed(Local,i))throw new Exception($"Photo position {i} {Local.transform.position} {subject}");
            yield return ExpectPact(()=>PoseClock(JobTime,i)<1.4f && (i!=0 || Alone || Act(1)!=0),"smile");
            if(i==0 && !Alone)NightShot("Photobomb");
            if(i==1)NightShot("Camera");
            yield return Tap(Key.E);
            yield return ExpectPact(()=>S.Job!=1 || S.Printed(i),"portrait "+i);
            if(i==1){NightShot("Print");yield return new WaitForSeconds(.35f);}
        }
        if(S.PageNumber!=2 || S.contracts!=1)throw new Exception("Theft locked");
        Debug.Log("QA PORTRAITS PASS");
    }
    IEnumerator TestRehearsal(int seat){
        yield return ExpectPact(()=>S.Job==2,"rehearsal",50);
        yield return Visit(new Vector3(seat==0?-.8f:.8f,0,-3.7f));
        for(int k=0;k<4;k++){
            yield return ExpectPact(()=>S.Job==2 && S.work==k && (seat==0 || S.partner==1),"partner "+k);
            int cue=S.PoseFor(seat);
            if(k==0 && seat==0){NightShot("Rehearsal");yield return new WaitForSeconds(.32f);}
            yield return Tap(cue==1?Key.Z:cue==2?Key.X:Key.C);
            yield return ExpectPact(()=>S.work!=k || S.Job!=2,"pose "+k);
            if(k==0 && seat==0)NightShot("DanceCrew");
            yield return new WaitForSeconds(1.24f);
        }
        if(S.contracts!=2)throw new Exception("Missed routine");
        Debug.Log("QA REHEARSAL PASS "+seat);
    }
    IEnumerator TestCup(){
        if(S.Job!=3 || S.Relic(0))throw new Exception("Expected football");
        yield return Visit(new Vector3(0,0,-3.22f));
        yield return new WaitForSeconds(.63f);NightShot("Cup");
        for(int i=0;i<3;i++){
            var target=Gate(S.GoalLane);
            var origin=Pitch(Pumpkin.Spot);
            var aim=target-origin;aim.y=0;
            Local.transform.rotation=Quaternion.LookRotation(aim);
            yield return new WaitForSeconds(.2f);
            yield return ExpectPact(()=>Mathf.Abs(Pumpkin.KeeperX(JobTime+.36)-target.x)>3.55f,"goalie",9);
            yield return Tap(Key.E,.14f);
            if(i==1)NightShot("Goal");
            yield return ExpectPact(()=>S.Job!=3 || S.work!=i,"goal "+i,4);
            yield return new WaitForSeconds(.74f);
        }
        if(S.PageNumber!=6 || S.JobPay<90 || !S.Relic(0))throw new Exception("Heart remained locked");
        Debug.Log("QA PUMPKIN PASS 3 goals / fees "+S.JobPay);
    }
}
#endif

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
        yield return new WaitForSeconds(1.2f);yield return Proof("HouseLobby");Begin();
        yield return CallsTest(0,1);
    }
    IEnumerator Proof(string frame){
        if(Application.isBatchMode || Run.serial>1)yield break;
        yield return new WaitForSeconds(.25f);NightShot(frame);
        yield return new WaitForSeconds(.28f);
    }
    IEnumerator RoadTrial(int seat,int crew,Duty section){
        yield return ExpectPact(()=>Run.step==section,"boarding "+section,60);
        yield return Visit(Run.Car+Vector3.back*1.95f+Vector3.right*(seat-1));
        yield return Tap(Key.E,.36f);
        yield return ExpectPact(()=>Run.Riding(seat),"board "+seat);
        yield return ExpectPact(()=>Run.riders==(1<<crew)-1,"all passengers");
        if(seat==0)Debug.Log("QA ALL ABOARD "+Run.riders);
        yield return new WaitForSeconds(.56f);
        float deadline=Time.time+29;
        bool shot=false;
        while(Run.step==section && Time.time<deadline){
            if(Run.driver==seat)Keys(Key.W);
            if(Run.timeLeft>0 && (seat==2 || crew==1))RequestCall(OrderKey.Special);
            if(seat==0 && Run.clock>4 && !shot && Run.serial==1){
                NightShot(section==Duty.Out?"Outbound":"Load");shot=true;
            }
            yield return null;
        }
        Keys();
        if(Run.step==section)throw new Exception("Stalled on route "+Run.miles);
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
            yield return Walk(new Vector3(0,0,10.5f),.5f,true);
            yield return Walk(new Vector3(target.x,0,10.5f),.57f,true);
        }
        yield return Walk(target,.74f,true);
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
        if(solo)Time.timeScale=Application.isBatchMode?4:2;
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
                yield return Visit(LetterAt(Run)+Vector3.back*.39f);
                yield return Tap(Key.R,.23f);
                if(Run.heirloom!=1)throw new Exception("Missing letter");
                yield return Visit(Souvenir(Run)+Vector3.back*.39f);
                yield return Tap(Key.E,.25f);
                if(Run.step!=Duty.Catch)throw new Exception("No keepsake");
                yield return Visit(Run.offer.House+Vector3.back*2.44f);
                yield return Proof("Lure");
                if(call==1 && !Application.isBatchMode){Keys(Key.Tab);yield return Proof("Ledger");Keys();}
                yield return Tap(Key.Q,.27f);
                yield return ExpectPact(()=>CanCatch(Run),"lure");
                for(int i=0;i<6 && Run.step==Duty.Catch;i++){
                    yield return Visit(Run.patient+Vector3.back*.36f);
                    if(Run.lure<=0){yield return ExpectPact(()=>Run.guard<=0,"recharge");yield return Tap(Key.Q,.26f);}
                    yield return ExpectPact(()=>CanCatch(Run),"catch window");
                    yield return Tap(Key.E,.23f);
                }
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
                yield return ExpectPact(()=>Run.step==Duty.Lift && Run.lead==0,"porter",40);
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
            if(seat==0){
                yield return PushTrial(Duty.Grave);
                Keys(Key.E);yield return ExpectPact(()=>Run.step==Duty.Lower,"dig");Keys();
                yield return new WaitForSeconds(.41f);
                yield return Proof("Lower");
                for(int j=0;j<10;j++)yield return Tap(j%2==0?Key.Q:Key.E,.23f);
                Keys(Key.E);yield return ExpectPact(()=>Run.step==Duty.Receipt,"fill");Keys();
                yield return Proof("Receipt");
                int money=Run.cash;
                RequestCall(OrderKey.Work);
                yield return new WaitForSeconds(.87f);
                if(Run.completed!=call || Run.cash!=money)throw new Exception("Repeat payment");
                yield return Tap(Key.E,.42f);
            }else{
                yield return ExpectPact(()=>Run.step==Duty.Dig,"plot",55);
                yield return Visit(Run.cot+Vector3.right*.69f*seat);
                Keys(Key.E);yield return ExpectPact(()=>Run.step==Duty.Lower,"assist");Keys();
                yield return ExpectPact(()=>Run.step==Duty.Receipt,"receipt",30);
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

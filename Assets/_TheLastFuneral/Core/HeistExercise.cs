#if PARISH_QA
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    IEnumerator SoloHeist(){
        pad=Keyboard.current??InputSystem.AddDevice<Keyboard>();
        if(Mouse.current==null)InputSystem.AddDevice<Mouse>();
        yield return new WaitForSeconds(1.6f);
        NightShot("HeistMenu");yield return new WaitForSeconds(.48f);
        Go(4);yield return new WaitForSeconds(.42f);NightShot("HeistGuide");yield return new WaitForSeconds(.4f);Home();
        Connect(true);
        yield return ExpectPact(()=>Local && Slot(Local)==0,"solo");
        yield return new WaitForSeconds(1.1f);NightShot("HeistCrew");
        yield return Tap(Key.Y);NightShot("HeistEmotes");yield return Tap(Key.Escape);
        if(!JobsTrial)difficulty.Value=Shift.HeistMode;
        Begin();yield return new WaitForSeconds(1.1f);yield return Tap(Key.Space);
        yield return HeistExercise(0);
    }
    void PinRunner(int i,Vector3 p,int stun){
        MoveBone(i,p);var s=S;var v=s.Get(i);v.stun=stun;v.resting=0;v.shouting=0;s.Set(i,v);s.chorus=0;state.Value=s;
    }
    IEnumerator HeistExercise(int seat){
        void Check(bool ok,string m){
            if(!ok)throw new Exception($"Heist {m} seat={seat} act={S.ActIndex} phase={S.phase} light={S.Flame(seat)} bone={S.Carry(seat)} held={Held(Local.OwnerClientId)} tags={S.tags} target={Target(Local,false)} street={StreetTarget(Local)}");
        }
        Check(S.Heist && S.ActIndex==0 && S.Odd==JobsTrial,"default");
        bool solo=Alone;
        Debug.Log("QA HEIST START "+seat);
        if(seat==0){
            int frame=Time.frameCount;float begin=Time.realtimeSinceStartup;
            var s=S;s.siteOffset=4;s.stride=2;s.errand=s.Vault(4);state.Value=s;
            yield return Visit(new Vector3(0,0,-10));
            NightShot("HeistHUD");
            yield return Tap(Key.I);Check(picker==Tools,"tools");NightShot("HeistTools");
            yield return Tap(Key.Digit3);Check(Gear(0)==2,"shovel");
            yield return Tap(Key.M);NightShot("HeistMap");yield return Tap(Key.M);
            yield return new WaitForSeconds(.7f);
            PinRunner(0,new Vector3(0,0,-7.8f),0);
            yield return ExpectPact(()=>S.Get(0).shouting==1,"warning",4);
            yield return new WaitForSeconds(.28f);NightShot("Shriek");
            yield return ExpectPact(()=>S.Stats(0).fright>0,"fright",3);
            Debug.Log("QA SHRIEK HIT PASS");
            yield return new WaitForSeconds(2.2f);
            PinRunner(0,new Vector3(0,0,-7.8f),0);
            yield return ExpectPact(()=>S.Get(0).shouting==1,"warning 2",4);
            yield return Tap(Key.C);
            Check(S.Get(0).shouting==0 && S.Stats(0).fright==0,"dodge");
            Debug.Log("QA SHRIEK DODGE PASS");
            yield return new WaitForSeconds(2.96f);
            for(int i=0;i<3;i++){
                var dock=Dock(i);dock.y=0;
                yield return Visit(dock+Vector3.back*1.87f);
                PinRunner(i,dock+Vector3.back*.64f,i==0?0:6);
                if(i==0)yield return ExpectPact(()=>S.Get(0).shouting==1,"catch warning",4);
                yield return new WaitForSeconds(.23f);
                yield return Tap(Key.E);
                Check(S.Carry(0)==i,"catch "+i);
                if(i==0){
                    Check(S.Get(0).shouting==0 && S.Stats(0).fright==0,"cancel");
                    Debug.Log("QA SHRIEK INTERRUPT PASS");
                    NightShot("Cradle");yield return Tap(Key.T);NightShot("PairCarry");yield return Tap(Key.T);
                }
                yield return Tap(Key.E);
                Check(S.Has(i,Shift.Sealed),"secured "+i);
            }
            Check(S.ActIndex==Shift.Theft,"theft");
            Debug.Log("QA THREE LIDS PASS");
            if(S.Odd)yield return TestPortraits();
            yield return Visit(LightPoint(0)+Vector3.back*1.6f);
            yield return Tap(Key.E);
            Check(S.Flame(0)==0,"steal");
            yield return Visit(new Vector3(-5,0,-10.65f));
            if(!solo){
                yield return ExpectPact(()=>RelayTarget(Local)==1,"receiver");
                yield return new WaitForSeconds(.4f);NightShot("Handoff");
                yield return Tap(Key.H);
                yield return ExpectPact(()=>S.Flame(1)==0,"pass");
                keeper.Value=Seat(1).transform.position+Vector3.forward*4.3f-Vector3.up;
                decideAt=0;
                yield return ExpectPact(()=>S.tell==2,"collector",7);
                NightShot("Collector");
                yield return ExpectPact(()=>S.Stats(1).snared>0,"tag");
                yield return Visit(new Vector3(-5,0,-9.7f));
                yield return Tap(Key.E);
                Check(S.rescues==1,"help");
                yield return ExpectPact(()=>S.Has(0,Shift.Blessed),"client deposit",15);
                Debug.Log("QA LIGHT PASS / COLLECTOR / RESCUE PASS");
            }else{
                yield return Tap(Key.F);Check(S.Flame(0)<0 && S.Get(0).onGround==1,"put down");
                yield return Tap(Key.E);Check(S.Flame(0)==0,"recover");
                keeper.Value=Local.transform.position+Vector3.forward*6-Vector3.up;decideAt=0;
                yield return ExpectPact(()=>S.pursuit==1,"chase");
                NightShot("Pursuit");yield return Tap(Key.R);Check(S.feint>0,"decoy");
                yield return Tap(Key.Q);Check(S.Stats(0).recover>0,"dash");
                yield return Visit(new Vector3(-5,0,-6.75f));yield return Tap(Key.E);
                Check(S.Has(0,Shift.Blessed),"return");
                Debug.Log("QA DROP / DECOY / DASH PASS");
            }
            for(int i=1;i<3;i++){
                Vector3 source=LightPoint(i);
                yield return Visit(source+Vector3.back*1.38f);yield return Tap(Key.E);
                Check(S.Flame(0)==i,"light "+i);
                var dock=Dock(i);dock.y=0;
                yield return Visit(dock+Vector3.back*1.75f);yield return Tap(Key.E);
                Check(S.Has(i,Shift.Blessed),"deliver "+i);
            }
            if(S.Odd)yield return TestRehearsal(0);
            Check(S.ActIndex==2,"funeral");
            for(int i=0;i<3;i++){
                var dock=Dock(i);dock.y=0;
                yield return Visit(dock+Vector3.back*1.77f);yield return Tap(Key.F);
                Check(Lead(i,Local),"lift "+i);
                yield return Visit(Plot(i)+Vector3.back*1.85f);
                if(i==1)yield return Tap(Key.T);
                Keys(Key.E);yield return new WaitForSeconds(.16f);
                if(i==0)NightShot("DigDown");else if(i==1)NightShot("CrewDig");
                yield return new WaitForSeconds(.25f);
                if(i==0)NightShot("DigUp");
                float end=Time.time+5.8f;int keyUps=0;
                while(S.Count==i && Time.time<end){
                    if(!pad[Key.E].isPressed){keyUps++;Keys(Key.E);}
                    yield return null;
                }
                Debug.Log($"QA PLOT {i} dig={S.Get(i).dig} fill={S.Get(i).fill} keyUps={keyUps} target={Target(Local,false)}");
                Keys();yield return new WaitForSeconds(.25f);
                if(i==1)yield return Tap(Key.T);
                Check(S.Count==i+1,"bury "+i);
            }
            if(S.Odd)yield return TestCup();
            Check(S.ActIndex==3 && S.phase==Shift.Active,"heart stage");
            Debug.Log("QA HEIST THREE BURIALS PASS");
            yield return Visit(stage+Vector3.back*1.85f);
            yield return Tap(Key.E);Check(S.Flame(0)==0,"heart");
            yield return Tap(Key.R);NightShot("Heart");
            int bonus=S.Bonus;
            if(!solo){
                yield return Visit(stops[S.Vault(3)]+Vector3.back*1.3f);yield return Tap(Key.E);
                Check(S.stolenSeal==1 && S.Bonus==bonus,"seal");
            }
            yield return Visit(stops[8]+Vector3.forward);yield return Tap(Key.E);
            Check(S.phase==Shift.Won && S.Bonus==bonus+(solo?0:120),"crossing");
            if(!Application.isBatchMode)Debug.Log($"QA HEIST FPS {(Time.frameCount-frame)/(Time.realtimeSinceStartup-begin):F1} {Screen.width}x{Screen.height} {Time.realtimeSinceStartup-begin:F2}s");
        }else if(seat==1){
            if(S.Odd){
                yield return ExpectPact(()=>S.Job==Shift.Portrait,"portrait start",70);
                yield return Visit(Subject(0)+Vector3.left*.83f);
                float stop=Time.time+19;
                while(!S.Printed(0) && S.Job==Shift.Portrait && Time.time<stop)yield return Tap(Key.X,1.29f);
                yield return ExpectPact(()=>S.tips>=10,"photobomb");
                Debug.Log("QA PHOTOBOMB PASS");
            }
            yield return ExpectPact(()=>S.ActIndex==1 && S.Job==0,"roundup",95);
            yield return Visit(new Vector3(-5,0,-8));
            StreetRpc(Pick,0,S.round,1,-5);
            yield return ExpectPact(()=>S.Flame(1)==0,"receive");
            yield return ExpectPact(()=>S.Stats(1).snared>0,"snared");
            yield return ExpectPact(()=>S.rescues==1 && S.Stats(1).snared==0,"saved");
            yield return Tap(Key.E);Check(S.Flame(1)==0,"relift");
            yield return Visit(new Vector3(-5,0,-6.7f));yield return Tap(Key.E);
            yield return ExpectPact(()=>S.Has(0,Shift.Blessed),"deposit");
            Debug.Log("QA GUEST RECOVERED PASS");
            if(S.Odd)yield return TestRehearsal(1);
        }
        yield return ExpectPact(()=>S.phase==Shift.Won,"win",175);
        Check(S.Count==3 && S.stolenSeal==(solo?0:1) && (solo || S.rescues==1 && S.Stats(1).lamps==1),"end");
        if(S.Odd){Check(S.contracts==3 && S.JobPay>=90,"fees");Debug.Log("QA SEVEN CHAPTERS PASS");}
        Debug.Log("QA HEIST WIN seal="+S.stolenSeal);
        if(seat==0){yield return new WaitForSeconds(4.4f);NightShot("HeistReport");yield return new WaitForSeconds(.55f);ReturnToLobby();}
        yield return ExpectPact(()=>LobbyOpen,"lobby");
        yield return new WaitForSeconds(.55f);
        if(solo)Begin();else ReadyRpc(true);
        yield return ExpectPact(()=>S.phase==Shift.Active && S.round==2,"replay");
        Check(S.ActIndex==0 && S.tags==0 && S.stolenSeal==0 && S.Bonus==0 && S.Flame(0)<0,"reset");
        Debug.Log("QA HEIST RESTART PASS");
        yield return new WaitForSeconds(seat==0?1.5f:.7f);Application.Quit();
    }
}
#endif

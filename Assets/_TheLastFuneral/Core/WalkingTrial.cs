#if PARISH_QA
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Route observer for the solo build. Read targets, send normal input events, measure the result.
// No warps, forced catches, overrides to the clock, map, inventory or other actors.
public partial class Funeral {
    IEnumerator WalkingTrial(){
        pad=Keyboard.current??InputSystem.AddDevice<Keyboard>();
        var mouse=Mouse.current??InputSystem.AddDevice<Mouse>();
        yield return new WaitForSeconds(1.1f);
        Connect(true);
        yield return ExpectPact(()=>Local && Slot(Local)==0,"walk spawn");
        yield return new WaitForSeconds(.7f);
        JobRpc(3);yield return new WaitForSeconds(.6f);
        Begin();yield return new WaitForSeconds(1.5f);
        yield return Tap(Key.Space,.55f);
        float start=Time.time,refresh=-1,stuckAt=start,checkAt=start,click=0;
        int logAt=0,stageNo=-1,aim=-1,hits=0,attempts=0,lastCount=0,lastPartner=0;
        bool wasHit=false;
        Vector3 prev=Local.transform.position,last=prev;
        float metres=0;
        void Note(string text)=>Debug.Log($"FIELD {Time.time-start:F1}s {metres:F1}m suspicion={S.suspicion} {text}");
        Note($"start mode {S.level} role {Role(0)} pos {prev} clock {S.remaining}");
        yield return Tap(Key.M,.68f);
        Note($"map {mapOpen}");yield return Tap(Key.M,.22f);
        yield return Tap(Key.I,.51f);Note($"picker {picker}");yield return Tap(Key.Digit4,.23f);
        yield return Tap(Key.T,.5f);Note($"follow {follow}");yield return Tap(Key.T,.5f);
        float deadline=start+145;
        while(Time.time<deadline && S.phase==Shift.Active){
            var tr=Local.transform;
            Vector3 p=tr.position;metres+=Distance(prev,p);prev=p;
            int chapter=S.PageNumber;
            if(stageNo!=chapter){
                stageNo=chapter;aim=-1;Note($"chapter {chapter+1}");refresh=Time.time+.45f;
                NightShot("Walk"+chapter);
            }
            if(S.Stats(0).fright>0 && !wasHit){hits++;Note("shriek landed");}
            wasHit=S.Stats(0).fright>0;
            int value=S.captures+S.Locked+S.Lit+S.Count+S.tags+S.contracts;
            if(value!=lastCount || lastPartner!=S.work){
                lastCount=value;lastPartner=S.work;
                Note($"caught {S.captures} lids {S.Locked} lights {S.Lit} buried {S.Count} tags {S.tags} job {S.Job} progress {S.work}");
            }
            if(Time.time>=checkAt){
                if(Distance(last,p)>.48f){last=p;stuckAt=Time.time;}
                checkAt=Time.time+.26f;
            }
            int carry=S.Carry(0),flame=S.Flame(0),box=Held(Local.OwnerClientId);
            Vector3 goal=p;
            int Nearest(System.Func<int,bool> allowed,System.Func<int,Vector3> position){
                int result=-1;float distance=1000;
                for(int n=0;n<3;n++)if(allowed(n) && Distance(p,position(n))<distance){
                    distance=Distance(p,position(n));result=n;
                }
                return result;
            }
            Key press=Key.None;
            bool fire=false,hold=false;
            float reach=1.9f;
            if(chapter==0){
                if(carry>=0){goal=boxes[carry].transform.position;press=Key.E;}
                else{
                    if(aim<0 || !S.Has(aim,Shift.Loose))aim=Nearest(i=>S.Has(i,Shift.Loose),Bones);
                    if(aim<0)break;
                    goal=Bones(aim);fire=true;reach=4.05f;
                }
            }else if(chapter==1){
                aim=NearestPlate(Local);if(aim<0)break;
                goal=Subject(aim);reach=4.7f;
                if(Smiling(JobTime,aim) && Framed(Local,aim))press=Key.E;
            }else if(chapter==2 || chapter==6){
                if(flame<0){
                    aim=Nearest(i=>S.Relic(i),LightPoint);if(aim<0)break;
                    goal=LightPoint(aim);
                }else goal=chapter==2?boxes[flame].transform.position:stops[8];
                press=Key.E;
            }else if(chapter==3){
                goal=danceFloor;reach=3.5f;
                int pose=S.PoseFor(0);press=pose==1?Key.Z:pose==2?Key.X:Key.C;
            }else if(chapter==4){
                if(box>=0)aim=box;
                else if(aim<0 || S.Has(aim,Shift.Buried) || S.Get(aim).fill==0)
                    aim=Nearest(i=>!S.Has(i,Shift.Buried),i=>boxes[i].transform.position);
                if(aim<0)break;
                hold=box>=0 || S.Get(aim).fill>0;
                goal=hold?Plot(aim):boxes[aim].transform.position;
                press=hold?Key.E:Key.F;reach=hold?1.87f:2.3f;
            }else{
                goal=Pitch(matchBall.Value);reach=2.25f;press=Key.E;
            }
            bool canSee=Clear(p,goal);
            var dir=TurnToward(p,goal)-p;
            float d=Distance(goal,p);
            bool near=d<=reach && canSee;
            if(chapter==5 && near)dir=Gate(S.GoalLane)-goal;
            dir.y=0;
            float angle=Vector3.SignedAngle(tr.forward,dir,Vector3.up);
            if(Time.time-start>logAt){
                Note($"pos {p} dir {tr.forward} object {aim} d={d:F1} turn={angle:F1} held={box} action={Target(Local,false)}");
                logAt+=6;
            }
            float now=Time.time;
            if(Mathf.Abs(angle)>1.3f){
                float move=Mathf.Clamp(angle,-6,6)/(.1f*sensitivity);
                InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2(move,0));
            }
            if(now<refresh){Keys();yield return null;continue;}
            bool block=now-stuckAt>1.35f && !near;
            if(!near && Mathf.Abs(angle)<38){
                if(block)Keys(Key.W,Key.Space,(int)now%2==0?Key.A:Key.D);
                else if(S.pursuit==1 && S.feint==0 && S.Stats(0).whistle==0)Keys(Key.W,Key.R);
                else if(d>6.3f || fire)Keys(Key.LeftShift,Key.W);
                else Keys(Key.W);
            }else if(near && Mathf.Abs(angle)<(chapter==5?4:18) && now>click){
                if(fire){
                    attempts++;
                    InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));
                    Keys();click=now+.42f;
                }else if(press!=Key.None){
                    Keys(press);
                    if(!hold)click=now+(chapter==3?1.5f:chapter==5?1.2f:.49f);
                }else Keys();
            }else Keys();
            if(mouse.leftButton.isPressed)
                InputSystem.QueueStateEvent(mouse,new MouseState());
            yield return null;
        }
        Keys();
        Note($"stop page {S.PageNumber+1} phase {S.phase} casts {attempts} hits {hits} captures {S.captures} secured {S.Locked} photos {S.Photos} tips {S.tips}");
        yield return new WaitForSeconds(.8f);Application.Quit();
    }
}
#endif

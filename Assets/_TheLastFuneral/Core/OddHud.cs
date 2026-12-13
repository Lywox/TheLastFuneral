using UnityEngine;

public partial class Funeral {
    void ChapterLine(float x,float y){
        int count=S.Odd?7:4;
        float span=228f/count;
        for(int i=0;i<count;i++)RectFill(x+i*span,y,span-4,3,i<S.PageNumber?Jade:i==S.PageNumber?Poppy:Fade(Chalk,.25f));
    }
    void JobLedger(float mid){
        float x=mid-349;
        RectFill(0,top,width,screenH,Fade(Ink,.55f));Sheet(x,72,698,566);
        Text(x+34,96,454,52,"Tonight’s assignments",37,Chalk,false,true);
        Cut(x+515,104,152,36,Pulp);
        Type(x+515,104,152,36,"JOB PAY   $"+S.JobPay,17,Soot,true);
        for(int i=0;i<7;i++){
            float y=164+i*50;
            bool current=S.PageNumber==i;
            if(current)Cut(x+24,y,650,44,Slate,false);
            Color ink=current?Pulp:S.PageNumber>i?Jade:Dim;
            if(i<S.PageNumber)Glyph("check",x+56,y+22,22,Jade);
            else Type(x+34,y,44,45,"0"+(i+1),18,ink,true);
            Type(x+92,y,185,45,jobPages[i],19,ink);
            Text(x+278,y,388,45,commissions[i],16,ink);
        }
        RectFill(x+36,524,626,1,Rule);
        Type(x+39,534,627,31,"Extra jobs   "+S.contracts+"/3     •     Tips   $"+S.tips+"     •     Rescues   "+S.rescues+"     •     All bonuses   $"+S.Bonus,16,Jade);
        Type(x+39,574,633,32,"Side jobs   "+S.Extras+"/3      Organ    /    Two supplies    /    Splash and catch",16,Brass);
    }
    void JobHud(float mid,int seat){
        int job=S.Job;
        bool photo=job==Shift.Portrait,dance=job==Shift.Rehearsal;
        var p=Local.transform.position;
        int progress=photo?S.Photos:S.work;
        Stamp(darkTop,0,top,width,178-top,Fade(Ink,.87f));
        Stamp(darkBottom,0,500,width,236-top,Fade(Ink,.8f));
        Cut(27,26,336,101,Fade(Ink,.94f),false);
        Cut(39,36,49,45,Poppy);
        Type(39,37,49,45,"0"+(S.PageNumber+1),22,Chalk,true);
        Text(103,34,252,39,jobPages[S.PageNumber],28,Chalk,false,true);
        ChapterLine(105,77);
        Type(45,88,309,30,commissions[S.PageNumber],16,Pulp);
        Cut(mid-80,22,160,46,Ink);Glyph("clock",mid-51,45,20,Brass);
        Type(mid-37,22,99,47,$"{S.remaining/60:00}:{S.remaining%60:00}",29,Chalk,true);
        float right=width-303;
        Cut(right,26,276,86,Ink,false);
        Type(right+18,32,238,34,(photo?"PRINTS":dance?"ROUTINE":"GOALS")+"     "+progress+" / "+(dance?4:3),20,Jade);
        Type(right+18,70,239,31,"JOB PAY   $"+S.JobPay+"     +$30 ON FINISH",15,Pulp);
        if(picker!=0)return;
        labels.Clear();
        labels.Add(new Rect(0,top,356,164-top));labels.Add(new Rect(mid-159,top,318,155-top));labels.Add(new Rect(right,top,302,153-top));
        for(int i=0;i<4;i++)if(i!=seat && Seat(i))Mark(Seat(i).transform.position+Vector3.up*1.4f,Worker(i),Jade);
        string hint,key="",extra="";
        Color accent=Jade;
        if(photo){
            int i=NearestPlate(Local);if(i<0)return;
            var q=Subject(i);
            bool aimed=Framed(Local,i),open=Smiling(JobTime,i);
            Destination(mid,p,q,places[S.Plate(i)]);
            float d=Distance(p,q);
            accent=aimed && open?Jade:aimed?Poppy:Pulp;
            hint=d>9?"Move within 9 m":d<1.23f?"Step back a little":!aimed?"Face the ghost":!open?"Wait for a smile":"Take the portrait";
            if(aimed && open)key="LMB";
            extra="A friend posing beside the ghost earns $10";
            for(int n=0;n<3;n++)if(!S.Printed(n) && (i!=n || !aimed) && Clear(p,Subject(n)))Mark(Subject(n)+Vector3.up*2.63f,"Ghost "+(n+1),Pulp);
            foreach(int x in frameEdges)foreach(int y in frameEdges){
                float a=mid+x*177,b=350+y*155;
                RectFill(a-(x>0?38:0),b,38,3,accent);RectFill(a,b-(y>0?38:0),3,39,accent);
            }
            Glyph("diamond",mid,350,13,accent);
            if(aimed){
                Cut(mid-113,494,226,36,Ink);
                Type(mid-110,493,220,33,open?"SMILE":"TURNING",16,accent,true);
                float now=PoseClock(JobTime,i);
                RectFill(mid-102,522,204*(open?1-now/2.38f:(4-now)/1.62f),3,accent);
            }
        }else if(dance){
            int move=S.PoseFor(seat);
            bool near=OnFloor(p),done=S.partner==seat+1;
            Destination(mid,p,danceFloor,"Rehearsal circle");
            if(!near)Mark(danceFloor+Vector3.up*1.35f,"Stand in the ring",Jade);
            for(int i=0;i<4;i++)if(Seat(i) && playersOnStage[i])
                Mark(playersOnStage[i].transform.position+Vector3.up*2.25f,i==seat?"Your cue":Worker(i),i==seat?Brass:Chalk);
            key=near && !done?gestureKeys[move]:"";
            hint=!near?"Join the circle":done?"Waiting for a partner":gesturesAtWake[move];
            extra=CrewCount()<2?"Solo rehearsal    /    Match your cue":S.partner==0?"Two workers must match their own cues":Worker(S.partner-1)+" posed    /    "+S.beatLeft+"s for a second worker";
            for(int i=1;i<=3;i++){
                float x=mid+(i-2)*156-73;
                Cut(x,488,146,50,i==move?Jade:Ink);
                Type(x+1,489,144,50,gestureKeys[i]+"    "+gesturesAtWake[i],17,i==move?Soot:Pulp,true);
            }
        }else{
            Vector3 ball=Pitch(matchBall.Value);int gate=S.GoalLane;
            float distance=Distance(p,ball);
            bool ready=distance<2.8f;
            Destination(mid,p,ready?Gate(gate):ball,ready?gateNames[gate]+" goal":"Pumpkin");
            if(!ready)Mark(ball+Vector3.up*1.05f,"Pumpkin",Brass);
            Mark(Gate(gate)+Vector3.up*3.02f,"Score here",Jade);
            key=ready?"LMB":"";
            hint=ready?"Kick where you face":"Get near the pumpkin";
            extra="RMB   Short pass      /      R   Return a stopped ball";
            if(ready && MainView){
                var dir=Local.transform.forward;
                for(int i=1;i<=10;i++){
                    var at=ball+dir*(i*.51f);
                    if(at.z>Pumpkin.Line || at.z<Pumpkin.Back || Mathf.Abs(at.x)>Pumpkin.Rail)break;
                    var spot=MainView.WorldToViewportPoint(at);
                    if(spot.z>.12f)RectFill(spot.x*width-2,top+(1-spot.y)*screenH-2,4,4,Jade);
                }
            }
            Glyph("diamond",mid,352,14,Chalk);
            Cut(28,135,258,42,Ink);
            Type(29,135,256,42,gateNames[gate].ToUpperInvariant()+"    /    MINT GATE",17,Jade,true);
        }
        bool performing=Act(seat)!=0 && dance;
        if(!performing && stageFlash>Time.time){
            Cut(mid-193,136,386,42,Pulp);
            Type(mid-193,136,386,42,"NEW JOB    /    "+jobPages[S.PageNumber].ToUpperInvariant(),18,Soot,true);
        }else if(!performing && noteUntil>Time.time && settings.captions && note.Length!=0){
            Cut(mid-236,128,472,37,Ink);Type(mid-236,128,472,37,note,16,Chalk,true);
        }
        Cut(mid-203,563,406,57,Ink);
        if(key!="")MiniKey(mid-178,579,61,key,accent);
        Type(mid-202+(key!=""?69:0),563,key!=""?332:404,57,hint,23,accent,true);
        Type(mid-300,628,600,33,extra,18,Pulp,true);
        Type(mid-360,669,720,29,"TAB     Job sheet       /       M     Map       /       Y     Emotes       /       T     Camera",15,Chalk,true);
    }
    static readonly int[] frameEdges={-1,1};
    void ShowPrint(){
        if(Time.time<showPrintUntil && printPhoto){
            float x=width-265+Mathf.Pow(Mathf.Clamp01((Time.time-showPrintUntil+.30f)/.30f),2)*270;
            Cut(x,184,232,262,Pulp,false);
            GUI.color=Color.white;
            GUI.DrawTexture(new Rect(x+10,194,212,212),printPhoto);
            Type(x+6,407,220,37,printCaption,18,Soot,true);
        }
        if(Time.time<photoFlash)RectFill(0,top,width,screenH,Fade(Pulp,(photoFlash-Time.time)*2.7f));
    }
}
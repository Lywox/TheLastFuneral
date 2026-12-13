using UnityEngine;
using UnityEngine.InputSystem;
using System.Net;
using System.Net.Sockets;
using System.Linq;

public partial class Funeral
{
    float jobUntil;
    bool Tracking=>!S.Yard && (lanternOn || (Local && Gear(Slot(Local))==1));
    string lan;
    bool policies,credits,contacts,mapOpen;
    static string Addresses() {
        try {return string.Join("   /   ",Dns.GetHostAddresses(Dns.GetHostName())
            .Where(a=>a.AddressFamily==AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
            .Select(a=>a.ToString()));} catch {return "UDP 7777";}
    }
    int CrewCount() {
        int count=0;
        foreach(var obj in net.SpawnManager.SpawnedObjectsList) if(obj.IsPlayerObject) count++;
        return count;
    }
    string TaskName(int i) => S.LastCall?(S.Get(i).tuned==2?"In tune":"Bell "+(char)('A'+i)):
        S.Has(i,Shift.Sleeping)?(S.watch==1?"Echo":S.Get(i).courier>0?"En route":"Flame"):S.Has(i,Shift.Buried)?"At rest":S.Get(i).fill>0?"Fill":S.Get(i).carrier>0?"Return":S.Has(i,Shift.Loose)?"Catch!":!S.Has(i,Shift.Sealed)?"Seal":S.platform==i+1?"Ritual":!S.Has(i,Shift.Blessed)?"Chapel":!S.Has(i,Shift.Dug)?"Dig":"Bury";
    string NextTask() {
        int bone=S.Carry(Slot(Local));
        if(bone>=0) return "Return "+names[bone]+" to the same letter coffin";
        if(S.LastCall || S.Flame(Slot(Local))>=0)return FieldObjective();
        if(S.platform>0) return "Complete the rite inside the chapel";
        for(int i=0;i<3;i++) if(!S.Has(i,Shift.Buried|Shift.Loose|Shift.Sleeping)){
            if(!S.Has(i,Shift.Sealed))return "Seal coffin "+names[i][0];
            if(S.Get(i).fill>0)return "Finish filling plot "+names[i][0];
            if(boxes[i].HeldBy.Value==Empty)return "Lift coffin "+names[i][0]+" with "+CarryKey+(S.Has(i,Shift.Blessed)?" and take it to its plot":" and take it to the chapel");
        }
        if(S.Long && S.watch>0 && !AnyRunner())return FieldObjective();
        return "Aim at a runaway and click to cast the net";
    }
    Camera eyes;
    readonly System.Collections.Generic.List<Rect> labels=new();
    void Mark(Vector3 point,string label,Color color) {
        if(!MainView || !MainView.enabled) return;
        var v=MainView.WorldToViewportPoint(point);
        if(v.z<=0 || v.x<.04f || v.x>.96f || v.y<.18f || v.y>.88f) return;
        float x=width*v.x,y=top+screenH*(1-v.y);
        float w=label.Length*7.3f+23;
        var bounds=new Rect(x-w/2,y-14,w,29);
        foreach(var r in labels) if(bounds.Overlaps(r)){
            bounds.y=r.y-31; y=bounds.y+14;
        }
        if(y<148 || labels.Any(r=>bounds.Overlaps(r))) return;
        labels.Add(bounds);
        Stamp(bloom,x-w*1.36f,y-52,2.72f*w,100,Ink);
        RectFill(x-w*.5f,y-13,w,26,Fade(Ink,.59f));
        Text(x-w/2+1,y-13,w,27,label,14,Color.black,true);Text(x-w/2,y-14,w,27,label,14,color,true);
        Glyph("diamond",x,y+17,9,color);
    }
    void Hud() {
        if(S.Heist){HeistHud();return;}
        labels.Clear();
        labels.Add(new Rect(0,top,316,178-top));
        if(S.pact!=0)labels.Add(new Rect(width*.5f-222,180,444,74));
        if(!eyes) eyes=Local.GetComponentInChildren<Camera>(true);
        int slot=Slot(Local); if(slot<0) return;
        int held=Held(Local.OwnerClientId);
        Stamp(darkTop,0,top,width,172-top,Fade(Ink,.79f));
        Stamp(darkL,0,top,315,152-top,Fade(Ink,.34f));
        Stamp(darkBottom,0,548,width,182-top,Fade(Ink,.8f));
        Glyph("coffin",42,40,28,Brass);
        Text(68,21,180,39,"Burials    "+S.Total+" / "+S.Goal,24,Chalk,false,true);
        RectFill(32,61,196,1,Rule);
        for(int i=0;i<3;i++) {
            var task=TaskName(i); var col=task=="Catch!"?new Color(1,.76f,.57f):task=="At rest"?Teal:Chalk;
            Text(34,68+i*25,113,24,S.LastCall?places[S.Site(i)]:names[i],S.LastCall?14:16,Chalk);
            Text(150,68+i*25,94,24,task,15,col);
            if(S.Has(i,Shift.Buried|Shift.Sleeping) || Act(slot)!=0) continue;
            float d=Distance(Bones(i),Local.transform.position);
            if(S.Has(i,Shift.Loose) && S.Get(i).carrier==0 &&
                (S.tracked>0 || Tracking || (d<18 && Clear(Local.transform.position,Bones(i)))))
                Mark(Bones(i)+Vector3.up*2,(S.Get(i).stun>0?"Stunned  ":kinds[S.Get(i).kind]+"  ")+names[i][0]+"   "+Mathf.CeilToInt(d)+"m",Red);
            if(held!=i && (S.Carry(slot)==i || Distance(Local.transform.position,boxes[i].transform.position)<7))
                Mark(boxes[i].transform.position+Vector3.up*.9f,names[i],Brass);
            if((held==i && S.Has(i,Shift.Blessed)) || Distance(Plot(i),Local.transform.position)<5)
                Mark(Plot(i)+Vector3.up*1.35f,"Plot "+names[i][0],Teal);
        }
        if(Tracking && eyes){
            for(int i=0;i<3;i++) if(S.Has(i,Shift.Loose) && S.Get(i).carrier==0)
                for(int j=0;j<6;j++){
                    var p=tracks[i,j];
                    if(p==Vector3.zero || Distance(p,Local.transform.position)>9)continue;
                    var screen=MainView.WorldToViewportPoint(p+Vector3.up*.09f);
                    if(screen.z>.3f && screen.y>.16f && screen.y<.84f)
                        Glyph("diamond",screen.x*width,top+screenH*(1-screen.y),10,Teal);
                }
        }
        for(int j=0;j<4;j++){
            var mate=Seat(j);
            if(mate && mate!=Local)Mark(mate.transform.position+Vector3.up*1.25f,Worker(j),Teal);
            if(groundTools[j])Mark(groundTools[j].transform.position+Vector3.up*.8f,"B  "+gearNames[lastOnGround[j]],Brass);
        }
        if(FieldAt(S.errand)<0 && Distance(Local.transform.position,stops[S.errand])<20)Mark(stops[S.errand]+Vector3.up*1.6f,"Shipment   /   "+places[S.errand],Teal);
        if(pingUntil>Time.time) Mark(ping,"Crew #"+(pingSeat+1),Teal);
        if(held>=0 && !S.Has(held,Shift.Blessed) && Local.transform.position.z<12)Mark(stage+Vector3.up*4.1f,"Chapel",Brass);
        if(Local.transform.position.z< -9)Mark(new Vector3(4,2,-14),"Tools",Brass);
        if(!S.LastCall && Distance(Local.transform.position,bellPoint)<5) Mark(bellPoint+Vector3.up*2.8f,S.bell==0?"Bell":"Bell "+S.bell+"s",Brass);
        float mid=width*.5f;
        Text(mid-96,16,192,47,$"{S.remaining/60:00}:{S.remaining%60:00}",35,S.remaining<45?Red:Chalk,true,true);
        Divider(mid-79,66,158,Rule);
        Glyph("eye",width-230,41,25,S.suspicion>65?Red:Brass);
        Text(width-206,25,200,31,"Suspicion      "+S.suspicion+"%",17,Chalk);
        RectFill(width-242,66,207,4,Fade(Dim,.35f));RectFill(width-242,66,2.07f*S.suspicion,4,S.suspicion>65?Red:Brass);
        if(S.distraction>0)Text(width-242,82,207,27,"Distracted   "+S.distraction+"s",16,Teal,true);
        if(Act(slot)!=0){
            Text(mid-310,623,620,54,Act(slot)==4?"No laughing in the chapel.":Act(slot)==3?"Perfectly normal.":Act(slot)==2?"Two dancers can distract the guests.":"Over here!",24,Chalk,true,true);
            return;
        }
        RectFill(mid-2,358,4,4,Chalk);
        if(settings.captions && noteUntil>Time.time && note.Length>0){
            Stamp(bloom,mid-411,45,822,125,Fade(Ink,.97f));
            Text(mid-306,89,612,34,note,17,Chalk,true);
        }
        bool ledger=!typing && Keyboard.current?.tabKey.isPressed==true;
        var (action,index)=Target(Local,false);
        FieldHud(mid,action,index,ledger);
        PactHud(mid,slot,held,ledger);
        if(!ledger && S.platform>0 && held<0 && !FieldAction(action) && S.Flame(slot)<0 && (slot+1==S.reader || Distance(Local.transform.position,stage)<7)){
            Panel(mid-290,469,580,90);
            Text(mid-290,481,580,28,"1   Left candle      2   Water      3   Right candle      4   Bell",17,Brass,true);
            string verse="Ask "+Worker(Mathf.Max(0,S.reader-1))+" for the order";
            if(slot+1==S.reader && bookOrder>=0) {
                verse="Your book    ";
                for(int j=0;j<4;j++)verse+=j<S.step?"·   ":j==S.step?"[ "+Orders[bookOrder][j]+" ]   ":Orders[bookOrder][j]+"   ";
            }
            if(S.called!=0)verse="Called    "+S.called+"    "+signNames[S.called];
            else if(slot+1==S.reader && bookOrder>=0)verse+="     V  Call";
            Text(mid-290,512,580,32,verse+"     /     "+S.step+" of 4",18,Teal,true);
        }
        string hint=action=="bell"?(S.bell>0?"Bell ready in "+S.bell+"s":"E   Ring bell"):
            action!=""?"E   "+char.ToUpper(action[0])+action.Substring(1)+" "+names[index]:
            held>=0 && S.Has(held,Shift.Loose)?"Drop the empty coffin before catching "+names[held][0]:
            held>=0?(S.Has(held,Shift.Blessed)?"To plot ":"To chapel   ")+names[held]: NextTask();
        if(FieldAction(action))hint=FieldHint(action,index);
        if(action=="place")hint="Hold E   Place and seal "+names[index][0];
        if(action=="equip") hint="E    Borrow "+new[]{"book","lantern","shovel","net"}[(Gear(slot)+1)%4];
        if(action=="dig") hint="Hold E    Dig "+names[index]+"    "+S.Get(index).dig+"%";
        if(action=="supply")hint="E    Collect shipment   /   "+places[S.errand];
        if(action=="organ")hint="E    Play the organ to distract the guests";
        if(action=="bury")hint="Hold E   Lower and fill  "+names[index]+"    "+S.Get(index).fill+"%";
        if(action.StartsWith("rite")){
            int aim=action[4]-'0';
            int required=slot+1==S.reader && bookOrder>=0?Orders[bookOrder][S.step]:S.called;
            hint=required!=0 && aim!=required?required+"    "+signNames[required]+"     /     Aiming at "+signNames[aim]:"E    "+signNames[aim];
        }
        if(action=="stage") hint=S.rush>0 && index==S.pact-1?"E    Cancel pact and stage normally":
            S.trouble>0 && index==S.pact-1?"E    Stage now   /   +6 suspicion":"E    Put coffin on ritual platform";
        if(action=="refill") hint="E    Refill holy water";
        int response=PactAction(Local);
        if(response>0)hint=response==LightIt?"E    Light the pact lantern":"E    Settle the stowaway";
        if(held>=0){
            Stamp(bloom,mid-245,518,490,78,Ink);
            var v=S.Get(held);
            Text(mid-200,542,400,33,(v.helper>0?"Pair carry":"Carrying alone")+"   /   Stability "+v.stability+"%",16,v.stability<35?Red:Teal,true);
        }
        var (carry,n)=Target(Local,true);
        if(carry!="") hint+="      /      F   "+(carry==Return?"Return flame":carry=="release"?"Release":carry=="assist"?"Assist":held>=0?"Drop":"Carry "+names[n]);
        if(settings.bind==1)hint=hint.Replace("E   ","~   ").Replace("F   ","E   ").Replace("~   ","F   ").Replace("Hold E ","Hold F ");
        float length=Mathf.Clamp(hint.Length*8.9f+54,220,720);
        Stamp(bloom,mid-length,543,length*2,117,Fade(Ink,.98f));
        Text(mid-410,584,820,39,hint,19,Color.black,true);
        Text(mid-410,583,820,39,hint,19,Chalk,true);
        int gear=Gear(slot);
        Glyph(badge[gear],48,658,32,Brass);
        Text(77,640,313,32,jobs[Role(slot)]+"    /    "+gearNames[gear],20,Chalk,false,true);
        Text(78,674,299,25,Eligible(Local,held)?"Q    Take pact":"Q    Holy water",15,Chalk);
        for(int i=0;i<3;i++)Glyph("drop",210+i*22,687,17,i<S.bottles?Teal:Fade(Dim,.39f));
        if(S.water>0)Text(276,672,69,30,S.water+"s",15,Brass);
        if(jobUntil>Time.time)Text(width-310,264,280,30,"Side job complete    +$15",18,Teal,true);
        Text(width-384,674,354,24,"Alt   Click     M   Map     Tab   Jobs     Esc   Guide",15,Chalk,true);
        if(Witness(Local.transform.position))Text(width-277,120,269,32,S.speech>0?"Speech   "+S.speech+"s":"R   Distract guests",16,Brass,true);
        RelayHud(mid,slot,held);
        Belt(mid,slot,action!=Recall && !(S.platform>0 && Distance(Local.transform.position,stage)<=4));
    }
}

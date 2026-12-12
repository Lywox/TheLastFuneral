using UnityEngine;
using UnityEngine.InputSystem;
using System.Net;
using System.Net.Sockets;
using System.Linq;

public partial class Funeral
{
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
    string TaskName(int i) => S.Has(i,Shift.Buried)?"At rest":S.Get(i).fill>0?"Fill":S.Get(i).carrier>0?"Return":S.Has(i,Shift.Loose)?"Catch!":!S.Has(i,Shift.Sealed)?"Seal":S.platform==i+1?"Ritual":!S.Has(i,Shift.Blessed)?"Chapel":!S.Has(i,Shift.Dug)?"Dig":"Bury";
    string NextTask() {
        int bone=S.Carry(Slot(Local));
        if(bone>=0) return "Return "+names[bone]+" to the same letter coffin";
        if(S.platform>0) return "Complete the rite inside the chapel";
        for(int i=0;i<3;i++) if(!S.Has(i,Shift.Buried|Shift.Loose))return TaskName(i)+"   /   "+names[i];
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
        labels.Clear();
        if(!eyes) eyes=Local.GetComponentInChildren<Camera>(true);
        int slot=Slot(Local); if(slot<0) return;
        int held=Held(Local.OwnerClientId);
        Stamp(darkTop,0,top,width,172-top,Fade(Ink,.79f));
        Stamp(darkL,0,top,315,152-top,Fade(Ink,.34f));
        Stamp(darkBottom,0,548,width,182-top,Fade(Ink,.8f));
        Glyph("coffin",42,40,28,Brass);
        Text(68,21,180,39,"Burials    "+S.Count+" / 3",24,Chalk,false,true);
        RectFill(32,61,196,1,Rule);
        for(int i=0;i<3;i++) {
            var task=TaskName(i); var col=task=="Catch!"?new Color(1,.76f,.57f):task=="At rest"?Teal:Chalk;
            Text(34,68+i*25,104,24,names[i],16,Chalk);
            Text(150,68+i*25,94,24,task,15,col);
            if(S.Has(i,Shift.Buried) || Act(slot)!=0) continue;
            float d=Distance(Bones(i),Local.transform.position);
            if(S.Has(i,Shift.Loose) && S.Get(i).carrier==0 &&
                (lanternOn || (d<18 && Clear(Local.transform.position,Bones(i)))))
                Mark(Bones(i)+Vector3.up*2,(S.Get(i).stun>0?"Stunned  ":kinds[S.Get(i).kind]+"  ")+names[i][0]+"   "+Mathf.CeilToInt(d)+"m",Red);
            if(held!=i && (S.Carry(slot)==i || Distance(Local.transform.position,boxes[i].transform.position)<7))
                Mark(boxes[i].transform.position+Vector3.up*.9f,names[i],Brass);
            if((held==i && S.Has(i,Shift.Blessed)) || Distance(Plot(i),Local.transform.position)<5)
                Mark(Plot(i)+Vector3.up*1.35f,"Plot "+names[i][0],Teal);
        }
        if(lanternOn && eyes){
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
        if(Distance(Local.transform.position,stops[S.errand])<20)Mark(stops[S.errand]+Vector3.up*1.6f,"Shipment   /   "+places[S.errand],Teal);
        if(pingUntil>Time.time) Mark(ping,"Crew #"+(pingSeat+1),Teal);
        if(held>=0 && !S.Has(held,Shift.Blessed) && Local.transform.position.z<12)Mark(stage+Vector3.up*4.1f,"Chapel",Brass);
        if(Local.transform.position.z< -9)Mark(new Vector3(4,2,-14),"Tools",Brass);
        if(Distance(Local.transform.position,bellPoint)<5) Mark(bellPoint+Vector3.up*2.8f,S.bell==0?"Bell":"Bell "+S.bell+"s",Brass);
        float mid=width*.5f;
        Text(mid-96,16,192,47,$"{S.remaining/60:00}:{S.remaining%60:00}",35,S.remaining<45?Red:Chalk,true,true);
        Divider(mid-79,66,158,Rule);
        Glyph("eye",width-230,41,25,S.suspicion>65?Red:Brass);
        Text(width-206,25,200,31,"Suspicion      "+S.suspicion+"%",17,Chalk);
        RectFill(width-242,66,207,4,Fade(Dim,.35f));RectFill(width-242,66,2.07f*S.suspicion,4,S.suspicion>65?Red:Brass);
        if(S.distraction>0)Text(width-242,82,207,27,"Distracted   "+S.distraction+"s",16,Teal,true);
        if(Act(slot)!=0){
            Text(mid-310,623,620,54,Act(slot)==3?"Perfectly normal.":Act(slot)==2?"Two dancers can distract the guests.":"Over here!",24,Chalk,true,true);
            return;
        }
        RectFill(mid-2,358,4,4,Chalk);
        if(settings.captions && noteUntil>Time.time && note.Length>0){
            Stamp(bloom,mid-411,45,822,125,Fade(Ink,.97f));
            Text(mid-306,89,612,34,note,17,Chalk,true);
        }
        if(Keyboard.current?.tabKey.isPressed==true && !typing){
            Panel(mid-235,176,470,245);
            Text(mid-210,350,430,57,"Optional shipment  /  "+places[S.errand]+"   "+Mathf.RoundToInt(Distance(Local.transform.position,stops[S.errand]))+"m\nCollect to restore water and reduce suspicion.",16,Teal);
            Text(mid-210,201,430,32,"RIVERHILL   /   Tonight’s assignments",18,Brass);
            for(int i=0;i<3;i++) Text(mid-210,243+31*i,430,28,names[i]+"    /    "+TaskName(i)+"    /    Plot "+(char)('A'+i)+"    "+S.Get(i).dig+"% dug",17,Chalk);
        }
        if(S.platform>0 && held<0){
            Panel(mid-290,469,580,90);
            Text(mid-290,481,580,28,"1   Left candle      2   Water      3   Right candle      4   Bell",17,Brass,true);
            string verse="Ask "+Worker(Mathf.Max(0,S.reader-1))+" for the order";
            if(slot+1==S.reader && bookOrder>=0) verse="Your book     "+string.Join("   ›   ",Orders[bookOrder]);
            Text(mid-290,512,580,32,verse+"     /     "+S.step+" of 4",18,Teal,true);
        }
        var (action,index)=Target(Local,false);
        string hint=action=="bell"?(S.bell>0?"Bell ready in "+S.bell+"s":"E   Ring bell"):
            action!=""?"E   "+char.ToUpper(action[0])+action.Substring(1)+" "+names[index]:
            held>=0 && S.Has(held,Shift.Loose)?"Catch skeleton "+names[held]:
            held>=0?(S.Has(held,Shift.Blessed)?"To plot ":"To chapel   ")+names[held]: NextTask();
        if(action=="equip") hint="E    Borrow "+new[]{"book","lantern","shovel","net"}[(Gear(slot)+1)%4];
        if(action=="dig") hint="Hold E    Dig "+names[index]+"    "+S.Get(index).dig+"%";
        if(action=="supply")hint="E    Collect shipment   /   "+places[S.errand];
        if(action=="organ")hint="E    Play the organ to distract the guests";
        if(action=="bury")hint="Hold E   Lower and fill  "+names[index]+"    "+S.Get(index).fill+"%";
        if(action.StartsWith("rite"))hint="E    "+signNames[action[4]-'0'];
        if(action=="stage") hint="E    Put coffin on ritual platform";
        if(action=="refill") hint="E    Refill holy water";
        if(held>=0){
            Stamp(bloom,mid-245,518,490,78,Ink);
            var v=S.Get(held);
            Text(mid-200,542,400,33,(v.helper>0?"Pair":"Solo")+"   /   Stability "+v.stability+"%",16,v.stability<35?Red:Teal,true);
        }
        var (carry,n)=Target(Local,true);
        if(carry!="") hint+="      /      F   "+(carry=="release"?"Release":carry=="assist"?"Assist":held>=0?"Drop":"Carry "+names[n]);
        if(settings.bind==1)hint=hint.Replace("E   ","~   ").Replace("F   ","E   ").Replace("~   ","F   ");
        float length=Mathf.Clamp(hint.Length*8.9f+54,220,720);
        Stamp(bloom,mid-length,543,length*2,117,Fade(Ink,.98f));
        Text(mid-410,584,820,39,hint,19,Color.black,true);
        Text(mid-410,583,820,39,hint,19,Chalk,true);
        int gear=Gear(slot);
        Glyph(badge[gear],48,658,32,Brass);
        Text(77,640,313,32,jobs[Role(slot)]+"    /    "+gearNames[gear],20,Chalk,false,true);
        Text(78,674,299,25,"Q    Holy water",15,Chalk);
        for(int i=0;i<3;i++)Glyph("drop",210+i*22,687,17,i<S.bottles?Teal:Fade(Dim,.39f));
        if(S.water>0)Text(276,672,69,30,S.water+"s",15,Brass);
        Text(width-348,646,318,25,"M   Map       Tab   Orders       Enter   Chat",15,Chalk,true);
        Text(width-384,674,354,24,"T   Camera     L   Lamp     V   Ping     Esc   Guide",15,Chalk,true);
        if(Witness(Local.transform.position))Text(width-277,120,269,32,S.speech>0?"Speech   "+S.speech+"s":"R   Distract guests",16,Brass,true);
        else if(!typing){
            Text(mid-216,652,432,25,"Z   Wave        X   Dance        C   Play dead",16,Chalk,true);
            Text(mid-216,677,432,22,"Left click    Net      /      1–4    Equipment",14,Chalk,true);
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using System.Net;
using System.Net.Sockets;
using System.Linq;

public partial class Funeral
{
    static readonly Color Ink=new(.031f,.058f,.09f,.94f), Chalk=new(.99f,.958f,.856f),
        Brass=new(1,.762f,.416f), Teal=new(.52f,.968f,.809f), Dim=new(.73f,.799f,.807f),
        Red=new(1,.48f,.39f), Glass=new(.08f,.125f,.17f,.95f);
    Font face,book;
    GUIStyle textStyle;
    string lan;
    float width;
    bool policies,credits;
    static string Addresses() {
        try {return string.Join("   /   ",Dns.GetHostAddresses(Dns.GetHostName())
            .Where(a=>a.AddressFamily==AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
            .Select(a=>a.ToString()));} catch {return "UDP 7777";}
    }
    void RectFill(float x,float y,float w,float h,Color c) {
        GUI.color=c; GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture); GUI.color=Color.white;
    }
    void Text(float x,float y,float w,float h,string s,int size,Color color,bool center=false,bool title=false) {
        textStyle.font=title?book:face; textStyle.fontStyle=title?FontStyle.Bold:FontStyle.Normal;
        textStyle.fontSize=size; textStyle.normal.textColor=color;
        textStyle.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        GUI.Label(new Rect(x,y,w,h),s,textStyle);
    }
    bool Button(float x,float y,float w,string label,bool main=false) {
        var r=new Rect(x,y,w,44);
        bool over=r.Contains(Event.current.mousePosition);
        RectFill(x,y,w,44,over?Teal:main?Brass:Glass);
        Text(x,y,w,44,label,17,over||main?Ink:Chalk,true);
        bool hit=GUI.Button(r,"",GUIStyle.none);
        if(hit) Effect("click",Vector3.zero);
        return hit;
    }
    void OnGUI() {
        if(leaving || Application.isBatchMode) return;
        if(textStyle==null) {
            textStyle=new GUIStyle();
            face=Font.CreateDynamicFontFromOSFont("Segoe UI",18);
            book=Font.CreateDynamicFontFromOSFont("Georgia",52);
            lan=Addresses(); if(!string.IsNullOrEmpty(message)) {Say(message);message="";}
        }
        float scale=Mathf.Min(Screen.height/720f,Screen.width/1040f);
        width=Screen.width/scale;
        GUI.matrix=Matrix4x4.TRS(new Vector3(0,(Screen.height-720*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
        if(S.phase==Shift.Active && Local && !paused) { Hud(); return; }
        RectFill(38,42,416,636,Ink);
        RectFill(38,42,416,3,Brass);
        float x=68;
        Text(x,67,370,22,"R I V E R H I L L     •     F U N E R A L    C O.",13,Brass);
        Text(x-3,97,387,60,"THE LAST",52,Chalk,false,true);
        Text(x-3,151,387,66,"FUNERAL",57,Chalk,false,true);
        Text(x,226,370,25,"Four employees. Three coffins. Zero peace.",17,Dim);
        RectFill(x,271,356,1,new Color(.4f,.46f,.49f));
        if(!connecting) {
            Text(x,290,350,30,"Five minutes  /  2–4 players  /  LAN",17,Chalk);
            if(Button(x,338,356,"Start Your Shift",true)) Connect(true);
            Text(x,401,358,28,"Host IPv4 address",15,Dim);
            RectFill(x,435,213,44,Glass);
            textStyle.normal.textColor=Chalk; textStyle.fontSize=19;
            textStyle.alignment=TextAnchor.MiddleLeft;
            address=GUI.TextField(new Rect(x+12,435,190,44),address,15,textStyle);
            if(Button(x+223,435,133,"Join the Crew")) Connect(false);
            Text(x,511,356,40,"Host alone to practise or invite friends by LAN.",15,Dim);
            if(Button(x,553,216,"Company Policies")) {policies=!policies; credits=false;}
            if(Button(x+224,553,132,"Credits")) {credits=!credits; policies=false;}
            if(policies || credits){
                RectFill(486,292,467,179,Ink);
                Text(510,308,430,38,credits?"Company register":"Company Policies",23,Brass,false,true);
                Text(510,352,420,95,credits?"Riverhill Funeral Company\nParish models and score made for this game\nUnity multiplayer sample © Unity Technologies":"Use Sound below to mute music and effects.\nLAN only   /   Ask your host for an IPv4 address.\nClick to net. E to work. F to carry. Esc for help.",16,Chalk);
            }
        } else if(!IsSpawned || !Local || Slot(Local)<0) {
            Text(x,315,356,56,"Waiting for the parish…",23,Teal);
            if(Button(x,418,356,"Cancel")) StartCoroutine(Leave());
        } else if(S.phase==Shift.Waiting) {
            Text(x,285,366,30,"Choose your post    /    "+CrewCount()+" on duty",18,Teal);
            RectFill(490,226,486,288,Ink);
            RectFill(490,226,486,3,Brass);
            Text(516,252,425,38,"Your first night in Riverhill",27,Chalk,false,true);
            Text(516,306,429,104,"Centuries ago, a priest misread the last rite. Now the\ndead wake at midnight. Our last crew quit. If the families\nsee what happens tonight, the company folds.",16,Dim);
            Text(516,420,425,66,"A   Aldo          B   Belle          C   Cyril\nNet each runaway, seal the lid and head to church.",16,Brass);
            int job=Role(Slot(Local));
            for(int i=0;i<4;i++)
                if(Button(x+(i%2)*183,327+51*(i/2),173,jobs[i],job==i)) JobRpc(i);
            Text(x,432,358,27,new[]{"Read the book and distract the guests","Carry faster and seal lids quickly","Prepare and close graves quickly","Catch skeletons from farther away"}[job],16,Dim);
            Text(x,464,370,30,IsServer?"LAN   "+lan:"Waiting for the host",14,Brass);
            if(IsServer && Button(x,506,356,"Start shift",true)) Begin();
        } else if(paused) {
            Text(x,293,360,40,"Shift still running",23,Brass);
            Text(x,345,370,132,"WASD   Move     /     Shift   Sprint     /     Space   Jump\nE   Place, seal, stage, bury   /   Hold E   Dig\nF   Carry or drop     /     Q   Holy water\nClick   Net    /    V   Ping    /    R   Distract\n1–4   Chapel signs    /    Tab   Assignments",15,Chalk);
            if(Button(x,506,356,"Resume",true)) Pause(false);
        } else {
            bool win=S.phase==Shift.Won;
            Text(x,292,360,50,win?"Rest in peace.":"You had one job.",30,win?Teal:Red,false,true);
            Text(x,354,360,40,S.Count+" / 3 buried      "+S.suspicion+"% suspicion",18,Chalk);
            Text(x,388,380,27,$"{S.captures} caught    {S.drops} drops    {S.mistakes} misrites    {S.digs} dug",15,Dim);
            int star=0;
            for(int j=1;j<4;j++) if(S.Score(j)>S.Score(star))star=j;
            Text(x,415,374,26,S.Score(star)==0?"No employee earned an award.":$"Employee of the Night    #{star+1}   /   {S.Score(star)} actions",15,Teal);
            string grade=!win?"F":S.suspicion+S.mistakes*8+S.drops*4<25?"A":S.suspicion<60?"B":"C";
            Text(x,449,370,36,$"Grade {grade}    /    {300-S.remaining}s    /    "+(win?"Company saved!":"You're all fired."),17,Brass);
            if(IsServer && Button(x,506,356,"Another shift",true)) Begin();
        }
        if(noteUntil>Time.time && !connecting) Text(x,482,380,32,note,14,Red);
        if(Button(x,601,172,muted?"Sound off":"Sound on")) {muted=!muted; Effect(muted?"mute":"unmute",Vector3.zero);}
        if(Button(x+184,601,172,connecting?"Leave":"Resign")) {
            if(connecting) StartCoroutine(Leave()); else Application.Quit();
        }
    }
    int CrewCount() {
        int count=0;
        foreach(var obj in net.SpawnManager.SpawnedObjectsList) if(obj.IsPlayerObject) count++;
        return count;
    }
    string TaskName(int i) => S.Has(i,Shift.Buried)?"At rest":S.Get(i).carrier>0?"Return":S.Has(i,Shift.Loose)?"Catch!":!S.Has(i,Shift.Sealed)?"Seal":S.platform==i+1?"Ritual":!S.Has(i,Shift.Blessed)?"Chapel":!S.Has(i,Shift.Dug)?"Dig":"Bury";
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
        if(!eyes || !eyes.enabled) return;
        var v=eyes.WorldToViewportPoint(point);
        if(v.z<=0 || v.x<.04f || v.x>.96f || v.y<.18f || v.y>.88f) return;
        float x=width*v.x,y=720*(1-v.y);
        float w=label.Length*8+22;
        var bounds=new Rect(x-w/2,y-14,w,29);
        foreach(var r in labels) if(bounds.Overlaps(r)){
            bounds.y=r.y-31; y=bounds.y+14;
        }
        if(y<148 || labels.Any(r=>bounds.Overlaps(r))) return;
        labels.Add(bounds);
        RectFill(x-w/2,y-14,w,27,Ink); Text(x-w/2,y-14,w,27,label,14,color,true);
    }
    void Hud() {
        labels.Clear();
        if(!eyes) eyes=Local.GetComponentInChildren<Camera>(true);
        int slot=Slot(Local); if(slot<0) return;
        int held=Held(Local.OwnerClientId);
        RectFill(24,23,222,133,Ink);
        Text(40,31,200,26,"BURIALS          "+S.Count+"  /  3",15,Brass);
        for(int i=0;i<3;i++) {
            var task=TaskName(i); var col=task=="Catch!"?Red:task=="At rest"?Teal:Chalk;
            Text(40,62+i*27,98,24,names[i],17,col,false,true);
            Text(146,62+i*27,96,24,task,16,col);
            if(S.Has(i,Shift.Buried)) continue;
            if(S.Has(i,Shift.Loose) && S.Get(i).carrier==0)
                Mark(Bones(i)+Vector3.up*2,(S.Get(i).stun>0?"Stunned  ":i==1?"Dancer  ":"Runner  ")+names[i],Red);
            if(held!=i) Mark(boxes[i].transform.position+Vector3.up*.82f,names[i],col);
            if(held==i || Distance(Plot(i),Local.transform.position)<6) Mark(Plot(i)+Vector3.up*1.35f,"Plot "+names[i],Teal);
        }
        if(lanternOn && eyes){
            for(int i=0;i<3;i++) if(S.Has(i,Shift.Loose) && S.Get(i).carrier==0)
                for(int j=0;j<6;j++){
                    var p=tracks[i,j];
                    if(p==Vector3.zero || Distance(p,Local.transform.position)>9)continue;
                    var screen=eyes.WorldToViewportPoint(p+Vector3.up*.09f);
                    if(screen.z>.3f && screen.y>.16f && screen.y<.84f)
                        RectFill(screen.x*width-3,720*(1-screen.y),6,4,Teal);
                }
        }
        if(pingUntil>Time.time) Mark(ping,"Crew #"+(pingSeat+1),Teal);
        if(Local.transform.position.z<12)Mark(stage+Vector3.up*4.1f,"Chapel",Brass);
        Mark(new Vector3(-4,2,-14),"Morgue",Brass);
        Mark(new Vector3(4,2,-14),"Tools",Brass);
        if(Distance(Local.transform.position,bellPoint)<5) Mark(bellPoint+Vector3.up*2.8f,S.bell==0?"Bell":"Bell "+S.bell+"s",Brass);
        float mid=width*.5f;
        RectFill(mid-62,23,124,49,Ink);
        Text(mid-62,23,124,49,$"{S.remaining/60:00}:{S.remaining%60:00}",26,S.remaining<45?Red:Chalk,true,true);
        RectFill(width-266,23,242,65,Ink);
        Text(width-250,29,220,28,"GUEST SUSPICION      "+S.suspicion+"%",15,Chalk);
        RectFill(width-250,65,210,6,Glass); RectFill(width-250,65,2.1f*S.suspicion,6,S.suspicion>65?Red:Brass);
        if(S.distraction>0) Text(width-266,94,242,26,"Distracted   "+S.distraction+"s",17,Teal,true);
        RectFill(mid-2,358,4,4,Chalk);
        if(noteUntil>Time.time && note.Length>0) {
            RectFill(mid-193,93,386,34,Ink); Text(mid-193,93,386,34,note,16,Teal,true);
        }
        if(Keyboard.current?.tabKey.isPressed==true){
            RectFill(mid-235,188,470,170,Ink);
            Text(mid-210,201,430,32,"RIVERHILL   /   Tonight’s assignments",18,Brass);
            for(int i=0;i<3;i++) Text(mid-210,243+31*i,430,28,names[i]+"    /    "+TaskName(i)+"    /    Plot "+(char)('A'+i)+"    "+S.Get(i).dig+"% dug",17,Chalk);
        }
        if(S.platform>0 && held<0){
            RectFill(mid-290,473,580,82,Ink);
            Text(mid-290,481,580,28,"1   Left candle      2   Water      3   Right candle      4   Bell",17,Brass,true);
            string verse="Ask employee #"+S.reader+" for the order";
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
        if(action=="stage") hint="E    Put coffin on ritual platform";
        if(action=="refill") hint="E    Refill holy water";
        if(held>=0){
            RectFill(mid-134,542,268,33,Ink);
            var v=S.Get(held);
            Text(mid-200,542,400,33,(v.helper>0?"Pair":"Solo")+"   /   Stability "+v.stability+"%",16,v.stability<35?Red:Teal,true);
        }
        var (carry,n)=Target(Local,true);
        if(carry!="") hint+="      /      F   "+(carry=="release"?"Release":carry=="assist"?"Assist":held>=0?"Drop":"Carry "+names[n]);
        RectFill(mid-330,580,660,42,Ink); Text(mid-330,580,660,42,hint,18,Chalk,true);
        RectFill(24,648,246,48,Ink); Text(38,648,230,48,jobs[Role(slot)]+"  /  "+new[]{"Book","Lantern","Shovel","Net"}[Gear(slot)],16,Brass);
        RectFill(width-352,648,328,48,Ink);
        RectFill(mid-215,648,420,48,Ink);
        Text(mid-215,648,420,48,"Click   Net   /   L   Lamp   /   V   Ping   /   Tab   Orders",16,Dim,true);
        if(Witness(Local.transform.position)) Text(width-300,133,276,32,S.speech>0?"Speech   "+S.speech+"s":"R   Distract guests",17,Brass,true);
        Text(width-352,648,328,48,(S.water==0?"Q   Holy water   "+S.bottles+"/3":"Water   "+S.water+"s")+"     /     Esc   Help",16,Dim,true);
    }
}

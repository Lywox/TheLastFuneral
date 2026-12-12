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
        Text(x,67,370,22,"M I D N I G H T     •     F U N E R A L    C O.",13,Brass);
        Text(x-3,97,387,60,"THE LAST",52,Chalk,false,true);
        Text(x-3,151,387,66,"FUNERAL",57,Chalk,false,true);
        Text(x,226,370,25,"Four employees. Three coffins. Zero peace.",17,Dim);
        RectFill(x,271,356,1,new Color(.4f,.46f,.49f));
        if(!connecting) {
            Text(x,290,350,30,"Five minutes  /  2–4 players  /  LAN",17,Chalk);
            if(Button(x,338,356,"Host a shift",true)) Connect(true);
            Text(x,401,358,28,"Host IPv4 address",15,Dim);
            RectFill(x,435,213,44,Glass);
            textStyle.normal.textColor=Chalk; textStyle.fontSize=19;
            textStyle.alignment=TextAnchor.MiddleLeft;
            address=GUI.TextField(new Rect(x+12,435,190,44),address,15,textStyle);
            if(Button(x+223,435,133,"Join")) Connect(false);
            Text(x,505,356,46,"Host alone to practise. Friends can join\nusing your local address.",16,Dim);
        } else if(!IsSpawned || !Local || Slot(Local)<0) {
            Text(x,315,356,56,"Waiting for the parish…",23,Teal);
            if(Button(x,418,356,"Cancel")) StartCoroutine(Leave());
        } else if(S.phase==Shift.Waiting) {
            Text(x,285,366,30,"Choose your post    /    "+CrewCount()+" on duty",18,Teal);
            int job=Role(Slot(Local));
            for(int i=0;i<4;i++)
                if(Button(x+(i%2)*183,327+51*(i/2),173,jobs[i],job==i)) JobRpc(i);
            Text(x,432,358,27,new[]{"Stronger holy water and longer distractions","Carry faster and seal lids quickly","Prepare and close graves quickly","Catch skeletons from farther away"}[job],16,Dim);
            Text(x,464,370,30,IsServer?"LAN   "+lan:"Waiting for the host",14,Brass);
            if(IsServer && Button(x,506,356,"Start shift",true)) Begin();
        } else if(paused) {
            Text(x,293,360,40,"Shift still running",23,Brass);
            Text(x,345,370,132,"WASD   Move     /     Shift   Sprint     /     Space   Jump\nE   Bless, seal, dig, bury, catch or ring the bell\nF   Carry or drop     /     Q   Holy water\nMatch the letter on each coffin and grave.\nWatch for missing customers!",15,Chalk);
            if(Button(x,506,356,"Resume",true)) Pause(false);
        } else {
            bool win=S.phase==Shift.Won;
            Text(x,292,360,50,win?"Rest in peace.":S.phase==Shift.Expired?"Overtime denied.":"The guests know.",30,win?Teal:Red,false,true);
            Text(x,354,360,40,S.Count+" / 3 buried      "+S.suspicion+"% suspicion",18,Chalk);
            Text(x,399,360,35,"Your contribution    "+S.Score(Slot(Local))+" tasks",17,Dim);
            Text(x,448,360,40,win?"No complaints from the clients.":"Try the bell to distract the guests.",16,Brass);
            if(IsServer && Button(x,506,356,"Another shift",true)) Begin();
        }
        if(noteUntil>Time.time && !connecting) Text(x,555,380,32,note,14,Red);
        if(Button(x,601,172,muted?"Sound off":"Sound on")) {muted=!muted; Effect(muted?"mute":"unmute",Vector3.zero);}
        if(Button(x+184,601,172,connecting?"Leave":"Quit")) {
            if(connecting) StartCoroutine(Leave()); else Application.Quit();
        }
    }
    int CrewCount() {
        int count=0;
        foreach(var obj in net.SpawnManager.SpawnedObjectsList) if(obj.IsPlayerObject) count++;
        return count;
    }
    string TaskName(int i) => S.Has(i,Shift.Buried)?"At rest":S.Has(i,Shift.Loose)?"Catch!":!S.Has(i,Shift.Blessed)?"Bless":!S.Has(i,Shift.Sealed)?"Seal":!S.Has(i,Shift.Dug)?"Dig":"Bury";
    string NextTask() {
        for(int i=0;i<3;i++) if(S.Has(i,Shift.Loose)) return "Find and catch skeleton "+names[i];
        for(int i=0;i<3;i++) {
            if(S.Has(i,Shift.Buried)) continue;
            if(!S.Has(i,Shift.Blessed)) return "Approach a coffin to bless it";
            if(!S.Has(i,Shift.Sealed)) return "Seal coffin "+names[i];
            return "Bring "+names[i]+" to its matching plot";
        }
        return "";
    }
    Camera eyes;
    void Mark(Vector3 point,string label,Color color) {
        if(!eyes || !eyes.enabled) return;
        var v=eyes.WorldToViewportPoint(point);
        if(v.z<=0 || v.x<.04f || v.x>.96f || v.y<.18f || v.y>.88f) return;
        float x=width*v.x,y=720*(1-v.y);
        float w=label.Length*8+22;
        RectFill(x-w/2,y-14,w,27,Ink); Text(x-w/2,y-14,w,27,label,14,color,true);
    }
    void Hud() {
        if(!eyes) eyes=Local.GetComponentInChildren<Camera>(true);
        int slot=Slot(Local); if(slot<0) return;
        int held=Held(Local.OwnerClientId);
        RectFill(24,23,222,133,Ink);
        Text(40,31,200,26,"BURIALS          "+S.Count+"  /  3",15,Brass);
        for(int i=0;i<3;i++) {
            var task=TaskName(i); var col=task=="Catch!"?Red:task=="At rest"?Teal:Chalk;
            Text(40,62+i*27,42,24,names[i],17,col,false,true);
            Text(73,62+i*27,150,24,task,16,col);
            if(S.Has(i,Shift.Buried)) continue;
            if(S.Has(i,Shift.Loose)) Mark(Bones(i,net.ServerTime.Time)+Vector3.up*2,"Catch "+names[i],Red);
            if(held!=i) Mark(boxes[i].transform.position+Vector3.up*.82f,names[i],col);
            if(held==i || Distance(Plot(i),Local.transform.position)<6) Mark(Plot(i)+Vector3.up*1.35f,"Plot "+names[i],Teal);
        }
        if(Distance(Local.transform.position,bellPoint)<10) Mark(bellPoint+Vector3.up*2.8f,S.bell==0?"Bell":"Bell "+S.bell+"s",Brass);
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
        var (action,index)=Target(Local,false);
        string hint=action=="bell"?(S.bell>0?"Bell ready in "+S.bell+"s":"E   Ring bell"):
            action!=""?"E   "+char.ToUpper(action[0])+action.Substring(1)+" "+names[index]:
            held>=0 && S.Has(held,Shift.Loose)?"Catch skeleton "+names[held]:
            held>=0?"Take "+names[held]+" to its matching plot": NextTask();
        var (carry,n)=Target(Local,true);
        if(carry!="") hint+="      /      F   "+(held>=0?"Drop":"Carry "+names[n]);
        RectFill(mid-200,580,400,42,Ink); Text(mid-200,580,400,42,hint,18,Chalk,true);
        RectFill(24,648,246,48,Ink); Text(38,648,230,48,jobs[Role(slot)]+"   /   "+CrewCount()+" on duty",16,Brass);
        RectFill(width-302,648,278,48,Ink);
        Text(width-302,648,278,48,(S.water==0?"Q   Holy water":"Water   "+S.water+"s")+"     /     Esc   Help",16,Dim,true);
    }
}

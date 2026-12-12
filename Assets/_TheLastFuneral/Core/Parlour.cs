using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    Camera portrait;
    GameObject stageRoot;
    RenderTexture lineup;
    readonly Transform[] cast=new Transform[4];
    readonly GameObject[] stageTools=new GameObject[4];
    readonly Light[] spots=new Light[4];
    readonly float[] offset=new float[4],litUntil=new float[4];
    readonly int[] castSeat={-1,-1,-1,-1};
    int lookAt=-1,inspect=-1,oldReady=-1;
    float enterAt;
    bool starting;
    static readonly string[] duties={"Shields the ritual","Speeds up every carrier","Prepares a plot at once","Reveals and stuns runaways"};
    static readonly string[] badge={"book","candle","spade","net"};
    static readonly string[] shiftPitch={"Short routes. Forgiving guests.","The classic three funerals.","Fast runners. Watchful guests.","Frequent supernatural events.","Search the whole village.","3 chapters   ·   9 burials   ·   Final bell","Steal the lights. Escape the Collector.","7 chapters   ·   Photos, poses & football"};
    Light PortraitLamp(Transform root,Vector3 pos,Color shade,float power,float radius){
        var lamp=new GameObject("House light").AddComponent<Light>();
        lamp.transform.SetParent(root,false);lamp.transform.localPosition=pos;
        lamp.color=shade;lamp.intensity=power;lamp.range=radius;lamp.shadows=LightShadows.None;
        return lamp;
    }
    void BuildStage(){
        stageRoot=new GameObject("Funeral parlour");
        var root=stageRoot.transform;
        root.position=new Vector3(0,80,0);
        FuneralHall.Build(root);
        portrait=new GameObject("Company portrait").AddComponent<Camera>();
        portrait.transform.SetParent(root,false);
        portrait.nearClipPlane=.13f;portrait.farClipPlane=29;
        portrait.clearFlags=CameraClearFlags.SolidColor;
        portrait.backgroundColor=new Color(.028f,.038f,.044f);
        portrait.fieldOfView=37;portrait.aspect=16f/9;
        for(int j=0;j<4;j++){
            var model=cast[j]=Undertaking.Make(models[j]).transform;
            model.SetParent(root,false);
            var tool=stageTools[j]=Prop(roleTools[j],Undertaking.Grip(model.gameObject),Vector3.zero);
            tool.transform.localRotation=Quaternion.Euler(j==0?-56:0,0,-16);
            tool.transform.localScale=Vector3.one*(j>=2?.76f:1);
            spots[j]=PortraitLamp(root,new Vector3((j-1.5f)*1.75f-.45f,1.78f,-1.42f),new Color(1,.727f,.487f),3.4f,2.98f);
        }
        PortraitLamp(root,new Vector3(-2.31f,2.4f,1.45f),new Color(.39f,.685f,1),6.3f,4.65f);
        PortraitLamp(root,new Vector3(2.31f,2.4f,1.45f),new Color(.39f,.685f,1),6.3f,4.65f);
    }
    void ShowCast(bool visible){
        if(Application.isBatchMode)return;
        if(!visible){
            if(stageRoot && stageRoot.activeSelf){
                stageRoot.SetActive(false);oldReady=-1;
                if(lineup){portrait.targetTexture=null;lineup.Release();Destroy(lineup);lineup=null;}
            }
            return;
        }
        if(!stageRoot)BuildStage();
        if(!lineup){
            stageRoot.SetActive(true);
            int w=Mathf.Clamp(Screen.width,1280,2304);
            lineup=new RenderTexture(w,w*9/16,24){name="Parlour",antiAliasing=1};
            portrait.targetTexture=lineup; portrait.aspect=16f/9;
            enterAt=Time.unscaledTime;
            lookAt=-1;
        }
        float t=Time.unscaledTime;
        float slide=Mathf.Exp(-(t-enterAt)*3.4f);
        portrait.transform.localPosition=new Vector3(.017f*Mathf.Sin(t*.29f),1.04f+slide*.24f,-6.1f-slide*.64f);
        portrait.transform.localRotation=Quaternion.Euler(3.21f+.065f*Mathf.Cos(t*.32f),0,0);
        if(oldReady>=0 && oldReady!=readyMask.Value){
            bool plus=(readyMask.Value&~oldReady)!=0;
            NightAudio.Play(plus?"ready":"cancel");
        }
        if(starting!=(departure.Value>0)){
            starting=!starting;
            if(starting)NightAudio.Play("depart");
        }
        for(int i=0;i<4;i++){
            int role=Role(i);
            Transform model=cast[role];
            bool here=Seat(i),ok=here && Ready(i);
            if(ok && (oldReady&(1<<i))==0)litUntil[i]=t+1.16f;
            int shade=here?Look(i):0;
            if(wardrobe && Local && i==Slot(Local) && inspect>=0)shade=inspect;
            if(castLooks[role]!=shade){Wear(model.gameObject,role,shade);castLooks[role]=shade;}
            var tr=model.transform;
            if(castSeat[role]!=i){
                if(castSeat[role]>=0)NightAudio.Play("paper");
                castSeat[role]=i;offset[i]=-.2f;
            }
            float hover=(lookAt==i && !invite && !wardrobe) || (wardrobe && Slot(Local)==i)?1:0;
            offset[i]=Mathf.Lerp(offset[i],hover,Time.unscaledDeltaTime*10);
            float glow=offset[i];
            float rotation=180+(i-1.5f)*11+Mathf.Sin(t*.58f+i*3)*3;
            tr.localRotation=Quaternion.Euler(0,rotation-glow*7,0);
            tr.localPosition=new Vector3((i-1.5f)*1.75f,0,-.12f*glow+(here?0:.08f));
            int act=Act(i);
            float clock=(float)net.ServerTime.Time;
            float age=Mathf.Max(0,(float)(net.ServerTime.Time-beat[i]));
            string move=act>0?stageActs[act]:t<litUntil[i]?"wave":hover>0 && !wardrobe?"laugh":"idle";
            if(act==3){
                float drop=Mathf.SmoothStep(0,1,age/.45f)*Mathf.SmoothStep(0,1,(3.2f-age)/.54f);
                tr.localPosition+=Vector3.up*(.33f*drop)+Vector3.forward*(drop*.6f);
                tr.localRotation*=Quaternion.Euler(83*drop,0,0);
            }
            if(act==2){
                tr.localRotation*=Quaternion.Euler(0,Mathf.Sin(age*5)*16,Mathf.Sin(age*8)*9);
                tr.localPosition+=Vector3.up*Mathf.Abs(Mathf.Sin(age*7))*.058f;
            }
            Undertaking.Pose(model.gameObject,move,act>0?age:clock*.82f+i*1.17f);
            stageTools[role].SetActive(move=="idle");
            if(move=="idle")StageGrip(model,stageTools[role].transform,role,clock+i);
            spots[i].intensity=(here?3.5f:1.45f)+glow*1.8f+.082f*Mathf.Sin(t*3+i);
        }
        oldReady=readyMask.Value;
    }
    static void StageGrip(Transform actor,Transform prop,int role,float t){
        // Pose against the actual hand sockets after sampling the idle clip.
        float breathe=.009f*Mathf.Sin(t*1.8f);
        var hand=Undertaking.Grip(actor.gameObject);
        if(role==0){
            var cover=actor.TransformPoint(new Vector3(0,1.125f+breathe,.292f));
            Undertaking.Reach(actor.gameObject,true,cover+actor.TransformVector(.135f,-.036f,.038f));
            Undertaking.Reach(actor.gameObject,false,cover+actor.TransformVector(-.14f,-.078f,.037f));
            // Moving the grip also moved the parent of the book.
            prop.SetPositionAndRotation(cover,actor.rotation*Quaternion.Euler(-77,0,-5));
        }else if(role==1){
            Undertaking.Reach(actor.gameObject,true,actor.TransformPoint(.42f,.985f+breathe,.36f));
            HangLantern(prop,hand,actor.rotation,t);
        }else{
            bool digging=role==2;
            var grip=digging?new Vector3(.29f,.855f,.32f):new Vector3(.395f,.89f+breathe,.21f);
            Undertaking.Reach(actor.gameObject,true,actor.TransformPoint(grip));
            prop.SetPositionAndRotation(hand.position-actor.up*.044f,
                actor.rotation*Quaternion.Euler(0,digging?7:26,digging?-8:-6));
        }
    }
    static void HangLantern(Transform prop,Transform hand,Quaternion rot,float t){
        prop.rotation=rot*Quaternion.Euler(0,10,3*Mathf.Sin(t*1.7f));
        prop.position=hand.position-prop.up*.636f;
    }
    void DisposeCast(){
        if(portrait)portrait.targetTexture=null;
        if(lineup){lineup.Release();Destroy(lineup);}
        if(stageRoot)Destroy(stageRoot);
    }
    void SwitchMode(int delta){
        if(!IsServer || departure.Value!=0)return;
        difficulty.Value=(difficulty.Value+modes.Length+delta)%modes.Length;
        readyMask.Value=requests.Value=0;
    }
    void InviteSheet(){
        float x=width/2-248;
        Panel(x,193,496,334);
        Text(x+32,222,371,48,IsServer?"Invite your friends":"Host address",34,Chalk,false,true);
        if(Bare(x+387,225,87,"Close","close","back"))invite=false;
        Text(x+32,278,437,54,"Friends on your local network can enter this address\nin Join a lobby. Everyone needs the same game version.",16,Dim);
        var ips=IsServer?lan.Split(new[]{"   /   "},System.StringSplitOptions.RemoveEmptyEntries):new[]{address};
#if PARISH_QA
        ips=new[]{"127.0.0.1"};
#endif
        bool valid=ips.Length>0 && System.Net.IPAddress.TryParse(ips[addressIndex%ips.Length],out _);
        string host=valid?ips[addressIndex%ips.Length]:"No LAN address found";
        RectFill(x+31,351,434,59,Glass);
        Text(x+52,351,315,59,host,24,Chalk);
        if(ips.Length>1 && Button(x+365,358,90,"Next"))addressIndex=(addressIndex+1)%ips.Length;
        if(valid && KeyButton(new Rect(x+31,426,434,56),"Copy address",true,"accept","copy")){
            GUIUtility.systemCopyBuffer=host; Say("Address copied."); invite=false;
        }
    }
    void CoatSheet(){
        float at=Slot(Local)<2?width/2+161:width/2-526;
        Panel(at,116,365,448);
        Text(at+26,138,296,47,"Wardrobe",34,Chalk,false,true);
        if(Bare(at+267,141,80,"Close","close","back")){wardrobe=false;inspect=-1;}
        Text(at+27,194,304,28,"Company funds     $"+savings,16,Brass);
        for(int i=0;i<4;i++){
            var r=new Rect(at+26,241+i*52,313,46);
            float f=Focused(r);
            RectFill(r.x,r.y,r.width,r.height,Color.Lerp(Glass,Fade(Brass,.22f),f));
            if(i==inspect)Outline(r.x,r.y,r.width,r.height,Brass);
            Color swatch=i==0?new Color(.2f,.222f,.278f):i==1?new Color(.53f,.33f,.68f):i==2?new Color(.21f,.47f,.425f):new Color(.643f,.177f,.207f);
            RectFill(r.x+14,r.y+13,20,20,swatch);Outline(r.x+14,r.y+13,20,20,Rule);
            Text(r.x+49,r.y,145,46,clothNames[i],17,Chalk);
            Text(r.x+208,r.y,93,46,i==look?"Equipped":(owned&(1<<i))!=0?"Owned":"$"+costs[i],15,i==look?Teal:Brass,true);
            if(Press(r,"paper"))inspect=i;
        }
        if(inspect<0 || Ready(Slot(Local))){wardrobe=false;return;}
        bool unlocked=(owned&(1<<inspect))!=0;
        if(!unlocked && savings<costs[inspect]){
            Text(at+24,474,318,48,"Earn $"+(costs[inspect]-savings)+" more to unlock.",16,Dim,true);
        }else if(KeyButton(new Rect(at+25,470,315,55),unlocked?"Wear coat":"Buy and wear   $"+costs[inspect],true,"accept")){
            if(!unlocked){savings-=costs[inspect];owned|=1<<inspect;}
            SelectOutfit(inspect);inspect=-1;wardrobe=false;
        }
    }
    void LobbyPanel(){
        int mine=Slot(Local),count=CrewCount(),ready=0;
        if(picker==0 && Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape){
            if(wardrobe || invite || confirmLeave){invite=wardrobe=confirmLeave=false;inspect=-1;}
            else confirmLeave=true;
            NightAudio.Play("back");Event.current.Use();
        }
        bool modal=wardrobe || invite || confirmLeave || picker!=0;
        if(!modal && Event.current.type==EventType.KeyDown &&
           (Event.current.keyCode==KeyCode.Return || Event.current.keyCode==KeyCode.KeypadEnter)){
            if(IsServer && count==1 && net.ConnectedClients.Count==1){NightAudio.Play("depart");Begin();}
            else ReadyRpc(!Ready(mine));
            Event.current.Use();return;
        }
        GUI.enabled=!modal;
        RectFill(0,top,width,screenH,Ink);
        if(lineup)Stamp(lineup,left,0,1280,720,Color.white);
        Stamp(vignette,left,0,1280,720,Fade(Ink,.79f));
        Stamp(darkTop,0,top,width,180-top,Ink);
        Stamp(darkBottom,0,422,width,207,Ink);
        RectFill(0,629,width,94-top,Ink);
        float a=left;
        Cut(a+40,22,114,23,Poppy,false);
        Type(a+40,22,114,23,"CREW   /   "+count+" OF 4",13,Color.white,true);
        Text(a+39,46,323,43,modes[difficulty.Value],38,Chalk,false,true);
        Type(a+403,12,474,28,"CHOOSE YOUR ROLE",15,Pulp,true);
        if(Bare(a+560,33,160,"Y    Emotes","smile"))SelectPanel(Emotes);
        Divider(a+484,74,312,Rule);
        if(Bare(a+918,34,135,"Wardrobe","coat","paper")){
            if(Ready(mine))Say("Cancel ready to change your coat.");
            else {wardrobe=true;inspect=look;}
        }
        if(KeyButton(new Rect(a+1057,29,182,48),IsServer?"Invite friends":"Host address",false,"paper","people"))invite=true;
        lookAt=-1;
        for(int i=0;i<4;i++){
            float cx=a+640+(i-1.5f)*308;
            int role=Role(i);
            bool here=Seat(i),self=i==mine,ok=here && Ready(i);
            if(ok)ready++;
            var region=new Rect(cx-136,98,272,509);
            float focus=Focused(region);
            if(region.Contains(Event.current.mousePosition))lookAt=i;
            Color c=ok?Teal:self?Brass:here?Chalk:new Color(.87f,.85f,.8f);
            string employee=here?Worker(i)+(self?"  ·  You":i==0?"  ·  Host":""):"Open seat";
            if(!here)Stamp(bloom,cx-186,83,372,502,Fade(Ink,.19f*(1-focus)));
            Stamp(bloom,cx-155,58,310,109,Fade(Ink,.91f));
            Cut(cx-103,87,206,30,ok?Jade:self?Pulp:Fade(Ink,.88f));
            Type(cx-99,88,198,30,employee,16,ok || self?Soot:Chalk,true);
            if(here && ok)Glyph("check",cx,126,19,Teal);
            else Glyph(self?"star":here?"diamond":"plus",cx,125,15,c);
            Color paper=Color.Lerp(self?Brass:Chalk,Brass,focus);
            Cut(cx-132,491,264,115,Fade(Ink,.79f),false);
            RectFill(cx-113,490,226,2,ok?Jade:self?Poppy:Fade(Brass,.33f+focus*.6f));
            Stamp(bloom,cx-152,453,304,166,Fade(Ink,.77f));
            Text(cx-140,494,280,38,jobs[role],31,Color.black,true,true);
            Text(cx-140,492,280,38,jobs[role],31,paper,true,true);
            Text(cx-142,530,284,26,duties[role],16,Chalk,true);
            string action=self?(ok?"READY":"YOUR ROLE"):!here?"Choose role":ok?"READY":Request(i)==mine?"Accept swap":Request(mine)==i?"Cancel request":"Request swap";
            if(self || ok){
                Cut(cx-83,565,166,32,ok?Jade:Pulp);
                Glyph(ok?"check":"diamond",cx-57,581,16,Soot);
                Type(cx-58,565,136,32,action,14,Soot,true);
            }else{
                Cut(cx-98,564-focus*2,196,34,Color.Lerp(Slate,Pulp,focus));
                Type(cx-98,565-focus*2,196,34,action,16,Color.Lerp(Pulp,Soot,focus),true);
                if(Press(region,"paper"))JobRpc(role);
            }
        }
        RectFill(0,625,width,1,Rule);
        if(Bare(a+36,654,113,"Leave","back","back"))confirmLeave=true;
        RectFill(a+164,645,1,59,Rule);
        int mode=difficulty.Value;
        bool canChange=IsServer && departure.Value==0;
        Cut(a+184,637,373,68,Slate,false);
        Type(a+232,636,278,35,modes[mode].ToUpperInvariant()+"    /    "+limits[mode]/60+" MIN",18,Chalk,true);
        Text(a+198,670,346,26,shiftPitch[mode],15,Dim,true);
        if(canChange){
            for(int sign=-1;sign<=1;sign+=2){
                float cx=a+371+sign*155;
                var r=new Rect(cx-23,633,46,42);
                float over=Focused(r);
                Glyph(sign<0?"back":"next",cx,654,22+4*over,Color.Lerp(Brass,Chalk,over));
                if(Press(r,"paper"))SwitchMode(sign);
            }
        }
        RectFill(a+571,645,1,59,Rule);
        string status=count==1?"Waiting for friends":ready+" of "+count+" ready";
        if(departure.Value>0)status="Starting in "+Mathf.Max(1,Mathf.CeilToInt((float)(departure.Value-net.ServerTime.Time)))+"…";
        if(noteUntil>Time.time)status=note;
        Text(a+588,644,364,54,status,status.Length>28?15:20,departure.Value>0?Teal:Chalk,true);
        bool solo=IsServer && count==1;
        string start=solo?(mode>=Shift.LongMode?"Play solo":"Practise alone"):Ready(mine)?"Cancel ready":"Ready";
        if(KeyButton(new Rect(a+970,642,268,56),start,!Ready(mine),solo?"depart":"",Ready(mine)?"close":"check")){
            if(solo){if(net.ConnectedClients.Count==1)Begin();}
            else ReadyRpc(!Ready(mine));
        }
        GUI.enabled=true;
        if(picker!=0)DrawPicker();
        else if(invite){RectFill(0,top,width,screenH,Fade(Ink,.66f));InviteSheet();}
        else if(wardrobe)CoatSheet();
        else if(confirmLeave)Confirm();
        if(Event.current.type==EventType.Repaint && Time.unscaledTime-enterAt<.32f)RectFill(0,top,width,screenH,Fade(Ink,1-(Time.unscaledTime-enterAt)/.32f));
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    bool joining,invite,wardrobe,confirmLeave;

    GameObject concierge,lantern;
    Light flame;
    Vector2 titleMouse;
    int activeMenu=-1;

    void Concierge(){
        if(Application.isBatchMode || !foyer)return;
        if(!concierge){
            concierge=Undertaking.Make("Undertaker");
            concierge.transform.SetParent(foyer.transform,false);
            foreach(var r in concierge.GetComponentsInChildren<Renderer>())r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            lantern=Prop(roleTools[1],Undertaking.Grip(concierge),Vector3.zero);
            flame=new GameObject("Lamplight").AddComponent<Light>();
            flame.transform.SetParent(foyer.transform,false);
            flame.transform.localPosition=new Vector3(.24f,.06f,1.39f);
            flame.range=2.18f;flame.color=new Color(1,.674f,.34f);
        }
        bool show=!connecting;
        concierge.SetActive(show);flame.enabled=show;
        if(!show)return;
        float t=Time.unscaledTime;
        Vector2 point=Mouse.current==null?Vector2.zero:Mouse.current.position.ReadValue();
        point=new Vector2(Mathf.Clamp(point.x/Screen.width-.5f,-.5f,.5f),Mathf.Clamp(point.y/Screen.height-.5f,-.5f,.5f));
        titleMouse=Vector2.Lerp(titleMouse,point,1-Mathf.Exp(-Time.unscaledDeltaTime*4));
        float span=Mathf.Min(foyer.aspect,1.95f);
        concierge.transform.localPosition=new Vector3(.575f*span+titleMouse.x*.044f,-1.33f+titleMouse.y*.025f,2.11f);
        concierge.transform.localRotation=Quaternion.Euler(0,210+titleMouse.x*9,0);
        Undertaking.Pose(concierge,"idle",t*.84f);
        var palm=concierge.transform.TransformPoint(new Vector3(.412f,1.39f+.018f*Mathf.Sin(t*1.65f),.415f));
        Undertaking.Reach(concierge,true,palm);
        HangLantern(lantern.transform,Undertaking.Grip(concierge),Quaternion.Euler(0,10,0),t);
        flame.intensity=2.6f+.17f*Mathf.Sin(t*4.6f)+.11f*Mathf.Cos(t*7.1f);
    }
    void Specks(){
        if(Event.current.type!=EventType.Repaint)return;
        float t=Time.unscaledTime;
        for(int i=0;i<62;i++){
            float d=3+(i%6)*1.8f;
            float y=top+Mathf.Repeat(i*117-t*(4+i%10),screenH);
            float x=Mathf.Repeat(i*313+Mathf.Sin(t*.28f+i*5)*24+t*2,width);
            float a=(.5f+.47f*Mathf.Sin(i+.8f*t))*Mathf.Clamp01((y-top)/150)*Mathf.Clamp01((screenH-y+top)/130);
            Stamp(bloom,x-d/2,y-d/2,d,d,Fade(Brass,.3f*a));
            Stamp(bloom,x-d*.18f,y-d*.18f,d*.36f,d*.36f,Fade(Chalk,a));
        }
    }
    bool Page=>policies || guide || contacts || credits || joining;
    void Home(){
        policies=guide=contacts=credits=joining=confirmLeave=false;GUI.FocusControl(null);activeMenu=-1;
    }
    void Go(int index){
        Home();activeMenu=index;
        switch(index){
            case 0:Connect(true);break;
            case 1:joining=true;address=address=="127.0.0.1"?"":address;break;
            case 2:contacts=true;break;
            case 3:policies=true;break;
            case 4:guide=true;break;
            case 5:credits=true;break;
        }
    }
    void OnGUI(){
        if(exposing)return;
        if(leaving || Application.isBatchMode)return;
        if(textStyle==null){
            PreparePrint();
#if !PARISH_QA
            nickname=PlayerPrefs.GetString("RiverhillName","");
#endif
            LoadFriends();lan=Addresses();
            if(!string.IsNullOrEmpty(message)){Say(message);message="";}
        }
        float scale=Mathf.Min(Screen.height/720f,Screen.width/1280f);
        if(S.phase==Shift.Active && !paused && !Intro && !mapOpen)scale*=settings.scale;
        width=Screen.width/scale;screenH=Screen.height/scale;
        top=(720-screenH)/2;left=(width-1280)*.5f;
        GUI.matrix=Matrix4x4.TRS(new Vector3(0,-top*scale,0),Quaternion.identity,new Vector3(scale,scale,1));
        if((Intro || Finale) && !paused){StoryText();return;}
        if(S.phase==Shift.Active && Local && !paused){
            if(mapOpen)VillageMap();else {Hud();if(picker==0)Danger(Slot(Local));}
            if(S.Odd && !mapOpen)ShowPrint();
            ChatBox();DrawPicker();return;
        }
        if(connecting && IsSpawned && Local && Slot(Local)>=0 && S.phase==Shift.Waiting){LobbyPanel();return;}
        GUI.enabled=!confirmLeave;
        if(!connecting || !Local || Slot(Local)<0){
            FrontPage();
        } else if(paused){
            RectFill(0,top,width,screenH,Fade(Ink,.69f));
            float x=width/2-522;
            Logo(x+20,105,360);
            Text(x+15,277,380,48,IsServer && net.ConnectedClients.Count==1?"Shift paused":"The clock is still ticking",31,Chalk,true,true);
            Text(x+15,326,380,30,IsServer && net.ConnectedClients.Count==1?"Your shift clock is paused.":"Your crew is still on duty.",16,Dim,true);
            if(KeyButton(new Rect(x+46,394,314,55),"Resume shift",true,"back"))Pause(false);
            if(Button(x+46,465,314,policies?"Field guide":"Settings"))policies=!policies;
            if(Bare(x+136,541,151,"Leave shift","back","back"))confirmLeave=true;
            if(policies)OptionsPanel();else GuidePanel();
        }else Results();
        GUI.enabled=true;
        if(confirmLeave)Confirm();
    }
    void FrontPage(){
        Stamp(vignette,0,top,width,screenH,Fade(Ink,.92f));
        RectFill(0,top,width,screenH,Fade(Ink,.125f));
        Stamp(darkL,0,top,Mathf.Max(810,width*.67f),screenH,Fade(Ink,.98f));
        Stamp(darkBottom,0,480,width,240-top,Fade(Ink,.77f));
        Specks();
        float x=65+left*.45f;
        Type(x+1,31,245,24,"R I V E R H I L L    /    1 8 9 9",13,Pulp);
        RectFill(x+205,41,150,1,Rule);
        Glyph("star",x+369,42,18,Brass);
        Logo(x-8,59,391);
        if(connecting){
            Text(x,308,366,55,"Gathering the crew…",31,Chalk,false,true);
            if(Button(x,401,324,"Cancel"))StartCoroutine(Leave());
            return;
        }
        if(Event.current.type==EventType.KeyDown && (Event.current.keyCode==KeyCode.Return || Event.current.keyCode==KeyCode.KeypadEnter)){
            if(joining){Connect(false);Event.current.Use();}
            else if(contacts && friendIP.Length>0 && alias.Length>0){AddFriend();Event.current.Use();}
            else if(!Page){Connect(true);Event.current.Use();}
        }
        if(Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape){
            Home();NightAudio.Play("back");Event.current.Use();
        }
        nickname=InputLine("Name",nickname,x,240,371,"Your name",14,"quill");
        if(KeyButton(new Rect(x,299,371,65),"Create lobby",true,"accept","host"))Go(0);
        if(MenuRow(1,x,377,371,"Join a lobby","join"))Go(1);
        if(MenuRow(2,x,437,371,"Friends","people"))Go(2);
        if(MenuRow(4,x,497,181,"Guide","book"))Go(4);
        if(MenuRow(3,x+191,497,180,"Settings","gear"))Go(3);
        if(Bare(x+5,568,112,muted?"Unmute":"Sound",muted?"mute":"speaker")){muted=!muted;NightAudio.Mute(muted);}
        if(Bare(x+153,568,82,"Credits",null,"paper"))Go(5);
        if(Bare(x+308,568,65,"Quit",null,"back"))Application.Quit();
        if(noteUntil>Time.time)Text(x,611,484,33,note,15,Red);
        RectFill(x+3,651,363,1,Rule);
        Type(x+4,661,430,28,"1–4 PLAYERS      /      LOCAL NETWORK      /      v"+Application.version,13,Dim);
        if(!Page){
            float right=width-411-left*.5f;
            Cut(right,558,355,105,Fade(Ink,.92f),false);
            RectFill(right+4,566,3,90,Poppy);
            Glyph("candle",right+40,606,37,Pulp);
            Type(right+78,568,265,20,"TONIGHT’S JOB",13,Brass);
            Text(right+76,587,267,39,"Odd Jobs",32,Chalk,false,true);
            Text(right+78,628,275,24,"Seven jobs. One ridiculous night.",15,Chalk);
        }
        if(guide)GuidePanel();
        if(policies)OptionsPanel();
        if(contacts)FriendBook();
        if(joining || credits){
            float a=width-534;
            Panel(a,139,484,421);
            Text(a+34,169,360,49,joining?"Join a lobby":"The company",36,Chalk,false,true);
            if(Bare(a+386,173,84,"Close","close","back")){Home();return;}
            Divider(a+34,238,416,Rule);
            if(joining){
                Text(a+34,263,422,67,"Ask the host for the address in their Invite panel.\nYou’ll need to be on the same local network.",17,Dim);
                address=InputLine("Address",address,a+34,362,416,"Host IPv4 address",15,"join");
                if(KeyButton(new Rect(a+34,437,416,56),"Join lobby",true,"accept"))Connect(false);
                if(noteUntil>Time.time)Text(a+34,507,400,26,note,14,Red);
            }else{
                Text(a+36,264,427,192,"The Last Funeral     /     Lywox\n\nNew masks and scenery made in Blender.\nScore and sound design use CC0 recordings.\n\nBuilt with Blender and Unity 6.\nUnity multiplayer sample © Unity Technologies",17,Dim);
                Text(a+36,482,411,43,"Thank you for taking the night shift.",21,Brass,false,true);
            }
        }
    }
    void Confirm(){
        RectFill(0,top,width,screenH,Fade(Ink,.72f));
        float x=width/2-222;
        Panel(x,246,444,218);
        Text(x+10,273,424,46,"Leave the company?",30,Chalk,true,true);
        Text(x+15,323,414,37,IsServer?"This closes the session for your crew.":"You will return to the main menu.",16,Dim,true);
        if(Button(x+29,388,184,"Stay"))confirmLeave=false;
        if(Button(x+231,388,184,"Leave",true))StartCoroutine(Leave());
    }
    void Results(){
        float x=width/2-530;
        RectFill(0,top,width,screenH,Fade(Ink,.8f));
        bool win=S.phase==Shift.Won;
        Color reward=win?Teal:Red;
        Text(x,99,400,29,"R I V E R H I L L     /     S H I F T    R E P O R T",13,Brass);
        Text(x,140,495,74,win && S.Odd?"Night shift over.":win && S.Heist?(S.stolenSeal!=0?"Grand theft.":"Across the river.") : win?"Rest in peace.":"You had one job.",53,Chalk,false,true);
        Text(x,221,495,32,win?"The company lives to see another night.":S.phase==Shift.Expired?"Out of time. You’re all fired.":"The guests saw too much. You’re all fired.",18,reward);
        Divider(x,288,440,Rule);
        string grade=!win?"F":S.suspicion+S.mistakes*8+S.drops*4<25?"A":S.suspicion<60?"B":"C";
        Text(x,316,144,116,grade,95,reward,true,true);
        Text(x+155,316,295,119,$"{S.Total} of {S.Goal} buried    /    {S.suspicion}% suspicion\n{S.captures} caught    /    {S.mistakes} errors\n{S.drops} dropped    /    {S.duration-S.remaining}s on duty",17,Chalk);
        Text(x,439,458,33,$"Wishes {S.Wishes}/{S.Goal}     Relays {S.Relays}     Bonus +${S.Bonus}",17,Brass);
        Text(x,260,490,26,S.Odd?$"Extra jobs {S.contracts}/3    Fees +${S.JobPay}    Rescues {S.rescues}":S.Heist?$"Caught {S.tags}     Rescues {S.rescues}     Seal  +${(win && S.stolenSeal>0?Shift.HeistPrize:0)}":$"Pacts paid {S.paid}/{S.offers}     Crew rescues {S.rescues}",16,Teal);
        if(IsServer && KeyButton(new Rect(x,480,429,56),"Back to lobby",true))ReturnToLobby();
        if(!IsServer)Text(x,481,430,54,"Waiting for the host to return to the lobby.",17,Dim);
        if(Bare(x,556,158,"Leave session","back","back"))confirmLeave=true;
        Awards();
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Linq;

public partial class Funeral
{
    [System.Serializable] class Options{
        public float master=.85f,music=.7f,sfx=1,fov=74,sensitivity=1,bob=.65f,scale=1;
        public bool invert=false,vsync=false,captions=true,post=true;
        public int quality=1,cap=1,display=0,resolution=0,bind=0;
    }
    Options settings=new();
    const string PrefKey="RiverhillPreferences4";
    public float fov=>settings.fov;
    public float sensitivity=>settings.sensitivity;
    public float bob=>settings.bob;
    public bool inverted=>settings.invert;
    Key Interact=>settings.bind==0?Key.E:Key.F;
    Key CarryKey=>settings.bind==0?Key.F:Key.E;
    static readonly string[] qualityNames={"Low","Medium","High"},displayNames={"Windowed","Borderless","Fullscreen"},sizes={"Current","1280 × 720","1600 × 900","1920 × 1080"};
    static readonly int[] rates={45,60,90,120,144};
    int optionsPage;
    bool guide;
    float originalFog;
    Texture2D logo;
    UniversalRenderPipelineAsset pipeline;
    float originalShadow,originalScale;
    void BootOptions(){
        LoadOutfits();
        logo=Resources.Load<Texture2D>("RiverhillTitle");
        originalFog=RenderSettings.fogDensity;
        pipeline=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if(pipeline){originalShadow=pipeline.shadowDistance;originalScale=pipeline.renderScale;}
#if !PARISH_QA
        if(PlayerPrefs.HasKey(PrefKey))JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(PrefKey),settings);
        savings=PlayerPrefs.GetInt("CompanyFunds"); reputation=PlayerPrefs.GetInt("Reputation"); wins=PlayerPrefs.GetInt("CompanyWins");
#endif
        ApplyPrefs(false);
    }
    void FreeOptions(){
        if(pipeline){pipeline.shadowDistance=originalShadow;pipeline.renderScale=originalScale;}
        foreach(var p in palettes)if(p)Destroy(p);
        ReleasePrint();
        if(face)Destroy(face);
        if(book)Destroy(book);
    }
    void ApplyPrefs(bool save){
        if(Application.isBatchMode)return;
        NightAudio.Levels(settings.master,settings.music,settings.sfx);
        QualitySettings.vSyncCount=settings.vsync?1:0;
        Application.targetFrameRate=rates[settings.cap];
        if(pipeline){
            pipeline.shadowDistance=settings.quality==0?16:settings.quality==1?37:60;
            pipeline.renderScale=settings.quality==0?.75f:1;
        }
        if(save){
            int w=settings.resolution switch{1=>1280,2=>1600,3=>1920,_=>Screen.width};
            var mode=settings.display==0?FullScreenMode.Windowed:settings.display==1?FullScreenMode.FullScreenWindow:FullScreenMode.ExclusiveFullScreen;
            if(Screen.fullScreenMode!=mode || w!=Screen.width)Screen.SetResolution(w,settings.resolution==0?Screen.height:w*9/16,mode);
#if !PARISH_QA
            PlayerPrefs.SetString(PrefKey,JsonUtility.ToJson(settings));PlayerPrefs.Save();
#endif
        }
    }
    void Logo(float x,float y,float w){
        if(logo)GUI.DrawTexture(new Rect(x,y,w,w*.4166f),logo,ScaleMode.ScaleToFit);
    }
    void OptionsPanel(){
        float x=width-500;
        Panel(x,42,462,636);
        x+=23;
        Text(x,59,300,48,"Settings",32,Chalk,false,true);
        if(Button(x+308,64,107,"Close"))policies=false;
        for(int i=0;i<3;i++)if(Button(x+i*141,127,134,i==0?"Display":i==1?"Controls":"Audio",optionsPage==i))optionsPage=i;
        float Slide(int line,string label,float value,float min,float max){
            float y=191+line*62;
            Text(x,y,207,36,label,16,Dim);
            Text(x+332,y,82,36,value.ToString("0.##"),16,Teal,true);
            var track=new Rect(x+172,y+6,156,24);
            var e=Event.current;
            int id=GUIUtility.GetControlID(27100+line,FocusType.Passive,track);
            bool over=track.Contains(e.mousePosition);
            if(e.type==EventType.MouseDown && over){GUIUtility.hotControl=id;NightAudio.Play("select");e.Use();}
            if(GUIUtility.hotControl==id){
                value=Mathf.Lerp(min,max,Mathf.Clamp01((e.mousePosition.x-track.x)/track.width));
                if(e.type==EventType.MouseUp){GUIUtility.hotControl=0;e.Use();}
            }
            float f=Mathf.InverseLerp(min,max,value);
            RectFill(track.x,track.center.y,track.width,2,Fade(Dim,.36f));
            RectFill(track.x,track.center.y,track.width*f,2,Brass);
            Glyph("diamond",track.x+track.width*f,track.center.y,over?19:16,Chalk);
            return value;
        }
        bool Option(int row,string label,string value){
            float y=187+row*62;
            Text(x,y,192,44,label,16,Dim);
            return Button(x+185,y,230,value);
        }
        if(optionsPage==0){
            if(Option(0,"Resolution",sizes[settings.resolution])) settings.resolution=(settings.resolution+1)%4;
            if(Option(1,"Screen mode",displayNames[settings.display]))settings.display=(settings.display+1)%3;
            if(Option(2,"Quality",qualityNames[settings.quality]))settings.quality=(settings.quality+1)%3;
            if(Option(3,"VSync",settings.vsync?"On":"Off"))settings.vsync=!settings.vsync;
            if(Option(4,"FPS limit",rates[settings.cap]+" FPS"))settings.cap=(settings.cap+1)%rates.Length;
            if(Option(5,"Post-processing",settings.post?"On":"Off"))settings.post=!settings.post;
        }else if(optionsPage==1){
            settings.fov=Slide(0,"Field of view",settings.fov,60,104);
            settings.sensitivity=Slide(1,"Sensitivity",settings.sensitivity,.25f,3);
            settings.bob=Slide(2,"Head movement",settings.bob,0,1);
            settings.scale=Slide(3,"HUD scale",settings.scale,.79f,1);
            if(Option(4,"Invert Y",settings.invert?"On":"Off"))settings.invert=!settings.invert;
            if(Option(5,"Use  /  carry",Interact+"  /  "+CarryKey)) settings.bind=1-settings.bind;
        }else {
            settings.master=Slide(0,"Master",settings.master,0,1);
            settings.music=Slide(1,"Music",settings.music,0,1);
            settings.sfx=Slide(2,"Effects",settings.sfx,0,1);
            if(Option(3,"Event captions",settings.captions?"On":"Off"))settings.captions=!settings.captions;
            NightAudio.Levels(settings.master,settings.music,settings.sfx);
        }
        Text(x,557,415,35,"Save to use these settings next time.",15,Dim);
        if(Button(x,609,136,"Defaults"))settings=new Options();
        if(Button(x+147,609,268,"Apply and save",true)){ApplyPrefs(true); policies=false;}
    }
    void GuidePanel(){
        float x=width-508;
        Panel(x,42,470,636);
        Text(x+23,60,350,44,"Your first night",30,Chalk,false,true);
        if(Button(x+353,61,95,"Close")){guide=false;if(paused)Pause(false);}
        bool heist=S.Heist || !IsSpawned;
        string[] headings=heist?new[]{"Round up the dead","Steal the lights","Lose the Collector","Bring a friend back","Bury the three","Steal his heart"}:new[]{"Find the missing clients","Bring them home","Read the signs","Lay them to rest","The Long Night","The pact"};
        string[] hints=heist?new[]{
            $"Aim and click to catch. {Interact} at the matching coffin.\nRight click to pass to a friend or throw into the box.",
            $"Press {Interact} at a light, then {Interact} at its coffin. M shows\nthe route. Right click passes the light. {CarryKey} sets it down.",
            "Q gives a burst of speed. R rings a decoy at your feet.\nBreak sight at corners. Move before his grab lands.",
            $"If caught, your light drops. A friend can press {Interact}\nto free you. Alone, recover after five seconds.",
            $"Lift with {CarryKey}. Carry to the right letter and hold {Interact}\nto dig, lower and fill. H activates your role skill.",
            $"Get the heart inside the chapel. Take it to South\nbridge with {Interact}. The optional seal pays $120 on escape."
        }:new[]{
            "Aim and click to cast. Q stuns a runaway. L tracks.\nRight click or H uses your role skill. Hold Tab for wishes.",
            $"Match the letter on the coffin. Press {Interact} to place.\nRight click to pass. Lock with {Interact}. Lift or help with {CarryKey}.",
            $"Stage the coffin with {Interact}. The reader uses V to call\na sign. A free friend can press V to answer once.",
            $"Take the blessed coffin to its matching plot. Hold {Interact}\nto dig, lower and cover. R distracts the guests.",
            "M marks echoes and flames. Repeat echoes with 1–4.\nDeliver flames, tune three towers and ring the chapel bell.",
            $"Q while carrying offers a shortcut. Light with {Interact}.\nMissed it? A friend can use {Interact} on the stowaway."
        };
        if(S.Odd || !IsSpawned){
            headings=new[]{"Odd Jobs   /   7 chapters","Last portraits","The theft","Wake rehearsal","Burial and Pumpkin Cup","The escape"};
            hints=new[]{
                $"Click to catch a skeleton. {Interact} returns it to its box.\nHold Tab for all jobs. M shows their locations.",
                "Face a spirit from 2–9 m. Click in the mint window.\nAsk a friend to pose by the ghost for an extra $10.",
                $"Use {Interact} to take a light and restore its coffin. Q dashes.\nR lures. Right click to pass. Free a friend with {Interact}.",
                "Go to the ring in the courtyard. Copy your cue.\nIn a crew, two players pose within six beats.",
                $"Lift with {CarryKey}. Hold {Interact} at the grave. Then aim and click\nto kick. Right click passes. R resets a still ball.",
                $"Carry the heart to South bridge. {Interact} to leave.\nSteal the optional seal for a faster chase and $120."
            };
        }
        for(int j=0;j<6;j++){
            Text(x+23,118+j*82,426,30,(j+1)+"   "+headings[j],18,Brass);
            Text(x+23,144+j*82,426,52,hints[j],15,Chalk);
        }
        Text(x+22,620,428,23,"I  Tools    Y  Emotes    Alt  Cursor    T  View    V  Ping",15,Teal,true);
        Text(x+22,643,428,22,"Wheel  Cycle     G  Drop     B  Take     Enter  Chat",14,Dim,true);
    }
    RenderTexture mapTexture;
    Camera planner;
    int mapStart;
    void MapCamera(){
        if(Application.isBatchMode)return;
        if(!mapOpen){if(planner)planner.enabled=false;return;}
        if(!planner){
            planner=new GameObject("Village survey").AddComponent<Camera>();
            planner.orthographic=true;planner.aspect=1;planner.orthographicSize=49;
            planner.transform.SetPositionAndRotation(Vector3.up*30,Quaternion.Euler(90,0,0));
            planner.nearClipPlane=1;planner.farClipPlane=38;
            planner.backgroundColor=new Color(.053f,.086f,.106f);planner.clearFlags=CameraClearFlags.SolidColor;
            mapTexture=new RenderTexture(1024,1024,24);
            planner.targetTexture=mapTexture;
        }
        planner.enabled=Time.frameCount-mapStart<3;
    }
    void VillageMap(){
        float x=width/2-477;
        RectFill(0,top,width,screenH,Fade(Ink,.845f));
        Panel(x,46,954,628);
        float u=x+25;
        Stamp(mapTexture,u,71,578,578,Color.white);
        RectFill(u,71,578,578,Fade(Ink,.23f));
        Outline(u-1,70,580,580,Rule);
        void Dot(Vector3 point,string label,Color col,int offset=0){
            float a=u+289+point.x*5.898f,b=360-point.z*5.898f;
            var r=new Rect(a-11,b-11+offset,22,22);
            for(int k=0;k<6 && labels.Any(o=>r.Overlaps(o));k++)r.y+=offset>0?23:-23;
            labels.Add(r);
            RectFill(r.x,r.y,r.width,r.height,Ink);Outline(r.x,r.y,r.width,r.height,Fade(col,.77f));
            Text(r.x,r.y-1,r.width,23,label,14,col,true);
        }
        labels.Clear();
        for(int i=0;i<3;i++){
            if(S.Has(i,Shift.Buried))continue;
            string letter=((char)('A'+i)).ToString();
            Dot(Plot(i),letter,Teal);
            Dot(boxes[i].transform.position,letter,Brass,0);
            if(S.Has(i,Shift.Loose) && S.Get(i).carrier==0)Dot(Bones(i),letter,Red);
        }
        if(S.Job==Shift.Portrait){
            for(int j=0;j<3;j++)if(!S.Printed(j))Dot(Subject(j),"P"+(j+1),Jade);
        }else if(S.Job==Shift.Rehearsal)Dot(danceFloor,"Y",Jade);
        else if(S.Job==Shift.Cup){Dot(Pitch(matchBall.Value),"O",Poppy);Dot(Gate(S.GoalLane),"G",Jade);}
        else if(S.Heist && ChaseAct(S.ActIndex)){
            Dot(keeper.Value,"!",Poppy);
            for(int i=0;i<3;i++)if(S.Relic(i) && S.Get(i).courier==0)
                Dot(LightPoint(i),S.ActIndex==Shift.EscapeRun?"H":((char)('A'+i)).ToString(),Jade,23);
            if(S.ActIndex==Shift.EscapeRun){
                Dot(stops[8],"X",Jade,23);
                if(S.stolenSeal==0)Dot(stops[S.Vault(3)],"$",Brass,23);
            }
        }
        if(S.rush>0)Dot(Wick,"!",Teal);
        for(int j=0;j<stops.Length;j++)Dot(stops[j],(j+1).ToString(),FieldAt(j)>=0?Brass:j==S.errand?Teal:Chalk);
        for(int i=0;i<4;i++){
            var player=Seat(i);if(!player)continue;
            Vector3 p=player.transform.position;
            float a=u+289+p.x*5.898f,b=360-p.z*5.898f;
            Color ink=player==Local?Chalk:new Color(.46f,.78f,1f);
            Stamp(bloom,a-23,b-23,46,46,Fade(ink,.58f));
            Glyph("pin",a,b-11,25,ink);
            if(player==Local)Text(a-27,b+3,54,23,"YOU",13,Chalk,true);
        }
        float d=x+638;
        Text(d,84,280,57,"Riverhill",43,Chalk,false,true);
        Text(d,142,280,28,"N O R T H    ↑     /     1 0 0    M",13,Brass);
        Divider(d,187,281,Rule);
        for(int j=0;j<stops.Length;j++){
            var colour=FieldAt(j)>=0?Brass:j==S.errand?Teal:Chalk;
            float y=202+31*j;
            Text(d,y,28,29,(j+1).ToString(),15,Brass);
            Text(d+32,y,178,29,places[j],16,colour);
            int mark=FieldAt(j);
            if(S.Heist && HeistStation(j)!="")Type(d+196,y,94,29,HeistStation(j),15,Jade);
            else if(mark>=0)Text(d+196,y,94,29,FieldName+" "+(char)('A'+mark),15,Brass);
            else if(j==S.errand)Text(d+196,y,94,29,"Supply",15,Teal);
        }
        RectFill(d,495,280,1,Rule);
        Text(d,511,100,27,"Graves",16,Teal);
        Text(d+85,511,98,27,"Coffins",16,Brass);
        Text(d+171,511,111,27,"Runaways",16,Red);
        Text(d,549,293,44,S.Job!=0?commissions[S.PageNumber]:S.Heist?(S.ActIndex==Shift.EscapeRun?"H   Heart      X   Exit      $   Seal":"!   Collector     /     "+acts[S.ActIndex]):S.rush>0?"Pact    /    "+wickNames[S.wick]+"    "+S.rush+"s":S.Long && S.watch>0?FieldObjective():"The active supply stop replenishes water\nand calms the guests.",15,Dim);
        Text(d,604,282,33,"M    Close map",17,Brass);
    }
}

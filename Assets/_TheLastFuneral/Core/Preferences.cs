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
        RectFill(x,42,462,636,Ink); RectFill(x,42,462,3,Brass);
        x+=23;
        Text(x,59,300,48,"Settings",32,Chalk,false,true);
        if(Button(x+308,64,107,"Close"))policies=false;
        for(int i=0;i<3;i++)if(Button(x+i*141,127,134,i==0?"Display":i==1?"Controls":"Audio",optionsPage==i))optionsPage=i;
        float Slide(int line,string label,float value,float min,float max){
            float y=191+line*62;
            Text(x,y,207,36,label,16,Dim);
            Text(x+332,y,82,36,value.ToString("0.##"),16,Teal,true);
            return GUI.HorizontalSlider(new Rect(x+172,y+11,156,22),value,min,max);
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
        RectFill(x,42,470,636,Ink);RectFill(x,42,470,3,Brass);
        Text(x+23,60,350,44,"Your first night",30,Chalk,false,true);
        if(Button(x+353,61,95,"Close"))guide=false;
        string[] headings={"Find the missing clients","Bring them home","Read the signs","Lay them to rest","Work together"};
        string[] hints={
            "Aim and click to cast. Q stuns a runaway. L shows\ntracks. Press M for your village map and Tab for orders.",
            $"Match the letter on the coffin. Press {Interact} to place and\nagain to lock. Use {CarryKey} to lift, help another carrier or drop.",
            $"Stage the coffin with {Interact}. The reader calls the order. Aim\nat the altar or bell and use {Interact}, or press the sign numbers.",
            $"Take the blessed coffin to its matching plot. Hold {Interact}\nto dig, lower it and fill the grave. Repeat three times.",
            "Enter opens chat. V pings. R distracts the guests.\nUse 1–4 to switch gear, G to leave a spare, B to collect."
        };
        for(int j=0;j<5;j++){
            Text(x+23,127+j*101,426,30,(j+1)+"   "+headings[j],18,Brass);
            Text(x+23,160+j*101,426,52,hints[j],15,Chalk);
        }
    }
    void VillageMap(){
        float x=width/2-270;
        RectFill(x-10,55,560,608,Ink);
        Text(x,65,535,40,"RIVERHILL     /     NORTH ↑     /     M to close",16,Brass,true);
        float X(float a)=>x+270+a*5.07f;
        float Y(float a)=>377-a*5.07f;
        for(int i=-4;i<5;i++){
            RectFill(X(10*i),Y(49),1,495,Glass);
            RectFill(X(-49),Y(10*i),495,1,Glass);
        }
        foreach(float z in new[]{-10.5f,0,10.5f})RectFill(X(-43),Y(z),436,3,Dim);
        foreach(float a in new[]{-12,12})RectFill(X(a),Y(41),3,158,Dim);
        RectFill(X(0),Y(10),3,285,Dim);
        void Dot(Vector3 point,string label,Color color,float offset=0){
            float a=X(point.x),b=Y(point.z);
            RectFill(a-4,b-4,8,8,color);
            if(label.Length>0){
                float y=b-24+offset;
                float w=label.Length*7+9;
                var r=new Rect(a-w/2,y,w,19);
                for(int j=0;j<6 && labels.Any(o=>r.Overlaps(o));j++)
                    r.y+=offset>0?19:-19;
                labels.Add(r); RectFill(r.x,r.y,r.width,r.height,Ink);
                Text(r.x-5,r.y,r.width+10,19,label,13,color,true);
            }
        }
        labels.Clear();
        for(int j=0;j<stops.Length;j++)Dot(stops[j],places[j],j==S.errand?Teal:Dim,j==1 || j==3?28:0);
        Dot(stage,"Chapel",Brass);
        for(int i=0;i<3;i++){
            if(S.Has(i,Shift.Buried))continue;
            Dot(Plot(i),((char)('A'+i)).ToString(),Teal);
            Dot(boxes[i].transform.position,((char)('A'+i)).ToString(),Brass,28);
            if(S.Has(i,Shift.Loose) && S.Get(i).carrier==0)Dot(Bones(i),((char)('A'+i)).ToString(),Red);
        }
        for(int i=0;i<4;i++)if(Seat(i))Dot(Seat(i).transform.position,Seat(i)==Local?"YOU":Worker(i),Chalk);
        Text(x,626,540,26,"Mint   Graves & supplies     /     Gold   Coffins     /     Red   Runaways",14,Chalk,true);
    }
}

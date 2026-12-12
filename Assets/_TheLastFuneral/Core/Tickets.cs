using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    static readonly Color Poppy=new(.808f,.347f,.24f),Pulp=new(1,.881f,.666f),Soot=new(.094f,.06f,.079f),
        Jade=new(.69f,.91f,.806f),Slate=new(.093f,.117f,.151f),Wine=new(.31f,.094f,.091f);
    Texture2D ticketMask,sheetMask,noise;
    Font ticketFont;
    float pickerAt;
    Texture2D CutStock(bool punch){
        const int n=64;
        var pixels=new Color32[n*n];
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            float dx=Mathf.Min(i+.5f,n-i-.5f),dy=Mathf.Min(j+.5f,n-j-.5f);
            float a=Mathf.Clamp01(dx+dy-(punch?4.5f:10));
            if(punch)a*=Mathf.Clamp01(Mathf.Sqrt(dx*dx+(dy-32)*(dy-32))-5.3f);
            pixels[j*n+i]=new Color(1,1,1,a);
        }
        var mask=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        mask.SetPixels32(pixels);mask.Apply(false,true);return mask;
    }
    void MakeStock(){
        ticketMask=CutStock(true);sheetMask=CutStock(false);
        ticketFont=Font.CreateDynamicFontFromOSFont(new[]{"Bahnschrift","Franklin Gothic Medium","Segoe UI Semibold","Arial"},22);
        var rng=new System.Random(303);
        var data=new Color32[256*128];
        for(int j=0;j<data.Length;j++)data[j]=new Color32(255,251,234,(byte)rng.Next(12,220));
        noise=new Texture2D(256,128,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Repeat};
        noise.SetPixels32(data);noise.Apply(false,true);
    }
    void Cut(float x,float y,float w,float h,Color color,bool ticket=true){
        if(Event.current.type!=EventType.Repaint || w<=0 || h<=0)return;
        var tex=ticket?ticketMask:sheetMask;
        float cap=Mathf.Min(15,Mathf.Min(w*.25f,h*.36f));
        GUI.color=color;
        for(int i=0;i<3;i++){
            float dx=i==0?0:i==1?cap:w-cap,sw=i==1?w-2*cap:cap;
            GUI.DrawTextureWithTexCoords(new Rect(x+dx,y,sw,h),tex,new Rect(i==0?0:i==1?.25f:.75f,0,i==1?.5f:.25f,1));
        }
        GUI.color=Color.white;
    }
    void Type(float x,float y,float w,float h,string s,int size,Color color,bool center=false){
        if(Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(s))return;
        textStyle.font=ticketFont;textStyle.fontSize=size;textStyle.fontStyle=FontStyle.Normal;
        textStyle.normal.textColor=color;textStyle.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        GUI.Label(new Rect(x,y,w,h),s,textStyle);
    }
    void Paper(float x,float y,float w,float h,Color shade){
        if(Event.current.type!=EventType.Repaint)return;
        Cut(x,y,w,h,shade,false);
        GUI.color=Fade(Chalk,.038f);
        GUI.DrawTextureWithTexCoords(new Rect(x+6,y+3,w-12,h-6),noise,new Rect(0,0,w/256,h/128));
        GUI.color=Color.white;
    }
    void Punched(Rect r,string label,string icon,bool main,float f,bool down){
        float x=r.x,y=r.y+(down?1:0),w=r.width,h=r.height;
        bool big=h>=48 && w>205;
        Color hue=main?Color.Lerp(PaperIvory,Chalk,f):Color.Lerp(Fade(Ink,.62f),Fade(Brass,.15f),f);
        Color ink=main?Print:Color.Lerp(Chalk,Brass,f);
        if(!GUI.enabled){hue=Fade(hue,.56f);ink=Fade(ink,.68f);}
        RectFill(x,y,w,h,hue);
        if(main)Outline(x+4,y+4,w-8,h-8,Fade(Sepia,.65f),1);
        else Outline(x,y,w,h,Fade(Brass,.38f+.52f*f));
        if(icon!=null && w>=130)Glyph(icon,x+23,y+h*.5f,18,ink);
        float pad=icon!=null && w>=130?27:0;
        if(big)Text(x+pad,y,w-pad,h,label,label.Length>20?18:21,ink,true,true);
        else Type(x+pad,y,w-pad,h,label,w<145?14:16,ink,true);
    }
    void Sheet(float x,float y,float w,float h){
        RectFill(x+2,y+6,w,h,Fade(Color.black,.56f));
        RectFill(x,y,w,h,new Color(.055f,.071f,.082f,.992f));
        Outline(x+6,y+6,w-12,h-12,Fade(Brass,.39f));
    }
    void MiniKey(float x,float y,float w,string key,Color c){
        Cut(x,y+2,w,24,Fade(Color.black,.76f),false);
        Cut(x,y,w,24,c,false);Type(x,y+1,w,22,key,14,Soot,true);
    }
    bool MenuRow(int id,float x,float y,float w,string name,string icon){
        var r=new Rect(x-1,y,w,51);
        float f=Focused(r);
        bool active=activeMenu==id && Page || id==0 && !Page && r.x+375>Event.current.mousePosition.x && Event.current.mousePosition.y<r.yMax;
        if(active)f=1;
        if(f>.01f){
            Stamp(darkL,x-12,y,335,51,Fade(Brass,.108f*f));
            Glyph("diamond",x+6,y+26,12,Fade(Brass,f));
        }
        Text(x+23+8*f,y,w-41,51,name,27,Color.Lerp(Chalk,Pulp,f),false,true);
        return Press(r,"paper");
    }
}

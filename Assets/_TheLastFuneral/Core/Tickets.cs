using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    static readonly Color Poppy=new(.93f,.233f,.164f),Pulp=new(1,.881f,.666f),Soot=new(.094f,.06f,.079f),
        Jade=new(.45f,.951f,.799f),Slate=new(.093f,.117f,.151f),Wine=new(.31f,.094f,.091f);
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
        float w=r.width,h=r.height;
        float x=r.x,y=r.y+(down?2.6f:-2*f);
        bool big=h>=48 && w>205;
        bool stub=w>234 && h>=46 && main;
        float column=icon==null?0:big?55:40;
        Color field=main?Color.Lerp(Poppy,Pulp,f):Color.Lerp(Slate,Pulp,f);
        Color letters=Color.Lerp(main?Color.white:Chalk,Soot,f);
        if(!GUI.enabled)field=Fade(field,.53f);
        Cut(x,r.y+4,w,h,main?Wine:Fade(Color.black,.6f));
        Cut(x,y,w,h,field);
        if(!main)RectFill(x+4,y+6,2,h-12,Color.Lerp(Brass,Wine,f));
        if(icon!=null && w>=180)RectFill(x+column,y+8,1,h-16,Fade(letters,.2f));
        Stamp(darkTop,x+7,y+1,w-14,h*.72f,Fade(Chalk,.096f));
        RectFill(x+9,y+1,w-18,1,Fade(Chalk,main?.44f:.18f));
        if(icon!=null)Glyph(icon,x+column*.59f,y+h/2,big?24:18,letters);
        float rw=stub?46:0;
        if(stub){
            for(int i=0;i<7;i++)RectFill(x+w-rw,y+5+i*(h-10)/7,1.25f,3,Fade(letters,.64f));
            Glyph("next",x+w-25+f*5,y+h*.5f,19,letters);
        }
        Type(x+column+2,y+1,w-column-4-rw,h,big?label.ToUpperInvariant():label,big?(label.Length>15?17:20):label.Length>12 && w<210?14:16,letters,true);
    }
    void Sheet(float x,float y,float w,float h){
        Cut(x+1,y+7,w,h,Fade(Color.black,.55f),false);
        Paper(x,y,w,h,new Color(.057f,.076f,.101f,.992f));
        RectFill(x+9,y,w-18,2,Fade(Brass,.67f));
        RectFill(x+9,y,Mathf.Min(w*.21f,94),3,Poppy);
        RectFill(x+w-23,y+1,10,2,Poppy);
    }
    void MiniKey(float x,float y,float w,string key,Color c){
        Cut(x,y+2,w,24,Fade(Color.black,.76f),false);
        Cut(x,y,w,24,c,false);Type(x,y+1,w,22,key,14,Soot,true);
    }
    bool MenuRow(int id,float x,float y,float w,string name,string icon){
        Rect r=new(x,y,w,51);
        float f=Focused(r);if(activeMenu==id && Page)f=1;
        bool down=r.Contains(Event.current.mousePosition) && Mouse.current?.leftButton.isPressed==true;
        float up=down?2:-2*f;
        Cut(x+4,y+5,w-4,50,Fade(Color.black,.54f));
        Cut(x,y+up,w,50,Color.Lerp(new Color(.09f,.106f,.134f,.95f),Pulp,f));
        Color ink=Color.Lerp(Chalk,Soot,f);
        Glyph(icon,x+29,y+25+up,21,Color.Lerp(Brass,Soot,f));
        Type(x+57+5*f,y+up+1,w-85,50,name,18,ink);
        Glyph("next",x+w-25+3*f,y+25+up,15,Fade(ink,.53f+.45f*f));
        return Press(r,"paper");
    }
}

using UnityEngine;
using System.Collections.Generic;

public partial class Funeral
{
    static readonly Color Ink=new(.032f,.048f,.059f,.974f),Chalk=new(1,.95f,.84f),
        Brass=new(.922f,.754f,.453f),Teal=new(.58f,.845f,.732f),Dim=new(.729f,.743f,.715f),
        Red=new(1,.54f,.44f),Glass=new(.09f,.108f,.125f,.942f),Rule=new(.81f,.655f,.413f,.45f);
    static Color Fade(Color c,float opacity)=>new(c.r,c.g,c.b,c.a*opacity);
    Font face,book;
    GUIStyle textStyle;
    float width,screenH,top,left;
    Texture2D darkL,darkTop,darkBottom,vignette,bloom;
    readonly Dictionary<string,Texture2D> glyphs=new();
    readonly Dictionary<int,float> heat=new();
    int lastOver;
    float nextOver;
    void PreparePrint(){
        MakeStock();
        textStyle=new GUIStyle {richText=false,clipping=TextClipping.Clip};
        face=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial"},20);
        book=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Palatino Linotype","Baskerville Old Face"},44);
        Texture2D Pattern(int n,int h,System.Func<float,float,float> alpha){
            var pixels=new Color32[n*h];
            for(int j=0;j<h;j++)for(int i=0;i<n;i++){
                var a=alpha((i+.5f)/n,1-(j+.5f)/h);
                pixels[j*n+i]=new Color(1,1,1,Mathf.Clamp01(a));
            }
            var map=new Texture2D(n,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            map.SetPixels32(pixels);map.Apply(false,true);return map;
        }
        darkL=Pattern(256,1,(x,y)=>1-Mathf.SmoothStep(0,1,Mathf.Clamp01((x-.19f)*1.25f)));
        darkTop=Pattern(1,128,(x,y)=>1-Mathf.SmoothStep(0,1,y));
        darkBottom=Pattern(1,128,(x,y)=>Mathf.SmoothStep(0,1,y));
        vignette=Pattern(256,144,(x,y)=>Mathf.Pow(Mathf.Clamp01(((x-.5f)*(x-.5f)+(y-.48f)*(y-.48f))*2.32f),1.63f));
        bloom=Pattern(72,72,(x,y)=>Mathf.Pow(Mathf.Clamp01(1-4*((x-.5f)*(x-.5f)+(y-.5f)*(y-.5f))),3));
    }
    void ReleasePrint(){
        if(routePrint?.Sheet)Destroy(routePrint.Sheet);
        if(countyPrint?.Sheet)Destroy(countyPrint.Sheet);
        routePrint=countyPrint=null;
        if(ticketFont)Destroy(ticketFont);
        foreach(var p in glyphs.Values)if(p)Destroy(p);
        foreach(var p in new[]{darkL,darkTop,darkBottom,vignette,bloom,ticketMask,sheetMask,noise})if(p)Destroy(p);
    }
    void Stamp(Texture tex,float x,float y,float w,float h,Color c){
        if(!tex || w<=0 || h<=0 || Event.current.type!=EventType.Repaint)return;
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),tex);GUI.color=Color.white;
    }
    void RectFill(float x,float y,float w,float h,Color c)=>Stamp(Texture2D.whiteTexture,x,y,w,h,c);
    void Text(float x,float y,float w,float h,string s,int size,Color color,bool center=false,bool title=false){
        if(Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(s))return;
        textStyle.font=title?book:face;textStyle.fontSize=size;
        textStyle.fontStyle=FontStyle.Normal;
        textStyle.normal.textColor=color;
        textStyle.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        GUI.Label(new Rect(x,y,w,h),s,textStyle);
    }
    void Outline(float x,float y,float w,float h,Color color,float weight=1){
        RectFill(x,y,w,weight,color);RectFill(x,y+h-weight,w,weight,color);
        RectFill(x,y,weight,h,color);RectFill(x+w-weight,y,weight,h,color);
    }
    // Draw each small engraved mark once at high resolution, then reuse the same alpha mask.
    Texture2D Emblem(string key){
        if(glyphs.TryGetValue(key,out var known))return known;
        int side=96;
        var px=new Color32[side*side];
        void Stroke(Vector2 a,Vector2 b,float w){
            Vector2 v=b-a;
            float sq=Mathf.Max(.0001f,v.sqrMagnitude);
            for(int j=Mathf.Max(0,(int)((Mathf.Min(a.y,b.y)-w)*4)-2);j<Mathf.Min(side,Mathf.CeilToInt((Mathf.Max(a.y,b.y)+w)*4)+2);j++)
            for(int i=Mathf.Max(0,(int)((Mathf.Min(a.x,b.x)-w)*4)-2);i<Mathf.Min(side,Mathf.CeilToInt((Mathf.Max(a.x,b.x)+w)*4)+2);i++){
                var rel=new Vector2((i+.5f)/4f,(j+.5f)/4f)-a;
                float d=(rel-v*Mathf.Clamp01(Vector2.Dot(rel,v)/sq)).magnitude;
                byte alpha=(byte)(255*Mathf.Clamp01(.5f+(w*.5f-d)*4));
                int index=i+(side-1-j)*side;
                if(alpha>px[index].a)px[index]=new Color32(255,255,255,alpha);
            }
        }
        void Line(params float[] p){for(int i=2;i<p.Length;i+=2)Stroke(new Vector2(p[i-2],p[i-1]),new Vector2(p[i],p[i+1]),1.55f);}
        void Ring(float x,float y,float r){
            for(int i=0;i<32;i++){
                Vector2 At(int k)=>new(x+r*Mathf.Cos(k*Mathf.PI/16),y+r*Mathf.Sin(k*Mathf.PI/16));
                Stroke(At(i),At(i+1),1.45f);
            }
        }
        switch(key){
            case "fare":Line(2,5,22,5,22,9,20,10,20,14,22,15,22,19,2,19,2,15,4,14,4,10,2,9,2,5);Line(8,9,13,9,13,15,8,15,8,9);Line(17,5,17,7);Line(17,11,17,13);Line(17,17,17,19);break;
            case "ball":Ring(12,12,10);Line(12,7,17,11,15,16,9,16,7,11,12,7,12,2);Line(7,11,3,9);Line(9,16,6,20);Line(15,16,18,20);Line(17,11,21,9);break;
            case "lens":Line(2,7,7,7,9,4,15,4,17,7,22,7,22,20,2,20,2,7);Ring(12,13,4.6f);Ring(19,10,.65f);break;
            case "watch":Ring(12,13,8.8f);Ring(12,13,1);Line(12,8,12,13,16,15);Line(10,2,14,2);Line(12,2,12,4);break;
            case "latch":Ring(7,7,4.8f);Ring(7,7,1);Line(10.5f,10.5f,21,21);Line(15,15,18,12);Line(18,18,21,15);break;
            case "hat":Line(4,17,3,21,21,21,20,17,4,17);Line(7,17,4,4,20,4,17,17);Line(6,13,18,13);break;
            case "fiddle":Line(4,20,3,16,5,13,8,13,11,8,16,13,11,16,11,19,8,22,4,20);Line(6,18,21,3);Line(17,3,21,7);Line(5,4,20,19);break;
            case "host":Line(4,21,4,10,12,3,20,10,20,21,4,21);Line(9,21,9,15,12,12,15,15,15,21);Line(12,1,12,6);Line(10,3,14,3);break;
            case "join":Line(11,4,20,4,20,20,11,20);Line(2,12,15,12);Line(10,7,15,12,10,17);break;
            case "people":Ring(9,7,3.6f);Line(2,20,3,16,6,14,12,14,15,16,16,20);Line(16,4,19,5,20,8,18,11,16,11);Line(18,14,21,16,22,20);break;
            case "plus":Line(12,4,12,20);Line(4,12,20,12);break;
            case "check":Line(3,12,9,18,21,5);break;
            case "close":Line(5,5,19,19);Line(5,19,19,5);break;
            case "copy":Line(5,16,4,16,4,3,15,3,15,5);Line(9,8,20,8,20,21,9,21,9,8);break;
            case "back":Line(14,5,7,12,14,19);break;
            case "next":Line(10,5,17,12,10,19);break;
            case "speaker":Line(3,9,7,9,13,4,13,20,7,15,3,15,3,9);Line(16,9,17,12,16,15);Line(19,6,21,10,21,14,19,18);break;
            case "mute":Line(3,9,7,9,13,4,13,20,7,15,3,15,3,9);Line(16,10,21,15);Line(16,15,21,10);break;
            case "clock":Ring(12,12,9);Line(12,6,12,12,16,14);break;
            case "eye":Line(1,12,6,7,12,5,18,7,23,12,18,17,12,19,6,17,1,12);Ring(12,12,3.5f);break;
            case "book":Line(2,4,7,4,12,7,17,4,22,4,22,18,17,18,12,21,7,18,2,18,2,4);Line(12,7,12,21);Line(5,8,8,9);Line(5,12,8,13);break;
            case "coat":Line(8,3,2,7,4,12,7,11,6,21,18,21,17,11,20,12,22,7,16,3,12,13,8,3);Line(12,13,12,21);break;
            case "quill":Line(3,21,17,7);Line(6,18,8,10,15,4,22,2,20,9,15,11,17,12,12,16,6,18);break;
            case "coffin":Line(8,3,16,3,20,8,16,21,8,21,4,8,8,3);Line(12,7,12,15);Line(9,10,15,10);break;
            case "drop":Line(12,2,6,12,6,17,9,21,15,21,18,17,18,12,12,2);Line(9,15,10,18);break;
            case "pin":Ring(12,9,3);Line(12,22,5,13,4,9,6,4,12,2,18,4,20,9,19,13,12,22);break;
            case "diamond":Line(12,1,21,12,12,23,3,12,12,1);Line(12,7,15,12,12,17,9,12,12,7);break;
            case "smile":Ring(12,12,9);Line(9,9,9,10);Line(15,9,15,10);Line(8,14,10,16,14,16,16,14);break;
            case "music":Line(9,17,9,6,19,3,19,15);Ring(6,17,2.8f);Ring(16,15,2.8f);break;
            case "wave":Line(5,12,5,6,9,4,13,6,13,12);Line(9,13,9,21);Line(3,19,6,14,12,14,16,8);Line(16,3,18,5);Line(18,8,21,7);break;
            case "star":Line(12,1,14,10,22,12,14,14,12,23,10,14,2,12,10,10,12,1);break;
            case "candle":Line(8,21,8,10,16,10,16,21);Line(5,21,19,21);Line(12,8,10,6,12,1,14,6,12,8);Line(13,10,13,14);break;
            case "gear":Ring(12,12,3);Ring(12,12,7);for(int j=0;j<8;j++){float a=j*Mathf.PI/4;Line(12+7*Mathf.Cos(a),12+7*Mathf.Sin(a),12+10*Mathf.Cos(a),12+10*Mathf.Sin(a));}break;
            case "person":Ring(12,7,4);Line(4,21,5,16,9,14,15,14,19,16,20,21);break;
            case "net":Ring(15,9,6);Line(3,21,11,13);Line(10,6,18,14);Line(13,4,20,11);Line(11,12,18,5);break;
            case "spade":Line(4,4,9,4,9,7,7,9,4,9,4,4);Line(8,8,15,15);Line(11,18,18,11,22,17,21,21,17,22,11,18);break;
        }
        var tex=new Texture2D(side,side,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
        tex.SetPixels32(px);tex.Apply(true,true);
        return glyphs[key]=tex;
    }
    void Glyph(string name,float x,float y,float size,Color c){
        if(Event.current.type==EventType.Repaint)Stamp(Emblem(name),x-size/2,y-size/2,size,size,c);
    }
    void Divider(float x,float y,float w,Color c){
        RectFill(x,y,w*.5f-13,1,c);RectFill(x+w*.5f+13,y,w*.5f-13,1,c);
        Glyph("star",x+w*.5f,y,16,Brass);
    }
    void Panel(float x,float y,float w,float h){
        Sheet(x,y,w,h);
    }
    float Focused(Rect r){
        int id=(Mathf.RoundToInt(r.x)+1501)*3163+Mathf.RoundToInt(r.y);
        bool over=r.Contains(Event.current.mousePosition) && GUI.enabled;
        heat.TryGetValue(id,out var f);
        if(Event.current.type==EventType.Repaint){
            f=Mathf.MoveTowards(f,over?1:0,Time.unscaledDeltaTime*7);
            if(f==0)heat.Remove(id);else heat[id]=f;
            if(over && lastOver!=id){
                if(Time.unscaledTime>nextOver){NightAudio.Play("hover");nextOver=Time.unscaledTime+.09f;}
                lastOver=id;
            }else if(!over && lastOver==id)lastOver=0;
        }
        return f;
    }
    bool Press(Rect r,string sound="select"){
        if(!GUI.Button(r,"",GUIStyle.none))return false;
        if(sound!="")NightAudio.Play(sound);GUI.FocusControl(null);return true;
    }
    bool Button(float x,float y,float w,string label,bool main=false)=>KeyButton(new Rect(x,y,w,44),label,main);
    bool KeyButton(Rect r,string label,bool main=false,string sound=null,string icon=null){
        float hot=Focused(r),x=r.x,y=r.y,w=r.width,h=r.height;
        bool down=r.Contains(Event.current.mousePosition) && UnityEngine.InputSystem.Mouse.current?.leftButton.isPressed==true;
        Punched(r,label,icon,main,hot,down);
        return Press(r,sound??(main?"accept":label is "Hide" or "Close" or "Leave" or "Back"?"back":"select"));
    }
    bool Bare(float x,float y,float w,string text,string icon=null,string sound="select"){
        var r=new Rect(x,y,w,38);
        float over=Focused(r);
        Color c=Color.Lerp(Chalk,Brass,over);
        if(icon!=null)Glyph(icon,x+10,y+19,18,c);
        Text(x+(icon==null?0:29),y,w-(icon==null?0:29),38,text,16,c);
        RectFill(x,y+35,w*over,1,Brass);
        return Press(r,sound);
    }
    string InputLine(string key,string value,float x,float y,float w,string placeholder,int limit,string icon){
        bool here=GUI.GetNameOfFocusedControl()==key;
        RectFill(x,y+41,w,1,here?Chalk:Rule);
        Glyph(icon,x+21,y+21,19,here?Brass:Dim);
        GUI.SetNextControlName(key);
        textStyle.font=face;textStyle.fontStyle=FontStyle.Normal;textStyle.fontSize=17;
        textStyle.normal.textColor=Chalk;textStyle.alignment=TextAnchor.MiddleLeft;
        var answer=GUI.TextField(new Rect(x+42,y,w-48,42),value,limit,textStyle);
        if(!here && answer.Length==0)Text(x+42,y,w-49,42,placeholder,16,Dim);
        return answer;
    }
}

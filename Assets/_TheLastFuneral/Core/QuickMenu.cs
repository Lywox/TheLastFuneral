using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    const int Emotes=1, Tools=2;
    int picker;
    bool pointer;
    static readonly string[] moves={"Wave","Dance","Play dead","Laugh"};
    static readonly string[] moveKeys={"Z","X","C","4"};
    static readonly string[] faces={"wave","music","coffin","smile"};
    static readonly string[] moveInfo={"Mark your position for the crew","Dance together near B to distract guests","Lie still and fool the runaways","Share a laugh with the crew"};
    static readonly string[] gearInfo={"R keeps guests distracted for 14 seconds","Reveal tracks and distant runaways","Prepare and cover plots with fewer strokes","Extend your catch range to 4.2 m or more"};
    bool HandsFull=>Local && (Held(Local.OwnerClientId)>=0 || S.Carry(Slot(Local))>=0 || S.Flame(Slot(Local))>=0);
    void SelectPanel(int value){
        picker=value;
        pointer=value!=0 && !LobbyOpen;
        Cursor.visible=LobbyOpen || pointer;
        Cursor.lockState=Cursor.visible?CursorLockMode.None:CursorLockMode.Locked;
        NightAudio.Play(value==0?"back":"paper");
    }
    void Choose(int i){
        if(!LobbyOpen && HandsFull){Say("Free your hands first.");SelectPanel(0);return;}
        if(picker==Emotes)AnticRpc(i+1);
        else GearRpc(i);
        SelectPanel(0);
    }
    bool PickerKeys(Keyboard k){
        if(k.yKey.wasPressedThisFrame || (!LobbyOpen && k.iKey.wasPressedThisFrame)){
            int next=k.yKey.wasPressedThisFrame?Emotes:Tools;
            if(!LobbyOpen && HandsFull){Say("Free your hands first.");return true;}
            SelectPanel(picker==next?0:next);return true;
        }
        if(picker!=0){
            if(k.escapeKey.wasPressedThisFrame || Mouse.current?.rightButton.wasPressedThisFrame==true){
                SelectPanel(0);return true;
            }
            for(int i=0;i<4;i++)if(k[(Key)((int)Key.Digit1+i)].wasPressedThisFrame){Choose(i);return true;}
            if(picker==Emotes){
                if(k.zKey.wasPressedThisFrame)Choose(0);
                else if(k.xKey.wasPressedThisFrame)Choose(1);
                else if(k.cKey.wasPressedThisFrame)Choose(2);
            }
            return true;
        }
        if(LobbyOpen)return false;
        if(k.leftAltKey.isPressed!=pointer){
            pointer=k.leftAltKey.isPressed;
            Cursor.lockState=pointer?CursorLockMode.None:CursorLockMode.Locked;
            Cursor.visible=pointer;
        }
        if(pointer)return true;
        float wheel=Mouse.current?.scroll.ReadValue().y??0;
        if(wheel!=0 && !HandsFull)GearRpc((Gear(Slot(Local))+(wheel>0?3:1))%4);
        return false;
    }
    void DrawPicker(){
        if(picker==0)return;
        bool emote=picker==Emotes;
        float x=width*.5f-309;
        RectFill(0,top,width,screenH,Fade(Ink,.61f));
        Panel(x,210,618,300);
        Glyph(emote?"smile":"coat",x+45,250,28,Brass);
        Text(x+72,226,380,45,emote?"Emotes":"Equipment",32,Chalk,false,true);
        if(Bare(x+510,229,87,"Close","close","back")){SelectPanel(0);return;}
        int hover=-1;
        for(int i=0;i<4;i++){
            var r=new Rect(x+25+i*144,287,136,130);
            float f=Focused(r);
            bool active=!emote && Gear(Slot(Local))==i;
            if(r.Contains(Event.current.mousePosition))hover=i;
            Color col=active?Teal:Color.Lerp(Chalk,Brass,f);
            RectFill(r.x,r.y,r.width,r.height,Color.Lerp(Glass,Fade(Brass,.18f),f));
            Outline(r.x,r.y,r.width,r.height,active?Teal:f>0?Brass:Rule);
            Text(r.x+9,r.y+4,45,22,emote?moveKeys[i]:(i+1).ToString(),14,Brass);
            if(active)Glyph("check",r.xMax-18,r.y+17,15,Teal);
            Glyph(emote?faces[i]:badge[i],r.center.x,r.y+52,39+6*f,col);
            Text(r.x,r.y+85,r.width,30,emote?moves[i]:gearNames[i],18,col,true);
            if(Press(r)){Choose(i);return;}
        }
        string help=hover<0?"Click a card or use 1–4":emote?moveInfo[hover]:gearInfo[hover];
        Text(x+10,429,598,28,help,17,Chalk,true);
        Text(x+10,461,598,24,emote?"Z   Wave     X   Dance     C   Play dead     /     Esc to close":"Wheel to cycle     /     G to drop     /     B to collect",15,Dim,true);
    }
    void Belt(float mid,int slot,bool numbers){
        int active=Gear(slot);
        float x=mid-211;
        for(int i=0;i<4;i++){
            var r=new Rect(x+107*i,656,101,47);
            bool over=pointer && r.Contains(Event.current.mousePosition);
            var col=active==i?Teal:over?Brass:Chalk;
            RectFill(r.x,r.y,101,47,active==i?new Color(.065f,.16f,.15f,.95f):Ink);
            Outline(r.x,r.y,101,47,active==i || over?col:Rule);
            if(numbers)Text(r.x+6,659,16,18,(i+1).ToString(),12,Brass);
            Glyph(badge[i],r.x+23,681,22,col);
            Text(r.x+37,658,64,42,gearNames[i],15,col);
            if(pointer && picker==0 && Press(r) && !HandsFull)GearRpc(i);
        }
        var em=new Rect(width-320,639,138,37);
        var bag=new Rect(width-172,639,140,37);
        if(pointer && picker==0){
            if(KeyButton(em,"Y   Emotes",false,"select","smile"))SelectPanel(Emotes);
            if(KeyButton(bag,"I   Tools",false,"select","coat"))SelectPanel(Tools);
        }else{
            Glyph("smile",em.x+14,657,21,Brass);
            Text(em.x+30,639,115,37,"Y   Emotes",16,Chalk);
            Glyph("coat",bag.x+14,657,21,Brass);
            Text(bag.x+30,639,110,37,"I   Tools",16,Chalk);
        }
    }
}

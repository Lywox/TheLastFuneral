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
    static readonly string[] moveInfo={"Mark your position for the crew","Dance with the crew","Fall to the ground","Share a laugh with the crew"};
    static readonly string[] gearInfo={"A leather-bound service book","Light the path","A long-handled spade","A handwoven net"};
    bool HandsFull=>Local && (InCoach || Run.Carrying(Slot(Local)) || Held(Local.OwnerClientId)>=0 || S.Carry(Slot(Local))>=0 || S.Flame(Slot(Local))>=0);
    void SelectPanel(int value){
        picker=value;pickerAt=Time.unscaledTime;
        pointer=value!=0 && !LobbyOpen;
        Cursor.visible=LobbyOpen || pointer;
        Cursor.lockState=Cursor.visible?CursorLockMode.None:CursorLockMode.Locked;
        NightAudio.Play(value==0?"back":"paper");
    }
    void SelectTool(int tool){
        if(!MayEquip(Slot(Local),tool)){
            Say(jobs[tool]+" equipment only");
            return;
        }
        GearRpc(tool);
    }
    void Choose(int i){
        if(!LobbyOpen && HandsFull){Say("Free your hands first.");SelectPanel(0);return;}
        if(picker==Emotes)AnticRpc(i+1);
        else SelectTool(i);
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
            if(S.Yard && picker==Tools)return true;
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
        if(wheel!=0 && !HandsFull && !S.Yard){
            int seat=Slot(Local);
            int delta=wheel>0?3:1;
            int next=(Gear(seat)+delta)%4;
            if(!MayEquip(seat,next))next=(next+delta)%4;
            SelectTool(next);
        }
        return false;
    }
    void DrawPicker(){
        if(picker==0)return;
        bool emote=picker==Emotes;
        float mid=width*.5f;
        float ease=Mathf.SmoothStep(0,1,(Time.unscaledTime-pickerAt)*6.8f);
        RectFill(0,top,width,screenH,Fade(Ink,.76f*ease));
        Stamp(bloom,mid-456,-35,912,800,Fade(Ink,.85f));
        if(Bare(mid+221,99,95,"Close","close","back")){SelectPanel(0);return;}
        if(!emote && S.Yard){
            int role=Role(Slot(Local));
            Stationery(mid-212,226,424,239);
            Type(mid-187,248,374,26,jobs[role].ToUpperInvariant()+"    /    ISSUED KIT",16,Wax,true);
            Glyph(badge[role],mid,308,41,Wax);
            Text(mid-192,330,384,44,KitTitle(role),28,Print,true,true);
            Text(mid-197,382,394,30,duties[role],18,Sepia,true);
            Type(mid-190,419,380,24,"Bound to your role    /    Esc to close",15,Wax,true);
            return;
        }
        int hover=-1;
        for(int i=0;i<4;i++){
            float angle=i*Mathf.PI*.5f;
            float cx=mid+Mathf.Sin(angle)*202,cy=347-Mathf.Cos(angle)*153;
            var r=new Rect(cx-87,cy-59,174,118);
            float f=Focused(r);
            bool locked=!emote && !MayEquip(Slot(Local),i);
            bool active=!emote && Gear(Slot(Local))==i;
            if(r.Contains(Event.current.mousePosition))hover=i;
            float x=cx-87,y=cy-59+10*(1-ease)-5*f;
            if(locked)f=0;
            Color col=active?PaperIvory:Color.Lerp(Slate,Pulp,f);
            Color text=locked?Dim:active?Soot:Color.Lerp(Chalk,Soot,f);
            RectFill(x,y,174,118,col);
            Outline(x+5,y+5,164,108,Fade(text,.42f));
            Type(x+13,y+10,55,20,"0"+(i+1),14,text);
            if(active)Glyph("check",x+150,y+20,17,Soot);
            Glyph(emote?faces[i]:badge[i],cx,y+44,40+5*f,text);
            Type(x+5,y+75,164,30,locked?jobs[i].ToUpperInvariant()+" ONLY":(emote?moves[i]:gearNames[i]).ToUpperInvariant(),18,text,true);
            if(Press(r)){Choose(i);return;}
        }
        Glyph(emote?"smile":"coat",mid,310,24,Brass);
        Text(mid-113,327,226,47,emote?"Emotes":"Equipment",29,Chalk,true,true);
        Type(mid-107,373,214,24,"1   /   2   /   3   /   4",14,Pulp,true);
        string tip=hover<0?(emote?"Choose a gesture":"Choose your tool"):emote?moveInfo[hover]:gearInfo[hover];
        if(!emote && hover==Shovel && S.Yard)tip=MayEquip(Slot(Local),hover)?"Your shovel stays with you":"Only the Porter can dig and fill graves";
        if(!emote && S.Heist && hover==0)tip="Strengthens speeches during the roundup";
        Text(mid-335,592,670,34,tip,20,Chalk,true);
        Type(mid-318,633,636,24,emote?"Z   WAVE      X   DANCE      C   PLAY DEAD       /       ESC   CLOSE":"WHEEL   CYCLE       G   DROP       B   COLLECT       /       ESC   CLOSE",14,Dim,true);
    }
    static string KitTitle(int role)=>role==1?"Hearse keys":gearNames[role];
    void Belt(float mid,int slot,bool numbers){
        int active=Gear(slot);
        float x=mid-204;
        if(S.Yard){
            Type(mid-180,661,360,34,jobs[active]+"   /   "+KitTitle(active),18,Chalk,true);
        }else for(int i=0;i<4;i++){
            var r=new Rect(x+104*i,656,96,45);
            bool over=pointer && r.Contains(Event.current.mousePosition);
            bool selected=active==i;
            float y=selected?651:over?654:659;
            Color col=selected || over?Soot:Chalk;
            Cut(r.x,y+3,96,45,Fade(Color.black,.66f),false);
            Cut(r.x,y,96,45,selected?Jade:over?Pulp:Fade(Ink,.96f),false);
            if(numbers)Type(r.x+6,y+1,16,18,(i+1).ToString(),12,col);
            Glyph(badge[i],r.x+22,y+24,20,col);
            Type(r.x+37,y+1,60,43,MayEquip(slot,i)?gearNames[i]:jobs[i],14,col);
            if(pointer && picker==0 && Press(r) && !HandsFull)SelectTool(i);
        }
        var em=new Rect(width-315,635,134,37);
        var bag=new Rect(width-171,635,134,37);
        if(pointer && picker==0){
            if(KeyButton(em,"Y   Emotes",false,"select","smile"))SelectPanel(Emotes);
            if(KeyButton(bag,"I   Tools",false,"select","coat"))SelectPanel(Tools);
        }else{
            Punched(em,"Y   Emotes","smile",false,0,false);
            Punched(bag,"I   Tools","coat",false,0,false);
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    string HeistStation(int stop){
        if(S.Job!=0){
            if(S.Job==Shift.Portrait)for(int j=0;j<3;j++)if(S.Plate(j)==stop && !S.Printed(j))return "Photo "+(j+1);
            return "";
        }
        if(S.ActIndex==Shift.EscapeRun)return stop==8?"Exit":S.stolenSeal==0 && S.Vault(3)==stop?"Seal":"";
        for(int i=0;i<3;i++)if(S.Relic(i) && S.Vault(i)==stop && S.Get(i).onGround==0 && S.Get(i).courier==0)return "Light "+(char)('A'+i);
        return "";
    }
    string RelicName(int i)=>S.ActIndex==Shift.EscapeRun?"Heart":"Light "+(char)('A'+i);
    void HeistLedger(float mid){
        float x=mid-330;
        RectFill(0,top,width,screenH,Fade(Ink,.54f));
        Sheet(x,107,660,478);
        Text(x+31,131,378,55,"The night’s work",36,Chalk,false,true);
        Cut(x+461,139,163,35,Pulp);
        Type(x+461,139,163,35,"BONUS    $"+S.Bonus,17,Soot,true);
        for(int i=0;i<4;i++){
            float y=201+i*50;
            bool active=S.ActIndex==i;
            if(active)Cut(x+23,y,613,44,Slate,false);
            Color col=active?Pulp:S.ActIndex>i?Jade:Dim;
            if(S.ActIndex>i)Glyph("check",x+52,y+22,22,Jade);else Type(x+36,y,36,45,"0"+(i+1),18,col,true);
            Type(x+87,y,172,45,acts[i],19,col);
            Text(x+256,y,363,45,tasks[i],16,col);
        }
        RectFill(x+31,410,598,1,Rule);
        for(int i=0;i<3;i++){
            var v=S.Get(i);
            float a=x+34+i*201;
            Type(a,424,196,29,names[i],19,Brass);
            string info=S.Has(i,Shift.Buried)?"At rest":S.Has(i,Shift.Blessed)?"Ready to bury":S.Has(i,Shift.Loose)?
                v.carrier>0?Worker(v.carrier-1):"Missing":S.ActIndex==Shift.Roundup?"Secured":v.courier>0?Worker(v.courier-1):v.onGround>0?"Dropped":places[S.Vault(i)];
            Text(a,455,188,25,info,16,Chalk);
        }
        Text(x+31,493,608,28,"Caught   "+S.tags+"      /      Rescues   "+S.rescues+"      /      Side jobs   "+S.Extras+" of 3      /      M   Village map",16,Jade);
        Text(x+31,528,604,27,S.ActIndex==Shift.EscapeRun?
            S.stolenSeal>0?"Seal secured. Escape with the heart for $120.":"Optional seal at "+places[S.Vault(3)]+"     /     Escape with it for $120":
            "Jobs    ·    Play the organ    /    Two supplies    /    Splash and catch",16,Brass);
    }
    void Destination(float mid,Vector3 p,Vector3 end,string label){
        if(string.IsNullOrEmpty(label))return;
        int distance=Mathf.CeilToInt(Distance(p,end));
        Vector3 dir=Local.transform.InverseTransformDirection(TurnToward(p,end)-p);
        var angle=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
        Cut(mid-146,80,292,36,Fade(Ink,.89f),false);
        float theta=angle*Mathf.Deg2Rad;
        float dx=Mathf.Sin(theta),dy=-Mathf.Cos(theta);
        for(int n=-7;n<=7;n++){
            float front=6-Mathf.Abs(n)*1.35f;
            RectFill(mid-119+dx*front-dy*n-1.5f,98+dy*front+dx*n-1.5f,3,3,Jade);
        }
        Type(mid-93,81,225,34,label+"    "+distance+" m",17,Chalk);
    }
    void HeistHud(){
        int seat=Slot(Local);if(seat<0)return;
        if(!eyes)eyes=Local.GetComponentInChildren<Camera>(true);
        float mid=width*.5f;
        if(S.Odd && !typing && Keyboard.current?.tabKey.isPressed==true){JobLedger(mid);return;}
        if(S.Job!=0){JobHud(mid,seat);return;}
        int act=S.ActIndex,light=S.Flame(seat),hand=Held(Local.OwnerClientId),bone=S.Carry(seat);
        var r=S.Stats(seat);
        var p=Local.transform.position;
        bool chase=ChaseAct(act),escape=act==3,carrier=light>=0;
        bool ledger=!typing && Keyboard.current?.tabKey.isPressed==true;
        bool hunted=S.pursuit==seat+1;
        Stamp(darkTop,0,top,width,168-top,Fade(Ink,.85f));
        Stamp(darkBottom,0,529,width,198-top,Fade(Ink,.83f));
        Cut(27,26,329,103,Fade(Ink,.89f),false);
        Cut(40,38,48,44,Poppy);
        Type(40,39,48,44,"0"+(S.PageNumber+1),22,Color.white,true);
        Text(103,33,242,42,acts[act],29,Chalk,false,true);
        ChapterLine(105,77);
        Type(44,88,309,32,tasks[act],16,Pulp);
        if(!escape){
            for(int i=0;i<3;i++){
                bool done=S.Has(i,act==0?Shift.Sealed:act==1?Shift.Blessed:Shift.Buried);
                float x=29+i*111;
                string a=done?"Done":act==0?S.Get(i).carrier>0?"Held":"Catch":act==1?S.Get(i).courier>0?"Held":S.Get(i).onGround>0?"Down":"Steal":S.Get(i).fill>0?"Fill":"Bury";
                Cut(x,134,104,30,done?Jade:Ink,false);
                Type(x,134,104,30,(char)('A'+i)+"   "+a,15,done?Soot:Chalk,true);
            }
        }else{
            Cut(27,135,329,34,Pulp);
            Type(35,135,312,34,S.stolenSeal!=0?"SEAL TAKEN    /    +$120 ON ESCAPE":"+$120    /    Optional seal at "+places[S.Vault(3)],15,Soot,true);
        }
        Cut(mid-79,22,158,47,Fade(Ink,.94f));
        Glyph("clock",mid-51,45,20,Brass);
        Type(mid-37,23,98,47,$"{S.remaining/60:00}:{S.remaining%60:00}",29,S.remaining<=60?Red:Chalk,true);
        float x0=width-302;
        Cut(x0,26,274,65,Fade(Ink,.88f),false);
        Glyph("eye",x0+28,52,23,Brass);
        Type(x0+54,34,205,33,"SUSPICION      "+S.suspicion+"%",17,Chalk);
        RectFill(x0+19,72,236,5,Slate);RectFill(x0+19,72,2.36f*S.suspicion,5,S.suspicion>60?Poppy:Brass);
        float range=Distance(keeper.Value,p);
        if(chase){
            Color alert=S.feint>0 || S.dazed>0?Jade:hunted?Poppy:Pulp;
            string state=S.dazed>0?"Recovering  "+S.dazed+"s":S.feint>0?"Distracted  "+S.feint+"s":S.pursuit==0?"Searching":hunted?"After you":"After "+Worker(S.pursuit-1);
            Cut(x0,96,274,66,Fade(Ink,.95f),false);RectFill(x0+3,101,3,55,alert);
            Type(x0+19,100,244,30,"COLLECTOR     "+Mathf.CeilToInt(range)+" m",16,alert);
            Text(x0+19,128,243,25,state,16,Chalk);
        }
        if(ledger){HeistLedger(mid);return;}
        if(picker!=0)return;
        labels.Clear();
        labels.Add(new Rect(0,top,356,185-top));labels.Add(new Rect(mid-154,top,308,167-top));labels.Add(new Rect(x0,top,302,170-top));
        float cost=float.MaxValue;Vector3 dest=p;string target="";
        void Aim(Vector3 at,string name,float bias=0){
            float effort=Distance(p,at)+bias;
            if(effort>=cost)return;
            cost=effort;target=name;dest=at;
        }
        void Tag(Vector3 at,float up,string name,Color c){
            if(Distance(p,at)<30 && Clear(p,at))Mark(at+Vector3.up*up,name,c);
        }
        for(int i=0;i<3;i++){
            var v=S.Get(i);var box=boxes[i].transform.position;
            char id=(char)('A'+i);
            if(act==0 && S.Has(i,Shift.Loose)){
                if(v.carrier==0){
                    Tag(Bones(i),2.15f,v.stun>0?"Stunned "+id:"Catch "+id,Red);
                    if(bone<0)Aim(Bones(i),"Catch "+id);
                }
                if(bone==i){Aim(box,"Coffin "+id);Tag(box,1.2f,"Return "+id,Jade);}
            }
            if(S.Relic(i)){
                if(v.courier==0){
                    var q=LightPoint(i);Tag(q,2.2f,RelicName(i),Jade);
                    if(!carrier)Aim(q,v.onGround!=0?"Recover "+RelicName(i):escape?"Chapel heart":places[S.Vault(i)]+"   "+id);
                }
                if(light==i && !escape){Aim(box,"Coffin "+id);Tag(box,1.25f,"Light "+id,Jade);}
                else if(!carrier && v.courier>0 && Seat(v.courier-1))Aim(Seat(v.courier-1).transform.position,"Escort "+Worker(v.courier-1),120);
            }
            if(act==2 && !S.Has(i,Shift.Buried)){
                if(hand<0 && v.fill==0 && boxes[i].HeldBy.Value==Empty){Aim(box,"Lift "+id);Tag(box,1.22f,"Lift "+id,Brass);}
                if(hand==i || v.fill>0 || hand<0 && boxes[i].HeldBy.Value!=Empty){
                    Aim(Plot(i),"Grave "+id,hand==i?-180:v.fill>0?-100:18);Tag(Plot(i),1.5f,"Grave "+id,Jade);
                }
            }
        }
        if(chase){
            if(escape){
                if(carrier)Aim(stops[8],"South bridge");
                Tag(stops[8],3,"Exit",Jade);
                if(S.stolenSeal==0)Tag(stops[S.Vault(3)],2.2f,"Seal   +$120",Brass);
            }
            if(range<24)Tag(keeper.Value,3,"Collector",Red);
        }
        for(int i=0;i<4;i++){
            if(i==seat || !Seat(i))continue;
            var other=Seat(i).transform.position;bool help=S.Stats(i).snared>0;
            if(help && Distance(other,p)<15)Aim(other,"Free "+Worker(i),-120);
            Tag(other,1.39f,help?"Help "+Worker(i):Worker(i),help?Red:Jade);
        }
        Destination(mid,p,dest,target);
        if(r.snared>0 || S.tell==seat+1 || stageFlash>Time.time){
            bool panic=r.snared>0 || S.tell==seat+1;
            Cut(mid-195,163,390,43,panic?Poppy:Pulp);
            Type(mid-194,164,388,42,r.snared>0?"SNARED     /     "+r.snared+"s   ·   Ask for help":panic?"MOVE!    /    Pass or dash":(S.Odd?jobPages[S.PageNumber]:acts[act]).ToUpperInvariant(),19,panic?Color.white:Soot,true);
        }else if(settings.captions && noteUntil>Time.time && note.Length>0){
            Stamp(bloom,mid-404,83,808,130,Ink);Text(mid-306,124,612,37,note,17,Chalk,true);
        }
        Glyph("diamond",mid,360,12,Chalk);
        var street=StreetTarget(Local);
        var (action,k)=Target(Local,false);
        var (lift,j)=Target(Local,true);
        string key=Interact.ToString(),hint="";
        if(r.snared>0){key="";hint="Move away from the Collector";}
        else if(street.op!=0)hint=street.op switch{
            Pick=>"Take "+RelicName(street.arg),Settle=>"Restore soul "+(char)('A'+street.arg),
            RescueCrew=>"Free "+Worker(street.arg),Cash=>"Take seal    /    Faster pursuit",_=>"Escape with the heart"};
        else if(carrier){key=CarryKey.ToString();hint="Set down "+RelicName(light);}
        else if(action=="place")hint="Return "+names[k];
        else if(action=="catch"){key="LMB";hint="Catch "+names[k];}
        else if(action=="bury")hint="Hold to bury   "+S.Get(k).fill+"%";
        else if(action=="dig" && (hand>=0 || lift==""))hint="Hold to dig   "+S.Get(k).dig+"%";
        else if(lift!=""){key=CarryKey.ToString();hint=lift switch{
            "pickup"=>"Lift "+names[j],"assist"=>"Carry together","release"=>"Release "+names[j],_=>"Set down "+names[j]};}
        else if(action!="")hint=action switch{"supply"=>"Collect supplies","equip"=>"Borrow a tool","bell"=>"Ring the bell",_=>action};
        if(hint!=""){
            Cut(mid-178,553,356,48,Ink);
            if(key!="")MiniKey(mid-161,565,52,key,Pulp);
            Type(mid-90,554,257,46,hint,18,Chalk);
            if(action=="bury" || action=="dig")RectFill(mid-155,596,3.1f*(action=="bury"?S.Get(k).fill:S.Get(k).dig),3,Jade);
        }
        string ability=talent[Role(seat)]+(r.cooldown>0?"   "+r.cooldown+"s":"");
        if(carrier || bone>=0){
            int to=carrier?RelayTarget(Local):Receiver(Local,bone);
            ability=to<0?"Aim to pass":to==4?"Throw into coffin":"Pass to "+Worker(to);
            if(bone>=0 && (to!=CoffinReceiver || Distance(p,boxes[bone].transform.position)>3.1f))ThrowGuide(to,bone);
        }
        if(r.snared==0){
            Stamp(bloom,mid-287,577,574,96,Ink);
            Type(mid-219,608,438,29,"RMB    /    "+ability,16,Jade,true);
        }
        Cut(26,605,263,94,Fade(Ink,.91f),false);
        Glyph(badge[Role(seat)],50,628,22,Pulp);
        Type(76,613,202,29,jobs[Role(seat)].ToUpperInvariant(),16,Pulp);
        Type(43,642,234,25,act==0?"Q     Splash    "+S.bottles+" / 3":"Q     Dash     "+(r.boost>0?"Active":r.recover>0?r.recover+"s":"Ready"),15,Chalk);
        Type(43,666,236,24,chase?"R     Decoy     "+(r.whistle>0?r.whistle+"s":"Ready"):"R     Distract guests",15,Chalk);
        Type(width-315,677,287,23,"ALT   Click    M   Map    TAB   Jobs    ESC   Guide",13,Chalk,true);
        Belt(mid,seat,true);
    }
}

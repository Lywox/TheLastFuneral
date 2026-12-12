using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    static readonly string[] wishText={"Reach the platform within 18 s of capture","Finish the rite without a wrong sign","Dig the plot before the blessing"};
    string WishState(int i){
        var v=S.Get(i);
        if(v.outcome==Shift.Missed)return "Missed";
        if(v.outcome==Shift.Met)return S.Has(i,Shift.Buried)?"+$20":"Met";
        if(v.wish==Shift.Express && v.capturedAt>0)return Mathf.Max(0,Shift.Deadline-v.capturedAt+S.remaining)+"s";
        return "Open";
    }
    void Ledger(float mid,int seat){
        float x=mid-313;
        Panel(x,112,626,478);
        Glyph("book",x+43,151,31,Brass);
        Text(x+74,126,296,46,"Night ledger",32,Chalk,false,true);
        Text(x+379,137,227,29,"Bonus earned     $"+S.Bonus,17,Teal);
        string totals=S.offers>0?$"Pacts  ${S.paid*S.award}     Wishes  ${20*S.Wishes}     Relays  ${10*S.Relays}     Jobs  ${15*S.Extras}":
            "Each wish pays $20 at burial. Pass to a teammate and seal for $10.";
        Text(x+30,176,578,26,totals,16,Dim);
        for(int i=0;i<3;i++){
            var v=S.Get(i);float y=216+i*68;
            RectFill(x+28,y,570,1,Rule);
            Text(x+32,y+5,440,28,names[i]+"    /    "+TaskName(i)+"     ·     Plot "+names[i][0]+"    "+v.dig+"% dug",17,Brass);
            string task=S.LastCall?places[S.Site(i)]+"    /    "+v.tuned+" of 2 strikes":
                S.Has(i,Shift.Sleeping)?FieldName+" at "+places[S.Site(i)]+"   /   "+(v.courier>0?Worker(v.courier-1)+" carrying":wishText[v.wish]):wishText[v.wish];
            Text(x+32,y+31,467,28,task,15,Chalk);
            Text(x+498,y+16,92,32,WishState(i),18,v.outcome==Shift.Missed?Red:Teal,true);
        }
        Divider(x+29,423,568,Rule);
        Text(x+31,435,562,26,"Shipment     "+places[S.errand]+"    "+Mathf.RoundToInt(Distance(Local.transform.position,stops[S.errand]))+" m    /    Restores supplies",16,Teal);
        Text(x+31,465,568,25,"Side jobs     /     $15 each     ·     "+S.Extras+" of 3",16,Brass);
        string[] extra={"Play the organ","Shipments "+Mathf.Min(S.deliveries,2)+"/2","Q then catch in 4s"};
        for(int k=0;k<3;k++){
            bool done=(S.sideJobs & (1<<k))!=0;
            Glyph(done?"check":"diamond",x+40+k*187,510,15,done?Teal:Brass);
            Text(x+54+k*187,496,165,28,extra[k],15,done?Teal:Chalk);
        }
        Text(x+31,540,567,27,"H     "+talent[Role(seat)]+"    /    "+talentHint[Role(seat)],15,Chalk);
    }
    void PulseHud(){
        if(!MainView)return;
        for(int j=0;j<4;j++){
            float k=(pulseEnd[j]-Time.time)/.9f;
            if(k<=0)continue;
            float radius=.42f+(1-k*k)*(j==3?11:3.3f);
            for(int a=0;a<40;a++){
                float angle=a*Mathf.PI/20;
                Vector3 p=pulseAt[j]+new Vector3(radius*Mathf.Cos(angle),.14f,radius*Mathf.Sin(angle));
                Vector3 uv=MainView.WorldToViewportPoint(p);
                if(uv.z<.2f || uv.x<0 || uv.x>1 || uv.y<.18f || uv.y>.83f)continue;
                float x=uv.x*width,y=top+screenH*(1-uv.y);
                Stamp(bloom,x-16,y-14,32,28,Fade(j%2==0?Brass:Teal,.63f*k));
                Glyph("star",x,y,7+5*k,Fade(Chalk,k));
            }
        }
    }
    void ThrowGuide(int receiver,int i){
        if(!MainView || receiver==NoReceiver)return;
        var mate=Seat(receiver);
        Vector3 a=Local.transform.position+Vector3.up*.25f;
        Vector3 b=mate?mate.transform.position+Vector3.up*.14f:boxes[i].transform.position+Vector3.up*.49f;
        for(int k=0;k<15;k++){
            Vector3 uv=MainView.WorldToViewportPoint(Arc(a,b,(k+Mathf.Repeat(Time.time*3,1))/15));
            if(uv.z<.28f || uv.y<.18f || uv.y>.8f)continue;
            float x=uv.x*width,y=top+screenH*(1-uv.y);
            Stamp(bloom,x-11,y-11,22,22,Ink);
            RectFill(x-2.6f,y-2.6f,5.2f,5.2f,Teal);
        }
    }
    void Bearing(float mid,int held,int bone){
        Vector3 p=Local.transform.position;
        float cost=float.MaxValue;Vector3 target=default;string label="";
        void Aim(Vector3 point,string text,float bias){
            float effort=bias+Distance(p,point);
            if(effort>=cost)return;
            cost=effort;target=point;label=text;
        }
        int light=S.Flame(Slot(Local));
        int seat=Slot(Local);
        if(ToLantern(seat) && bone<0 && light<0 && (held<0 || held==S.pact-1))Aim(Wick,wickNames[S.wick],0);
        else if(S.trouble>0 && S.caller!=seat+1 && held<0 && bone<0 && light<0)Aim(boxes[S.pact-1].transform.position,"Rescue "+names[S.pact-1][0],0);
        else if(S.LastCall && S.Bells==3)Aim(bellPoint,"Final bell",0);
        else if(light>=0)Aim(Plot(light),"Light plot "+names[light][0],0);
        else if(bone>=0)Aim(boxes[bone].transform.position,"Coffin "+names[bone][0],0);
        else if(held>=0){
            if(S.Has(held,Shift.Loose))Aim(Bones(held),"Find "+names[held][0],0);
            else if(S.Has(held,Shift.Blessed))Aim(Plot(held),"Plot "+names[held][0],0);
            else Aim(stage,"Chapel",0);
        }else for(int i=0;i<3;i++){
            var v=S.Get(i);
            if(S.LastCall || S.Has(i,Shift.Sleeping)){
                int stop=S.Site(i);
                if(FieldAt(stop)==i)Aim(stops[stop],places[stop],16);
                continue;
            }
            if(S.Has(i,Shift.Buried))continue;
            char id=names[i][0];
            if(S.platform==i+1)Aim(stage,"Rite "+id,-28);
            else if(v.fill>0)Aim(Plot(i),"Fill "+id,-30);
            else if(S.Has(i,Shift.Loose)){
                if(v.carrier==0 && (S.Long || Tracking || S.tracked>0 || Distance(p,Bones(i))<18))Aim(Bones(i),"Catch "+id,0);
                if(Role(Slot(Local))==2 && v.wish==Shift.Early && !S.Has(i,Shift.Dug))Aim(Plot(i),"Dig "+id,-15);
            }else{
                bool seal=!S.Has(i,Shift.Sealed);
                if(boxes[i].HeldBy.Value!=Empty){
                    if(!S.Has(i,Shift.Dug))Aim(Plot(i),"Dig "+id,-5);
                    else if(v.helper==0)Aim(boxes[i].transform.position,"Assist "+id,3);
                    continue;
                }
                Aim(boxes[i].transform.position,(seal?"Seal ":"Lift ")+id,seal?-35:-12);
            }
        }
        if(cost==float.MaxValue || Distance(p,target)<2)return;
        float offset=noteUntil>Time.time && settings.captions && note.Length>0?40:0;
        Vector3 d=Local.transform.InverseTransformDirection(TurnToward(p,target)-p);
        float angle=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;
        Stamp(bloom,mid-193,51+offset,386,100,Fade(Ink,.97f));
        // Draw in logical HUD coordinates, independent of the screen scaling matrix.
        float theta=angle*Mathf.Deg2Rad;
        float dx=Mathf.Sin(theta),dy=-Mathf.Cos(theta);
        for(int n=-7;n<=7;n++){
            float front=6-Mathf.Abs(n)*1.4f;
            RectFill(mid-79+dx*front-dy*n-1.4f,98+offset+dy*front+dx*n-1.4f,2.8f,2.8f,Teal);
        }
        Text(mid-62,82+offset,212,32,label+"    "+Mathf.CeilToInt(Distance(p,target))+" m",16,Chalk);
    }
    void RelayHud(float mid,int slot,int held){
        if(Event.current.type!=EventType.Repaint)return;
        int role=Role(slot),bone=S.Carry(slot);
        PulseHud();
        Bearing(mid,held,bone);
        Stamp(bloom,mid-327,590,654,96,Fade(Ink,.95f));
        string line;
        Color color=Teal;
        if(bone>=0){
            int receiver=Receiver(Local,bone);
            ThrowGuide(receiver,bone);
            line=receiver==CoffinReceiver?"Send to coffin "+names[bone][0]:
                receiver>=0?"Pass to "+Worker(receiver):"Aim at a friend or coffin "+names[bone][0];
            if(receiver<0)color=Chalk;
            else {
                RectFill(mid-107,404,214,31,Fade(Ink,.89f));
                Glyph("diamond",mid-88,419,17,Teal);
                Text(mid-76,405,178,28,line,16,Teal,true);
            }
        }else{
            int left=S.Stats(slot).cooldown;
            line=talent[role]+(left>0?"     "+left+"s":"");
            if(left>0)color=Chalk;
            if(left==0 && role==2 && NearbyPlot(Local.transform.position)<0)line+="   /   Within 8 m";
            RectFill(mid-107,650,214,2,Fade(Dim,.33f));
            RectFill(mid-107,650,214*(1-left/(float)Shift.Recharge(role)),2,Brass);
        }
        Text(mid-225,621,450,28,"Right click   /   H     "+line,17,color,true);

        for(int i=0;i<3;i++){
            var v=S.Get(i);
            string status=v.warning>0?"Lid "+v.warning+"s":v.outcome==Shift.Met || (v.wish==Shift.Express && v.capturedAt!=0 && v.outcome==0)?WishState(i):"";
            if(v.deal==Shift.LitPact && S.Has(i,Shift.Buried))
                status="+$"+S.award+(v.outcome==Shift.Met?" +20":"");
            if(status!="" && !S.LastCall)Text(235,68+i*25,82,24,status,15,v.warning>0?Red:Teal);
        }
        float y=155;
        void Buff(int clock,string name){
            if(clock<=0)return;
            RectFill(width-241,y,207,25,Fade(Ink,.74f));
            Text(width-241,y,207,25,name+"    "+clock+"s",15,Teal,true);
            y+=27;
        }
        Buff(S.sanctuary,"Rite shield");Buff(S.convoy,"Steady hands");Buff(S.tracked,"Tracked");
        if(!typing && Keyboard.current?.tabKey.isPressed==true)Ledger(mid,slot);
    }
}

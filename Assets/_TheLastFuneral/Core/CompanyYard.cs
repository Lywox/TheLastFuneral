using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    static readonly string[] Kits={"Soft wheels","Wide ratchet","Long lure"};
    static readonly string[] Benefits={"Less sway and a steadier ride","More time to fasten and react","A longer opening for the net"};
    static readonly string[] NextCall={"Dispatch","Drive to the house","Find the keepsake","Catch the client","Load the hearse",
        "Fasten both straps","Return to church","Enter the chapel","Chapel vigil","Prepare the grave","Bring the coffin","Lower the coffin","Cover the grave","Final prayer","Account settled"};
    string ShiftLine(CallSheet c)=>$"NIGHT   {(c.serial-1)/3+1:00}      /      CALL   {(c.serial-1)%3+1} OF 3";
    int guidedPlot=-1;
    Vector3[] cemeteryPath;
    Vector3 BurialTurn(CallSheet c,Vector3 p,Vector3 goal){
        if(!c.AtCemetery || Clear(p,goal))return TurnToward(p,goal);
        bool returning=c.step==Duty.Grave && c.lead<0 && Distance(c.cot,stage)<3;
        if(c.step==Duty.Grave && c.lead<0 && !returning)return goal;
        if(guidedPlot!=c.offer.plot){
            guidedPlot=c.offer.plot;
            cemeteryPath=CemeteryWalk(guidedPlot);
        }
        int direction=returning?-1:1;
        // Look for the furthest visible waypoint in the direction of travel.
        for(int j=returning?0:cemeteryPath.Length-1;j>=0 && j<cemeteryPath.Length;j-=direction){
            var waypoint=cemeteryPath[j];
            if(Distance(p,waypoint)>1.15f && Clear(p,waypoint))return waypoint;
        }
        return goal;
    }
    void DrawSeatPlan(CallSheet c,int mine){
        int count=0;
        for(int j=0;j<4;j++){
            int slot=OwnerOf(j),place=CoachPlace(j);
            bool aboard=c.Riding(slot);
            if(aboard)count++;
            float x=39+116*(place%2),y=193+31*(place/2);
            RectFill(x,y,111,27,Fade(Ink,.88f));
            RectFill(x,y,4,27,aboard?Jade:Rule);
            Type(x+10,y,100,27,jobs[j]+(slot==mine?"   •":""),15,aboard?Jade:slot==mine?Pulp:Dim);
        }
        Type(39,162,284,25,"HEARSE     /     "+count+" of 4 aboard",15,Chalk);
    }
    void YardHud(){
        if(!Local || picker!=0)return;
        int mine=Slot(Local);if(mine<0)return;
        var c=Run;
        if(c.step==Duty.Phone){if(touring || ledger)OfficeView(c);else PhonePanel(c);return;}
        if(c.step==Duty.Receipt){StubPanel(c);return;}
        var p=Local.transform.position;
        var a=c.offer;var s=c.step;
        float mid=width*.5f;
        bool riding=c.Riding(mine);
        labels.Clear();
        for(int i=0;i<4;i++)if(i!=mine && Seat(i) && !c.Riding(i)){
            var other=Seat(i).transform.position;
            if(Clear(p,other))Mark(other+Vector3.up*1.23f,Worker(i),Jade);
        }
        if(pingUntil>Time.time)Mark(ping,"Crew mark",Brass);
        Stamp(darkTop,0,top,width,168-top,Fade(Ink,.78f));
        Stamp(bloom,-341,-149,1165,403,Fade(Ink,.73f));
        Type(39,28,510,26,cases[a.contract]+"    /    "+Dispatch.Client[a.kind]+"    /    "+fronts[Front(c)],16,Pulp);
        Text(37,53,492,49,OnCase(c)?cases[a.contract]:s==Duty.Play?(c.beat+1)+" / "+vigilChapters.Length+"    "+vigilChapters[c.beat]:c.spill>0 && s==Duty.Catch?"Recapture the escapee":c.spill>0 && s==Duty.Lift?"Reload the coffin":NextCall[(int)s],29,Chalk,false,true);
        if(Role(mine)==3 && CanCollect(c) && !OnCase(c)){
            if(Within(p,LetterAt(c),7))Mark(LetterAt(c)+Vector3.up*1.6f,"R   Letter   +$30",Pulp);
        }
        Vector3 goal=c.Car;string dest="Hearse",action="",help="",gauge="";
        Color tint=Jade;
        float ratio=-1;
        if(c.Trip){
            DrawSeatPlan(c,mine);
            if(!riding){
                action="E    Board the hearse";
                help=c.driver<0?"Only the Driver can take the wheel.":"Driver    /    "+Worker(c.driver);
            }else{
                dest="";
                RoadCard(c,mine,ref action,ref help,ref gauge,ref ratio,ref tint);
            }
        }else if(OnCase(c)){
            CaseHud(c,p,mine,ref goal,ref dest,ref action,ref help,ref ratio,ref gauge);
        }else if(s==Duty.Find){
            goal=Souvenir(c);dest=Dispatch.Object[a.kind];
            action="E    Collect the "+dest.ToLowerInvariant();help=Dispatch.Request[a.kind];
            if(a.Study && p.y<4.21f){
                bool climbing=p.x>a.House.x+3.8f && Mathf.Abs(p.z-a.House.z)<5.7f;
                goal=climbing?StairTop(c):StairFoot(c);
                dest=climbing?"Study landing":"Stairs";
                action=climbing?"Climb to the study":"Find the stairs on the east side";
                help="The "+Dispatch.Object[a.kind].ToLowerInvariant()+" is upstairs";
            }
        }else if(s==Duty.Catch){
            goal=c.patient;dest=CanCatch(c)?"Cast now":"Client";
            float range=Role(mine)==3?2.94f:2.38f;
            var delta=c.patient-p;delta.y=0;
            bool facing=delta.magnitude<=.62f || Vector3.Dot(Local.transform.forward,delta.normalized)>=.78f;
            bool cast=CanCatch(c);
            bool ground=p.y<2.1f;
            bool clear=ground && Clear(p,c.patient);
            bool inRange=delta.magnitude<=(LureRange(c));
            if(!ground && a.Study && c.spill==0){
                bool onSteps=p.x>a.House.x+3.9f && p.z<a.House.z+3.1f;
                goal=onSteps?StairFoot(c):StairTop(c);
                dest="Stairs down";
            }
            action=!ground?"Go downstairs to the gallery":!clear?"Get a clear view of the client":
                cast?delta.magnitude>range?"Move closer!":facing?"Click    Throw the net":"Face the client":
                !inRange?"Move within calling distance":
                c.lure>0?"Wait for the pause…":c.guard>0?"Follow their escape":"Q    Offer the "+Dispatch.Object[a.kind].ToLowerInvariant();
            help="Net   "+(int)c.work+" / "+NetCount(c)+"     •     "+(a.kind==6?"Follow the hat":c.guard>0 && c.lure<=0?"Lure ready in "+c.guard.ToString("0.0")+"s":a.kind==7?"Wait for the bow":"One cast per lure");
            if(c.harried>0 && c.guard>0 && c.lure<=0)help=a.nature==1?"Stolen lure   /   Recovering…":"Staggered   /   Recovering…";
            if(c.guard<=0 && c.lure<=0)help=natures[a.nature]+"    /    "+advice[a.nature]+"    •    "+(int)c.work+" / "+NetCount(c);
            if(c.second>0)dest="Second client";
            ratio=c.lure>0?Mathf.Clamp01(c.lure/OpenTime(c)):1-c.guard/3.85f;gauge="LURE";
            RectFill(mid-3,357,6,6,cast && clear && facing && delta.magnitude<range?Jade:Chalk);
        }else if(c.Haul){
            bool free=c.lead<0;
            bool deliver=c.handled!=0 && Within(c.cot,DropSpot(c),3.55f);
            goal=free?c.cot:DropSpot(c);
            dest=free?"Stretcher":s==Duty.Lift?"Rear hatch":s==Duty.Chapel?"Chapel aisle":"Plot "+(a.plot+1);
            action=deliver?(s==Duty.Lift?"E    Slide into the coffin":s==Duty.Chapel?"E    Set down in the west bay":"E    Set down at the grave"):free?"F    Take a handle":c.Carrying(mine)?"Walk to the marker    /    F   Let go":"Porter only";
            help=free?"Porter only   /   Q steadies the load":"Take wide turns"+"    /    Q   Balance";
            if(!free){ratio=c.lean*.01f;gauge="SWAY";}
        }else if(s==Duty.Strap){
            goal=c.breakdown==1?c.Car+c.Facing*2.45f:c.Tail;dest=c.breakdown==1?"Engine":"Ratchet";action="E    Tighten on green    /    "+c.beat+" of 2";help=c.Green?"Now!":"Wait for the needle";
            if(c.breakdown==0 && Role(mine)==1){
            float q=c.kit==1?.28f:.185f;
            Cut(mid-194,471,388,39,Ink,false);
            RectFill(mid-173,484,346,12,Slate);
            RectFill(mid-346*q,484,692*q,12,Jade);
            RectFill(mid-175+c.Needle*346,476,4,28,Chalk);
            }
        }else if(s==Duty.Play){
            goal=PrayerAt(c);
            VigilHud(c,mine,p,ref dest,ref action,ref help,ref ratio,ref gauge);
        }else if(s==Duty.Committal){
            goal=Graveside(c);dest="Plot "+(a.plot+1)+"   /   Foot of grave";
            action=!AtGraveside(p,c)?"Stand in the brass ring at the foot of the grave":"Hold E    Read the final prayer";
            help=c.work>0?FarewellLine(c):"The family waits for the Priest to conclude the burial.";
            gauge="PRAYER";ratio=c.work/FarewellSeconds;
        }else{
            goal=c.cot;dest="Plot "+(a.plot+1);
            if(s==Duty.Lower){
                action="Q    Head   "+c.head+"/5          E    Foot   "+c.foot+"/5";help="Alternate ends. Keep the coffin level.";
                ratio=(c.head+c.foot)*.1f;gauge="DEPTH";
            }else{
                bool excavating=s==Duty.Dig;
                goal=WorkSpot(c);
                dest="North Rest   /   Plot "+(a.plot+1);
                int porter=OwnerOf(Porter);
                if(porter!=mine){
                    string job=excavating?"dig":"cover the coffin";
                    action=c.digger==porter?Worker(porter)+(excavating?" is digging":" is covering the coffin"):
                        "Waiting for "+Worker(porter)+" to "+job;
                    help=excavating?"Porter only    /    The coffin stays in the chapel":"Porter only    /    Keep the edge clear";
                }else{
                    action=!AtWorkSpot(p,c)?"Stand on the brass marker at plot "+(a.plot+1):
                        Gear(mine)!=Shovel?"3    Equip the shovel":
                        excavating?"Hold E    Dig the grave":"Hold E    Return the soil";
                    help=excavating?"Leave the coffin at church until the grave is ready":"Use the pile beside the grave";
                }
                gauge=(int)c.work+" / "+SpadeLoads;
                ratio=(c.work+c.stroke)/SpadeLoads;
            }
        }
        ExtraHud(c,mine,p,ref goal,ref dest,ref action,ref help);
        if(!riding)CountyDial(c,mine,goal,dest,false);
        float distance=Distance(p,goal);
        if(dest.Length>0 && distance>(s==Duty.Committal?1.03f:s==Duty.Play && c.beat>=8?.83f:c.Earthwork || s==Duty.Play || OnCase(c)?1.08f:2.95f)){
            var dir=Local.transform.InverseTransformDirection(BurialTurn(c,p,goal)-p);
            float angle=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
            float rad=angle*Mathf.Deg2Rad;
            Vector2 arrow=new Vector2(Mathf.Sin(rad),-Mathf.Cos(rad));
            Vector2 lateral=new Vector2(-arrow.y,arrow.x);
            for(int j=-8;j<=8;j++){
                Vector2 v=arrow*(6-1.32f*Mathf.Abs(j))+lateral*j;
                RectFill(mid+v.x-1,41+v.y,2.8f,2.8f,Pulp);
            }
            Type(mid-131,61,262,30,dest+"    "+Mathf.CeilToInt(distance)+" m",17,Chalk,true);
            if(MainView){
                var mark=MainView.WorldToViewportPoint(goal+Vector3.up*(s==Duty.Catch?1.99f:1.59f));
                if(mark.z>0 && mark.y>.24f && mark.y<.81f){
                    var x=mark.x*width;var y=top+(1-mark.y)*screenH;
                    Glyph("diamond",x,y,22,Ink);Glyph("diamond",x,y,14,Pulp);
                }
            }
        }
        if(distance>4.2f && !riding && (c.Trip || s==Duty.Find && !OnCase(c) && Distance(p,a.House)>8 || c.Haul && c.lead<0)){
            action=(c.Trip?"Walk to the hearse":s==Duty.Find?(Distance(p,a.House)<3.5f?"Walk up to the "+dest.ToLowerInvariant():"Enter "+a.Address):"Return to the stretcher");
            help="W A S D    Move      •      Shift    Run";
        }
        if(s==Duty.Grave && c.lead<0 && Distance(c.cot,stage)<3 && distance>4){
            action="Return to the chapel for the coffin";
            help="F    Take the handle in the west bay";
        }
        if(s==Duty.Dig && distance>5 && Role(mine)==Porter){
            action="Go to North Rest   /   Plot "+(a.plot+1);
            help="Take the path beside the crypt. Press 3 for the shovel.";
        }
        if(s==Duty.Strap && !Within(p,c.Tail,3.8f))action="Walk to the back of the hearse";
        if(Role(mine)==3 && CanCollect(c) && Within(p,LetterAt(c),1.96f))help="R    Take the family letter for a $30 tip";
        if(c.breakdown==2 && c.Haul){
            action="Q    Refit the loose wheel";help="Stand beside the stretcher";
        }
        if(c.breakdown==1 && s==Duty.Strap){
            action="E    Repair the engine   /   "+c.repairs+" of 3";help="Work at the front bumper";
        }
        int taskRole=JobFor(c);
        RectFill(33,102,338,27,Fade(Ink,.74f));
        Type(41,102,322,27,"YOU   /   "+jobs[Role(mine)]+"      ·      ON CALL   /   "+jobs[taskRole],15,Chalk);
        bool showIncident=c.incident switch{
            1=>s<=Duty.Strap && (c.extra&2)==0 && c.repairs<3,2=>s==Duty.Back,3=>c.Haul,
            4=>s==Duty.Play,5=>c.Earthwork,6=>s==Duty.Find,7=>CanCollect(c),8=>s==Duty.Catch,_=>false
        };
        if(showIncident){
            RectFill(33,130,338,24,Fade(Ink,.74f));
            Type(41,130,330,24,disruptions[c.incident],14,Pulp);
        }
        if(taskRole!=Role(mine) && !c.Trip){
            action=jobs[taskRole]+"    /    "+Worker(OwnerOf(taskRole))+"    ·    "+(s==Duty.Play?vigilChapters[c.beat]:NextCall[(int)s]);
            help=s==Duty.Play?"The Priest leads the vigil. Leave the east aisle open.":"Only the "+jobs[taskRole]+" can do this job.";
            if(s==Duty.Committal){
                action=c.work>0?"The Priest is reading the final prayer":"Gather at the foot of the grave";
                help=c.work>0?FarewellLine(c):"Only the Priest can finish this service.";
            }else if(s!=Duty.Play)ratio=-1;
        }
        ExtraHud(c,mine,p,ref goal,ref dest,ref action,ref help);
        JokeHud(c,mine,p,ref action,ref help);
        if(Vacant(c)){
            action=IsServer?"F5    Take the vacant "+jobs[taskRole]+" post":"Waiting for host to staff the "+jobs[taskRole]+" post";
            help="This task is locked until a "+jobs[taskRole]+" takes over.";
            ratio=-1;
        }
        Stamp(darkBottom,0,479,width,250-top,Ink);
        Stamp(bloom,mid-478,498,956,263,Fade(Ink,.76f));
        if(ratio>=0 && (s!=Duty.Catch || c.guard>0)){
            var col=ratio>.72f && (c.Haul || c.Trip)?Red:Pulp;
            Type(mid-144,546,74,24,gauge,14,Chalk);
            RectFill(mid-73,556,215,5,Fade(Ink,.93f));
            RectFill(mid-73,556,215*Mathf.Clamp01(ratio),5,col);
        }
        Type(mid-371,585,742,36,action,22,Color.black,true);
        Type(mid-371,583,742,36,action,22,tint==Poppy?Red:Chalk,true);
        Text(mid-348,621,696,34,noteUntil>Time.time?note:help,17,Pulp,true);
        Glyph("book",46,674,21,Brass);
        Type(66,659,276,31,"Tab    Case notes       M    Map",16,Chalk);
        if(!riding && !c.Carrying(mine) && s!=Duty.Play && !HandsFull){
            if(pointer)Belt(mid,mine,true);
            else{
                Glyph("smile",width-235,674,19,Pulp);
                Type(width-214,659,98,31,"Y   Emotes",16,Chalk);
                Glyph(badge[Gear(mine)],width-109,674,20,Brass);
                Type(width-89,659,87,31,"I   Kit",16,Chalk);
            }
        }
        if(Keyboard.current!=null && Keyboard.current.tabKey.isPressed)FoldedRoute(c);
        else if(!typing && Keyboard.current!=null && Keyboard.current.mKey.isPressed)
            CountyDial(c,mine,riding?c.Parking:goal,dest,true);
    }
}

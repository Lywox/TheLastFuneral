using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    static readonly string[] Kits={"Soft wheels","Wide ratchet","Long lure"};
    static readonly string[] Benefits={"Less sway and a steadier ride","More time to fasten and react","A longer opening for the net"};
    static readonly string[] NextCall={"Dispatch","Drive to the house","Find the keepsake","Catch the client","Load the hearse",
        "Fasten both straps","Return to church","Enter the chapel","Play the farewell","Prepare the grave","Bring the coffin","Lower together","Cover the grave","Account settled"};
    string ShiftLine(CallSheet c)=>$"NIGHT   {(c.serial-1)/3+1:00}      /      CALL   {(c.serial-1)%3+1} OF 3";
    static readonly string[] WishTitle={"Play the farewell","Keep the beat","Remember the keys","Pose for the portrait"};
    static readonly string[] PoseTitle={"Wave","Dance","Fall"};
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
    void YardHud(){
        if(!Local || picker!=0)return;
        int mine=Slot(Local);if(mine<0)return;
        var c=Run;
        if(c.step==Duty.Phone){PhonePanel(c);return;}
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
        Type(39,28,430,26,"Call "+c.serial+"     ·     "+Dispatch.Client[a.kind],16,Pulp);
        Text(37,53,492,49,s==Duty.Play?WishTitle[(int)a.Wish]:NextCall[(int)s],29,Chalk,false,true);
        if(CanCollect(c)){
            if(Within(p,LetterAt(c),7))Mark(LetterAt(c)+Vector3.up*1.6f,"R   Letter   +$30",Pulp);
        }
        Vector3 goal=c.Car;string dest="Hearse",action="",help="",gauge="";
        Color tint=Jade;
        float ratio=-1;
        if(c.Trip){
            if(!riding){
                action="E    Board the hearse";
                help=c.driver<0?"First aboard drives. Let your crew climb in.":"Driver    /    "+Worker(c.driver);
            }else{
                dest="";
                RoadCard(c,mine,ref action,ref help,ref gauge,ref ratio,ref tint);
            }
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
            bool inRange=delta.magnitude<=(Role(mine)==3?7.5f:6.25f);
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
            ratio=c.lure>0?Mathf.Clamp01(c.lure/OpenTime(c)):1-c.guard/3.85f;gauge="LURE";
            RectFill(mid-3,357,6,6,cast && clear && facing && delta.magnitude<range?Jade:Chalk);
        }else if(c.Haul){
            bool free=c.lead<0;
            bool deliver=Within(c.cot,DropSpot(c),3.55f);
            goal=free?c.cot:DropSpot(c);
            dest=free?"Stretcher":s==Duty.Lift?"Rear hatch":s==Duty.Chapel?"Organ":"Plot "+(a.plot+1);
            if(!free && !c.Carrying(mine))Mark(c.cot+Vector3.up*1.45f,"F   Assist",Jade);
            action=deliver?(s==Duty.Lift?"E    Slide into the coffin":s==Duty.Chapel?"E    Set down by the organ":"E    Set down at the grave"):free?"F    Take a handle":c.Carrying(mine)?"Walk to the marker    /    F   Let go":"F    Help carry    /    Q   Steady";
            help=free?"One person can wheel it. Two keep it steady.":(c.mate>=0?"Hold opposite ends":"Take wide turns")+"    /    Q   Balance";
            if(!free){ratio=c.lean*.01f;gauge="SWAY";}
        }else if(s==Duty.Strap){
            goal=c.Tail;dest="Ratchet";action="E    Tighten on green    /    "+c.beat+" of 2";help=c.Green?"Now!":"Wait for the needle";
            float q=c.kit==1?.28f:.185f;
            Cut(mid-194,471,388,39,Ink,false);
            RectFill(mid-173,484,346,12,Slate);
            RectFill(mid-346*q,484,692*q,12,Jade);
            RectFill(mid-175+c.Needle*346,476,4,28,Chalk);
        }else if(s==Duty.Play){
            goal=serviceDesk;dest="Organ";action=WaitHand(c,mine)?"Pass the phrase    /    Q   Pump bellows":"Play the numbered keys from left to right";
            help=Dispatch.Song[a.kind]+"    /    Q   Pump for a solo phrase";
            bool passing=WaitHand(c,mine);
            bool recall=a.Wish==Dispatch.Finale.Recall;
            if(a.Wish==Dispatch.Finale.Pulse){
                if(!passing)action=c.OnBeat?"Now!   Hit the highlighted number":"Play when the marker crosses green";
                Cut(mid-162,403,324,32,Ink,false);
                RectFill(mid-152,416,304,6,Slate);
                RectFill(mid-77,416,154,6,Jade);
                RectFill(mid-154+c.Needle*304,409,4,20,Chalk);
                help="Q   Slow the beat     /     "+Dispatch.Song[a.kind];
            }else if(recall){
                if(!passing)action="Repeat the hidden keys. Q reveals the pattern.";
                help="Read the pipes from left to right    /    1     2     3";
            }else if(a.Wish==Dispatch.Finale.Pose){
                if(!passing)action=PoseTitle[a.Note(c.beat)]+" for the lens    /    Press "+(1+a.Note(c.beat));
                help="1    Wave          2    Dance          3    Play dead";
            }
            for(int j=0;j<a.Beats;j++){
                float x=mid+(j-a.Beats*.5f)*52;
                bool active=j==c.beat;
                Cut(x,458,46,58,j<c.beat?Jade:active?Pulp:Ink,false);
                Type(x,456,46,62,recall && c.hold<=0 && c.clock>3.5f && j>=c.beat?"?":(a.Note(j)+1).ToString(),23,j<=c.beat?Soot:Dim,true);
                if(active)RectFill(x+4,522,38,3,Poppy);
            }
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
        if(!riding)CountyDial(c,mine,goal,dest,false);
        float distance=Distance(p,goal);
        if(dest.Length>0 && distance>(c.Earthwork?1.08f:2.95f)){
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
        if(distance>4.2f && !riding && (c.Trip || s==Duty.Find && Distance(p,a.House)>8 || c.Haul && c.lead<0)){
            action=(c.Trip?"Walk to the hearse":s==Duty.Find?(Distance(p,a.House)<3.5f?"Walk up to the "+dest.ToLowerInvariant():"Enter "+a.Address):"Return to the stretcher");
            help="W A S D    Move      •      Shift    Run";
        }
        if(s==Duty.Grave && c.lead<0 && Distance(c.cot,stage)<3 && distance>4){
            action="Return to the chapel for the coffin";
            help="F    Take the handle by the organ";
        }
        if(s==Duty.Dig && distance>5 && Role(mine)==Porter){
            action="Go to North Rest   /   Plot "+(a.plot+1);
            help="Take the path beside the crypt. Press 3 for the shovel.";
        }
        if(s==Duty.Play && !Within(p,serviceDesk,3.85f)){
            action="Walk up to the organ";help="Use the centre aisle";
        }
        if(s==Duty.Strap && !Within(p,c.Tail,3.8f))action="Walk to the back of the hearse";
        if(CanCollect(c) && Within(p,LetterAt(c),1.96f))help="R    Take the family letter for a $30 tip";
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
                Type(width-89,659,87,31,"I   Tools",16,Chalk);
            }
        }
        if(Time.time-flashAt<.33f)RectFill(0,top,width,screenH,Fade(Chalk,.39f*(1-(Time.time-flashAt)/.33f)));
        if(Keyboard.current!=null && Keyboard.current.tabKey.isPressed)FoldedRoute(c);
        else if(!typing && Keyboard.current!=null && Keyboard.current.mKey.isPressed)
            CountyDial(c,mine,riding?c.Parking:goal,dest,true);
    }
}

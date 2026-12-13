using UnityEngine;
public partial class Funeral {
    void RoadCard(CallSheet c,int mine,ref string action,ref string help,ref string gauge,ref float ratio,ref Color tint){
        bool pilot=mine==c.driver;
        var a=c.offer;
        var goal=c.Parking;
        float speed=Mathf.Abs(c.speed);
        float remaining=Distance(goal,c.Car);
        float at=HearseDrive.Along(a,c.Car);
        var lead=HearseDrive.Ahead(c,5);
        float off=Distance(c.Car,a.Road(at));
        bool backwards=Vector3.Dot(c.Facing,(lead-c.Car).normalized)<-.46f;
        string name=c.step==Duty.Out?a.Address:"Chapel square";
        action=pilot?"W   Drive      S   Reverse      A / D   Steer      Space   Brake":"Riding with "+(c.driver>=0?Worker(c.driver):"the crew");
        help=pilot?"C   Rear view     •     Stop in the gold ring":c.step==Duty.Back?"Driver guards the lid":"Wait for the driver to park";
        if(pilot && speed<.25f)help="Hold R   Align to road      •      E   Get out";
        if(pilot && backwards && !c.InBay)action=speed<.25f?"Hold R to turn around, or reverse with S":"Turn back towards "+name;
        if(pilot && c.impact>0){action="Road blocked     •     Reverse clear";tint=Poppy;}
        if(pilot && c.tow>0){
            gauge="TURN";ratio=c.tow/HearseDrive.TowSeconds;action="Keep holding R";
        }else if(c.step==Duty.Back){
            gauge="LID";ratio=c.noise*.01f;
            if(pilot && c.HardTurn)action="Space    Ease off through the turn";
            if(c.timeLeft>0){
                action=Dispatch.Trouble[a.kind]+(pilot?"!     Q   Secure the lid":"!     Warn the driver");
                help=pilot?"Or hold Space to brake":"Driver only";tint=Poppy;
            }
        }
        if(pilot && remaining<7 && c.timeLeft<=0){
            action=c.InBay?"Space    Stop here":"Slow down for "+name;
            help=c.InBay?"Park inside the gold ring":"Approach the gold ring";
        }
        if(Event.current.type!=EventType.Repaint)return;
        CountyDial(c,mine,goal,name,false);
        float x=width-140,y=291;
        var vector=lead-c.Car;
        var angle=Mathf.DeltaAngle(c.yaw,HearseDrive.Bearing(vector));
        var cue=c.InBay?"Park here":backwards?"Turn around":off>4?"Rejoin road":Mathf.Abs(angle)<17?"Ahead":angle>0?"Right":"Left";
        Type(x-102,y-20,106,25,cue,14,Jade,true);
        Type(x+4,y-20,94,25,(c.speed<-.05f?"R   ":c.speed>.05f?"D   ":"N   ")+Mathf.RoundToInt(speed*3.6f)+" km/h",14,Chalk,true);
    }
    ParishChart routePrint,countyPrint;
    void CountyDial(CallSheet c,int mine,Vector3 goal,string dest,bool full){
        if(Event.current.type!=EventType.Repaint)return;
        bool riding=c.Riding(mine);
        var p=riding?c.Car:Local.transform.position;
        var facing=riding?c.Facing:Local.transform.forward;
        var a=c.offer;
        var chart=routePrint??=new ParishChart();
        int burialPlot=c.AtCemetery?a.plot:-1;
        chart.Prepare(a,false,burialPlot);
        if(full || chart.Offset(p).magnitude>.39f || chart.Offset(goal).magnitude>.4f){
            chart=countyPrint??=new ParishChart();chart.Prepare(a,true,burialPlot);
        }
        float size=full?574:riding?232:178;
        float x=full?width*.5f:width-size*.5f-24,y=full?354:18+size*.5f;
        if(full)RectFill(0,top,width,screenH,Fade(Ink,.94f));
        Stamp(bloom,x-size*.61f,y-size*.59f,size*1.22f,size*1.22f,Ink);
        Stamp(chart.Sheet,x-size*.5f,y-size*.5f,size,size,Color.white);
        Vector2 Pin(Vector3 point)=>new Vector2(x,y)+Vector2.ClampMagnitude(chart.Offset(point),.391f)*size;
        // Keep the needle tip and lettering sharp at scaled HUD resolutions.
        float north=y-.453f*size;
        Glyph("diamond",x,north,full?40:31,Wine);
        Type(x-12,north-12,24,24,"N",full?18:13,Chalk,true);
        if(full){
            Text(x-180,8,360,45,"Riverhill County",30,Pulp,true,true);
            Type(x-350,651,700,30,"Green roofs   /   Cottages           Red roofs   /   Two storeys           Gold   /   Objective",17,Chalk,true);
            Type(x-260,680,520,24,"Release M to return",15,Brass,true);
            // Offset labels on the outer pairs of houses, leaving the river clear.
            for(int id=0;id<Dispatch.Homes.Length;id++){
                if((a.home>=16 && burialPlot<0)!=(id>=16))continue;
                var h=Dispatch.Homes[id];
                var pos=Pin(h);
                float nudge=Mathf.Abs(h.x)==99?Mathf.Sign(h.x)*9:Mathf.Abs(h.x)==77?-Mathf.Sign(h.x)*4:0;
                Type(pos.x-43+nudge,pos.y+(h.z>0?-32:10),86,20,Dispatch.Street[id],14,Soot,true);
            }
            Type(x-15,y+245,30,28,"S",16,Brass,true);
            Type(x-274,y-14,30,28,"W",16,Brass,true);
            Type(x+244,y-14,30,28,"E",16,Brass,true);
            var cemetery=Pin(new Vector3(0,0,84));
            if(a.home<16 || burialPlot>=0)Type(cemetery.x-53,cemetery.y-12,106,22,"North Rest",15,Sepia,true);
            var chapel=Pin(new Vector3(0,0,18));
            Type(chapel.x-41,chapel.y-31,82,20,"Chapel",14,Soot,true);
        }
        if(!riding && Distance(c.Car,goal)>3){
            var car=Pin(c.Car);
            RectFill(car.x-5,car.y-4,10,8,Soot);RectFill(car.x-3,car.y-2,6,4,Pulp);
        }
        for(int i=0;i<4;i++){
            if(i==mine || !Seat(i) || c.Riding(i))continue;
            var ally=Pin(Seat(i).transform.position);
            Glyph("diamond",ally.x,ally.y,13,Ink);Glyph("diamond",ally.x,ally.y,8,Jade);
        }
        var mark=Pin(goal);
        Glyph("diamond",mark.x,mark.y,full?26:21,Soot);
        Glyph("diamond",mark.x,mark.y,full?20:15,new Color(1,.74f,.14f));
        Glyph("diamond",mark.x,mark.y,7,redPin);
        var self=Pin(p);
        var front=new Vector2(facing.x,-facing.z).normalized;
        var side=new Vector2(-front.y,front.x);
        for(int pass=0;pass<=1;pass++){
            for(int j=-7+2*pass;j<=7-2*pass;j++){
                var tip=self+front*(11-2.15f*Mathf.Abs(j)-3*pass)+side*j;
                var inward=self+front*(-2-.57f*Mathf.Abs(j)+pass)+side*j;
                int count=Mathf.CeilToInt((tip-inward).magnitude*.5f);
                for(int k=0;k<=count;k++){
                    Vector2 v=Vector2.Lerp(tip,inward,(float)k/Mathf.Max(1,count));
                    RectFill(v.x-1.4f,v.y-1.4f,2.8f,2.8f,pass==0?Soot:Teal);
                }
            }
        }
        if(full)return;
        float below=y+size*.5f;
        if(riding){
            Cut(x-108,below-7,216,56,Ink,false);
            Type(x-108,below-5,216,27,dest+"   ·   "+Mathf.CeilToInt(Distance(p,goal))+" m",16,Pulp,true);
        }else if(Role(mine)==3 && CanCollect(c))Type(x-113,below,226,26,"R    Family letter   +$30",15,Pulp,true);
    }
    static readonly Color redPin=new(.58f,.13f,.05f);
}

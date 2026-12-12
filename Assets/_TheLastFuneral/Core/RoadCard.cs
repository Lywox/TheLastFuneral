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
        help=pilot?"C   Rear view     •     Stop in the gold ring":c.step==Duty.Back?"Q   Guard the lid when it rattles":"Wait for the driver to park";
        if(pilot && speed<.25f)help="Hold R   Align to road      •      E   Get out";
        if(pilot && backwards && !c.InBay)action=speed<.25f?"Hold R to turn around, or reverse with S":"Turn back towards "+name;
        if(pilot && c.impact>0){action="Road blocked     •     Reverse clear";tint=Poppy;}
        if(pilot && c.tow>0){
            gauge="TURN";ratio=c.tow/HearseDrive.TowSeconds;action="Keep holding R";
        }else if(c.step==Duty.Back){
            gauge="LID";ratio=c.noise*.01f;
            if(pilot && c.HardTurn)action="Space    Ease off through the turn";
            if(c.timeLeft>0){
                action=Dispatch.Trouble[a.kind]+"!     Q   Secure the lid";
                help=pilot?"Or hold Space to brake":"Catch it before it opens";tint=Poppy;
            }
        }
        if(pilot && remaining<7 && c.timeLeft<=0){
            action=c.InBay?"Space    Stop here":"Slow down for "+name;
            help=c.InBay?"Park inside the gold ring":"Approach the gold ring";
        }
        if(Event.current.type!=EventType.Repaint)return;
        // North-up map, scaled to include the driver even after a detour.
        float x=width-282,y=26,w=247,h=174;
        RectFill(x,y,w,h,Fade(Ink,.86f));Outline(x+4,y+4,w-8,h-8,Fade(Brass,.47f));
        Type(x+17,y+10,164,26,name,17,Pulp);
        Type(x+w-74,y+10,63,26,Mathf.CeilToInt(remaining)+" m",16,Chalk,true);
        float lowX=Mathf.Min(0,Mathf.Min(c.Car.x,a.House.x)),highX=Mathf.Max(0,Mathf.Max(c.Car.x,a.House.x));
        float lowZ=Mathf.Min(0,Mathf.Min(c.Car.z,a.Lane)),highZ=Mathf.Max(0,Mathf.Max(c.Car.z,a.Lane));
        float size=Mathf.Min(193/Mathf.Max(1,highX-lowX),83/Mathf.Max(1,highZ-lowZ));
        Vector2 Map(Vector3 p)=>new Vector2(x+w*.5f+(p.x-(lowX+highX)*.5f)*size,y+98-(p.z-(lowZ+highZ)*.5f)*size);
        void Line(Vector3 p,Vector3 q,Color ink){
            Vector2 b=Map(p),e=Map(q);
            RectFill(Mathf.Min(b.x,e.x)-1.5f,Mathf.Min(b.y,e.y)-1.5f,Mathf.Abs(e.x-b.x)+3,Mathf.Abs(e.y-b.y)+3,ink);
        }
        float bend=a.Bend+Mathf.Abs(a.Lane);
        Line(Vector3.zero,a.Road(a.Bend),Brass);
        Line(a.Road(a.Bend),a.Road(bend),Brass);
        Line(a.Road(bend),a.Road(a.Miles),Brass);
        var destination=Map(goal);Glyph("diamond",destination.x,destination.y,23,Chalk);
        var car=Map(c.Car);
        // Work in HUD coordinates. A screen-space pivot drifts at non-unit UI scales.
        var forward=new Vector2(c.Facing.x,-c.Facing.z);
        var across=new Vector2(-forward.y,forward.x);
        RectFill(car.x-6,car.y-6,12,12,Ink);
        RectFill(car.x-4,car.y-4,8,8,Jade);
        for(int k=0;k<=6;k++){
            Vector2 tip=car+forward*(14-k);
            for(int j=-k;j<=k;j++){
                Vector2 pixel=tip+across*j;
                RectFill(pixel.x-1,pixel.y-1,2,2,Jade);
            }
        }
        var vector=lead-c.Car;
        var angle=Mathf.DeltaAngle(c.yaw,HearseDrive.Bearing(vector));
        var cue=c.InBay?"Park here":backwards?"Turn around":off>4?"Rejoin road":Mathf.Abs(angle)<17?"Ahead":angle>0?"Right":"Left";
        Type(x+18,y+144,142,23,cue,14,Jade);
        Type(x+w-89,y+144,77,23,(c.speed<-.05f?"R   ":c.speed>.05f?"D   ":"N   ")+Mathf.RoundToInt(speed*3.6f)+" km/h",14,Chalk,true);
    }
}

using UnityEngine;
using UnityEngine.AI;

public partial class Funeral
{
    readonly GameObject[] beacons=new GameObject[3], pastGraves=new GameObject[6];
    readonly Light[] flames=new Light[3];
    readonly Vector3[] guidePoints=new Vector3[48];
    NavMeshPath guidePath;
    float guideRefresh;
    Vector3 guideGoal,guideTurn;
    void ShowField(bool working,float t){
        if(Application.isBatchMode)return;
        for(int j=0;j<6;j++){
            bool show=S.Long && S.watch*3>j;
            if(show && !pastGraves[j])pastGraves[j]=Undertaking.Make("Filled");
            if(!pastGraves[j])continue;
            pastGraves[j].SetActive(show);
            if(show)pastGraves[j].transform.SetPositionAndRotation(plots[j]+Vector3.up*.025f,Quaternion.Euler(0,180,0));
        }
        for(int i=0;i<3;i++){
            var v=S.Get(i);
            bool show=working && S.Long && S.watch>0 && (S.LastCall?v.tuned<2:S.Has(i,Shift.Sleeping));
            if(!show){if(beacons[i])beacons[i].SetActive(false);continue;}
            if(!beacons[i]){
                var root=beacons[i]=Prop(roleTools[1],null,Vector3.zero);
                root.transform.localScale=Vector3.one*1.6f;
                var light=flames[i]=root.AddComponent<Light>();
                light.range=3.6f;light.intensity=2.8f;light.shadows=LightShadows.None;
            }
            var carrier=Seat(v.courier-1);
            var point=carrier?carrier.transform.position-carrier.transform.forward*.43f+Vector3.up*.69f:
                stops[S.Site(i)]+Vector3.up*1.28f;
            flames[i].color=S.LastCall?new Color(1,.28f,.15f):S.watch==1?new Color(.13f,1,.85f):new Color(1,.58f,.13f);
            // Avoid putting the first-person camera inside a floating lantern.
            bool close=!showFull && Distance(Local.transform.position,point)<.95f;
            beacons[i].SetActive(!close);
            beacons[i].transform.SetPositionAndRotation(point+Vector3.up*(.09f*Mathf.Sin(t*2+i)),Quaternion.Euler(0,t*45,0));
        }
    }
    Vector3 TurnToward(Vector3 p,Vector3 target){
        if(!walkInstance.valid || Clear(p,target))return target;
        if(Time.time<guideRefresh && Distance(target,guideGoal)<1.5f && Distance(p,guideTurn)>1)return guideTurn;
        guideRefresh=Time.time+.3f;guideGoal=guideTurn=target;
        guidePath??=new NavMeshPath();
        // Sample walking surfaces under the actor instead of the top of nearby pews.
        p.y=Churchyard.FloorHeight(p);target.y=Churchyard.FloorHeight(target);
        if(NavMesh.SamplePosition(p,out var start,2.6f,-1) && NavMesh.SamplePosition(target,out var end,2.6f,-1) &&
           NavMesh.CalculatePath(start.position,end.position,-1,guidePath) && guidePath.status==NavMeshPathStatus.PathComplete){
            int count=guidePath.GetCornersNonAlloc(guidePoints);
            for(int j=1;j<count;j++)if(Distance(p,guidePoints[j])>.85f){guideTurn=guidePoints[j];break;}
        }
        return guideTurn;
    }
    string FieldObjective(){
        if(S.LastCall)return S.Bells==3?"Ring the chapel bell to end the curse":"Tune the three towers   /   "+S.Bells+" of 3";
        int light=S.Flame(Slot(Local));
        if(light>=0)return "Carry the flame to plot "+names[light][0];
        return S.watch==1?"Repeat the echoes with keys 1–4":"Carry flames to their matching plots";
    }
    string FieldHint(string action,int i){
        string id=names[i][0].ToString();
        var v=S.Get(i);
        return action switch{
            Recall=>v.revealUntil==0?"E    Listen to echo "+id:net.ServerTime.Time<v.revealUntil?
                "Remember the order":"1–4    Repeat the order      /      E    Listen again",
            Collect=>"E    Take flame "+id+" to its plot",Deliver=>"E    Light plot "+id+" and wake the runaway",
            Tune=>"E    Strike inside the gold band", Toll=>"E    Ring the final bell",
            _=>FieldObjective()
        };
    }
    void FieldHud(float mid,string action,int index,bool ledger){
        if(!S.Long)return;
        RectFill(26,144,246,26,Fade(Ink,.72f));
        Text(32,144,300,26,chapters[Chapter]+"     /     "+(S.LastCall?S.Bells+" of 3 towers":"Chapter "+(S.watch+1)+" of 3"),16,Brass);
        if(ledger)return;
        for(int i=0;i<3;i++){
            int station=S.Site(i);
            if(FieldAt(station)==i)Mark(stops[station]+Vector3.up*2.1f,FieldName+" "+(char)('A'+i)+"   /   "+places[station],Brass);
            if(S.Get(i).courier==Slot(Local)+1)Mark(Plot(i)+Vector3.up*1.7f,"Light "+names[i][0],Teal);
        }
        if(S.LastCall && S.Bells==3)Mark(bellPoint+Vector3.up*2,"Final bell",Brass);
        if(action!=Recall && action!=Tune)return;
        var v=S.Get(index);
        double now=net.ServerTime.Time;
        Panel(mid-228,446,456,116);
        Text(mid-224,454,448,28,places[S.Site(index)]+"    /    "+(action==Recall?"Echo "+names[index][0]:"Strike "+v.tuned+" of 2"),17,Brass,true);
        if(action==Tune){
            RectFill(mid-180,508,360,7,Rule);
            RectFill(mid-68,502,136,19,Brass);
            float tip=(float)Shift.Needle(index,now)*360-180;
            RectFill(mid+tip-4,493,8,38,Ink);
            RectFill(mid+tip-2,493,4,38,Chalk);
            return;
        }
        bool listen=v.revealUntil>now;
        for(int j=0;j<4;j++){
            float x=mid-149+j*80;
            Color col=v.notes>j?Teal:listen?Chalk:Dim;
            Outline(x,490,58,46,col);
            Text(x,490,58,46,listen || v.notes>j?Orders[v.melody][j].ToString():"?",25,col,true,true);
        }
        if(listen)RectFill(mid-149,543,298*(float)(v.revealUntil-now)/3,2,Teal);
    }
}

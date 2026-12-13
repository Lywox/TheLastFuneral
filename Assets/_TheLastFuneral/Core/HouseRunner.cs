using UnityEngine;

public partial class Funeral {
    // The manor is generated at runtime. Flood only connected ground-floor cells,
    // using the same room dividers and furniture as the player's controller.
    const int Across=25, Rows=21, Cells=Across*Rows;
    const float RunSpacing=.5f;
    readonly bool[] freeRun=new bool[Cells];
    readonly float[] footprints=new float[Cells], exposure=new float[Cells];
    readonly int[] parentRun=new int[Cells], frontier=new int[Cells], routeRun=new int[Cells];
    readonly Vector3[] seenCrew=new Vector3[4];
    readonly float[] seenUntil=new float[4];
    int legs,routeNumber;
    float replan,notice,fleeUntil;
    Vector3 huntOrigin;
    static bool OpenRun(CallSheet c,Vector3 p,float radius){
        if(c.spill==0){
            var d=p-c.offer.House;
            if(Mathf.Abs(d.x)>6.65f || Mathf.Abs(d.z)>5.7f ||
               c.offer.Study && d.x>3.68f && d.z> -4.55f)return false;
        }else{
            if(Distance(p,c.escapeOrigin)>4.95f)return false;
            var offset=p-c.Car;
            if(Mathf.Abs(Vector3.Dot(offset,c.Facing))<2.76f+radius &&
               Mathf.Abs(Vector3.Dot(offset,Vector3.Cross(Vector3.up,c.Facing)))<1.19f+radius)return false;
        }
        int count=Physics.OverlapCapsuleNonAlloc(p+Vector3.up*(.12f+radius),p+Vector3.up*1.32f,
            radius,overlaps,~0,QueryTriggerInteraction.Ignore);
        for(int j=0;j<count;j++)if(overlaps[j].GetComponentInParent<Churchyard>())return false;
        return true;
    }
    Vector3 CellPoint(int i)=>huntOrigin+new Vector3(i%Across-Across/2,0,i/Across-Rows/2)*RunSpacing;
    void StartRoam(CallSheet c){
        huntOrigin=c.spill==0?c.offer.House:c.escapeOrigin;
        legs=routeNumber=0;
        notice=fleeUntil=replan=0;
        System.Array.Clear(seenUntil,0,4);
        for(int j=0;j<Cells;j++){
            freeRun[j]=OpenRun(c,CellPoint(j),.46f);
            footprints[j]=-100;
        }
    }
    // The gallery connects the west parlour, dining area and the two entrance halls.
    static int Wing(Vector3 d)=>d.x< -2.6f?1:d.x>2.6f?2:d.z>2.5f?3:d.z< -2.5f?4:0;
    void PlanRun(CallSheet c,bool fleeing){
        int start=-1;
        float nearest=float.PositiveInfinity;
        for(int j=0;j<Cells;j++){
            parentRun[j]=-1;
            if(!freeRun[j])continue;
            var point=CellPoint(j);
            float d=(point-c.patient).sqrMagnitude;
            if(d<nearest && Clear(c.patient,point)){start=j;nearest=d;}
        }
        if(start<0)return;
        int first=0,last=1,best=start;
        frontier[0]=start;parentRun[start]=start;exposure[start]=0;
        float high=float.NegativeInfinity;
        float phase=(c.seed%317+c.serial*37+routeNumber++*137.51f)*Mathf.Deg2Rad;
        var heading=new Vector3(Mathf.Sin(phase),0,Mathf.Cos(phase));
        while(first<last){
            int i=frontier[first++];
            var spot=CellPoint(i);
            float safe=10;
            if(fleeing)for(int k=0;k<4;k++)if(seenUntil[k]>c.clock)
                safe=Mathf.Min(safe,Distance(spot,seenCrew[k]));
            float cost=i==start?0:exposure[parentRun[i]]+Mathf.Max(0,2.65f-safe)*.72f;
            exposure[i]=cost;
            var diff=spot-c.patient;
            float travel=diff.magnitude;
            float fresh=Mathf.Clamp01((c.clock-footprints[i])/9);
            float score=fresh*4+Mathf.Min(6,travel)+Vector3.Dot(diff,heading)*(fleeing?.12f:.56f)
                +(fleeing?1.85f*safe-cost:0);
            if(c.spill==0 && !fleeing && Wing(spot-huntOrigin)!=Wing(c.patient-huntOrigin))score+=2.5f;
            if(travel>1.2f && score>high){high=score;best=i;}
            int x=i%Across,z=i/Across;
            for(int dz=-1;dz<=1;dz++)for(int dx=-1;dx<=1;dx++){
                if(x+dx<0 || x+dx>=Across || z+dz<0 || z+dz>=Rows)continue;
                int n=i+dx+dz*Across;
                if(parentRun[n]>=0 || !freeRun[n] || !freeRun[i+dx] || !freeRun[i+dz*Across])continue;
                frontier[last++]=n;parentRun[n]=i;
            }
        }
        legs=0;
        for(int n=best;n!=start;n=parentRun[n])routeRun[legs++]=n;
        if(nearest>.04f)routeRun[legs++]=start;
        replan=c.clock+(fleeing?.78f:6);
    }
    void Roam(ref CallSheet c,float dt){
        bool spotted=false;
        for(int i=0;i<4;i++){
            var worker=Seat(i);
            if(!worker || c.friend==i+1)continue;
            var pos=worker.transform.position;
            if(pos.y>2.1f || !Within(pos,c.patient,c.offer.nature==0?7.8f:6.25f))continue;
            seenCrew[i]=pos;seenUntil[i]=c.clock+1.35f;
            spotted=true;
        }
        notice=Mathf.MoveTowards(notice,spotted?1:0,dt*(spotted?5:1.7f));
        if(spotted && notice>=.75f)fleeUntil=c.clock+1.28f;
        bool fleeing=c.clock<fleeUntil;
        if(fleeing!=c.fleeing || legs==0 || c.clock>=replan)PlanRun(c,fleeing);
        c.fleeing=fleeing;
        float speed=fleeing?3.33f+.17f*c.offer.risk:1.65f;
        if(c.offer.contract==0 || c.incident==8 || c.offer.nature==9)speed*=1.12f;
        if(c.offer.nature==5 && !fleeing)speed*=.65f;
        if(c.offer.nature==2 && !fleeing && c.clock%6>5)speed*=.55f;
        if(c.offer.contract==3 && fleeing && c.clock%3<.6f)speed*=1.22f;
        float budget=dt*speed;
        while(legs>0 && budget>0){
            int node=routeRun[legs-1];
            var goal=CellPoint(node);
            var next=Vector3.MoveTowards(c.patient,goal,budget);
            if(!OpenRun(c,next,.33f)){freeRun[node]=false;legs=0;break;}
            budget-=(next-c.patient).magnitude;
            c.patient=next;
            if(next!=goal)break;
            legs--;
            for(int j=0;j<Cells;j++)if((CellPoint(j)-goal).sqrMagnitude<3.25f)footprints[j]=c.clock;
        }
    }
}
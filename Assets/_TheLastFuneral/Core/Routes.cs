using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;

public partial class Funeral
{
    static readonly string[] modes={"Training","Normal","Nightmare","Chaos","Expedition","Long Night","Soul Heist","Odd Jobs"};
    static readonly int[] limits={480,360,300,360,720,1440,960,1320};
    readonly NetworkVariable<int> difficulty=new(Shift.OddMode);
    static readonly Vector3[] plots={
        new(-14,0,61),new(-7,0,61),new(0,0,61),new(7,0,61),new(14,0,61),
        new(-10.5f,0,69),new(-3.5f,0,69),new(3.5f,0,69),new(10.5f,0,69)
    };
    internal static System.Collections.Generic.IReadOnlyList<Vector3> BurialSites=>plots;
    // Shared waypoints for carrying a coffin around the chapel, past the crypt and through a gate.
    internal static Vector3[] CemeteryWalk(int index){
        var plot=plots[index];
        float side=plot.x<0?-1:1;
        var route=new List<Vector3>{
            stage, new(0,0,10.5f), new(side*10.75f,0,10.5f),
            new(side*10.75f,0,27), new(side*7,0,27), new(side*7,0,44),
            new(side*7,0,57.35f)
        };
        if(plot.z>65){
            route.Add(new Vector3(side*3.5f,0,57.35f));
            route.Add(new Vector3(side*3.5f,0,65));
        }
        var aisle=new Vector3(plot.x,0,plot.z>65?65:57.35f);
        if(route[route.Count-1]!=aisle)route.Add(aisle);
        route.Add(plot);
        return route.ToArray();
    }

    static readonly Vector3[] stops={
        new(-30,0,-22),new(-21,0,-22),new(21,0,-22),new(30,0,-22),new(0,0,-30),
        new(0,-3.25f,37),new(30,0,15),new(12,0,39),new(0,0,-40)
    };
    static readonly string[] places={"Company HQ","Morgue","Workshop","Tavern","Market well","Ossuary","Mausoleum","Forest shrine","South bridge"};
    static readonly string[] kinds={"Runner","Dancer","Heavy","Thief","Impostor","Prankster"};
    static readonly string[][] registers={
        new[]{"A · Aldo","B · Belle","C · Cyril"},new[]{"A · Ada","B · Basil","C · Cleo"},
        new[]{"A · Amos","B · Bea","C · Clive"},new[]{"A · Alma","B · Bram","C · Cosmo"}
    };
    string[] names=>registers[S.register];
    Vector3 Plot(int i)=>plots[S.round==0 || S.phase==Shift.Waiting?i:S.Get(i).plot];
    readonly NavMeshPath[] paths=new NavMeshPath[3];
    readonly Vector3[][] corners=new Vector3[3][];
    readonly int[] waypoints=new int[3];
    readonly float[] restUntil=new float[3];
    NavMeshData walkData;
    NavMeshDataInstance walkInstance;

    void BakeRoutes(){
        if(walkInstance.valid)return;
        var sources=new List<NavMeshBuildSource>();
        var world=FindFirstObjectByType<Churchyard>();
        foreach(var box in world.GetComponentsInChildren<BoxCollider>()){
            if(!box.enabled || box.isTrigger)continue;
            sources.Add(new NavMeshBuildSource{
                shape=NavMeshBuildSourceShape.Box,
                size=box.size,
                transform=box.transform.localToWorldMatrix*Matrix4x4.Translate(box.center)
            });
        }
        var settings=NavMesh.GetSettingsByIndex(0);
        settings.agentRadius=.47f; settings.agentHeight=1.85f; settings.agentClimb=.32f;
        settings.overrideVoxelSize=true; settings.voxelSize=.12f;
        walkData=NavMeshBuilder.BuildNavMeshData(settings,sources,new Bounds(Vector3.zero,new Vector3(228,20,164)),Vector3.zero,Quaternion.identity);
        if(walkData)walkInstance=NavMesh.AddNavMeshData(walkData);
        for(int i=0;i<3;i++)paths[i]=new NavMeshPath();
        int destinations=0;
        var route=new NavMeshPath();
        bool Accessible(Vector3 point){
            bool ok=NavMesh.SamplePosition(point,out var hit,2,NavMesh.AllAreas) &&
                NavMesh.CalculatePath(new Vector3(0,0,-9),hit.position,NavMesh.AllAreas,route) &&
                route.status==NavMeshPathStatus.PathComplete;
            if(!ok)Debug.LogWarning("Check route "+point);
            return ok;
        }
        foreach(var pt in stops)if(Accessible(pt))destinations++;
        foreach(var pt in plots)if(Accessible(pt))destinations++;
        if(Accessible(stage))destinations++;
        Debug.Log("PARISH ROUTES "+destinations+"/19");
    }
    void FreeRoutes(){
        if(walkInstance.valid)walkInstance.Remove();
        if(walkData)Destroy(walkData);
    }
    void Assign(ref Shift s){
        BakeRoutes();
        int mode=difficulty.Value;
        s.duration=s.remaining=limits[mode];
        s.level=mode;
        s.register=Random.Range(0,registers.Length);
        s.errand=Random.Range(0,stops.Length);
        if(s.Heist){
            s.siteOffset=Random.Range(0,9);
            s.stride=new[]{2,4,5,7}[Random.Range(0,4)];
            if(s.Vault(3)==8)s.siteOffset=(s.siteOffset+1)%9;
            s.errand=s.Vault(4);
            ResetHunt();
        }
        if(s.Long){
            s.firstRegister=s.register;
            s.siteOffset=Random.Range(0,9);
            s.stride=new[]{2,4,5,7}[Random.Range(0,4)];
            PrepareWatch(ref s);return;
        }
        s.nextEvent=mode==0?85:mode==3?18:41;
        int wishOffset=mode==0?0:Random.Range(0,3);
        int[] pool={0,1,2,3,4,5,6,7,8};
        for(int i=0;i<3;i++){
            var v=s.Get(i);
            int next=mode==0?i:Random.Range(i,mode==1?5:pool.Length);
            (pool[i],pool[next])=(pool[next],pool[i]);
            v.wish=(i+wishOffset)%3;
            v.plot=pool[i];
            v.kind=i==1?1:mode<2?0:i==0?Random.Range(0,2)*2:Random.Range(3,6);
            if(mode==4 && i==0)v.kind=2;
            if(s.Heist)v.kind=i==1?1:i==0?0:3;
            s.Set(i,v);
            var start=new Vector3((i-1)*5,0,i==1?2:-1);
            if(!s.Heist && mode>=2 && i!=1)start=mode==4?stops[i==0?0:5]:new Vector3((i-1)*18,0,0);
            MoveBone(i,start);
            restUntil[i]=steer[i]=0; lastLead[i]=lastHelp[i]=Vector3.zero;
            corners[i]=null; waypoints[i]=0;
        }
    }
    void MoveBone(int i,Vector3 p){
        p.y=Churchyard.FloorHeight(p);
        if(NavMesh.SamplePosition(p,out var hit,3.5f,NavMesh.AllAreas))p=hit.position;
        else p=new Vector3((i-1)*5,0,0);
        Position(i).Value=p;
        steer[i]=restUntil[i]=0; corners[i]=null;
    }
    void Roam(int i,float dt){
        if(!walkInstance.valid)return;
        var p=Bones(i);
        int type=S.Get(i).kind;
        float now=Time.time;
        if(now>=steer[i]){
            float near=7;
            Vector3 threat=p;
            for(int j=0;j<4;j++){
                var actor=Seat(j);
                if(!actor || Act(j)==3)continue;
                var t=actor.transform.position;
                float d=Distance(t,p);
                if(d<near && Clear(p,t)){near=d;threat=t;}
            }
            bool heard=Interloper()==i;
            bool flee=!heard && near<7 && type!=4;
            if(heard && Distance(p,Wick)<.7f){corners[i]=null;steer[i]=now+.25f;return;}
            if(flee)restUntil[i]=0;
            steer[i]=now+(flee?.48f:1.6f);
            if(!flee && now<restUntil[i])return;
            Vector3 away=p-threat; away.y=0;
            float best=-10000;
            bool found=false;
            for(int k=0;k<6;k++){
                var direction=Quaternion.Euler(0,Random.Range(0,360),0)*Vector3.forward;
                var target=p+direction*Random.Range(3f,9f);
                if(heard)target=Wick;
                else if(!flee && (type==1 || type==4 || type==5)){
                    target=stage+Vector3.right*(type==4?1.6f:0);
                    if(Distance(p,target)<1.1f){restUntil[i]=now+2;break;}
                }else if(type==3 && S.stolen==0 && !flee)target=new Vector3(4,0,-14);
                if(!heard && (S.level==0 || S.Heist || (S.Long && S.watch==0))){
                    target.x=Mathf.Clamp(target.x,-7.5f,7.5f);
                    target.z=Mathf.Clamp(target.z,-8,10);
                    if(type==1 && !flee)target=stage;
                }else if(S.level==1 && type==0){
                    target.x=Mathf.Clamp(target.x,-16,16);
                    target.z=Mathf.Clamp(target.z,-12,11);
                }
                target.y=Churchyard.FloorHeight(target);
                if(!NavMesh.SamplePosition(target,out var hit,2,NavMesh.AllAreas))continue;
                var vec=hit.position-p;
                if(vec.sqrMagnitude<.4f)continue;
                float score=flee?Vector3.Dot(vec.normalized,away.normalized)*6+(Clear(hit.position,threat)?0:2):1;
                for(int n=0;n<3;n++)if(i!=n && S.Has(n,Shift.Loose) && Distance(hit.position,Bones(n))<2.5f)score-=2;
                if(score<=best || !NavMesh.CalculatePath(p,hit.position,NavMesh.AllAreas,paths[i]) || paths[i].status!=NavMeshPathStatus.PathComplete)continue;
                int length=paths[i].GetCornersNonAlloc(routeBuffer);
                if(length<2)continue;
                best=score; found=true;
                corners[i]??=new Vector3[48];
                System.Array.Copy(routeBuffer,corners[i],length);
                pathLength[i]=length; waypoints[i]=1;
                if(!flee)break;
            }
            travel[i]=Vector3.forward*(heard?procession.lureSpeed:type==2?1.2f:type==4?1.35f:flee?(S.level==0?1.8f:S.level==2?3.4f:2.7f):1.32f);
            if(!found)steer[i]=now+.26f;
        }
        if(now<restUntil[i] || corners[i]==null || waypoints[i]>=pathLength[i])return;
        var dest=corners[i][waypoints[i]];
        var point=Vector3.MoveTowards(p,dest,dt*travel[i].z);
        if((point-dest).sqrMagnitude<.002f){
            if(++waypoints[i]>=pathLength[i])restUntil[i]=now+.45f;
        }
        Position(i).Value=point;
    }
    readonly int[] pathLength=new int[3];
    readonly Vector3[] routeBuffer=new Vector3[48];
    bool Witness(Vector3 point){
        if(point.z<12 || point.z>20.5f || Mathf.Abs(point.x)>6)return false;
        for(int j=0;j<guestHome.Length;j++){
            var from=guestHome[j];
            if(Distance(from,point)<7 && Clear(from,point))return true;
        }
        return false;
    }
}

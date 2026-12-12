using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;
using UnityEngine.InputSystem;

// The route and target belong to the host. Only the smaller pose variable moves every step.
public partial class Funeral
{
    [System.Serializable] public class CollectorSettings {
        [Range(2,9)] public float chaseSpeed=5.7f;
        [Range(2,11)] public float escapeSpeed=7.4f;
        [Range(.8f,3)] public float reach=1.94f;
        [Range(.25f,2)] public float warning=.78f;
        [Range(5,14)] public float throwRange=10;
    }
    public CollectorSettings collector=new();
    readonly NetworkVariable<Vector3> keeper=new();
    NavMeshPath huntPath;
    readonly Vector3[] huntCorners=new Vector3[64];
    float decideAt,lastStep,grabAt;
    int nextCorner,cornerCount,lockedOn,patrol;
    Vector3 goal,lastSeen;
    const int Pick=1,Settle=2,HandOver=3,PutDown=4,RescueCrew=5,Lure=6,Dash=7,Cash=8,ExitTown=9,Snag=10;
    static bool ChaseAct(int n)=>n==Shift.Theft || n==Shift.EscapeRun;
    static readonly string[] acts={"The roundup","The theft","The burial","The escape"};
    static readonly string[] tasks={"Get the runaways into A, B and C","Steal each light for its coffin","Carry the coffins to their graves","Take the heart to South bridge"};
    void AnnounceHeist(int n){
        NightAudio.Play("bell");stageFlash=Time.time+2.7f;
        Say(tasks[n]);
    }
    void ResetHunt(){
        keeper.Value=new Vector3(0,0,9);goal=lastSeen=keeper.Value;
        decideAt=grabAt=0;lastStep=Time.time;
        nextCorner=cornerCount=lockedOn=patrol=0;
        huntPath??=new NavMeshPath();
    }
    static bool Ground(Vector3 p,out NavMeshHit spot){
        p.y=Churchyard.FloorHeight(p);
        return NavMesh.SamplePosition(p,out spot,2.4f,NavMesh.AllAreas);
    }
    static Vector3 DropPoint(Vector3 p,Vector3 fallback){
        return Ground(p,out var spot) && Clear(p,spot.position)?spot.position:fallback;
    }
    Vector3 HomeLight(int i)=>S.ActIndex==Shift.EscapeRun?stage:stops[S.Vault(i)];
    Vector3 LightPoint(int i)=>S.Get(i).onGround!=0?S.Get(i).landed:HomeLight(i);
    void Hunt(ref Shift s){
        float now=Time.time;
        float dt=Mathf.Clamp(now-lastStep,0,.13f);lastStep=now;
        Vector3 p=keeper.Value;
        if(s.Job!=0 || !ChaseAct(s.ActIndex)){
            s.tell=s.pursuit=lockedOn=0;
            // At the funeral he withdraws to the chapel entrance to guard the heart.
            if(s.ActIndex==Shift.Procession){keeper.Value=new Vector3(0,0,10);decideAt=0;cornerCount=0;}
            return;
        }
        for(int i=0;i<3;i++)if(s.Get(i).courier>0 && !Seat(s.Get(i).courier-1))s.LoseLight(i,HomeLight(i));
        if(s.dazed>0){s.tell=s.pursuit=lockedOn=0;return;}
        int target=0;
        float closest=float.PositiveInfinity;
        Vector3 where=default;
        if(s.feint==0){
            for(int i=0;i<3;i++){
                var carrier=Seat(s.Get(i).courier-1);if(!carrier)continue;
                Vector3 at=carrier.transform.position;
                float d=Distance(p,at);
                if(!Clear(p,at))continue;
                if(d-(lockedOn==Slot(carrier)+1?2:0)>=closest)continue;
                closest=d;where=at;target=Slot(carrier)+1;
            }
        }
        if(target!=lockedOn){decideAt=0;s.tell=0;lockedOn=target;}
        s.pursuit=target;
        if(target>0){lastSeen=where;s.mark=4;}
        if(target!=0 && closest<collector.reach && Mathf.Abs(p.y+1-where.y)<1.8f){
            if(s.tell==0){
                s.tell=target;grabAt=now+collector.warning;
                HeistSoundRpc(Snag,target-1,-1,p);
            }else if(now>=grabAt){
                int index=s.Flame(target-1);
                if(index>=0 && s.Snatch(target-1,DropPoint(where,HomeLight(index)))){
                    HeistSoundRpc(Snag,target-1,index,where);
                    lockedOn=0;decideAt=0;
                }
            }
            return;
        }
        s.tell=0;
        if(now>=decideAt){
            decideAt=now+.24f;
            if(s.feint>0)goal=s.decoy;
            else if(target>0 || s.mark>0)goal=lastSeen;
            else {
                // Intercept a route at a fixed landmark. Do not track hidden players through walls.
                Vector3 point=patrol%2==0?new Vector3(0,0,-4):s.ActIndex==Shift.EscapeRun?stage:stops[s.Vault((patrol/2)%3)];
                if(Distance(p,point)<1.3f)patrol++;
                goal=point;
            }
            nextCorner=1;cornerCount=0;
            if(Ground(p,out var source) && Ground(goal,out var dest) &&
                NavMesh.CalculatePath(source.position,dest.position,NavMesh.AllAreas,huntPath) && huntPath.status==NavMeshPathStatus.PathComplete)
                cornerCount=huntPath.GetCornersNonAlloc(huntCorners);
        }
        if(nextCorner>=cornerCount)return;
        var corner=huntCorners[nextCorner];
        float pace=s.feint>0?7.7f:target==0?3.45f:s.ActIndex==Shift.EscapeRun?collector.escapeSpeed+s.stolenSeal*1.5f:collector.chaseSpeed;
        var next=Vector3.MoveTowards(p,corner,dt*pace);
        if((next-corner).sqrMagnitude<.008f)nextCorner++;
        keeper.Value=next;
    }
    int RelayTarget(NetworkObject actor){
        Vector3 start=actor.transform.position;
        int target=-1;float best=.80f;
        for(int j=0;j<4;j++){
            var mate=Seat(j);
            if(!mate || actor==mate || S.Flame(j)>=0 || !S.CanRun(j) || S.Carry(j)>=0 || Held(mate.OwnerClientId)>=0 || Act(j)!=0)continue;
            Vector3 delta=mate.transform.position-start;delta.y=0;
            if(delta.magnitude>collector.throwRange || delta.magnitude<.45f)continue;
            float dot=Vector3.Dot(actor.transform.forward,delta.normalized);
            if(dot<best || !Clear(start,mate.transform.position) || !PassLane(start+Vector3.up*.24f,mate.transform.position))continue;
            best=dot;target=j;
        }
        return target;
    }
    (int op,int arg) StreetTarget(NetworkObject actor){
        int seat=Slot(actor);
        if(!S.CanRun(seat) || Held(actor.OwnerClientId)>=0 || S.Carry(seat)>=0)return (0,0);
        var p=actor.transform.position;
        bool Near(Vector3 q,float r=2.85f)=>Distance(p,q)<r && Clear(p,q);
        int hand=S.Flame(seat);
        if(hand>=0){
            if(S.ActIndex==Shift.Theft && Near(boxes[hand].transform.position,3.2f))return (Settle,hand);
            if(S.ActIndex==Shift.EscapeRun){
                if(Near(stops[8],3.4f))return (ExitTown,0);
                if(S.stolenSeal==0 && Near(stops[S.Vault(3)]))return (Cash,0);
            }
        }
        for(int j=0;j<4;j++)
            if(S.Stats(j).snared>0 && Seat(j) && Near(Seat(j).transform.position))return (RescueCrew,j);
        if(hand<0)for(int i=0;i<3;i++)if(S.Relic(i) && S.Get(i).courier==0 && Near(LightPoint(i)))return (Pick,i);
        return (0,0);
    }
    bool HeistKeys(Keyboard k){
        int seat=Slot(Local),hand=S.Flame(seat);
        if(!S.CanRun(seat))return true;
        void Send(int op,int arg)=>StreetRpc(op,arg,S.round,S.ActIndex,op==HandOver || op==PutDown?S.Get(hand).transfer:op==Pick || op==Settle?S.Get(arg).transfer:0);
        if(k[Interact].wasPressedThisFrame){
            var target=StreetTarget(Local);
            if(target.op!=0){Send(target.op,target.arg);return true;}
        }
        if(hand>=0 && k[CarryKey].wasPressedThisFrame){Send(PutDown,hand);return true;}
        if(hand>=0 && (k.hKey.wasPressedThisFrame || Mouse.current?.rightButton.wasPressedThisFrame==true)){
            int to=RelayTarget(Local);
            if(to>=0)Send(HandOver,to);else Say("Face a free teammate within "+collector.throwRange+" m.");
            return true;
        }
        if(S.ActIndex>0 && k.qKey.wasPressedThisFrame){Send(Dash,0);return true;}
        if(ChaseAct(S.ActIndex) && k.rKey.wasPressedThisFrame){Send(Lure,0);return true;}
        return false;
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void StreetRpc(int op,int arg,int round,int chapter,int stamp,RpcParams rpc=default){
        if(!S.Heist || S.Job!=0 || S.phase!=Shift.Active || Intro || S.round!=round || chapter!=S.ActIndex ||
           !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client) || !client.PlayerObject)return;
        var actor=client.PlayerObject;
        int seat=Slot(actor);
        if(!S.CanRun(seat) || Act(seat)!=0)return;
        var s=S;var p=actor.transform.position;
        int light=s.Flame(seat);
        if(op==Lure || op==Dash){
            if(op==Lure && !ChaseAct(chapter) || !s.Trick(seat,p,op==Dash))return;
            if(op==Lure){decideAt=0;lockedOn=0;}
        }else{
            if(Time.time<nextAction[seat])return;
            if(op==HandOver || op==PutDown){
                if(light<0 || s.Get(light).transfer!=stamp)return;
                if(op==HandOver){
                    if(arg<0 || arg!=RelayTarget(actor) || !s.ThrowLight(light,seat,arg))return;
                    nextAction[arg]=Time.time+.42f;
                }else{
                    if(arg!=light)return;
                    s.LoseLight(light,DropPoint(p,HomeLight(light)));
                }
            }else{
                if((op,arg)!=StreetTarget(actor))return;
                if((op==Pick || op==Settle) && s.Get(arg).transfer!=stamp)return;
                switch(op){
                    case Pick:if(!s.LiftLight(arg,seat))return;break;
                    case Settle:if(!s.Relight(arg,seat))return;break;
                    case RescueCrew:if(!s.Untie(seat,arg))return;break;
                    case Cash:case ExitTown:if(!s.Depart(seat,op==Cash))return;break;
                    default:return;
                }
            }
            nextAction[seat]=Time.time+.21f;
        }
        state.Value=s;
        HeistSoundRpc(op,seat,arg,p,light);
        if(s.phase==Shift.Won)CueRpc("win",0);
    }
}

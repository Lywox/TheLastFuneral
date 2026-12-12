using Unity.Netcode;
using UnityEngine;

public partial class Funeral
{
    public static readonly int[][] Orders=GenerateOrders();
    static int[][] GenerateOrders(){
        var list=new System.Collections.Generic.List<int[]>();
        for(int a=1;a<=4;a++)for(int b=1;b<=4;b++)for(int d=1;d<=4;d++){
            if(a==b || b==d || a==d)continue;
            list.Add(new[]{a,b,d,10-a-b-d});
        }
        return list.ToArray();
    }
    readonly NetworkVariable<Vector3> runnerA=new(), belle=new(), runnerC=new();
    readonly Vector3[] travel=new Vector3[3], lastLead=new Vector3[3], lastHelp=new Vector3[3], lastFacing=new Vector3[3];
    readonly float[] steer=new float[3];
    int order, bookOrder=-1, pingSeat;
    float digAt, pingUntil, simulationAt;
    Vector3 ping;
    NetworkVariable<Vector3> Position(int i)=>i==0?runnerA:i==1?belle:runnerC;
    Vector3 Bones(int i)=>Position(i).Value;
    NetworkObject Seat(int seat){
        if(seat<0 || !net || !net.IsListening) return null;
        foreach(var o in net.SpawnManager.SpawnedObjectsList)
            if(o.IsPlayerObject && Slot(o)==seat) return o;
        return null;
    }
    static readonly RaycastHit[] hits=new RaycastHit[48];
    static readonly Collider[] overlaps=new Collider[32];
    static bool Clear(Vector3 p,Vector3 q) {
        p.y=Churchyard.FloorHeight(p)+1.35f;
        q.y=Churchyard.FloorHeight(q)+1.35f;
        if(Mathf.Abs(p.y-q.y)>2.2f)return false;
        int n=Physics.RaycastNonAlloc(p,q-p,hits,Vector3.Distance(p,q),~0,QueryTriggerInteraction.Ignore);
        for(int j=0;j<n;j++) if(hits[j].collider.GetComponentInParent<Churchyard>())return false;
        return true;
    }
    bool Aimed(NetworkObject actor,int i){
        var delta=Bones(i)-actor.transform.position; delta.y=0;
        return delta.magnitude<1.35f || Vector3.Dot(delta.normalized,actor.transform.forward)>.56f;
    }
    void StartNight(ref Shift s){
        Assign(ref s);if(!s.Long)DealRoute(ref s);
        s.reader=Reader();
    }
    int Reader(){
        int fallback=0;
        for(int i=0;i<4;i++) if(Seat(i)){
            if(Role(i)==0) return i+1;
            if(fallback==0)fallback=i+1;
        }
        return fallback;
    }
    void SendBook(int reader){
        var player=Seat(reader-1);
        if(player) BookRpc(order,RpcTarget.Single(player.OwnerClientId,RpcTargetUse.Temp));
    }
    [Rpc(SendTo.SpecifiedInParams,InvokePermission=RpcInvokePermission.Server)]
    void BookRpc(int value,RpcParams target=default){ bookOrder=value; }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void PingRpc(Vector3 point,int seat){ping=point;pingSeat=seat;pingUntil=Time.time+5; NightAudio.Play("click");}

    void Simulate(){
        if(Time.time<simulationAt) return;
        float dt=Mathf.Clamp(Time.time-simulationAt,.04f,.12f);
        simulationAt=Time.time+.05f;
        var s=S;
        if(s.Odd)OddStep(ref s);
        if(s.Heist)Hunt(ref s);
        if(s.rush>0){
            var lead=Seat(s.caller-1);
            if(!lead || !Lead(s.pact-1,lead)){
                var at=boxes[s.pact-1].transform.position;
                if(!lead)s.Dismiss();
                else {s.Trouble(procession.rescueSeconds);pactTickAt=Time.timeAsDouble+1;PactSoundRpc(0,s.caller-1,s.pact-1,at);}
            }
        }
        int reader=Reader();
        if(reader!=s.reader){s.reader=reader; if(s.platform!=0) SendBook(reader);}
        for(int i=0;i<3;i++){
            var v=s.Get(i);
            if(v.courier!=0 && !Seat(v.courier-1)){s.ReturnLight(i);continue;}
            if(s.Has(i,Shift.Sleeping))continue;
            if(s.Has(i,Shift.Loose)){
                bool shouting=Shout(ref s,i,ref v);
                if(v.carrier!=0){
                    var owner=Seat(v.carrier-1);
                    if(!owner){s.Escape(i); MoveBone(i,Bones(i)); v=s.Get(i);}
                    else Position(i).Value=owner.transform.position+owner.transform.forward*.96f-Vector3.up*.65f;
                } else if(!shouting && v.stun==0 && (i!=1 || s.dance==0)) Roam(i,dt);
            }
            var box=boxes[i];
            var helper=Seat(v.helper-1);
            if(!helper || box.HeldBy.Value==Empty) v.helper=0;
            if(box.HeldBy.Value!=Empty && net.ConnectedClients.TryGetValue(box.HeldBy.Value,out var leader) && leader.PlayerObject){
                var tr=leader.PlayerObject.transform;
                bool strain=Vector3.Angle(lastFacing[i],tr.forward)>32;
                if(v.helper>0){
                    var other=helper.transform.position;
                    float length=Distance(tr.position,other);
                    strain|=length>3.65f || Vector3.Dot(tr.position-lastLead[i],other-lastHelp[i])<-.008f;
                    if(length>5 || !Clear(tr.position,other)) v.helper=0;
                    lastHelp[i]=other;
                }
                if(v.warning>0 && v.helper==0 && Distance(lastLead[i],tr.position)<.05f)
                    v.stability=Mathf.Min(100,v.stability+1);
                lastLead[i]=tr.position; lastFacing[i]=tr.forward;
                if(s.convoy>0 && s.Has(i,Shift.Sealed))v.stability=100;
                else if(strain) v.stability=Mathf.Max(0,v.stability-7);
                else if(v.stability<100) v.stability++;
            }
            s.Set(i,v);
        }
        state.Value=s;
        if(s.phase==Shift.Exposed)CueRpc("lose",0);
    }
    // Carry only poses that fit the loaded scenery. Keep the last good anchor
    // when the forward sweep is blocked and let go if the carrier walks away.
    public void CarryPose(PickupItem box,Transform lead) {
        int i=System.Array.IndexOf(boxes,box);
        if(i<0)return;
        var other=Seat(S.Get(i).helper-1);
        var anchor=lead.position-Vector3.up*.23f;
        var forward=lead.forward;
        float reach=1.85f;
        if(other){
            var axis=other.transform.position-lead.position; axis.y=0;
            if(axis.sqrMagnitude>.1f){forward=axis.normalized; reach=axis.magnitude*.5f;}
            anchor.y=(lead.position.y+other.transform.position.y)*.5f-.23f;
        }
        // Use the smoothed axis for both overlap checks and presentation.
        // The pose that reaches the network has passed the same clearance test.
        var rotation=Quaternion.RotateTowards(box.transform.rotation,Quaternion.LookRotation(forward),Time.deltaTime*550);
        forward=rotation*Vector3.forward;
        for(int j=0;j<4;j++){
            var target=anchor+forward*(reach-.29f*j);
            var before=box.transform.position;
            if(Distance(before,target)<2.5f)
                target=Vector3.Lerp(before,target,1-Mathf.Exp(-27*Time.deltaTime));
            if(!Clear(lead.position,target))continue;
            int n=Physics.OverlapBoxNonAlloc(target,new Vector3(.47f,.31f,1.01f),overlaps,rotation,~0,QueryTriggerInteraction.Ignore);
            bool blocked=false;
            for(int k=0;k<n;k++)if(overlaps[k].GetComponentInParent<Churchyard>() || (overlaps[k].GetComponent<PickupItem>() && overlaps[k].gameObject!=box.gameObject)){blocked=true;break;}
            if(blocked)continue;
            box.transform.SetPositionAndRotation(target,rotation);
            return;
        }
        if(Distance(lead.position,box.transform.position)>3.4f || !Clear(lead.position,box.transform.position)){
            box.Release(); CueRpc("drop",i);
        }
    }
    void NightTick(ref Shift s){
        for(int seat=0;seat<4;seat++){
            var player=Seat(seat);
            if(!player)continue;
            int held=Held(player.OwnerClientId);
            if(held>=0)s.Credit(seat,s.Get(held).helper>0?"pair":"carry");
        }
        for(int i=0;i<3;i++){
            if(s.Has(i,Shift.Buried|Shift.Sleeping))continue;
            var v=s.Get(i);
            if(v.fill>0)continue;
            if(s.Has(i,Shift.Loose)){
                if(v.kind==3 && v.carrier==0 && v.stun==0 && s.stolen==0 && s.bottles>0 && Distance(Bones(i),new Vector3(4,0,-14))<2.4f){
                    s.stolen=1;s.bottles--;CueRpc("thief",i);
                }
                if(v.kind==5 && v.carrier==0 && v.stun==0 && s.platform>0 && s.step>0 && Distance(Bones(i),stage)<3 && s.storm==0){
                    s.eventKind=1;s.storm=5;CueRpc("wind",i);
                }
                if(Witness(Bones(i)) && s.distraction==0 && v.seen==0 && v.carrier==0){
                    s.Alert(i==1 && s.dance>0?20:10); v.seen=s.level==2?10:16; CueRpc("witness",i);
                }
            } else if(s.platform!=i+1){
                bool unsealed=!s.Has(i,Shift.Sealed);
                if(!unsealed && (s.Heist || s.convoy>0 || s.pact==i+1)){v.stability=100;v.warning=0;}
                else if(v.warning>0) {
                    if(!unsealed && v.stability>50) v.warning=0;
                    else if(--v.warning==0){
                        if(Witness(boxes[i].transform.position) && s.distraction==0)s.Alert(15);
                        s.Escape(i);MoveBone(i,boxes[i].transform.position);CueRpc("escape",i);continue;
                    }
                } else if(unsealed || v.stability<25){
                    v.stability=20;v.warning=5; CueRpc("warning",i);
                }
            }
            s.Set(i,v);
        }
        if(s.Heist){
            if(s.phase==Shift.Exposed)CueRpc("lose",0);
            return;
        }
        if(s.LastCall)return;
        if(--s.nextEvent<=0 && s.storm==0){
            s.nextEvent=Random.Range(36,58)*(s.level==0?2:1);
            if(s.level==3)s.nextEvent/=2;
            s.eventKind=s.platform>0?1:Random.Range(2,6);
            s.storm=5;
            CueRpc(new[]{"","wind","waltz","mist","rattle","rain"}[s.eventKind],0);
        }
        if(s.storm==1){
            if(s.eventKind==1 && s.platform>0 && s.step>0){if(s.sanctuary>0){s.sanctuary=0;CueRpc("guard",s.platform-1);}
                else{s.called=0;s.step--;CandleMask(ref s);CueRpc("blackout",s.platform-1);}}
            if(s.eventKind==2){s.dance=12;CueRpc("dance",1);}
            if(s.eventKind==3 || s.eventKind==5){s.storm=13;s.eventKind+=10;}
            if(s.eventKind==4 && s.convoy==0){
                for(int j=0;j<3;j++){
                    if(s.Has(j,Shift.Loose|Shift.Blessed|Shift.Buried|Shift.Sleeping) || s.platform==j+1 || s.pact==j+1 || !s.Has(j,Shift.Sealed))continue;
                    var v=s.Get(j);v.stability=24;v.warning=6;s.Set(j,v);CueRpc("warning",j);break;
                }
            }
        }
        if(s.phase==Shift.Exposed)CueRpc("lose",0);
    }
}

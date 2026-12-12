using Unity.Netcode;
using UnityEngine;

public partial class Funeral
{
    static readonly int[][] Orders={new[]{1,2,3,4},new[]{3,1,2,4},new[]{2,3,1,4}};
    readonly NetworkVariable<Vector3> runnerA=new(), belle=new(), runnerC=new();
    readonly Vector3[] travel=new Vector3[3], lastLead=new Vector3[3], lastHelp=new Vector3[3], lastFacing=new Vector3[3];
    readonly float[] steer=new float[3];
    int order, bookOrder=-1, pingSeat;
    float digAt, pingUntil, simulationAt;
    Vector3 ping;
    NetworkVariable<Vector3> Position(int i)=>i==0?runnerA:i==1?belle:runnerC;
    Vector3 Bones(int i)=>Position(i).Value;
    void MoveBone(int i,Vector3 p) {
        p.y=0; p.x=Mathf.Clamp(p.x,-8,8); p.z=Mathf.Clamp(p.z,-11,18);
        if(p.z>12) p.x=Mathf.Clamp(p.x,-1,1);
        Position(i).Value=p;
    }
    NetworkObject Seat(int seat){
        if(seat<0 || !net || !net.IsListening) return null;
        foreach(var o in net.SpawnManager.SpawnedObjectsList)
            if(o.IsPlayerObject && Slot(o)==seat) return o;
        return null;
    }
    static bool Clear(Vector3 p,Vector3 q) {
        // Only the masonry interrupts the low interaction ray.
        p.y=q.y=1.28f;
        foreach(var hit in Physics.RaycastAll(p,q-p,Vector3.Distance(p,q)))
            if(hit.collider.GetComponentInParent<Churchyard>()) return false;
        return true;
    }
    bool Aimed(NetworkObject actor,int i){
        var delta=Bones(i)-actor.transform.position; delta.y=0;
        return delta.magnitude<1.35f || Vector3.Dot(delta.normalized,actor.transform.forward)>.56f;
    }
    static bool Witness(Vector3 p)=>p.z>14.3f && Mathf.Abs(p.x)<6;
    void StartNight(ref Shift s){
        for(int i=0;i<3;i++){
            MoveBone(i,new Vector3((i-1)*5,0,i==1?2:-1));
            steer[i]=0; lastLead[i]=lastHelp[i]=Vector3.zero;
        }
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
        int reader=Reader();
        if(reader!=s.reader){s.reader=reader; if(s.platform!=0) SendBook(reader);}
        for(int i=0;i<3;i++){
            var v=s.Get(i);
            if(s.Has(i,Shift.Loose)){
                if(v.carrier!=0){
                    var owner=Seat(v.carrier-1);
                    if(!owner){s.Escape(i); v=s.Get(i);}
                    else Position(i).Value=owner.transform.position+owner.transform.forward*.96f-Vector3.up*.65f;
                } else if(v.stun==0 && (i!=1 || s.dance==0)) Roam(i,dt);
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
                if(strain) v.stability=Mathf.Max(0,v.stability-7);
                else if(v.stability<100) v.stability++;
            }
            s.Set(i,v);
        }
        state.Value=s;
    }
    public bool PairPose(PickupItem box,Transform lead) {
        int i=System.Array.IndexOf(boxes,box);
        if(i<0) return false;
        var other=Seat(S.Get(i).helper-1);
        if(!other) return false;
        Vector3 axis=other.transform.position-lead.position; axis.y=0;
        if(axis.sqrMagnitude<.1f)return false;
        box.transform.SetPositionAndRotation((lead.position+other.transform.position)*.5f-Vector3.up*.23f,Quaternion.LookRotation(axis));
        return true;
    }
    void Roam(int i,float dt){
        var p=Bones(i);
        if(Time.time>=steer[i]){
            steer[i]=Time.time+Random.Range(.38f,.85f);
            Vector3 dir=Quaternion.Euler(0,Random.Range(0,360),0)*Vector3.forward;
            float near=6;
            for(int j=0;j<4;j++){
                var actor=Seat(j); if(!actor)continue;
                var delta=p-actor.transform.position; delta.y=0;
                if(delta.magnitude>=near)continue;
                near=delta.magnitude; dir=Quaternion.Euler(0,Random.Range(-32,32),0)*delta.normalized;
            }
            if(i==1 && near>5) dir=(stage-p).normalized;
            if(p.z>10 && Mathf.Abs(p.x)>1) dir.x=-Mathf.Sign(p.x);
            if(Mathf.Abs(p.x)>7.5f) dir.x=-Mathf.Sign(p.x)*.48f;
            if(p.z< -9) dir.z=.52f;
            if(p.z>16.8f) dir.z=-.55f;
            travel[i]=dir.normalized*(i==1?1.18f:near<6?2.3f:1.15f);
        }
        var next=p+travel[i]*dt;
        if(next.z>12 && Mathf.Abs(next.x)>1.15f) next.z=Mathf.Min(12,next.z);
        if(Clear(p,next)) MoveBone(i,next); else steer[i]=0;
    }
    void NightTick(ref Shift s){
        for(int i=0;i<3;i++){
            if(s.Has(i,Shift.Buried))continue;
            var v=s.Get(i);
            if(s.Has(i,Shift.Loose)){
                if(Witness(Bones(i)) && s.distraction==0 && v.seen==0 && v.carrier==0){
                    s.Alert(i==1 && s.dance>0?20:10); v.seen=16;
                }
            } else if(s.platform!=i+1){
                bool unsealed=!s.Has(i,Shift.Sealed);
                if(v.warning>0) {
                    if(!unsealed && v.stability>50) v.warning=0;
                    else if(--v.warning==0){
                        if(Witness(boxes[i].transform.position) && s.distraction==0)s.Alert(15);
                        s.Escape(i);MoveBone(i,boxes[i].transform.position);CueRpc("escape",i);continue;
                    }
                } else if(unsealed || v.stability<25 || (!s.Has(i,Shift.Blessed) && s.remaining%53==12+i)){
                    v.stability=20;v.warning=5; CueRpc("warning",i);
                }
            }
            s.Set(i,v);
        }
        if(s.platform>0 && s.step>0 && s.remaining%71==4) CueRpc("wind",s.platform-1);
        if(s.platform>0 && s.step>0 && s.remaining%71==1) {s.lit=s.step=0; CueRpc("blackout",s.platform-1);}
        if(s.phase==Shift.Exposed)CueRpc("lose",0);
    }
}

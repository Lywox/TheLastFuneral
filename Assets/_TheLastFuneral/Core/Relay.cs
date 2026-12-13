using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    static readonly string[] talent={"Sanctuary","Steady hands","Break ground","Snare"};
    static readonly string[] talentHint={
        "Shield the rite and distract witnesses","Protect sealed coffins and speed up carriers",
        "Prepare a visible plot within 8 m","Reveal runaways and stop those within 12 m"
    };
    const int NoReceiver=-1,CoffinReceiver=4;
    const float Flight=.56f;
    readonly double[] flightEnd=new double[3];
    readonly Vector3[] flightStart=new Vector3[3];
    readonly int[] flightSeat=new int[3];
    readonly float[] pulseEnd=new float[4];
    readonly Vector3[] pulseAt=new Vector3[4];

    // A shallow, swept arc keeps the skeleton out of doorframes and low ceilings.
    static Vector3 Arc(Vector3 a,Vector3 b,float u){
        return Vector3.Lerp(a,b,u)+Vector3.up*(3.0f*u*(1-u));
    }
    static bool PassLane(Vector3 from,Vector3 end){
        Vector3 old=from;
        for(int j=1;j<=6;j++){
            Vector3 next=Arc(from,end,j/6f);
            Vector3 step=next-old;
            int n=Physics.SphereCastNonAlloc(old,.19f,step.normalized,hits,step.magnitude,~0,QueryTriggerInteraction.Ignore);
            for(int k=0;k<n;k++)if(hits[k].collider.GetComponentInParent<Churchyard>())return false;
            old=next;
        }
        return true;
    }
    int Receiver(NetworkObject sender,int i){
        var t=sender.transform;
        Vector3 pos=t.position;
        float best=2;
        int choice=NoReceiver;
        void Aim(Vector3 end,int id,float range){
            Vector3 delta=end-pos;delta.y=0;
            float d=delta.magnitude;
            if(d<.7f || d>range)return;
            float dot=Vector3.Dot(delta/d,t.forward);
            float score=1-dot+.011f*d;
            if(dot<.93f || score>=best || !Clear(pos,end) || !PassLane(pos+Vector3.up*.25f,end))return;
            choice=id;best=score;
        }
        for(int j=0;j<4;j++){
            var mate=Seat(j);
            if(!mate || mate==sender || Held(mate.OwnerClientId)>=0 || S.Carry(j)>=0 || S.Flame(j)>=0 || Act(j)!=0)continue;
            Aim(mate.transform.position+Vector3.up*.14f,j,8);
        }
        if(boxes[i].HeldBy.Value==Empty)Aim(boxes[i].transform.position+Vector3.up*.49f,CoffinReceiver,7);
        return choice;
    }
    int NearbyPlot(Vector3 pos){
        float best=8f;int result=-1;
        for(int i=0;i<3;i++){
            if(S.Has(i,Shift.Dug|Shift.Buried|Shift.Sleeping))continue;
            float d=Distance(pos,Plot(i));
            if(d<=best && Clear(pos,Plot(i))){best=d;result=i;}
        }
        return result;
    }
    void RelayInput(Keyboard keys){
        if(!(keys.hKey.wasPressedThisFrame || Mouse.current?.rightButton.wasPressedThisFrame==true))return;
        int seat=Slot(Local),bone=S.Carry(seat),role=Role(seat);
        if(Act(seat)!=0){Say("Finish the gesture or move first.");return;}
        if(bone>=0){
            int target=Receiver(Local,bone);
            if(target==NoReceiver){Say("Face a free teammate or the matching open coffin.");return;}
            RelayRpc(bone,target);
            return;
        }
        int wait=S.Stats(seat).cooldown;
        if(wait>0){Say(talent[role]+" in "+wait+"s");return;}
        if(role==2 && NearbyPlot(Local.transform.position)<0){Say("Find an undug plot within 8 m.");return;}
        if(role==3 && !AnyRunner()){Say("No free runaways to track.");return;}
        RelayRpc(-1,NoReceiver);
    }
    bool AnyRunner(){
        for(int i=0;i<3;i++)if(S.Has(i,Shift.Loose) && S.Get(i).carrier==0)return true;
        return false;
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void RelayRpc(int requested,int target,RpcParams rpc=default){
        if(S.Yard || S.phase!=Shift.Active || Intro || !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client))return;
        var actor=client.PlayerObject;
        int seat=Slot(actor);
        if(seat<0 || seat>3 || Time.time<nextAction[seat] || Act(seat)!=0)return;
        var s=S;
        int i=s.Carry(seat),role=Role(seat);
        if(s.Job!=0 || i!=requested || s.Heist && (!s.CanRun(seat) || s.Flame(seat)>=0))return;
        Vector3 pos=actor.transform.position;
        if(i>=0){
            if(target<0 || target>CoffinReceiver || Receiver(actor,i)!=target)return;
            if(target==CoffinReceiver){
                if(!s.Apply(i,"place",seat,role))return;
            }else{
                if(!s.Pass(i,seat,target))return;
                nextAction[target]=Mathf.Max(nextAction[target],Time.time+Flight);
            }
            state.Value=s;
            nextAction[seat]=Time.time+Flight;
            PassRpc(i,seat,target,pos+Vector3.up*.25f,net.ServerTime.Time+Flight);
            return;
        }
        int plot=role==2?NearbyPlot(pos):-1,mask=0;
        if(role==3)for(int j=0;j<3;j++){
            if(s.Get(j).carrier==0 && s.Has(j,Shift.Loose) && Distance(pos,Bones(j))<=12 && Clear(pos,Bones(j)))mask|=1<<j;
        }
        if(!s.InvokeSkill(seat,role,plot,mask))return;
        state.Value=s;
        nextAction[seat]=Time.time+.3f;
        SkillRpc(seat,role,plot,mask,plot>=0?Plot(plot):pos-Vector3.up*.88f);
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void PassRpc(int i,int from,int to,Vector3 origin,double end){
        flightStart[i]=origin;flightEnd[i]=end;flightSeat[i]=to;
        gesture[from]="net";gestureEnd[from]=Time.time+.52f;
        NightAudio.At("net",origin);
        Say(to==CoffinReceiver?names[i]+(S.Heist?" secured.":" in the coffin. Lock the lid!"):Worker(from)+" passed "+names[i][0]+" to "+Worker(to)+"  /  Seal for +$10");
    }
    bool InFlight(int i)=>S.phase==Shift.Active && net.ServerTime.Time<flightEnd[i];
    void Fly(int i,ref Vector3 point,ref Quaternion rot){
        var mate=Seat(flightSeat[i]);
        var end=mate?mate.transform.position+mate.transform.forward*.7f+Vector3.up*.14f:boxes[i].transform.position+Vector3.up*.49f;
        float u=Mathf.Clamp01(1-(float)(flightEnd[i]-net.ServerTime.Time)/Flight);
        rot=Quaternion.Euler(360*u,180,15*Mathf.Sin(u*Mathf.PI));
        point=Arc(flightStart[i],end,u)-rot*Vector3.up*.52f;
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void SkillRpc(int seat,int role,int plot,int mask,Vector3 pos){
        pulseAt[role]=pos;pulseEnd[role]=Time.time+.9f;
        gesture[seat]=role switch{0=>"book",1=>"bell",2=>"dig",_=>"net"};
        gestureEnd[seat]=Time.time+.66f;
        string cue=role switch{0=>"bless",1=>"bell",2=>"dig",_=>"catch"};
        if(!Application.isBatchMode){
            NightAudio.At(cue,pos);
            Rites.Burst(cue,pos);
            for(int i=0;i<3;i++)if((mask&(1<<i))!=0)Rites.Burst("catch",Bones(i)+Vector3.up*.8f);
        }
        Say(Worker(seat)+"   /   "+(role switch{
            0=>"Sanctuary  ·  One mistake or gust protected",
            1=>"Steady hands  ·  Fast, stable carries for 10s",
            2=>"Plot "+names[plot][0]+" is ready",
            _=>"Snare  ·  Runaways revealed for 10s"
        }));
    }
    void ResetRelay(){
        for(int i=0;i<3;i++)flightEnd[i]=0;
        for(int j=0;j<4;j++)pulseEnd[j]=0;
    }
}

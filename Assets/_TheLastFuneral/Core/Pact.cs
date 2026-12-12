using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

public partial class Funeral
{
    [System.Serializable]
    public sealed class ProcessionSettings
    {
        [Range(5,24)] public int crewSeconds=9;
        [Range(0,8)] public int soloGrace=4;
        [Range(0,2)] public int tighterPerChapter=1;
        [Range(3,12)] public int rescueSeconds=6;
        [Range(10,50)] public int burialBonus=30;
        [Range(1,3)] public float reach=2.4f;
        [Range(1,2)] public float blockRadius=1.7f;
        [Range(.35f,.95f)] public float hauntedSpeed=.64f;
        [Range(2,5)] public float lureSpeed=3.2f;
        [Range(6,24)] public float hearing=14;
    }
    [Header("Pallbearers' pact • host rules")]
    public ProcessionSettings procession=new();
    static readonly Vector3[] wicks={new(-8,0,1),new(8,0,1),new(-10,0,9),new(10,0,9)};
    static readonly string[] wickNames={"West lane","East lane","West graves","East graves"};
    const int Ask=1,LightIt=2,Help=3;
    Vector3 Wick=>wicks[S.wick];
    bool Alone=>CrewCount()==1;
    void DealRoute(ref Shift s){
        s.award=procession.burialBonus;s.reach=procession.reach;s.block=procession.blockRadius;s.slow=procession.hauntedSpeed;
        int start=Random.Range(0,wicks.Length);
        for(int i=0;i<3;i++){
            var v=s.Get(i);v.lamp=(start+i)%wicks.Length;s.Set(i,v);
        }
    }
    int Interloper(){
        int id=S.lured-1;
        // A solo carrier cannot cast the net without dropping the lid.
        if(id<0 || (S.bottles==0 && Alone) || !S.Has(id,Shift.Loose) || S.Get(id).carrier!=0 || S.Get(id).stun>0 ||
           (id==1 && S.dance>0))return -1;
        return id;
    }
    bool Guarded {
        get {
            int id=Interloper();
            return id>=0 && Distance(Bones(id),Wick)<S.block && Clear(Bones(id),Wick);
        }
    }
    int HearKnock(Vector3 target){
        int best=-1;float range=procession.hearing;
        for(int j=0;j<3;j++){
            var v=S.Get(j);
            if(!S.Has(j,Shift.Loose) || v.carrier!=0 || v.stun>0 || (j==1 && S.dance>0))continue;
            float d=Distance(target,Bones(j));
            if(d>=range || !Clear(target,Bones(j)))continue;
            best=j;range=d;
        }
        return best;
    }
    bool Lead(int i,NetworkObject who)=>i>=0 && i<3 && boxes[i].HeldBy.Value==who.OwnerClientId;
    bool Eligible(NetworkObject actor,int i){
        return S.CanOffer(i) && Lead(i,actor) && Distance(actor.transform.position,stage)>6;
    }
    int PactAction(NetworkObject actor){
        if(S.pact==0 || !actor)return 0;
        int seat=Slot(actor),i=S.pact-1;
        if(seat<0 || (S.caller==seat+1 && !Alone) || S.Carry(seat)>=0 || S.Flame(seat)>=0)return 0;
        int held=Held(actor.OwnerClientId);
        if(held>=0 && held!=i)return 0;
        Vector3 p=actor.transform.position;
        if(S.rush>0){
            var lead=Seat(S.caller-1);
            if(!lead || !Lead(i,lead) || Guarded)return 0;
            return Distance(p,Wick)<S.reach && Clear(p,Wick)?LightIt:0;
        }
        var q=boxes[i].transform.position;
        return S.trouble>0 && Distance(p,q)<3.3f && Clear(p,q) && (!Alone || S.bottles>0)?Help:0;
    }
    bool PactKeys(Keyboard k){
        int held=Held(Local.OwnerClientId);
        if(k.qKey.wasPressedThisFrame && Eligible(Local,held)){
            PactRpc(Ask,held,S.round,S.watch,S.offers);return true;
        }
        if(k[Interact].wasPressedThisFrame){
            int action=PactAction(Local);
            if(action>0){PactRpc(action,S.pact-1,S.round,S.watch,S.offers);return true;}
        }
        return false;
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void PactRpc(int action,int i,int round,int watch,int serial,RpcParams rpc=default){
        if(i<0 || i>=3 || S.phase!=Shift.Active || Intro || S.round!=round || S.watch!=watch || S.offers!=serial ||
           !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client) || !client.PlayerObject)return;
        var actor=client.PlayerObject;
        int seat=Slot(actor);
        if(seat<0 || seat>3 || Act(seat)!=0 || Time.time<nextAction[seat])return;
        var s=S;
        if(action==Ask){
            if(!Eligible(actor,i))return;
            int seconds=Mathf.Max(5,procession.crewSeconds-s.watch*procession.tighterPerChapter+(Alone?procession.soloGrace:0));
            if(!s.OfferPact(i,seat,seconds))return;
            pactTickAt=Time.timeAsDouble+1;
            int id=HearKnock(wicks[s.wick]);s.lured=id+1;
            if(id>=0){steer[id]=Time.time+.4f;restUntil[id]=0;corners[id]=null;}
        }else{
            if(i+1!=s.pact || action!=PactAction(actor))return;
            if(action==LightIt){if(!s.LightPact(seat,Alone))return;}
            else if(action==Help){if(!s.Rescue(seat,Alone))return;}
            else return;
        }
        state.Value=s;
        nextAction[seat]=Time.time+.2f;
        PactSoundRpc(action,seat,i,action==LightIt?actor.transform.position:boxes[i].transform.position);
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void PactSoundRpc(int action,int seat,int i,Vector3 point){
        NightAudio.At(action==Ask?"knock":action==Help?"lock":action==LightIt?"candle":"laugh",point);
        if(action==Help || action==LightIt){
            gesture[seat]=action==Help?"water":"wave";
            gestureEnd[seat]=Time.time+.52f;
            if(!Application.isBatchMode)Rites.Burst("bless",point);
        }
        Say(action switch {
            Ask=>Worker(seat)+" took the pact. Light the marked lantern!",
            LightIt=>Worker(seat)+" lit the lantern! Just one sign at the chapel.",
            Help=>Worker(seat)+" settled the passenger. Two signs left.",
            _=>"Coffin "+(char)('A'+i)+" has a passenger! Help at the lid."
        });
    }
    double pactTickAt;
    void CandleMask(ref Shift s){
        // Match the candles to the verses actually retained after a skip or a penalty.
        s.lit=0;
        for(int j=0;j<s.step;j++){
            int sign=Orders[order][j];
            if(sign==1)s.lit|=1;
            if(sign==3)s.lit|=2;
        }
    }
    void TickPact(ref Shift s){
        int i=s.pact-1;if(i<0)return;
        bool race=s.rush>0;
        s.PactClock(procession.rescueSeconds);
        if(race && s.trouble>0)PactSoundRpc(0,s.caller-1,i,boxes[i].transform.position);
        if(!race && s.pact==0)CueRpc("grumble",i);
    }
}

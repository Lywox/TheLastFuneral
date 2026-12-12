using System;
using System.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public partial class Funeral : NetworkBehaviour
{
    public static Funeral Instance;
    public Camera foyer;
    public PickupItem[] boxes;
    public NetworkManager net;
    readonly NetworkVariable<Shift> state = new();
    readonly NetworkVariable<int> roles = new(228); // two bits per seat, identity order
    static readonly string[] jobs={"Priest","Undertaker","Gravedigger","Bone Hunter"};
    static readonly string[] names={"A","B","C"};
    const ulong Empty=ulong.MaxValue;
    readonly float[] nextAction=new float[4];
    static Vector3 Plot(int i)=>new((i-1)*5,0,7);
    static Vector3 Dock(int i)=>new((i-1)*5,.38f,-5);
    static readonly Vector3 bellPoint=new(0,0,12);
    static Vector3 Bones(int i, double t) {
        float a=(float)(t%600)*Mathf.PI/6f+i*2.1f;
        return new Vector3(Mathf.Sin(a)*9,0,Mathf.Cos(a*2)*4+1+i);
    }
    int Role(int seat) => (roles.Value>>(seat*2))&3;
    int Slot(NetworkObject who) => who ? who.GetComponent<PlayerColour>().PlayerIndex.Value : -1;
    NetworkObject Local => net && net.IsListening && net.LocalClient!=null ? net.LocalClient.PlayerObject : null;
    Shift S=>state.Value;
    double nextTick;
    bool connecting,leaving,paused,muted;
    string address="127.0.0.1", note="";
    float noteUntil,connectAt;
    public static bool BlockInput => Instance && (Instance.paused || Instance.S.phase!=Shift.Active);
    public float SpeedFactor => Local && Held(Local.OwnerClientId)>=0 ? (Role(Slot(Local))==1?.48f:.31f) : .52f;
    void Awake() { Instance=this; Application.runInBackground=true; Application.targetFrameRate=90; }
    void Start() {
        net.OnClientStopped+=Stopped;
        net.OnTransportFailure+=Failed;
        SetupView();
        if(!GameObject.Find("Midnight parish")) {
            var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.transform.position=Vector3.down*.5f; ground.transform.localScale=new Vector3(34,1,42);
        }
        SmokeStart();
    }
    void Stopped(bool _) { if(!leaving && connecting) Failed(); }
    void Failed() { if(!leaving) StartCoroutine(Leave("Connection closed. Check the host address.")); }
    public override void OnDestroy() {
        if(net) {net.OnClientStopped-=Stopped; net.OnTransportFailure-=Failed;}
        if(Instance==this) Instance=null;
        base.OnDestroy();
    }
    void Connect(bool host) {
        if(connecting || leaving) return;
        if(!host && (!System.Net.IPAddress.TryParse(address.Trim(),out var ip) || ip.AddressFamily!=System.Net.Sockets.AddressFamily.InterNetwork)) {
            Say("Enter an IPv4 address."); return;
        }
        var transport=net.GetComponent<UnityTransport>();
        transport.SetConnectionData(host?"127.0.0.1":address.Trim(),7777,host?"0.0.0.0":null);
        connecting=true; connectAt=Time.realtimeSinceStartup;
        if(!(host?net.StartHost():net.StartClient())) Failed();
    }
    IEnumerator Leave(string status="") {
        leaving=true;
        Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
        if(net.IsListening) net.Shutdown();
        while(net && net.ShutdownInProgress) yield return null;
        if(net) Destroy(net.gameObject);
        yield return null;
        message=status;
        SceneManager.LoadScene(0);
    }
    static string message;
    public override void OnNetworkSpawn() {
        state.OnValueChanged+=Changed;
        Changed(default,S);
    }
    public override void OnNetworkDespawn() { state.OnValueChanged-=Changed; }
    void Changed(Shift prev,Shift now) {
        if(now.phase==prev.phase && now.round==prev.round) return;
        paused=false;
        Cursor.visible=now.phase!=Shift.Active;
        Cursor.lockState=Cursor.visible?CursorLockMode.None:CursorLockMode.Locked;
        if(now.phase==Shift.Active) noteUntil=0;
    }
    void Begin() {
        if(!IsServer || S.phase==Shift.Active) return;
        Array.Clear(nextAction,0,4);
        for(int i=0;i<3;i++) ResetBox(i);
        var s=S; s.Begin(); state.Value=s;
        nextTick=Time.timeAsDouble+1;
        if(GameManager.Instance.CurrentState.Value==GameState.Lobby) GameManager.Instance.StartGameRpc();
        else ResetCrewRpc();
        CueRpc("start",0);
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void ResetCrewRpc() {
        if(!Local) return;
        int seat=Slot(Local);
        var cc=Local.GetComponent<CharacterController>(); cc.enabled=false;
        Local.transform.SetPositionAndRotation(Spawn(seat),Quaternion.identity);
        cc.enabled=true;
        Local.transform.Find("CameraPoint").localRotation=Quaternion.identity;
    }
    public static Vector3 Spawn(int i)=>new((i-1.5f)*2,1.1f,-10);
    void ResetBox(int i) {
        var box=boxes[i]; box.Release();
        var body=box.GetComponent<Rigidbody>();
        body.isKinematic=false; body.linearVelocity=body.angularVelocity=Vector3.zero;
        body.position=Dock(i); body.rotation=Quaternion.identity;
        box.transform.SetPositionAndRotation(Dock(i),Quaternion.identity);
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void JobRpc(int job,RpcParams rpc=default) {
        if(S.phase==Shift.Active || job<0 || job>3 || !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client)) return;
        int seat=Slot(client.PlayerObject); if(seat<0) return;
        int shift=seat*2;
        roles.Value=(roles.Value & ~(3<<shift)) | (job<<shift);
    }
    int Held(ulong id) {
        for(int i=0;i<3;i++) if(boxes[i].HeldBy.Value==id) return i;
        return -1;
    }
    static float Distance(Vector3 a,Vector3 b) {a.y=b.y=0; return (a-b).magnitude;}
    (string,int) Target(NetworkObject player,bool carry) {
        int held=Held(player.OwnerClientId);
        if(carry && held>=0) return ("drop",held);
        int role=Role(Slot(player));
        var pos=player.transform.position;
        float nearest=2.8f;
        (string,int) best=("",0);
        void Offer(string action,int i,Vector3 point,float range=2.8f) {
            float d=Distance(pos,point)*2.8f/range;
            if(d<nearest) {nearest=d; best=(action,i);}
        }
        if(!carry) Offer("bell",0,bellPoint);
        for(int i=0;i<3;i++) {
            if(S.Has(i,Shift.Buried)) continue;
            var box=boxes[i];
            Vector3 p=box.transform.position;
            if(carry) {
                if(box.HeldBy.Value==Empty) Offer("pickup",i,p);
                continue;
            }
            if(S.Has(i,Shift.Loose)) Offer("catch",i,Bones(i,net.ServerTime.Time),role==3?6:3.4f);
            else if(!S.Has(i,Shift.Blessed)) Offer("bless",i,p);
            else if(!S.Has(i,Shift.Sealed)) Offer("seal",i,p);
            if(!S.Has(i,Shift.Dug)) Offer("dig",i,Plot(i),3.2f);
            else if(Distance(Plot(i),p)<2.7f && (held==i || box.HeldBy.Value==Empty)
                && S.Has(i,Shift.Blessed) && S.Has(i,Shift.Sealed) && !S.Has(i,Shift.Loose))
                Offer("bury",i,Plot(i),3.8f);
        }
        return best;
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void UseRpc(int input,RpcParams rpc=default) {
        ulong id=rpc.Receive.SenderClientId;
        if(S.phase!=Shift.Active || !net.ConnectedClients.TryGetValue(id,out var client)) return;
        var player=client.PlayerObject;
        int slot=Slot(player);
        if(slot<0 || Time.time<nextAction[slot] || input<0 || input>2) return;
        int role=Role(slot);
        (string cue,int i)=input==2?("water",0):Target(player,input==1);
        if(cue=="") return;
        var box=boxes[i];
        var s=S;
        if(cue=="pickup") box.Take(id);
        else if(cue=="drop") box.Release();
        else {
            if(!s.Apply(i,cue,slot,role)) return;
            if(cue=="bury") {
                box.Release();
                var rb=box.GetComponent<Rigidbody>(); rb.isKinematic=true;
                rb.position=Plot(i)+Vector3.down; box.transform.position=rb.position;
            }
            state.Value=s;
        }
        bool skilled=(role==0 && cue=="bless") || (role==1 && (cue=="pickup"||cue=="seal")) ||
                     (role==2 && (cue=="dig"||cue=="bury")) || (role==3 && cue=="catch");
        nextAction[slot]=Time.time+(skilled?.12f:.46f);
        CueRpc(cue,i);
        if(s.phase==Shift.Won) CueRpc("win",i);
    }
    void Update() {
        if(leaving) return;
        if(connecting && !Local && Time.realtimeSinceStartup-connectAt>18) {Failed();return;}
        if(!IsSpawned) return;
        if(IsServer && S.phase==Shift.Active) {
            for(int i=0;i<3;i++) {
                var p=boxes[i].transform.position;
                if(!S.Has(i,Shift.Buried) && (p.y < -3 || p.y>6 || Mathf.Abs(p.x)>14.8f || p.z>14 || p.z< -18)) ResetBox(i);
            }
            while(Time.timeAsDouble>=nextTick && S.phase==Shift.Active) {
                nextTick++;
                var s=S; var cue=s.Tick();
                if(cue!=null) {
                    int index=0;
                    for(int i=0;i<3;i++) if(s.Has(i,Shift.Loose)!=S.Has(i,Shift.Loose) || s.Has(i,Shift.Sealed)!=S.Has(i,Shift.Sealed)) index=i;
                    CueRpc(cue,index);
                }
                state.Value=s;
            }
        }
        if(!Local || Slot(Local)<0) return;
        UpdateView();
        var k=Keyboard.current;
        if(k==null || S.phase!=Shift.Active) return;
        if(k.escapeKey.wasPressedThisFrame) Pause(!paused);
        if(paused) return;
        if(k.eKey.wasPressedThisFrame) UseRpc(0);
        if(k.fKey.wasPressedThisFrame) UseRpc(1);
        if(k.qKey.wasPressedThisFrame) UseRpc(2);
    }
    void Pause(bool value) {
        paused=value; Cursor.visible=value;
        Cursor.lockState=value?CursorLockMode.None:CursorLockMode.Locked;
    }
    void Say(string text) {note=text; noteUntil=Time.time+2.8f;}
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void CueRpc(string cue,int i) {
        var loc=cue=="dig"||cue=="bury"?Plot(i):cue=="bell"?bellPoint:cue=="catch"?Bones(i,net.ServerTime.Time):boxes[i].transform.position;
        Effect(cue,loc);
        string id=names[i];
        Say(cue switch {
            "escape" => id+" is taking a walk. Catch the skeleton!",
            "rattle" => id+" popped the lid. Seal it again!",
            "catch" => id+" back in the box. No refunds.",
            "bell" => "All eyes on the bell.",
            "water" => "Holy water! The guests relax.",
            "bury" => id+" has finally clocked out.",
            "bless" => id+" blessed. Seal the lid.",
            "seal" => id+" secured. Take it to plot "+id+".",
            "dig" => "Plot "+id+" is ready.",
            "pickup" => "Carrying "+id+"  /  F to drop",
            "drop" => "Mind the toes!",
            "start" => "Three clients. Please keep them horizontal.",
            _ => ""
        });
    }
    partial void SetupView();    partial void UpdateView();
    partial void Effect(string cue,Vector3 point);
    partial void SmokeStart();
}



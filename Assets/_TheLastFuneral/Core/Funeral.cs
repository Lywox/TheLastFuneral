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
    readonly NetworkVariable<int> borrowed=new();
    int Gear(int seat){
        int code=(borrowed.Value>>(seat*3))&7;
        return code==0?Role(seat):code-1;
    }
    readonly NetworkVariable<int> roles = new(228); // two bits per seat, identity order
    static readonly string[] jobs={"Priest","Undertaker","Gravedigger","Bone Hunter"};
    static readonly string[] names={"A · Aldo","B · Belle","C · Cyril"};
    const ulong Empty=ulong.MaxValue;
    readonly float[] nextAction=new float[4];
    static Vector3 Plot(int i)=>new((i-1)*5,0,7);
    static Vector3 Dock(int i)=>new((i-1)*5,.38f,-5);
    static readonly Vector3 bellPoint=new(3.35f,0,18.9f), altarPoint=new(0,0,19.3f), stage=new(0,0,16.5f);
    int Role(int seat) => (roles.Value>>(seat*2))&3;
    int Slot(NetworkObject who) => who ? who.GetComponent<PlayerColour>().PlayerIndex.Value : -1;
    NetworkObject Local => net && net.IsListening && net.LocalClient!=null ? net.LocalClient.PlayerObject : null;
    Shift S=>state.Value;
    double nextTick;
    bool connecting,leaving,paused,muted;
    string address="127.0.0.1", note="";
    float noteUntil,connectAt;
    public static bool BlockInput => Instance && (Instance.paused || Instance.S.phase!=Shift.Active);
    public float SpeedFactor {
        get {
            if(!Local) return .52f;
            int i=Held(Local.OwnerClientId);
            return i<0?.52f:S.Get(i).helper>0?.56f:Role(Slot(Local))==1?.44f:.32f;
        }
    }
    void Awake() { Instance=this; Application.runInBackground=true; Application.targetFrameRate=90; }
    void Start() {
        net.OnClientStopped+=Stopped;
        net.OnTransportFailure+=Failed;
        SetupView();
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
        net.NetworkConfig.ProtocolVersion=2; // Reject clients with the old Shift layout before scene sync.
        var transport=net.GetComponent<UnityTransport>();
        ushort port=7777;
#if PARISH_QA
        var args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"-three")>=0) port=7783;
        if(Array.IndexOf(args,"-four")>=0) port=7784;
#endif
        transport.SetConnectionData(host?"127.0.0.1":address.Trim(),port,host?"0.0.0.0":null);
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
        borrowed.Value=0;
        Array.Clear(nextAction,0,4);
        for(int i=0;i<3;i++) ResetBox(i);
        var s=S; s.Begin(); StartNight(ref s); state.Value=s;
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
        for(int i=0;i<3;i++) if(boxes[i].HeldBy.Value==id || (S.Get(i).helper>0 && Seat(S.Get(i).helper-1)?.OwnerClientId==id)) return i;
        return -1;
    }
    static float Distance(Vector3 a,Vector3 b) {a.y=b.y=0; return (a-b).magnitude;}
    (string,int) Target(NetworkObject player,bool carry) {
        int held=Held(player.OwnerClientId), slot=Slot(player), bone=S.Carry(slot);
        var pos=player.transform.position;
        if(bone>=0) {
            if(carry) return ("release",bone);
            return Distance(pos,boxes[bone].transform.position)<3 && Clear(pos,boxes[bone].transform.position)
                ? ("place",bone) : ("",bone);
        }
        if(carry && held>=0) return ("drop",held);
        int role=Role(slot);
        float nearest=1;
        (string,int) best=("",0);
        void Offer(string action,int i,Vector3 point,float range=2.8f) {
            float d=Distance(pos,point)/range;
            if(d<nearest && Clear(pos,point)) {nearest=d; best=(action,i);}
        }
        if(!carry && held<0) {
            if(Distance(pos,new Vector3(4,0,-14))<2.7f) return ("equip",0);
            Offer("bell",0,bellPoint,2);
            if(S.bottles<3) Offer("refill",0,altarPoint,2.4f);
        }
        for(int i=0;i<3;i++) {
            if(S.Has(i,Shift.Buried)) continue;
            var box=boxes[i];
            Vector3 p=box.transform.position;
            if(carry) {
                if(S.platform==i+1) continue;
                if(box.HeldBy.Value==Empty) Offer("pickup",i,p,3.2f);
                else if(S.Get(i).helper==0) Offer("assist",i,p);
                continue;
            }
            if(held>=0 && held!=i) continue;
            if(held<0 && S.Has(i,Shift.Loose) && S.Get(i).carrier==0 && Aimed(player,i))
                Offer("catch",i,Bones(i),role==3?5:Gear(slot)==3?4.2f:3.5f);
            if(!S.Has(i,Shift.Loose|Shift.Sealed)) Offer("seal",i,p,3.2f);
            if(Distance(pos,stage)<4 && Clear(pos,stage) && S.Has(i,Shift.Sealed) && !S.Has(i,Shift.Blessed) && S.platform==0
                && Distance(p,stage)<2.3f && (held==i || box.HeldBy.Value==Empty)) return ("stage",i);
            if(!S.Has(i,Shift.Dug)) Offer("dig",i,Plot(i),3.2f);
            else if(Distance(Plot(i),p)<2.5f && (held==i || box.HeldBy.Value==Empty)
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
        if(slot<0 || slot>=4 || Time.time<nextAction[slot] || input<0 || input>9) return;
        int role=Role(slot);
        var pos=player.transform.position;
        var s=S;
        (string cue,int i)=Target(player,input==1);
        if(input==2 || input==9) {
            if(Held(id)>=0 || s.Carry(slot)>=0) return;
            float best=input==2?6:role==3?5:Gear(slot)==3?4.2f:3.5f; i=-1;
            for(int j=0;j<3;j++){
                float d=Distance(pos,Bones(j));
                if(s.Has(j,Shift.Loose) && s.Get(j).carrier==0 && Aimed(player,j) &&
                    d<best && Clear(pos,Bones(j))){ i=j; best=d; }
            }
            if(i<0){nextAction[slot]=Time.time+.45f;return;}
            cue=input==2?"water":"catch";
        }
        if(input>=3 && input<=6){
            i=s.platform-1;
            if(i<0 || Distance(pos,stage)>4 || Distance(boxes[i].transform.position,stage)>1 ||
                Distance(pos,input==6?bellPoint:altarPoint)>5.6f || !Clear(pos,stage)) return;
            cue="rite"+(input-2);
        }
        if(input==7) { cue="speech"; i=0; if(pos.z<13 || Mathf.Abs(pos.x)>6)return; }
        if(input==8) {
            nextAction[slot]=Time.time+.7f;
            PingRpc(pos+player.transform.forward*4,slot); return;
        }
        if(cue=="") return;
        var box=boxes[i];
        var v=s.Get(i);
        if(cue=="equip"){
            var gear=(Gear(slot)+1)%4;
            borrowed.Value=(borrowed.Value & ~(7<<(slot*3))) | ((gear+1)<<(slot*3));
            nextAction[slot]=Time.time+.25f;
            return;
        }
        if(cue=="pickup") box.Take(id);
        else if(cue=="assist") {v.helper=slot+1; s.Set(i,v);}
        else if(cue=="release") {
            s.Escape(i); MoveBone(i,pos); cue="escape";
        }
        else if(cue=="drop") {
            if(v.helper==slot+1) v.helper=0;
            else {
                box.Release(); v.helper=0;
                bool safe=Distance(box.transform.position,stage)<2.3f || Distance(box.transform.position,Plot(i))<2.5f;
                if(!safe) {
                    s.drops++; v.stability=Math.Max(0,v.stability-38);
                    if(Witness(pos) && s.distraction==0) s.Alert(12);
                }
            }
            s.Set(i,v);
        }
        else {
            int old=s.mistakes;
            if(!s.Apply(i,cue,slot,role,Orders[order][s.step])) return;
            if(cue=="bury" || cue=="stage") {
                box.Release(); v=s.Get(i); v.helper=0; s.Set(i,v);
                var rb=box.GetComponent<Rigidbody>(); rb.isKinematic=true;
                rb.position=cue=="bury"?Plot(i)+Vector3.down:stage+Vector3.up*.5f;
                rb.rotation=Quaternion.identity;
                box.transform.SetPositionAndRotation(rb.position,rb.rotation);
                if(cue=="stage"){order=UnityEngine.Random.Range(0,Orders.Length); SendBook(s.reader);}
            }
            if(cue.StartsWith("rite")){
                if(s.mistakes>old) cue="mistake";
                else if(s.platform==0){
                    box.GetComponent<Rigidbody>().isKinematic=false;
                    cue="bless";
                } else cue="verse";
            }
            if(cue=="dig" && !s.Has(i,Shift.Dug)) cue="shovel";
        }
        state.Value=s;
        nextAction[slot]=Time.time+(cue=="shovel"?.55f:cue=="seal" && role!=1?.72f:.32f);
        CueRpc(cue,i);
        if(s.phase==Shift.Won) CueRpc("win",i);
        if(s.phase==Shift.Exposed) CueRpc("lose",i);
    }
    void Update() {
        if(leaving) return;
        if(connecting && !Local && Time.realtimeSinceStartup-connectAt>18) {Failed();return;}
        if(!IsSpawned) { MenuView(); return; }
        if(IsServer && S.phase==Shift.Active) {
            for(int i=0;i<3;i++) {
                var p=boxes[i].transform.position;
                if(!S.Has(i,Shift.Buried) && (p.y < -3 || p.y>6 || Mathf.Abs(p.x)>14.8f || p.z>20 || p.z< -18)) ResetBox(i);
            }
            Simulate();
            while(Time.timeAsDouble>=nextTick && S.phase==Shift.Active) {
                nextTick++;
                var s=S; var cue=s.Tick();
                if(cue!=null) CueRpc(cue,0);
                else NightTick(ref s);
                state.Value=s;
            }
        }
        if(!Local || Slot(Local)<0) return;
        UpdateView();
        var k=Keyboard.current;
        if(k==null || S.phase!=Shift.Active) return;
        if(k.escapeKey.wasPressedThisFrame) Pause(!paused);
        if(paused) return;
        if(k.eKey.wasPressedThisFrame && Target(Local,false).Item1==""){
            int bone=S.Carry(Slot(Local));
            if(bone>=0) Say("Bring "+names[bone]+" closer to its own coffin.");
            else if(Held(Local.OwnerClientId)>=0) Say("Check the matching letter and blessing.");
        }
        if(k.eKey.wasPressedThisFrame || (k.eKey.isPressed && Target(Local,false).Item1=="dig" && Time.time>=digAt)){
            UseRpc(0); digAt=Time.time+.19f;
        }
        if(Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame) {swingUntil=Time.time+.48f; UseRpc(9);}
        if(k.digit1Key.wasPressedThisFrame) UseRpc(3);
        if(k.digit2Key.wasPressedThisFrame) UseRpc(4);
        if(k.digit3Key.wasPressedThisFrame) UseRpc(5);
        if(k.digit4Key.wasPressedThisFrame) UseRpc(6);
        if(k.rKey.wasPressedThisFrame) UseRpc(7);
        if(k.lKey.wasPressedThisFrame) lanternOn=!lanternOn;
        if(k.vKey.wasPressedThisFrame) UseRpc(8);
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
        var loc=cue=="dig"||cue=="bury"?Plot(i):cue=="bell"?bellPoint:cue=="catch"?Bones(i):boxes[i].transform.position;
        if(cue=="verse" || cue=="mistake" || cue=="bless") loc=altarPoint;
        Effect(cue switch {"shovel"=>"dig","place"=>"pickup","stage"=>"seal","verse"=>"click","mistake"=>"escape",_=>cue},loc);
        if(cue=="start"){
            NightAudio.Play("bell");
            for(int j=0;j<3;j++) for(int k=0;k<6;k++) tracks[j,k]=Vector3.zero;
        }
        if(cue=="bless") NightAudio.Play("bell");
        string id=names[i];
        Say(cue switch {
            "escape" => id+" is taking a walk. Catch the skeleton!",
            "rattle" => id+" popped the lid. Seal it again!",
            "catch" => id+" caught! Return to the matching coffin.",
            "bell" => "Runners frozen. Belle loves this song!",
            "water" => "Stunned! Cast the net now.",
            "bury" => id+" has finally clocked out.",
            "bless" => id+" blessed. Carry to the matching plot.",
            "seal" => id+" secured. Take it inside the chapel.",
            "dig" => "Plot "+id+" is ready.",
            "pickup" => "Carrying "+id+"  /  F to drop",
            "drop" => "Mind the toes!",
            "start" => "Midnight! All three clients have escaped.",
            "place" => "Close the lid before they get out!",
            "stage" => "Read the book. Follow the four signs.",
            "mistake" => "Wrong sign! Candles out. Start again.",
            "wind" => "Cold wind in three seconds! Finish the rite.",
            "blackout" => "A cold wind! Relight the first sign.",
            "speech" => "Heads bowed. Make it quick!",
            "refill" => "Three splashes ready.",
            "assist" => "Two on the handles. Walk together.",
            "shovel" => "Keep holding E to dig.",
            "warning" => "Lid rattling! Stop and steady the coffin.",
            _ => ""
        });
    }
    partial void SetupView();
    partial void UpdateView();
    partial void Effect(string cue,Vector3 point);
    partial void SmokeStart();
}



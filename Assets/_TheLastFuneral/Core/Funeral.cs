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
        if(S.Yard)return Role(seat);
        int code=(borrowed.Value>>(seat*3))&7;
        return code==0?Role(seat):code-1;
    }
    readonly NetworkVariable<int> roles = new(228); // two bits per seat, identity order
    static readonly string[] jobs={"Priest","Driver","Porter","Tracker"};

    const ulong Empty=ulong.MaxValue;
    readonly float[] nextAction=new float[4];

    static Vector3 Dock(int i)=>new((i-1)*5,-15,-5);
    static readonly Vector3 bellPoint=new(3.35f,0,18.9f), altarPoint=new(0,0,19.3f), stage=new(0,0,16.5f);
    int Role(int seat) => (roles.Value>>(seat*2))&3;
    int Slot(NetworkObject who) => who ? who.GetComponent<PlayerColour>().PlayerIndex.Value : -1;
    NetworkObject Local => net && net.IsListening && net.LocalClient!=null ? net.LocalClient.PlayerObject : null;
    Shift S=>state.Value;
    double nextTick;
    bool connecting,leaving,paused,muted;
    string address="127.0.0.1", note="";
    float noteUntil,connectAt;
    public static bool BlockInput => Instance && (Instance.InCoach || Instance.CarriedGuest || Instance.DeskOpen || Instance.pointer || Instance.paused || Instance.mapOpen || Instance.typing || Instance.Intro || Instance.S.phase!=Shift.Active);
    public float SpeedFactor {
        get {
            if(!Local) return .52f;
            int i=Held(Local.OwnerClientId);
            float factor=i<0?.52f:S.Get(i).helper>0?.56f:Role(Slot(Local))==1?.44f:.32f;
            if(i>=0 && S.Get(i).kind==2 && S.Get(i).helper==0)factor*=.68f;
            if(i>=0 && S.convoy>0)factor=Mathf.Max(.62f,factor);
            if(S.eventKind==15 && S.storm>1 && !Witness(Local.transform.position))factor*=.78f;
            if(i>=0 && S.pact==i+1 && S.trouble>0)factor*=S.slow;
            if(S.Heist && Slot(Local)>=0){
                var r=S.Stats(Slot(Local));
                if(r.snared>0)factor*=.28f;
                else if(r.boost>0)factor*=1.62f;
                else if(S.Flame(Slot(Local))>=0)factor*=.81f;
            }
            if(Slot(Local)>=0 && S.Stats(Slot(Local)).fright>0)factor*=.56f;
            return factor;
        }
    }
    void Awake() { Instance=this; Application.runInBackground=true; Application.targetFrameRate=90; }
    void Start() {
        net.OnClientStopped+=Stopped;
        net.OnTransportFailure+=Failed;
        internet=!string.IsNullOrWhiteSpace(Application.cloudProjectId);
        SetupView();
        BootOptions();
        SmokeStart();
#if PARISH_QA
        OnlineProbe();
#endif
    }
    void Stopped(bool _) { if(!leaving && connecting) Failed(); }
    void Failed() {
        if(leaving)return;
        var reason=net.DisconnectReason;
        StartCoroutine(Leave(string.IsNullOrEmpty(reason)?(online?"Connection lost. Check the host and game version.":"Check the address, game version and LAN."):reason));
    }
    public override void OnDestroy() {
        if(net) {net.OnClientStopped-=Stopped; net.OnTransportFailure-=Failed;}
        Shader.SetGlobalFloat("_ParishMist",0);
        if(planner){planner.targetTexture=null;Destroy(planner.gameObject);}
        if(mapTexture){mapTexture.Release();Destroy(mapTexture);}
        StopVoice();DisposeJobs();DisposeCast(); FreeRoutes(); FreeOptions(); FreeWeather();
        if(Instance==this) Instance=null;
        if(heapMesh)Destroy(heapMesh);
        CloseExcavation();
        base.OnDestroy();
    }
    void Connect(bool host) {
        if(connecting || leaving) return;
        if(!host && (!System.Net.IPAddress.TryParse(address.Trim(),out var ip) || ip.AddressFamily!=System.Net.Sockets.AddressFamily.InterNetwork)) {
            Say("Enter an IPv4 address."); return;
        }
        online=false; // Match clients to the same scene, timing and cue set.
        var transport=net.GetComponent<UnityTransport>();
        ushort port=7777;
#if PARISH_QA
        var args=Environment.GetCommandLineArgs();
        port=7782;
        if(Array.IndexOf(args,"-callsSolo")>=0)port=(ushort)(Array.IndexOf(args,"-callsQuick")>=0?7812:7811);
        if(Array.IndexOf(args,"-calls")>=0)port=7810;
        if(Array.IndexOf(args,"-encore")>=0)port=7789;
        if(Array.IndexOf(args,"-tour")>=0)port=7788;
        if(Array.IndexOf(args,"-parishShots")>=0)port=7787;
        if(Array.IndexOf(args,"-three")>=0) port=7783;
        if(Array.IndexOf(args,"-four")>=0) port=7784;
        if(Array.IndexOf(args,"-relay")>=0)port=7791;
        if(Array.IndexOf(args,"-longNight")>=0)port=7792;
        if(Array.IndexOf(args,"-pact")>=0)port=7794;
        if(Array.IndexOf(args,"-pactSolo")>=0)port=7795;
        if(Array.IndexOf(args,"-heist")>=0)port=7796;
        if(Array.IndexOf(args,"-heistSolo")>=0)port=7797;
        if(Array.IndexOf(args,"-walkJobs")>=0)port=7804;
        if(JobsTrial)port=(ushort)(Array.IndexOf(args,"-heistSolo")>=0?7801:7800);
#endif
        transport.SetConnectionData(host?"127.0.0.1":address.Trim(),port,host?"0.0.0.0":null);
        StartCrew(host);
    }
    void StartCrew(bool host){
        net.NetworkConfig.ProtocolVersion=19;
#if !PARISH_QA
        PlayerPrefs.SetString("RiverhillName",nickname.Trim());
#endif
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
    public override void OnNetworkDespawn() { state.OnValueChanged-=Changed;StopVoice(); }
    void Changed(Shift prev,Shift now) {
#if PARISH_QA
        if(now.called>0 && now.called!=prev.called)Debug.Log("QA RECEIVED SIGN "+now.called);
        if(prev.called>0 && now.called==0)Debug.Log("QA SIGN CLEARED");
#endif
        if(now.phase==prev.phase && now.round==prev.round) return;
        jobUntil=0;
        picker=0;pointer=false;
        paused=typing=mapOpen=policies=confirmLeave=wardrobe=invite=false;
        ClearActs();ResetRelay();
        if(now.phase==Shift.Active){
            ClearMotion();ClearJobs();endCamera=touring=ledger=false;
        }
        Cursor.visible=now.phase!=Shift.Active;
        Cursor.lockState=Cursor.visible?CursorLockMode.None:CursorLockMode.Locked;
        if(now.phase==Shift.Active) noteUntil=0;
        if(now.phase==Shift.Waiting){ResetLight();CloseExcavation();NightAudio.Engine(false,0);if(graveEdge)graveEdge.enabled=false;if(callRoot)callRoot.SetActive(false);wasRiding=atDesk=false;registered=false; if(dolly)dolly.enabled=false; RenderSettings.fogDensity=originalFog;fogTarget=0;Shader.SetGlobalFloat("_ParishMist",0);}
    }
    void Begin() {
        if(!IsServer || S.phase==Shift.Active) return;
        departure.Value=0; readyMask.Value=requests.Value=0;
        borrowed.Value=0;
        for(int j=0;j<4;j++)Rack(j).Value=Vector4.zero;
        Array.Clear(nextAction,0,4);Array.Clear(oddReady,0,4);
        for(int i=0;i<3;i++) ResetBox(i);
        preShiftRoles=roles.Value;
        StartCalls();
        dawn.Value=0;
        state.Value=new Shift{phase=Shift.Active,round=S.round+1,level=Shift.YardMode};
        if(GameManager.Instance.CurrentState.Value==GameState.Lobby) GameManager.Instance.StartGameRpc();
        else ResetCrewRpc();
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void ResetCrewRpc() {
        if(!Local) return;
        int seat=Slot(Local);
        var cc=Local.GetComponent<CharacterController>(); cc.enabled=false;
        Local.transform.SetPositionAndRotation(Spawn(seat),Quaternion.identity);
        cc.enabled=true;
        Local.GetComponent<PlayerMovement>().ResetPosture();
    }
    public static Vector3 Spawn(int i)=>new((i-1.5f)*2,1.1f,-10);
    void ResetBox(int i) {
        var box=boxes[i]; box.Release();
        var body=box.GetComponent<Rigidbody>();
        body.isKinematic=false; body.linearVelocity=body.angularVelocity=Vector3.zero;
        body.isKinematic=true;body.position=Dock(i); body.rotation=Quaternion.identity;
        box.transform.SetPositionAndRotation(Dock(i),Quaternion.identity);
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
        if(S.Heist && (S.Flame(slot)>=0 || S.Stats(slot).snared>0))return ("",0);
        if(held<0 && S.Long){
            var field=FieldTarget(pos,slot,carry);
            if(field.Item2>=0)return field;
        }
        int role=Role(slot);
        float nearest=1;
        (string,int) best=("",0);
        void Offer(string action,int i,Vector3 point,float range=2.8f) {
            float d=Distance(pos,point)/range;
            if(d<nearest && Clear(pos,point)) {nearest=d; best=(action,i);}
        }
        if(!carry && held<0) {
            // Locking the lid is urgent even when the plot or another runner is closer.
            for(int j=0;j<3;j++)if(!S.Has(j,Shift.Buried|Shift.Sealed|Shift.Loose|Shift.Sleeping) &&
                Distance(pos,boxes[j].transform.position)<3.2f && Clear(pos,boxes[j].transform.position))return ("seal",j);
            if(Distance(pos,stops[S.errand])<3.5f && Clear(pos,stops[S.errand]))return ("supply",0);
            if(Distance(pos,stops[2])<3.5f)return ("equip",0);
            if(S.platform>0){
                int sign=PointedSign(player);
                if(sign>0)return ("rite"+sign,S.platform-1);
            }
            if(S.organ==0) Offer("organ",0,new Vector3(-3.4f,0,18.9f),2.6f);
            if(Distance(pos,new Vector3(4,0,-14))<2.7f) return ("equip",0);
            Offer("bell",0,bellPoint,2);
            if(S.bottles<3) Offer("refill",0,altarPoint,2.4f);
        }
        for(int i=0;i<3;i++) {
            if(S.Has(i,Shift.Buried|Shift.Sleeping)) continue;
            var box=boxes[i];
            Vector3 p=box.transform.position;
            if(carry) {
                if(S.platform==i+1 || S.Get(i).fill>0 || S.Heist && S.ActIndex!=Shift.Procession) continue;
                if(box.HeldBy.Value==Empty) Offer("pickup",i,p,3.2f);
                else if(S.Get(i).helper==0) Offer("assist",i,p);
                continue;
            }
            if(held>=0 && held!=i) continue;
            if(held<0 && S.Has(i,Shift.Loose) && S.Get(i).carrier==0 && Aimed(player,i))
                Offer("catch",i,Bones(i),role==3?5:Gear(slot)==3?4.2f:3.5f);
            if(!S.Has(i,Shift.Loose|Shift.Sealed)) Offer("seal",i,p,3.2f);
            if(!S.Heist && Distance(pos,stage)<4 && Clear(pos,stage) && S.Has(i,Shift.Sealed) && !S.Has(i,Shift.Blessed) && S.platform==0
                && Distance(p,stage)<2.3f && (held==i || box.HeldBy.Value==Empty)) return ("stage",i);
            if(!S.Has(i,Shift.Dug)) Offer("dig",i,Plot(i),3.2f);
            else if(Distance(Plot(i),p)<2.5f && (held==i || box.HeldBy.Value==Empty)
                && S.Has(i,Shift.Blessed) && S.Has(i,Shift.Sealed) && !S.Has(i,Shift.Loose))
                Offer("bury",i,Plot(i),3.8f);
        }
        return best;
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void UseRpc(int input,int ticket=0,int round=0,RpcParams rpc=default) {
        ulong id=rpc.Receive.SenderClientId;
        if(S.phase!=Shift.Active || Intro || !net.ConnectedClients.TryGetValue(id,out var client)) return;
        var player=client.PlayerObject;
        int slot=Slot(player);
        if(slot<0 || slot>=4 || Time.time<nextAction[slot] || input<0 || input>10) return;
        if(input!=8 || !S.Yard)return;
        nextAction[slot]=Time.time+.7f;
        PingRpc(player.transform.position+player.transform.forward*4,slot);
    }
    void Update() {
        if(leaving) return;
        if(connecting && !Local && Time.realtimeSinceStartup-connectAt>(online?40:18)) {Failed();return;}
        if(!IsSpawned) { MenuView(); NightAudio.UpdateMix("foyer",foyer.transform.position,S.phase==Shift.Waiting && IsSpawned); return; }
        if(concierge && concierge.activeSelf){concierge.SetActive(false);flame.enabled=false;}
        VoiceTick();ShowCast(S.phase==Shift.Waiting);
        if(S.phase==Shift.Waiting){ PerformKeys(); LobbyTick(); NightAudio.UpdateMix("foyer",foyer.transform.position,S.phase==Shift.Waiting && IsSpawned); return; }
        if(!Local || Slot(Local)<0) return;
        TickCalls(); CallView(); UpdateView(); Ambient();
        if(Intro)return;
        if(S.phase==Shift.Active){
            var p=Local.transform.position;
            if(p.y< -7 || Mathf.Abs(p.x)>502 || Mathf.Abs(p.z)>502){
                var motor=Local.GetComponent<CharacterController>();
                motor.enabled=false; Local.transform.position=Spawn(Slot(Local)); motor.enabled=true;
                Say("Back at the loading bay.");
            }
        }
        var k=Keyboard.current;
        if(k==null || S.phase!=Shift.Active) return;
        if(typing){
            if(k.escapeKey.wasPressedThisFrame){typing=false; chatInput="";}
            else if(k.enterKey.wasPressedThisFrame){if(chatInput.Trim().Length>0)ChatRpc(new Unity.Collections.FixedString128Bytes(chatInput.Trim()));typing=false;chatInput="";}
            return;
        }
        if(!DeskOpen && !paused && !mapOpen && PickerKeys(k))return;
        if(k.enterKey.wasPressedThisFrame && !paused){typing=true;return;}
        if(k.escapeKey.wasPressedThisFrame && confirmLeave){confirmLeave=false;return;}
        if(k.escapeKey.wasPressedThisFrame && mapOpen){mapOpen=false;return;}
        if(k.escapeKey.wasPressedThisFrame) Pause(!paused);
        if(paused)return;
        HandleCallKeys(k);
        if(DeskOpen || InCoach)return;
        PerformKeys();
        if(S.Yard){if(k.vKey.wasPressedThisFrame)UseRpc(8);return;}
        if(k.lKey.wasPressedThisFrame)lanternOn=!lanternOn;
        if(k.gKey.wasPressedThisFrame)GearRpc(-1);
        if(k.bKey.wasPressedThisFrame)GearRpc(4);
        if(Run.step!=Duty.Play)for(int j=0;j<4;j++)if(k[(Key)((int)Key.Digit1+j)].wasPressedThisFrame)SelectTool(j);
        if(k.vKey.wasPressedThisFrame)UseRpc(8);
    }
    void Pause(bool value) {
        policies=mapOpen=false;paused=value; Cursor.visible=value;
        Cursor.lockState=value?CursorLockMode.None:CursorLockMode.Locked;
    }
    void Say(string text) {note=text; noteUntil=Time.time+2.8f;}
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void CueRpc(string cue,int i) {
        var loc=cue=="dig"||cue=="bury"||cue=="shovel"||cue=="fill"?Plot(i):cue=="bell"?bellPoint:cue=="catch"?Bones(i):boxes[i].transform.position;
        if(cue=="verse" || cue=="mistake" || cue=="bless") loc=altarPoint;
        if(cue is "shovel" or "fill" or "dig" or "bury")StartCoroutine(SoilStrike(loc,cue,S.round));
        else Effect(cue switch {"locked"=>"seal","answer"=>"candle","grumble"=>"guest","shovel" or "fill"=>"dig","place"=>"pickup","stage"=>"seal","verse"=>"click","guard"=>"bless","call"=>"paper","mistake"=>"mistake",_=>cue},loc);
        if(cue=="start"){
            NightAudio.Play("bell");
            for(int j=0;j<3;j++) for(int k=0;k<6;k++) tracks[j,k]=Vector3.zero;
        }
        if(cue=="bless") NightAudio.Play("bell");
        if(cue=="witness") NightAudio.At(S.suspicion>70?"panic":"guest",stage+Vector3.up);
        string id=names[i];
        Say(cue switch {
            "escape" => id+" is taking a walk. Catch the skeleton!",
            "rattle" => "Lids about to shake. Keep a steady grip!",
            "catch" => id+" caught! Return to the matching coffin.",
            "bell" => "Runners frozen. The dancer loves this song!",
            "water" => "Stunned! Cast the net now.",
            "bury" => id+" has finally clocked out.",
            "bless" => id+" blessed. Carry to the matching plot.",
            "seal" => id+" secured. Take it inside the chapel.",
            "dig" => "Plot "+id+" is ready.",
            "pickup" => "Carrying "+id+"  /  "+CarryKey+" to drop",
            "drop" => "Mind the toes!",
            "fill" => "Hold the action key to cover the coffin.",
            "mist" => "Fog rolling in. Use L to track footprints.",
            "rain" => "Muddy paths ahead. Watch your speed.",
            "waltz" => "The organ is about to play!",
            "dance" => "The dancer is on the loose!",
            "thief" => "The thief took water! Catch them to recover it.",
            "witness" => "The guests saw a skeleton!",
            "organ" => "Organ playing. Keep the dancer away!",
            "supply" => "Shipment collected. Supplies restored.",
            "start" => S.Heist?"Round up the three runaways.":"Midnight! All three clients have escaped.",
            "locked" => id+" secured.",
            "place" => "Close the lid before they get out!",
            "stage" => "Read the book. Follow the highlighted sign.",
            "answer" => "The choir answered from across the village.",
            "grumble" => "The passenger settled down. Suspicion rose by 6.",
            "mistake" => "Wrong sign! Check the book and recover the last verse.",
            "wind" => "Cold wind approaching! Finish the rite.",
            "guard" => "Sanctuary saved the rite. Keep going.",
            "call" => "The reader has called the next sign.",
            "blackout" => "A cold wind! Repeat the last sign.",
            "speech" => "Heads bowed. Make it quick!",
            "refill" => "Three splashes ready.",
            "assist" => "Two on the handles. Walk together.",
            "shovel" => "Keep holding "+Interact+" to dig.",
            "warning" => "Lid rattling! Stop and steady the coffin.",
            _ => ""
        });
    }
    partial void SetupView();
    partial void UpdateView();
    partial void Effect(string cue,Vector3 point);
    partial void SmokeStart();
}



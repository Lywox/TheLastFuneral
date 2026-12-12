using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public partial class Funeral
{
    // Only the server may change the roster. Each nibble stores a seat's request.
    readonly NetworkVariable<int> readyMask=new(), requests=new();
    readonly NetworkVariable<double> departure=new();
    readonly NetworkVariable<FixedString64Bytes> nameA=new(), nameB=new(), nameC=new(), nameD=new();
    NetworkVariable<FixedString64Bytes> NameAt(int seat)=>seat switch {0=>nameA,1=>nameB,2=>nameC,_=>nameD};
    public bool LobbyOpen=>S.phase==Shift.Waiting;
    string nickname="";
    bool registered;
    int addressIndex;
    readonly ulong[] occupants={Empty,Empty,Empty,Empty};
    string Worker(int seat){
        var name=NameAt(seat).Value;
        return name.Length==0?"Player "+(seat+1):name.ToString();
    }
    bool Ready(int seat)=>(readyMask.Value & (1<<seat))!=0;
    int Request(int seat)=>((requests.Value>>(seat*4))&15)-1;
    int OwnerOf(int job){
        for(int i=0;i<4;i++) if(Role(i)==job)return i;
        return -1;
    }
    int LobbySeat(RpcParams rpc){
        if(S.phase!=Shift.Waiting || !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client))return -1;
        int i=Slot(client.PlayerObject);
        if(i<0 || i>=4)return -1;
        RefreshRoster();
        return i;
    }
    void RefreshRoster(){
        for(int i=0;i<4;i++){
            var actor=Seat(i);
            ulong id=actor?actor.OwnerClientId:Empty;
            if(id==occupants[i])continue;
            occupants[i]=id;
            NameAt(i).Value=default;
            colours.Value&=~(3<<(i*2));
            // A new group should explicitly confirm the start again.
            readyMask.Value=requests.Value=0;
            departure.Value=0;
        }
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void RegisterRpc(FixedString64Bytes label,RpcParams rpc=default){
        int seat=LobbySeat(rpc);if(seat<0)return;
        var s=label.ToString().Trim();
        if(s.Length>14)return;
        foreach(char ch in s)if(char.IsControl(ch) || ch=='<' || ch=='>')return;
        NameAt(seat).Value=new FixedString64Bytes(s);
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void JobRpc(int job,RpcParams rpc=default){
        int seat=LobbySeat(rpc);
        if(seat<0 || job<0 || job>3)return;
        int other=OwnerOf(job);
        if(other<0 || (other!=seat && Ready(other)))return;
        int shift=seat*4;
        if(other==seat || Request(seat)==other){
            requests.Value&=~(15<<shift);
            return;
        }
        if(Seat(other) && Request(other)!=seat){
            requests.Value=(requests.Value & ~(15<<shift)) | ((other+1)<<shift);
            readyMask.Value&=~(1<<seat);
            departure.Value=0;
            return;
        }
        // Roles always form a permutation, including the previews of empty seats.
        int a=seat*2,b=other*2;
        roles.Value=(roles.Value & ~((3<<a)|(3<<b))) | (job<<a) | (Role(seat)<<b);
        readyMask.Value&=~((1<<seat)|(1<<other));
        departure.Value=0;
        requests.Value=0;
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void ReadyRpc(bool value,RpcParams rpc=default){
        int seat=LobbySeat(rpc); if(seat<0)return;
        if(value)readyMask.Value|=1<<seat;
        else {readyMask.Value&=~(1<<seat); departure.Value=0;}
        for(int i=0;i<4;i++) if(i==seat || Request(i)==seat)requests.Value&=~(15<<(4*i));
    }
    void LobbyTick(){
        if(!registered && Local && Slot(Local)>=0){
            registered=true;
            RegisterRpc(new FixedString64Bytes(nickname.Trim()));
            DressRpc(look);
        }
        if(!IsServer)return;
        RefreshRoster();
        int crew=0,mask=0;
        for(int i=0;i<4;i++)if(occupants[i]!=Empty){crew++;mask|=1<<i;}
        if(crew<2 || crew!=net.ConnectedClients.Count || readyMask.Value!=mask){
            departure.Value=0;
            return;
        }
        if(departure.Value==0)departure.Value=net.ServerTime.Time+3;
        else if(net.ServerTime.Time>=departure.Value)Begin();
    }
    void ReturnToLobby(){
        if(!IsServer || S.phase==Shift.Active)return;
        readyMask.Value=requests.Value=0;
        departure.Value=0;
        state.Value=new Shift{round=S.round};
    }

    // The portrait camera only sees this small stage, above the playable map.
    Camera portrait;
    RenderTexture lineup;
    readonly Transform[] cast=new Transform[4];
    void ShowCast(bool visible){
        if(Application.isBatchMode)return;
        if(!visible){
            if(portrait)portrait.gameObject.SetActive(false);
            return;
        }
        if(!portrait){
            var root=new GameObject("Riverhill casting stage");
            portrait=root.AddComponent<Camera>();
            root.transform.position=new Vector3(0,81,0);
            portrait.orthographic=true; portrait.orthographicSize=1.14f;
            portrait.nearClipPlane=.1f; portrait.farClipPlane=7;
            portrait.clearFlags=CameraClearFlags.SolidColor;
            portrait.backgroundColor=new Color(.076f,.137f,.193f);
            lineup=new RenderTexture(1600,400,24){name="Crew portraits"};
            portrait.targetTexture=lineup; portrait.aspect=4;
            for(int i=0;i<4;i++){
                cast[i]=Undertaking.Make(models[i]).transform;
                cast[i].SetParent(root.transform,false);
                if(roleTools!=null && roleTools.Length==4){
                    var tool=Prop(roleTools[i],Undertaking.Grip(cast[i].gameObject),Vector3.zero);
                    tool.transform.localRotation=Quaternion.Euler(i==0?-58:0,0,-16);
                    tool.transform.localScale=Vector3.one*(i>=2?.73f:1);
                }
                var key=new GameObject("Portrait lantern").AddComponent<Light>();
                key.transform.SetParent(root.transform,false);
                key.transform.localPosition=new Vector3((i-1.5f)*2.28f-.45f,.65f,2.65f);
                key.range=3.4f; key.intensity=3.7f; key.color=new Color(1,.79f,.57f);
            }
        }
        portrait.gameObject.SetActive(true);
        for(int i=0;i<4;i++){
            float t=Time.time*1.65f+i;
            var model=cast[Role(i)];
            int shade=Seat(i)?Look(i):0;
            int role=Role(i);
            if(castLooks[role]!=shade){
                Wear(model.gameObject,role,shade);castLooks[role]=shade;
            }
            Undertaking.Pose(model.gameObject,Ready(i) && t%10<1.8f?"wave":"idle",t);
            model.localPosition=new Vector3((i-1.5f)*2.28f,-.92f+.014f*Mathf.Sin(t),4);
            model.localRotation=Quaternion.Euler(0,180+(i-1.5f)*6+Mathf.Sin(t)*4,1.2f*Mathf.Sin(t));
        }
    }
    void DisposeCast(){
        if(portrait){portrait.targetTexture=null; Destroy(portrait.gameObject);}
        if(lineup){lineup.Release();Destroy(lineup);}
    }

    static readonly string[] duties={"Read the ritual book","Carry and seal coffins","Prepare the graves","Net the runaways"};
    void LobbyPanel(){
        int mine=Slot(Local), count=CrewCount(), ready=0;
        float x=(width-992)/2;
        RectFill(0,-720,width,2160,new Color(.015f,.03f,.05f,.73f));
        Tailor(mine,x+262);
        Text(x,36,254,60,"Crew lobby",38,Chalk,false,true);
        Text(x,105,490,26,count+" / 4 on duty",16,Dim);
        RectFill(x+524,31,468,100,Ink);
        var ips=IsServer?lan.Split(new[]{"   /   "},System.StringSplitOptions.RemoveEmptyEntries):new[]{address};
#if PARISH_QA
        ips=new[]{"127.0.0.1"};
#endif
        bool valid=ips.Length>0 && System.Net.IPAddress.TryParse(ips[addressIndex%ips.Length],out _);
        string host=valid?ips[addressIndex%ips.Length]:"No LAN address";
        Text(x+543,40,417,25,"INVITE FRIENDS    /    Share the host IPv4 on your LAN",14,Brass);
        Text(x+543,72,198,44,host,19,Chalk);
        if(ips.Length>1 && Button(x+738,72,81,"Next"))addressIndex=(addressIndex+1)%ips.Length;
        if(valid && Button(x+830,72,144,"Copy IP")){
            GUIUtility.systemCopyBuffer=host; Say("Copied. Share this address on your LAN.");
        }
        const float top=154;
        if(lineup)GUI.DrawTexture(new Rect(x,top+55,992,248),lineup);
        for(int i=0;i<4;i++){
            float left=x+248*i;
            bool here=Seat(i), self=mine==i, ok=here && Ready(i);
            if(ok)ready++;
            int job=Role(i);
            Color accent=ok?Teal:self?Brass:Dim;
            RectFill(left,top,248,55,Ink);
            RectFill(left,top,248,3,here?accent:Glass);
            Text(left,top+6,248,25,here?Worker(i):"Open seat",18,here?Chalk:Dim,true,true);
            Text(left,top+30,248,20,here?(i==0?"HOST":"CREW "+(i+1))+(self?"   /   YOU":""):"WAITING FOR FRIEND",12,accent,true);
            if(!here)RectFill(left,top+55,248,248,new Color(.03f,.06f,.09f,.64f));
            RectFill(left,top+303,248,119,Ink);
            Text(left,top+306,248,33,jobs[job],21,Chalk,true,true);
            Text(left,top+338,248,24,duties[job],15,Dim,true);
            if(self || !here || !ok){
                string label=self?(ok?"Ready":"Your role"):!here?"Choose role":Request(i)==mine?"Accept swap":Request(mine)==i?"Cancel swap":"Ask to swap";
                if(!self && Button(left+14,top+367,220,label,Request(i)==mine))JobRpc(job);
                if(self)Text(left,top+367,248,44,label,17,accent,true);
            }else Text(left,top+367,248,44,"READY",17,Teal,true);
            if(i!=0)RectFill(left-2,top,4,422,Ink);
        }
        RectFill(x,595,992,97,Ink);
        if(Button(x+16,621,119,"Leave"))StartCoroutine(Leave());
        string status=count<2?"Waiting for a friend   /   LAN only":ready+" of "+count+" ready";
        if(departure.Value>0)status="Shift begins in "+Mathf.Max(1,Mathf.CeilToInt((float)(departure.Value-net.ServerTime.Time)));
        if(noteUntil>Time.time)status=note;
        Text(x+151,613,331,30,status,16,Teal);
        string mode=modes[difficulty.Value]+"   "+(limits[difficulty.Value]/60)+" min";
        if(IsServer && departure.Value==0){
            if(Button(x+487,621,220,mode+"   ›")){
                difficulty.Value=(difficulty.Value+1)%modes.Length;
                readyMask.Value=0;
            }
        }else Text(x+487,621,220,44,mode,17,Brass,true);
        Text(x+151,643,334,28,"Everyone must be ready to begin.",14,Dim);
        if(IsServer && count==1){
            if(Button(x+725,621,247,"Practise alone") && net.ConnectedClients.Count==1) Begin();
        } else if(Button(x+725,621,247,Ready(mine)?"Cancel ready":"Ready",!Ready(mine)))ReadyRpc(!Ready(mine));
    }

    // A local LAN address book. Never synchronize private contacts to the crew.
    [System.Serializable] class Contact {
        public string alias,ip;
    }
    [System.Serializable] class AddressBook {
        public System.Collections.Generic.List<Contact> entries=new();
    }
    AddressBook friends=new();
    int first;
    string alias="",friendIP="",feedback="";
#if PARISH_QA
    const string FriendsKey="Riverhill.TestContacts";
#else
    const string FriendsKey="Riverhill.LanFriends";
#endif
    void LoadFriends(){
        if(PlayerPrefs.HasKey(FriendsKey))
            friends=JsonUtility.FromJson<AddressBook>(PlayerPrefs.GetString(FriendsKey))??new AddressBook();
    }
    void SaveFriends(){
        PlayerPrefs.SetString(FriendsKey,JsonUtility.ToJson(friends));
        PlayerPrefs.Save();
    }
    void AddFriend(){
            string label=alias.Trim(),ip=friendIP.Trim();
            if(label.Length==0)feedback="Enter a name for this friend.";
            else if(ip.Split('.').Length!=4 || !System.Net.IPAddress.TryParse(ip,out var parsed) ||
                parsed.AddressFamily!=System.Net.Sockets.AddressFamily.InterNetwork ||
                parsed.GetAddressBytes()[0] is 0 or >=224) feedback="Enter a valid IPv4 address.";
            else{
                friends.entries.RemoveAll(f=>string.Equals(f.alias,label,System.StringComparison.OrdinalIgnoreCase));
                friends.entries.Insert(0,new Contact{alias=label,ip=parsed.ToString()});
                SaveFriends(); first=0; alias=friendIP=""; feedback="Saved on this PC.";
            }
    }
    void FriendBook(){
        float x=width-506;
        RectFill(x,42,468,636,Ink);
        RectFill(x,42,468,3,Brass);
        x+=26;
        Text(x,62,358,48,"Friends",33,Chalk,false,true);
        if(Button(x+347,65,68,"Hide"))contacts=false;
        Text(x,119,420,51,"Playing on the same LAN? Ask your friend to create\na lobby and send you the IP shown there.",16,Dim);
        Text(x,185,170,23,"Friend’s name",15,Brass);
        Text(x+180,185,220,23,"Friend’s IPv4 address",15,Brass);
        RectFill(x,214,167,44,Glass); RectFill(x+180,214,235,44,Glass);
        textStyle.fontSize=17; textStyle.normal.textColor=Chalk;
        textStyle.alignment=TextAnchor.MiddleLeft;
        alias=GUI.TextField(new Rect(x+10,214,147,44),alias,14,textStyle);
        friendIP=GUI.TextField(new Rect(x+190,214,215,44),friendIP,15,textStyle);
        if(Button(x,272,415,"Add Friend",true)){
            AddFriend();
        }
        Text(x,321,413,30,feedback,14,Teal);
        RectFill(x,359,415,1,Brass);
        Text(x,371,400,32,"SAVED FRIENDS    /    "+friends.entries.Count,14,Brass);
        if(friends.entries.Count==0)Text(x,412,410,52,"Saved friends appear here. Choose Join when\nyour friend is hosting.",16,Dim);
        for(int i=first;i<Mathf.Min(first+3,friends.entries.Count);i++){
            var f=friends.entries[i]; float y=410+62*(i-first);
            Text(x,y,202,25,f.alias,17,Chalk);
            Text(x,y+25,202,20,f.ip,14,Dim);
            if(Button(x+207,y+2,96,"Join")){ address=f.ip; Connect(false); }
            if(Button(x+311,y+2,104,"Remove")){
                friends.entries.RemoveAt(i); SaveFriends(); feedback="Friend removed.";
                if(first>=friends.entries.Count)first=Mathf.Max(0,first-3);
                break;
            }
        }
        if(first>0 && Button(x,610,110,"Previous"))first-=3;
        if(first+3<friends.entries.Count && Button(x+305,610,110,"Next"))first+=3;
    }
}

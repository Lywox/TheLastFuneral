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
    const int Porter=2;
    const int Shovel=2;
    int preShiftRoles;

    void SwapRoles(int first,int second){
        int a=first*2,b=second*2;
        roles.Value=(roles.Value & ~((3<<a)|(3<<b))) | (Role(second)<<a) | (Role(first)<<b);
    }

    static int DutyOwner(Duty step)=>step switch{
        Duty.Find or Duty.Catch=>3,
        Duty.Play or Duty.Committal=>0,
        Duty.Out or Duty.Back or Duty.Strap=>1,
        _=>Porter
    };
    // In a short crew a deliberate handover is possible only into an unoccupied role.
    bool Vacant(CallSheet c)=>!c.Desk && !Seat(OwnerOf(JobFor(c)));
    void CoverVacancy(CallSheet c){
        if(!IsServer || !OnDuty || !Vacant(c) || !Seat(0) || c.friend!=0 || c.Carrying(0))return;
        int job=JobFor(c);
        SwapRoles(0,OwnerOf(job));
        borrowed.Value=0;
        Say("Now on duty   /   "+jobs[job]);
    }

    bool MayEquip(int seat,int gear)=>!S.Yard || gear==Role(seat);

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
            occupants[i]=id; listeners.Value&=~(1<<i);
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
        SwapRoles(seat,other);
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
        if(Cursor.lockState!=CursorLockMode.None)Cursor.lockState=CursorLockMode.None;
        if(!Cursor.visible)Cursor.visible=true;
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
        if(!IsServer || S.phase==Shift.Active && !S.Yard)return;
        readyMask.Value=requests.Value=0;
        departure.Value=0;
        if(S.Yard && S.phase==Shift.Active){
            roles.Value=preShiftRoles;
            borrowed.Value=0;
        }
        state.Value=new Shift{round=S.round};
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
        Panel(x,42,468,636);
        x+=26;
        Text(x,62,358,48,"Friends",33,Chalk,false,true);
        if(Button(x+347,65,68,"Hide"))contacts=false;
        Text(x,119,420,51,"Ask your friend to open Invite friends in their lobby\nand share the local address with you.",16,Dim);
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

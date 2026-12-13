using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    readonly NetworkVariable<double> dawn=new();
    bool Intro=>IsSpawned && S.phase==Shift.Active && dawn.Value>net.ServerTime.Time;
    readonly string[] gesture={"idle","idle","idle","idle"};
    readonly float[] gestureEnd=new float[4], chatAfter=new float[4], footAt=new float[4];
    readonly Vector3[] footLast=new Vector3[4];
    readonly NetworkVariable<Vector4> rackA=new(), rackB=new(), rackC=new(), rackD=new();
    readonly GameObject[] groundTools=new GameObject[4];
    NetworkVariable<Vector4> Rack(int i)=>i==0?rackA:i==1?rackB:i==2?rackC:rackD;
    static readonly string[] gearNames={"Book","Lantern","Shovel","Net"};
    static readonly string[] signNames={"","Left candles","Holy water","Right candles","Ring bell"};
    static readonly Vector3[] signs={Vector3.zero,new(-.55f,1.25f,19.45f),new(.39f,1.28f,19.155f),new(.55f,1.25f,19.45f),new(3.35f,1.6f,18.9f)};
    int PointedSign(NetworkObject player){
        var pos=player.transform.position;
        if(Distance(pos,stage)>4 || !Clear(pos,stage))return 0;
        float score=.96f;
        int choice=0;
        for(int j=1;j<=4;j++){
            Vector3 aim=signs[j]-pos; aim.y=0;
            if(aim.magnitude>4.8f || !Clear(pos,signs[j]))continue;
            float weight=Vector3.Dot(aim.normalized,player.transform.forward);
            if(weight>score){score=weight;choice=j;}
        }
        return choice;
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void SkipRpc(RpcParams rpc=default){
        if(!Intro || !net.ConnectedClients.ContainsKey(rpc.Receive.SenderClientId))return;
        dawn.Value=0;nextTick=Time.timeAsDouble+1;
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void GearRpc(int gear,RpcParams rpc=default){
        if(S.Yard || S.phase!=Shift.Active || Intro || gear< -1 || gear>4 || !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client))return;
        var actor=client.PlayerObject;
        int seat=Slot(actor);
        if(seat<0 || S.Heist && (S.Flame(seat)>=0 || !S.CanRun(seat)) || Held(actor.OwnerClientId)>=0 || S.Carry(seat)>=0 || nextAction[seat]>Time.time)return;
        if(!MayEquip(seat,gear))return;
        var pos=actor.transform.position;
        if(gear==-1){
            if(S.Yard && Gear(seat)==Shovel)return;
            if(Rack(seat).Value.w>0)return;
            var p=pos+actor.transform.forward*1.35f;
            if(!Clear(pos,p))return;
            Rack(seat).Value=new Vector4(p.x,Churchyard.FloorHeight(p)+.17f,p.z,Gear(seat)+1);
            gear=Role(seat);
        }else if(gear==4){
            int found=-1;
            for(int i=0;i<4;i++){
                var v=Rack(i).Value;
                if(v.w>0 && MayEquip(seat,(int)v.w-1) && Distance(pos,v)<2.35f && Clear(pos,v)){found=i;gear=(int)v.w-1;break;}
            }
            if(found<0)return;
            Rack(found).Value=Vector4.zero;
        }
        nextAction[seat]=Time.time+.2f;
        borrowed.Value=(borrowed.Value & ~(7<<(seat*3))) | ((gear+1)<<(seat*3));
    }
    int[] lastOnGround={-1,-1,-1,-1};
    void GroundGear(){
        for(int i=0;i<4;i++){
            Vector4 item=Rack(i).Value;
            int key=(int)item.w-1;
            if(key==lastOnGround[i])continue;
            if(groundTools[i]) Destroy(groundTools[i]);
            lastOnGround[i]=key;
            if(key<0)continue;
            var root=Prop(roleTools[key],null,item);
            root.transform.rotation=Quaternion.Euler(83,i*53,0);
            groundTools[i]=root;
        }
    }
    string chatInput="",line="",previous="";
    bool typing;
    float chatUntil;
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void ChatRpc(FixedString128Bytes msg,RpcParams rpc=default){
        if(S.phase!=Shift.Active || !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client))return;
        int slot=Slot(client.PlayerObject); if(slot<0 || chatAfter[slot]>Time.time)return;
        string t=msg.ToString().Trim();
        if(t.Length==0 || t.Length>40)return;
        foreach(char ch in t)if(char.IsControl(ch) || ch=='<' || ch=='>')return;
        chatAfter[slot]=Time.time+.65f; HearRpc(slot,msg);
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void HearRpc(int seat,FixedString128Bytes msg){
        previous=Time.time<chatUntil?line:"";line=Worker(seat)+"   "+msg; chatUntil=Time.time+7;
        NightAudio.Play("paper");
    }
    void ChatBox(){
        if(typing || Time.time<chatUntil){
            RectFill(24,176,520,typing?94:60,Ink);
            Text(34,181,500,24,previous,14,Dim);
            Text(34,205,500,24,line,15,Chalk);
            if(typing){
                textStyle.normal.textColor=Teal;
                GUI.SetNextControlName("Message");
                chatInput=GUI.TextField(new Rect(34,232,490,30),chatInput,40,textStyle);
                GUI.FocusControl("Message");
            }
        }
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void ActionRpc(int slot,string cue,int index){
        StartMotion(slot,cue,index);
        gesture[slot]=cue switch {
            "catch"=>"net","water" or "refill"=>"water","dig" or "shovel" or "fill" or "bury"=>"dig",
            "bell"=>"bell","speech" or "organ"=>"wave","verse" or "bless" or "stage"=>"book",_=>"carry"
        };
        gestureEnd[slot]=Time.time+.62f;
        var actor=Seat(slot);
        if(!actor)return;
        var p=actor.transform.position;
        switch(cue){
            case "verse": NightAudio.At("candle",altarPoint+Vector3.up);break;
            case "catch": NightAudio.At("net",p);break;
            case "seal": NightAudio.At("lock",p);break;
            case "speech":case "organ": NightAudio.At(cue,p);break;
        }
    }
    void Ambient(){
        GroundGear();
        if(Application.isBatchMode)return;
        var pos=Local.transform.position;
        bool indoors=Witness(pos) || pos.y<0 || (Mathf.Abs(pos.z+22)<4 && Mathf.Abs(pos.x)>17 && Mathf.Abs(pos.x)<35);
        if(OnDuty)foreach(var h in Dispatch.Homes)
            if(Mathf.Abs(pos.x-h.x)<7 && Mathf.Abs(pos.z-h.z)<6){indoors=true;break;}
        Weather(pos,indoors);
        bool chase=S.Heist && S.pursuit!=0;
        for(int j=0;j<3;j++)if(S.Has(j,Shift.Loose) && S.Get(j).carrier==0 && Distance(pos,Bones(j))<5)chase=true;
        string mood=S.phase==Shift.Won?"win":S.phase!=Shift.Active?"lose":S.dance>0 || S.suspicion>75?"chaos":S.platform>0?"ceremony":chase?"chase":S.suspicion>40?"suspense":"waltz";
        if(OnDuty)mood=Run.step switch{Duty.Catch=>"chase",Duty.Back=>"suspense",Duty.Play or Duty.Grave or Duty.Lower or Duty.Committal=>"ceremony",Duty.Receipt=>"win",_=>"waltz"};
        NightAudio.UpdateMix(mood,pos,indoors);
        for(int seat=0;seat<4;seat++){
            var actor=Seat(seat);if(!actor)continue;
            var p=actor.transform.position;
            if(!Run.Riding(seat) && Time.time>=footAt[seat] && Distance(p,footLast[seat])>.95f){
                footAt[seat]=Time.time+.27f;
                footLast[seat]=p;
                NightAudio.At(Witness(p) || (p.z< -37 && Mathf.Abs(p.x)<3)?"stepWood":Mathf.Abs(p.x)<2 || Mathf.Abs(p.z)<2 || p.y<0?"stepStone":"stepMud",p);
            }
        }
    }
    int savings, reputation, wins,finished;
    void FinishBook(Shift now){
        if(finished==now.round)return;
        finished=now.round;
        savings+=now.Bonus+now.Total*25+now.deliveries*15+(now.phase==Shift.Won?60:0);
        reputation=Mathf.Clamp(reputation+(now.phase==Shift.Won?10:-4),0,100);
        if(now.phase==Shift.Won)wins++;
#if !PARISH_QA
        PlayerPrefs.SetInt("CompanyFunds",savings); PlayerPrefs.SetInt("Reputation",reputation);
        PlayerPrefs.SetInt("CompanyWins",wins);PlayerPrefs.Save();
#endif
    }
    void Awards(){
        float x=width/2+5;
        Panel(x,85,528,534);
        Text(x+26,107,440,48,"The payroll",31,Chalk,false,true);
        Text(x+26,162,456,30,$"Company funds  {savings}     •     Reputation  {reputation}     •     Wins  {wins}",16,Teal);
        int y=206;
        for(int j=0;j<4;j++){
            if(!Seat(j))continue;
            var r=S.Stats(j);
            string award=r.saves>0?(S.Heist?"Lifesaver":"Stowaway Wrangler"):r.lamps>=2?"Keeper of the Flame":r.errors>=2?"Worst Priest of the Month":r.dropped>=2?"Professional Coffin Dropper":r.paired>5?"Partner of the Night":r.caught>=2?"Certified Skeleton Hunter":r.dug>=2?"Fastest Gravedigger":r.rituals>0?"Ritual Reader":r.supplied>0?"Quartermaster":r.distracted>0?"Guest Relations":r.buried>0?"Last Responder":"On duty";
            Text(x+26,y,455,25,Worker(j)+"    /    "+award,16,Brass);
            Text(x+26,y+25,455,23,$"Caught {r.caught}    Carried {r.carried}    Drops {r.dropped}    Rituals {r.rituals}    Errors {r.errors}",14,Chalk);
            Text(x+26,y+47,455,22,$"Dug {r.dug}    Buried {r.buried}    Speeches {r.distracted}    Supplies {r.supplied}    Carry {r.seconds}s",14,Dim);
            Text(x+26,y+69,455,20,$"Skills {r.skills}   Passes {r.passes}   Jobs {r.errands}   Lights {r.lamps}   Saves {r.saves}   Replies {r.answers}",14,Teal);
            y+=97;
        }
    }
}

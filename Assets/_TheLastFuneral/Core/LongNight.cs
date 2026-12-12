using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral
{
    const string Recall="recall",Collect="light",Deliver="deliver",Tune="tune",Toll="toll",Return="return";
    static readonly string[] chapters={"Midnight","Lost names","Home fires","Last toll"};
    int Chapter=>S.LastCall?3:S.watch;
    void PrepareWatch(ref Shift s){
        DealRoute(ref s);
        s.nextEvent=55-s.watch*9;
        int wish=Random.Range(0,3);
        for(int i=0;i<3;i++){
            var v=s.Get(i);
            v.wish=(wish+i)%3;
            v.kind=s.watch==0?(i==1?1:0):s.watch==1?new[]{3,1,4}[i]:new[]{2,1,5}[i];
            v.plot=s.PlotIndex(s.watch,i);
            v.melody=Random.Range(0,Orders.Length);
            s.Set(i,v);
            ResetBox(i);
            MoveBone(i,new Vector3((i-1)*5,0,i==1?2:-1));
            lastLead[i]=lastHelp[i]=lastFacing[i]=Vector3.zero;
        }
    }
    int FieldAt(int stop){
        if(!S.Long || S.watch==0)return -1;
        for(int i=0;i<3;i++)if(S.Site(i)==stop &&
           (S.LastCall?S.Get(i).tuned<2:S.Has(i,Shift.Sleeping) && S.Get(i).courier==0))return i;
        return -1;
    }
    string FieldName=>S.LastCall?"Bell":S.watch==1?"Echo":"Flame";
    (string,int) FieldTarget(Vector3 p,int slot,bool carry){
        if(!S.Long || S.watch==0)return ("",-1);
        bool Reach(Vector3 q)=>Distance(p,q)<3.15f && Clear(p,q);
        int lamp=S.Flame(slot);
        if(lamp>=0){
            if(carry)return (Return,lamp);
            return Reach(Plot(lamp))?(Deliver,lamp):("",lamp);
        }
        if(carry)return ("",-1);
        if(S.LastCall && S.Bells==3 && Reach(bellPoint))return (Toll,0);
        for(int i=0;i<3;i++){
            int site=S.Site(i);
            if(FieldAt(site)==i && Reach(stops[site]))return (S.LastCall?Tune:S.watch==1?Recall:Collect,i);
        }
        return ("",-1);
    }
    static bool FieldAction(string cue)=>cue is Recall or Collect or Deliver or Tune or Toll or Return;

    // Send what the player saw. Never reinterpret a delayed tower tap as a different action.
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void FieldRpc(int index,string action,int digit,RpcParams rpc=default){
        ulong id=rpc.Receive.SenderClientId;
        if(S.phase!=Shift.Active || !S.Long || Intro || !FieldAction(action) ||
           !net.ConnectedClients.TryGetValue(id,out var client) || !client.PlayerObject)return;
        var actor=client.PlayerObject;
        int seat=Slot(actor);
        if(seat<0 || seat>3 || Held(id)>=0 || S.Carry(seat)>=0 || Time.time<nextAction[seat] ||
           (action!=Recall && digit!=0) || FieldTarget(actor.transform.position,seat,action==Return)!=(action,index))return;
        int i=index;
        var s=S;
        var v=s.Get(i);
        double now=net.ServerTime.Time;
        string cue=action;
        nextAction[seat]=Time.time+.22f;
        switch(action){
            case Recall:
                if(!s.Remember(i,digit,now,Orders[v.melody][v.notes]))return;
                if(!s.Has(i,Shift.Sleeping))MoveBone(i,stops[s.Site(i)]);
                else cue=digit==0?"listen":s.Get(i).notes==0?"retry":"note";
                break;
            case Collect:
                if(!s.TakeLight(i,seat))return;
                break;
            case Return:
                s.ReturnLight(i);break;
            case Deliver:
                if(!s.DeliverLight(i,seat))return;
                MoveBone(i,Plot(i));break;
            case Tune:
                if(!s.Strike(i,now))cue="miss";
                else if(s.Get(i).tuned==1)cue="chime";
                break;
            case Toll:
                if(!s.Toll())return;
                break;
        }
        if(cue is Recall or Deliver or Tune or Toll)s.Credit(seat,"field");
        state.Value=s;
        FieldSoundRpc(seat,cue,i,actor.transform.position);
        if(s.phase==Shift.Won)CueRpc("win",0);
        if(s.phase==Shift.Exposed)CueRpc("lose",0);
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void FieldSoundRpc(int seat,string cue,int i,Vector3 here){
        bool quiet=cue is "note" or "listen" or "retry" or "miss";
        if(quiet && (!Local || Slot(Local)!=seat))return;
        string id=((char)('A'+i)).ToString();
        string sound=cue switch{
            Recall or Deliver or Tune or Toll or "chime"=>"bell",
            "miss" or "retry"=>"back", "note"=>"click",Collect=>"candle",_=>"paper"
        };
        if(quiet)NightAudio.Play(sound);else NightAudio.At(sound,here);
        if(cue is Recall or Deliver or Tune)Effect("bless",here);
        string message=cue switch{
            Recall or Deliver=>id+" is awake! Catch before the stun wears off.",
            Collect=>Worker(seat)+" has the flame for plot "+id+".",
            Return=>"Flame "+id+" returned to its lantern.",
            Tune=>"Tower "+id+" is in tune.",
            "retry"=>"Listen again. The melody stays the same.",
            "miss"=>"Strike when the needle crosses the gold band.",
            _=>""
        };
        if(message.Length>0)Say(message);
    }
    bool FieldKeys(Keyboard keys){
        if(!S.Long || S.watch==0)return false;
        var (action,index)=Target(Local,false);
        if(S.Flame(Slot(Local))>=0 && keys[CarryKey].wasPressedThisFrame){
            FieldRpc(S.Flame(Slot(Local)),Return,0);return true;
        }
        if(!FieldAction(action))return false;
        if(keys[Interact].wasPressedThisFrame){FieldRpc(index,action,0);return true;}
        if(action==Recall){
            for(int j=0;j<4;j++)if(keys[(Key)((int)Key.Digit1+j)].wasPressedThisFrame){
                FieldRpc(index,action,j+1);return true;
            }
        }
        return false;
    }
}

using UnityEngine;
using Unity.Netcode;

public partial struct Shift {
    public const int OddMode=7, Portrait=1, Rehearsal=2, Cup=3;
    public int contracts,work,partner,beatLeft,tips,assist;
    public bool Odd=>level==OddMode;
    // The heist step advances when the previous physical objective completes.
    // Hold access to it until the intervening commission has been signed off.
    public int Job=>Odd && phase==Active && contracts<ActIndex?contracts+1:0;
    public int PageNumber=>Odd?ActIndex+contracts:ActIndex;
    public int JobPay=>contracts*30+tips;
    public int Plate(int index)=>Vault(6+index);
    public bool Printed(int index)=>(work & (1<<index))!=0;
    public int Photos=>(work&1)+((work>>1)&1)+((work>>2)&1);
    public int PoseFor(int seat)=>1+(siteOffset+seat+work*(stride%2==0?2:1))%3;
    public int GoalLane=>(work*(stride%2==0?2:1)+siteOffset)%3;
    void Signed(){
        contracts++;work=partner=beatLeft=assist=0;
        Alert(-5);
    }
    public bool PrintGhost(int index,int seat,bool group){
        if(Job!=Portrait || !CanRun(seat) || index<0 || index>2 || Printed(index))return false;
        work|=1<<index;
        if(group)tips+=10;
        Credit(seat,"field");
        if(work==7)Signed();
        return true;
    }
    public bool Rehearse(int seat,int move,bool solo){
        if(Job!=Rehearsal || !CanRun(seat) || move!=PoseFor(seat) || partner==seat+1)return false;
        if(!solo && partner==0){partner=seat+1;beatLeft=6;return true;}
        if(partner!=0){Credit(partner-1,"field");tips+=5;}
        Credit(seat,"field");partner=beatLeft=0;
        if(++work==4)Signed();
        return true;
    }
    public void DropBeat(){partner=beatLeft=0;}
    public void TickJobs(){if(beatLeft>0 && --beatLeft==0)partner=0;}
    public bool ScoreGoal(int lane,int seat){
        if(Job!=Cup || seat<0 || seat>3 || lane!=GoalLane)return false;
        if(assist!=0 && assist!=seat+1){tips+=10;Credit(assist-1,"pass");}
        assist=0;Credit(seat,"field");
        if(++work==3)Signed();
        return true;
    }
}

// A planar, host-integrated ball. The field has one open end with three marked gates.
public struct Pumpkin {
    public const float Rail=6.7f, Back=-3.1f, Line=4.45f;
    public static readonly Vector2 Spot=new(0,-.78f);
    public Vector2 at,velocity;
    public int last;
    public void Reset(){at=Spot;velocity=Vector2.zero;last=0;}
    public static float LaneX(int i)=>(i-1)*4.1f;
    public static Vector3 Field(Vector2 v,float y=0)=>new(v.x,y,v.y);
    public static float KeeperX(double time)=>4.9f*Mathf.Sin((float)(time%1000)*1.38f);
    public void Kick(Vector2 dir,bool pass,int seat){
        velocity=dir.normalized*(pass?6.1f:13.5f);last=seat+1;
    }
    // Small substeps keep fast shots from skipping the keeper or a goal.
    public int Advance(float elapsed,float keeperX,int goal){
        while(elapsed>0 && velocity.sqrMagnitude>.001f){
            float dt=Mathf.Min(.012f,elapsed);elapsed-=dt;
            at+=velocity*dt;velocity=Vector2.MoveTowards(velocity,Vector2.zero,4.9f*dt);
            if(Mathf.Abs(at.x)>Rail){at.x=Mathf.Sign(at.x)*Rail;velocity.x*=-.74f;}
            if(at.y<Back){at.y=Back;velocity.y=Mathf.Abs(velocity.y)*.74f;}
            Vector2 d=at-new Vector2(keeperX,Line-1.25f);
            if(d.sqrMagnitude<.79f && velocity.y>0 && d.y<=0){
                var normal=new Vector2(d.x,-Mathf.Max(.44f,-d.y)).normalized;
                velocity=Vector2.Reflect(velocity,normal)*.7f;
                velocity.y=-Mathf.Max(3,Mathf.Abs(velocity.y));return -2;
            }
            if(at.y>=Line){
                if(Mathf.Abs(at.x-LaneX(goal))<1.52f)return goal;
                at.y=Line-.02f;velocity.y=-Mathf.Abs(velocity.y)*.77f;return -3;
            }
        }
        return -1;
    }
}

public partial class Funeral {
    static readonly string[] jobPages={"The roundup","Last portraits","The theft","Wake rehearsal","The burial","Pumpkin Cup","The escape"};
    static readonly string[] commissions={"Return A, B and C to their coffins","Photograph three smiling ghosts","Return three lights to their coffins","Copy four poses at the courtyard","Carry and bury the three coffins","Score at all three glowing gates","Take the heart to South bridge"};
    static readonly string[] gesturesAtWake={"","Wave","Dance","Play dead"};
    static readonly string[] gestureKeys={"","Z","X","C"};
    static readonly string[] gateNames={"West","Centre","East"};
    static readonly Vector3 danceFloor=new(0,0,0);
    readonly NetworkVariable<Vector2> matchBall=new(Pumpkin.Spot);
    Pumpkin pumpkin;
    int fieldRound=-1;
    float ballTime,resetAfter;
    readonly float[] oddReady=new float[4];
    static bool OnFloor(Vector3 p)=>Distance(p,danceFloor)<5.6f && Mathf.Abs(p.y-1)<1.85f;
    static float PoseClock(double t,int i)=>(float)((t+i*1.27)%4);
    double JobTime=>net.ServerTime.Time;
    static bool Smiling(double time,int i)=>PoseClock(time,i)<2.38f;
    Vector3 Subject(int i)=>stops[S.Plate(i)];
    static Vector3 Pitch(Vector2 v)=>Pumpkin.Field(v,.46f);
    static Vector3 Gate(int i)=>new(Pumpkin.LaneX(i),0,Pumpkin.Line);
    static Vector3 Goalie(double t)=>new(Pumpkin.KeeperX(t),0,Pumpkin.Line-1.25f);
    void OddStep(ref Shift s){
        if(s.Job==Shift.Rehearsal && s.partner>0 && !Seat(s.partner-1))s.DropBeat();
        if(s.Job!=Shift.Cup){fieldRound=-1;return;}
        if(fieldRound!=s.round){
            fieldRound=s.round;RestartBall(ref s,0);ballTime=Time.time;
        }
        var dt=Mathf.Clamp(Time.time-ballTime,0,.15f);ballTime=Time.time;
        if(pumpkin.last==0)return;
        int result=pumpkin.Advance(dt,Pumpkin.KeeperX(JobTime),s.GoalLane);
        matchBall.Value=pumpkin.at;
        if(result==-1)return;
        int player=pumpkin.last-1;
        var p=Pitch(pumpkin.at);
        if(result>=0 && s.ScoreGoal(result,player))RestartBall(ref s,.64f);
        OddSoundRpc(Shift.Cup,player,result,p,0);
    }
    void RestartBall(ref Shift s,float cooldown){
        pumpkin.Reset();matchBall.Value=pumpkin.at;s.assist=0;resetAfter=Time.time+cooldown;
    }
    // Aiming uses the replicated body heading, so a guest cannot send a made-up ray.
    bool Framed(NetworkObject actor,int i){
        var p=actor.transform.position;var d=Subject(i)-p;d.y=0;
        return d.sqrMagnitude>=1.5f && d.sqrMagnitude<=81 && Vector3.Dot(d.normalized,actor.transform.forward)>.952f && Clear(p,Subject(i));
    }
    int NearestPlate(NetworkObject actor){
        int pick=-1;float best=float.MaxValue;
        for(int i=0;i<3;i++){
            if(S.Printed(i))continue;
            float cost=Distance(actor.transform.position,Subject(i))-(Framed(actor,i)?12:0);
            if(cost<best){pick=i;best=cost;}
        }
        return pick;
    }
    void OnStage(int seat,int move,Vector3 p){
        if(S.Job!=Shift.Rehearsal || !OnFloor(p))return;
        var s=S;int before=s.work;
        if(!s.Rehearse(seat,move,CrewCount()<2)){
            if(S.partner!=seat+1)OddSoundRpc(Shift.Rehearsal,seat,-1,p,0);
            return;
        }
        state.Value=s;
        OddSoundRpc(Shift.Rehearsal,seat,s.partner!=0?0:before+1,p,0);
    }
    void WorkKeys(UnityEngine.InputSystem.Keyboard keys){
        var mouse=UnityEngine.InputSystem.Mouse.current;
        bool click=keys[Interact].wasPressedThisFrame || mouse?.leftButton.wasPressedThisFrame==true;
        if(S.Job==Shift.Rehearsal){if(click)Say("Copy your pose with Z, X or C. Use Y for emotes.");return;}
        if(S.Job==Shift.Portrait){
            if(!click)return;
            int mark=NearestPlate(Local);
            if(mark<0 || !Framed(Local,mark)){Say("Stand 2-9 m away and face the ghost.");return;}
            if(!Application.isBatchMode && MainView){
                Vector3 spot=MainView.WorldToViewportPoint(Subject(mark)+Vector3.up*1.15f);
                if(spot.z<0 || Mathf.Abs(spot.x-.5f)*width>180 || Mathf.Abs(spot.y-.5f)*screenH>158){
                    Say("Centre the ghost in the frame.");return;
                }
            }
            if(!Smiling(JobTime,mark)){Say("Wait for the mint frame.");return;}
            if(Application.isBatchMode)WorkRpc(S.round,S.Job,mark,0);
            else if(!exposing)StartCoroutine(Expose(mark));
            return;
        }
        bool pass=keys.hKey.wasPressedThisFrame || mouse?.rightButton.wasPressedThisFrame==true;
        bool reset=keys.rKey.wasPressedThisFrame;
        if(!click && !pass && !reset)return;
        if(Distance(Local.transform.position,Pitch(matchBall.Value))>(reset?11:2.8f)){Say("Move closer to the pumpkin.");return;}
        WorkRpc(S.round,S.Job,S.work,reset?2:pass?1:0);
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void WorkRpc(int round,int job,int index,int action,RpcParams rpc=default){
        if(S.phase!=Shift.Active || Intro || round!=S.round || job!=S.Job ||
           !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client) || !client.PlayerObject)return;
        var actor=client.PlayerObject;int seat=Slot(actor);
        if(!S.CanRun(seat) || Time.time<oddReady[seat] || Act(seat)!=0)return;
        var s=S;var p=actor.transform.position;
        if(job==Shift.Portrait){
            if(index<0 || index>2 || action!=0 || !Framed(actor,index) || !Smiling(JobTime,index))return;
            int friend=0;
            for(int j=0;j<4;j++)if(j!=seat && Seat(j) && Act(j)!=0 &&
                Distance(Seat(j).transform.position,Subject(index))<2.6f && Clear(p,Seat(j).transform.position)){
                var relative=Seat(j).transform.position-p;relative.y=0;
                if(Vector3.Dot(relative.normalized,actor.transform.forward)<.85f)continue;
                friend=j+1;break;
            }
            if(!s.PrintGhost(index,seat,friend!=0))return;
            if(friend!=0)s.Credit(friend-1,"field");
            state.Value=s;oddReady[seat]=Time.time+.55f;
            OddSoundRpc(job,seat,index,Subject(index),friend);return;
        }
        if(job!=Shift.Cup || action<0 || action>2 || s.work!=index || fieldRound!=s.round || Time.time<resetAfter)return;
        var here=Pitch(pumpkin.at);
        if(!Clear(p,here) || Distance(p,here)>(action==2?11:2.8f))return;
        if(action==2){
            if(pumpkin.velocity.sqrMagnitude>.25f || pumpkin.last==0)return;
            RestartBall(ref s,.24f);
        }else{
            Vector3 aim=actor.transform.forward;
            if(pumpkin.last!=0 && pumpkin.last!=seat+1)s.assist=pumpkin.last;
            pumpkin.Kick(new Vector2(aim.x,aim.z),action==1,seat);
        }
        oddReady[seat]=Time.time+.32f;
        state.Value=s;OddSoundRpc(job,seat,-4-action,here,0);
    }
}

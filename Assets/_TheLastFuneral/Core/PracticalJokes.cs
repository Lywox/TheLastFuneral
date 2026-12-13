using UnityEngine;
public partial class Funeral {
    // Play dead offers a short, cancellable ride. The carrier never takes over the guest's role.
    static bool BreakTime(CallSheet c)=>c.step is Duty.Find or Duty.Catch;
    void JokeInput(ref CallSheet c,int seat,Vector3 p,int command){
        if(!BreakTime(c))return;
        if(c.friend>0){
            if(seat==c.friend-1 || Role(seat)==Porter)EndJoke(ref c);
            return;
        }
        if(command==1 && Within(p,c.Tail,2.08f) && Act(seat)==3){
            c.friend=seat+1;c.hiddenPassenger=1;c.jokeTime=6;
        }else if(command==0 && Role(seat)==Porter){
            for(int j=0;j<4;j++){
                if(j==seat || !Seat(j) || Act(j)!=3 || !Within(p,Seat(j).transform.position,2.15f))continue;
                c.friend=j+1;c.jokeTime=7;break;
            }
        }
        if(c.friend>0)CallCueRpc("creak",seat);
    }
    static void EndJoke(ref CallSheet c){c.friend=c.hiddenPassenger=0;c.jokeTime=0;}
    void TickJoke(ref CallSheet c,float dt){
        if(c.friend<=0)return;
        c.jokeTime-=dt;
        if(!BreakTime(c) || !Seat(c.friend-1) || c.jokeTime<=0 || c.hiddenPassenger==0 && !Seat(OwnerOf(Porter)))EndJoke(ref c);
    }
    bool CarriedGuest=>OnDuty && Local && Run.friend>0 && Run.friend==Slot(Local)+1;
    int lastJoke;
    void MoveGuest(CallSheet c,int mine){
        if(c.friend==mine+1 && c.hiddenPassenger==0){
            var helper=Seat(OwnerOf(Porter));
            if(helper && Within(Local.transform.position,helper.transform.position,3.5f)){
                var motion=Local.GetComponent<CharacterController>();
                var to=helper.transform.position-helper.transform.forward*.55f;
                if(motion.enabled)motion.Move(to-Local.transform.position);
            }
        }
        if(lastJoke!=c.friend){
            if(c.friend>0)NightAudio.Play("laugh");
            lastJoke=c.friend;
        }
    }
    void JokeHud(CallSheet c,int mine,Vector3 p,ref string action,ref string help){
        if(!BreakTime(c))return;
        if(c.friend>0){
            if(c.friend==mine+1 || Role(mine)==Porter){
                action=c.hiddenPassenger==1?"A very early check-in":"An unexpected passenger";
                help="F    End the joke    /    "+Mathf.CeilToInt(c.jokeTime)+" s";
            }
        }else if(Within(p,c.Tail,2.08f)){
            help=Act(mine)==3?"F    Try the empty coffin":"C    Play dead beside the coach";
        }else if(Role(mine)==Porter){
            for(int i=0;i<4;i++)if(i!=mine && Seat(i) && Act(i)==3 && Within(p,Seat(i).transform.position,2.15f))
                help="F    Carry "+Worker(i)+" for a few seconds";
        }
    }
}

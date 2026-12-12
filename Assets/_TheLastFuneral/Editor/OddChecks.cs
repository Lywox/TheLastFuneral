using UnityEngine;
using System;
public static class OddChecks {
    public static void Run(){
        void Check(bool ok,string label){if(!ok)throw new Exception("Jobs "+label);}
        for(int offset=0;offset<9;offset++)foreach(int stride in new[]{2,4,5,7}){
            Shift s=default;s.Begin();s.level=Shift.OddMode;s.siteOffset=offset;s.stride=stride;
            Check(s.Odd && s.Job==0 && s.PageNumber==0 && !s.PrintGhost(0,0,false),"start");
            for(int i=0;i<3;i++)Check(s.Apply(i,"catch",0,0) && s.Apply(i,"place",0,0),"return");
            Check(s.Job==1 && !s.LiftLight(0,0) && s.Plate(0)!=s.Plate(1) && s.Plate(2)!=s.Plate(1),"gate");
            for(int i=0;i<3;i++)Check(s.PrintGhost(i,0,i==0) && !s.PrintGhost(i,1,false),"unique");
            Check(s.PageNumber==2 && s.JobPay==40,"pay");
            for(int i=0;i<3;i++)Check(s.LiftLight(i,0) && s.Relight(i,0),"theft");
            Check(s.Job==2 && !s.Rehearse(1,4,false),"cue");
            Check(s.Rehearse(0,s.PoseFor(0),false) && !s.Rehearse(0,s.PoseFor(0),false),"two distinct");
            for(int i=0;i<6;i++)s.Tick();
            Check(s.partner==0 && s.work==0,"timeout");
            for(int i=0;i<4;i++){
                Check(s.Rehearse(0,s.PoseFor(0),i>=2),"dance");
                if(i<2)Check(s.Rehearse(1,s.PoseFor(1),false),"duet");
            }
            Check(s.JobPay==80 && s.PageNumber==4,"fees");
            for(int i=0;i<3;i++)for(int k=0;k<4;k++)Check(s.Apply(i,k<2?"dig":"bury",0,2),"burial");
            Check(s.Job==3 && !s.LiftLight(0,0) && !s.Depart(0,false),"final locked");
            int lanes=0;
            for(int i=0;i<3;i++){
                int lane=s.GoalLane;lanes|=1<<lane;
                Pumpkin ball=default;ball.Reset();ball.Kick(new Vector2(Pumpkin.LaneX(lane),Pumpkin.Line-Pumpkin.Spot.y),false,0);
                int hit=-1;for(int n=0;n<35 && hit==-1;n++)hit=ball.Advance(.04f,10,lane);
                Check(hit==lane && !s.ScoreGoal((lane+1)%3,0),"correct gate");
                if(i==2)s.assist=2;
                Check(s.ScoreGoal(hit,0),"score");
            }
            Check(lanes==7 && s.JobPay==120 && s.PageNumber==6 && s.LiftLight(0,0) && s.Depart(0,false),"seven");
            s.Begin();Check(s.JobPay==0 && s.work==0 && s.contracts==0,"reset");
        }
        Pumpkin test=default;
        test.Reset();test.Kick(Vector2.up,false,0);
        Check(test.Advance(.51f,0,1)==-2 && test.velocity.y<0,"save");
        test.Reset();test.Kick(Vector2.up,false,0);
        Check(test.Advance(.53f,5,2)==-3 && test.velocity.y<0,"post");
        test.Reset();test.Kick(Vector2.right,false,0);test.Advance(.75f,0,0);
        Check(test.velocity.x<0 && test.at.x<=Pumpkin.Rail,"bank");
        Debug.Log("ODD JOBS PASS 36 layouts / 7 chapters / late cue / tips / bank / save / replay");
    }
}
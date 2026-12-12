using System;
using UnityEngine;

public static class HeistTests {
    public static void Run(){
        void Check(bool pass,string label){if(!pass)throw new Exception("Heist rules "+label);}
        for(int seal=0;seal<2;seal++){
            Shift s=default;s.Begin();s.level=Shift.HeistMode;
            Check(s.Heist && !s.LiftLight(0,0),"early access");
            for(int i=0;i<3;i++){
                Check(s.Apply(i,"catch",0,0) && s.Apply(i,"place",0,0) && s.Has(i,Shift.Sealed),"roundup");
                Check(!s.Apply(i,"stage",0,0) && !s.CanOffer(i),"no legacy stage");
            }
            Check(s.ActIndex==Shift.Theft && s.LiftLight(0,0) && !s.LiftLight(0,1) && !s.LiftLight(1,0),"unique");
            Check(s.ThrowLight(0,0,1) && !s.ThrowLight(0,0,2) && !s.Relight(0,0),"pass");
            Check(s.Snatch(1,Vector3.zero) && !s.LiftLight(0,1) && !s.Snatch(1,Vector3.zero),"catch");
            Check(s.Untie(0,1) && !s.Untie(0,1) && s.rescues==1,"rescue");
            for(int n=0;n<5;n++)s.Tick();
            Check(s.Trick(0,Vector3.zero,true) && !s.Trick(0,Vector3.zero,true) && s.Trick(1,Vector3.zero,false),"decoy");
            for(int i=0;i<3;i++)Check(s.LiftLight(i,1) && s.Relight(i,1) && !s.Relight(i,1),"lock");
            Check(s.ActIndex==Shift.Procession && !s.LiftLight(0,0),"burial");
            for(int i=0;i<3;i++)for(int j=0;j<4;j++)Check(s.Apply(i,j<2?"dig":"bury",0,2),"dig");
            Check(s.ActIndex==Shift.EscapeRun && s.phase==Shift.Active && !s.Depart(0,false),"escape");
            Check(s.LiftLight(0,0) && !s.Depart(1,false),"heart");
            int price=s.Bonus;
            if(seal==1)Check(s.Depart(0,true) && !s.Depart(0,true) && price==s.Bonus,"stamp");
            Check(s.Depart(0,false) && !s.Depart(0,false) && s.phase==Shift.Won && s.Bonus==price+seal*Shift.HeistPrize,"victory");
            s.Begin();Check(s.tags==0 && s.stolenSeal==0 && s.Flame(0)==-1 && s.Bonus==0,"reset");
            s.level=Shift.HeistMode;
            Check(s.Apply(0,"catch",0,0) && s.Apply(0,"place",0,0),"restart catch");
            var angry=s.Get(1);angry.shouting=2;s.Set(1,angry);
            Check(s.Apply(1,"water",1,1) && s.Get(1).shouting==0 && s.Get(1).stun>0,"splash cancels windup");
            Check(s.Frighten(1,5) && !s.Frighten(1,5),"shriek");s.Tick();s.Tick();Check(s.Stats(1).fright==0,"recovery");
            s.suspicion=95;Check(s.Frighten(1,5) && s.phase==Shift.Exposed && !s.Frighten(2,5),"alarm cap");
        }
        Debug.Log("HEIST RULES PASS both exits / theft / snare / rescue / shriek / restart");
    }
}

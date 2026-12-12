using System;
using UnityEngine;

public static class PactTests
{
    public static void Run(){
        void Check(bool ok,string tag){if(!ok)throw new Exception("Pact failed "+tag);}
        Shift s=default;
        void Open(){
            s.Begin();s.award=30;
            Check(!s.OfferPact(0,0,8),"unsealed");
            Check(s.Apply(0,"catch",0,0) && s.Apply(0,"place",0,0) && s.Apply(0,"seal",0,0),"prepare");
            Check(s.OfferPact(0,0,8) && !s.OfferPact(0,1,8),"single offer");
        }
        Open();
        Check(!s.LightPact(0,false) && s.LightPact(1,false) && !s.LightPact(1,false),"peer only");
        Check(s.Bonus==0 && s.Stats(1).lamps==1 && s.Apply(0,"stage",0,0) && s.step==3,"short rite");
        Check(s.Apply(0,"rite2",0,0,2) && s.Has(0,Shift.Blessed),"finish");
        for(int j=0;j<2;j++)Check(s.Apply(0,"dig",1,2),"dig");
        s.bottles=2;
        for(int j=0;j<2;j++)Check(s.Apply(0,"bury",1,2),"bury");
        Check(s.paid==1 && s.bottles==3 && !s.Apply(0,"bury",1,2) && s.Bonus==50,"one payment");
        Open();
        for(int j=0;j<8;j++)s.PactClock(6);
        Check(s.trouble==6 && !s.LightPact(0,true) && !s.Rescue(0,false) && s.Rescue(2,false) && !s.Rescue(3,false),"rescue");
        Check(s.Apply(0,"stage",0,0) && s.step==2 && s.Stats(2).saves==1,"recovery");
        Open();s.Trouble(6);s.bottles=0;Check(!s.Rescue(0,true),"no water");
        for(int j=0;j<6;j++)s.PactClock(6);
        Check(s.pact==0 && s.suspicion==6 && !s.CanOffer(0) && s.Apply(0,"stage",0,0) && s.step==0,"fail forward");
        Open();s.Trouble(6);Check(s.Rescue(0,true) && s.bottles==2 && s.rescues==0,"solo save");
        Open();Check(s.LightPact(0,true),"solo wick");
        Open();s.Escape(0);Check(s.pact==0 && !s.LightPact(1,false),"escape cleanup");
        Open();Check(s.Apply(0,"stage",0,0) && s.step==0 && !s.LightPact(1,false),"early return");
        s.called=1;s.reader=1;Check(!s.CanAnswer(0) && s.CanAnswer(1),"duet");s.echoUsed=1;
        Check(!s.CanAnswer(1),"no repeat");
        s.Begin();Check(s.offers==0 && s.pact==0 && s.Stats(1).lamps==0 && s.paid==0,"restart");
        Debug.Log("PACT RULES PASS bytes="+Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf<Shift>());
    }
}

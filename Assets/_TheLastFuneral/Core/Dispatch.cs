using System;
using UnityEngine;
using Unity.Netcode;

// Only the host deals a new pair. All peers derive the same print, service and route from the slip.
public static class Dispatch {
    public static readonly Vector3[] Homes={
        new(-46,0,-23),new(-46,0,23),new(-77,0,23),new(-99,0,-23),
        new(46,0,-23),new(46,0,23),new(77,0,23),new(99,0,-23),
        new(-77,0,-23),new(-99,0,23),new(-92,0,65),new(-92,0,-65),
        new(77,0,-23),new(99,0,23),new(92,0,65),new(92,0,-65),
        new(-181,0,65),new(197,0,-65),new(224,0,193),new(-234,0,-193),new(-307,0,193),new(323,0,-193),new(-398,0,-363),new(416,0,363)
    };
    public static readonly string[] Street={"Willow","Hazel","Piper","Larch","Maple","Iris","Rose","Fox",
        "Alder","Reed","Barrow","Linden","Briar","Juniper","Ash","Cedar",
        "Mercy","Hillcrest","Riverside","Blackwood","Market","Foundry","Cairn","Summit"};
    public static bool Upstairs(Vector3 house){
        for(int i=1;i<Homes.Length;i+=2)if(Homes[i]==house)return true;
        return false;
    }
    public static readonly string[] Client={"The stationmaster","The goalkeeper","The photographer","The soprano","The clockmaker","The locksmith","The illusionist","The fiddler"};
    public static readonly string[] Object={"Ticket","Football","Camera","Mic","Clock","Key","Topper","Fiddle"};
    public static readonly string[] Request={
        "Dad checked tickets. Block the hall like a turnstile.",
        "He never let a shot past him. Cover the wide opening.",
        "She loved this house. Watch the passage by the parlour.",
        "Her microphone is here. Set the net across a passage.",
        "Wind his watch. Listen for his steps in the hall.",
        "He keeps stealing his own key. Catch him on his way back.",
        "He slips behind the screens. Cut off his way back.",
        "He loved a full dance floor. Leave him one way out."
    };
    public static readonly string[] Trouble={"All aboard","Penalty kick","Flashbulb","High C","Striking midnight","Loose lock","Disappearing act","Second encore"};
    public static readonly string[] Condition={"Clear skies","Slippery wheels","Loose hinges","Double encore","Restless sleeper","Heavy oak"};
    public struct Offer {
        public int contract,nature;
        public int id,home,kind,rule,plot,price,risk,pattern;
        public Vector3 House=>Homes[home];
        public string Address=>Street[home]+" House";
        public bool Study=>(home&1)!=0;
        public bool Remote=>Mathf.Abs(House.z)>40;
        public bool Far=>Mathf.Abs(House.z)>100;
        public float Lane=>Mathf.Sign(House.z)*(Far?Mathf.Abs(House.z)-13:Remote?52:10.5f);
        public float Bend=>22;
        public float Miles=>Mathf.Abs(House.x)+Mathf.Abs(Lane);
        public int Corners=>Far?7:Remote?5:3;
        public float Station(int i)=>i switch{0=>0,1=>22,2=>32.5f,3 when Remote=>71.5f,4 when Remote=>113,5 when Far=>197,6 when Far=>145+Mathf.Abs(Lane),_=>Miles};
        public Vector3 Road(float m){
            m=Mathf.Clamp(m,0,Miles);
            float z=Mathf.Clamp(m-22,0,10.5f)+(Remote?Mathf.Clamp(m-71.5f,0,41.5f):0)+(Far?Mathf.Clamp(m-197,0,Mathf.Abs(Lane)-52):0);
            return new Vector3(Mathf.Sign(House.x)*(m-z),0,Mathf.Sign(House.z)*z);
        }
    }
    public static Offer Deal(int seed,int n,int pick,int lastHouse,int lastKind,int lastPlot,int available=24){
        var r=new System.Random(unchecked(seed+n*7919));
        int Draw(int max,int skipA,int skipB=-1){
            int i;do{i=r.Next(max);}while(i==skipA || i==skipB);return i;
        }
        int h=Draw(available,lastHouse),k=Draw(8,lastKind),g=Draw(9,lastPlot);
        if(pick==1){h=Draw(available,lastHouse,h);k=Draw(8,lastKind,k);g=Draw(9,lastPlot,g);}
        int difficulty=1+pick+Math.Min(2,(n-1)/6);
        int rule=pick==1?r.Next(1,6):r.Next(6),pattern=0;
        for(int i=0;i<10;i++)pattern|=(i<2?(k/(i==0?1:3))%3:r.Next(3))<<(i*2);
        return new Offer{contract=(seed%15+(n-1)*7+pick*4)%15,nature=(seed%10+(n-1)*3+pick*7)%10,id=n,home=h,kind=k,rule=rule,plot=g,pattern=pattern,risk=difficulty,
            price=85+40*difficulty+(pick==1?125:0)+rule*4+Mathf.Min(115,Mathf.RoundToInt(.56f*(Mathf.Abs(Homes[h].x)+Mathf.Abs(Homes[h].z))))};
    }
    public static void Check(){
        int h=-1,k=-1,g=-1;
        var seen=new System.Collections.Generic.HashSet<int>();
        for(int j=1;j<=15000;j++){
            var a=Deal(123,j,0,h,k,g);var b=Deal(123,j,1,h,k,g);
            if(a.home==b.home || a.kind==b.kind || a.plot==b.plot || b.price<=a.price)throw new Exception("Invalid pair");
            foreach(var t in new[]{a,b}){
                if(t.kind==k || t.home==h || t.plot==g || t.risk>4 || t.contract<0 || t.contract>=15 || t.nature<0 || t.nature>=10 || t.price<=0 ||
                    Vector3.Distance(t.Road(t.Miles),new Vector3(t.House.x,0,t.Lane))>.01f || Mathf.Abs(t.House.z-t.Lane)>13.1f)
                    throw new Exception("Invalid route "+j);
                seen.Add(t.home*1000+t.kind*100+t.rule*10+t.plot);
            }
            var chosen=j%2==0?a:b;h=chosen.home;k=chosen.kind;g=chosen.plot;
        }
        if(seen.Count<6100)throw new Exception("Low variety");
        Debug.Log("HOUSE CALLS 30000 offers OK, distinct address / occupation / condition / plot sets "+seen.Count);
    }
}

public enum Snare : byte { Packed, Opening, Set, Tangled }
public enum Duty : byte { Phone,Out,Find,Catch,Lift,Strap,Back,Chapel,Play,Dig,Grave,Lower,Fill,Committal,Receipt }
public struct CallSheet : INetworkSerializeByMemcpy {
    public Dispatch.Offer offer;
    public Duty step;
    public int seed,serial,lastHome,lastKind,lastPlot,kit,cash,night,damage,paid,completed,perfect,profit;
    public int extra,errand,incident,breakdown,repairs,casts,shovels,verses;
    public int friend,hiddenPassenger;
    public float jokeTime;
    public int standing,clues,equipment;
    public int Level=>1+standing/4;
    public bool HasKit(int bit)=>(equipment&(1<<bit))!=0;
    public int Limit=>Level>=15?24:Level>=12?20:Level>=8?19:Level>=3?17:16;
    public int heirloom,driver,riders,lead,beat,lastHand,head,foot,slips,roadHits,rescues,spill;
    public float clock,work,speed,lean,hold,guard,noise,timeLeft,penalty,span;
    public Vector3 netLeft,netRight;
    public Snare netState;
    public float netTime;
    public bool fleeing;
    public Vector3 patient,cot,axis,escapeOrigin;
    public int handled,calm,seals;
    public Dispatch.Offer Choice(int pick){
        var next=Dispatch.Deal(seed,serial,pick,lastHome,lastKind,lastPlot,Limit);
        if(HasKit(7))next.price+=45;
        if(Level>=30)next.price+=65;
        if(next.contract==10 || next.contract==3)next.price+=75;
        return next;
    }
    public bool Trip=>step==Duty.Out || step==Duty.Back;
    public bool Haul=>step==Duty.Lift || step==Duty.Chapel || step==Duty.Grave;
    public bool Riding(int i)=>i>=0 && (riders&(1<<i))!=0;
    public bool Carrying(int i)=>i>=0 && Haul && lead==i;
    public bool Desk=>step==Duty.Phone || step==Duty.Receipt;
    public Vector3 point;
    public float yaw,helm,travel,odometer,runDistance,park,tow,impact;
    public int tailLights,realign;
    public int digger;
    public float stroke;
    public bool Earthwork=>step==Duty.Dig || step==Duty.Fill;
    public bool AtCemetery=>step>=Duty.Dig && step<=Duty.Committal;
    public Vector3 Facing=>HearseDrive.Heading(yaw);
    public Vector3 Car=>point;
    public Vector3 Parking=>step==Duty.Out?offer.Road(offer.Miles):Vector3.zero;
    public bool InBay=>(Car-Parking).sqrMagnitude<=HearseDrive.Bay*HearseDrive.Bay;
    public bool HardTurn=>Mathf.Abs(speed)>5 && Mathf.Abs(helm)>17;
    public Vector3 Tail=>Car-Facing*1.44f;
    public bool BadLatch=>offer.rule==2 || incident==2;
    public float Needle=>Mathf.PingPong(clock*(.58f+.065f*offer.risk),1);
    public bool Green=>Mathf.Abs(Needle-.5f)<(kit==1?.28f:.185f);
}

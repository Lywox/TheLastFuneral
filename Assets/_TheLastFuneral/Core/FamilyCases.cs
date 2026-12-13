using UnityEngine;

public partial class Funeral {
    static readonly string[] disruptions={
        "", "Engine trouble    /    Service the coach", "Split latch    /    Secure the lid early", "Muddy paths    /    Take wider turns",
        "Passing bell    /    A slower blessing", "Unquiet soil    /    Heavy earth", "Urgent pickup    /    $30 within 65 s",
        "Family inspection    /    Save the letter", "Haunted hall    /    A faster client"
    };
    static readonly string[] cases={
        "Runaway","Wrong body","Heavy oak","Twins","Collector",
        "Possessed house","Last wedding","Rich family","Flood warning","Missing bones",
        "Double booking","Last wish","Ghost train","Black funeral","Buried alive"
    };
    static readonly string[] brief={
        "More casts. Expect a sprint.","Check six identity tags.","Fit braces before lifting.","Two clients, two captures.","Recover three heirlooms.",
        "Seal the shifting doors.","Exchange vows at both doors.","Find the family witness.","Close the pumps before the surge.","Reassemble the remains.",
        "Two calls share the same hearse.","Deliver a roadside offering.","Intercept the moving carriage.","Read at the tree line.","Free the sleeper before the bell."
    };
    static readonly string[] natures={"Light shy","Pickpocket","Actor","Mimic","Musician","Sleepwalker","Brawler","Sentimental","Illusionist","Spectre"};
    static readonly string[] advice={"Chase into a corner","Keep your distance until ready","Watch for a false collapse","Copies the nearest worker","Wait for the dance to finish","Approach slowly","Avoid a close charge","Offer the keepsake up close","Ignore the reflection","Only solid in the lure light"};
    static readonly int[] stopsPerCase={0,1,2,0,3,3,2,1,2,4,1,2,1,2,3};
    static bool OnCase(CallSheet c)=>c.step==Duty.Find && c.errand<stopsPerCase[c.offer.contract];
    static int JobFor(CallSheet c)=>!OnCase(c)?DutyOwner(c.step):c.offer.contract switch{
        2 or 14=>Porter,5 or 6 or 11 or 13=>0,8 or 10=>1,_=>3
    };
    static bool IsLineup(CallSheet c)=>c.offer.contract is 1 or 7;
    static int TagToFind(CallSheet c)=>c.offer.pattern%6;
    static int TagNumber(CallSheet c,int i)=>1+(i*5+c.offer.plot)%6;
    static Vector3 TagAt(CallSheet c,int i)=>c.offer.House+new Vector3(i<3?-1.33f:1.33f,0,(i%3-1)*3.35f);
    static Vector3 CaseStop(CallSheet c){
        var a=c.offer;
        var home=a.House;
        int n=c.errand;
        float sign=Mathf.Sign(home.z);
        Vector3 door=home+Vector3.forward*6.75f*sign;
        Vector3 front=home-Vector3.forward*6.75f*sign;
        var shoulder=new Vector3(home.x,0,a.Lane+sign*3.53f);
        return a.contract switch{
            1 or 7=>TagAt(c,TagToFind(c)),
            2=>c.Car+c.Facing*(n==0?2.64f:-2.64f),
            4=>n==0?LetterAt(c):n==1?door:shoulder,
            5=>(n==1?door:front)+Vector3.right*((a.plot+n)%2==0?.92f:-.92f),
            6=>n==0?front:door,
            8=>n==0?front:door,
            9=>home+new Vector3(n%2==0?-1.13f:1.13f,0,n<2?-4.32f:4.32f),
            10=>shoulder+Vector3.right*4.85f,
            11=>n==0?door:shoulder,
            12=>shoulder+Vector3.right*(Mathf.PingPong(c.clock*3.9f,14)-7),
            13=>n==0?door:door+Vector3.forward*5.6f*sign,
            14=>door+Vector3.forward*(n-1)*1.1f,
            _=>front
        };
    }
    static string CaseInstruction(CallSheet c)=>c.offer.contract switch{
        1=>"Identify tag "+TagNumber(c,TagToFind(c)),
        2=>c.errand==0?"Fit the front brace":"Ratchet the rear brace",
        4=>c.errand switch{0=>"Recover the deed",1=>"Collect the family ring",_=>"Pick up the travel trunk"},
        5=>"Seal the marked doorway",6=>c.errand==0?"Read the first vow":"Receive the final vow",
        7=>"Interview guest "+TagNumber(c,TagToFind(c)),8=>"Close the sluice",
        9=>new[]{"Find the left leg","Find the right leg","Return the ribs","Return the skull"}[c.errand],
        10=>"Register the second passenger",11=>c.errand==0?"Accept the offering":"Leave it beside the road",
        12=>"Take the ticket as the train passes",13=>c.errand==0?"Take the black candle":"Consecrate the grove",
        14=>"Break the earth seal",_=>"Find the client"
    };
    static bool TimedCase(CallSheet c)=>c.offer.contract is 2 or 6 or 8 or 14;
    static float CaseLimit(CallSheet c)=>c.offer.contract==14?28:24;
    void CaseInput(ref CallSheet c,int i,Vector3 p,OrderKey key){
        if(c.guard>0 || key!=OrderKey.Use && key!=OrderKey.Special)return;
        if(IsLineup(c)){
            int chosen=-1;float nearest=1.72f;
            for(int j=0;j<6;j++){
                var spot=TagAt(c,j);
                if(Within(p,spot,nearest)){nearest=Distance(p,spot);chosen=j;}
            }
            if(chosen<0)return;
            if(chosen!=TagToFind(c)){ErrorFee(ref c,7);c.guard=1;return;}
        }else if(!Within(p,CaseStop(c),c.offer.contract==12?2.24f:1.83f))return;
        if(c.offer.contract==5 && key!=OrderKey.Special || c.offer.contract!=5 && key!=OrderKey.Use)return;
        if(TimedCase(c) && !c.Green){ErrorFee(ref c,4);c.guard=.55f;return;}
        c.errand++;c.guard=.45f;c.beat++;CallCueRpc(JobFor(c)==0?"bless":"lock",i);
        if(!OnCase(c)){
            if(c.offer.contract is 8 or 14){
                if(c.clock>CaseLimit(c))ErrorFee(ref c,14);
                else c.rescues+=3;
            }
            c.guard=0;
            AssignDuty(JobFor(c));
        }
    }
    void CaseHud(CallSheet c,Vector3 p,int mine,ref Vector3 goal,ref string dest,ref string action,ref string help,ref float ratio,ref string gauge){
        goal=IsLineup(c)?c.offer.House:CaseStop(c);
        dest=cases[c.offer.contract];
        if(IsLineup(c)){
            for(int j=0;j<6;j++){
                var pos=TagAt(c,j);
                if(Within(p,pos,6))Mark(pos+Vector3.up*1.95f,"No. "+TagNumber(c,j),Chalk);
            }
        }
        action=(c.offer.contract==5?"Q    ":"E    ")+CaseInstruction(c);
        help=(c.errand+1)+" / "+stopsPerCase[c.offer.contract]+"    •    "+brief[c.offer.contract];
        if(c.offer.contract is 8 or 14)help+="    "+Mathf.CeilToInt(Mathf.Max(0,CaseLimit(c)-c.clock))+" s";
        if(TimedCase(c)){
            action+=c.Green?"    /    NOW":"    /    Aim for centre";
            ratio=c.Needle;gauge="TIMING";
            if(JobFor(c)==Role(mine))RectFill(width*.5f+33,550,3,16,Brass);
        }
    }

    // Optional duties are independent of the main gate and never block a short crew.
    static bool ExtraWork(CallSheet c,int role,out Vector3 point,out string task,out int bit){
        point=Vector3.zero;task="";bit=0;
        if(c.Desk || c.Trip || role==JobFor(c))return false;
        if(c.step<=Duty.Strap){
            bit=1<<role;
            point=role switch{0=>LetterAt(c),1=>c.Car+c.Facing*2.35f,2=>c.Tail,_=>c.offer.House};
            task=role switch{0=>"Read the family register",1=>"Service the engine",2=>"Prepare the ramp",_=>"Check for a second trail"};
        }else{
            bit=16<<role;
            point=role switch{0=>new Vector3(0,0,11),1=>c.Car+c.Facing*2.35f,2=>WorkSpot(c),_=>GraveSite(c)+Vector3.back*2.3f};
            task=role switch{0=>"Bless the procession",1=>"Refuel the hearse",2=>"Mark out the grave",_=>"Check the plot for tracks"};
        }
        return (c.extra&bit)==0;
    }
    void ExtraHud(CallSheet c,int mine,Vector3 p,ref Vector3 goal,ref string dest,ref string action,ref string help){
        if(!ExtraWork(c,Role(mine),out var point,out var task,out _))return;
        goal=point;dest="Bonus   /   $15";
        action=(Within(p,point,2.75f)?"R    ":"")+task;
        help="Optional    /    "+jobs[Role(mine)]+" only    •    +$15    •    "+jobs[JobFor(c)]+" leads the main job";
    }
}

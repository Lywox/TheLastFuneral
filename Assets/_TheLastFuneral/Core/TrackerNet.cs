using UnityEngine;

public partial class Funeral {
    float cinchUntil;
    const float SetDelay=.52f;
    static bool NetSite(CallSheet c,Vector3 p,Vector3 forward,out Vector3 left,out Vector3 right){
        left=right=p;
        if(p.y>2.05f || p.y<.3f)return false;
        forward.y=0;forward.Normalize();
        var lateral=Vector3.Cross(Vector3.up,forward);
        p.y=0;
        var center=p+forward*2.35f;
        if(!OpenRun(c,center,.25f) || !Clear(p,center))return false;
        left=right=center;
        int reach=c.HasKit(4)?14:10;
        for(int j=1;j<=reach;j++){
            var next=center-lateral*(j*.22f);
            if(!OpenRun(c,next,.16f))break;
            left=next;
        }
        for(int j=1;j<=reach;j++){
            var next=center+lateral*(j*.22f);
            if(!OpenRun(c,next,.16f))break;
            right=next;
        }
        return Distance(left,right)>=1.05f;
    }
    void SetSnare(ref CallSheet c,int i,Vector3 p,Vector3 forward){
        if(c.netState==Snare.Tangled || c.guard>0 || c.friend==i+1)return;
        if(!NetSite(c,p,forward,out var a,out var b))return;
        c.netLeft=a;c.netRight=b;
        c.netState=Snare.Opening;c.netTime=SetDelay;
        c.guard=2.35f;c.beat++;
        CallCueRpc("net",i);
    }
    bool CanBind(CallSheet c,int i,Vector3 p)=>c.step==Duty.Catch && c.netState==Snare.Tangled &&
        i>=0 && c.friend!=i+1 && Role(i)==3 && Gear(i)==3 && p.y<2.05f && Within(p,c.patient,2.65f);
    void RestlessClient(ref CallSheet c,float dt){
        c.netTime=Mathf.Max(0,c.netTime-dt);
        if(c.netState==Snare.Tangled){
            int tracker=OwnerOf(3);
            var worker=Seat(tracker);
            if(worker && Time.time<cinchUntil && CanBind(c,tracker,worker.transform.position)){
                c.work+=dt/(1.48f+.14f*c.offer.risk);
                if(c.work>=1){
                    c.casts++;
                    c.cot=c.patient;c.axis=Vector3.forward;
                    Change(ref c,Duty.Lift);
                    CallCueRpc("ready",tracker);
                    return;
                }
            }else c.work=Mathf.Max(0,c.work-dt*.35f);
            if(c.netTime<=0){
                c.netState=Snare.Packed;c.work=0;c.guard=.75f;c.beat++;
                c.fleeing=true;fleeUntil=c.clock+1.6f;legs=0;
                CallCueRpc("knock",-1);
            }
            return;
        }
        Roam(ref c,dt);
        if(c.netState==Snare.Opening && c.netTime<=0)c.netState=Snare.Set;
        if(c.netState!=Snare.Set)return;
        var line=c.netRight-c.netLeft;
        float t=Mathf.Clamp01(Vector3.Dot(c.patient-c.netLeft,line)/line.sqrMagnitude);
        if(!Within(c.patient,c.netLeft+line*t,.43f))return;
        c.netState=Snare.Tangled;c.work=cinchUntil=0;c.beat++;
        c.netTime=9.5f-.4f*c.offer.risk+(c.kit==2?2:0);
        c.fleeing=false;
        CallCueRpc("lock",-1);
    }

    GameObject netPreview,netFence,netWrap;
    readonly Transform[] tiesNet=new Transform[24];
    bool validPreview;
    void BuildSnare(Transform root){
        var cord=JobColour(Brass);
        var stake=JobColour(new Color(.28f,.15f,.07f),true);
        netPreview=Group("Tracker sight",root);
        netFence=Group("Hemp crossing net",root);
        netWrap=Group("Drawstring",root);
        var mint=JobColour(Teal);
        Piece(netPreview.transform,Vector3.zero,new(1,.014f,.026f),mint);
        for(int sign=-1;sign<=1;sign+=2){
            Piece(netPreview.transform,new(.5f*sign,0,0),new(.012f,.025f,.36f),mint);
            Piece(netFence.transform,new(.5f*sign,.37f,0),new(.022f,.88f,.065f),stake);
            Piece(netFence.transform,new(.5f*sign,.78f,0),new(.029f,.1f,.09f),cord);
        }
        for(int i=0;i<3;i++)Piece(netFence.transform,new(0,.06f+i*.30f,0),new(1,.021f,.024f),cord);
        for(int i=0;i<12;i++){
            var at=new Vector3((i+.5f)/12-.5f,.36f,0);
            for(int sign=-1;sign<=1;sign+=2){
                var strand=Piece(netFence.transform,at,new(.0045f,.606f,.014f),cord);
                strand.transform.localRotation=Quaternion.Euler(0,0,sign*7.9f);
            }
        }
        for(int i=0;i<tiesNet.Length;i++)tiesNet[i]=Piece(netWrap.transform,Vector3.zero,Vector3.one,cord).transform;
    }
    static void SpanNet(Transform tr,Vector3 a,Vector3 b,float rise){
        tr.SetPositionAndRotation((a+b)*.5f+Vector3.up*.155f,Quaternion.LookRotation(Vector3.Cross(b-a,Vector3.up)));
        tr.localScale=new Vector3(Distance(a,b),rise,1);
    }
    void DrawSnare(CallSheet c,int mine){
        bool hunt=c.step==Duty.Catch;
        bool caught=hunt && c.netState==Snare.Tangled;
        bool set=hunt && c.netState is Snare.Opening or Snare.Set;
        bool preview=hunt && !caught && c.guard<=0 && Role(mine)==3 && c.friend!=mine+1;
        validPreview=false;
        if(preview){
            var tr=Local.transform;
            validPreview=NetSite(c,tr.position,tr.forward,out var a,out var b);
            if(validPreview)SpanNet(netPreview.transform,a,b,1);
        }
        netPreview.SetActive(validPreview);
        netFence.SetActive(set);
        netWrap.SetActive(caught);
        if(set)SpanNet(netFence.transform,c.netLeft,c.netRight,Mathf.Max(.02f,1-c.netTime/SetDelay));
        if(!caught)return;
        netWrap.transform.position=c.patient;
        float radius=.54f-.2f*c.work;
        for(int j=0;j<tiesNet.Length;j++){
            float angle=j*Mathf.PI/4;
            var tr=tiesNet[j];
            tr.localPosition=new Vector3(radius*Mathf.Cos(angle),.36f+j*.041f,radius*Mathf.Sin(angle));
            tr.localRotation=Quaternion.Euler(0,-angle*Mathf.Rad2Deg,0)*Quaternion.Euler(-6,0,0);
            tr.localScale=new Vector3(.027f,.029f,radius*.85f);
        }
    }
    void SnareHud(CallSheet c,int mine,Vector3 p,ref Vector3 goal,ref string dest,ref string action,ref string help,ref float ratio,ref string gauge){
        goal=c.patient;dest=c.fleeing?"Fleeing":"Roaming";
        if(c.netState==Snare.Tangled){
            dest="Caught";
            action=CanBind(c,mine,p)?"Hold left click or E    Tie the net":"Get close before the net opens";
            help="Breaks free in "+c.netTime.ToString("0.0")+" s    /    Stay within 2.6 m";
            ratio=c.work;gauge="KNOT";
            return;
        }
        if(c.spill>0 && Distance(p,c.escapeOrigin)>7){
            action="Return to the escape site";help="Set the net beside the hearse, clear of the wheels.";
            return;
        }
        if(p.y>2.05f && c.offer.Study && c.spill==0){
            goal=p.x>c.offer.House.x+3.9f && p.z<c.offer.House.z+3.1f?StairFoot(c):StairTop(c);
            dest="Stairs down";action="Go downstairs";help="Set the net across a ground-floor passage.";
            return;
        }
        if(c.netState==Snare.Packed){
            action=c.guard>0?"The runner broke free":validPreview?"Q    Set the net on the green line":"Face an open patch of floor";
            help="Aim across a doorway. The net opens two steps ahead.";
        }else{
            action=c.netState==Snare.Opening?"Opening the net…":"Drive the runner across the gold net";
            help=c.guard>0?"Move behind the runner. You can walk through the net.":"Flank the runner    /    Q    Move the net to the green line";
            if(Clear(p,c.netLeft))Mark((c.netLeft+c.netRight)*.5f+Vector3.up,"NET",Brass);
        }
    }
}
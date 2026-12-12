using UnityEngine;

public partial class Funeral
{
    GameObject tollLamp;
    Light tollLight;
    float riderHeight;
    int riderIndex=-1;
    void PactView(float t,bool active){
        bool show=active && S.rush>0;
        if(show && !tollLamp){
            tollLamp=Prop(roleTools[1],null,Vector3.zero);
            tollLamp.transform.localScale=Vector3.one*1.5f;
            tollLight=tollLamp.AddComponent<Light>();tollLight.range=4.8f;
            tollLight.shadows=LightShadows.None;
        }
        if(tollLamp){
            tollLamp.SetActive(show && (showFull || Distance(Local.transform.position,Wick)>1));
            if(show){
                tollLamp.transform.SetPositionAndRotation(Wick+Vector3.up*(1.25f+.08f*Mathf.Sin(t*4)),Quaternion.Euler(0,t*40,0));
                tollLight.color=Guarded?Red:Teal;
                tollLight.intensity=4+.7f*Mathf.Sin(t*5);
            }
        }
        int next=active && S.trouble>0?S.pact-1:-1;
        if(next>=0 && riderIndex!=next){riderHeight=0;riderIndex=next;}
        riderHeight=Mathf.MoveTowards(riderHeight,next>=0?1:0,Time.deltaTime*3.6f);
        if(riderHeight<=0 || !active)riderIndex=-1;
    }
    void Ride(int i,float t){
        var box=boxes[i].transform;
        float amount=Mathf.SmoothStep(0,1,riderHeight);
        var passenger=ghosts[i];
        passenger.transform.localScale=Vector3.one*(.64f*amount);
        passenger.transform.SetPositionAndRotation(box.position+box.up*(.08f+.27f*amount)+box.forward*.6f,
            box.rotation*Quaternion.Euler(-6,180,8*Mathf.Sin(t*6)*amount));
        Undertaking.Pose(passenger,"laugh",t);
    }
    bool ToLantern(int seat)=>S.rush>0 && (S.caller!=seat+1 || Alone);
    void PactHud(float mid,int seat,int held,bool ledger){
        if(ledger)return;
        string title=null,detail=null;
        var colour=Teal;
        bool free=held<0 && S.Flame(seat)<0 && S.Carry(seat)<0;
        if(S.pact>0){
            int i=S.pact-1;
            char tag=names[i][0];
            bool solo=Alone;
            bool mine=S.caller==seat+1;
            if(S.rush>0){
                int id=Interloper();
                bool block=Guarded;
                colour=block?Red:Teal;
                Mark(Wick+Vector3.up*2,wickNames[S.wick]+"   /   "+S.rush+"s",colour);
                if(id>=0)Mark(Bones(id)+Vector3.up*2.48f,block?"Blocking the light":"Drawn to the light",Red);
                title="Pact "+tag+"    /    "+wickNames[S.wick]+"    /    "+S.rush+"s";
                detail=block?(S.bottles<=0?"Catch "+names[id][0]+" to free the lantern":S.water>0?"Water ready in "+S.water+"s. Or catch "+names[id][0]+".":
                    "Aim at "+names[id][0]+" and use Q to clear the light"):
                    mine && !solo?"Keep carrying. A friend must light it before staging.":
                    !free && held!=i?"Free your hands to light the lantern":Interact+"    Light the lantern for a one-sign rite";
            }else{
                colour=Red;
                title="Stowaway on "+tag+"    /    "+S.trouble+"s";
                Mark(boxes[i].transform.position+Vector3.up*1.9f,"Rescue "+tag,Red);
                detail=solo?(S.bottles>0?Interact+"    Spend a splash at the lid":"No water. Continue to the chapel."):
                    mine?"A friend can help at the coffin lid":!free && held!=i?"Free your hands to help":Interact+"    Rescue "+Worker(S.caller-1)+" at the lid";
            }
        }else if(held>=0 && Eligible(Local,held)){
            colour=Brass;
            title="Q   Take the pact    /    "+wickNames[S.Get(held).lamp]+"    /    +$"+S.award;
            detail=Alone?"Light it yourself or risk a stowaway":"A friend lights it. A miss brings a stowaway.";
        }else if(free && S.CanAnswer(seat)){
            title="V    Answer "+Worker(S.reader-1)+"    /    "+signNames[S.called];
            detail="Your voice completes one sign from anywhere";
        }else if(held>=0 && S.Get(held).deal>=Shift.LitPact && !S.Has(held,Shift.Blessed)){
            title=S.Get(held).deal==Shift.LitPact?"One sign left    /    +$"+S.award+" on burial":"Rescued    /    Two signs left";
            detail="Bring the coffin to the chapel";
        }
        if(title==null)return;
        float y=184;
        RectFill(mid-219,y,438,66,Fade(Ink,.91f));
        RectFill(mid-219,y,3,66,colour);
        Text(mid-214,y+5,428,29,title,18,colour,true);
        Text(mid-214,y+31,428,26,detail,15,Chalk,true);
    }
}

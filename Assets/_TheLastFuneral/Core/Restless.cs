using UnityEngine;
using Unity.Netcode;

public partial class Funeral
{
    [System.Serializable] public class SkeletonSettings {
        [Range(1.8f,5)] public float shoutReach=3.05f;
        [Range(.45f,2)] public float windup=1.05f;
        [Range(3,16)] public int rest=8;
        [Range(1,12)] public int alarm=5;
    }
    public SkeletonSettings skeletons=new();
    readonly float[] screamAt=new float[3];
    readonly float[] shoveAt=new float[3],haulAt=new float[3],lowerAt=new float[3];
    readonly Vector3[] haulStart=new Vector3[3],lowerStart=new Vector3[3];
    readonly Quaternion[] haulTurn=new Quaternion[3],lowerTurn=new Quaternion[3];
    readonly float[] shovelAt=new float[4];
    readonly float[] haulScale=new float[3],lowerScale=new float[3];
    readonly Light[] shriekLights=new Light[3];
    float threatFlash;
    void ClearMotion(){
        for(int i=0;i<3;i++)shoveAt[i]=haulAt[i]=lowerAt[i]=screamAt[i]=-10;
        for(int i=0;i<4;i++)shovelAt[i]=-10;
        threatFlash=stageFlash=-10;
    }
    // Wind up in place. A catch, a stun, an obstruction, a dodge or playing dead cancels the hit.
    bool Shout(ref Shift s,int index,ref Shift.Client v){
        if(s.level==0 || !s.Has(index,Shift.Loose) || v.carrier>0 || v.stun>0 || index==1 && s.dance>0){
            v.shouting=0;return false;
        }
        Vector3 at=Bones(index);
        bool Exposed(NetworkObject player){
            if(!player || Slot(player)<0 || Act(Slot(player))==3)return false;
            var p=player.transform.position;
            return Distance(at,p)<skeletons.shoutReach && Mathf.Abs(p.y-at.y-1)<1.56f && Clear(at,p);
        }
        if(v.shouting>0){
            int slot=v.shouting-1;var who=Seat(slot);
            if(!Exposed(who)){v.shouting=0;return false;}
            if(Time.time<screamAt[index])return true;
            v.shouting=0;
            if(s.Frighten(slot,skeletons.alarm))ScreamRpc(index,slot,true,at);
            return true;
        }
        if(v.resting>0 || s.chorus>0 || s.remaining>s.duration-3)return false;
        for(int seat=0;seat<4;seat++){
            if(s.Stats(seat).fright>0 || !Exposed(Seat(seat)))continue;
            v.shouting=seat+1;v.resting=skeletons.rest;s.chorus=3;
            screamAt[index]=Time.time+skeletons.windup;
            ScreamRpc(index,seat,false,at);
            return true;
        }
        return false;
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void ScreamRpc(int index,int seat,bool landed,Vector3 at){
        NightAudio.At(landed?"laugh":"rattle",at);
        if(landed){
            shoveAt[index]=Time.time;
            if(!Application.isBatchMode)Rites.Burst("escape",at);
            if(Local && Slot(Local)==seat)threatFlash=Time.time+.65f;
        }
    }
    void Danger(int seat){
        int enemy=-1;
        for(int j=0;j<3;j++)if(S.Get(j).shouting==seat+1)enemy=j;
        var seconds=S.Stats(seat).fright;
        if(threatFlash>Time.time)Stamp(vignette,0,top,width,screenH,Fade(Poppy,(threatFlash-Time.time)*1.22f));
        if(enemy<0 && seconds<=0)return;
        float mid=width*.5f;
        Cut(mid-216,270,432,39,enemy>=0?Poppy:Wine);
        Type(mid-212,270,424,39,enemy>=0?"SHRIEK   "+(char)('A'+enemy)+"    /    Catch, dodge or play dead":"RATTLED    /    Slowed for "+seconds+"s",16,Color.white,true);
    }
    void WarnRunner(int i,bool warning,float time){
        if(Application.isBatchMode)return;
        if(warning && !shriekLights[i]){
            shriekLights[i]=Aura(ghosts[i],Poppy,3.7f);
            shriekLights[i].transform.localPosition=new Vector3(0,1.15f,.47f);
        }
        if(!shriekLights[i])return;
        shriekLights[i].enabled=warning;
        if(warning)shriekLights[i].intensity=5+2.2f*Mathf.Sin(12*time);
    }
    void StartMotion(int slot,string cue,int i){
        if(cue is "bury" or "shovel" or "fill" or "dig"){
            shovelAt[slot]=Time.time;
        }
        if(cue=="catch"){
            haulAt[i]=Time.time;
            haulStart[i]=ghosts[i].transform.position;haulScale[i]=ghosts[i].transform.localScale.x;
            haulTurn[i]=ghosts[i].transform.rotation;
            if(Local && slot==Slot(Local))swingUntil=Time.time+.29f;
        }
        if(cue=="place"){
            lowerAt[i]=Time.time;
            lowerScale[i]=ghosts[i].transform.localScale.x;lowerStart[i]=ghosts[i].transform.position;lowerTurn[i]=ghosts[i].transform.rotation;
        }
    }
    void Cradle(int i,Transform holder,bool first,float t,ref Vector3 point,ref Quaternion rot,float scale){
        var basis=first && eyes?eyes.transform:holder;
        float bob=.018f*Mathf.Sin(t*6.3f+i);
        // Anchor the rib cage instead of the model's feet. The head clears the aiming line.
        Vector3 centre=basis.TransformPoint(first?new Vector3(.015f,-.249f+bob,.764f):new Vector3(.018f,.045f+bob,.456f));
        rot=basis.rotation*Quaternion.Euler(-15,168,71+3*Mathf.Sin(t*4.7f));
        point=centre-rot*new Vector3(0,.88f*scale,.03f);
        float u=Mathf.SmoothStep(0,1,(Time.time-haulAt[i])/.32f);
        if(u<1){
            Vector3 rib=haulStart[i]+haulTurn[i]*new Vector3(0,.88f*haulScale[i],.03f);
            rot=Quaternion.Slerp(haulTurn[i],rot,u);
            point=Vector3.Lerp(rib,centre,u)+Vector3.up*(.13f*Mathf.Sin(u*Mathf.PI))-rot*new Vector3(0,.88f*scale,.03f);
        }
    }
    System.Collections.IEnumerator SoilStrike(Vector3 point,string cue,int round){
        yield return new WaitForSeconds(.21f);
        if(S.round!=round || LobbyOpen)yield break;
        NightAudio.At("dig",point);
        if(!Application.isBatchMode)Rites.Burst("dig",point+Vector3.up*.1f);
        if(cue=="bury")Effect("bury",point);
    }
    void WorkStroke(GameObject body,GameObject tool,int seat,bool first){
        float u=Mathf.Clamp01((Time.time-shovelAt[seat])/.57f);
        float Drop(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,u));
        float thrust=Drop(.06f,.38f)-Drop(.39f,.73f);
        float cast=Drop(.36f,.76f)-Drop(.76f,1);
        float start=1-Drop(0,.1f);
        Transform basis=body.transform;
        Vector3 topGrip=first?
            new Vector3(.239f-.144f*thrust-.134f*cast,-.143f-.146f*thrust+.047f*cast-.04f*start,.55f+.14f*thrust):
            new Vector3(.232f-.13f*thrust-.12f*cast,1.26f-.318f*thrust+.093f*cast,.40f+.151f*thrust);
        Vector3 down=first?new Vector3(-.74f-.14f*cast,-.30f-.46f*thrust+.89f*cast,.53f+.26f*thrust):
            new Vector3(-.44f+.19f*thrust-.19f*cast,-.74f-.35f*thrust+.43f*cast,.38f+.056f*thrust+.33f*cast);
        var top=basis.TransformPoint(topGrip);
        var aim=basis.TransformDirection(down.normalized);
        // Keep the face of the blade visible as the shaft rolls through the cast.
        var rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(basis.forward,aim),-aim);
        float scale=first?.84f:1;
        tool.transform.localScale=Vector3.one*scale;
        tool.transform.SetPositionAndRotation(top,rotation);
        Undertaking.Reach(body,true,top);
        Undertaking.Reach(body,false,top+rotation*Vector3.down*(first?.265f:.35f));
        tool.transform.SetPositionAndRotation(top,rotation);
    }
}
public partial struct Shift
{
    public int chorus;
    public bool Frighten(int seat,int points){
        if(phase!=Active || seat<0 || seat>3 || Stats(seat).fright!=0)return false;
        var r=Stats(seat);r.fright=2;SetRecord(seat,r);
        Alert(points);return true;
    }
}

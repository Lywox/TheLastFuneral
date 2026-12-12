using UnityEngine;

public partial class Funeral
{
    Camera dolly;
    bool endCamera;
    float ending;
    int lastPlot;
    bool Finale=>endCamera && S.phase>Shift.Active && Time.unscaledTime-ending<3.8f;
    float Opening=>6.5f-(float)(dawn.Value-net.ServerTime.Time);
    void SceneBeat(){
        if(Application.isBatchMode)return;
        if(S.phase>Shift.Active && !endCamera){
            endCamera=true;ending=Time.unscaledTime;lastPlot=0;
            for(int j=1;j<3;j++)if(S.Get(j).lowered>S.Get(lastPlot).lowered)lastPlot=j;
        }
        if(!Intro && !Finale){if(dolly)dolly.enabled=false;return;}
        if(!dolly){
            dolly=new GameObject("Midnight crane").AddComponent<Camera>();
            dolly.depth=40;dolly.nearClipPlane=.06f;dolly.farClipPlane=155;
        }
        dolly.enabled=true;
        dolly.fieldOfView=53;
        Vector3 from,to;
        if(Intro){
            float t=Opening;
            if(t<3.2f){
                from=Vector3.Lerp(new Vector3(18,18,-24),new Vector3(8,10,-15),t/3.2f);
                to=new Vector3(0,3,11);
            }else{
                from=Vector3.Lerp(new Vector3(-5,2.5f,-11),new Vector3(-1,1.3f,-8),(t-3.2f)/3.3f);
                to=new Vector3(0,.85f,-4);
            }
        }else {
            float t=Time.unscaledTime-ending;
            var grave=Plot(lastPlot);
            from=grave+new Vector3(2-.45f*t,2.7f-.25f*t,-4.3f);
            to=grave+Vector3.up*.5f;
            if(S.phase==Shift.Won && t>2.4f)filled[lastPlot].transform.localRotation=Quaternion.Euler(0,180,Mathf.Sin(t*40)*2);
        }
        dolly.transform.position=from;dolly.transform.LookAt(to);
    }
    void StoryText(){
        RectFill(0,top,width,58-top,Color.black);RectFill(0,639,width,81-top,Color.black);
        string title=Intro?"R I V E R H I L L      /      0 0 : 0 0":S.phase==Shift.Won?"S U N R I S E":"F I N A L    N O T I C E";
        Text(0,5,width,48,title,15,Brass,true);
        string line=S.Odd && Intro?(Opening<2?"Seven jobs. One night.":Opening<4?"The mourners have a few requests.":"First, put the dead back in their boxes."):
            S.Odd && S.phase==Shift.Won?"Seven jobs done. Nobody tell the boss.":S.Heist && Intro?(Opening<2?"Three bodies. Three stolen souls.":Opening<4?"The Collector keeps them in lanterns.":"Steal them back. Then take his heart."):
            S.Heist && S.phase==Shift.Won?(S.stolenSeal!=0?"We stole his heart. And his fortune.":"Three souls free. One heart across the river."):
            Intro && S.Long?(Opening<2?"The bell woke the dead.":Opening<4?"Three registers. Nine missing souls.":"Bring them home, then break the curse."):Intro?(Opening<1.8f?"Your first shift.":Opening<3.25f?"Three funerals.":"Unfortunately, all three clients have left."):
            S.phase==Shift.Won && S.Long?"At sunrise, the bell fell silent.":S.phase==Shift.Won?(Time.unscaledTime-ending<2.45f?"Finally, some peace.":"Was that a knock?"):
            S.phase==Shift.Expired?"The morning shift found the skeletons.":"The guests would like a refund.";
        Text(0,641,width,47,line,23,Chalk,true,true);
        if(Intro) Text(0,688,width,22,"SPACE    /    Skip for the crew",14,Dim,true);
    }
}

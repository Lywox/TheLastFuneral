using UnityEngine;
using Unity.Netcode;

public partial class Funeral {
    GameObject collectorBody,collectorLamp,exitLight,sealBook;
    Light searchLight;
    readonly GameObject[] loot=new GameObject[3];
    readonly Light[] auras=new Light[3];
    Vector3 oldHunter;
    readonly float[] transit=new float[3];
    readonly Vector3[] launchPoint=new Vector3[3];
    float stepAfter,stageFlash;
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void HeistSoundRpc(int op,int seat,int arg,Vector3 point,int light=-1){
        string sound=op switch{
            Snag=>arg<0?"knock":"rattle",Pick=>"candle",Settle=>"bless",HandOver=>"net",PutDown=>"drop",
            RescueCrew=>"lock",Dash=>"stepStone",Lure=>"bell",Cash=>"accept",_=>"bell"
        };
        if(op==Snag && arg<0 && Local && seat==Slot(Local))NightAudio.Play("knock");
        else NightAudio.At(sound,point);
        if(op==HandOver && light>=0){
            // Both hands and the arc animate immediately, even before snapshot replication.
            transit[light]=Time.time+.41f;launchPoint[light]=point+Vector3.up*.24f;
        }
        if(op!=Snag && op!=Dash){
            gesture[seat]=op==Lure?"bell":op==HandOver?"net":"wave";gestureEnd[seat]=Time.time+.49f;
        }
        if(!Application.isBatchMode && op is Settle or RescueCrew or Cash)Rites.Burst("bless",point);
        if(op==Dash)return;
        if(op==Settle && S.ActIndex==Shift.Procession)return;
        Say(op switch {
            Pick=>Worker(seat)+(S.ActIndex==Shift.EscapeRun?" took the heart!":" took light "+(char)('A'+arg)),
            Settle=>"Soul "+(char)('A'+arg)+" is home.",
            HandOver=>Worker(seat)+" passed to "+Worker(arg),
            PutDown=>"Light set down. Anyone can take it.",
            RescueCrew=>Worker(seat)+" freed "+Worker(arg),
            Lure=>Worker(seat)+" rang a decoy bell.",
            Snag=>arg<0?"Collector winding up! Dodge or pass.":Worker(seat)+" dropped the light! Help them up.",
            Cash=>"Seal stolen. The Collector moves faster!",
            _=>"The debt is paid."
        });
    }
    Light Aura(GameObject obj,Color color,float range){
        var gl=new GameObject("Wick");
        gl.transform.SetParent(obj.transform,false);
        var glow=gl.AddComponent<Light>();glow.color=color;glow.range=range;glow.shadows=LightShadows.None;
        glow.intensity=4;return glow;
    }
    void ShowHunt(bool playing,float t){
        if(Application.isBatchMode)return;
        bool play=playing && S.Heist && S.Job==0, final=play && S.ActIndex==Shift.EscapeRun;
        bool show=play && ChaseAct(S.ActIndex);
        if(show && !collectorBody){
            collectorBody=Undertaking.Make("Bones");
            collectorBody.name="The Collector";
            collectorBody.transform.localScale=Vector3.one*1.56f;
            collectorLamp=Prop(roleTools[1],Undertaking.Grip(collectorBody),Vector3.zero);
            collectorLamp.transform.localScale=Vector3.one*.86f;
            searchLight=Aura(collectorBody,new Color(1,.048f,.026f),6.4f);
            searchLight.transform.localPosition=new Vector3(0,1,.59f);
        }
        if(collectorBody){
            if(show && !collectorBody.activeSelf)oldHunter=keeper.Value;
            collectorBody.SetActive(show);
        }
        if(show){
            var tr=collectorBody.transform;
            var pos=keeper.Value;
            var delta=pos-oldHunter;delta.y=0;
            bool moving=delta.sqrMagnitude>.0016f;
            bool fast=S.pursuit>0 || S.feint>0;
            if(moving)tr.rotation=Quaternion.Slerp(tr.rotation,Quaternion.LookRotation(delta),1-Mathf.Exp(-Time.deltaTime*13));
            tr.position=oldHunter=Distance(oldHunter,pos)>3?pos:Vector3.Lerp(oldHunter,pos,1-Mathf.Exp(-Time.deltaTime*18));
            Undertaking.Pose(collectorBody,S.dazed>0?"stun":S.tell>0?"laugh":moving?fast?"run":"walk":"idle",t*(fast?1.28f:.83f));
            Undertaking.Reach(collectorBody,true,tr.TransformPoint(new Vector3(.43f,1.35f+.11f*Mathf.Sin(5*t),.39f)));
            HangLantern(collectorLamp.transform,Undertaking.Grip(collectorBody),tr.rotation,t);
            searchLight.color=S.dazed>0 || S.feint>0?Teal:new Color(1,.055f,.016f);
            searchLight.intensity=(S.tell>0?18:8)+Mathf.Sin(t*9);
            if(moving && t>stepAfter){NightAudio.At("boneStep",pos);stepAfter=t+(fast?.26f:.47f);}
        }
        for(int i=0;i<3;i++){
            bool visible=play && S.Relic(i);
            if(!visible){if(loot[i])loot[i].SetActive(false);continue;}
            if(!loot[i]){
                loot[i]=Prop(roleTools[1],null,Vector3.zero);
                auras[i]=Aura(loot[i],Teal,3.55f);
            }
            var carrier=Seat(S.Get(i).courier-1);
            bool mine=carrier && carrier==Local && !showFull;
            var p=LightPoint(i)+Vector3.up*(1.28f+.075f*Mathf.Sin(t*4));
            if(carrier)p=carrier.transform.position+carrier.transform.forward*.63f+carrier.transform.right*.4f+Vector3.up*.02f;
            if(mine && eyes)p=eyes.transform.TransformPoint(new Vector3(.265f,-.224f,.53f));
            if(Time.time<transit[i] && carrier)p=Arc(launchPoint[i],p,1-(transit[i]-Time.time)/.41f);
            loot[i].SetActive(carrier || showFull || Distance(p,Local.transform.position)>.9f);
            loot[i].transform.SetPositionAndRotation(p,Quaternion.Euler(0,carrier?carrier.transform.eulerAngles.y:t*46,Mathf.Sin(t*3)*5));
            loot[i].transform.localScale=Vector3.one*(mine?.41f:carrier?.95f:1.65f);
            auras[i].color=final?new Color(1,.15f,.075f):new Color(.11f,1,.83f);
            auras[i].intensity=mine?.38f:4.4f;
        }
        if(final && !exitLight){
            exitLight=Prop(roleTools[1],null,stops[8]+Vector3.up*2);
            exitLight.transform.localScale=Vector3.one*2.6f;
            Aura(exitLight,Teal,6);
            sealBook=Prop(roleTools[0],null,Vector3.zero);
            sealBook.transform.localScale=Vector3.one*2.2f;Aura(sealBook,Brass,4);
        }
        if(exitLight){
            exitLight.SetActive(final);sealBook.SetActive(final && S.stolenSeal==0);
            if(final)sealBook.transform.SetPositionAndRotation(stops[S.Vault(3)]+Vector3.up*(1.3f+.12f*Mathf.Sin(t*4)),Quaternion.Euler(15,t*52,0));
        }
    }
}

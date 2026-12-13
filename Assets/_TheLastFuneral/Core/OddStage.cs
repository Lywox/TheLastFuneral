using UnityEngine;
using Unity.Netcode;
using UnityEngine.Rendering;
using System.Collections;
using System.Collections.Generic;

public partial class Funeral {
    readonly List<Material> propsMat=new();
    GameObject theatre,portraitSet,matchSet,jobRoot,mascot,globe;
    readonly GameObject[] podium=new GameObject[4];
    readonly GameObject[] subjects=new GameObject[3],playersOnStage=new GameObject[4],arches=new GameObject[3];
    readonly Light[] portraitLight=new Light[3];
    readonly List<Renderer>[] lights={new(),new(),new()};
    Material amber,green,black,tracing;
    Texture2D printPhoto;
    bool exposing;
    float showPrintUntil,photoFlash;
    string printCaption;

    // Capture just the game framebuffer. One local, in-memory print, cleared each round.
    IEnumerator Expose(int mark){
        exposing=true;
        int round=S.round;
        yield return new WaitForEndOfFrame();
        exposing=false;
        if(S.Job!=Shift.Portrait || S.round!=round || S.Printed(mark))yield break;
        int size=Mathf.Min(688,Mathf.Min(Screen.height,Screen.width));
        if(!printPhoto || printPhoto.width!=size){
            if(printPhoto)Destroy(printPhoto);
            printPhoto=new Texture2D(size,size,TextureFormat.RGB24,false);
        }
        printPhoto.ReadPixels(new Rect((Screen.width-size)/2,(Screen.height-size)/2,size,size),0,0);
        printPhoto.Apply(false);
        WorkRpc(round,Shift.Portrait,mark,0);
    }
    void DisposeJobs(){
        if(printPhoto)Destroy(printPhoto);
        foreach(var mat in propsMat)if(mat)Destroy(mat);
        if(jobRoot)Destroy(jobRoot);
    }
    void ClearJobs(){
        exposing=false;showPrintUntil=photoFlash=0;
        if(printPhoto)Destroy(printPhoto);
    }
    [Rpc(SendTo.Everyone,InvokePermission=RpcInvokePermission.Server)]
    void OddSoundRpc(int job,int seat,int result,Vector3 point,int guest){
        string who=Worker(seat);
        if(job==Shift.Portrait){
            NightAudio.At("click",point);NightAudio.Play("paper");
            if(Local && Slot(Local)==seat){
                photoFlash=Time.time+.18f;showPrintUntil=Time.time+3.4f;
                printCaption=guest==0?"Exhibit "+(result+1):"With "+Worker(guest-1);
            }
            Say(guest==0?who+" got the portrait!":who+" caught "+Worker(guest-1)+" in the frame!   +$10");
        }else if(job==Shift.Rehearsal){
            NightAudio.At(result<0?"knock":result==0?"click":"accept",point);
            Say(result<0?who+" went off script. Check your cue.":result==0?who+" is ready. One more pose!":"Perfect!   "+result+" / 4");
        }else{
            if(result>=0){NightAudio.Play("bell");Say(who+" scored at "+gateNames[result]+"!");}
            else if(result==-2){NightAudio.At("laugh",point);Say("Saved! Wait for an opening.");}
            else if(result==-3){NightAudio.At("knock",point);Say("Aim for the mint gate.");}
            else if(result==-6){NightAudio.Play("paper");Say("Back to centre.");}
            else{NightAudio.At("drop",point);gesture[seat]="net";gestureEnd[seat]=Time.time+.27f;}
        }
        if(!Application.isBatchMode && (result>0 || result==0 && job!=Shift.Rehearsal))
            Rites.Burst(job==Shift.Portrait?"catch":"bless",point);
    }
    Material JobColour(Color color,bool lit=false){
        var mat=new Material(Shader.Find(lit?"Universal Render Pipeline/Lit":"Universal Render Pipeline/Unlit"));
        mat.SetColor("_BaseColor",color);propsMat.Add(mat);return mat;
    }
    GameObject Group(string title,Transform parent){
        var o=new GameObject(title);o.transform.SetParent(parent,false);return o;
    }
    GameObject Piece(Transform root,Vector3 position,Vector3 size,Material mat,PrimitiveType shape=PrimitiveType.Cube){
        var p=GameObject.CreatePrimitive(shape);
        var collider=p.GetComponent<Collider>();collider.enabled=false;Destroy(collider);
        p.transform.SetParent(root,false);p.transform.localPosition=position;p.transform.localScale=size;
        var r=p.GetComponent<Renderer>();r.sharedMaterial=mat;r.shadowCastingMode=ShadowCastingMode.Off;
        return p;
    }
    void Ring(Transform root,float radius,int count,Material mat){
        for(int j=0;j<count;j++){
            float a=360f*j/count;
            var rot=Quaternion.Euler(0,a,0);
            var mark=Piece(root,rot*Vector3.forward*radius+Vector3.up*.082f,new Vector3(radius*4.95f/count,.022f,.085f),mat);
            mark.transform.localRotation=rot;
        }
    }
    void MakePortraits(){
        portraitSet=Group("Plate photography",jobRoot.transform);
        for(int j=0;j<3;j++){
            var actor=subjects[j]=Undertaking.Make(j==0?"Runner":j==1?"Bones":"Guest6");
            actor.transform.SetParent(portraitSet.transform,false);
            portraitLight[j]=Aura(actor,Teal,4);
            portraitLight[j].transform.localPosition=new Vector3(0,1,.58f);
            Ring(actor.transform,.91f,18,green);
        }
    }
    void MakeTheatre(){
        theatre=Group("The rehearsal",jobRoot.transform);
        Ring(theatre.transform,5.6f,48,green);
        for(int k=0;k<4;k++){
            var obj=playersOnStage[k]=Undertaking.Make(k%2==0?"Bones":"Runner");
            obj.transform.SetParent(theatre.transform,false);
            obj.transform.localPosition=new Vector3((k-1.5f)*1.86f,.17f,4.75f);
            obj.transform.localRotation=Quaternion.Euler(0,180,0);
            podium[k]=Piece(theatre.transform,obj.transform.position-Vector3.up*.07f,new Vector3(1.56f,.09f,1.56f),black,PrimitiveType.Cylinder);
            Ring(obj.transform,.75f,14,amber);
            var glow=Aura(obj,k%2==0?Poppy:Jade,3.9f);glow.transform.localPosition=new Vector3(0,.91f,.62f);
        }
    }
    void MakePitch(){
        matchSet=Group("Pumpkin Cup",jobRoot.transform);
        globe=Group("Match pumpkin",matchSet.transform);
        Material flesh=JobColour(new Color(1,.3f,.023f),true);
        // Eight lobes, a crooked stalk and an illuminated face rotate together.
        for(int j=0;j<8;j++){
            var q=Quaternion.Euler(0,45*j,0);
            Piece(globe.transform,q*Vector3.forward*.211f,new Vector3(.282f,.755f,.43f),flesh,PrimitiveType.Sphere).transform.localRotation=q;
        }
        Piece(globe.transform,new Vector3(0,.41f,0),new Vector3(.10f,.09f,.10f),black,PrimitiveType.Cylinder).transform.localRotation=Quaternion.Euler(0,0,18);
        for(int k=-1;k<=1;k+=2){
            Piece(globe.transform,new Vector3(k*.126f,.08f,-.393f),new Vector3(.13f,.07f,.05f),amber).transform.localRotation=Quaternion.Euler(0,0,23*k);
        }
        for(int k=-2;k<=2;k++)
            Piece(globe.transform,new Vector3(k*.067f,-.116f+.013f*k*k,-.387f),new Vector3(.063f,k%2==0?.075f:.04f,.066f),amber);
        Aura(globe,Brass,2.6f).intensity=1.7f;
        mascot=Undertaking.Make("Bones");mascot.transform.SetParent(matchSet.transform,false);
        mascot.transform.localRotation=Quaternion.Euler(0,180,0);mascot.transform.localScale=Vector3.one*1.28f;
        Aura(mascot,Poppy,3).transform.localPosition=new Vector3(0,1,.5f);
        for(int j=0;j<3;j++){
            Transform root=(arches[j]=Group("Goal "+(j+1),matchSet.transform)).transform;
            root.localPosition=Gate(j);
            for(int k=-1;k<=1;k+=2){
                Piece(root,new Vector3(1.61f*k,1.21f,0),new Vector3(.17f,2.4f,.17f),black);
                Piece(root,new Vector3(1.61f*k,.23f,0),new Vector3(.36f,.46f,.36f),black);
                for(int n=0;n<5;n++)
                    lights[j].Add(Piece(root,new Vector3(1.61f*k,.47f+n*.402f,-.014f),new Vector3(.182f,.18f,.183f),green).GetComponent<Renderer>());
                var lamp=Prop(roleTools[1],root,new Vector3(k*1.61f,2.89f,0));
                lamp.transform.localScale=Vector3.one*1.15f;
            }
            Piece(root,new Vector3(0,2.45f,0),new Vector3(3.65f,.28f,.18f),black);
            lights[j].Add(Piece(root,new Vector3(0,2.455f,-.1f),new Vector3(3.44f,.068f,.05f),green).GetComponent<Renderer>());
            lights[j].Add(Piece(root,new Vector3(0,.088f,0),new Vector3(3.1f,.028f,.16f),green).GetComponent<Renderer>());
        }
        for(int side=-1;side<=1;side+=2)
            Piece(matchSet.transform,new Vector3(side*Pumpkin.Rail,.082f,.66f),new Vector3(.08f,.018f,7.58f),tracing);
        Piece(matchSet.transform,new Vector3(0,.082f,Pumpkin.Back),new Vector3(Pumpkin.Rail*2,.018f,.08f),tracing);
        var centre=Group("Kick off",matchSet.transform);centre.transform.position=Pumpkin.Field(Pumpkin.Spot);
        Ring(centre.transform,1.26f,24,tracing);
    }
    int litLane=-1;
    void ShowJobs(bool active,float t){
        if(Application.isBatchMode)return;
        int j=active?S.Job:0;
        if(j!=0 && !jobRoot){
            jobRoot=new GameObject("Odd Jobs");green=JobColour(Jade);amber=JobColour(Pulp*1.2f);
            black=JobColour(new Color(.112f,.073f,.08f),true);tracing=JobColour(new Color(.79f,.65f,.42f));
        }
        if(j==1 && !portraitSet)MakePortraits();
        if(j==2 && !theatre)MakeTheatre();
        if(j==3 && !matchSet)MakePitch();
        if(portraitSet)portraitSet.SetActive(j==1);
        if(theatre)theatre.SetActive(j==2);
        if(matchSet)matchSet.SetActive(j==3);
        if(j==1)for(int i=0;i<3;i++){
            var obj=subjects[i];obj.SetActive(!S.Printed(i));if(S.Printed(i))continue;
            var p=Subject(i)+Vector3.up*(.24f+.09f*Mathf.Sin(3*t+i));
            var look=Local.transform.position-p;look.y=0;
            bool smile=Smiling(t,i);
            var rot=look.sqrMagnitude>.005f?Quaternion.LookRotation(look):Quaternion.identity;
            obj.transform.SetPositionAndRotation(p,rot*Quaternion.Euler(0,smile?0:155,0));
            portraitLight[i].color=smile?Jade:Poppy;
            Undertaking.Pose(obj,smile?i==0?"wave":i==1?"dance":"laugh":"idle",t);
        }else if(j==2){
            int count=CrewCount(),index=0;
            for(int i=0;i<4;i++){
                var obj=playersOnStage[i];obj.SetActive(Seat(i)!=null);
                podium[i].SetActive(obj.activeSelf);
                if(!obj.activeSelf)continue;
                float x=(index++-(count-1)*.5f)*2.04f;
                obj.transform.position=new Vector3(x,.17f,3.2f);
                podium[i].transform.position=obj.transform.position-Vector3.up*.07f;
                Undertaking.Pose(obj,stageActs[S.PoseFor(i)],Mathf.Repeat(t,1.55f));
            }
        }else if(j==3){
            if(litLane!=S.GoalLane){
                litLane=S.GoalLane;
                for(int i=0;i<3;i++)foreach(var r in lights[i])r.sharedMaterial=i==litLane?green:tracing;
            }
            mascot.transform.position=Goalie(t);Undertaking.Pose(mascot,"dance",t*1.43f);
            var target=Pitch(matchBall.Value);var delta=target-globe.transform.position;
            var motion=delta.sqrMagnitude>3?delta:delta*(1-Mathf.Exp(-Time.deltaTime*23));
            globe.transform.position+=motion;
            if(motion.sqrMagnitude>.000001f)globe.transform.Rotate(Vector3.Cross(Vector3.up,motion),motion.magnitude*130,Space.World);
        }
    }
}

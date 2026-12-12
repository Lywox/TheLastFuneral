using UnityEngine;
public partial class Funeral {
    GameObject keepsakeLetter,callRoot,coach,stretcher,pall,organ,restless,mirror,cutaway,covered,dirt,uniformCap,showPiece;
    readonly GameObject[] treasures=new GameObject[8],ties=new GameObject[2],ropes=new GameObject[2],lamps=new GameObject[3];
    Vector3 ridePos,rideDir=Vector3.right;
    int observedTurn=-1;
    float wheelTravel,steerAngle;
    int lastSeat;
    readonly GameObject[] stopLamp=new GameObject[2],reverseLamp=new GameObject[2];
    GameObject bayMark;
    bool wasRiding,atDesk;
    BoxCollider graveEdge;
    Vector3 loadingStart;
    Quaternion loadingPose;
    float deepHead,deepFoot;
    void FencePlot(CallSheet c,int mine){
        bool active=c.step>=Duty.Dig && c.step<=Duty.Fill;
        if(!active){
            if(graveEdge)graveEdge.enabled=false;
            return;
        }
        if(!graveEdge){
            var edge=Group("Open plot",null);
            graveEdge=edge.AddComponent<BoxCollider>();
            graveEdge.size=new Vector3(1.22f,1.31f,2.26f);
        }
        if(!graveEdge.enabled || graveEdge.transform.position.y==0){
            graveEdge.transform.position=c.cot+Vector3.up*.62f;
            graveEdge.enabled=true;
        }
        var delta=Local.transform.position-c.cot;
        if(Mathf.Abs(delta.x)<.87f && Mathf.Abs(delta.z)<1.37f){
            float side=Mathf.Abs(delta.x)<.08f?(mine%2==0?-1:1):Mathf.Sign(delta.x);
            var motor=Local.GetComponent<CharacterController>();
            motor.Move(Vector3.right*(side*1.17f-delta.x));
        }
    }
    int printedId=-1,shownKind=-1;
    Duty seenStep;
    float seenAt,lastPipe=-1;
    int played;
    void BuildProps(){
        callRoot=Group("Riverhill dispatch",null);
        var root=callRoot.transform;
        coach=NightModels.Spawn("Coach",root);
        var stopRed=JobColour(new Color(1,.072f,.025f));
        var reverseWhite=JobColour(new Color(1,.96f,.8f));
        for(int i=0;i<2;i++){
            float side=i==0?-1:1;
            stopLamp[i]=Piece(coach.transform,new Vector3(-2.58f,.582f,.79f*side),new Vector3(.064f,.099f,.29f),stopRed);
            reverseLamp[i]=Piece(coach.transform,new Vector3(-2.58f,.582f,.516f*side),new Vector3(.064f,.099f,.155f),reverseWhite);
        }
        bayMark=Group("Hearse parking bay",root);
        var marker=JobColour(Pulp);
        for(int j=0;j<24;j++){
            float deg=j*15;
            var dash=Piece(bayMark.transform,HearseDrive.Heading(deg)*HearseDrive.Bay+Vector3.up*.105f,new Vector3(.54f,.018f,.095f),marker);
            dash.transform.localRotation=Quaternion.Euler(0,deg,0);
        }
        keepsakeLetter=NightModels.Spawn("Letter",root);
        Aura(keepsakeLetter,Jade,2.14f).transform.localPosition=Vector3.up*.39f;
        stretcher=NightModels.Spawn("Gurney",root);
        pall=NightModels.Spawn("Pall",root);
        organ=NightModels.Spawn("Organ",root);organ.transform.position=serviceDesk;
        for(int i=0;i<3;i++)lamps[i]=Piece(organ.transform,new Vector3(.62f*(i-1),1.32f,-.5f),new Vector3(.25f,.25f,.085f),JobColour(Jade),PrimitiveType.Sphere);
        for(int i=0;i<2;i++){
            ties[i]=Piece(coach.transform,new Vector3(-1.33f+(i==0?.62f:-.62f),1.45f,0),new Vector3(.1f,.06f,1.24f),JobColour(Brass,true));
            ropes[i]=Piece(root,Vector3.zero,Vector3.one,JobColour(Brass,true));
        }
        restless=Undertaking.Make("Runner");restless.transform.SetParent(root,false);
        mirror=Undertaking.Make("Bones");mirror.transform.SetParent(root,false);
        var skull=restless.transform.Find("Pelvis/Spine/Head");
        uniformCap=NightModels.Spawn("Cap",skull?skull:restless.transform);
        uniformCap.transform.localPosition=Vector3.up*(skull?.31f:1.39f);
        uniformCap.transform.localScale=Vector3.one*.84f;
        Aura(restless,Jade,2.45f).transform.localPosition=new Vector3(.2f,1.3f,.49f);
        cutaway=Undertaking.Make("Plot");cutaway.transform.SetParent(root,false);
        covered=Undertaking.Make("Filled");covered.transform.SetParent(root,false);
        dirt=Prop(moundArt,root,Vector3.zero);
        for(int i=0;i<8;i++){
            var ob=treasures[i]=NightModels.Spawn(Dispatch.Object[i],root);
            Aura(ob,Brass,2.85f).transform.localPosition=Vector3.up*.34f;
            ob.SetActive(false);
        }
    }
    static Vector3 ExitPoint(Vector3 centre,Vector3 right,Vector3 forward,float side,int place){
        // Test both doors and both ends against the actual walkable space.
        for(int i=0;i<8;i++){
            var trial=centre+right*side*(i%2==0?1:-1)*(i<4?1.78f:.68f)+
                forward*(place<2?1:-1)*(i%4<2?1:-1)*(i<4?.81f:3.24f);
            if(!Clear(centre,trial))continue;
            int n=Physics.OverlapCapsuleNonAlloc(trial+Vector3.up*.48f,trial+Vector3.up*1.68f,.39f,overlaps,~0,QueryTriggerInteraction.Ignore);
            bool open=true;
            for(int k=0;k<n;k++)if(overlaps[k].GetComponentInParent<Churchyard>()){open=false;break;}
            if(open)return trial+Vector3.up*1.1f;
        }
        return centre+right*side*.53f+forward*(place<2?.84f:-.84f)+Vector3.up*1.1f;
    }
    void PutInSeat(CallSheet c,int seat){
        bool riding=c.Riding(seat);
        if(!riding && !wasRiding)return;
        Vector3 right=Vector3.Cross(Vector3.up,rideDir);
        int place=0;
        if(c.driver!=seat){
            place=1;
            for(int i=0;i<seat;i++)if(i!=c.driver && c.Riding(i))place++;
        }
        if(riding)lastSeat=place;
        else place=lastSeat;
        float side=place%2==0?-1:1;
        var dest=ridePos+rideDir*(place<2?.67f:-1.11f)+right*side*(place<2?.44f:.92f)+Vector3.up*1.54f;
        if(!riding){
            var centre=c.Car;
            dest=ExitPoint(centre,right,rideDir,side,place);
        }
        var motor=Local.GetComponent<CharacterController>();
        motor.enabled=false;
        Local.transform.SetPositionAndRotation(dest,Quaternion.LookRotation(rideDir));
        motor.enabled=true;wasRiding=riding;
    }
    void CallView(){
        if(!OnDuty)return;
        var c=Run;float t=Time.time,dt=Time.deltaTime;
        int mine=Slot(Local);
        if(!paused && !typing && (atDesk!=c.Desk || c.Desk && !Cursor.visible)){
            picker=0;pointer=false;atDesk=c.Desk;
            Cursor.visible=atDesk;Cursor.lockState=atDesk?CursorLockMode.None:CursorLockMode.Locked;
        }
        bool changed=printedId!=c.serial || seenStep!=c.step;
        if(changed){
            printedId=c.serial;seenStep=c.step;seenAt=t;played=-1;
            if(c.step==Duty.Phone)NightAudio.Play("bell");
            if(c.step==Duty.Strap || c.step==Duty.Dig || c.step==Duty.Play || c.step==Duty.Chapel){
                NightAudio.Play(c.step==Duty.Play?"organ":"lock");
            }
            if(c.step==Duty.Catch && c.spill>0)Say("Loose cargo! Catch them here and reload.");
            if(c.step==Duty.Receipt){
#if !PARISH_QA
                savings+=Mathf.Max(1,c.paid/4);
                PlayerPrefs.SetInt("CompanyFunds",savings);
                PlayerPrefs.SetInt("HouseCallsCompleted",PlayerPrefs.GetInt("HouseCallsCompleted")+1);
                PlayerPrefs.SetInt("HouseCallsBest",Mathf.Max(PlayerPrefs.GetInt("HouseCallsBest"),c.paid));
                PlayerPrefs.Save();
#endif
            }
        }
        float blend=changed || observedTurn!=c.realign?1:1-Mathf.Exp(-19*dt);
        observedTurn=c.realign;
        wheelTravel=Mathf.Lerp(wheelTravel,c.travel,blend);
        steerAngle=Mathf.Lerp(steerAngle,c.helm,blend);
        ridePos=Vector3.Lerp(ridePos,c.Car,blend);
        rideDir=Vector3.Slerp(rideDir,c.Facing,blend);
        PutInSeat(c,mine);FencePlot(c,mine);NightAudio.Engine(c.Riding(mine),c.speed);
        if(Application.isBatchMode)return;
        if(!callRoot)BuildProps();
        callRoot.SetActive(true);
        var a=c.offer;
        var s=c.step;
        coach.transform.SetPositionAndRotation(ridePos,Quaternion.LookRotation(rideDir)*Quaternion.Euler(0,-90,0));
        float transfer=Mathf.Clamp01((t-seenAt)/.56f);
        bool loading=s==Duty.Strap && transfer<1;
        if(s==Duty.Strap && changed){
            loadingStart=restless.transform.position;
            loadingPose=restless.transform.rotation;
        }
        NightModels.Roll(coach,wheelTravel,s==Duty.Lift?2.8f:s==Duty.Strap?Mathf.SmoothStep(2.8f,0,(transfer-.6f)*2.5f):s==Duty.Back?c.noise*.012f:0,steerAngle);
        bayMark.SetActive(c.Trip);bayMark.transform.position=c.Parking;
        for(int j=0;j<2;j++){
            stopLamp[j].SetActive(c.tailLights==1);
            reverseLamp[j].SetActive(c.tailLights==2);
        }
        for(int i=0;i<2;i++)ties[i].SetActive(s==Duty.Back || s==Duty.Strap && c.beat>i);
        keepsakeLetter.SetActive(CanCollect(c));
        keepsakeLetter.transform.SetPositionAndRotation(LetterAt(c)+Vector3.up*(1.16f+.056f*Mathf.Sin(t*3)),Quaternion.Euler(-15,150+45*Mathf.Sin(t*1.54f),0));
        if(shownKind!=a.kind){
            if(showPiece)showPiece.SetActive(false);
            shownKind=a.kind;showPiece=treasures[a.kind];
        }
        bool laid=s==Duty.Lift;
        bool hunt=s==Duty.Catch;
        restless.SetActive(laid || hunt || loading);
        if(loading){
            Vector3 end=coach.transform.TransformPoint(-2.09f,.985f,0);
            var turn=Quaternion.LookRotation(rideDir)*Quaternion.Euler(90,0,0);
            float u=Mathf.SmoothStep(0,1,transfer*1.12f);
            restless.transform.SetPositionAndRotation(Vector3.Lerp(loadingStart,end,u)+Vector3.up*(Mathf.Sin(u*Mathf.PI)*.51f),Quaternion.Slerp(loadingPose,turn,u));
        }
        mirror.SetActive(hunt && a.kind==6);
        uniformCap.SetActive(a.kind==0);
        if(hunt){
            var target=c.patient;
            Vector3 dir=target-restless.transform.position;dir.y=0;
            var rotation=dir.sqrMagnitude>.002f?Quaternion.LookRotation(dir):restless.transform.rotation;
            if(CanCatch(c))rotation=Quaternion.LookRotation(c.axis.sqrMagnitude>.2f?c.axis:Vector3.back);
            restless.transform.position=Vector3.Lerp(restless.transform.position,target,blend);
            restless.transform.rotation=Quaternion.Slerp(restless.transform.rotation,rotation,blend);
            Undertaking.Pose(restless,CanCatch(c)?(a.kind==2?"wave":"alert"):a.kind==7?"dance":"run",t);
            if(mirror.activeSelf){
                mirror.transform.position=2*(c.spill>0?c.Car:a.House)-c.patient;
                Undertaking.Pose(mirror,"dance",t);
            }
        }
        bool rest=s>=Duty.Dig && s<=Duty.Fill;
        deepHead=Mathf.MoveTowards(deepHead,c.head,dt*4.5f);
        deepFoot=Mathf.MoveTowards(deepFoot,c.foot,dt*4.5f);
        stretcher.SetActive(c.Haul || s==Duty.Play);
        if(stretcher.activeSelf){
            var bed=stretcher.transform;
            var aim=Quaternion.LookRotation(c.axis)*Quaternion.Euler(0,0,c.lean*.135f*Mathf.Sin(t*5));
            bed.SetPositionAndRotation(Vector3.Lerp(bed.position,c.cot,blend),Quaternion.Slerp(bed.rotation,aim,blend));
            if(laid){
                float k=Mathf.SmoothStep(0,1,(t-seenAt)/.49f);
                restless.transform.SetPositionAndRotation(bed.TransformPoint(0,k*1.12f,-k*.76f),bed.rotation*Quaternion.Euler(90*k,0,0));
                Undertaking.Pose(restless,"idle",t);
            }
        }
        showPiece.SetActive(s==Duty.Find || hunt || s==Duty.Play || laid);
        if(showPiece.activeSelf){
            var tr=showPiece.transform;
            tr.localScale=Vector3.one;tr.rotation=Quaternion.Euler(0,158+Mathf.Sin(t)*33,0);
            if(s==Duty.Find)tr.position=Souvenir(c)+Vector3.up*(1.19f+.08f*Mathf.Sin(t*3));
            else if(s==Duty.Play){
                tr.position=serviceDesk+new Vector3(a.Wish==Dispatch.Finale.Pulse?(c.Needle-.5f)*2:0,1.99f,-.62f);
                if(a.Wish==Dispatch.Finale.Pose)tr.rotation=Quaternion.Euler(0,180,0);
            }
            else if(a.kind==6){
                var head=restless.transform.Find("Pelvis/Spine/Head");
                tr.SetPositionAndRotation(head.TransformPoint(0,.31f,0),head.rotation);tr.localScale=Vector3.one*.79f;
            }else{
                tr.position=Undertaking.Grip(restless).position+Vector3.up*.065f;
                tr.localScale=Vector3.one*.69f;
            }
        }
        pall.SetActive(s==Duty.Chapel || s==Duty.Play || s==Duty.Grave || rest);
        if(pall.activeSelf){
            if(!rest)pall.transform.SetPositionAndRotation(stretcher.transform.TransformPoint(0,.94f,0),stretcher.transform.rotation);
            else{
                float y=.91f-(deepHead+deepFoot)*.141f;
                pall.transform.SetPositionAndRotation(c.cot+Vector3.up*y,Quaternion.Euler((deepHead-deepFoot)*9,0,0));
            }
        }
        for(int i=0;i<2;i++){
            ropes[i].SetActive(s==Duty.Lower);
            if(s==Duty.Lower){
                float y=1.11f-(i==0?deepHead:deepFoot)*.202f;
                ropes[i].transform.position=c.cot+new Vector3(0,y,i==0?.65f:-.65f);
                ropes[i].transform.localScale=new Vector3(1.85f,.077f,.11f);
            }
        }
        cutaway.SetActive(rest || s==Duty.Grave);
        cutaway.transform.position=plots[a.plot]+Vector3.up*.027f;
        covered.SetActive(s==Duty.Receipt);covered.transform.position=cutaway.transform.position;
        dirt.SetActive(rest && s!=Duty.Lower);
        dirt.transform.position=plots[a.plot];
        dirt.transform.localScale=new Vector3(1,s==Duty.Fill?c.work*.01f:1-c.work*.01f,1);
        int cue=-1;
        if(s==Duty.Play){
            int cycle=Mathf.FloorToInt(c.clock/.67f)%(a.Beats+3);
            if(cycle<a.Beats && c.clock%.67f<.46f)cue=a.Note(cycle);
            if(a.Wish!=Dispatch.Finale.Pose && cue>=0 && played!=cycle && t-lastPipe>.35f && c.span>1.5f){
                NightAudio.Pipe(cue);lastPipe=t;
            }
            played=cycle;
        }
        for(int i=0;i<3;i++)lamps[i].SetActive(i==cue);
    }
}

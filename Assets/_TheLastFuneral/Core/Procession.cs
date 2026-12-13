using UnityEngine.Rendering.Universal;
using UnityEngine;

public partial class Funeral
{
    public GameObject coffinArt;
    public GameObject[] roleTools;
    public GameObject altarArt, bookArt, candleArt, waterArt;
    public GameObject moundArt;
    readonly GameObject[] mounds=new GameObject[3],handTools=new GameObject[4],staffTools=new GameObject[4];
    readonly int[] issued={-1,-1,-1,-1};
    readonly float[] strideEnd=new float[3];
    GameObject arms,disguise,shipment;
    readonly float[] walkingUntil=new float[4],stepSpeed=new float[4];
    float fogTarget;
    int armsRole=-1,armShade=-1;
    readonly int[] shades={-1,-1,-1,-1};
    void SyncGraves(Shift now){
        for(int i=0;i<3;i++){
            var p=plots[now.Get(i).plot]+Vector3.up*.025f;
            graves[i].transform.position=filled[i].transform.position=mounds[i].transform.position=p;
            lids[i].transform.localPosition=Vector3.down*.33f;
        }
        disguise.SetActive(false);
    }
    readonly Transform[] hinge=new Transform[3];
    readonly Light[] candleLight=new Light[2];
    readonly Vector3[] guestHome=new Vector3[8];
    readonly float[] rattleAt=new float[3];
    float endAt,swingUntil;
    Light handLight;
    bool lanternOn;
    readonly Vector3[,] tracks=new Vector3[3,6];
    readonly int[] trailIndex=new int[3];
    void MenuView(){
        if(!foyer || !ghosts[1])return;
        float t=Time.time;
        Concierge();
        foyer.transform.LookAt(new Vector3(-1.55f+Mathf.Sin(t*.18f)*.62f+titleMouse.x,4.8f+titleMouse.y,11));
        float show=Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Sin(t*.75f)*2));
        if(hinge[1])hinge[1].localRotation=Quaternion.Euler(0,0,-94*show);
        ghosts[1].SetActive(show>.15f); Undertaking.Pose(ghosts[1],"wave",t);
        ghosts[1].transform.SetPositionAndRotation(Dock(1)+Vector3.up*(show-.78f),Quaternion.Euler(0,125,14*Mathf.Sin(t*9)));
    }

    GameObject Prop(GameObject prefab, Transform parent, Vector3 position) {
        var go=Instantiate(prefab,parent,false);
        go.transform.localPosition=position;
        foreach(var collider in go.GetComponentsInChildren<Collider>()) collider.enabled=false;
        return go;
    }
    readonly GameObject[] guests=new GameObject[8], graves=new GameObject[3], filled=new GameObject[3],
        ghosts=new GameObject[3], lids=new GameObject[3], halos=new GameObject[3], staff=new GameObject[4];
    readonly int[] uniforms={-1,-1,-1,-1};
    readonly Vector3[] lastPosition=new Vector3[4];
    static readonly string[] models={"Priest","Undertaker","Gravedigger","Hunter"};

    partial void SetupView() {
        Churchyard.Build();
        NightAudio.Begin(); NightAudio.Mute(muted);
        if(altarArt) {
            var altar=Prop(altarArt,null,altarPoint);
            for(int j=0;j<2;j++){
                var glow=new GameObject("Votive light").AddComponent<Light>();
                glow.transform.position=altarPoint+new Vector3(j==0?-.55f:.55f,1.52f,.15f);
                glow.color=new Color(1,.52f,.17f); glow.range=4;
                candleLight[j]=glow;
            }
            if(bookArt) Prop(bookArt,altar.transform.Find("Markers/BookSocket"),Vector3.zero);
            if(candleArt) {
                Prop(candleArt,altar.transform.Find("Markers/CandlesLeftSocket"),Vector3.zero);
                Prop(candleArt,altar.transform.Find("Markers/CandlesRightSocket"),Vector3.zero);
            }
            if(waterArt) Prop(waterArt,altar.transform.Find("Markers/HolyWaterSocket"),Vector3.zero);
        }
        if(coffinArt) Prop(coffinArt,null,new Vector3(-4,.97f,-15.29f)).transform.rotation=Quaternion.Euler(0,90,0);
        for(int i=0;i<3;i++) {
            var box=boxes[i];
            box.GetComponent<MeshRenderer>().enabled=false;
            lids[i]=coffinArt ? Prop(coffinArt,box.transform,Vector3.down*.33f) : Undertaking.Make("Casket");
            lids[i].transform.SetParent(box.transform,false);
            lids[i].transform.localPosition=Vector3.down*.33f;
            halos[i]=Rites.Halo(lids[i].transform);
            halos[i].SetActive(false);
            hinge[i]=lids[i].transform.Find("CoffinLid");
            ghosts[i]=Undertaking.Make(i==1?"Bones":"Runner"); ghosts[i].SetActive(false);
            graves[i]=Undertaking.Make("Plot"); filled[i]=Undertaking.Make("Filled");
            foreach(var g in new[]{graves[i],filled[i]})
                g.transform.SetPositionAndRotation(Plot(i)+Vector3.up*.025f,Quaternion.Euler(0,180,0));
            filled[i].SetActive(false);
            mounds[i]=Prop(moundArt,null,Plot(i));
        }
        disguise=Undertaking.Make("Guest6");disguise.SetActive(false);
        shipment=Prop(waterArt,null,stops[0]); shipment.SetActive(false);
        for(int i=0;i<guests.Length;i++) {
            guests[i]=Undertaking.Make("Guest"+i);
            var pos=guestHome[i]=new Vector3((i%2==0?1:-1)*(3.1f+(i/2%2)*1.6f),0,15.83f+(i/4)*1.55f);
            guests[i].transform.SetPositionAndRotation(pos-Vector3.up*.14f,Quaternion.LookRotation(altarPoint-pos));
            Undertaking.Pose(guests[i],"sit",i);
        }
    }
    partial void UpdateView() {
        float t=(float)net.ServerTime.Time;
        bool stroke=Time.time-shovelAt[Slot(Local)]<.57f;
        int localRole=OnDuty?Role(Slot(Local)):stroke?2:Time.time<swingUntil?3:Gear(Slot(Local));
        if(!handLight){
            handLight=new GameObject("Tracking lamp").AddComponent<Light>();
            handLight.color=new Color(1,.74f,.4f); handLight.range=8; handLight.intensity=5;
        }
        handLight.enabled=Tracking && S.phase==Shift.Active;
        handLight.transform.position=Local.transform.position+Local.transform.forward*.8f+Vector3.up*.4f;
        if(S.phase==Shift.Active)endAt=t;
        if(S.phase==Shift.Won && t-endAt>2.6f && endAt>=0){
            NightAudio.Play("drop"); endAt=-1;
        }
        bool lost=S.phase==Shift.Exposed || S.phase==Shift.Expired;
        for(int j=0;j<2;j++) if(candleLight[j])
            candleLight[j].intensity=(S.platform>0 && (S.lit&(1<<j))!=0?6:.55f)+.15f*Mathf.Sin(9*t+j);
        float weather=OnDuty?Mist(Run):S.eventKind==13 && S.storm>1?1:0;
        if(weather!=fogTarget){
            fogTarget=weather;
            RenderSettings.fogDensity=Mathf.Lerp(originalFog,.065f,weather);
            Shader.SetGlobalFloat("_ParishMist",weather);
        }
        bool working=S.phase==Shift.Active && !Intro;
        ShowField(false,t);
        shipment.SetActive(false);
        shipment.transform.position=stops[S.errand]+Vector3.up*(1.1f+.06f*Mathf.Sin(t*2.7f));
        shipment.transform.rotation=Quaternion.Euler(0,60*t,0);
        shipment.transform.localScale=Vector3.one*2;
        int mineSlot=Slot(Local),roleKey=Role(mineSlot);
        if(!eyes) eyes=Local.GetComponentInChildren<Camera>(true);
        Picture(mineSlot);
        if(eyes && !Application.isBatchMode){
            eyes.GetUniversalAdditionalCameraData().renderPostProcessing=settings.post;
            if(!arms || armsRole!=roleKey){
                if(arms)Destroy(arms);
                armsRole=roleKey;armShade=-1;
                arms=Undertaking.Make("Arms"+roleKey);
                arms.transform.SetParent(eyes.transform,false);
                for(int j=0;j<4;j++){
                    var tool=handTools[j]=Prop(roleTools[j],Undertaking.Grip(arms),Vector3.zero);
                    tool.transform.localScale=Vector3.one*(j==0?.56f:.38f);
                    if(j==0)tool.transform.localPosition=new Vector3(.033f,.04f,-.026f);
                    foreach(var r in tool.GetComponentsInChildren<Renderer>()) r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }
            if(armShade!=Look(mineSlot))Wear(arms,roleKey,armShade=Look(mineSlot));
            arms.SetActive(working && !showFull && S.Job==0);
            bool occupied=Run.Carrying(mineSlot) || Held(Local.OwnerClientId)>=0 || S.Carry(mineSlot)>=0 || S.Heist && S.Flame(mineSlot)>=0;
            bool digging=stroke;
            bool tying=OnDuty && roleKey==3 && Run.step==Duty.Catch && Run.work>0;
            bool cast=Time.time<swingUntil && (!OnDuty || roleKey==3);
            string action=digging?"dig":tying?"seal":cast?"net":occupied?"carry":Time.time<gestureEnd[mineSlot]?gesture[mineSlot]:
                Local.GetComponent<CharacterController>().velocity.sqrMagnitude>.5f?"walk":"idle";
            bool reading=OnDuty && (Run.step==Duty.Play || Run.step==Duty.Committal) && roleKey==0 && Run.work>0;
            Undertaking.Pose(arms,reading?(Run.beat is 9 or 10?"seal":"book"):action,t);
            for(int j=0;j<4;j++)handTools[j].SetActive((!occupied || stroke || cast) && j==localRole && (!OnDuty || j!=1));
            handTools[2].transform.localScale=Vector3.one*.38f;
            handTools[2].transform.localPosition=new Vector3(.033f,-.026f,0);
            float swing=tying?20*Mathf.Sin(t*11):reading?-13+4*Mathf.Sin(t*2):cast?48*Mathf.Sin((swingUntil-Time.time)*6.54f):digging?Mathf.Sin(t*10)*24:Mathf.Sin(t*3)*2;
            handTools[localRole].transform.localRotation=Quaternion.Euler((localRole==0?-54:12)+swing,-12,-18);
            if(stroke)WorkStroke(arms,handTools[2],mineSlot,true);
            else if(S.Carry(mineSlot)>=0 && !cast){
                Undertaking.Reach(arms,true,eyes.transform.TransformPoint(new Vector3(.206f,-.279f,.683f)));
                Undertaking.Reach(arms,false,eyes.transform.TransformPoint(new Vector3(-.219f,-.307f,.69f)));
            }
        }
        if(disguise.activeSelf && S.Get(2).kind!=4)disguise.SetActive(false);
        for(int i=0;i<3;i++) {
            var done=S.Has(i,Shift.Buried);
            lids[i].SetActive(!S.Yard && !done);
            halos[i].SetActive(S.Has(i,Shift.Blessed) && !S.Has(i,Shift.Loose));
            graves[i].SetActive(false); filled[i].SetActive(false);
            var v=S.Get(i);
            float dirt=v.fill>0?v.fill*.01f:1-v.dig*.01f;
            mounds[i].SetActive(false);
            mounds[i].transform.localScale=new Vector3(1,dirt,1);
            float lift=v.fill>0?1.21f*(1-Mathf.SmoothStep(0,1,(float)(net.ServerTime.Time-v.lowered)/.85f)):0;
            lids[i].transform.localPosition=Vector3.up*(lift-.33f);
            bool free=S.Has(i,Shift.Loose);
            WarnRunner(i,working && free && v.shouting>0,t);
            bool lowering=Time.time-lowerAt[i]<.33f && !free && !lost;
            bool open=false;
            if(hinge[i]) hinge[i].localRotation=Quaternion.Slerp(hinge[i].localRotation,
                Quaternion.Euler(0,0,open?-102:0),Time.deltaTime*9);
            bool riding=riderIndex==i && !free && !done && !lost;
            ghosts[i].SetActive(lost || riding || (open && !done));
            if(i==2 && !ghosts[i].activeSelf)disguise.SetActive(false);
            if(riding)Ride(i,t);
            else if(ghosts[i].activeSelf) {
                var tr=ghosts[i].transform;
                if(free && v.carrier==0 && Distance(tracks[i,trailIndex[i]],Bones(i))>.78f){
                    trailIndex[i]=(trailIndex[i]+1)%6;
                    tracks[i,trailIndex[i]]=Bones(i);
                }
                bool mine=v.carrier==Slot(Local)+1;
                bool dancing=lost || (i==1 && S.dance>0 && v.stun==0 && v.carrier==0);
                var here=lost?Plot(i)+Vector3.back*2:Bones(i);
                bool flying=InFlight(i);
                float size=(v.carrier!=0 || !free || flying) && !lost?mine && !showFull?.51f:.73f:v.kind==2?1.22f:1;
                if(!lost && v.carrier!=0)size=Mathf.Lerp(haulScale[i],size,Mathf.SmoothStep(0,1,(Time.time-haulAt[i])/.32f));
                var point=here;
                var motion=here-tr.position;motion.y=0;
                if(motion.sqrMagnitude>.0001f)strideEnd[i]=Time.time+.17f;
                var rot=dancing?Quaternion.Euler(0,175+Mathf.Sin(t*3)*55,0):
                    motion.sqrMagnitude>.0001f?Quaternion.Slerp(tr.rotation,Quaternion.LookRotation(motion),.6f):tr.rotation;
                if(!free && !lost) {
                    point=boxes[i].transform.position+boxes[i].transform.forward*.7f;
                    rot=boxes[i].transform.rotation*Quaternion.Euler(-90,0,0);
                    if(lowering){
                        float mix=Mathf.SmoothStep(0,1,(Time.time-lowerAt[i])/.32f);
                        size=Mathf.Lerp(lowerScale[i],size,mix);
                        point=Arc(lowerStart[i],point,mix)-Vector3.up*(2.3f*mix*(1-mix));
                        rot=Quaternion.Slerp(lowerTurn[i],rot,mix);
                    }
                } else if(v.carrier!=0 && !lost && Seat(v.carrier-1)){
                    Cradle(i,Seat(v.carrier-1).transform,mine && !showFull,t,ref point,ref rot,size);
                } else if(!lost && v.shouting>0 && Seat(v.shouting-1)){
                    Vector3 look=Seat(v.shouting-1).transform.position-here;look.y=0;
                    if(look.sqrMagnitude>.002f)rot=Quaternion.Slerp(tr.rotation,Quaternion.LookRotation(look),1-Mathf.Exp(-Time.deltaTime*15));
                    point+=Vector3.up*(.06f+.052f*Mathf.Sin(t*16));
                }
                if(!lost && free && v.carrier==0 && Time.time-shoveAt[i]<.32f)
                    point+=rot*Vector3.forward*.39f*Mathf.Sin(Mathf.PI*(Time.time-shoveAt[i])/.32f);
                if(flying)Fly(i,ref point,ref rot);
                tr.localScale=Vector3.one*size;
                tr.SetPositionAndRotation(point,rot);
                string motionName=v.shouting>0?"laugh":Time.time-shoveAt[i]<.32f?"panic":flying?"captured":dancing?"dance":!free?"idle":v.carrier!=0?"captured":v.stun>0?"stun":
                    Time.time<strideEnd[i]?(v.kind==2 || v.kind==4?"walk":"run"):v.kind==5?"laugh":"idle";
                bool hidden=!flying && v.kind==4 && free && !lost && v.stun==0 && v.carrier==0 && Distance(point,stage)<5 && Distance(Local.transform.position,point)>3.5f;
                if(i==2)disguise.SetActive(hidden);
                if(hidden){
                    ghosts[i].SetActive(false);disguise.SetActive(true);
                    disguise.transform.SetPositionAndRotation(point,rot);
                }
                Undertaking.Pose(hidden?disguise:ghosts[i],motionName,t+i*.2f);
                if(free && !lost && !muted && v.carrier==0 && t>rattleAt[i]){
                    rattleAt[i]=t+(dancing?1.4f:4.6f)+i*.31f;
                    NightAudio.At(dancing?"laugh":"rattle",here+Vector3.up);
                }
            }
            bool shaking=!done && (v.warning>0 || riderIndex==i);
            float shake=shaking?Mathf.Pow(Mathf.Max(0,Mathf.Sin(2*t+i)),6):0;
            lids[i].transform.localRotation=Quaternion.Euler(0,0,shake*7*Mathf.Sin(t*29));
        }
        Vector3 focus=S.distraction>0?bellPoint:Local.transform.position;
        if(S.distraction==0)for(int k=0;k<3;k++)if(ghosts[k].activeSelf && Witness(ghosts[k].transform.position))focus=ghosts[k].transform.position;
        for(int i=0;i<guests.Length;i++) {
            Transform guest=guests[i].transform;
            bool standing=lost || S.suspicion>64;
            Vector3 exit=new Vector3((i%2==0?-1:1)*(guest.position.z>12?.64f:2+i*.4f),0,guest.position.z>12?11.8f:6+i*.44f);
            guest.position=lost?Vector3.MoveTowards(guest.position,exit,Time.deltaTime*2.6f):guestHome[i]-Vector3.up*(standing?0:.14f);
            Undertaking.Pose(guests[i],lost?"panic":standing?"alert":S.suspicion>32 && i%2==0?"whisper":"sit",t+i*.27f);
            Vector3 watch=focus;
            if(lost)watch=exit; watch.y=guest.position.y;
            var delta=watch-guest.position;
            if(delta.sqrMagnitude>.1f) guest.rotation=Quaternion.Slerp(guest.rotation,Quaternion.LookRotation(delta)*Quaternion.Euler(0,0,Mathf.Sin(t*(1+S.suspicion/20f)+i)*(1+S.suspicion/13f)),Time.deltaTime*3);
        }
        // A seated mesh lives under the wagon, so despawning its player no longer removes it.
        for(int i=0;i<4;i++){
            if(coach && staff[i] && staff[i].transform.parent==coach.transform && !Seat(i)){
                staff[i].SetActive(false);
                Destroy(staff[i]);
                staff[i]=null;
            }
        }
        foreach(var obj in net.SpawnManager.SpawnedObjectsList) {
            if(!obj.IsPlayerObject || Application.isBatchMode) continue;
            int seat=Slot(obj); if(seat<0) continue;
            int role=Role(seat);
            bool visible=!obj.IsOwner || showFull || Intro || S.phase>Shift.Active;
            if(!visible){
                if(staff[seat])staff[seat].SetActive(false);
                continue;
            }
            if(!staff[seat] || uniforms[seat]!=role) {
                if(staff[seat]) Destroy(staff[seat]);
                uniforms[seat]=role;
                staff[seat]=Undertaking.Make(models[role]);
                staff[seat].transform.SetParent(obj.transform,false);
                lastYaw[seat]=obj.transform.eulerAngles.y;lastPosition[seat]=obj.transform.position;
                issued[seat]=shades[seat]=-1;
            }
            var actor=staff[seat];
            actor.SetActive(true);
            if(shades[seat]!=Look(seat))Wear(actor,role,shades[seat]=Look(seat));
            var tr=actor.transform;
            // Only move the cosmetic model. NGO retains ownership of the player root.
            bool hidden=OnDuty && Run.friend==seat+1 && Run.hiddenPassenger==1;
            if(coach && OnDuty && (Run.Riding(seat) || hidden)){
                if(tr.parent!=coach.transform)tr.SetParent(coach.transform,false);
                var forward=Quaternion.LookRotation(Vector3.right);
                tr.localPosition=hidden ? new Vector3(-2.13f,1.21f,0) :
                    SeatCentre(Vector3.zero,Vector3.right,CoachPlace(role))-Vector3.up*1.07f;
                tr.localRotation=hidden ? forward*Quaternion.Euler(90,0,0) : forward;
                Undertaking.Pose(actor,hidden?"idle":"sit",t+seat*.16f);
                if(staffTools[seat])staffTools[seat].SetActive(false);
                walkingUntil[seat]=stepSpeed[seat]=sway[seat]=bend[seat]=landing[seat]=0;
                inAir[seat]=false;
                lastYaw[seat]=obj.transform.eulerAngles.y;
                lastPosition[seat]=obj.transform.position;
                continue;
            }
            if(tr.parent!=obj.transform){
                tr.SetParent(obj.transform,false);
                lastPosition[seat]=obj.transform.position;
                lastYaw[seat]=obj.transform.eulerAngles.y;
            }
            int held=Held(obj.OwnerClientId);
            bool carrying=Run.friend>0 && Run.hiddenPassenger==0 && role==Porter || Run.Carrying(seat) || held>=0 || S.Carry(seat)>=0 || S.Heist && S.Flame(seat)>=0;
            float step=Distance(obj.transform.position,lastPosition[seat]);
            if(step>.003f){
                walkingUntil[seat]=Time.time+.11f;
                stepSpeed[seat]=Mathf.Lerp(stepSpeed[seat],step/Mathf.Max(.001f,Time.deltaTime),.25f);
            }
            bool moving=Time.time<walkingUntil[seat];
            bool airborne=obj.transform.position.y-Churchyard.FloorHeight(obj.transform.position)>1.43f;
            int act=Act(seat);
            string action=S.phase==Shift.Won?"victory":lost?"panic":act!=0?stageActs[act]:Time.time<gestureEnd[seat]?gesture[seat]:
                carrying?"carry":airborne?"jump":moving?(stepSpeed[seat]>5f?"run":"walk"):"idle";
            if(OnDuty && Run.step==Duty.Catch && role==3 && Run.work>0)action="seal";
            if(OnDuty && (Run.step==Duty.Play || Run.step==Duty.Committal) && role==0 && Run.work>0 && !moving)action=Run.step==Duty.Committal?"book":Run.beat<2?"wave":Run.beat is 9 or 10?"seal":"book";
            Undertaking.Pose(actor,action,act==0?t+seat*.16f:Mathf.Max(0,(float)(net.ServerTime.Time-beat[seat])));
            LooseLimbs(seat,tr,obj.transform,airborne,moving,t+seat*.16f,act,carrying);
            bool shovelling=OnDuty && Run.Earthwork && Run.digger==seat;
            bool scooping=shovelling || Time.time-shovelAt[seat]<.57f;
            int key=OnDuty?role:scooping || action=="dig"?2:action=="net"?3:Gear(seat);
            if(issued[seat]!=key){
                if(staffTools[seat])Destroy(staffTools[seat]);
                issued[seat]=key;
                staffTools[seat]=Prop(roleTools[key],Undertaking.Grip(actor),Vector3.zero);
                staffTools[seat].transform.localRotation=Quaternion.Euler(key==0?-58:0,0,-16);
            }
            staffTools[seat].SetActive((!OnDuty || key!=1) && (shovelling || S.Job==0 && (!carrying || scooping) && act==0));
            if(shovelling)ShovelPose(actor,staffTools[seat],Run);
            else if(scooping)WorkStroke(actor,staffTools[seat],seat,false);
            else if(key==2){
                staffTools[seat].transform.localPosition=Vector3.zero;
                staffTools[seat].transform.localRotation=Quaternion.Euler(0,0,-16);
            }
            if(!carrying && act==0 && key==1)
                HangLantern(staffTools[seat].transform,Undertaking.Grip(actor),tr.rotation,t+seat);
            if(S.Carry(seat)>=0){
                Undertaking.Reach(actor,true,tr.TransformPoint(new Vector3(.219f,1.05f,.418f)));
                Undertaking.Reach(actor,false,tr.TransformPoint(new Vector3(-.21f,1.04f,.418f)));
            }
            if(held>=0 && !scooping){
                var box=boxes[held].transform;
                Vector3 grip=box.position+box.forward*(Vector3.Dot(tr.position-box.position,box.forward)>0?.87f:-.87f);
                Undertaking.Reach(actor,true,grip+tr.right*.4f);
                Undertaking.Reach(actor,false,grip-tr.right*.4f);
            }
            if(Run.Carrying(seat) && stretcher){
                var rack=stretcher.transform;
                var handle=rack.TransformPoint(0,.844f,Run.lead==seat?1.24f:-1.24f);
                tr.rotation=Quaternion.LookRotation(Run.lead==seat?-rack.forward:rack.forward);
                Undertaking.Reach(actor,true,handle+tr.right*.366f);
                Undertaking.Reach(actor,false,handle-tr.right*.366f);
            }
            if(OnDuty && Run.friend==seat+1){
                staffTools[seat].SetActive(false);
                var carrier=Seat(OwnerOf(Porter));
                if(carrier){
                    var mount=carrier.transform;
                    tr.SetPositionAndRotation(mount.TransformPoint(-.79f,.25f,.47f),mount.rotation*Quaternion.Euler(0,90,0)*Quaternion.Euler(90,0,0));
                }
            }
            lastPosition[seat]=obj.transform.position;
        }
    }
    partial void Effect(string cue,Vector3 point) {
        if(cue=="mute" || cue=="unmute") {NightAudio.Mute(muted);return;}
        NightAudio.Play(cue);
        Rites.Burst(cue,cue=="water" && Local ? Local.transform.position+Local.transform.forward*1.7f:point);
    }
}

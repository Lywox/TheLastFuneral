using UnityEngine;

public partial class Funeral
{
    public GameObject coffinArt;
    public GameObject[] roleTools;
    public GameObject altarArt, bookArt, candleArt, waterArt;
    GameObject heldTool;
    int heldRole=-1;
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
        foyer.transform.LookAt(new Vector3(-5.4f+Mathf.Sin(t*.28f)*.88f,3,11));
        float show=Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Sin(t*.75f)*2));
        if(hinge[1])hinge[1].localRotation=Quaternion.Euler(0,0,-94*show);
        ghosts[1].SetActive(show>.15f);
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
        for(int j=0;j<4;j++) {
            if(roleTools!=null && roleTools.Length==4)
                Prop(roleTools[j],null,new Vector3(2.5f+j,1.15f,-15.24f));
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
        }
        for(int i=0;i<guests.Length;i++) {
            guests[i]=Undertaking.Make("Mourner");
            var pos=guestHome[i]=new Vector3((i%2==0?1:-1)*(3.1f+(i/2%2)*1.6f),0,15.83f+(i/4)*1.55f);
            guests[i].transform.SetPositionAndRotation(pos,Quaternion.LookRotation(altarPoint-pos));
        }
    }
    bool KeyboardDig()=>UnityEngine.InputSystem.Keyboard.current?.eKey.isPressed==true && Target(Local,false).Item1=="dig";
    partial void UpdateView() {
        float t=(float)net.ServerTime.Time;
        int localRole=Time.time<swingUntil?3:KeyboardDig()?2:Gear(Slot(Local));
        if(!handLight){
            handLight=new GameObject("Tracking lamp").AddComponent<Light>();
            handLight.color=new Color(1,.74f,.4f); handLight.range=8; handLight.intensity=5;
        }
        handLight.enabled=lanternOn && S.phase==Shift.Active;
        handLight.transform.position=Local.transform.position+Local.transform.forward*.8f+Vector3.up*.4f;
        if(S.phase==Shift.Active)endAt=t;
        if(S.phase==Shift.Won && t-endAt>2.6f && endAt>=0){
            NightAudio.Play("drop"); endAt=-1;
        }
        bool lost=S.phase==Shift.Exposed || S.phase==Shift.Expired;
        for(int j=0;j<2;j++) if(candleLight[j])
            candleLight[j].intensity=(S.platform>0 && (S.lit&(1<<j))!=0?6:.55f)+.15f*Mathf.Sin(9*t+j);
        if(roleTools!=null && roleTools.Length==4 && heldRole!=localRole) {
            if(heldTool) Destroy(heldTool);
            heldRole=localRole;
            var camera=Local.GetComponentInChildren<Camera>(true);
            heldTool=Prop(roleTools[localRole],camera.transform,new Vector3(.36f,-.34f,.58f));
            heldTool.transform.localScale=Vector3.one*.42f;
            heldTool.transform.localRotation=Quaternion.Euler(12,-12,-18);
            foreach(var r in heldTool.GetComponentsInChildren<Renderer>()) r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        if(heldTool){
            heldTool.SetActive(S.phase==Shift.Active && Held(Local.OwnerClientId)<0 && S.Carry(Slot(Local))<0);
            var view=heldTool.GetComponentInParent<Camera>(true);
            if(view && view.enabled){
                heldTool.transform.position=view.ViewportToWorldPoint(new Vector3(.81f,.245f,.76f));
                float ratio=Mathf.Clamp(Mathf.Tan(view.fieldOfView*.5f*Mathf.Deg2Rad),.3f,.9f);
                heldTool.transform.localScale=Vector3.one*(localRole==0?.69f:.58f)*ratio;
            }
            float swing=swingUntil>Time.time?48*Mathf.Sin((swingUntil-Time.time)*6.54f):KeyboardDig()?Mathf.Sin(t*10)*24:Mathf.Sin(t*3)*2;
            heldTool.transform.localRotation=Quaternion.Euler((localRole==0?-30:12)+swing,-12,-18);
        }
        for(int i=0;i<3;i++) {
            var done=S.Has(i,Shift.Buried);
            lids[i].SetActive(!done);
            halos[i].SetActive(S.Has(i,Shift.Blessed) && !S.Has(i,Shift.Loose));
            graves[i].SetActive(!done); filled[i].SetActive(done);
            var v=S.Get(i);
            bool free=S.Has(i,Shift.Loose);
            bool open=free || (!S.Has(i,Shift.Sealed) && S.phase==Shift.Active);
            if(hinge[i]) hinge[i].localRotation=Quaternion.Slerp(hinge[i].localRotation,
                Quaternion.Euler(0,0,open?-102:0),Time.deltaTime*9);
            ghosts[i].SetActive(lost || (open && !done));
            if(ghosts[i].activeSelf) {
                var tr=ghosts[i].transform;
                if(free && v.carrier==0 && Distance(tracks[i,trailIndex[i]],Bones(i))>.78f){
                    trailIndex[i]=(trailIndex[i]+1)%6;
                    tracks[i,trailIndex[i]]=Bones(i);
                }
                bool mine=v.carrier==Slot(Local)+1;
                bool dancing=lost || (i==1 && S.dance>0 && v.stun==0 && v.carrier==0);
                var here=lost?Plot(i)+Vector3.back*2:Bones(i);
                float bounce=dancing?.44f:v.stun>0?.01f:.12f;
                var point=here+Vector3.up*Mathf.Abs(bounce*Mathf.Sin(t*9));
                var rot=Quaternion.Euler(v.stun>0?48:10,dancing?t*210:180+25*Mathf.Sin(t*4), (dancing?29:9)*Mathf.Sin(t*9));
                if(!free && !lost) {
                    point=boxes[i].transform.position+boxes[i].transform.forward*.7f;
                    rot=boxes[i].transform.rotation*Quaternion.Euler(-90,0,0);
                } else if(mine && !lost) {
                    point=Local.transform.position+Local.transform.forward*1.16f+Local.transform.right*.42f-Vector3.up*.41f;
                    rot=Local.transform.rotation*Quaternion.Euler(0,180,12);
                }
                tr.localScale=Vector3.one*((v.carrier!=0 || !free) && !lost?.71f:1);
                tr.SetPositionAndRotation(point,rot);
                if(free && !lost && !muted && v.carrier==0 && t>rattleAt[i]){
                    rattleAt[i]=t+(dancing?1.4f:4.6f)+i*.31f;
                    NightAudio.At(dancing?"escape":"catch",here+Vector3.up);
                }
            }
            bool shaking=!done && v.warning>0;
            float shake=shaking?Mathf.Pow(Mathf.Max(0,Mathf.Sin(2*t+i)),6):0;
            lids[i].transform.localRotation=Quaternion.Euler(0,0,shake*7*Mathf.Sin(t*29));
        }
        for(int i=0;i<guests.Length;i++) {
            Transform guest=guests[i].transform;
            guest.position=lost?Vector3.MoveTowards(guest.position,new Vector3(0,0,8),Time.deltaTime*3):guestHome[i];
            Vector3 watch=S.distraction>0?bellPoint:Local.transform.position;
            if(S.distraction==0) for(int k=0;k<3;k++) if(ghosts[k].activeSelf && Witness(ghosts[k].transform.position)) watch=ghosts[k].transform.position;
            watch.y=0;
            var delta=watch-guest.position;
            if(delta.sqrMagnitude>.1f) guest.rotation=Quaternion.Slerp(guest.rotation,Quaternion.LookRotation(delta)*Quaternion.Euler(0,0,Mathf.Sin(t*(1+S.suspicion/20f)+i)*(1+S.suspicion/13f)),Time.deltaTime*3);
        }
        foreach(var obj in net.SpawnManager.SpawnedObjectsList) {
            if(!obj.IsPlayerObject || obj.IsOwner) continue;
            int seat=Slot(obj); if(seat<0) continue;
            int role=Role(seat);
            if(!staff[seat] || uniforms[seat]!=role) {
                if(staff[seat]) Destroy(staff[seat]);
                uniforms[seat]=role;
                staff[seat]=Undertaking.Make(models[role]);
                staff[seat].transform.SetParent(obj.transform,false);
                if(roleTools!=null && roleTools.Length==4) {
                    var tool=Prop(roleTools[role],staff[seat].transform,new Vector3(.42f,.96f,.2f));
                    tool.transform.localRotation=Quaternion.Euler(0,0,-22);
                }
            }
            var tr=staff[seat].transform;
            bool moving=Distance(obj.transform.position,lastPosition[seat])>.001f;
            tr.localPosition=Vector3.down*(.99f-(moving?.075f*Mathf.Abs(Mathf.Sin(11*t)):0));
            tr.localRotation=Quaternion.Euler(moving?9:0,0,moving?Mathf.Sin(11*t)*6:0);
            lastPosition[seat]=obj.transform.position;
        }
    }
    partial void Effect(string cue,Vector3 point) {
        if(cue=="mute" || cue=="unmute") {NightAudio.Mute(muted);return;}
        NightAudio.Play(cue=="rattle"?"drop":cue);
        Rites.Burst(cue,cue=="water" && Local ? Local.transform.position+Local.transform.forward*1.7f:point);
    }
}

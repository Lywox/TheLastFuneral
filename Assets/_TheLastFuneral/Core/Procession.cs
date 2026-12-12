using UnityEngine;

public partial class Funeral
{
    public GameObject coffinArt;
    public GameObject[] roleTools;
    public GameObject altarArt, bookArt, candleArt, waterArt;
    GameObject heldTool;
    int heldRole=-1;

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
            var altar=Prop(altarArt,null,new Vector3(3.5f,0,11));
            if(bookArt) Prop(bookArt,altar.transform.Find("Markers/BookSocket"),Vector3.zero);
            if(candleArt) {
                Prop(candleArt,altar.transform.Find("Markers/CandlesLeftSocket"),Vector3.zero);
                Prop(candleArt,altar.transform.Find("Markers/CandlesRightSocket"),Vector3.zero);
            }
            if(waterArt) Prop(waterArt,altar.transform.Find("Markers/HolyWaterSocket"),Vector3.zero);
        }
        for(int i=0;i<3;i++) {
            var box=boxes[i];
            box.GetComponent<MeshRenderer>().enabled=false;
            lids[i]=coffinArt ? Prop(coffinArt,box.transform,Vector3.down*.33f) : Undertaking.Make("Casket");
            lids[i].transform.SetParent(box.transform,false);
            lids[i].transform.localPosition=Vector3.down*.33f;
            halos[i]=Rites.Halo(lids[i].transform);
            halos[i].SetActive(false);
            ghosts[i]=Undertaking.Make("Bones"); ghosts[i].SetActive(false);
            graves[i]=Undertaking.Make("Plot"); filled[i]=Undertaking.Make("Filled");
            foreach(var g in new[]{graves[i],filled[i]})
                g.transform.SetPositionAndRotation(Plot(i)+Vector3.up*.025f,Quaternion.Euler(0,180,0));
            filled[i].SetActive(false);
        }
        for(int i=0;i<guests.Length;i++) {
            guests[i]=Undertaking.Make("Mourner");
            var pos=new Vector3((i%2==0?1:-1)*(7.6f+i%3*.5f),0,-4+(i/2)*4);
            guests[i].transform.SetPositionAndRotation(pos,Quaternion.LookRotation(-pos));
        }
    }
    partial void UpdateView() {
        float t=(float)net.ServerTime.Time;
        int localRole=Role(Slot(Local));
        if(roleTools!=null && roleTools.Length==4 && heldRole!=localRole) {
            if(heldTool) Destroy(heldTool);
            heldRole=localRole;
            var camera=Local.GetComponentInChildren<Camera>(true);
            heldTool=Prop(roleTools[localRole],camera.transform,new Vector3(.36f,-.34f,.58f));
            heldTool.transform.localScale=Vector3.one*.48f;
            heldTool.transform.localRotation=Quaternion.Euler(12,-12,-18);
            foreach(var r in heldTool.GetComponentsInChildren<Renderer>()) r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        if(heldTool) heldTool.SetActive(S.phase==Shift.Active && Held(Local.OwnerClientId)<0);
        for(int i=0;i<3;i++) {
            var done=S.Has(i,Shift.Buried);
            lids[i].SetActive(!done);
            halos[i].SetActive(S.Has(i,Shift.Blessed) && !S.Has(i,Shift.Loose));
            graves[i].SetActive(!done); filled[i].SetActive(done);
            bool free=S.Has(i,Shift.Loose);
            ghosts[i].SetActive(free);
            if(free) {
                var here=Bones(i,t);
                ghosts[i].transform.SetPositionAndRotation(here+Vector3.up*Mathf.Abs(.17f*Mathf.Sin(t*9)),
                    Quaternion.LookRotation(Bones(i,t+.07)-here)*Quaternion.Euler(10,0,11*Mathf.Sin(t*9)));
            }
            bool shaking=!done && !S.Has(i,Shift.Sealed|Shift.Loose) && S.phase==Shift.Active;
            float shake=shaking?Mathf.Pow(Mathf.Max(0,Mathf.Sin(2*t+i)),6):0;
            lids[i].transform.localRotation=Quaternion.Euler(0,0,shake*7*Mathf.Sin(t*29));
        }
        for(int i=0;i<guests.Length;i++) {
            Transform guest=guests[i].transform;
            Vector3 watch=S.distraction>0?bellPoint:Local.transform.position;
            if(S.distraction==0) for(int k=0;k<3;k++) if(ghosts[k].activeSelf) watch=ghosts[k].transform.position;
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

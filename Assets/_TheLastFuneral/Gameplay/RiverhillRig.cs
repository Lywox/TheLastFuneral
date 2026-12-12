using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Shared meshes with per-actor joints. Clip time can come straight from NGO server time.
public sealed class RiverhillRig : MonoBehaviour
{
    sealed class Skin
    {
        public Mesh mesh;
        public string[] names;
        public int[] parents;
        public Vector3[] origins;
        public int[] channels;
    }
    sealed class Clip
    {
        public float seconds;
        public Quaternion[][] rotations;
    }

    static readonly Dictionary<string,Skin> skins=new();
    static readonly Dictionary<string,Clip> clips=new();
    static readonly Dictionary<string,int> channels=new();
    static Material[] finishes,keeperFinishes;
    static bool Keeper(string name)=>name is "Priest" or "Undertaker" or "Gravedigger" or "Hunter";
    static int frames;
    Transform[] joints;
    Skin skin;
    bool firstPerson;
    public Transform RightHand { get; private set; }

    static Vector3 Vector(BinaryReader reader) =>
        new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());

    static void LoadLibrary()
    {
        var bytes=Resources.Load<TextAsset>("CastMotion");
        if(!bytes)throw new FileNotFoundException("Missing Riverhill motion library");
        using var reader=new BinaryReader(new MemoryStream(bytes.bytes));
        if(reader.ReadUInt32()!=0x31544f4d)throw new InvalidDataException("Invalid MOT1 data");
        int count=reader.ReadByte();
        frames=reader.ReadByte();
        for(int i=0;i<count;i++){
            string state=reader.ReadString();
            int tracks;
            var clip=new Clip{ seconds=reader.ReadSingle() };
            tracks=reader.ReadByte();
            clip.rotations=new Quaternion[tracks][];
            for(int k=0;k<tracks;k++){
                var name=reader.ReadString();
                if(i==0)channels.Add(name,k);
                if(channels[name]!=k)throw new InvalidDataException("Clip order mismatch");
                var values=new Quaternion[frames];
                for(int frame=0;frame<frames;frame++)
                    values[frame]=new Quaternion(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                clip.rotations[k]=values;
            }
            clips.Add(state,clip);
        }
    }
    static Skin Load(string name,TextAsset bytes)
    {
        if(clips.Count==0)LoadLibrary();
        using var reader=new BinaryReader(new MemoryStream(bytes.bytes));
        if(reader.ReadUInt32()!=0x32464c54)throw new InvalidDataException("Invalid cast model "+name);
        var palette=reader.ReadBytes(64*3);
        if(finishes==null || !finishes[0])finishes=Undertaking.MakeFinishes(palette);

        int count=reader.ReadByte();
        var model=new Skin{
            names=new string[count], parents=new int[count],
            origins=new Vector3[count], channels=new int[count]
        };
        var poses=new Matrix4x4[count];
        for(int i=0;i<count;i++){
            string joint=model.names[i]=reader.ReadString();
            model.parents[i]=reader.ReadSByte();
            model.origins[i]=Vector(reader);
            model.channels[i]=channels[joint];
            poses[i]=Matrix4x4.Translate(-model.origins[i]);
        }
        int size=reader.ReadInt32();
        var positions=new Vector3[size];
        var normals=new Vector3[size];
        var weights=new BoneWeight[size];
        var uv=new Vector2[size];
        for(int i=0;i<size;i++){
            positions[i]=Vector(reader);
            normals[i]=Vector(reader);
            uv[i]=new Vector2((reader.ReadByte()+.5f)/64,.5f);
            int primary=reader.ReadByte(), secondary=reader.ReadByte();
            float factor=reader.ReadByte()/255f;
            weights[i]=new BoneWeight { boneIndex0=primary, weight0=1f-factor, boneIndex1=secondary, weight1=factor };
        }
        var mesh=new Mesh{name=name,vertices=positions,normals=normals,uv=uv,
            bindposes=poses,boneWeights=weights,subMeshCount=3};
        for(int i=0;i<3;i++){
            var indices=new int[reader.ReadInt32()];
            for(int j=0;j<indices.Length;j++)indices[j]=reader.ReadUInt16();
            mesh.SetTriangles(indices,i,false);
        }
        if(Keeper(name)){
            // Measure the actual pane span on this scaled skin. Store a rest-space
            // wick coordinate so illumination moves with the head when the actor falls.
            float bottom=float.MaxValue,top=float.MinValue;
            for(int i=0;i<size;i++){
                if((int)(uv[i].x*64)!=62)continue;
                bottom=Mathf.Min(bottom,positions[i].y);top=Mathf.Max(top,positions[i].y);
            }
            if(top<=bottom)throw new InvalidDataException("No lantern glass on "+name);
            for(int i=0;i<size;i++)positions[i].y=(positions[i].y-bottom)*2f/(top-bottom)-1f;
            mesh.SetUVs(1,positions);
            if(keeperFinishes==null || !keeperFinishes[2]){
                var glass=new Material(Resources.Load<Shader>("LanternGlass")){name="Amber glass"};
                keeperFinishes=new[]{finishes[0],finishes[1],glass};
            }
        }
        mesh.RecalculateBounds();
        mesh.UploadMeshData(true);
        model.mesh=mesh;
        return model;
    }

    public static GameObject Create(string name)
    {
        if(!skins.TryGetValue(name,out var model) || !model.mesh){
            var data=Resources.Load<TextAsset>("Cast"+name);
            if(!data)throw new FileNotFoundException("No cast skin for "+name);
            skins[name]=model=Load(name,data);
        }
        var root=new GameObject(name);
        var rig=root.AddComponent<RiverhillRig>();
        rig.skin=model;
        rig.firstPerson=name.StartsWith("Arms",System.StringComparison.Ordinal);
        rig.joints=new Transform[model.names.Length];
        for(int i=0;i<rig.joints.Length;i++){
            var tr=rig.joints[i]=new GameObject(model.names[i]).transform;
            int parent=model.parents[i];
            tr.SetParent(parent<0?root.transform:rig.joints[parent],false);
            tr.localPosition=model.origins[i]-(parent<0?Vector3.zero:model.origins[parent]);
            if(model.names[i]=="HandR")rig.RightHand=tr;
        }
        var renderer=root.AddComponent<SkinnedMeshRenderer>();
        renderer.sharedMesh=model.mesh;
        renderer.bones=rig.joints;
        renderer.sharedMaterials=Keeper(name)?keeperFinishes:finishes;
        if(Keeper(name) && !Application.isBatchMode){
            // Local, unshadowed bounce on the coat. Disabled along with the first-person body.
            var lamp=new GameObject("Wick").AddComponent<Light>();
            lamp.transform.SetParent(rig.joints[System.Array.IndexOf(model.names,"Head")],false);
            lamp.transform.localPosition=new Vector3(0,.113f,.174f);
            lamp.type=LightType.Point;
            lamp.shadows=LightShadows.None;
            lamp.color=new Color(1,.59f,.24f);
            lamp.range=.69f;
            lamp.intensity=.20f;
        }
        renderer.localBounds=rig.firstPerson?new Bounds(Vector3.zero,Vector3.one*3):
            new Bounds(Vector3.up*.93f,Vector3.one*3.1f);
        if(rig.firstPerson)renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return root;
    }

    // The arms-only rig has its own camera-space rest pose instead of dangling at the sides.
    void FirstPerson(string action,float clock)
    {
        float cycle=clock*2*Mathf.PI;
        float walk=action switch {"walk"=>.009f,"run" or "sprint"=>.019f,_=>.002f};
        float hit=action switch {"dig" or "net" or "water" or "seal"=>Mathf.Sin(cycle/.6f),_=>0};
        float lift=action switch {"carry" or "book"=>.025f,"bell"=>.08f,_=>0};
        for(int i=1;i<joints.Length;i++){
            var tr=joints[i];
            if(skin.parents[i]!=0)continue;
            bool right=tr==RightHand.parent;
            tr.localPosition=skin.origins[i]+new Vector3(walk*Mathf.Cos(cycle),lift+walk*Mathf.Sin(cycle*2),-.045f*hit);
            tr.localRotation=Quaternion.Euler(hit*(right?17:7),0,0);
        }
    }

    public void Sample(string action,float clock)
    {
        if(firstPerson){FirstPerson(action,clock);return;}
        if(action==null || !clips.TryGetValue(action,out var clip))clip=clips["idle"];
        float p=Mathf.Repeat(clock,clip.seconds)*frames/clip.seconds;
        int frame=Mathf.FloorToInt(p)%frames, next=(frame+1)%frames;
        float fade=Application.isPlaying?1f-Mathf.Exp(-Time.deltaTime*27f):1;
        for(int i=0;i<joints.Length;i++){
            var track=clip.rotations[skin.channels[i]];
            var rot=Quaternion.SlerpUnclamped(track[frame],track[next],p-Mathf.Floor(p));
            joints[i].localRotation=Quaternion.SlerpUnclamped(joints[i].localRotation,rot,fade);
        }
        float lift=action switch {"crouch" or "hide" or "kneel"=>-.21f,"dance"=>.02f*Mathf.Abs(Mathf.Sin(p*Mathf.PI/4)),_=>0};
        joints[0].localPosition=Vector3.Lerp(joints[0].localPosition,skin.origins[0]+Vector3.up*lift,fade);
    }

    // Analytic shoulder-elbow-wrist constraint. Call after Sample, using world coordinates.
    public void Reach(bool right,Vector3 target)
    {
        if(firstPerson){
            var hand=right?RightHand:RightHand.parent.parent.Find("ForearmL/HandL");
            if(!hand)return;
            var fore=hand.parent;
            var d=hand.position-fore.position;
            var vTarget=target-fore.position;
            if(d.sqrMagnitude<.0001f || vTarget.sqrMagnitude<.0001f)return;
            fore.rotation=Quaternion.FromToRotation(d,vTarget)*fore.rotation;
            fore.position+=Vector3.ClampMagnitude(target-hand.position,.31f);
            return;
        }
        Transform wrist=right?RightHand:RightHand.parent.parent.parent.Find("ArmL/ForearmL/HandL");
        if(!wrist)return;
        var elbow=wrist.parent;
        var shoulder=elbow.parent;
        Vector3 v=target-shoulder.position;
        float a=(elbow.position-shoulder.position).magnitude;
        float b=(wrist.position-elbow.position).magnitude;
        if(v.sqrMagnitude<.000001f || a<.001f || b<.001f)return;
        float distance=Mathf.Clamp(v.magnitude,Mathf.Abs(a-b)+.0001f,a+b-.0001f);
        float x=(a*a-b*b+distance*distance)/(2*distance);
        float y=Mathf.Sqrt(Mathf.Max(0,a*a-x*x));
        Vector3 pole=Vector3.ProjectOnPlane(-transform.up+transform.right*(right?.45f:-.45f),v).normalized;
        Vector3 mid=shoulder.position+x*v.normalized+y*pole;
        shoulder.rotation=Quaternion.FromToRotation(elbow.position-shoulder.position,mid-shoulder.position)*shoulder.rotation;
        Vector3 desired=shoulder.position+v.normalized*distance;
        elbow.rotation=Quaternion.FromToRotation(wrist.position-elbow.position,desired-elbow.position)*elbow.rotation;
    }
}

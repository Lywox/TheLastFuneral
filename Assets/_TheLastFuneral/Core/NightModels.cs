using UnityEngine;
using System.IO;
using System.Collections.Generic;

static class NightModels {
    static readonly Dictionary<string,Mesh> parts=new();
    static Material[] paints;
    static void Load(){
        if(paints!=null && paints[0])return;
        parts.Clear();
        using var data=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("NightCrew").bytes));
        string[] hex="172532 293e46 995032 cf934a ffce76 121723 72313e b95238 fff2ae 84e1c3 384257".Split(' ');
        paints=new Material[hex.Length];
        for(int i=0;i<hex.Length;i++){
            ColorUtility.TryParseHtmlString("#"+hex[i],out Color c);
            var mat=paints[i]=new Material(Shader.Find(i==8 || i==9?"Universal Render Pipeline/Unlit":"Universal Render Pipeline/Lit"));
            mat.SetColor("_BaseColor",c);
            if(i>=2 && i<=4){mat.SetFloat("_Metallic",.43f);mat.SetFloat("_Smoothness",.68f);}
        }
        while(data.BaseStream.Position<data.BaseStream.Length){
            string name=data.ReadString();
            Vector3 pivot=Point(data);
            int n=data.ReadInt32();
            var v=new Vector3[n];
            var map=new List<int>[hex.Length];
            for(int i=0;i<n;i++){
                v[i]=Point(data);
                int index=data.ReadByte();
                (map[index]??=new List<int>()).Add(i);
            }
            var mesh=new Mesh{name=name,vertices=v,subMeshCount=hex.Length};
            for(int i=0;i<map.Length;i++)if(map[i]!=null)mesh.SetTriangles(map[i],i);
            mesh.RecalculateNormals();mesh.RecalculateBounds();parts.Add(name,mesh);
        }
    }
    static Vector3 Point(BinaryReader b)=>new(b.ReadSingle(),b.ReadSingle(),b.ReadSingle());
    static void Add(Transform tr,string name,Vector3 local){
        var piece=new GameObject(name);
        piece.transform.SetParent(tr,false);piece.transform.localPosition=local;
        piece.AddComponent<MeshFilter>().sharedMesh=parts[name];
        piece.AddComponent<MeshRenderer>().sharedMaterials=paints;
    }
    public static GameObject Spawn(string name,Transform parent){
        Load();
        var o=new GameObject(name);var tr=o.transform;tr.SetParent(parent,false);
        if(name=="Coach"){
            Add(tr,"Chassis",Vector3.zero);
            Add(tr,"Lid",new Vector3(-1.33f,1.16f,-.62f));
            for(int i=0;i<4;i++)Add(tr,"Wheel",new Vector3(i<2?-1.62f:1.64f,.5f,i%2==0?1:-1));
        }else Add(tr,name,Vector3.zero);
        return o;
    }
    public static void Roll(GameObject wagon,float distance,float loose,float steering=0){
        var root=wagon.transform;
        root.GetChild(1).localRotation=Quaternion.Euler(-loose*(24+5*Mathf.Sin(Time.time*7)),0,0);
        for(int i=2;i<6;i++){
            var wheel=root.GetChild(i);
            float a=0;
            if(i>=4){
                // Inside front tyre turns more sharply than the outside one.
                float k=Mathf.Tan(steering*Mathf.Deg2Rad)/HearseDrive.Wheelbase;
                a=Mathf.Atan2(HearseDrive.Wheelbase*k,1+wheel.localPosition.z*k)*Mathf.Rad2Deg;
            }
            wheel.localRotation=Quaternion.Euler(0,a,-distance*115);
        }
    }
}
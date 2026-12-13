using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Build once on every peer. Static scenery has no network traffic.</summary>
public sealed class Churchyard : MonoBehaviour
{
    Mesh[] districts;
    Texture2D pools;
    Material masonry, twilight;
    const int HeroLamps = 22;
    const int PoolWidth = 2048;
    // Signed elevation of the walkable surface, in world metres.
    public static float FloorHeight(Vector3 point) {
        if(Mathf.Abs(point.x)>35){
            foreach(var a in Dispatch.Homes){
                if(!Dispatch.Upstairs(a))continue;
                float dx=point.x-a.x,dz=point.z-a.z;
                if(Mathf.Abs(dx)>7 || Mathf.Abs(dz)>6)continue;
                if(dx>3.78f && dz>=-4.12f && dz<=2.9f)return .07f+Mathf.Clamp01((dz+4.12f)/7.02f)*3.48f;
                return point.y>=3.37f?3.55f:0;
            }
        }
        return Mathf.Abs(point.x)>=4 ? 0 : Mathf.Clamp((Mathf.Abs(point.z-37)-10)*.5f,-3.25f,0);
    }

    public static void Build()
    {
        if (GameObject.Find("Midnight parish") != null) return;
        new GameObject("Midnight parish").AddComponent<Churchyard>().Populate();
    }

    static Vector3 ReadVector(BinaryReader reader)
    {
        return new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
    }

    void Populate()
    {
        masonry = new Material(Resources.Load<Shader>("ParishStone"));
        twilight = new Material(Resources.Load<Shader>("ParishSky"));
        RenderSettings.skybox = twilight;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.57f, .70f, .93f);
        RenderSettings.ambientEquatorColor = new Color(.41f, .53f, .68f);
        RenderSettings.ambientGroundColor = new Color(.36f, .39f, .40f);
        RenderSettings.reflectionIntensity = .27f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(.22f,.36f,.50f);
        RenderSettings.fogDensity = .014f;
        var moon = Child("Blue hour", new Vector3(0, 22, 0)).AddComponent<Light>();
        moon.type = LightType.Directional;
        moon.color = new Color(.61f,.77f,1f);
        moon.intensity = 1.28f;
        moon.transform.rotation = Quaternion.Euler(46, 142, 0);
        moon.shadows = LightShadows.Soft;
        moon.shadowStrength = .74f;
        RenderSettings.sun = moon;

        var data = Resources.Load<TextAsset>("Midnight");
        using var file = new BinaryReader(new MemoryStream(data.bytes));
        var lights = new Vector4[24];
        var glow = new Color32[PoolWidth*PoolWidth];
        var count = file.ReadInt32();
        for (int i=0; i<count; i++)
        {
            var position = ReadVector(file);
            if(i>=HeroLamps) {
                // Bake district lights into a two-texel/metre irradiance map once.
                Vector2 center=new Vector2(position.x,position.z)*2+Vector2.one*(PoolWidth/2f-.5f);
                int cx=Mathf.RoundToInt(center.x), cz=Mathf.RoundToInt(center.y);
                for(int z=cz-12;z<=cz+12;z++)
                    for(int x=cx-12;x<=cx+12;x++) {
                        if((uint)x>=PoolWidth || (uint)z>=PoolWidth) continue;
                        float r=(new Vector2(x,z)-center).sqrMagnitude;
                        if(r>=144) continue;
                        float falloff=1-r/144;
                        int index=z*PoolWidth+x;
                        int value=Mathf.RoundToInt(195*falloff*falloff/(1+r*.067f));
                        glow[index].r=(byte)Mathf.Min(255,glow[index].r+value);
                    }
                continue;
            }
            lights[i] = new Vector4(position.x, position.y, position.z, position.y<1 ? .43f : 1f);
            if (Mathf.Abs(position.x) > 4) continue;
            var point = Child("Amber light", position).AddComponent<Light>();
            point.type = LightType.Point;
            point.color = new Color(1f,.64f,.26f);
            point.intensity = position.y < 1 ? 2.65f : 7f;
            point.range = position.y < 1 ? 3.55f : 5.8f;
            point.shadows = LightShadows.None;
        }
        pools=new Texture2D(PoolWidth,PoolWidth,TextureFormat.RGBA32,false,true) {
            name="Riverhill lamplight", wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear
        };
        pools.SetPixels32(glow);
        pools.Apply(false,true);
        masonry.SetTexture("_Pools",pools);
        masonry.SetFloat("_LampCount",Mathf.Min(count,HeroLamps));
        masonry.SetVectorArray("_Lamps",lights);

        foreach(int sign in new[]{-1,1}){
            Solid("Outer pasture",new Vector3(307*sign,-.5f,0),new Vector3(386,1,1000));
            Solid("Outer bank",new Vector3(0,-.5f,291*sign),new Vector3(228,1,418));
        }
        Solid("Parish ground",new Vector3(0,-.5f,-5.25f),new Vector3(228,1,64.5f));
        Solid("South bank",new Vector3(0,-.5f,-62.25f),new Vector3(228,1,39.5f));
        foreach(int x in new[]{-30,0,30})
            Solid("Footbridge",new Vector3(x,-.5f,-40),new Vector3(4.4f,1,5));
        Solid("North bank",new Vector3(0,-.5f,64.5f),new Vector3(228,1,35));
        Solid("Ossuary floor",new Vector3(0,-3.75f,37),new Vector3(8,1,7));
        Solid("Organ",new Vector3(-3.4f,1,19.52f),new Vector3(2.17f,2,.92f));
        Solid("Sanctuary wall",new Vector3(0,2.65f,20.24f),new Vector3(6.2f,5.3f,.48f));
        Solid("Sanctuary ceiling",new Vector3(0,5.58f,17.6f),new Vector3(13,.56f,5.6f));
        for(int side=-1;side<=1;side+=2) {
            Solid("Orchard",new Vector3(side*59,-.5f,37),new Vector3(110,1,20));
            Solid("River meadow",new Vector3(side*82,-.5f,-40),new Vector3(64,1,5));
            // Invisible sloped collider follows the centreline of the carved stone treads.
            Quaternion slope=Quaternion.Euler(-side*Mathf.Atan(.5f)*Mathf.Rad2Deg,0,0);
            var stairs=Child("Crypt stair",new Vector3(0,-1.625f,37+side*6.75f)+slope*(Vector3.down*.2f));
            stairs.transform.rotation=slope;
            stairs.AddComponent<BoxCollider>().size=new Vector3(8,.4f,6.5f*Mathf.Sqrt(1.25f)+.02f);
            Solid("Rear door",new Vector3(side*6.16f,2.65f,20.24f),new Vector3(.68f,5.3f,.48f));
            Solid("Nave wall",new Vector3(side*6.35f,3,17.6f),new Vector3(.55f,6,5.7f));
            Solid("Portal",new Vector3(side*4.1f,3,14.6f),new Vector3(4.7f,6,1.2f));
            Solid("Pews",new Vector3(side*4,0.45f,16.5f),new Vector3(3.3f,.9f,2.2f));
            Solid("Stores",new Vector3(side*4,1,-15.6f),new Vector3(5.4f,2,1.65f));
        }
        Solid("Altar",new Vector3(0,.5f,19.5f),new Vector3(2,1,.9f));
        foreach(var house in Dispatch.Homes){
            if(!Dispatch.Upstairs(house))continue;
            var slope=Quaternion.Euler(-Mathf.Atan2(3.48f,7.02f)*Mathf.Rad2Deg,0,0);
            var run=Child("Study staircase",house+new Vector3(5.4f,1.81f,-.61f)+slope*(Vector3.down*.105f));
            run.transform.localRotation=slope;
            run.AddComponent<BoxCollider>().size=new Vector3(3.23f,.21f,7.86f);
            Solid("Stair stringer",house+new Vector3(3.9f,1.62f,-.61f),new Vector3(.16f,3.25f,7));
        }
        var obstacles = file.ReadInt32();
        for(int i=0;i<obstacles;i++)
            Solid("District collision", ReadVector(file), ReadVector(file));

        // Buildings and districts can be culled independently.
        districts = new Mesh[file.ReadInt32()];
        if (Application.isBatchMode) return;
        for(int i=0;i<districts.Length;i++) districts[i]=ReadDistrict(file,i);
    }

    Mesh ReadDistrict(BinaryReader file,int id)
    {
        // Flat normals require a unique vertex at each corner.
        int n = file.ReadInt32();
        var vertices = new Vector3[n];
        var colors = new Color32[n];
        var indices = new int[n];
        for (int i=0; i<n; i++)
        {
            vertices[i] = ReadVector(file);
            colors[i] = new Color32(file.ReadByte(),file.ReadByte(),file.ReadByte(),file.ReadByte());
            indices[i] = i;
        }
        var landscape = new Mesh { name="Riverhill "+id, indexFormat=IndexFormat.UInt32 };
        landscape.vertices = vertices;
        landscape.colors32 = colors;
        landscape.triangles = indices;
        landscape.RecalculateNormals();
        landscape.UploadMeshData(true);
        var section=Child(landscape.name,Vector3.zero);
        section.AddComponent<MeshFilter>().sharedMesh = landscape;
        var renderer = section.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = masonry;
        renderer.shadowCastingMode = ShadowCastingMode.TwoSided;
        return landscape;
    }

    GameObject Child(string label, Vector3 position)
    {
        var go = new GameObject(label);
        go.transform.SetParent(transform,false);
        go.transform.localPosition=position;
        return go;
    }

    void Solid(string label, Vector3 position, Vector3 size)
    {
        Child(label,position).AddComponent<BoxCollider>().size=size;
    }

    void OnDestroy()
    {
        if (RenderSettings.skybox == twilight) RenderSettings.skybox = null;
        if(districts!=null) foreach(var m in districts) if(m) Destroy(m);
        if(pools) Destroy(pools);
        if (masonry) Destroy(masonry);
        if (twilight) Destroy(twilight);
    }
}

using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Build once on every peer. Static scenery has no network traffic.</summary>
public sealed class Churchyard : MonoBehaviour
{
    Mesh landscape;
    Material masonry, twilight;
    const int MaxLanterns = 24;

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
        RenderSettings.fogDensity = .018f;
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
        var lights = new Vector4[MaxLanterns];
        var count = file.ReadInt32();
        for (int i=0; i<count; i++)
        {
            var position = ReadVector(file);
            lights[i] = new Vector4(position.x, position.y, position.z, position.y<1 ? .43f : 1f);
            if (Mathf.Abs(position.x) > 4) continue;
            var point = Child("Amber light", position).AddComponent<Light>();
            point.type = LightType.Point;
            point.color = new Color(1f,.64f,.26f);
            point.intensity = position.y < 1 ? 2.65f : 7f;
            point.range = position.y < 1 ? 3.55f : 5.8f;
            point.shadows = LightShadows.None;
        }
        masonry.SetFloat("_LampCount",count);
        masonry.SetVectorArray("_Lamps",lights);

        Solid("Moss",new Vector3(0,-.5f,0),new Vector3(34,1,42));
        for(int i=-1;i<=1;i+=2)
        {
            Solid("East-west",new Vector3(i*16.5f,4,0),new Vector3(1,10,42));
            Solid("North-south",new Vector3(0,4,i*20.5f),new Vector3(34,10,1));
        }
        for(int side=-1;side<=1;side+=2) {
            Solid("Nave wall",new Vector3(side*6.35f,3,17.6f),new Vector3(.55f,6,5.7f));
            Solid("Portal",new Vector3(side*4.1f,3,14.6f),new Vector3(4.7f,6,1.2f));
            Solid("Pews",new Vector3(side*4,0.45f,16.5f),new Vector3(3.3f,.9f,2.2f));
            Solid("Stores",new Vector3(side*4,1,-15.6f),new Vector3(5.4f,2,1.65f));
        }
        Solid("Altar",new Vector3(0,.5f,19.5f),new Vector3(2,1,.9f));
        var trunks = file.ReadInt32();
        for(int i=0;i<trunks;i++)
            Solid("Hawthorn", ReadVector(file), ReadVector(file));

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
        landscape = new Mesh { name="St. Omen", indexFormat=IndexFormat.UInt32 };
        landscape.vertices = vertices;
        landscape.colors32 = colors;
        landscape.triangles = indices;
        landscape.RecalculateNormals();
        landscape.UploadMeshData(true);
        gameObject.AddComponent<MeshFilter>().sharedMesh = landscape;
        var renderer = gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = masonry;
        renderer.shadowCastingMode = ShadowCastingMode.TwoSided;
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
        if (landscape) Destroy(landscape);
        if (masonry) Destroy(masonry);
        if (twilight) Destroy(twilight);
    }
}

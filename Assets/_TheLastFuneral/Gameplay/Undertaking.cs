using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Shared Blender meshes, split only for opaque cloth, metal and luminous inlays.</summary>
public static class Undertaking
{
    private static readonly Dictionary<string, Mesh> Models = new();
    private static Material[] finishes;

    public static void Pose(GameObject actor,string action,float time)
    {
        if(actor && actor.TryGetComponent<RiverhillRig>(out var rig))rig.Sample(action,time);
    }

    public static Transform Grip(GameObject actor) =>
        actor.TryGetComponent<RiverhillRig>(out var rig)?rig.RightHand:actor.transform;

    public static void Reach(GameObject actor,bool right,Vector3 target)
    {
        if(actor && actor.TryGetComponent<RiverhillRig>(out var rig))rig.Reach(right,target);
    }

    public static GameObject Make(string key)
    {
        if(key=="Mourner")key="Guest0";
        if(key!="Casket" && key!="Plot" && key!="Filled")
            return RiverhillRig.Create(key);
        if (!Models.TryGetValue(key, out var mesh) || !mesh)
            Models[key] = mesh = Load(key);

        var visual = new GameObject(key, typeof(MeshFilter), typeof(MeshRenderer));
        visual.GetComponent<MeshFilter>().sharedMesh = mesh;
        visual.GetComponent<MeshRenderer>().sharedMaterials = finishes;
        return visual;
    }

    private static Mesh Load(string key)
    {
        var source = Resources.Load<TextAsset>(key);
        if (!source) throw new FileNotFoundException($"Missing funeral model {key}.bytes");
        using var data = new BinaryReader(new MemoryStream(source.bytes));
        if (data.ReadUInt32() != 0x31464C54)
            throw new InvalidDataException($"Unexpected model version in {key}.bytes");

        var colors = data.ReadBytes(32 * 3);
        if (finishes == null || !finishes[0]) finishes = MakeFinishes(colors);

        int count = data.ReadInt32();
        var positions = new Vector3[count];
        var normals = new Vector3[count];
        var uv = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            positions[i] = new Vector3(data.ReadSingle(), data.ReadSingle(), data.ReadSingle());
            normals[i] = new Vector3(data.ReadSingle(), data.ReadSingle(), data.ReadSingle());
            uv[i] = new Vector2((data.ReadByte() + 0.5f) / 32f, 0.5f);
        }

        var mesh = new Mesh { name = key, vertices = positions, normals = normals, uv = uv, subMeshCount = 3 };
        for (int part = 0; part < 3; part++)
        {
            int[] indices = new int[data.ReadInt32()];
            for (int i = 0; i < indices.Length; i++) indices[i] = data.ReadUInt16();
            mesh.SetTriangles(indices, part, false);
        }
        mesh.RecalculateBounds();
        mesh.UploadMeshData(true);
        return mesh;
    }

    internal static Material[] MakeFinishes(byte[] colors)
    {
        var palette = new Texture2D(colors.Length/3, 1, TextureFormat.RGB24, false)
        {
            name = "Midnight procession",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        palette.LoadRawTextureData(colors);
        palette.Apply(false, true);
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        var glow = Shader.Find("Universal Render Pipeline/Unlit");
        var matte = new Material(lit) { name = "Velvet" };
        var metal = new Material(lit) { name = "Aged brass" };
        var spirit = new Material(glow) { name = "Will o' wisp" };
        matte.SetFloat("_Smoothness", 0.18f);
        metal.SetFloat("_Smoothness", 0.56f);
        metal.SetFloat("_Metallic", 0.31f);
        spirit.SetColor("_BaseColor", Color.white * 1.45f);
        var materials = new[] { matte, metal, spirit };
        foreach (var material in materials)
            material.SetTexture("_BaseMap", palette);
        return materials;
    }
}
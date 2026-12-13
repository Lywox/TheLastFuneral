using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Two draw calls for the waiting room. Does not alter the game camera or scene lighting.</summary>
public sealed class FuneralHall : MonoBehaviour
{
    const string RoomName = "The Season Room";
    Mesh room, motes;
    Material velvet, embers;

    public static void Build(Transform parent)
    {
        if (parent.Find(RoomName) != null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            return;
        var hall = Child(parent, RoomName).AddComponent<FuneralHall>();
        hall.Populate();
    }

    static GameObject Child(Transform parent, string label)
    {
        var child = new GameObject(label) { layer = parent.gameObject.layer };
        child.transform.SetParent(parent, false);
        return child;
    }

    static void Attach(GameObject go, Mesh mesh, Material material)
    {
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
    }

    static Vector3 Position(BinaryReader reader)
    {
        return new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
    }

    void Populate()
    {
        var asset = Resources.Load<TextAsset>("RiverhillHall");
        using var file = new BinaryReader(new MemoryStream(asset.bytes));
        if (file.ReadUInt32() != 0x314C4852u) throw new InvalidDataException("Unexpected waiting room mesh version.");
        motes = Candlelight(file);
        int groups = file.ReadInt32();
        int capacity = (int)(file.BaseStream.Length - file.BaseStream.Position - groups * 4) / 16;
        var positions = new Vector3[capacity];
        var colors = new Color32[capacity];
        var indices = new int[capacity];
        int cursor = 0;
        for (int g = 0; g < groups; g++)
        {
            int count = file.ReadInt32();
            for (int i = 0; i < count; i++, cursor++)
            {
                positions[cursor] = Position(file);
                colors[cursor] = new Color32(file.ReadByte(), file.ReadByte(), file.ReadByte(), file.ReadByte());
                indices[cursor] = cursor;
            }
        }
        room = new Mesh
        {
            name = "Oak, velvet and leaded glass",
            indexFormat = IndexFormat.UInt32,
            vertices = positions, colors32 = colors, triangles = indices
        };
        room.UploadMeshData(true);
        velvet = new Material(Resources.Load<Shader>("RiverhillHallStone"));
        embers = new Material(Resources.Load<Shader>("RiverhillHallMist"));
        Attach(gameObject, room, velvet);
        Attach(Child(transform, "Candlelight and dust"), motes, embers);
    }

    static Mesh Candlelight(BinaryReader file)
    {
        var positions = new List<Vector3>();
        var uv = new List<Vector2>();
        var phase = new List<Vector2>();
        var indices = new List<int>();
        var random = new System.Random(1859);
        float Range(float lo, float hi) => Mathf.Lerp(lo, hi, (float)random.NextDouble());
        void Quad(Vector3 p, float radius, bool dust)
        {
            int k = positions.Count;
            var wave = new Vector2(Range(0, 6.283f), dust ? 1 : 0);
            for (int j = 0; j < 4; j++)
            {
                float dx = (j & 1) == 0 ? -1 : 1;
                float dy = j < 2 ? -1 : 1;
                positions.Add(p + new Vector3(dx, dy, 0) * radius);
                uv.Add(new Vector2(dx, dy));
                phase.Add(wave);
            }
            indices.Add(k); indices.Add(k + 2); indices.Add(k + 1);
            indices.Add(k + 2); indices.Add(k + 3); indices.Add(k + 1);
        }
        int lights = file.ReadInt32();
        for (int i = 0; i < lights; i++)
        {
            var p = Position(file);
            float size = file.ReadSingle();
            Quad(p + new Vector3(0, size * .32f, -.052f), size * 2.9f, false);
        }
        for (int i = 0; i < 115; i++)
        {
            var p = new Vector3(Range(-4, 4), Range(.1f, 3.2f), Range(-.47f, 3f));
            Quad(p, Range(.006f, .017f), true);
        }
        var mesh = new Mesh { name = "Floating dust and flame haloes" };
        mesh.SetVertices(positions);
        mesh.SetUVs(0, uv);
        mesh.SetUVs(1, phase);
        mesh.SetTriangles(indices, 0);
        var bounds = mesh.bounds;
        bounds.Expand(.8f);
        mesh.bounds = bounds;
        mesh.UploadMeshData(true);
        return mesh;
    }

    void OnDestroy()
    {
        if (room) Destroy(room);
        if (motes) Destroy(motes);
        if (velvet) Destroy(velvet);
        if (embers) Destroy(embers);
    }
}

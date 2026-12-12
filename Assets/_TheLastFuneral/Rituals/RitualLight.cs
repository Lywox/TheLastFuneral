using UnityEngine;
using UnityEngine.Rendering;

// Local light ribbons and sparks share a single mesh. Invisible arcs keep their
// vertices so the UVs and triangle indices never need rebuilding during play.
public sealed class RitualLight : MonoBehaviour
{
    const int Segments = 56;
    const float Turn = Mathf.PI * 2;
    static readonly Color Mint = new(0.18f, 1.0f, 0.68f);
    static readonly Color Honey = new(1.0f, 0.45f, 0.08f);
    static Material glow;

    string cue;
    int bands, sparks, cursor;
    float age, duration;
    Color tint;
    Mesh mesh;
    Vector3[] positions;
    Vector2[] offsets;
    Color[] colors;

    public void Begin(string effect)
    {
        cue = effect;
        (bands, sparks, duration, tint) = cue switch
        {
            "halo"   => (1, 8, 0f, Mint),
            "bell"   => (3, 12, 1.9f, Honey),
            "water"  => (2, 21, 1.2f, new Color(.23f, .73f, 1f)),
            "escape" => (1, 18, 1.1f, Mint),
            "catch"  => (2, 15, .68f, Mint),
            "dig"    => (0, 11, .56f, new Color(.55f, .26f, .09f)),
            "seal"   => (1, 10, .72f, Honey),
            "bless"  => (2, 24, 1.45f, Mint),
            "bury"   => (1, 15, 1.55f, Honey),
            "win"    => (3, 38, 2.5f, Honey),
            _        => (0, 18, 1.6f, new Color(.82f, .14f, .04f))
        };

        if (!glow)
            glow = new Material(Resources.Load<Shader>("VotiveGlow"))
                { hideFlags = HideFlags.HideAndDontSave };
        mesh = new Mesh { name = "Votive " + cue };
        mesh.MarkDynamic();
        gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = glow;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        int quads = bands * Segments + sparks;
        positions = new Vector3[quads * 4];
        colors = new Color[positions.Length];
        offsets = new Vector2[positions.Length];
        var uv = new Vector2[positions.Length];
        var indices = new int[quads * 6];
        for (int q = 0; q < quads; q++)
        {
            int i = 4 * q, k = 6 * q;
            int w = q < bands * Segments ? 0 : 1;
            uv[i] = new Vector2(-w, -1);
            uv[i + 1] = new Vector2(w, -1);
            uv[i + 2] = new Vector2(w, 1);
            uv[i + 3] = new Vector2(-w, 1);
            indices[k] = indices[k + 3] = i;
            indices[k + 1] = i + 1;
            indices[k + 2] = indices[k + 4] = i + 2;
            indices[k + 5] = i + 3;
        }
        Animate(0);
        mesh.uv = uv;
        mesh.triangles = indices;
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (cue == "halo" ? 3 : 16));
    }

    void Update()
    {
        age += Time.deltaTime;
        if (duration > 0 && age >= duration) { Destroy(gameObject); return; }
        Animate(duration > 0 ? age / duration : 0f);
    }

    void OnDestroy()
    {
        if (mesh) Destroy(mesh);
    }

    void Animate(float t)
    {
        cursor = 0;
        float y = .85f + .04f * Mathf.Sin(age * 2.8f);
        for (int n = 0; n < bands; n++)
        {
            float u = Mathf.Clamp01((t - n * .13f) / (1 - n * .13f));
            float eased = u * (2 - u);
            float reach = cue switch { "bell" => 6f, "win" => 4f, "water" => 2f, _ => 1.05f };
            float radius = .12f + reach * eased;
            float h = .065f + .15f * n;
            float intensity = Mathf.Sin(Mathf.PI * u) * (1 - u);
            switch (cue)
            {
                case "halo":
                    radius = .28f; h = y; intensity = .5f;
                    break;
                case "seal": case "catch":
                    radius = 1.2f - eased; h += 1.3f * (1 - u);
                    break;
                case "bless": case "escape": case "bury":
                    h += .5f + eased * (cue == "escape" ? 1.85f : .86f);
                    radius = .25f + .43f * (1 - u);
                    break;
                case "bell":
                    h += .65f * (1 - u);
                    break;
            }
            Ring(radius, h, intensity, n);
        }

        for (int i = 0; i < sparks; i++)
        {
            float seed = Mathf.Repeat(.618034f * i, 1f);
            float angle = i * 2.4f;
            float u = Mathf.Clamp01((t - seed * .17f) / .83f);
            float spread = .1f + u * (.5f + seed);
            float height = .35f + u * (1 + seed);
            float intensity = Mathf.Sin(u * Mathf.PI);
            float size = .07f + .11f * seed;
            switch (cue)
            {
                case "halo":
                    u = Mathf.Repeat(age * .4f + seed, 1f);
                    angle += age * .95f;
                    spread = .28f + .08f * u;
                    height = y + .28f * u;
                    intensity = Mathf.Sin(u * Mathf.PI);
                    size *= .5f;
                    break;
                case "dig": case "water":
                    height = .04f + 4 * u * (1 - u) * (.35f + seed);
                    if (cue == "dig") { height *= .44f; spread *= .72f; }
                    break;
                case "catch": case "seal":
                    spread = (1 - u) * (1 + seed);
                    height = .68f + (1 - u) * seed;
                    angle += 3 * u;
                    break;
                case "lose":
                    height = (1 - u * u) * (1.8f + seed);
                    break;
                case "win":
                    height += 3.5f * u;
                    spread *= 2.6f;
                    size *= 1.8f;
                    break;
                case "bless": case "escape":
                    angle += u * 3.2f;
                    spread = .45f + .23f * Mathf.Cos(u * Turn);
                    height += .55f;
                    break;
            }
            var color = cue == "win" && i % 2 == 0 ? Mint : tint;
            color.a = Mathf.Max(intensity, 0);
            Spark(Polar(angle, spread, height), size, color);
        }
        mesh.SetVertices(positions, 0, positions.Length, MeshUpdateFlags.DontRecalculateBounds);
        mesh.SetUVs(1, offsets);
        mesh.SetColors(colors);
    }

    static Vector3 Polar(float a, float r, float y) => new(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);

    void Ring(float r, float y, float intensity, int band)
    {
        float width = cue == "halo" ? .022f : .045f;
        float start = age * .65f + band;
        var c = tint;
        for (int j = 0; j < Segments; j++)
        {
            float a = start + j * Turn / Segments, b = a + Turn / Segments;
            c.a = Mathf.Max(0, intensity) * (j % 14 == 0 && cue == "halo" ? 0 : 1);
            positions[cursor] = Polar(a, r - width, y - width * .4f);
            positions[cursor + 1] = Polar(b, r - width, y - width * .4f);
            positions[cursor + 2] = Polar(b, r + width, y + width * .4f);
            positions[cursor + 3] = Polar(a, r + width, y + width * .4f);
            for (int k = 0; k < 4; k++) colors[cursor++] = c;
        }
    }

    void Spark(Vector3 centre, float size, Color color)
    {
        float w = size * .72f;
        offsets[cursor] = new Vector2(-w, -size);
        offsets[cursor + 1] = new Vector2(w, -size);
        offsets[cursor + 2] = new Vector2(w, size);
        offsets[cursor + 3] = new Vector2(-w, size);
        for (int k = 0; k < 4; k++)
        {
            positions[cursor] = centre;
            colors[cursor++] = color;
        }
    }
}

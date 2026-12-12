using UnityEngine;

public static class Rites
{
    public static GameObject Halo(Transform parent)
    {
        var root = new GameObject("Blessing");
        root.transform.SetParent(parent, false);
        if (!Application.isBatchMode) root.AddComponent<RitualLight>().Begin("halo");
        return root;
    }

    public static void Burst(string cue, Vector3 point)
    {
        if (Application.isBatchMode) return;
        switch (cue)
        {
            case "bell": case "water": case "escape": case "catch": case "dig":
            case "seal": case "bless": case "bury": case "win": case "lose":
                var root = new GameObject("Rite - " + cue);
                root.transform.position = point;
                root.AddComponent<RitualLight>().Begin(cue);
                break;
        }
    }
}

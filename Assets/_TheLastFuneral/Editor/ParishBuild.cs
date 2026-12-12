using System;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

public static class ParishBuild
{
    const string Root="Assets/_TheLastFuneral/";
    const string ScenePath=Root+"Parish.unity";
    [MenuItem("Funeral/Create launch scene")]
    public static void Prepare() {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var player=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Multiplayer Controller.prefab"));
        player.name="Employee";
        player.GetComponent<UnityEngine.InputSystem.PlayerInput>().enabled=false;
        player.transform.localScale=Vector3.one;
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        Object.DestroyImmediate(player.GetComponent<PlayerInteraction>());
        Object.DestroyImmediate(player.GetComponentInChildren<ProximityVoice>(true));
        foreach(var r in player.GetComponentsInChildren<Renderer>(true)) r.enabled=false;
        var camera=player.GetComponentInChildren<Camera>(true);
        camera.clearFlags=CameraClearFlags.Skybox;
        camera.farClipPlane=200;
        camera.fieldOfView=74;
        var actor=PrefabUtility.SaveAsPrefabAsset(player,Root+"Employee.prefab");
        Object.DestroyImmediate(player);
        var net=new GameObject("Direct LAN").AddComponent<NetworkManager>();
        var transport=net.gameObject.AddComponent<UnityTransport>();
        net.NetworkConfig=new NetworkConfig { NetworkTransport=transport,PlayerPrefab=actor,ConnectionApproval=true, TickRate=30 };
        var spawns=new GameObject("Crew").AddComponent<PlayerSpawnManager>();
        var so=new SerializedObject(spawns);
        var points=so.FindProperty("_spawnPoints");
        points.arraySize=4;
        for(int i=0;i<4;i++) {
            var tr=new GameObject("Seat "+(i+1)).transform;
            tr.SetParent(spawns.transform); tr.position=Funeral.Spawn(i);
            points.GetArrayElementAtIndex(i).objectReferenceValue=tr;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        var foyer=new GameObject("Reception").AddComponent<Camera>();
        foyer.tag="MainCamera"; foyer.gameObject.AddComponent<AudioListener>();
        foyer.transform.position=new Vector3(7.7f,3.3f,-10);
        foyer.transform.LookAt(new Vector3(-6,3.1f,11));
        foyer.fieldOfView=52;
        var root=new GameObject("The Last Funeral");
        root.AddComponent<NetworkObject>();
        root.AddComponent<GameManager>();
        var game=root.AddComponent<Funeral>(); game.net=net; game.foyer=foyer;
        game.boxes=new PickupItem[3];
        for(int i=0;i<3;i++) {
            var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Item.prefab"));
            go.name="Client "+(char)('A'+i); go.transform.localScale=Vector3.one;
            go.transform.position=new Vector3((i-1)*5,.38f,-5);
            go.GetComponent<BoxCollider>().size=new Vector3(.96f,.66f,2.05f);
            var rb=go.GetComponent<Rigidbody>(); rb.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;
            rb.mass=3;
            game.boxes[i]=go.GetComponent<PickupItem>();
            string shader=i==0?"Lit":"Unlit";
            string path=Root+shader+".mat";
            if(!AssetDatabase.LoadAssetAtPath<Material>(path))
                AssetDatabase.CreateAsset(new Material(Shader.Find("Universal Render Pipeline/"+shader)),path);
            go.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(path);
        }
        if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new Exception("Scene not saved");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        PlayerSettings.productName="The Last Funeral";
        PlayerSettings.companyName="Lywox";
        PlayerSettings.defaultScreenWidth=1366; PlayerSettings.defaultScreenHeight=768;
        PlayerSettings.defaultIsNativeResolution=false;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;
        AssetDatabase.SaveAssets();
        Debug.Log($"PARISH {Application.dataPath} {Application.unityVersion} {UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline} {string.Join(", ",scene.GetRootGameObjects().Select(go=>go.name))}");
    }
    [MenuItem("Funeral/Build Windows")]
    public static void Build() => Run(false);
    public static void Check() => Run(true);
    static void Run(bool qa) {
        if(!System.IO.File.Exists(ScenePath)) Prepare();
        var scene=EditorSceneManager.OpenScene(ScenePath);
        var game=Object.FindFirstObjectByType<Funeral>();
        const string props=Root+"World/InteractiveProps/Prefabs/";
        GameObject Art(string name) => AssetDatabase.LoadAssetAtPath<GameObject>(props+name+".prefab") ?? throw new Exception("Missing prop "+name);
        game.coffinArt=Art("Coffin");game.moundArt=Art("DirtMound");
        game.roleTools=new[]{Art("RitualBook"),Art("Lantern"),Art("Shovel"),Art("CatchingNet")};
        game.altarArt=Art("Altar"); game.bookArt=Art("RitualBook");
        game.candleArt=Art("Candles"); game.waterArt=Art("HolyWaterBottle");
        EditorUtility.SetDirty(game);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        RuleTest();
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{ScenePath}, target=BuildTarget.StandaloneWindows64,
            locationPathName="Builds/"+(qa?"QA":"Windows")+"/TheLastFuneral.exe",
            extraScriptingDefines=qa?new[]{"PARISH_QA"}:Array.Empty<string>(),
            options=BuildOptions.CompressWithLz4 });
        Debug.Log($"PARISH BUILD {result.summary.result} {result.summary.totalSize} bytes");
        if(result.summary.result!=BuildResult.Succeeded) throw new Exception("Build failed");
    }
    public static void RuleTest() {
        void Expect(bool ok) { if(!ok) throw new Exception("Shift test failed"); }
        Expect(Funeral.Orders.Length==24 && Funeral.Orders.Select(r=>string.Join("",r)).Distinct().Count()==24);
        foreach(var row in Funeral.Orders)Expect(row.OrderBy(x=>x).SequenceEqual(new[]{1,2,3,4}));
        Shift s=default; s.Begin();
        Expect(!s.Apply(0,"bury",0,2));
        for(int j=0;j<20;j++)s.Tick();
        Expect(s.suspicion==0 && s.Has(0,Shift.Loose));
        Expect(s.Apply(0,"bell",0,0) && !s.Apply(0,"bell",0,0) && s.Get(0).stun>0 && s.dance>0);
        for(int i=0;i<3;i++) {
            Expect(s.Apply(i,"catch",0,3) && !s.Apply(i,"catch",1,3));
            Expect(!s.Apply((i+1)%3,"place",0,0) && !s.Apply(i,"place",1,0));
            Expect(s.Apply(i,"place",0,3) && !s.Apply(i,"stage",1,0));
            Expect(s.Apply(i,"seal",0,1) && !s.Apply(i,"bless",0,0));
            Expect(s.Apply(i,"stage",1,0) && s.Apply(i,"rite2",0,0,1) && s.step==0);
            Expect(s.Apply(i,"dig",1,2) && s.Apply(i,"dig",1,2));
            for(int j=1;j<=4;j++){
                Expect(!s.Apply(i,"bury",1,2));
                Expect(s.Apply(i,"rite"+j,j%2,0,j));
            }
            Expect(s.Apply(i,"bury",1,2) && !s.Has(i,Shift.Buried) && s.Get(i).fill==50);
            Expect(s.Apply(i,"bury",1,2) && !s.Apply(i,"bury",1,2));
        }
        Expect(s.phase==Shift.Won && s.Count==3 && s.mistakes==3);
        s.Begin(); Expect(s.Count==0 && s.round==2 && s.mistakes==0);
        Expect(s.Apply(0,"catch",1,3)); s.Escape(0);
        Expect(s.Carry(1)<0 && s.Has(0,Shift.Loose));
        s.remaining=1; s.Tick(); Expect(s.phase==Shift.Expired);
        s.Begin(); s.Alert(100); Expect(s.phase==Shift.Exposed);
        s.Begin();s.Credit(2,"catch");s.Credit(1,"pair");
        Expect(s.Stats(2).caught==1 && s.Stats(1).paired==1 && s.Stats(1).seconds==1);
        s.Begin(); Expect(s.Stats(2).caught==0 && s.Stats(1).paired==0);
        Debug.Log("PARISH RULES PASS");
    }
}


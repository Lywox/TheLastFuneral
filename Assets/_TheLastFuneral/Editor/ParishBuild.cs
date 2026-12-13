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
        bool ubuntu=Environment.GetCommandLineArgs().Contains("-ubuntuBuild");
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{ScenePath}, target=ubuntu?BuildTarget.StandaloneLinux64:BuildTarget.StandaloneWindows64,
            locationPathName=ubuntu?"Builds/Ubuntu/TheLastFuneral.x86_64":"Builds/"+(Environment.GetCommandLineArgs().Contains("-snareBuild")?(qa?"SnareQA":"Snare"):Environment.GetCommandLineArgs().Contains("-seatBuild")?(qa?"SeatQA":"Seat"):Environment.GetCommandLineArgs().Contains("-onlineBuild")?(qa?"OnlineQA":"Online"):Environment.GetCommandLineArgs().Contains("-amenBuild")?(qa?"AmenQA":"Amen"):Environment.GetCommandLineArgs().Contains("-sealBuild")?(qa?"SealQA":"Seal"):Environment.GetCommandLineArgs().Contains("-companyBuild")?(qa?"CompanyQA":"Company"):Environment.GetCommandLineArgs().Contains("-burialBuild")?(qa?"NorthRestQA":"NorthRest"):Environment.GetCommandLineArgs().Contains("-countyBuild")?(qa?"CountyQA":"County"):Environment.GetCommandLineArgs().Contains("-driveBuild")?(qa?"WheelsQA":"Drive"):Environment.GetCommandLineArgs().Contains("-callsBuild")?(qa?"HouseQA":"Calls"):Environment.GetCommandLineArgs().Contains("-crewBuild")?(qa?"CrewQA":"Crew"):Environment.GetCommandLineArgs().Contains("-oddBuild")?(qa?"JobsQA":"Jobs"):Environment.GetCommandLineArgs().Contains("-heistBuild")?(qa?"HeistQA":"Heist"):Environment.GetCommandLineArgs().Contains("-pactBuild")?(qa?"PactQA":"Pact"):qa?(Environment.GetCommandLineArgs().Contains("-nightBuild")?"NightQA":"QA"):Environment.GetCommandLineArgs().Contains("-nightBuild")?"Night":Environment.GetCommandLineArgs().Contains("-relayBuild")?"Relay":"Windows")+"/TheLastFuneral.exe",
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
        Dispatch.Check();OddChecks.Run();HeistTests.Run();
        PactTests.Run();
        NightRules();
        RelayRules();
        Debug.Log("PARISH RULES PASS");
    }
    static void NightRules(){
        void Check(bool pass,string label){if(!pass)throw new Exception("Long Night: "+label);}
        Shift s=default;s.Begin();s.level=Shift.LongMode;s.siteOffset=7;s.stride=5;
        Check(!s.Toll() && !s.Advance(),"no shortcut");
        var sites=new System.Collections.Generic.HashSet<int>();
        for(int w=0;w<3;w++){
            if(w>0)Check(s.Advance() && !s.Advance() && s.Total==3*w && s.Wishes==3*w,"bank");
            for(int i=0;i<3;i++){
                if(w>0){
                    Check(sites.Add(s.Site(i)) && !s.Apply(i,"catch",0,3) && !s.Apply(i,"seal",0,1),"locked");
                    if(w==1){
                        Check(s.Remember(i,0,1,1) && !s.Remember(i,1,2,1),"preview");
                        Check(s.Remember(i,2,5,1) && s.Get(i).notes==0,"wrong echo");
                        for(int j=1;j<=4;j++)Check(s.Remember(i,j,10+j,j),"echo");
                    }else{
                        Check(s.TakeLight(i,1) && !s.TakeLight(i,0) && !s.DeliverLight(i,0),"one courier");
                        s.ReturnLight(i);
                        Check(s.TakeLight(i,0) && s.DeliverLight(i,0) && !s.DeliverLight(i,0),"recovery");
                    }
                }
                Check(s.Apply(i,"catch",0,0) && s.Apply(i,"place",0,0) && s.Apply(i,"seal",0,0) && s.Apply(i,"stage",0,0),"stage");
                for(int j=1;j<=4;j++)Check(s.Apply(i,"rite"+j,0,0,j),"rite");
                for(int j=0;j<2;j++)Check(s.Apply(i,"dig",0,2),"dig");
                for(int j=0;j<2;j++)Check(s.Apply(i,"bury",0,2),"bury");
                Check(s.Total==3*w+i+1 && s.phase==Shift.Active && !s.Toll(),"no early victory");
            }
        }
        Check(s.LastCall && s.Bonus==180 && !s.Advance(),"last toll");
        for(int i=0;i<3;i++){
            double t=(4.5-i*.37)/.67;
            Check(sites.Add(s.Site(i)) && !s.Strike(i,t-.7) && s.Strike(i,t) && !s.Strike(i,t+.1) &&
                s.Strike(i,t+1/.67) && !s.Strike(i,t+2/.67),"bell timing");
        }
        Check(sites.Count==9 && s.Toll() && !s.Toll() && s.phase==Shift.Won,"end");
        s.Begin();Check(s.Total==0 && s.Bonus==0 && s.Bells==0,"reset");
        Check(s.Apply(0,"organ",0,0) && s.Apply(0,"supply",0,0) && s.Apply(0,"supply",0,0) &&
            s.Apply(0,"supply",0,0) && s.Apply(0,"water",0,0) && s.Apply(0,"catch",0,0) && s.Bonus==45,"jobs");
        s.Begin();Check(s.Extras==0,"clear jobs");
        Debug.Log("PARISH LONG NIGHT PASS 9 plots / 9 sites / 3 jobs / reset");
    }
    static void RelayRules(){
        void Check(bool ok,string name){if(!ok)throw new Exception("Relay check failed: "+name);}
        Shift s=default;s.Begin();
        Check(!s.InvokeSkill(2,2) && !s.InvokeSkill(-1,3),"invalid targets");
        for(int j=0;j<4;j++){
            Check(s.InvokeSkill(j,j,2,5) && !s.InvokeSkill(j,j,2,5),"roles and cooldown");
            Check(s.Stats(j).skills==1 && s.Stats(j).cooldown==Shift.Recharge(j),"accounting");
        }
        Check(s.Get(0).stun==5 && s.Get(1).stun==0 && s.Get(2).stun==5 && s.tracked==10,"snare visibility");
        Check(s.Has(2,Shift.Dug) && s.convoy==10 && s.sanctuary==12,"skill timers");
        for(int j=0;j<36;j++)s.Tick();
        Check(s.tracked==0 && s.sanctuary==0 && s.convoy==0 && s.InvokeSkill(0,0),"recharge");
        Check(s.Apply(0,"catch",0,0) && s.Apply(1,"catch",1,1),"two captures");
        Check(!s.Pass(0,0,0) && !s.Pass(0,0,1) && !s.Pass(0,1,2) && !s.Pass(0,0,5),"reject duplicate");
        Check(s.Pass(0,0,2) && s.Carry(0)<0 && s.Carry(2)==0 && s.Pass(0,2,0),"transfer");
        Check(s.Apply(0,"place",0,0) && s.Apply(0,"seal",0,0) && s.Bonus==10,"relay paid");
        Check(s.Apply(0,"stage",0,0) && s.Apply(0,"rite1",0,0,1),"start rite");
        Check(s.Apply(0,"rite1",0,0,2) && s.sanctuary==0 && s.step==1 && s.mistakes==0,"ward");
        s.Escape(0);
        Check(s.Apply(0,"catch",0,0) && s.Pass(0,0,2) && s.Apply(0,"place",2,2)
            && s.Apply(0,"seal",2,2) && s.Bonus==10,"no repeat payout");
        for(int success=0;success<=1;success++){
            s.Begin();
            Check(s.Bonus==0 && s.Stats(0).skills==0 && s.Stats(0).passes==0,"reset");
            for(int i=0;i<3;i++){
                var v=s.Get(i);v.wish=i;s.Set(i,v);
                Check(s.Apply(i,"catch",0,0) && s.Apply(i,"place",0,0) && s.Apply(i,"seal",0,0),"seal");
                if(i==0)for(int j=0;j<19-success;j++)s.Tick();
                Check(s.Apply(i,"stage",0,0),"stage");
                if(i==1 && success==0)Check(s.Apply(i,"rite2",0,0,1),"bad verse");
                if(success==1)for(int j=0;j<2;j++)Check(s.Apply(i,"dig",2,2),"dig early");
                for(int k=1;k<=4;k++)Check(s.Apply(i,"rite"+k,0,0,k),"complete rite");
                if(success==0)for(int j=0;j<2;j++)Check(s.Apply(i,"dig",2,2),"dig late");
                Check(s.Get(i).outcome==(success==1?Shift.Met:Shift.Missed) && s.Bonus==success*20*i,"wish");
                Check(s.Apply(i,"bury",2,2) && s.Apply(i,"bury",2,2) && !s.Apply(i,"bury",2,2),"burial");
            }
            Check(s.Bonus==success*60 && s.phase==Shift.Won,"payroll");
        }
        Debug.Log("PARISH RELAY RULES PASS");
    }
}

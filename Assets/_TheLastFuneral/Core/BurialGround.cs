using UnityEngine;

public partial class Funeral {
    static readonly int Excavation = Shader.PropertyToID("_Excavation");
    const float PitDepth = 1.28f;
    GameObject burialGround, shovelMark, spoilPile, freshMound;
    Transform soilSurface;
    readonly Transform[] clods = new Transform[17];
    float visualStroke;

    static void CloseExcavation(){
        Shader.SetGlobalVector(Excavation, Vector4.zero);
    }

    Mesh heapMesh;

    // Use one closed, faceted mound for the spoil and the finished cap.
    Mesh BuildHeapMesh(){
        const int sides=17;
        var rng=new System.Random(249);
        var vertices=new System.Collections.Generic.List<Vector3>();
        var faces=new System.Collections.Generic.List<int>[4];
        for(int i=0;i<faces.Length;i++)faces[i]=new System.Collections.Generic.List<int>();
        void Triangle(Vector3 a,Vector3 b,Vector3 c,int shade){
            int first=vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            faces[shade].Add(first);
            faces[shade].Add(first+1);
            faces[shade].Add(first+2);
        }
        // Clockwise contours as viewed from overhead. Each layer tapers toward the crest.
        var bottom=new Vector3[sides];
        var top=new Vector3[sides];
        float[] radii={1f,.88f,.59f,.29f};
        float[] heights={-.045f,.21f,.58f,.87f};
        for(int ring=0;ring<radii.Length;ring++){
            for(int j=0;j<sides;j++){
                float angle=2*Mathf.PI*(j+.12f*ring)/sides;
                float r=radii[ring]*(.92f+.14f*(float)rng.NextDouble());
                float height=heights[ring]+(ring==0?0:.105f*((float)rng.NextDouble()-.5f));
                top[j]=new Vector3(r*Mathf.Cos(angle),height,-r*Mathf.Sin(angle));
            }
            for(int j=0;j<sides;j++){
                int next=(j+1)%sides;
                if(ring==0){
                    Triangle(Vector3.down*.045f,top[next],top[j],0);
                    continue;
                }
                int shade=ring-1;
                Triangle(bottom[j],bottom[next],top[j],shade+rng.Next(2));
                Triangle(top[j],bottom[next],top[next],shade+rng.Next(2));
            }
            (bottom,top)=(top,bottom);
        }
        for(int j=0;j<sides;j++)Triangle(bottom[j],bottom[(j+1)%sides],Vector3.up,2+rng.Next(2));
        var mesh=new Mesh{name="Loose earth"};
        mesh.SetVertices(vertices);
        mesh.subMeshCount=faces.Length;
        for(int j=0;j<faces.Length;j++)mesh.SetTriangles(faces[j],j);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    GameObject Heap(Transform parent,Material[] soil){
        var mound=Group("Loose earth",parent);
        mound.AddComponent<MeshFilter>().sharedMesh=heapMesh;
        mound.AddComponent<MeshRenderer>().sharedMaterials=soil;
        for(int j=0;j<32;j++){
            float angle=j*2.4f;
            float r=.18f+(j%7)*.123f;
            float y=.96f-.94f*Mathf.Pow(r,1.42f);
            var point=new Vector3(r*Mathf.Sin(angle),y,r*Mathf.Cos(angle));
            var clump=Piece(mound.transform,point,new Vector3(.145f,.14f,.115f),
                soil[j%3],PrimitiveType.Sphere);
            clump.transform.localRotation=Quaternion.Euler(j*63,j*15,0);
        }
        return mound;
    }

    void BuildBurialGround(Transform root){
        burialGround = Group("North Rest", root);
        var site = burialGround.transform;
        var earth = JobColour(new Color(.30f,.18f,.115f));
        var clay = JobColour(new Color(.41f,.253f,.15f));
        var loam = JobColour(new Color(.21f,.119f,.087f));
        var chalk = JobColour(new Color(.53f,.369f,.24f));
        // The soil surface moves inside a lined opening in the county terrain.
        for(int layer=0;layer<5;layer++){
            float y = -.136f - layer*.27f;
            var material = layer==0 ? earth : layer==1 ? clay : layer==2 ? earth : loam;
            for(int sign=-1;sign<=1;sign+=2){
                Piece(site,new Vector3(sign*.766f,y,0),new Vector3(.094f,.276f,2.77f),material);
                Piece(site,new Vector3(0,y,sign*1.35f),new Vector3(1.51f,.276f,.11f),material);
            }
        }
        soilSurface = Piece(site,Vector3.zero,new Vector3(1.46f,.12f,2.62f),earth).transform;
        var rng = new System.Random(501);
        for(int j=0;j<54;j++){
            float x=(float)rng.NextDouble()-.5f;
            float z=(float)rng.NextDouble()-.5f;
            float radius=.035f+.065f*(float)rng.NextDouble();
            var fleck=Piece(soilSurface,new Vector3(x*.89f,.49f,z*.92f),
                new Vector3(radius,.38f,radius*.53f),j%4==0?chalk:loam,PrimitiveType.Sphere);
            fleck.transform.localRotation=Quaternion.Euler(0,j*37,0);
        }
        heapMesh=BuildHeapMesh();
        var shades=new[]{loam,earth,clay,JobColour(new Color(.48f,.31f,.204f))};
        spoilPile=Heap(site,shades);
        freshMound=Heap(site,shades);
        shovelMark=Group("Spade position",site);
        Ring(shovelMark.transform,.52f,16,JobColour(Brass));
        for(int j=0;j<clods.Length;j++){
            float radius=j==0?.21f:.055f+.023f*(j%4);
            clods[j]=Piece(site,Vector3.zero,new Vector3(radius,radius*.78f,radius*.84f),
                j%5==0?clay:j%3==0?loam:earth,PrimitiveType.Sphere).transform;
        }
    }

    static float SmoothPhase(float start,float end,float t){
        return Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,t));
    }

    void DrawBurialGround(CallSheet c,bool changed){
        bool visible=c.AtCemetery || c.step==Duty.Receipt;
        burialGround.SetActive(visible);
        if(!visible){
            CloseExcavation();
            return;
        }
        var plot=GraveSite(c);
        burialGround.transform.position=plot;
        Shader.SetGlobalVector(Excavation,new Vector4(plot.x,plot.z,.758f,1.341f));
        // Interpolate network samples, resetting at the start of each new load.
        if(changed || c.digger<0 || c.stroke<visualStroke-.16f)visualStroke=c.stroke;
        else visualStroke=Mathf.MoveTowards(visualStroke,c.stroke,Time.deltaTime*1.65f);
        bool digging=c.step==Duty.Dig;
        bool finished=c.step is Duty.Committal or Duty.Receipt;
        float lift=SmoothPhase(.25f,.43f,visualStroke);
        float land=SmoothPhase(.78f,.97f,visualStroke);
        float excavated=digging?(c.work+lift)/SpadeLoads:1;
        float returned=finished?1:c.step==Duty.Fill?(c.work+land)/SpadeLoads:0;
        float pile=digging?(c.work+land)/SpadeLoads:finished?0:c.step==Duty.Fill?1-(c.work+lift)/SpadeLoads:1;
        float ground=-PitDepth*(excavated-returned);
        soilSurface.localPosition=Vector3.up*(ground-.055f);
        spoilPile.transform.position=SoilHeap(c);
        spoilPile.SetActive(pile>.001f);
        float size=Mathf.Pow(Mathf.Clamp01(pile),1f/3f);
        spoilPile.transform.localScale=new Vector3(.89f,.84f,1.36f)*size;
        freshMound.SetActive(returned>.78f);
        freshMound.transform.localScale=new Vector3(.71f,.31f*Mathf.InverseLerp(.78f,1,returned),1.28f);
        shovelMark.SetActive(c.Earthwork && c.digger<0);
        shovelMark.transform.position=WorkSpot(c);
        foreach(var clod in clods)clod.gameObject.SetActive(false);
    }

    // Rotate shoulders between the cut and the spoil heap. The spade pivot is its top grip.
    void ShovelPose(GameObject actor, GameObject tool, CallSheet c){
        float t=visualStroke;
        float bite=SmoothPhase(0,.25f,t)-SmoothPhase(.25f,.49f,t);
        float swing=SmoothPhase(.33f,.68f,t)-SmoothPhase(.72f,1,t);
        bool digging=c.step==Duty.Dig;
        float yaw=Mathf.Lerp(74,-58,digging?swing:1-swing);
        var body=actor.transform;
        Vector3 feet=WorkSpot(c);
        body.SetPositionAndRotation(feet,Quaternion.Euler(19* bite-6*swing,yaw,0));
        float cast=SmoothPhase(.48f,.65f,t)-SmoothPhase(.68f,.87f,t);
        var top=feet+body.rotation*new Vector3(.12f,1.27f-.43f*bite,.31f+.18f*bite);
        var axis=body.rotation*new Vector3(-.21f,-.75f-.32f*bite+.73f*cast,.61f+.36f*cast).normalized;
        var rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(body.forward,axis),-axis);
        Undertaking.Reach(actor,true,top);
        Undertaking.Reach(actor,false,top+axis*.38f);
        tool.transform.SetPositionAndRotation(top,rotation);
        tool.transform.localScale=Vector3.one;

        // Soil rides on the blade before breaking into a fan of ballistic clods.
        if(t<.26f || t>.96f)return;
        Vector3 blade=top+axis*.974f;
        var release=Quaternion.Euler(-5,digging?-55:71,0);
        var launch=feet+release*new Vector3(-.08f,1.25f,1.28f);
        Vector3 target=digging?SoilHeap(c):GraveSite(c);
        target.y=digging?.76f*Mathf.Pow((c.work+1)/SpadeLoads,1f/3f):-PitDepth*(1-(c.work+1)/SpadeLoads);
        for(int j=0;j<clods.Length;j++){
            float phase=j*2.39996f+c.work*.82f;
            var spread=new Vector3(Mathf.Sin(phase),0,Mathf.Cos(phase)*1.46f)*(j%5*.093f);
            float flight=Mathf.InverseLerp(.64f,.87f+.021f*(j%5),t);
            if(flight>=1)continue;
            var clod=clods[j];
            clod.gameObject.SetActive(true);
            var origin=Vector3.Lerp(blade,launch,SmoothPhase(.59f,.64f,t));
            var path=Vector3.Lerp(origin,target,flight)+spread*(.19f+.81f*flight);
            path.y+=(1.25f+.24f*(j%4))*flight*(1-flight);
            clod.position=path;
            clod.rotation=Quaternion.Euler(420*flight,phase*57,90*flight);
        }
    }
}

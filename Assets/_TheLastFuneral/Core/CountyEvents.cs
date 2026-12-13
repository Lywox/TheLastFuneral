using UnityEngine;
public partial class Funeral {
    static readonly string[] fronts={"Clear","Rain","River fog","Snow","Power cut"};
    readonly GameObject[] witnesses=new GameObject[6];
    readonly GameObject[] standIns=new GameObject[6],visitors=new GameObject[4],awards=new GameObject[8];
    GameObject carriage,tokenCase,grove,offerCoffin;
    ParticleSystem showers;
    static int Front(CallSheet c)=>c.offer.contract switch{8=>1,5=>4,_=>(c.serial+c.seed/11)%5};
    static float Mist(CallSheet c)=>Front(c) switch{1=>.18f,2=>.49f,3=>.27f,4=>c.HasKit(5)?0:.39f,_=>0};
    static float LureRange(CallSheet c)=>c.offer.nature==7?3.95f:c.HasKit(4)?10:7.5f;
    static bool Feign(CallSheet c)=>c.offer.nature==2 && c.lure<=0 && (c.clock%5.2f)<2.43f;
    int stormMode=-1;
    void BuildCounty(Transform root){
        for(int j=0;j<6;j++){
            witnesses[j]=Undertaking.Make("Guest"+j);witnesses[j].transform.SetParent(root,false);
            standIns[j]=Undertaking.Make("Bones");standIns[j].transform.SetParent(root,false);
        }
        for(int j=0;j<4;j++){
            visitors[j]=Undertaking.Make("Guest"+(j%3));visitors[j].transform.SetParent(root,false);
        }
        Material gold=JobColour(Brass,true),ebony=JobColour(new Color(.1f,.085f,.11f),true);
        for(int j=0;j<awards.Length;j++){
            var cup=awards[j]=Group("Family keepsake",root);
            cup.transform.position=counter+new Vector3(-.87f,1.24f,(j-3.5f)*.42f);
            Piece(cup.transform,new(0,0,0),new(.25f,.13f,.25f),ebony);
            Piece(cup.transform,new(0,.19f,0),new(.085f,.15f,.085f),gold,PrimitiveType.Cylinder);
            Piece(cup.transform,new(0,.31f,0),new(.26f,.26f,.26f),gold,PrimitiveType.Sphere);
        }
        tokenCase=NightModels.Spawn("Letter",root);
        Aura(tokenCase,Brass,3.47f);
        offerCoffin=NightModels.Spawn("Pall",root);
        grove=Group("Vigil grove",root);
        for(int j=-1;j<=1;j+=2){
            var fir=grove.transform;
            Piece(fir,new(j*2.3f,2,0),new(.44f,2,.44f),ebony,PrimitiveType.Cylinder);
            for(int k=0;k<4;k++)Piece(fir,new(j*2.3f,3.1f+k*1.35f,0),new(3.95f-k*.78f,3.7f,3.85f-k*.78f),JobColour(new Color(.09f,.19f,.15f),true),PrimitiveType.Sphere);
        }
        carriage=Group("The midnight train",root);
        var coachBody=carriage.transform;
        var wine=JobColour(new Color(.41f,.09f,.085f),true);
        Piece(coachBody,new(0,1,0),new(4.3f,1.1f,1.12f),wine);
        Piece(coachBody,new(0,2.55f,0),new(4.52f,.18f,1.49f),ebony);
        for(int k=-2;k<=2;k++){
            Piece(coachBody,new(k*.83f,1.99f,0),new(.78f,1,.93f),gold);
            for(int side=-1;side<=1;side+=2){
                Piece(coachBody,new(k*.83f,2,side*.55f),new(.062f,1,.05f),wine);
                Piece(coachBody,new(k*.77f,.43f,side*.55f),new(.75f,.75f,.17f),ebony,PrimitiveType.Sphere);
            }
        }
        showers=Group("Weather",root).AddComponent<ParticleSystem>();
        showers.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=showers.main;main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=850;
        var emission=showers.emission;emission.rateOverTime=289;
        var shape=showers.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new(23,23,1);
        showers.transform.rotation=Quaternion.Euler(90,0,0);
        showers.GetComponent<ParticleSystemRenderer>().sharedMaterial=JobColour(new Color(.6f,.73f,.79f));
    }
    static void ResetLight(){
        if(RenderSettings.sun){RenderSettings.sun.color=new Color(.61f,.77f,1);RenderSettings.sun.intensity=1.28f;}
    }
    void CountyScene(CallSheet c,float t){
        int f=Front(c);
        bool wet=f==1 || f==3;
        var player=Local.transform.position;
        if(stormMode!=f){
            stormMode=f;
            var main=showers.main;main.startSpeed=f==1?18:4;main.startLifetime=f==1?.8f:3.5f;
            main.startSize3D=true;main.startSizeX=f==1?.018f:.05f;main.startSizeY=f==1?.34f:.055f;main.startSizeZ=.03f;
        }
        showers.transform.position=player+Vector3.up*9;
        bool roof=Mathf.Abs(player.x)<6.41f && player.z>14 && player.z<26 || Mathf.Abs(player.x-c.offer.House.x)<7.55f && Mathf.Abs(player.z-c.offer.House.z)<6.8f;
        if(wet && !roof && !showers.isPlaying)showers.Play();
        if((!wet || roof) && showers.isPlaying)showers.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        if(RenderSettings.sun){
            float day=c.serial%3==1?1:c.serial%3==2?.49f:0;
            RenderSettings.sun.color=Color.Lerp(new Color(.52f,.65f,1),new Color(1,.88f,.64f),day);
            RenderSettings.sun.intensity=f==4 && !c.HasKit(5)?.34f:.81f+day*1.07f;
        }
        for(int i=0;i<awards.Length;i++)awards[i].SetActive(i<c.clues);
        bool job=OnCase(c),line=job && IsLineup(c);
        for(int j=0;j<6;j++){
            bool interview=c.offer.contract==7;
            var person=interview?witnesses[j]:standIns[j];
            witnesses[j].SetActive(line && interview);
            standIns[j].SetActive(line && !interview);
            if(!line)continue;
            person.transform.SetPositionAndRotation(TagAt(c,j),Quaternion.Euler(0,j<3?90:-90,0));
            Undertaking.Pose(person,c.offer.contract==1?"idle":"wave",t+j);
        }
        for(int j=0;j<4;j++){
            var guest=visitors[j];
            bool arrive=c.step is Duty.Play or Duty.Chapel;
            guest.SetActive(arrive || j<2);
            if(!guest.activeSelf)continue;
            var location=arrive?new Vector3((j%2==0?-1:1)*(3.14f+j/2*1.75f),.17f,16.52f):
                new Vector3((j==0?-1:1)*(4+Mathf.PingPong(t*.79f,12)),0,-6.33f);
            guest.transform.SetPositionAndRotation(location,Quaternion.Euler(0,arrive?0:(Mathf.Repeat(t*.79f,24)>12?-90:90)*(j==0?-1:1),0));
            Undertaking.Pose(guest,arrive?"sit":"walk",t+j);
        }
        bool train=job && c.offer.contract==12;
        carriage.SetActive(train);
        if(train)carriage.transform.position=CaseStop(c);
        offerCoffin.SetActive(job && c.offer.contract==14);
        if(offerCoffin.activeSelf)offerCoffin.transform.position=CaseStop(c)+Vector3.up*.13f;
        grove.SetActive(job && c.offer.contract==13);
        if(grove.activeSelf)grove.transform.position=c.offer.House+Vector3.forward*(12.35f*Mathf.Sign(c.offer.House.z));
        tokenCase.SetActive(job && !line && !train);
        if(tokenCase.activeSelf)tokenCase.transform.SetPositionAndRotation(CaseStop(c)+Vector3.up*(1.21f+.062f*Mathf.Sin(t*3)),Quaternion.Euler(0,t*43,0));
    }
}

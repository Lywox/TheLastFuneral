using UnityEngine;

public partial class Funeral
{
    Mesh weatherMesh;
    Material weatherMat;
    GameObject weatherObject;
    Vector3[] drops;
    Vector2[] drifts;
    Color[] hues;
    const int Showers=970;
    float rainMix;
    bool wasWet;
    void CreateWeather(){
        weatherObject=new GameObject("Fine rain and fireflies");
        weatherMesh=new Mesh{name="Evening light"};
        weatherMesh.MarkDynamic();
        weatherMat=new Material(Resources.Load<Shader>("VotiveGlow"));
        weatherObject.AddComponent<MeshFilter>().sharedMesh=weatherMesh;
        var r=weatherObject.AddComponent<MeshRenderer>(); r.sharedMaterial=weatherMat;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;
        drops=new Vector3[Showers*4];drifts=new Vector2[drops.Length];hues=new Color[drops.Length];
        int[] quads=new int[Showers*6];
        var uv=new Vector2[drops.Length];
        for(int j=0;j<Showers;j++){
            int i=j*4,k=j*6;
            uv[i]=new Vector2(-1,-1);uv[i+1]=new Vector2(1,-1);
            uv[i+2]=new Vector2(1,1);uv[i+3]=new Vector2(-1,1);
            quads[k]=quads[k+3]=i;quads[k+1]=i+1;quads[k+2]=quads[k+4]=i+2;quads[k+5]=i+3;
        }
        weatherMesh.vertices=drops;weatherMesh.uv=uv;weatherMesh.triangles=quads;
        weatherMesh.bounds=new Bounds(Vector3.zero,Vector3.one*160);
    }
    void Weather(Vector3 p,bool indoors){
        if(!weatherObject)CreateWeather();
        bool wet=S.storm>1 && S.eventKind==15;
        rainMix=Mathf.MoveTowards(rainMix,wet?1:0,Time.deltaTime*.76f);
        bool active=S.phase==Shift.Active && !indoors && p.y>.1f;
        weatherObject.SetActive(active);
        if(!active)return;
        float t=(float)net.ServerTime.Time;
        if(wasWet!=(rainMix>.001f)){
            wasWet=!wasWet;
            if(!wasWet)System.Array.Clear(hues,0,hues.Length);
        }
        for(int j=0;j<(wasWet?Showers:77);j++){
            float seed=j*127.351f;
            float z=Mathf.Repeat(seed*1.7345f-p.z,23)-11.5f;
            float x=Mathf.Repeat(seed+(wasWet?t*.94f:.26f*Mathf.Sin(seed+t))-p.x,23)-11.5f;
            float y=wasWet?Mathf.Repeat(seed*.27f-t*(8.5f+j%5),9):1.1f+.88f*Mathf.Sin(t*.74f+seed);
            float opacity=1-Mathf.Clamp01((x*x+z*z)/122);
            var tint=wasWet?new Color(.27f,.46f,.61f)*(.62f*rainMix):new Color(.9f,.59f,.19f)*(.55f+.45f*Mathf.Sin(seed+1.72f*t));
            int i=j*4;
            var point=new Vector3(x+p.x,y,z+p.z);
            if(Mathf.Abs(point.x)<6.5f && point.z>13 && point.z<21)opacity=0;
            for(int k=0;k<4;k++){drops[i+k]=point;hues[i+k]=tint*opacity;}
            float w=wasWet?.012f:.029f,h=wasWet?.255f:.029f,s=wasWet?.018f:0;
            drifts[i]=new Vector2(-w+s,-h);drifts[i+1]=new Vector2(w+s,-h);
            drifts[i+2]=-drifts[i];drifts[i+3]=-drifts[i+1];
        }
        weatherMesh.vertices=drops;weatherMesh.uv2=drifts;weatherMesh.colors=hues;
    }
    void FreeWeather(){
        if(weatherMesh)Destroy(weatherMesh);if(weatherMat)Destroy(weatherMat);
    }
}

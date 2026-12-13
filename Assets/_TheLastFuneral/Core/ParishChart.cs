using UnityEngine;

// One engraving per address. Moving pins use this same north-up projection.
sealed class ParishChart {
    const int Size=576, C=Size/2, Rim=244;
    readonly Color32[] pixels=new Color32[Size*Size];
    static Color32 Shade(int rgb)=>new((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
    static readonly Color32 sepia=Shade(0x523721),umber=Shade(0x876638),red=Shade(0x9c3522),
        moss=Shade(0x576345),light=Shade(0xffebba),brass=Shade(0xe4bc70),slate=Shade(0x2e3025);
    int address=-1;
    int cemeteryPlot=-1;
    Vector2 centre;
    float scale;
    public Texture2D Sheet{get;private set;}
    Vector2 At(float x,float z)=>new(C+(x-centre.x)*scale,C-(z-centre.y)*scale);
    public Vector2 Offset(Vector3 p)=> (At(p.x,p.z)-new Vector2(C,C))/Size;

    void Plot(int x,int y,Color32 ink){
        if((x-C)*(x-C)+(y-C)*(y-C)<=Rim*Rim)pixels[(Size-1-y)*Size+x]=ink;
    }
    void Dot(Vector2 v,float radius,Color32 ink){
        int x=Mathf.RoundToInt(v.x),y=Mathf.RoundToInt(v.y),n=(int)radius;
        for(int i=-n;i<=n;i++)for(int j=-n;j<=n;j++)if(i*i+j*j<=radius*radius)Plot(x+i,y+j,ink);
    }
    void Stroke(Vector2 a,Vector2 b,float radius,Color32 ink){
        if(Mathf.Min(a.x,b.x)>C+Rim+radius || Mathf.Max(a.x,b.x)<C-Rim-radius ||
            Mathf.Min(a.y,b.y)>C+Rim+radius || Mathf.Max(a.y,b.y)<C-Rim-radius)return;
        int n=1+(int)Vector2.Distance(a,b);
        Vector2 step=(b-a)/n;
        for(int j=0;j<=n;j++)Dot(a+step*j,radius,ink);
    }
    void Paper(){
        uint seed=31991;
        for(int j=-C;j<C;j++)for(int i=-C;i<C;i++){
            float r=Mathf.Sqrt(i*i+j*j);
            if(r>284)continue;
            seed=unchecked(seed*1664525+1013904223);
            float grain=(seed>>24)/255f-.5f;
            Color32 ink;
            if(r<Rim+1){
                float wash=Mathf.PerlinNoise(i*.023f+47,j*.023f+37);
                int value=(int)(wash*34+grain*25-31*r*r/(Rim*Rim));
                if((i+300)%40==0 || (j+300)%40==0)value-=22;
                if(i==0 || j==0 || Mathf.Abs(i)==Mathf.Abs(j))value-=10;
                ink=new Color32((byte)(214+value),(byte)(185+value),(byte)(132+value),255);
            }else{
                // Engraved minute track between two bevelled brass lips.
                float azimuth=Mathf.Atan2(i,-j)*Mathf.Rad2Deg;
                float tick=Mathf.Abs(Mathf.DeltaAngle(azimuth,Mathf.Round(azimuth/5)*5));
                float depth=Mathf.Abs(Mathf.DeltaAngle(azimuth,Mathf.Round(azimuth/15)*15))<.44f?12:6;
                float sheen=.57f-(i+j)*.00136f+grain*.23f;
                Color32 metal=Color32.Lerp(umber,light,sheen);
                ink=r>281?Shade(0x211914):r>278?sepia:r>273?metal:r>271?brass:r>269?umber:
                    r>251?(tick<.34f && r>269-depth?brass:slate):r>249?sepia:r>246?metal:sepia;
            }
            pixels[(C-j-1)*Size+i+C]=ink;
        }
    }
    void Hall(float x,float z,float w,float d,Color32 roof){
        var a=At(x,z);
        int rx=Mathf.RoundToInt(w*scale*.5f),ry=Mathf.RoundToInt(d*scale*.5f);
        for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++){
            int edge=Mathf.Min(rx-Mathf.Abs(i),ry-Mathf.Abs(j));
            bool hatch=j>0?(j%4==0):(i+j)%9==0;
            Plot((int)a.x+i,(int)a.y+j,edge<2?sepia:j==0 || rx-Mathf.Abs(i)==ry-Mathf.Abs(j)?light:hatch?umber:roof);
        }
    }
    void PrintCounty(Dispatch.Offer a){
        void Path(float x,float z,float endX,float endZ,float r,Color32 ink)=>Stroke(At(x,z),At(endX,endZ),r,ink);
        Path(-60,-40,60,-40,2.6f*scale,Shade(0x618080));
        Path(-60,-39,60,-39,1,Shade(0xafd2b6));
        for(int i=0;i<2;i++){
            void Road(float x,float z,float endX,float endZ,float size=1){
                Path(x,z,endX,endZ,Mathf.Max(1,1.11f*scale*size)+(i==0?1.5f:0),i==0?umber:light);
            }
            Road(0,-32,0,27);Road(-40,-32,40,-32,2.2f);Road(-33,-45,33,-45);
            Road(-15,24,15,24);Road(-61,52,61,52);Road(-57,-49,57,-49);
            for(int k=-30;k<=30;k+=30)Road(k,-36,k,-44);
            for(int s=-1;s<=1;s+=2){
                Road(0,0,s*107,0,1.4f);Road(s*105,-12,s*105,12);
                Road(s*22,-11,s*22,71);Road(s*61,-52,s*61,52,1.5f);
                Road(s*39,-12,s*39,3);Road(s*39,9,s*39,25);
                Road(s*12,10,s*12,37);Road(s*12,-17,s*12,-5);
                for(int d=-1;d<=1;d+=2){
                    Road(10*s,d*10.5f,108*s,d*10.5f,1.45f);
                    Road(70*s,d*37,110*s,d*37);
                    Road(61*s,d*52,97*s,d*52,1.45f);
                }
            }
            for(int k=0;k<Dispatch.Homes.Length;k++){
                var v=Dispatch.Homes[k];
                Road(v.x,v.z,v.x,new Dispatch.Offer{home=k}.Lane,.65f);
            }
            for(int side=-1;side<=1;side+=2){
                Road(145*side,-350,145*side,350);
                Road(-449,180*side,449,180*side);
                Road(-449,350*side,449,350*side);
                Road(97*side,52,227*side,52);Road(97*side,-52,227*side,-52);
            }
        }
        var olive=Shade(0x89925f);
        var rand=new System.Random(97);
        for(int s=-1;s<=1;s+=2){
            Hall(30*s,16,7,6,slate);
            Hall(21*s,-22,7,6,moss);
            Hall(30*s,-22,7,6,umber);
            for(int d=-1;d<=1;d+=2){
                // Orchards, windmills and clusters of pines on the wooded ridges.
                for(int k=0;k<2;k++)for(int row=0;row<2;row++)for(int j=0;j<7;j++){
                    var tree=At((40+k*28+j*2.25f)*s,d*(58.48f+row*8.57f));
                    Dot(tree,scale,moss);Dot(tree-Vector2.one,scale*.61f,olive);
                }
                var mill=At(34*s,65*d);
                Dot(mill,scale*3,sepia);Dot(mill,scale*2,light);
                for(int k=-1;k<=1;k+=2){
                    var wing=new Vector2(4,4*k)*scale;
                    Stroke(mill-wing,mill+wing,1.5f,sepia);
                }
                for(int k=0;k<110;k++){
                    int x=rand.Next(4,111),z=k<42?rand.Next(75,84):k<64?rand.Next(1,76):rand.Next(40,47);
                    if(k>=42 && k<64)x=rand.Next(109,116);
                    if(z<49 && (x<36 || x<54 && d<0 || Mathf.Abs(x-61)<5))continue;
                    var tip=At(x*s,z*d);
                    int h=(int)(3.35f*scale);
                    for(int j=0;j<h;j++)for(int l=-j/2;l<=j/2;l++)Plot((int)tip.x+l,(int)tip.y+j,l<0?olive:moss);
                    Dot(tip+Vector2.up*h,1,sepia);
                }
            }
        }
        Hall(0,18,14,10,slate);
        Path(-3,19,3,19,1.7f,light);Path(0,21,0,14,1.7f,light);
        Hall(0,37,8,18,umber);
        for(int side=-1;side<=1;side+=2){
            Path(7*side,24,7*side,57,1.2f,light);
            Path(19*side,55,19*side,77,1,sepia);
        }
        Path(-19,77,19,77,1,sepia);
        Path(-19,55,19,55,1,sepia);
        foreach(var site in Funeral.BurialSites){
            Path(site.x-1,site.z+1,site.x+1,site.z+1,1,sepia);
            Path(site.x,site.z-1.65f,site.x,site.z+2,1,sepia);
        }
        for(int j=0;j<Dispatch.Homes.Length;j++){
            var v=Dispatch.Homes[j];
            Hall(v.x,v.z,14,12,(j&1)==1?Shade(0x9e5940):Shade(0x707951));
            if((j&1)==1)Hall(v.x+3.4f,v.z,3,5,sepia);
        }
        if(cemeteryPlot>=0){
            var route=Funeral.CemeteryWalk(cemeteryPlot);
            for(int i=1;i<route.Length;i++){
                var p=route[i-1];
                var q=route[i];
                Path(p.x,p.z,q.x,q.z,3.4f,light);
                Path(p.x,p.z,q.x,q.z,2.2f,red);
            }
            return;
        }
        // Print the route directly from the same bends that guide the driver.
        for(int i=0;i<a.Corners;i++){
            var p=a.Road(a.Station(i));var q=a.Road(a.Station(i+1));
            var start=At(p.x,p.z);var end=At(q.x,q.z);
            Stroke(start,end,3.9f,light);
            Stroke(start,end,3.1f,red);
            for(float t=6;t<Vector2.Distance(start,end);t+=14)Dot(start+(end-start).normalized*t,1.3f,light);
        }
    }
    public void Prepare(Dispatch.Offer a,bool county,int plot=-1){
        if(Sheet && address==a.home && plot==cemeteryPlot)return;
        cemeteryPlot=plot;
        address=a.home;
        centre=county?Vector2.zero:new Vector2(a.House.x,a.House.z)*.5f;
        scale=county?(a.home>=16 && plot<0?.39f:1.85f):210/(centre.magnitude+7);
        if(!county && plot>=0){
            centre=new Vector2(0,40);
            scale=5.65f;
        }
        Paper();PrintCounty(a);
        if(!Sheet)Sheet=new Texture2D(Size,Size,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp,name="Riverhill survey"};
        Sheet.SetPixels32(pixels);Sheet.Apply();
    }
}

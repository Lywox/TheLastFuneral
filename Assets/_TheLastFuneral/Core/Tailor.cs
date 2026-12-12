using Unity.Netcode;
using UnityEngine;

public partial class Funeral
{
    readonly NetworkVariable<int> colours=new();
    static readonly string[] clothNames={"Original","Amethyst","Evergreen","Garnet"};
    static readonly int[] costs={0,0,90,180};
    readonly Texture2D[,] palettes=new Texture2D[4,4];
    readonly int[] castLooks={-1,-1,-1,-1};
    int owned=3,look;
    int Look(int seat)=>(colours.Value>>(2*seat))&3;
    void LoadOutfits(){
#if !PARISH_QA
        owned=PlayerPrefs.GetInt("CrewOutfits",3)|3;
        look=PlayerPrefs.GetInt("CrewCloth",0)&3;
        if((owned&(1<<look))==0)look=0;
#endif
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void DressRpc(int choice,RpcParams rpc=default){
        if(choice<0 || choice>3)return;
        int seat=LobbySeat(rpc);
        if(seat<0 || Ready(seat))return;
        int shift=seat*2;
        colours.Value=(colours.Value&~(3<<shift))|(choice<<shift);
    }
    void Tailor(int mine,float x){
        if(Ready(mine) || departure.Value>0){
            Text(x,97,238,37,clothNames[Look(mine)]+"    /    $"+savings,15,Dim,true);return;
        }
        if(Button(x,90,233,"Coat   "+clothNames[look]+"    /    $"+savings+"    ›")){
            int option=quote>0?0:(look+1)%4;
            if((owned&(1<<option))==0){
                if(savings<costs[option]){
                    Say(clothNames[option]+" costs $"+costs[option]+". Back to original.");
                    option=0;
                }else{quote=option;return;}
            }
            quote=0;SelectOutfit(option);
        }
        if(quote>0){
            if(Button(x,38,233,"Buy "+clothNames[quote]+" for $"+costs[quote]+"?",true)){
                if(savings>=costs[quote] && (owned&(1<<quote))==0){
                    savings-=costs[quote];owned|=1<<quote; SelectOutfit(quote);
                }
                quote=0;
            }
        }
    }
    int quote;
    void SelectOutfit(int option){
        look=option; DressRpc(look);
#if !PARISH_QA
        PlayerPrefs.SetInt("CompanyFunds",savings);PlayerPrefs.SetInt("CrewOutfits",owned);
        PlayerPrefs.SetInt("CrewCloth",look);PlayerPrefs.Save();
#endif
    }
    void Wear(GameObject model,int role,int shade){
        if(Application.isBatchMode || !model)return;
        var renderer=model.GetComponent<SkinnedMeshRenderer>();
        if(!renderer)return;
        if(shade==0){renderer.SetPropertyBlock(null);return;}
        if(!palettes[role,shade]){
            var bytes=Resources.Load<TextAsset>("Cast"+models[role]).bytes;
            byte[] pixels=new byte[64*3];
            System.Array.Copy(bytes,4,pixels,0,pixels.Length);
            int jacket=new[]{24,48,29,35}[role];
            int vest=new[]{1,50,45,33}[role];
            int dye=shade==1?36:shade==2?28:32;
            System.Array.Copy(bytes,4+(dye+1)*3,pixels,3*jacket,3);
            System.Array.Copy(bytes,4+(dye+2)*3,pixels,3*vest,3);
            var palette=palettes[role,shade]=new Texture2D(64,1,TextureFormat.RGB24,false);
            palette.filterMode=FilterMode.Point;
            palette.wrapMode=TextureWrapMode.Clamp;
            palette.LoadRawTextureData(pixels);palette.Apply(false,true);
        }
        var block=new MaterialPropertyBlock();
        block.SetTexture("_BaseMap",palettes[role,shade]);renderer.SetPropertyBlock(block);
    }
}

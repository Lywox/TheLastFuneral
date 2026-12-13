using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    static readonly Vector3 officeDoor=new(-30,0,-17.8f),counter=new(-31.82f,0,-22);
    static readonly string[] improvements={"Coach transmission","Electric trolley","Twin lid bolts","Tempered shovel","Long-range detector","Storm generator","Chapel acoustics","Company crest"};
    static readonly string[] perks={"Faster on long roads","Less sway on corners","Half the rattle damage","Faster digs and fills","Longer lure range","Clear blackout fog","Shorter error recovery","Premium service bonus"};
    static readonly int[] cost={150,135,125,110,125,165,145,235};
    static readonly int[] threshold={5,3,1,1,3,8,12,20};
    static readonly string[] archive={
        "A letter from my father, postmarked a day after we buried him.",
        "The receipt is signed twice. The second signature is mine.",
        "The Mercy register lists eight passengers. None checked out.",
        "A ticket stub is sewn into the shroud. Platform zero, midnight.",
        "The night porter swears an empty hearse paid the toll.",
        "A tape of the vigil ends with my own voice calling from below.",
        "The grave marked UNKNOWN contains the keys to our office.",
        "Dad left the night shift to me. The phone will never stop ringing."
    };
    static string Review(CallSheet c)=>c.spill>0?"“We passed him twice on the way here.”":c.damage>=30?"“I counted more bumps than prayers.”":
        c.heirloom>0?"“You even saved the letter. Thank you.”":c.damage>0?"“A little bumpy. Beautiful service.”":"“He finally stopped asking to go home.”";
    static int Rating(CallSheet c)=>Mathf.Clamp(5-c.damage/12-(c.spill>0?1:0),1,5);
    int pageRead;
    bool ledger;
    bool touring;
    void SetTour(bool visit){
        touring=visit;ledger=false;
        var motor=Local.GetComponent<CharacterController>();motor.enabled=false;
        Local.transform.SetPositionAndRotation(visit?officeDoor+Vector3.up*1.1f+Vector3.right*(Slot(Local)-1.5f)*.6f:Spawn(Slot(Local)),visit?Quaternion.Euler(0,180,0):Quaternion.identity);
        motor.enabled=true;atDesk=!DeskOpen;
    }
    static void RestoreBooks(ref CallSheet c){
        c.cash=-240;
#if !PARISH_QA
        if(PlayerPrefs.HasKey("Parish.book.v1")){
            c.cash=PlayerPrefs.GetInt("Parish.cash");
            c.completed=Mathf.Max(0,PlayerPrefs.GetInt("Parish.total"));
            c.serial=c.completed;
            c.night=PlayerPrefs.GetInt("Parish.rent");
            c.perfect=PlayerPrefs.GetInt("Parish.perfect");
            c.standing=PlayerPrefs.GetInt("Parish.rating");
            c.clues=Mathf.Clamp(PlayerPrefs.GetInt("Parish.pages"),0,8);
            c.equipment=PlayerPrefs.GetInt("Parish.kit");
            c.lastHome=PlayerPrefs.GetInt("Parish.home",-1);
            c.lastPlot=PlayerPrefs.GetInt("Parish.plot",-1);
            c.lastKind=PlayerPrefs.GetInt("Parish.kind",-1);
        }
#endif
    }
    static void SaveBooks(CallSheet c){
#if !PARISH_QA
        PlayerPrefs.SetInt("Parish.book.v1",1);
        PlayerPrefs.SetInt("Parish.total",c.completed);
        PlayerPrefs.SetInt("Parish.cash",c.cash);
        PlayerPrefs.SetInt("Parish.rent",c.night);
        PlayerPrefs.SetInt("Parish.perfect",c.perfect);
        PlayerPrefs.SetInt("Parish.rating",c.standing);
        PlayerPrefs.SetInt("Parish.pages",c.clues);
        PlayerPrefs.SetInt("Parish.kit",c.equipment);
        PlayerPrefs.SetInt("Parish.home",c.lastHome);
        PlayerPrefs.SetInt("Parish.plot",c.lastPlot);
        PlayerPrefs.SetInt("Parish.kind",c.lastKind);
        PlayerPrefs.Save();
#endif
    }
    static bool Purchase(ref CallSheet c,int item){
        if(item<0 || item>=cost.Length || c.step!=Duty.Phone || c.Level<threshold[item] || c.HasKit(item) || c.cash<cost[item])return false;
        c.cash-=cost[item];c.equipment|=1<<item;SaveBooks(c);
        return true;
    }
    bool OfficeKeys(Keyboard k,CallSheet c){
        if(c.step!=Duty.Phone)return false;
        if(k.hKey.wasPressedThisFrame){SetTour(!touring);return true;}
        if(k.uKey.wasPressedThisFrame || touring && k.eKey.wasPressedThisFrame && Within(Local.transform.position,counter,2.5f)){
            if(touring && !ledger && !Within(Local.transform.position,counter,2.5f))return true;
            ledger=!ledger;pageRead=Mathf.Max(0,c.clues-1);
            return true;
        }
        return touring || ledger;
    }
    void OfficeView(CallSheet c){
        float x=width*.5f-442;
        if(!ledger){
            Stamp(darkBottom,0,470,width,260,Ink);
            Type(x,562,884,46,"RIVERHILL   /   LEVEL "+c.Level+"      •      $"+c.cash,20,Pulp,true);
            Text(x,610,884,38,Within(Local.transform.position,counter,2.5f)?"E    Open the company books":"Walk to the office counter    /    "+Mathf.CeilToInt(Distance(Local.transform.position,counter))+" m",23,Chalk,true,true);
            Type(x,656,884,29,"H    Return to dispatch",17,Pulp,true);
            return;
        }
        RectFill(0,top,width,screenH,Fade(Ink,.84f));
        Stationery(x,57,884,598);
        Text(x+40,85,620,49,"Riverhill    /    Company books",32,Print,false,true);
        Type(x+635,98,205,27,"LV "+c.Level+"      $"+c.cash,20,Wax,true);
        Type(x+39,146,812,26,c.completed+" services    •    "+c.perfect+" perfect    •    "+(c.completed>0?(c.standing/(float)c.completed).ToString("0.0")+" / 5":"No reviews yet")+(c.Level>=30?"    •    Prestige":"")+"    •    $490 rent every third call",17,Sepia);
        LineBreak(x+38,192,808,Sepia);
        for(int j=0;j<8;j++){
            float y=207+43*j;
            Text(x+39,y,228,40,improvements[j],19,Print);
            Type(x+275,y,298,40,perks[j],16,Sepia);
            Rect r=new(x+635,y+2,204,36);
            bool locked=c.Level<threshold[j],owned=c.HasKit(j),buy=IsServer && !owned && !locked && c.cash>=cost[j];
            RectFill(r.x,r.y,r.width,r.height,buy?Color.Lerp(Print,Wax,Focused(r)):Fade(Sepia,.12f));
            Type(r.x,r.y,204,36,owned?"Installed":locked?"Level "+threshold[j]:"$"+cost[j]+(buy?"    Install":""),16,buy?Chalk:Wax,true);
            if(buy && Press(r,"click"))RequestCall(OrderKey.Buy,j);
        }
        LineBreak(x+38,565,808,Sepia);
        pageRead=Mathf.Clamp(pageRead,0,Mathf.Max(0,c.clues-1));
        Type(x+39,577,809,22,"FAMILY ARCHIVE     "+(c.clues>0?pageRead+1:0)+" / 8    ·    "+c.clues+" found"+(c.clues>1?"    ·    Click letter to turn page":""),14,Wax);
        Text(x+39,600,809,31,c.clues==0?"Tracker   /   Collect letters inside the houses to piece together the story.":archive[pageRead],17,Print);
        if(c.clues>1 && Press(new Rect(x+39,573,809,64),"paper"))pageRead=(pageRead+1)%c.clues;
        Rect back=new(x+238,661,408,40);
        Text(back.x,back.y,408,40,"U    Close the books",20,Pulp,true);
        if(Press(back))ledger=false;
    }
}

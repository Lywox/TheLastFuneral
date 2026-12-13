using UnityEngine;
using UnityEngine.InputSystem;

public partial class Funeral {
    static readonly Color PaperIvory=new(.955f,.882f,.727f),Sepia=new(.275f,.203f,.137f),Wax=new(.48f,.122f,.106f),Print=new(.118f,.101f,.098f);
    static readonly string[] caseMark={"fare","ball","lens","music","watch","latch","hat","fiddle"};
    static readonly string[] pressure={"Quiet","Uneasy","Restless","Wild"};
    static readonly string[] directionLine={"Level streets","Brake before each turn","Guard the lid early","Longer readings","Extra escape attempts","Keep turns wide"};
    void Stationery(float x,float y,float w,float h,float glow=0){
        if(Event.current.type!=EventType.Repaint)return;
        for(int n=5;n>0;n--)RectFill(x-n*2,y+7-n*1.35f,w+n*4,h+n*3,Fade(Color.black,.132f));
        Color paper=Color.Lerp(PaperIvory,new Color(1,.95f,.804f),glow);
        RectFill(x,y,w,h,paper);
        Stamp(darkTop,x,y,w,93,Fade(Sepia,.076f));
        Stamp(darkBottom,x,y+h-94,w,94,Fade(Wax,.056f));
        GUI.color=Fade(Sepia,.083f);
        GUI.DrawTextureWithTexCoords(new Rect(x,y,w,h),noise,new Rect(0,0,w/280,h/140));
        GUI.color=Color.white;
        Outline(x+10,y+10,w-20,h-20,Fade(Sepia,.6f),1);
        for(int i=0;i<4;i++){
            var px=x+((i&1)>0?w-17:17);var py=y+(i>=2?h-17:17);
            Glyph("diamond",px,py,7,Sepia);
        }
    }
    void LineBreak(float x,float y,float w,Color ink){
        RectFill(x,y,w*.5f-11,1,Fade(ink,.58f));RectFill(x+w*.5f+11,y,w*.5f-11,1,Fade(ink,.58f));
        Glyph("diamond",x+w*.5f,y,8,ink);
    }
    void PhonePanel(CallSheet c){
        float m=width*.5f;
        RectFill(0,top,width,screenH,Fade(Ink,.56f));
        Stamp(vignette,0,top,width,screenH,Ink);
        Stamp(darkBottom,0,462,width,258-top,Ink);
        Type(m-475,41,328,30,"RIVERHILL   &   CO.",16,Pulp);
        Text(m-235,29,470,56,"Choose a house call",38,Chalk,true,true);
        Type(m+244,41,252,30,"Night "+((c.serial-1)/3+1)+"      •      Call "+((c.serial-1)%3+1)+" of 3",17,Pulp,true);
        Rect books=new(m-399,86,798,44);
        Text(books.x,books.y,798,42,"Level "+c.Level+"     /     Rent $490 every third call       •       H    Visit office       •       U    Company books",17,Chalk,true);
        if(Press(books,"paper")){ledger=true;pageRead=c.clues-1;return;}
        for(int i=0;i<2;i++){
            float x=m+(i==0?-474:14);
            var a=c.Choice(i);
            Rect area=new(x,146,460,375);
            float hot=IsServer?Focused(area):0;
            float y=area.y-hot*7;
            Stationery(x,y,460,375,hot);
            Type(x+35,y+25,267,32,"BURIAL ORDER     № "+(2*c.serial+i-1).ToString("000"),15,Sepia);
            Text(x+302,y+18,123,48,"$"+a.price,31,Wax,true,true);
            RectFill(x+34,y+66,392,1,Fade(Sepia,.55f));
            Glyph(caseMark[a.kind],x+66,y+111,54,Wax);
            Text(x+112,y+77,320,48,Dispatch.Client[a.kind],29,Print,false,true);
            Type(x+114,y+120,307,25,a.Address+"    ·    "+(a.Study?"Upstairs":"Ground floor")+"    ·    "+Mathf.RoundToInt(a.Miles)+" m",16,Sepia);
            string line=Dispatch.Request[a.kind];
            int split=line.LastIndexOf(' ',Mathf.Min(38,line.Length-1));
            Text(x+34,y+161,395,29,"“"+line.Substring(0,split),18,Print);
            Text(x+34,y+188,395,29,line.Substring(split+1)+"”",18,Print);
            RectFill(x+34,y+232,392,1,Fade(Sepia,.36f));
            Type(x+34,y+242,279,26,cases[a.contract]+"   /   "+natures[a.nature],16,Wax);
            Text(x+34,y+265,289,26,brief[a.contract],15,Sepia);
            Type(x+298,y+243,132,25,pressure[a.risk-1].ToUpperInvariant(),14,Sepia,true);
            for(int k=0;k<4;k++)Glyph("diamond",x+334+k*20,y+278,12,k<a.risk?Wax:Fade(Sepia,.3f));
            if(IsServer){
                var col=Color.Lerp(Print,Wax,hot);
                RectFill(x+30,y+302,400,48,col);
                Outline(x+34,y+306,392,40,Fade(PaperIvory,.41f),1);
                Type(x+46,y+305,37,41,(i+1).ToString(),20,PaperIvory,true);
                RectFill(x+91,y+314,1,24,Fade(PaperIvory,.5f));
                Text(x+99,y+303,267,44,"Accept order",21,Chalk,true,true);
                Glyph("next",x+394+hot*8,y+326,18,PaperIvory);
                if(Press(area,"paper"))RequestCall(i==0?OrderKey.Take:OrderKey.Other);
            }else Text(x+24,y+304,410,44,"Waiting for the host",19,Wax,true,true);
        }
        Type(m-466,567,206,26,"HEARSE EQUIPMENT",15,Brass);
        Text(m-466,592,206,32,"Choose one",21,Chalk,false,true);
        for(int i=0;i<3;i++){
            var r=new Rect(m-247+244*i,558,230,77);
            bool active=i==c.kit;float hot=IsServer?Focused(r):0;
            RectFill(r.x,r.y+66,230,active?2:1,active?Pulp:Rule);
            if(active)Glyph("check",r.x+19,r.y+32,19,Brass);
            Text(r.x+15,r.y+7,209,49,Kits[i],22,active?Pulp:Color.Lerp(Chalk,Brass,hot),true,true);
            if(IsServer && Press(r,"click") && !active)RequestCall(OrderKey.Pack,i+1);
        }
        Type(m-467,649,259,31,"Balance   $"+c.cash+"      •      Income   $"+c.night,16,Chalk);
        Text(m-222,643,680,41,(IsServer?"Q    ":"")+Benefits[c.kit],17,Chalk,true);
    }
    void StubPanel(CallSheet c){
        float x=width*.5f-262;
        RectFill(0,top,width,screenH,Fade(Ink,.56f));
        Stationery(x,48,524,623);
        Type(x+20,77,484,29,"R I V E R H I L L     &     C O .",15,Wax,true);
        Text(x+24,111,476,52,"Burial receipt",38,Print,true,true);
        Type(x+32,169,460,28,Dispatch.Client[c.offer.kind]+"     •     "+c.offer.Address,17,Sepia,true);
        LineBreak(x+45,213,434,Sepia);
        bool close=c.serial%3==0;
        for(int j=0;j<5;j++){
            float y=222+j*42;
            string title=j switch{0=>"Service fee",1=>"Damage and delays",2=>c.heirloom>0?"Letter and bonuses":"Bonuses",3=>"Family paid",_=>close?"Night rent":"Night so far"};
            int amount=j switch{0=>c.offer.price,1=>-Mathf.Min(c.offer.price-35,c.damage),2=>c.rescues*5+c.heirloom*30+(c.damage==0?35:0),3=>c.paid,_=>close?-490:c.night};
            Text(x+47,y,302,40,title,j==3?22:17,j==3?Wax:Print,false,j==3);
            Type(x+358,y,125,40,(amount<0?"−":"")+"$"+Mathf.Abs(amount),18,amount<0?Wax:Print,true);
            RectFill(x+46,y+40,432,1,Fade(Sepia,.25f));
        }
        Text(x+36,447,452,41,"Company balance    $"+c.cash,24,Print,true,true);
        Text(x+25,491,474,30,close?(c.profit>=0?"Rent paid. Profit $"+c.profit:"Short by $"+(-c.profit)+". Carry it into tomorrow."):(c.night>=490?"Rent covered":"$"+(490-c.night)+" left to cover rent."),17,Wax,true);
        Type(x+31,519,462,25,Rating(c)+" / 5   "+Review(c),16,Sepia,true);
        Type(x+35,541,454,21,"Level "+c.Level+"    •    "+c.completed+" served    •    Archive "+c.clues+"/8",15,Wax,true);
        Type(x+22,560,480,19,Mathf.RoundToInt(c.odometer)+" m driven    /    "+c.casts+" nets    /    "+c.verses+" rites    /    "+c.shovels+" scoops",14,Sepia,true);
        if(IsServer){
            var r=new Rect(x+40,585,444,50);
            RectFill(r.x,r.y,r.width,r.height,Color.Lerp(Print,Wax,Focused(r)));
            Text(r.x,r.y,444,50,close?"E     Begin the next night":"E     Answer the phones",22,Chalk,true,true);
            if(Press(r,"paper"))RequestCall(OrderKey.Use);
        }else Text(x+40,585,444,50,"Waiting for the host",21,Wax,true,true);
    }
    void FoldedRoute(CallSheet c){
        var a=c.offer;var s=c.step;
        float x=width*.5f-288;
        RectFill(0,top,width,screenH,Fade(Ink,.47f));
        Stationery(x,83,576,554);
        Type(x+37,109,500,30,cases[a.contract]+"   /   "+Dispatch.Condition[a.rule]+"   /   "+natures[a.nature],15,Sepia,true);
        Text(x+20,147,536,49,Dispatch.Client[a.kind],35,Print,true,true);
        LineBreak(x+43,212,490,Sepia);
        string[] steps={"Drive to "+a.Address,"Tracker   /   Use the "+Dispatch.Object[a.kind].ToLowerInvariant()+" and catch the client","Porter loads the hearse. Driver straps in.","Guard the lid on the ride to church","Priest   /   Light the candles and read the vigil","Dig plot "+(a.plot+1)+", bring the coffin, lower and cover"};
        int index=s==Duty.Out?0:s<=Duty.Catch?1:s<=Duty.Strap?2:s==Duty.Back?3:s<=Duty.Play?4:5;
        for(int j=0;j<6;j++){
            float y=231+42*j;
            if(j==index)RectFill(x+34,y,508,41,Fade(Wax,.108f));
            if(j<index)Glyph("check",x+59,y+20,20,Sepia);
            else Type(x+38,y,45,40,(j+1).ToString("00"),16,j==index?Wax:Sepia,true);
            Text(x+90,y,435,40,steps[j],18,j==index?Wax:j<index?Fade(Print,.62f):Print);
        }
        LineBreak(x+42,503,492,Sepia);
        Type(x+32,519,512,29,"Fee $"+a.price+"      •      Damage $"+c.damage+"      •      "+Kits[c.kit],16,Sepia,true);
        Text(x+32,561,512,31,"T   Camera      V   Mark      Y   Emotes      I   Tools      Esc   Guide",16,Print,true);
    }
}

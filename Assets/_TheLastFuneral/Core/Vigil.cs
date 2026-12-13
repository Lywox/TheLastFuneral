using UnityEngine;
public partial class Funeral {
    // A pair of votives on the east aisle. The west bay is reserved for the bier.
    static readonly Vector3[] votives={new(1.88f,0,15.41f),new(1.91f,0,18.12f)};
    static readonly string[] petitions={
        "Keep a seat for me on the last train.","Let the children play on after dark.",
        "Keep our faces bright in the album.","Let my voice find its way home.",
        "Give us one more quiet hour.","Leave the front door open for me.",
        "Let the last secret stay hidden.","Save a dance for me."
    };
    static readonly string[] prayers={
        "May your journey end in peace.","May the field ring with laughter.",
        "May the light remember every face.","May the rafters carry your song.",
        "May the hands of time be still.","May no door bar your return.",
        "May the veil keep your secret.","May the dancers keep your step."
    };
    static readonly string[] responses={
        "Guide the traveller","Bless the children","Preserve the light","Raise a song",
        "Still the clock","Open the door","Guard the secret","Lead the dance"
    };
    static readonly string[] vigilChapters={"First light","Second light","Remembrance","The reading","Intercession","The response","Recessional","Benediction"};
    float prayerUntil;
    static int FirstWick(CallSheet c)=>c.offer.pattern%2;
    static int Verse(CallSheet c)=>c.beat>=4?(c.offer.kind+1+c.offer.plot%7)%8:c.offer.kind;
    static int Answer(CallSheet c)=>(c.offer.pattern/16+c.offer.plot+c.beat)%3;
    static bool PrayerHold(CallSheet c)=>c.beat is 0 or 1 or 3 or 5 or 7;
    static float VerseTime(CallSheet c)=>c.beat switch{0 or 1=>2.65f,7=>c.incident==4?8.7f:5.3f,_=>7.2f+c.offer.risk*.65f+(c.offer.rule==3?2:0)};
    static Vector3 PrayerAt(CallSheet c)=>c.beat<2?votives[c.beat^FirstWick(c)]:c.beat==6?votives[FirstWick(c)]:serviceDesk;
    static bool AtPrayer(Vector3 p,CallSheet c)=>Within(p,PrayerAt(c),c.beat<2 || c.beat==6?1.51f:1.92f);
    void NextVerse(ref CallSheet c,int seat){
        c.verses++;c.beat++;c.span=c.work=c.penalty=0;prayerUntil=0;
        if(c.beat==8){Change(ref c,Duty.Dig);CallCueRpc("bless",seat);return;}
        CallCueRpc(c.beat<=2?"candle":c.beat==7?"bell":"paper",seat);
    }
    void Pray(ref CallSheet c,Vector3 p,int seat,OrderKey key){
        if(!AtPrayer(p,c) || c.penalty>0 || Role(seat)!=0)return;
        if(c.beat==6 && key==OrderKey.Special){NextVerse(ref c,seat);return;}
        if(c.beat!=2 && c.beat!=4 || key<OrderKey.One || key>OrderKey.Three)return;
        if((int)key-(int)OrderKey.One==Answer(c))NextVerse(ref c,seat);
        else{c.penalty=c.HasKit(6)?.8f:2.1f;ErrorFee(ref c,5);}
    }
    void TickPrayer(ref CallSheet c,float dt){
        if(!PrayerHold(c))return;
        int priest=OwnerOf(0);
        var reader=Seat(priest);
        if(!reader || Time.time>prayerUntil || !AtPrayer(reader.transform.position,c)){
            c.work=Mathf.Max(0,c.work-dt*.43f);
            return;
        }
        if(c.work==0)CallCueRpc(c.beat<2?"click":"bless",priest);
        c.work+=dt;
        if(c.work>=VerseTime(c))NextVerse(ref c,priest);
    }
    void BuildVigil(Transform root){
        Material oak=JobColour(new Color(.24f,.105f,.064f),true),gold=JobColour(Brass,true),ivory=JobColour(PaperIvory,true);
        var lectern=Group("Book of rest",root).transform;
        lectern.position=serviceDesk;
        Piece(lectern,new(0,.07f,0),new(.73f,.14f,.57f),oak);
        Piece(lectern,new(0,.57f,0),new(.28f,1,.23f),oak);
        foreach(float h in new[]{.19f,.92f,1.02f})Piece(lectern,new(0,h,0),new(.38f,.05f,.32f),gold);
        var desk=Group("Open missal",lectern).transform;
        desk.localPosition=new Vector3(0,1.14f,0);
        Piece(desk,Vector3.zero,new(1.06f,.1f,.62f),oak);
        desk.localRotation=Quaternion.Euler(-21,0,0);
        for(int i=0;i<2;i++){
            var page=Piece(desk,new(i==0?-.205f:.205f,.11f,0),new(.402f,.074f,.52f),ivory).transform;
            page.localRotation=Quaternion.Euler(0,0,i==0?-9:9);
            for(int k=0;k<7;k++)Piece(page,new(0,.041f,.16f-k*.048f),new(k%3==0?.21f:.3f,.005f,.01f),oak);
            var stand=Group("Votive",root).transform;stand.position=votives[i];
            Piece(stand,new(0,.49f,0),new(.086f,.49f,.086f),gold,PrimitiveType.Cylinder);
            foreach(float y in new[]{.055f,.95f})Piece(stand,new(0,y,0),new(.36f,.036f,.36f),gold,PrimitiveType.Cylinder);
            Piece(stand,new(0,1.14f,0),new(.124f,.176f,.124f),ivory,PrimitiveType.Cylinder);
            lamps[i]=Piece(stand,new(0,1.39f,0),new(.071f,.16f,.071f),JobColour(new Color(1,.62f,.17f)),PrimitiveType.Sphere);
            Aura(lamps[i],new Color(1,.53f,.18f),3.1f);
        }
        Piece(desk,new(0,.126f,-.08f),new(.025f,.016f,.49f),JobColour(Wax,true));
    }
    void ShowVigil(CallSheet c,float t){
        for(int j=0;j<2;j++){
            bool lit=c.step==Duty.Play && c.beat>(j^FirstWick(c)) || c.AtCemetery;
            lamps[j].SetActive(lit);
            if(lit)lamps[j].transform.localScale=new Vector3(.071f,.16f+.034f*Mathf.Sin(17*t+j),.071f);
        }
    }
    void VigilHud(CallSheet c,int mine,Vector3 p,ref string dest,ref string action,ref string help,ref float ratio,ref string gauge){
        bool here=AtPrayer(p,c),priest=Role(mine)==0;
        int b=c.beat,v=Verse(c);
        dest=b<2 || b==6?(PrayerAt(c).z<17?"Aisle candle":"Altar candle"):"Prayer book";
        action=!here?"Approach the "+dest.ToLowerInvariant():b<2?"Hold E    Light the candle":
            b==6?"Q    Sound the passing bell":b==7?"Hold E    Give the final blessing":
            PrayerHold(c)?"Hold E    Read aloud":"1   /   2   /   3     Choose the matching prayer";
        help=b<2?"The east aisle   /   Leave the coffin in the west bay":b==6?"Return to the first flame":
            b==7?"May this ground be gentle, and this house be still.":prayers[v];
        if(PrayerHold(c)){ratio=c.work/VerseTime(c);gauge=b<2?"FLAME":"VERSE";}
        if(!priest || !here || b!=2 && b!=4)return;
        float x=width*.5f-288;
        Stationery(x,326,576,175);
        Type(x+23,343,530,25,b==2?"THE DEPARTED":"FOR THOSE LEFT BEHIND",14,Wax,true);
        Text(x+18,369,540,40,"“"+petitions[v]+"”",22,Print,true,true);
        LineBreak(x+31,418,514,Sepia);
        for(int j=0;j<3;j++){
            int index=(v+8+j-Answer(c))%8;
            Type(x+15+j*182,431,182,23,(j+1).ToString(),16,Wax,true);
            Text(x+15+j*182,454,182,26,responses[index],16,Print,true);
        }
        help=c.penalty>0?"Read the wish again. Only this response needs correcting.":"Listen to the wish before you answer.";
    }
}

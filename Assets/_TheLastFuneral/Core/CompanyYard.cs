using UnityEngine;

public partial class Funeral {
    void YardHud(){
        if(!Local || picker!=0)return;
        int mine=Slot(Local);
        if(mine<0)return;
        labels.Clear();
        for(int i=0;i<4;i++)if(i!=mine && Seat(i)){
            var p=Seat(i).transform.position;
            if(Clear(Local.transform.position,p))Mark(p+Vector3.up*1.35f,Worker(i),Jade);
        }
        if(pingUntil>Time.time)Mark(ping,"Crew mark",Brass);
        Stamp(darkBottom,0,577,width,156-top,Fade(Ink,.69f));
        Type(33,636,300,29,jobs[Role(mine)].ToUpperInvariant(),17,Pulp);
        Type(33,665,300,29,"T   Camera     V   Mark     Y   Gestures",15,Chalk);
        Belt(width*.5f,mine,true);
        if(noteUntil>Time.time)Text(width*.5f-262,524,524,38,note,17,Chalk,true);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

// Short unreliable packets. No recordings, disk writes or automatic mic startup.
public partial class Funeral {
    const int VoiceRate=12000,Packet=480;
    const float Earshot=17;
    bool voiceAllowed,holding;
    AudioClip mic;
    int cursor;
    readonly float[] samples=new float[Packet];
    readonly byte[] encoded=new byte[Packet];
    readonly AudioSource[] voices=new AudioSource[4];
    readonly Speech[] streams=new Speech[4];
    readonly double[] nextVoice=new double[4];
    readonly float[] heardAt=new float[4];
    readonly NetworkVariable<int> listeners=new();
    class Speech {
        readonly float[] ring=new float[Packet*6];
        int read,write;
        public void Put(byte[] b){
            lock(ring){
                if(write-read>Packet*4)read=write-Packet;
                foreach(var value in b){
                    float v=(value-128)/127f;
                    ring[write++%ring.Length]=v*Mathf.Abs(v);
                }
            }
        }
        public void Pull(float[] dst){
            lock(ring)for(int k=0;k<dst.Length;k++)dst[k]=read<write?ring[read++%ring.Length]:0;
        }
    }
    void SetVoice(bool on){
        voiceAllowed=on;
        if(!on)StopVoice();
        if(IsSpawned)OptInRpc(on);
    }
    void StopMic(){
        if(mic){Microphone.End(null);Destroy(mic);mic=null;}
        holding=false;
    }
    void StopVoice(){
        StopMic();voiceAllowed=false;
        for(int i=0;i<4;i++)if(voices[i]){
            voices[i].Stop();Destroy(voices[i].clip);Destroy(voices[i].gameObject);voices[i]=null;streams[i]=null;
        }
    }
    void VoiceTick(){
        if(!voiceAllowed || !Local || S.phase!=Shift.Active || paused || typing || mapOpen || Intro ||
            !Application.isFocused || Keyboard.current?.pKey.isPressed!=true){
            if(holding)StopMic();return;
        }
        if(!holding){
            holding=true;
            if(Microphone.devices.Length>0)mic=Microphone.Start(null,true,1,VoiceRate);
            if(!mic || mic.channels!=1 || mic.frequency!=VoiceRate){
                Say("No compatible microphone. Check Windows audio settings.");SetVoice(false);return;
            }
            cursor=0;
        }
        int head=Microphone.GetPosition(null);
        if(head<0)return;
        int ready=(head-cursor+mic.samples)%mic.samples;
        if(ready<Packet)return;
        if(ready>Packet*3)cursor=(head-Packet+mic.samples)%mic.samples;
        if(!mic.GetData(samples,cursor))return;
        cursor=(cursor+Packet)%mic.samples;
        for(int n=0;n<Packet;n++){
            float v=Mathf.Clamp(samples[n]*1.5f,-1,1);
            encoded[n]=(byte)(128+Mathf.RoundToInt(127*Mathf.Sign(v)*Mathf.Sqrt(Mathf.Abs(v))));
        }
        TalkRpc(encoded);
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone)]
    void OptInRpc(bool enable,RpcParams rpc=default){
        if(!net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client))return;
        int i=Slot(client.PlayerObject);if(i<0 || i>3)return;
        listeners.Value=enable?listeners.Value|(1<<i):listeners.Value&~(1<<i);
    }
    [Rpc(SendTo.Server,Delivery=RpcDelivery.Unreliable,InvokePermission=RpcInvokePermission.Everyone)]
    void TalkRpc(byte[] b,RpcParams rpc=default){
        if(b==null || b.Length!=Packet || S.phase!=Shift.Active || !net.ConnectedClients.TryGetValue(rpc.Receive.SenderClientId,out var client))return;
        int i=Slot(client.PlayerObject);
        if(i<0 || i>3 || (listeners.Value&(1<<i))==0 || Time.unscaledTimeAsDouble<nextVoice[i])return;
        nextVoice[i]=Time.unscaledTimeAsDouble+.022;
        var p=client.PlayerObject.transform.position;
        for(int n=0;n<4;n++){
            if(i==n || (listeners.Value&(1<<n))==0)continue;
            var other=Seat(n);
            if(other && Vector3.Distance(other.transform.position,p)<Earshot)
                HearRpc(i,b,RpcTarget.Single(other.OwnerClientId,RpcTargetUse.Temp));
        }
    }
    [Rpc(SendTo.SpecifiedInParams,Delivery=RpcDelivery.Unreliable,InvokePermission=RpcInvokePermission.Server)]
    void HearRpc(int i,byte[] b,RpcParams rpc=default){
        if(!voiceAllowed || muted || !Local || S.phase!=Shift.Active || i<0 || i>3 || !Seat(i))return;
        if(!voices[i]){
            var src=voices[i]=new GameObject("Nearby voice").AddComponent<AudioSource>();
            src.transform.SetParent(Seat(i).transform,false);src.spatialBlend=1;src.dopplerLevel=0;
            src.rolloffMode=AudioRolloffMode.Linear;src.minDistance=3;src.maxDistance=Earshot;
            var speech=streams[i]=new Speech();
            src.clip=AudioClip.Create("Speech",VoiceRate,1,VoiceRate,true,speech.Pull);
            src.loop=true;src.Play();
        }
        streams[i].Put(b);heardAt[i]=Time.time+.29f;
    }
    void VoiceLabel(){
        if(!voiceAllowed || !Local)return;
        string message=holding?"ON AIR":"P   /   Hold to talk";
        if(!holding)for(int n=0;n<4;n++)if(heardAt[n]>Time.time){message=Worker(n)+" is speaking";break;}
        float y=OnDuty?(InCoach?310:235):199;
        Cut(width-239,y,210,32,Ink);
        Type(width-237,y,206,32,message,16,holding?Poppy:Jade,true);
    }
}
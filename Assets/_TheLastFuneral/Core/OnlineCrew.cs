using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public partial class Funeral
{
    bool internet=true, online;
    string room="";

    async void MenuConnect(bool host){
        if(!internet){Connect(host);return;}
        if(connecting || leaving)return;
        room=room.Trim().ToUpperInvariant();
        if(!host && !System.Text.RegularExpressions.Regex.IsMatch(room,"^[A-Z0-9]{6}$")){
            Say("Enter the six-character room code.");return;
        }
        connecting=online=true;
        connectAt=Time.realtimeSinceStartup;
        try{
            if(UnityServices.State!=ServicesInitializationState.Initialized){
                var options=new InitializationOptions();
#if PARISH_QA
                options.SetProfile(host?"hostprobe":"guestprobe");
#endif
                await UnityServices.InitializeAsync(options);
            }
            if(!this || leaving)return;
            if(!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            if(!this || leaving)return;
            var transport=net.GetComponent<UnityTransport>();
            if(host){
                var allocation=await RelayService.Instance.CreateAllocationAsync(3);
                if(!this || leaving)return;
                room=await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
                if(!this || leaving)return;
                transport.SetRelayServerData(allocation.ToRelayServerData("dtls"));
            }else{
                var join=await RelayService.Instance.JoinAllocationAsync(room);
                if(!this || leaving)return;
                transport.SetRelayServerData(join.ToRelayServerData("dtls"));
            }
            StartCrew(host);
        }catch(System.Exception ex){
            if(!this || leaving)return;
            Debug.LogWarning("Internet lobby: "+ex.GetType().Name+(ex is RequestFailedException error?" "+error.ErrorCode:""));
            StartCoroutine(Leave(host?"Cannot open room. Check internet or try LAN.":"Check internet, code and available seats."));
        }
    }
#if PARISH_QA
    static bool triedProbe;
    void OnlineProbe(){
        var args=System.Environment.GetCommandLineArgs();
        int i=System.Array.IndexOf(args,"-roomProbe");
        if(i<0 || i+1>=args.Length)return;
        if(triedProbe){Application.Quit(1);return;}
        triedProbe=true;
        room=args[i+1];
        MenuConnect(room=="host");
        StartCoroutine(CheckRoom());
    }
    System.Collections.IEnumerator CheckRoom(){
        while(!Local)yield return null;
        if(IsServer){
            Debug.Log("PROBE CODE "+room);
            while(net.ConnectedClientsIds.Count<2)yield return null;
        }
        Debug.Log("PROBE JOINED "+IsServer);
        yield return new WaitForSecondsRealtime(8);
        Application.Quit();
    }
#endif
}
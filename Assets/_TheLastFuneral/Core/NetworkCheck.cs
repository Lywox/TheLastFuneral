#if PARISH_QA
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public partial class Funeral
{
    partial void SmokeStart() {
        string[] args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"-parishHost")>=0) StartCoroutine(Exercise(true));
        else if(Array.IndexOf(args,"-parishJoin")>=0) StartCoroutine(Exercise(false));
        else if(Array.IndexOf(args,"-parishShots")>=0) StartCoroutine(Photos());
    }
    IEnumerator Photos() {
        yield return new WaitForSeconds(3);
        ScreenCapture.CaptureScreenshot("Reception.png");
        yield return new WaitForSeconds(1);
        Connect(true);
        yield return new WaitUntil(()=>Local);
        yield return new WaitForSeconds(1);
        ScreenCapture.CaptureScreenshot("Lobby.png");
        yield return new WaitForSeconds(1);
        Begin();
        yield return new WaitForSeconds(3);
        ScreenCapture.CaptureScreenshot("Shift.png");
        yield return new WaitForSeconds(1);
        yield return Step(new Vector3(-5,1,-7));
        UseRpc(0);
        yield return new WaitForSeconds(.8f);
        ScreenCapture.CaptureScreenshot("Bless.png");
        yield return new WaitForSeconds(12);
        ScreenCapture.CaptureScreenshot("Escape.png");
        yield return new WaitForSeconds(1);
        Application.Quit();
    }
    IEnumerator Step(Vector3 p) {
        var cc=Local.GetComponent<CharacterController>();
        cc.enabled=false;
        Local.transform.SetPositionAndRotation(p,Quaternion.identity);
        cc.enabled=true;
        yield return new WaitForSeconds(.85f);
    }
    IEnumerator Exercise(bool host) {
        yield return null;
        Connect(host);
        yield return new WaitUntil(()=>IsSpawned && Local && Slot(Local)>=0);
        Debug.Log("QA SPAWN "+Slot(Local));
        if(host) {
            yield return new WaitUntil(()=>net.ConnectedClients.Count==2);
            yield return new WaitForSeconds(1); Begin();
        }
        yield return new WaitUntil(()=>S.phase==Shift.Active);
        yield return new WaitForSeconds(.8f);
        if(!host) {
            var keyboard=Keyboard.current ?? InputSystem.AddDevice<Keyboard>();
            Vector3 start=Local.transform.position;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W));
            yield return new WaitForSeconds(.55f);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return new WaitForSeconds(.35f);
            Debug.Log("QA WALK "+Distance(start,Local.transform.position));
            yield return Step(new Vector3(-5,1,-7)); UseRpc(1);
            yield return new WaitForSeconds(1);
            Debug.Log("QA CLIENT CARRY "+Held(Local.OwnerClientId)); UseRpc(1);
            yield return new WaitForSeconds(.85f);
            Debug.Log("QA CLIENT DROP "+Held(Local.OwnerClientId));
            yield return Step(new Vector3(11,1,-7));
        } else {
            yield return new WaitUntil(()=>boxes[0].HeldBy.Value!=Empty);
            Debug.Log("QA HOST SAW CLIENT PICKUP");
            yield return new WaitUntil(()=>boxes[0].HeldBy.Value==Empty);
            Debug.Log("QA HOST SAW CLIENT DROP");
            yield return new WaitForSeconds(2);
            yield return Step(new Vector3(0,1,10)); UseRpc(0);
            for(int i=0;i<3;i++) {
                yield return Step(Dock(i)+new Vector3(0,.7f,-2));
                UseRpc(0); yield return new WaitForSeconds(.65f);
                UseRpc(0); yield return new WaitForSeconds(.65f);
                UseRpc(1); yield return new WaitForSeconds(.65f);
                yield return Step(Plot(i)+new Vector3(0,1,-2));
                UseRpc(0); yield return new WaitForSeconds(.65f);
                UseRpc(0); yield return new WaitForSeconds(.65f);
                Debug.Log($"QA BURIAL {i} count={S.Count} flags={S.cases} held={Held(0)}");
            }
        }
        yield return new WaitUntil(()=>S.phase==Shift.Won);
        Debug.Log("QA WIN "+S.Count);
        if(host) {yield return new WaitForSeconds(1); Begin();}
        yield return new WaitUntil(()=>S.round==2 && S.remaining>295 && S.Count==0);
        Debug.Log("QA RESTART PASS");
        yield return new WaitForSeconds(host?2:1); Application.Quit();
    }
}
#endif

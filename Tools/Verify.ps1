# Build a local 2–4 process QA player. Unity Editor must be closed for this checkout.
param([ValidateRange(2,4)][int]$Crew=2,[switch]$LobbyOnly,[string]$Editor="C:\Program Files\Unity\Hub\Editor\6000.3.5f2\Editor\Unity.exe")
$ErrorActionPreference="Stop"
$root=(Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$report=Join-Path $root "EvidenceLocal"
New-Item -ItemType Directory -Force $report | Out-Null
$build=Start-Process -WindowStyle Hidden -FilePath $Editor -ArgumentList "-batchmode -nographics -quit -projectPath `"$root`" -logFile `"$report\check.log`" -executeMethod ParishBuild.Check" -Wait -PassThru
if($build.ExitCode -ne 0){throw "Build failed, see $report\check.log"}
$exe=Join-Path $root "Builds\QA\TheLastFuneral.exe"
$players=@()
try {
    $size=@("","","","-three","-four")[$Crew]
    if($LobbyOnly){$size+=" -lobbyOnly"}
    foreach($i in 0..($Crew-1)){
        $mode=if($i -eq 0){"Host"}else{"Join"}
        $players+=Start-Process -WindowStyle Hidden -FilePath $exe -WorkingDirectory $report -ArgumentList "-batchmode -nographics -parish$mode $size -logFile `"$report\$i.log`"" -PassThru
        Start-Sleep -Seconds 3
    }
    foreach($player in $players){
        if(!$player.WaitForExit(210000) -or $player.ExitCode -ne 0){throw "Player did not finish normally"}
    }
    foreach($i in 0..($Crew-1)){
        $mode=if($i -eq 0){"Host"}else{"Join"}
        $log=Get-Content -Raw (Join-Path $report "$i.log")
        if($log -notmatch "QA SWAP PASS" -or $log -notmatch "QA ALL READY START $Crew" -or $log -match "Exception"){throw "$mode lobby failed"}
        if($i -eq 0 -and $log -notmatch "QA READY CANCEL PASS"){throw "Ready cancellation failed"}
        if($LobbyOnly){continue}
        if($log -match 'Exception|\[Error\]' -or $log -notmatch 'QA WIN 3' -or $log -notmatch 'QA RESTART PASS'){throw "$mode simulation failed"}
        if(($log -match "QA SPAWN 1") -and ($log -notmatch 'QA CLIENT CARRY 1' -or $log -notmatch 'QA CLIENT DROP -1' -or $log -notmatch 'QA WALK ')){throw "Client failed to move or carry"}
        if($mode -eq "Host" -and ($log -notmatch 'HOST SAW CLIENT PICKUP' -or $log -notmatch 'HOST SAW CLIENT DROP')){throw "Host did not see both item transitions"}
    }
    if($LobbyOnly){Write-Output "$Crew-player lobby passed"}else{Write-Output "$Crew-player lobby, match and restart passed"}
} finally {
    foreach($player in $players){if(!$player.HasExited){$player.Kill()}}
}

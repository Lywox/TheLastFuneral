# Build a local two-process QA player. Unity Editor must be closed for this checkout.
param([string]$Editor="C:\Program Files\Unity\Hub\Editor\6000.3.5f2\Editor\Unity.exe")
$ErrorActionPreference="Stop"
$root=(Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$report=Join-Path $root "EvidenceLocal"
New-Item -ItemType Directory -Force $report | Out-Null
$build=Start-Process -WindowStyle Hidden -FilePath $Editor -ArgumentList "-batchmode -nographics -quit -projectPath `"$root`" -logFile `"$report\check.log`" -executeMethod ParishBuild.Check" -Wait -PassThru
if($build.ExitCode -ne 0){throw "Build failed, see $report\check.log"}
$exe=Join-Path $root "Builds\QA\TheLastFuneral.exe"
$players=@()
try {
    foreach($mode in "Host","Join"){
        $players+=Start-Process -WindowStyle Hidden -FilePath $exe -WorkingDirectory $report -ArgumentList "-batchmode -nographics -parish$mode -logFile `"$report\$mode.log`"" -PassThru
        Start-Sleep -Seconds 3
    }
    foreach($player in $players){
        if(!$player.WaitForExit(85000) -or $player.ExitCode -ne 0){throw "Player did not finish normally"}
    }
    foreach($mode in "Host","Join"){
        $log=Get-Content -Raw (Join-Path $report "$mode.log")
        if($log -match 'Exception|\[Error\]' -or $log -notmatch 'QA WIN 3' -or $log -notmatch 'QA RESTART PASS'){throw "$mode simulation failed"}
        if($mode -eq "Join" -and ($log -notmatch 'QA CLIENT CARRY 0' -or $log -notmatch 'QA CLIENT DROP -1' -or $log -notmatch 'QA WALK [1-9]')){throw "Client failed to move or carry"}
        if($mode -eq "Host" -and ($log -notmatch 'HOST SAW CLIENT PICKUP' -or $log -notmatch 'HOST SAW CLIENT DROP')){throw "Host did not see both item transitions"}
    }
    Write-Output "Two-player match and restart passed"
} finally {
    foreach($player in $players){if(!$player.HasExited){$player.Kill()}}
}

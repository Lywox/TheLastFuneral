# Build a local 2–4 process QA player. Unity Editor must be closed for this checkout.
param([ValidateRange(2,4)][int]$Crew=2,[switch]$LobbyOnly,[switch]$Tour,[switch]$Encore,[switch]$Relay,[switch]$LongNight,[switch]$Pact,[switch]$PactSolo,[switch]$Heist,[switch]$HeistSolo,[switch]$OddJobs,[switch]$OddSolo,[switch]$WalkJobs,[switch]$ReuseBuild,[string]$Editor="C:\Program Files\Unity\Hub\Editor\6000.3.5f2\Editor\Unity.exe")
$ErrorActionPreference="Stop"
if(($Pact -or $PactSolo) -and ($Crew -ne 2 -or $LobbyOnly -or $Tour -or $Encore -or $Relay -or $LongNight -or ($Pact -and $PactSolo))){
    throw "Use -Pact or -PactSolo alone with the default crew setting"
}
if($WalkJobs -and ($OddJobs -or $OddSolo -or $Heist -or $HeistSolo -or $Pact -or $PactSolo -or $LobbyOnly -or $Tour -or $Encore -or $Relay -or $LongNight)){
    throw "Run -WalkJobs on its own"
}
$jobFlag=""
if($OddJobs -or $OddSolo){
    if($Heist -or $HeistSolo -or ($OddSolo -and $OddJobs)){throw "Select one of -OddJobs or -OddSolo"}
    $jobFlag=" -odd"
    $Heist=$OddJobs
    $HeistSolo=$OddSolo
}
function Assert-OddJobsRun([string] $Data){
    if($Data -notmatch "QA SEVEN CHAPTERS PASS"){throw "Missing complete Odd Jobs shift"}
    if($Data -match "QA HEIST START 0"){
        foreach($mark in @("QA PORTRAITS PASS","QA REHEARSAL PASS 0","QA PUMPKIN PASS 3 goals")){
            if($Data -notmatch $mark){throw "Host missing $mark"}
        }
    }
    if($Data -match "QA HEIST START 1" -and $Data -notmatch "QA REHEARSAL PASS 1"){throw "Missing second performer"}
}
if(($Heist -or $HeistSolo) -and ($Pact -or $PactSolo -or $LobbyOnly -or $Tour -or $Encore -or $Relay -or $LongNight -or ($HeistSolo -and ($Heist -or $Crew -ne 2)))){
    throw "Run -Heist with two to four players or -HeistSolo alone"
}
$root=(Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$report=Join-Path $root "EvidenceLocal"
New-Item -ItemType Directory -Force $report | Out-Null
if(!$ReuseBuild){
$build=Start-Process -WindowStyle Hidden -FilePath $Editor -ArgumentList "-batchmode -nographics -quit -projectPath `"$root`" -logFile `"$report\check.log`" -executeMethod ParishBuild.Check" -Wait -PassThru
if($build.ExitCode -ne 0){throw "Build failed, see $report\check.log"}
}
$exe=Join-Path $root "Builds\QA\TheLastFuneral.exe"
$players=@()
try {
    if($WalkJobs){
        $record=Join-Path $report "walkField.log"
        $players+=Start-Process -WindowStyle Hidden -FilePath $exe -WorkingDirectory $report -ArgumentList "-batchmode -nographics -walkJobs -logFile `"$record`"" -PassThru
        if(!$players[0].WaitForExit(250000) -or $players[0].ExitCode -ne 0){throw "Walking probe did not exit"}
        $text=Get-Content -Raw $record
        if($text -match "Exception:" -or $text -notmatch "FIELD .*stop page"){throw "Incomplete field report"}
        Select-String -Path $record -Pattern "^FIELD " | ForEach-Object {$_.Line}
        return
    }
    if($HeistSolo){
        $record=Join-Path $report "heistSolo.log"
        $players+=Start-Process -WindowStyle Hidden -FilePath $exe -WorkingDirectory $report -ArgumentList "-batchmode -nographics -heistSolo$jobFlag -logFile `"$record`"" -PassThru
        if(!$players[0].WaitForExit(165000) -or $players[0].ExitCode -ne 0){throw "Solo heist did not finish"}
        $text=Get-Content -Raw $record
        foreach($mark in @("QA SHRIEK HIT PASS","QA SHRIEK DODGE PASS","QA SHRIEK INTERRUPT PASS","QA DROP / DECOY / DASH PASS","QA HEIST WIN seal=0","QA HEIST RESTART PASS")){
            if($text -match "Exception" -or $text -notmatch $mark){throw "Inspect heistSolo.log for $mark"}
        }
        if($OddSolo){Assert-OddJobsRun $text;Write-Output "Solo Odd Jobs and restart passed"}else{Write-Output "Solo heist, shriek, escape and restart passed"}
        return
    }
    if($PactSolo){
        $soloLog=Join-Path $report "pactSolo.log"
        $players+=Start-Process -WindowStyle Hidden -FilePath $exe -WorkingDirectory $report -ArgumentList "-batchmode -nographics -pactSolo -logFile `"$soloLog`"" -PassThru
        if(!$players[0].WaitForExit(90000) -or $players[0].ExitCode -ne 0){throw "Solo pact did not finish"}
        $text=Get-Content -Raw $soloLog
        if($text -match "Exception" -or $text -notmatch "QA SOLO LANTERN PASS" -or $text -notmatch "QA FOOTWORK" -or $text -notmatch "QA SOLO RESCUE PASS"){throw "Inspect pactSolo.log"}
        Write-Output "Braking, solo pact, pause and rescue passed"
        return
    }
    if($Tour){
        $tourLog=Join-Path $report "tour.log"
        $players+=Start-Process -WindowStyle Hidden -FilePath $exe -WorkingDirectory $report -ArgumentList "-batchmode -nographics -tour -logFile `"$tourLog`"" -PassThru
        if(!$players[0].WaitForExit(300000) -or $players[0].ExitCode -ne 0){throw "Route tour did not finish"}
        $text=Get-Content -Raw $tourLog
        if($text -notmatch "QA OUTFIT / CHAT / GEAR PASS" -or $text -notmatch "QA TOUR FINISHED" -or $text -notmatch "PARISH ROUTES 19/19" -or ([regex]::Matches($text,"QA TOUR PASS")).Count -ne 9){throw "Inspect tour.log"}
        Write-Output "Outfit, chat, gear and nine stops passed"
        return
    }
    $size=@("","","","-three","-four")[$Crew]
    if($Encore){
        if($Crew -ne 2 -or $LobbyOnly){throw "Use Encore with two players and a full start"}
        $size+=" -encore"
    }
    if($Relay){
        if($Crew -ne 4 -or $Encore -or $LobbyOnly){throw "Use Relay with four players and a full start"}
        $size+=" -relay"
    }
    if($LongNight){
        if($Crew -ne 2 -or $LobbyOnly -or $Encore -or $Relay){throw "LongNight needs two players and a full start"}
        $size+=" -longNight"
    }
    if($Heist){$size+=" -heist$jobFlag"}
    if($Pact){$size+=" -pact"}
    if($LobbyOnly){$size+=" -lobbyOnly"}
    foreach($i in 0..($Crew-1)){
        $mode=if($i -eq 0){"Host"}else{"Join"}
        $players+=Start-Process -WindowStyle Hidden -FilePath $exe -WorkingDirectory $report -ArgumentList "-batchmode -nographics -parish$mode $size -logFile `"$report\$i.log`"" -PassThru
        Start-Sleep -Seconds 3
    }
    foreach($player in $players){
        if(!$player.WaitForExit(300000) -or $player.ExitCode -ne 0){throw "Player did not finish normally"}
    }
    foreach($i in 0..($Crew-1)){
        $mode=if($i -eq 0){"Host"}else{"Join"}
        $log=Get-Content -Raw (Join-Path $report "$i.log")
        if($log -notmatch "QA SWAP PASS" -or $log -notmatch "QA ALL READY START $Crew" -or $log -match "Exception"){throw "$mode lobby failed"}
        if($i -eq 0 -and $log -notmatch "QA READY CANCEL PASS"){throw "Ready cancellation failed"}
        if($i -eq 0 -and $log -notmatch "PARISH ROUTES 19/19"){throw "Unreachable district"}
        if(($Crew -eq 4 -or $Encore) -and $log -notmatch "QA LOBBY EMOTES PASS"){throw "Missing shared lobby emote"}
        if($Heist){
            if($OddJobs){Assert-OddJobsRun $log}
            if($log -notmatch "QA HEIST WIN seal=1" -or $log -notmatch "QA HEIST RESTART PASS"){throw "Heist failed on $mode"}
            if($i -eq 0 -and ($log -notmatch "QA LIGHT PASS / COLLECTOR / RESCUE PASS" -or $log -notmatch "QA SHRIEK HIT PASS" -or $log -notmatch "QA SHRIEK DODGE PASS" -or $log -notmatch "QA SHRIEK INTERRUPT PASS")){throw "Pursuit or defense missing"}
            if($log -match "QA HEIST START 1" -and $log -notmatch "QA GUEST RECOVERED PASS"){throw "Missing guest handoff"}
            continue
        }
        if($Pact){
            if($log -notmatch "QA PACT LIGHT ANSWER SAVE PASS 30" -or $log -notmatch "QA TIMEOUT PASS" -or $log -notmatch "QA RESTART EXPOSURE PASS"){throw "Pact failed on $mode"}
            if($log -match "QA PACT SPAWN 0" -and ($log -notmatch "QA PAIRED LIFT PASS" -or $log -notmatch "QA DISCONNECT RECOVERY PASS")){throw "Missing paired recovery"}
            if($log -match "QA PACT SPAWN 1" -and ($log -notmatch "QA BLOCKED LANTERN PASS" -or $log -notmatch "QA CLIENT LED PASS")){throw "Missing block or lead"}
            continue
        }
        if($LongNight){
            if($log -notmatch "QA NINE WIN 9" -or $log -notmatch "QA NIGHT RESTART PASS" -or $log -notmatch "QA TOWER PASS" -or $log -notmatch "QA FIELD PASS"){throw "Night failed on $mode"}
            if($i -eq 0 -and ($log -notmatch "QA CHAPEL TURN" -or $log -notmatch "QA PICKERS PASS")){throw "Controls or guidance failed"}
            if($i -eq 1 -and $log -notmatch "QA LAUGH RECEIVED"){throw "Gesture missing"}
            continue
        }
        if($Encore){
            if($log -notmatch "QA DANCE DUO PASS"){throw "Missing dance bonus"}
            continue
        }
        if($LobbyOnly){continue}
        if($Relay){
            if($i -eq 0 -and $log -notmatch "QA BLOCKED ARC PASS"){throw "Blocked route test failed"}
            if($log -notmatch "QA FOUR SKILLS PASS" -or $log -notmatch "QA PASS AND SEAL 10 PASS"){throw "Relay check failed"}
            continue
        }
        if($log -notmatch "QA RECEIVED SIGN" -or $log -notmatch "QA SIGN CLEARED"){throw "Ritual call failed"}
        if($log -match 'Exception|\[Error\]' -or $log -notmatch 'QA WIN 3' -or $log -notmatch 'QA RESTART PASS'){throw "$mode simulation failed"}
        if(($log -match "QA SPAWN 1") -and ($log -notmatch 'QA CLIENT CARRY 1' -or $log -notmatch 'QA CLIENT DROP -1' -or $log -notmatch 'QA WALK ')){throw "Client failed to move or carry"}
        if($mode -eq "Host" -and ($log -notmatch 'HOST SAW CLIENT PICKUP' -or $log -notmatch 'HOST SAW CLIENT DROP')){throw "Host did not see both item transitions"}
    }
    if($OddJobs){Write-Output "Seven chapters, crew and restart passed"}elseif($Heist){Write-Output "Heist, rescue, shriek, seal and restart passed"}elseif($Pact){Write-Output "Lantern, duet, rescue, losses and restart passed"}elseif($LongNight){Write-Output "Nine burials, field tasks, towers, final toll and restart passed"}elseif($Relay){Write-Output "Four skills, pass and seal passed"}elseif($Encore){Write-Output "Dance and distraction passed"}elseif($LobbyOnly){Write-Output "$Crew-player lobby passed"}else{Write-Output "$Crew-player lobby, match and restart passed"}
} finally {
    foreach($player in $players){if(!$player.HasExited){$player.Kill()}}
}

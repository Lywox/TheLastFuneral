## Tracker 0.19.0

The Core scripts compiled with PARISH_QA. Unity 6000.3.5f2 built the Windows player with -snareBuild and reported PARISH BUILD Succeeded (157645779 bytes). No live session was run. Solo herding, four-player timing and roadside recovery still need a playtest.

## Final Prayer · 0.17.1

Unity 6000.3.5f2 built the QA and distribution players with `-amenBuild`. All four clients completed the targeted `-calls -four -posts` test on one PC with protocol 18. The test uses assisted positioning and a simulated overloaded hearse near the church.

- The three passengers boarded first. Only the Driver could drive. The Tracker alone recaptured the loose client, the Porter reloaded, and the Driver returned the crew to church. Tool substitution and role takeover attempts failed.
- The Priest completed the twelve chapel stages in 51.4 simulated seconds, including three quiet responses and both wax seals. Only the Porter could handle the coffin and shovel.
- After backfill, the three other roles were denied the final prayer. The first prayer was interrupted and the account stayed unpaid. A complete nine-second reading triggered one receipt. All four peers reached the next order and returned to the lobby, resolving the earlier short-route assertion.
- Headless test only. Visual fit of the seat and seal models, F5 short-crew handover and separate-PC networking were not checked in this run. Prayer is presented with text, character motion and audio effects. No spoken recording is included.

Windows ZIP SHA-256 `2a2317df0a9ca3b5ddb0440c270a85a4122ff66db1469c072c8f70bd80c35c7b`.

## The Seal · 0.17.0

Rebuilt NightCrew in Blender 4.5.17 and the QA and Windows players with `-sealBuild` on Unity 6000.3.5f2. Protocol 17.

One targeted four-player loopback run used `-calls -four -posts`. The test positions the hearse near church, boards the three passengers before the Driver and triggers the escape threshold. It uses assisted positioning for individual interactions.

- Four different seat centres were verified on every client. Passenger steering, tool substitution and takeover attempts were rejected.
- Only the Tracker could lure the escapee and recapture it. Only the Porter could grip and reload it. Driver secured the cargo and drove the crew to church.
- Three non-Priests could not light the first candle. The Priest completed twelve stages including a wrong response and retry, three quiet responses, both seals and final prayer in 51.4 simulated seconds. The Porter alone dug and covered the grave. All four reached payment.
- After the receipt, the harness reported “Repeat payment” and the peers timed out waiting for the next order. That assertion combined unrelated checks and required both a 30 m trip and a letter from a house that the 9 m fixture skips. The log shows one receipt. I separated the checks and corrected the fixture expectations in the QA source, compiled it, and did not repeat the run. The transition to a new order is unverified in this build.
- This focused run was headless. It does not verify visual fit, short-crew handovers or networking across separate PCs.

Windows ZIP SHA-256 `0bc6cd98080b558c82861ff92d46a941b7c65ad719ec46de7e7cb2b313f40d27`.

## The Company · 0.16.0

Unity 6000.3.5f2 built both Windows players with `-companyBuild`. Protocol 16. Blender 4.5.17 regenerated Midnight. The standalone Python audit validated 698,405 triangles, 1,114 obstacles, 275 light positions, 24 addresses, 12 staircases, the arterial roads, the west bay and both candle stands.

- The route test used steering, braking, reverse and collision checks for all 48 legs. The contract matrix checked the target locations and role ranges of 15 variants across 24 addresses. It also checked that locked upgrades and duplicate purchases are rejected. This matrix is a geometry and rules test. It does not simulate 360 complete burials.
- A rendered solo order exercised the office, the early check-in joke, both wedding vows, the upstairs search, a bad cast, the two readings including a wrong answer, all eight vigil stages and the full dig, haul, lower, fill and receipt sequence.
- Four loopback players completed Collector. The host, Driver and Tracker were denied the stretcher and shovel. The Driver, Porter and Tracker were denied the prayer. Only the Priest progressed the vigil. The test also exercised the Driver's optional work and both voluntary carry and early release.
- A separate accelerated run finished six consecutive orders with no reset, including Last Wedding, Heavy Oak, Possessed House, Wrong Body, Collector and Runaway. This run preceded the voluntary carry addition. Eight measured scripted services lasted 34.7–37.6 game seconds including travel at the altar and one wrong choice.
- Scripted input includes assisted positioning at individual workstations. The host and clients ran on one PC. The QA player skips writes to the host's career save. A real save across launches, two hours of human retention, separate network hardware and a full run of every variant have not been verified. The shipping build includes a final visual correction to book page scale and contextual incident labels after the referenced QA frames.

[Dispatch](Screenshots/CompanyDispatch.jpg) · [Books](Screenshots/CompanyBooks.jpg) · [Office](Screenshots/CompanyOffice.jpg) · [Chapel](Screenshots/CompanyService.jpg) · [Response](Screenshots/CompanyPrayer.jpg) · [Receipt](Screenshots/CompanyReceipt.jpg)

SHA-256 for TheLastFuneral-Company-Win64.zip `0facfd52923d9dd1575f2501f07513ee4a84b9c1e4f40c76ec3d5d4a400ab720`.

## North Rest · 0.15.0

Windows 64-bit builds with Unity 6000.3.5f2 and `-burialBuild`. Both ParishBuild.Check and ParishBuild.Build passed. Rebuilt Midnight in Blender 4.5.17. The final render pass also completed the solo call with the closed soil mesh. The Python audit checks the nine work positions, the spoil heaps and the walking routes from the chapel to both cemetery gates.

- The rendered solo run checked all 32 vehicle legs, rejected pickup before excavation, rejected digging and filling with other tools and checked that an interrupted stroke did not count. The player walked the coffin from the chapel into North Rest.
- On four loopback players, direct shovel requests from seats 0, 1 and 3 were rejected. Seat 2 was Porter. The host carried the coffin and the Porter did the digging and filling. All four returned to the lobby.
- Six consecutive accelerated solo orders passed Play → Dig → Grave → Lower → Fill → Receipt and opened the next order. Test input uses keys and assisted positioning for individual interactions. The four clients ran on one computer.
- Screenshots show the earlier terrain render used for the interaction test. The release uses a solid updated spoil heap. [Digging](Screenshots/BurialDigging.jpg) · [Pit](Screenshots/BurialEmptyPlot.jpg) · [Lowered](Screenshots/BurialLowered.jpg) · [Backfill](Screenshots/BurialReturningSoil.jpg)

Windows ZIP SHA-256 `6e8eecea8a1feaf13deb91e82d6e8a030da9413a262c1474ac891db8404abd45`.

## Riverhill County · 0.14.0 · 13 December 2026

Unity 6000.3.5f2 on one Windows PC. `ParishBuild.Check` and `ParishBuild.Build` passed with `-countyBuild`. The playable folder is Builds/County. Builds/CountyQA contains test-only entry points.

| Check | Observed |
|---|---|
| Blender 4.5.17 and `Tools/World/verify.py` | 413,495 triangles, 864 exported blockers, 196 lamp positions. Checked the 16 names and coordinates against the host table, both door approaches, letter and keepsake paths, 8 stair runs, road clearances and Unity sidecars. Moved trees clear of the road and the east wall at Linden. |
| Generator | 30,000 valid offers across 15,000 pairs, 6,703 distinct address, occupation, condition and plot combinations. |
| Vehicle | Scripted throttle, steering, braking, reverse, chapel collision and reversing away. The driving model stopped in the destination bay on all 32 directed routes. |
| Rendered solo | `-callsSolo -callsQuick` drove to Linden, climbed and descended the staircase by key input, rejected a reach through the floor, applied the early net penalty and completed the service and lobby return. [Map](Screenshots/CountyAtlas.jpg) · [Stairs](Screenshots/CountyStair.jpg) · [Driving](Screenshots/CountyBend.jpg) |
| Local network simulation | One host and three clients with `-calls -four` on loopback. A guest drove both legs of the Barrow trip. Two handles, parking, church, burial, payment and all four lobby returns passed. |
| Two nights | `-batchmode -nographics -callsSolo` completed six consecutive orders, delivered from rest on the sixth, checked against repeat payment and returned to the lobby. The required casts in order were 2, 3, 2, 4, 2, 3. |

Automated runs use keyboard fixtures and assisted positioning for on-foot interactions. The solo clock runs faster. Physical LAN latency, human difficulty and performance on other GPUs remain unmeasured. An editor domain reload analyzer warning is separate from the player logs.

Windows ZIP SHA-256 `37bd301279edd8cc63fbe2535f3540be04d15d88f70fadb803e521a997836411`.

## Driving · 0.13.0

Windows tests on one PC with Unity 6000.3.5f2. The previous assisted path is now a navigation aid. `-driveBuild` writes Builds/Drive for ParishBuild.Build and Builds/WheelsQA for ParishBuild.Check.

The first pass hit a cemetery plinth on the Hazel return. Rebuilt the junctions in Blender, moved their markers and verified all 16 directed legs. The drive fixture exercises throttle, braking, reverse with steering, a real chapel collider, backing away from a wall, changing direction and parking. The player tests drove by scripted keys with assisted positioning for the on-foot setup. One solo service and a four-process loopback service each finished the outbound and loaded drives, burial, receipt and return to lobby. The driver was a guest on the four-process check. The scaled map marker was corrected after reviewing the captured frame. No human steering evaluation or physical LAN run yet.

Archive SHA-256 `4ce9667e114e20c7b7ccd7220805ec301c8c0c536a3d3b3918d1f5a19e418d74`.

## House Calls · 0.12.0 · 13 December 2026

Tested on one Windows PC using Unity 6000.3.5f2. Automation drove these runs. The test clock is accelerated for solo, so the times do not measure a human shift. The previous checks below are historical.

| Check | Outcome |
|---|---|
| Generator | 15,000 consecutive pairs from seed 123. 30,000 valid offers, 3,450 distinct home/occupation/condition/plot tuples. Pair checks cover different houses, jobs and plots, exclusion of the immediately previous selection, price ordering, route endpoints and difficulty caps. |
| Blender | Blender 4.5.17 regenerated NightCrew and Midnight. NightCrew has 20 mesh groups, including 12 new groups with 11,208 triangles. The world has 221,061 triangles, 402 blockers and 112 lamp positions. Tools/World/verify.py passed entrance, lane, keepsake, plot, resource layout and sidecar checks. |
| Solo, visible regression before adding the plot boundary | Alternating A/B offers for six calls. Cash after each call was $218, $528, $237, $531, $709 and $510. Rent charged twice. Seventh phone pair available, then host returned to lobby. Deliberate wrong service keys recovered and no repeat payment was issued. |
| Final two-night regression | On the first accelerated repeat the harness stopped at call six because the handle released after reaching the loading area. Replaced the grip-only assertion with the real distance, visibility and delivery conditions and exercised the released-grip case deliberately. The final run confirmed delivery from rest, six payments, two rent deductions, $497 balance, call 7 and return to lobby. The QA-only correction is excluded from the shipping build. |
| Final solo scene | Stationmaster, family letter, lure, stretcher and two straps, return with lid responses, organ, intentional miss, grave work and $218 receipt. A second call opened. Reviewed menu, lobby, order book, ledger, travel, interior, capture, service, lowering and bill screenshots from the QA player. Removed grass from homes and added a plot boundary after seeing the character inside the coffin. |
| Four processes | Host and three loopback clients. Role swap, emotes, readiness cancellation, all four boarding twice, second worker attaching and releasing the handle, guard response, photographer poses, intentional bad key, ropes, digging and settlement. Each process reported $202 and call 2, then returned to lobby. |
| Skills | Both local skills passed quick_validate.py. |

Use the editor in batch mode with `-callsBuild -executeMethod ParishBuild.Check` to write Builds/HouseQA. The player flags are `-callsSolo` for six calls, `-callsSolo -callsQuick` for one, and `-parishHost -calls -four` plus three `-parishJoin -calls -four` processes. The fixture uses assisted positioning for boarding, keepsakes, casting and station setup. It walks the loaded routes by keyboard, drives through regular input, uses the live RPCs and never writes a completed state. Release builds exclude the fixture and use port 7777. Verified the QA flags were absent in the packaged Assembly-CSharp.dll. Its bytes match the launched player. The Windows archive contains 235 files (71,516,542 bytes), SHA-256 `ae88c3cfa697b350471b1581650a95f55fb94990269639ade3c82f2d1230e7a8`. Test screenshots and logs were reviewed locally. [Captures and source](../README.md)

The editor logged a package analyzer warning (AD0001) and duplicate assembly selection warnings. No compilation failure resulted. The shipping player is a separate build. A physical network, microphones, player disconnects under load, roadside spill recovery, all combinations and unaided human balance remain untested.

# Company yard · 13 December 2026

Unity 6000.3.5f2 Windows QA player passed the [yard fixture](Handoff/08_COMPANY_YARD.md) with a visible host and one guest, followed in the test matrix by four headless peers on one PC. All six seat logs confirmed no jobs, no running clock, ignored quest commands and a return to the lobby. An earlier visible four-process return stalled. The first headless test sampled guest state too late. The rerun separates active-state checks from the host transition. No human, physical LAN or microphone sign-off. [Yard](Screenshots/CompanyYard.jpg) · [Lobby](Screenshots/CompanyLobby.jpg)

# Odd Jobs 0.10.0 · December 13, 2026

Source dc5a79d. Windows x64, Unity 6000.3.5f2. [QA markers](JobsChecks.md) · [Player experience report in Azerbaijani](OYUNCU_TESTI.md) · [Design and acceptance](Handoff/06_ODD_JOBS.md).

| Scenario | Observed result |
|---|---|
| Editor | 36 combinations of starting index and stride exercised all seven steps, duplicate portraits, wrong poses, back-to-back poses from the same seat, cue expiration, solo continuation, bonus accounting, keeper collision, missed goal, bank and reset. Network shift payload 1112 bytes. |
| Windows release | Interacted with Create lobby, selected Bone Hunter, entered Play solo and observed the HUD in a live session. The shell asked for network permissions on first host. With the character stationary the guests reached 100% suspicion after 155 game seconds. The failure screen showed 0 errors and allowed a lobby return with role intact. Window automation did not reliably hold movement keys. |
| Input-only QA probe | The solo probe queues keyboard and mouse input against live movers. It can read positions, nav guidance, cooldowns and objective state. It does not place the character, fix the map, change the timer, pin enemies, place the ball or grant objectives. See the player report for timings. |
| Solo integration | All three plots finished with 100% dig and fill, 90 in job pay. Direct escape and restart passed. |
| Pair integration | Both processes completed a wake and finished with the optional seal, followed by a restart. This was an earlier iteration before the extra photobomb assertion. |
| Four processes | Lobby swaps, gestures, cancellation, unanimous start, a posed photo with $10 tip, relay, tag, rescue, four poses, all three burials, three goals and $120 in job fees and tips. All four saw the sealed win and restarted. Only two workers had to perform. |
| Older Soul Heist | Two players passed the original shriek, three returns, light transfer, rescue, three burials, optional exit and restart checks. |
| Package | The Unity release build succeeded. No QA command switches in the release assembly. ZIP CRC verified for 235 entries. The later walking probe and its launch hook are QA-only. The pre-existing AD0001 domain reload analyzer warning in the Unity build is still present. |

The integration scripts use positioning assists, a fixed set of stops and controlled enemy placement. They cover rule transitions and replication. One initial visible solo run timed out at the third dig with the prompt still available. The probe now checks completion until a bounded deadline and logs released inputs. No release was seen on the successful solo and four-player reruns. The initial failure has no confirmed root cause. Network runs used separate local processes on one PC. Physical LAN latency, group enjoyment, accessibility and long play sessions remain open.

## Reproduce on Windows

Close the editor for this checkout before running the first command. The first command creates a QA player. Omit -ReuseBuild after changing the code. The headless walk reports observed progress up to a 145-second cap. Random village layouts can lead to different results. It does not assert a win.

```powershell
./Tools/Verify.ps1 -OddSolo
./Tools/Verify.ps1 -OddJobs -Crew 2 -ReuseBuild
./Tools/Verify.ps1 -OddJobs -Crew 4 -ReuseBuild
./Tools/Verify.ps1 -Heist -Crew 2 -ReuseBuild
./Tools/Verify.ps1 -WalkJobs -ReuseBuild
```

This run used the player flags directly with ParishBuild.Check -oddBuild for a separate output directory and a visible host for screenshots. Shipping uses ParishBuild.Build -oddBuild. Protocol 10 for all clients.

[Menu](Screenshots/JobsMenu.jpg) · [Lobby](Screenshots/JobsParty.jpg) · [Jobs](Screenshots/JobList.jpg) · [Map](Screenshots/JobPins.jpg) · [Portrait](Screenshots/Photobomb.jpg) · [Camera](Screenshots/Camera.jpg) · [Print](Screenshots/Print.jpg) · [Rehearsal](Screenshots/Rehearsal.jpg) · [Dance](Screenshots/DanceCrew.jpg) · [Cup](Screenshots/Cup.jpg) · [Shot](Screenshots/Goal.jpg) · [Result](Screenshots/JobsReport.jpg)

Archive SHA-256 `24c8cf0382168131ced44e558bd9bdd7f1495ff189350f95969242cce20b4976`.

# Soul Heist 0.9.0 · 13 December 2026

Player tests ran on 149fa5e. Shipping revision 8886e80 renames the private ticket font field to clear a compiler warning. Unity 6000.3.5f2 on Windows x64. [Log excerpts](HeistChecks.md) · [Player guide](OYNA.md) · [Design and human playtest](Handoff/05_SOUL_HEIST.md).

| Run | Result |
|---|---|
| Editor checks | Both endings, unique pickup, stale owner rejection, snare, rescue, cooldown, restart, splash interruption, exposure and older shift rules passed. Shift size was 1088 bytes. |
| Solo | Shriek landed. C avoided a hit. Catching during windup interrupted it. Three lids, light drop and recovery, chase, decoy, dash, three burials, direct escape and restart passed. |
| Two and four players | Ready cancellation, unanimous start, light transfer to a guest, Collector tag, rescue, guest recovery and delivery, three burials, bonus exit and restart on each client passed. Four-player lobby also exercised shared emotes. |
| Training pair | Ordinary keyboard movement through the classic shift, three burials, win and restart. |
| Pact pair | Lantern, reply, rescue, timeout, exposure after reset, paired lift and disconnect recovery passed. |
| Distribution | The QA and shipping builds succeeded. The release Assembly-CSharp.dll lacks the tested QA switches and marker strings. ZIP CRC checked across 235 files. |

The tests used separate processes over loopback on a single PC. The heist script moves actors to interaction ranges, pins some skeletons, fixes the vault pattern and repositions the Collector before pursuit. The host performs most objectives, one guest handles the relay and the others check replication. A visible 1600×900 solo run averaged 59.7 FPS over 44.82 s of scripted actions and a four-player host averaged 59.9 over 46.73 s. Those intervals cannot establish human round length or hardware requirements. The tests have not measured blind play, difficulty, clipping in all character outfits or latency between physical PCs.

During iteration a well blocked a scripted pass. The handoff fixture now uses an open lane after the market pickup. A black ticket mask was replaced and the shovel was turned toward the camera so the blade clears the glove. One overlapping co-op test joined a lobby on the same port during restart. Its results were discarded. The final two- and four-player tests ran separately. Run only one Soul Heist crew at once on UDP 7796. QA solo uses 7797. The regular game uses 7777.

## Reproduce

Close the Unity editor for the checkout. From the root use PowerShell. The first command builds the QA player. Rebuild after changing source.

```powershell
./Tools/Verify.ps1 -HeistSolo
./Tools/Verify.ps1 -Heist -Crew 2 -ReuseBuild
./Tools/Verify.ps1 -Heist -Crew 4 -ReuseBuild
./Tools/Verify.ps1 -Crew 2 -ReuseBuild
./Tools/Verify.ps1 -Pact -ReuseBuild
```

These results used the same player flags with ParishBuild.Check and the optional -heistBuild output folder. Captures came from visible QA hosts. Shipping uses ParishBuild.Build, which excludes the QA entry points.

[Menu](Screenshots/HeistMenu.jpg) · [Solo lobby](Screenshots/HeistCrew.jpg) · [Four workers](Screenshots/HeistParty.jpg) · [HUD](Screenshots/HeistHUD.jpg) · [Tools](Screenshots/HeistTools.jpg) · [Emotes](Screenshots/HeistEmotes.jpg) · [Shriek](Screenshots/Shriek.jpg) · [Grip](Screenshots/Cradle.jpg) · [Thrust](Screenshots/DigDown.jpg) · [Cast](Screenshots/DigUp.jpg) · [Follow view](Screenshots/CrewDig.jpg) · [Pursuit](Screenshots/Pursuit.jpg) · [Handoff](Screenshots/Handoff.jpg) · [Collector](Screenshots/Collector.jpg) · [Heart](Screenshots/Heart.jpg) · [Report](Screenshots/HeistReport.jpg)

Archive SHA-256 `60927e2fa39d802a0bfc9240168f6a6d03db596aae4ebe4c4a2ad210608e7ba6`.

# The Pallbearers’ Pact · 0.8.0 · 12–13 December 2026

Gameplay source **18e43cc** on codex/pallbearers. One Windows PC, Unity 6000.3.5f2, separate player processes over loopback. [Recorded markers](PactChecks.md) · [Analysis](../GAMEPLAY_AUDIT.md) · [Human checklist and rerun commands](Handoff/04_PACT.md).

| Iteration | Experiment | Observation |
|---|---|---|
| Baseline | Fresh 0.7.0 two-player Training | Three burials, then restart. The [results screen](Screenshots/BeforePact.jpg) shows the host doing every catch, ceremony and burial. |
| 1 | Unity editor and rule checks | Rejected invalid offers and self-assists. Exercised single payout, early stage, rescue expiry, missing water, escape, solo light and reset. Final Shift size 872 bytes in memory. Long Night, Relay and base checks passed. |
| 2 | Two Windows processes with the new choice | A host kept carrying. A remote E request was rejected. A loose client obstructed the lantern. The second employee cleared it with Q, lit it, answered a call and rescued B after a drop. Both recorded one payment and one rescue. The first run earned $30. |
| 3 | Movement, independent clocks and ordinary routes | Solo moved 2.615 m in a scripted 0.55 s press with 0.138 m further travel after release. Walked from the dock to the west light with 10 seconds left, paused during the sprint and recovered B for one splash. A separate walking tour reached 9/9 stops and passed gear, outfit, chat and pause. |
| 3 | Four-player Training and two-player Long Night | All four saw sign calls, three burials, victory and restart. The host observed the guest grab and drop a coffin. Long Night reached nine burials, all three towers, the final toll and restart on both processes. The crew also exercised the tool and gesture pickers, remote laugh and chapel route. |
| 4 | Payout detail, paired lift, disconnect and recovery | Both seats recorded $30 for the pact and $50 total with one wish. See [ledger](Screenshots/PactLedger.jpg). Both saw timeout, then exposure on restart. On the third shift the guest led the pair and exited. The host reclaimed the coffin and staged a regular ceremony. The first automated guest reloaded the menu after exit. Fixed that QA-only teardown and reran Tools/Verify.ps1 -Pact and -PactSolo to normal exit. |
| 4 | Four-player relay | Four skills, pass to a teammate, pass to a coffin, seal and $10 on all four players. A wall blocked the pass arc and the open portal allowed it. |
| 4 | Frame sample | The visible host averaged 59.9 FPS at 1600×900 over 20.42 seconds of one scripted pact segment. The other player ran without rendering. This short sample includes screenshots and has no frame-time percentile or hardware comparison. |

Training and the village tour drive movement with injected keyboard input. The pact and Long Night scripts reposition players and set up skeletons to test interactions. The loss fixture sets the clock to one second, then puts a witness target in sight at 99 suspicion on the next round. The four-player relay places one stunned target. These fixtures cannot establish natural completion time or human enjoyment. The full ordinary matches ran before the final ledger, no-water guard and disconnect-test changes. Final checks repeated solo and two-player pact scenarios. No physical LAN, simulated high latency, multi-hour profile or human group test was performed.

The Windows build and ZIP integrity checks passed. The QA-only command strings are present in the test assembly and absent from the release assembly. Unity logged compiler analyzer warning AD0001 while inspecting the existing HudUI event unsubscription and additional static state and package warnings. The analyzer trace is confined to compilation. The checked gameplay logs had no runtime exception. ZIP SHA-256 `c8b16cee9bb9e9fc207065843c00465d7f7e23f9c21ccf3d7d68415df11e8100`.

# The Long Night · 0.7.0 · 12 December 2026

Source 246e2cd. Unity 6000.3.5f2 on one Windows PC. The final player excludes QA automation. All network tests used loopback.

| Test | Observation |
|---|---|
| Unity rules | Simulated nine burials, three successful echoes, wrong answers and retries, unique sites, abandoned flame return, duplicate pickup rejection, tower misses, six timed hits and one final toll. Three different side jobs gave $45 once. Fresh shift cleared progress. |
| Solo tour | Escape held the clock at 720 seconds and closing the menu restored input. Keyboard travel reached all 9 stops. Both peers in the longer test also computed 19/19 routes. |
| Short job | Training ran to victory and a fresh start for two players. Each saw three calls clear. This used the first 0.7 QA build before the final lamp, seal priority and HUD adjustments. |
| Two-person Long Night | Two processes agreed on nine burials, three towers, the victory and reset. The remote player solved one memory, delivered one flame and tuned one bell. The host did the other six field tasks, the final toll and the burials. See the [report](Screenshots/NightReport.jpg). |
| Controls | Keyboard opened the gear picker, selected the shovel, cancelled Emotes without pausing, then chose Laugh. The second player received the gesture. The first navigation turn went through the chapel approach at x 1.56, z 13.44. |

The Long Night fixture moves actors between interaction zones, places a stunned runaway within reach and uses the keyboard to catch, carry, complete rituals and bury. Its time is unsuitable for estimating a human session. An earlier automated run stopped at the third echo while testing directly at the centre of the lantern. The later run used a 1.55 m stand-off and a different randomized order. The exact cause of that earlier missed sequence remains unconfirmed. A hardware mouse click and wheel sweep, separate LAN machines, a live disconnect, natural play duration and further tuning need playtests. The expected 10–18 minutes is a design goal. The deadline is 24 minutes.

Run `Tools/Verify.ps1 -LongNight -Crew 2` for the two-process fixture, then `Tools/Verify.ps1 -ReuseBuild -Tour` for walking. Prior tests are historical.

# Lantern Relay · 0.6.0 · 12 December 2026

Source 3389797. On a single Windows machine two, three and four processes completed Training, sign calls and a rematch. Three sign calls reached and cleared on every seat in each run. Four processes also confirmed one use per role skill, an assisted throw, sealing and $10 credit. A cast through a chapel wall failed while a cast through the doorway succeeded. Nine tour stops and the two-player dance passed. The 1080p sample at spawn reached the 60 fps cap across seven seconds. This was a development checkpoint included in 0.7.

# Midnight Parlour · 0.5.0 · 12 December 2026

Source b4c018f. Tested on Windows with Blender 4.5.17 and Unity 6000.3.5f2. These are scripted player tests on one computer. All clients connected to a local host over loopback.

| Check | Observed |
|---|---|
| Model source | Reopened Cast.blend. Four visible armatures each have 15 joints and correct wrist and head parenting. 32 animation actions. [Render](../Tools/Gameplay/Lamplighters.png) |
| Export | 18 skins and 32 clips verified. All amber pane vertices bind rigidly to Head. The four playable meshes use 17,180, 16,638, 14,664 and 13,140 triangles respectively. |
| Presentation | Inspected the [title](Screenshots/Menu.jpg), [solo lobby](Screenshots/Lamplighters.png), [four seats](Screenshots/CrewLobby.png), wardrobe, saved LAN contact, [gestures](Screenshots/Antics.jpg) and [report](Screenshots/Victory.jpg). 90 WAV files including 10 loops passed verification. |
| Shift | Rule tests and 19 paths passed. Training crews of 2, 3 and 4 completed three burials, returned to the lobby and started round two. All clients observed the win and reset. The host played the route and second player tested carrying and dropping. QA clients used the role exchange and ready gate. |
| Gestures | Four clients observed lobby antics. The two-client Encore run credited both dancers with distraction. The test now permits different arrival times within one dance. Play dead, dance, first-person recovery and follow view passed in the visible player. |
| Expedition | Outfit, spare equipment, chat, map and 9 walking stops passed. Seven-second stationary sample at 1920 × 1080 Medium averaged 60.0 fps with a 60 fps cap. |
| Distribution | Windows player built, opened and responded. QA flags for tour, dance test, screenshots and film were absent in the shipping assembly. ZIP integrity passed on 235 files. The [39-second video](Riverhill.mp4) uses a 1280 × 720 host capture, H.264 and AAC. |

Reproduce the multiplayer and tour tests with the PowerShell commands below and add `./Tools/Verify.ps1 -Crew 2 -Encore -ReuseBuild` after building the QA player. The Unity editor emitted pre-existing package and sample warnings. Full matches across separate machines, all mode permutations, extreme FOVs and long sessions remain untested. Long hems can intersect legs during exaggerated movement. The older report below is historical. Screenshots with shared filenames now show the 0.5 player.

# Windows playtest · 0.4.0 · 12 December 2026

Game commit 3fb42b5. Built with Unity 6000.3.5f2, using the Windows 64-bit player. Tests used separate processes on the same computer. QA starts a real Unity Transport host and joins clients over loopback. No accounts, IP addresses from the host network or local logs are included in the evidence.

| Check | Result | Evidence |
|---|---|---|
| World export | Pass | 194,889 triangles, 340 generated obstacles, 88 lamps, 9 plot and 9 shipment clearances |
| Characters | Pass | 18 skins, pivots, joints, bind data, GUIDs, 32 clips with 16 samples and 16 tracks each |
| Audio | Pass | 81 unique PCM WAV assets, 9 synchronized loops, level and seam checks |
| Rules | Pass | All 24 sign permutations, cooldown, invalid actions, bad rites, 3 burials, escape, timeout, exposure, score reset |
| Runtime route graph | Pass | Paths from the centre to all 19 anchors on the host |
| Expedition walk | Pass | The first keyboard harness cut across a bend at the store. After following the path in shorter steps the character walked to all nine stops, including the bottom of the crypt at Y = −2.17 m for the controller centre. Also checked the 720 second preset, skip, local chat echo, outfit selection, gear change, leaving and recovering a spare. |
| Two processes | Pass | Host and client confirmed three burials, victory and restart. Repeated after the final presentation and recovery edits. |
| Three processes | Pass | All three confirmed three burials, victory and restart. |
| Four processes | Pass | All four confirmed three burials, victory and restart. Captured [lobby](Screenshots/CrewLobby.png), [ritual](Screenshots/Book.jpg), [results](Screenshots/Victory.jpg) and [film](Riverhill.mp4). |
| Visible performance sample | 60.0 FPS | Expedition starting view, 1920 × 1080, Medium, VSync off, 60 FPS limit, RTX 3050 Laptop GPU, 7 seconds after warmup. A repeated short measurement, not a benchmark for the whole map. |
| Shipping configuration | Pass | ParishBuild.Build succeeded. The Windows executable opened with a responsive window. Checked production assembly for absence of the tour hook. ZIP integrity test passed on 235 files. |

All multiplayer tests selected Training and verified a role exchange, the ready barrier, cancelling departure, a second player picking up and dropping a coffin, the host receiving both changes and a second round. The host used keyboard input to complete captures, sealing, transport, rites and burial. The other clients observed the result. Three and four players were tested before the last locomotion display, rescue and test-route adjustments. No exceptions, device pairing, graphics buffer disposal or temporary allocator warnings appeared in the final player logs reviewed. The editor still logs package duplicate assembly and sample warnings.

## Reproduce

Close the editor for this checkout. In PowerShell run these commands from the repository root. The first command creates a separate QA build. The later commands use it again.

```powershell
./Tools/Verify.ps1 -Crew 2
./Tools/Verify.ps1 -Crew 3 -ReuseBuild
./Tools/Verify.ps1 -Crew 4 -ReuseBuild
./Tools/Verify.ps1 -Tour -ReuseBuild
python Tools/World/verify.py
python Tools/Gameplay/verify_cast.py
python Tools/Media/verify.py
```

No physical multi-PC, Internet, full simultaneous pair carry, controller, persistent purchase after relaunch, long soak or end-to-end Nightmare, Chaos or Expedition win was verified. The supplied film uses footage from the four-process Training run. Its music and effects were mixed separately from the project’s own audio.

## Archive

`TheLastFuneral-Overhaul-Win64.zip` contains 68,488,481 bytes. SHA-256 is `f0ff4c44bc5c026f59bcb9d76ec7ec0ff089c4c404104e1cd8fe7ec7e3eea079`.

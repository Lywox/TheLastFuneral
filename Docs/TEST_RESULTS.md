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

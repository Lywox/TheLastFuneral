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

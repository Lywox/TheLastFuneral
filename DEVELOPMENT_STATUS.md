## Final Prayer · 0.17.1

Use protocol 18 and `-amenBuild` for AmenQA or Amen. The last shovel stroke enters Duty.Committal. Only a Priest at the foot of the closed grave can advance the prayer to Receipt. The host may cover a vacancy explicitly with F5. The targeted `-calls -four -posts` fixture includes a deliberate interruption and an unauthorized prayer attempt before settlement.

## The Seal · 0.17.0

Use protocol 17 and `-sealBuild` with ParishBuild.Check or ParishBuild.Build. `-calls -four -posts` uses a focused four-client fixture beginning at an overloaded hearse. See Docs/OYNA.md for F5 vacancy handovers and the twelve-stage vigil. Seat offsets match Tools/Gameplay/nightcrew.py. Keep the wax seals parented to the pall and separate from the stationary lectern.

## Company · 0.16.0

Use `codex/house-calls`, protocol 16, `-companyBuild`, `ParishBuild.Check` and `ParishBuild.Build`. CompanyQA is the QA player. Start with Docs/COMPANY_PROMPT.md, Docs/OYNA.md and Docs/TEST_RESULTS.md. JobFor selects the current role on the server. Vigil.cs owns the eight stages. The central handoff and the parked bier use separate coordinates. Tools/World/estates.py and Dispatch.cs share 24 addresses. Verify any Blender regeneration with Tools/World/verify.py.

## North Rest · 0.15.0

Use `codex/house-calls`, protocol 15 and `-burialBuild` for ParishBuild.Check or ParishBuild.Build. The chapel service leads to Dig, Grave, Lower and Fill in that order. The host verifies the unique Porter, equipped shovel and work position on each load. The chart and carrying trial use Routes.CemeteryWalk. Keep the plot positions in sync with Tools/World/village.py and verify.py. [Controls](Docs/OYNA.md) · [Tests](Docs/TEST_RESULTS.md)

## Riverhill County · 0.14.0 · 13 December 2026

Use `codex/house-calls`, protocol 14 and `-countyBuild` with `ParishBuild.Check` or `ParishBuild.Build`. Keep the sixteen addresses in Dispatch.cs and Tools/World/estates.py in sync. Odd indices have a second floor. Blender generates the treads, landing and floor opening. Churchyard provides the matching walkable slope. The survey in ParishChart.cs uses the offer’s waypoints. Hold M for the full county. The host validates line of sight, aim, the pause and each additional cast. [Controls](Docs/OYNA.md) · [Verification](Docs/TEST_RESULTS.md)

## Driving · 0.13.0 · 13 December 2026

Use `codex/house-calls`, protocol 13. The host now integrates steering, braking, reverse and collisions in 20 ms steps. The route is optional guidance. Stop inside the destination ring. Build with `-driveBuild` and `ParishBuild.Build` or `ParishBuild.Check`. [Controls](Docs/OYNA.md) · [Verification](Docs/TEST_RESULTS.md)

## House Calls · 13 December 2026

Start with the two incoming calls. Host a new shift solo or with friends. Every three burials settles a rental bill. Play continues into a new night.

Branch `codex/house-calls` · [Current brief](Docs/Handoff/09_HOUSE_CALLS.md) · [QA record](Docs/TEST_RESULTS.md)

---

## Previous iterations

## Company yard · 13 December 2026

Current branch `codex/night-crew`. All playable assignments were removed pending a new four-person company concept. [Current handoff](Docs/Handoff/08_COMPANY_YARD.md). The rest of this page documents earlier versions.

# Odd Jobs · 0.10.0 · December 2026

Use **codex/odd-jobs**, Unity 6000.3.5f2, protocol 10 on all players. The 22-minute default alternates the four Soul Heist objectives with three different assignments. Pick Soul Heist from the arrows for the old route. See the [playtest](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.10.0-jobs), [controls](Docs/OYNA.md) and [tests](Docs/TEST_RESULTS.md). Earlier notes follow.

# Soul Heist 0.9.0 · December 2026

Open **codex/soul-heist**, Unity 6000.3.5f2, scene Assets/_TheLastFuneral/Parish.unity. Match protocol 9 on every client. The [Windows build](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.9.0-heist), [controls](Docs/OYNA.md), [design and playtest plan](Docs/Handoff/05_SOUL_HEIST.md) and [evidence](Docs/TEST_RESULTS.md) cover the active milestone. Earlier notes are history.

# The Pallbearers’ Pact 0.8.0 · 13 December 2026

Use **codex/pallbearers** with Unity 6000.3.5f2. The [Windows playtest](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.8.0-pact) requires protocol 8 across the crew. See the [audit](GAMEPLAY_AUDIT.md), [tests](Docs/TEST_RESULTS.md) and [human playtest](Docs/Handoff/04_PACT.md). Earlier entries are historical.

# The Long Night 0.7.0 · 12 December 2026

Use **codex/lantern-relay**. This includes the three chapters, nine burials, tool belt, emote menu, three optional jobs, 0.5 Lamplighters, ritual calls, role skills, cooperative passing, last wishes and the live HUD. See [the implementation prompt](Docs/Handoff/03_LONG_NIGHT.md), [test results](Docs/TEST_RESULTS.md) and [Windows playtest](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.7.0-night). Earlier milestones below are historical.

# Midnight Parlour 0.5.0 · 12 December 2026

Continue on **codex/midnight-parlour**. The game revision is **b4c018f**. It includes the four lantern-headed employees from concept 06, the parlour, wardrobe, new interface, follow camera, multiplayer gestures, ambience and score. Open the [Blender studio](Tools/Gameplay/Cast.blend), [crew preview](Tools/Gameplay/Lamplighters.png), [Windows playtest](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.5.0-parlour), [tests](Docs/TEST_RESULTS.md) or [handover](NEXT_SESSION.md). The notes below cover older milestones.

# Riverhill 0.4.0 · 12 December 2026

Continue on **codex/riverhill-complete-overhaul**. Game commit **3fb42b5** includes the new village, Blender cast, music, modes, settings and multiplayer updates. See [handover](NEXT_SESSION.md), [test results](Docs/TEST_RESULTS.md), [feature status](Docs/FEATURE_STATUS.md) and [open issues](Docs/BUG_TRACKER.md). Use [Windows 0.4.0](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.4.0-riverhill) for testing. The older instructions below are retained as history.

## Historical handover for earlier playtests

Clone https://github.com/Lywox/TheLastFuneral.git and use **codex/latest-playtest** for Riverhill. All five module PRs have merged. The host machine's login, caches, local MCP secret and playtest logs are intentionally excluded. The public repository is readable without a login. Changes require write access to Lywox/TheLastFuneral or a fork.

Open Unity 6000.3.5f2, wait for package restoration, open Assets/_TheLastFuneral/Parish.unity and press Play. The Blender originals are Tools/World/Midnight.blend and Tools/Gameplay/Parade.blend. Unity uses exported binary meshes. See the Tools folders to regenerate art and sound.

## Friends and crew lobby • 2026-12-12

Use codex/latest-playtest, protocol 3. The v0.2.0 release and trailer predate this lobby. Host with Create Lobby, share Copy IP on a LAN, save a friend locally or join directly. Names and roles are synchronized. Four animated portraits show the active loadouts and empty positions. The host waits for all 2–4 participants to confirm. Explicit solo practice remains available.

- PlayerSpawnManager rejects active-shift arrivals. Core/Lobby.cs manages the invitation UI, local address book, role swaps, readiness and the countdown. The game returns to the lobby from results. No cloud accounts, presence service or Internet matchmaking are included.
- Test evidence in Docs/Screenshots/FriendsMenu.png and CrewLobby.png uses fictional names and the loopback address. QA contact storage is isolated from production. An invalid address was rejected and a valid friend was saved and read back. The two-, three- and four-process Windows tests on one PC all passed a role swap, cancellation of the countdown and automatic launch after everyone pressed Ready. Test on separate LAN machines before treating connectivity as verified across devices.

- Both peers also completed a full two-player round, returned to the lobby, readied again and started round two. The production Windows build passed RuleTest and BuildPipeline (134883228 bytes). The v0.3.0 crew lobby archive has SHA256 f37521b477743407213962e7490586d368fce0992227d5bef16b369b80a409cb.

## Riverhill playable update • 2026-12-12

Use PR #7 and Unity 6000.3.5f2. The old v0.1.0-test release uses a different network layout. The production transport now uses protocol 2 to reject mismatched clients. Run the same build on all peers. The Windows archive SHA-256 is b20f2a8ffcd0bf8ce477428222d2d3d93f425269e9a048f7521bca45586d0e50.

- Implemented simultaneous escape, host-directed runners and dancer, aimed capture and manual return, lids, paired transport, the open chapel and four-sign rite with private book, guest zones, digging, result stats, tracking lamp, equipment rack and pings. The full design in GAME_SPEC.md describes targets, including unfinished items.
- Blender 4.5.17 regenerated Midnight and Parade. Asset checks passed for 72,839 environment triangles and ten character/prop meshes. Source and runtime exports are tracked.
- Unity RuleTest passed. Separate Windows processes on one PC completed three burials and reset in 2, 3 and 4 player runs. Nine logs confirmed QA WIN 3 and QA RESTART PASS. Host used synthetic movement and action keys, a second player carried and dropped a coffin, additional peers observed. No teleport between objectives. Tools/Verify.ps1 -Crew 2, 3 or 4 reproduces the automated run. QA ports 7777, 7783 and 7784 respectively. Production uses 7777.
- QA frames from the four-process run are in Docs/Screenshots. Docs/Handbook.html is an offline handbook and Docs/Riverhill.mp4 is a 39-second gameplay cut. Film switch is QA-only. Production has subsequent label spacing, tool framing, lobby text, stability recovery and wind warning changes. Production rule tests and build passed (134868643 bytes) and the player opened. No separate-machine test.
- Next, retest with humans carrying opposite handles, disconnect a reader in mid-rite and check transfers. Profile the visible player’s shutdown warnings about buffers and JobTempAlloc. Verify all tool animations and guest sight lines. The guests use zones, poses are procedural, assisted carrying uses a midpoint, and ritual inputs are proximity keys. Further work includes individual tool and candle interactions, expanded awards, proper cinematic endings and richer sound. Voice remains external.

## Baseline history

- Baseline a0046d204192747d63861658fe548d2df1b24a45 compiled, created the network scene and passed the server rule tests. Module PRs #1 through #4 integrated world, gameplay, rituals and media. PR #5 connected the playable scene and added screenshots.
- [Windows x64 playtest](https://github.com/Lywox/TheLastFuneral/releases/download/v0.1.0-test/TheLastFuneral-Windows-test.zip) uses the integrated code at 561d673. ZIP SHA256 4D93ED395C1E7C0C652CCBA0BC75319B424E6383DD8CD7E71136E1C5F01AB5D5. This QA build includes automated test switches. Launch normally for play.
- Windows host and second standalone process on one PC connected on 127.0.0.1. Seats 0 and 1 spawned, synthetic W moved the client 2.96 m. The host observed client pickup and release. The script repositioned players between objectives, activated the bell and completed all three funerals. Both reported victory and round two reset. Reproduce with Tools/Verify.ps1. Editor rule tests also verified timeout, suspicion defeat, escape, capture, cooldown and rejected burial.
- Real Unity screenshots in Docs/Screenshots. The art and mesh checks passed. After cleaning unreferenced test subassets the project checker reported 571 files, zero errors and zero warnings. Latest main includes a follow-up hint change and profile cleanup after the QA build.
- IvanMurzak MCP 2.0.1 installed and verified locally via the CLI. Confirmed project path, 6000.3.5f2, PC_RPAsset, roots Direct LAN, Crew, Reception, The Last Funeral and Client A/B/C. Console returned 0 errors, 11 warnings, 5 info entries. The editor was closed after validation. On a different machine configure a fresh local MCP token. Local .codex/config.toml and UserSettings are never shared.
- Independent local clones used stage-world, stage-gameplay, stage-rituals, stage-media and stage-core alongside TheLastFuneral. These branches hold individual milestones. Use the integration branch for Riverhill until PR #7 merges.

## Next checks

Build a production player with Funeral → Build Windows. Retest the latest main on separate LAN machines with three or four people. The visible QA session reported graphics buffer and temporary allocation warnings during shutdown. Investigate under the profiler. Characters have procedural bob and tilt, with no skeletal animation. Voice, matchmaking and Relay are not configured. The sample cloud scenes remain separate. No image attachments accompanied the brief.

## Latest prop integration • 2026-12-12

The latest remote asset work was on feature/world at 53cf9fc. Branch codex/latest-playtest adds its assembled coffin to all three existing network actors, role equipment for local and remote crew, and an altar with socket-mounted book, candles and water bottle. Actor colliders and network authority continue to own physics. Held visuals disable their preview colliders. ParishBuild assigns serialized prefab references so the Windows player includes the imported assets.

The local Windows player is rebuilt under Builds/Windows. The older v0.1.0-test release is a separate build. Start from this integration branch when continuing the prop work.

Validation for this integration: Unity 6000.3.5f2 compiled the imported assets and runtime code, ParishBuild.RuleTest passed, and ParishBuild.Build reported Succeeded, 134695604 bytes. Windows player launched from Builds/Windows. No separate-machine multiplayer retest was performed in this update.

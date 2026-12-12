# Continue here • 2026-12-12

Clone https://github.com/Lywox/TheLastFuneral.git and use **main**. All five module PRs have merged. The host machine's login, caches, local MCP secret and playtest logs are intentionally excluded. The public repository is readable without a login. Changes require write access to Lywox/TheLastFuneral or a fork.

Open Unity 6000.3.5f2, wait for package restoration, open Assets/_TheLastFuneral/Parish.unity and press Play. The Blender originals are Tools/World/Midnight.blend and Tools/Gameplay/Parade.blend. Unity uses exported binary meshes. See the Tools folders to regenerate art and sound.

## Verified

- Baseline a0046d204192747d63861658fe548d2df1b24a45 compiled, created the network scene and passed the server rule tests. Module PRs #1 through #4 integrated world, gameplay, rituals and media. PR #5 connected the playable scene and added screenshots.
- [Windows x64 playtest](https://github.com/Lywox/TheLastFuneral/releases/download/v0.1.0-test/TheLastFuneral-Windows-test.zip) uses the integrated code at 561d673. ZIP SHA256 4D93ED395C1E7C0C652CCBA0BC75319B424E6383DD8CD7E71136E1C5F01AB5D5. This QA build includes automated test switches. Launch normally for play.
- Windows host and second standalone process on one PC connected on 127.0.0.1. Seats 0 and 1 spawned, synthetic W moved the client 2.96 m. The host observed client pickup and release. The script repositioned players between objectives, activated the bell and completed all three funerals. Both reported victory and round two reset. Reproduce with Tools/Verify.ps1. Editor rule tests also verified timeout, suspicion defeat, escape, capture, cooldown and rejected burial.
- Real Unity screenshots in Docs/Screenshots. The art and mesh checks passed. After cleaning unreferenced test subassets the project checker reported 571 files, zero errors and zero warnings. Latest main includes a follow-up hint change and profile cleanup after the QA build.
- IvanMurzak MCP 2.0.1 installed and verified locally via the CLI. Confirmed project path, 6000.3.5f2, PC_RPAsset, roots Direct LAN, Crew, Reception, The Last Funeral and Client A/B/C. Console returned 0 errors, 11 warnings, 5 info entries. The editor was closed after validation. On a different machine configure a fresh local MCP token. Local .codex/config.toml and UserSettings are never shared.
- Independent local clones used stage-world, stage-gameplay, stage-rituals, stage-media and stage-core alongside TheLastFuneral. These branches hold individual milestones. Always start new work from the latest main.

## Next checks

Build a production player with Funeral → Build Windows. Retest the latest main on separate LAN machines with three or four people. The visible QA session reported graphics buffer and temporary allocation warnings during shutdown. Investigate under the profiler. Characters have procedural bob and tilt, with no skeletal animation. Voice, matchmaking and Relay are not configured. The sample cloud scenes remain separate. No image attachments accompanied the brief.

## Latest prop integration • 2026-12-12

The latest remote asset work was on feature/world at 53cf9fc. Branch codex/latest-playtest adds its assembled coffin to all three existing network actors, role equipment for local and remote crew, and an altar with socket-mounted book, candles and water bottle. Actor colliders and network authority continue to own physics. Held visuals disable their preview colliders. ParishBuild assigns serialized prefab references so the Windows player includes the imported assets.

The local Windows player is rebuilt under Builds/Windows. The older v0.1.0-test release is a separate build. Start from this integration branch when continuing the prop work.

Validation for this integration: Unity 6000.3.5f2 compiled the imported assets and runtime code, ParishBuild.RuleTest passed, and ParishBuild.Build reported Succeeded, 134695604 bytes. Windows player launched from Builds/Windows. No separate-machine multiplayer retest was performed in this update.

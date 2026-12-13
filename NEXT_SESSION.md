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

Clone with `git clone --branch codex/house-calls https://github.com/Lywox/TheLastFuneral.git`. Start in Unity 6000.3.5f2, protocol 12. Keep guided routes and roster compatibility in mind before changing the coach. The next design check is a normal-speed human shift. Do not enable retired modes.

Branch `codex/house-calls` · [Current brief](Docs/Handoff/09_HOUSE_CALLS.md) · [QA record](Docs/TEST_RESULTS.md)

---

## Previous iterations

## Company yard · 13 December 2026

Current branch `codex/night-crew`. All playable assignments were removed pending a new four-person company concept. [Current handoff](Docs/Handoff/08_COMPANY_YARD.md). The rest of this page documents earlier versions.

# Continue The Last Funeral

Start with [the player review](Docs/OYUNCU_TESTI.md), [the playtest plan](Docs/Handoff/06_ODD_JOBS.md) and [the test log](Docs/TEST_RESULTS.md). Open the public branch in a fresh checkout. Unity 6000.3.5f2 is the version used for this release.

```powershell
git clone --branch codex/odd-jobs https://github.com/Lywox/TheLastFuneral.git
Set-Location TheLastFuneral
```

Open Assets/_TheLastFuneral/Parish.unity in Unity after package restore. The world is populated during Play. To produce a fresh shipping player, use Funeral → Build Windows. Use a GitHub account with repository write permission or a fork for new commits. Accounts and machine-specific settings are never part of the repository.

## Prompt for the next working session

Continue from this branch. Read AGENTS.md, README.md, Docs/FEATURE_STATUS.md, Docs/TEST_RESULTS.md and Docs/BUG_TRACKER.md. Preserve Odd Jobs 0.10.0, the 0.9.0 Soul Heist mode, skeleton attacks, first- and third-person grip and shovel poses, pact, duet, rescue, three-chapter shift, tool and gesture menus, side jobs, relay, wishes, sign calls, base loop, role selector and Blender sources. Verify incoming changes before editing. First run a blind solo and 2–4 player shift using ordinary movement on protocol 10. Check three portraits, four group poses and three goals. Record time to first catch, successful dodges, tags, handoffs, missed exits and how often players voluntarily go for the seal. Test paired carries through the crypt and the chapel, disconnects at a staged ritual and rematches on physically separate LAN PCs if available. Check each role’s grip, hat and foot contact at different FOVs. Confirm settings and coat purchases after relaunch. Extend testing to full Expedition, Chaos and Nightmare wins and losses, player collisions and a long memory profile. Improve guest avoidance and accessory-specific skeleton silhouettes, refine rain and performance settings as justified by the measurements. Keep voice and Internet play separate until service ownership and deployment settings are supplied. Publish only validated changes and document remaining issues.

## Authoring

- Tools/World/Midnight.blend and belfry.py with village.py contain architecture and districts.
- Tools/Gameplay/Cast.blend, cast.py, lampkeepers.py, portrait.py and motion.py contain the cast and animation library.
- Assets/_TheLastFuneral/Core contains the authoritative shift, crew, settings, wardrobe, camera, HUD and QA harness.
- Tools/Media contains the music and effects generators and film cut script. Raw capture frames and diagnostic logs stay local.

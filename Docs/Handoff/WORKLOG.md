## Final Prayer · 0.17.1

Use protocol 18 and `-amenBuild` for AmenQA or Amen. The last shovel stroke enters Duty.Committal. Only a Priest at the foot of the closed grave can advance the prayer to Receipt. The host may cover a vacancy explicitly with F5. The targeted `-calls -four -posts` fixture includes a deliberate interruption and an unauthorized prayer attempt before settlement.

## The Seal · 0.17.0

Use protocol 17 and `-sealBuild` with ParishBuild.Check or ParishBuild.Build. `-calls -four -posts` uses a focused four-client fixture beginning at an overloaded hearse. See Docs/OYNA.md for F5 vacancy handovers and the twelve-stage vigil. Seat offsets match Tools/Gameplay/nightcrew.py. Keep the wax seals parented to the pall and separate from the stationary lectern.

## Company · 0.16.0

Use `codex/house-calls`, protocol 16, `-companyBuild`, `ParishBuild.Check` and `ParishBuild.Build`. CompanyQA is the QA player. Start with Docs/COMPANY_PROMPT.md, Docs/OYNA.md and Docs/TEST_RESULTS.md. JobFor selects the current role on the server. Vigil.cs owns the eight stages. The central handoff and the parked bier use separate coordinates. Tools/World/estates.py and Dispatch.cs share 24 addresses. Verify any Blender regeneration with Tools/World/verify.py.

## North Rest · 0.15.0

Use `codex/house-calls`, protocol 15 and `-burialBuild` for ParishBuild.Check or ParishBuild.Build. The chapel service leads to Dig, Grave, Lower and Fill in that order. The host verifies the unique Porter, equipped shovel and work position on each load. The chart and carrying trial use Routes.CemeteryWalk. Keep the plot positions in sync with Tools/World/village.py and verify.py. [Controls](../OYNA.md) · [Tests](../TEST_RESULTS.md)

## Riverhill County · 0.14.0 · 13 December 2026

Use `codex/house-calls`, protocol 14 and `-countyBuild` with `ParishBuild.Check` or `ParishBuild.Build`. Keep the sixteen addresses in Dispatch.cs and Tools/World/estates.py in sync. Odd indices have a second floor. Blender generates the treads, landing and floor opening. Churchyard provides the matching walkable slope. The survey in ParishChart.cs uses the offer’s waypoints. Hold M for the full county. The host validates line of sight, aim, the pause and each additional cast. [Controls](../OYNA.md) · [Verification](../TEST_RESULTS.md)

## Driving · 0.13.0 · 13 December 2026

Use `codex/house-calls`, protocol 13. The host now integrates steering, braking, reverse and collisions in 20 ms steps. The route is optional guidance. Stop inside the destination ring. Build with `-driveBuild` and `ParishBuild.Build` or `ParishBuild.Check`. [Controls](../OYNA.md) · [Verification](../TEST_RESULTS.md)

## House Calls · 13 December 2026

Opened eight homes. Added a server-owned call sheet, equipment and fees, assisted driving, a moving client, two grips, moving straps, a recovery path, four service variations, three burial tasks and continuous dispatch. Reworked the menu, lobby, paperwork and HUD.

Branch `codex/house-calls` · [Current brief](09_HOUSE_CALLS.md) · [QA record](../TEST_RESULTS.md)

---

## Previous iterations

## Company yard · 13 December 2026

Current branch `codex/night-crew`. All playable assignments were removed pending a new four-person company concept. [Current handoff](08_COMPANY_YARD.md). The rest of this page documents earlier versions.

# 13 December 2026 · Odd Jobs 0.10.0 · dc5a79d

- WO-J1 added chapter gates, repeat protection, reset, fees and tips. Editor scenarios passed across 36 layouts.
- WO-J2 added framed portraits, animated poses and a print. A guest received credit for posing in the four-process run.
- WO-J3 added a four-cue routine with paired and solo responses. Both performers finished. The other two can idle, as recorded in the design review.
- WO-J4 added Pumpkin Cup with short passes, resets, bank shots, a moving keeper and three marked targets. All three goals were recorded in solo and co-op.
- WO-J5 added the job sheet, map, guide, inputs, result breakdown and a QA-only walking probe. See [technical results](../TEST_RESULTS.md), [player review](../OYUNCU_TESTI.md) and [scope](06_ODD_JOBS.md).

# Soul Heist · 0.9.0

Added a default four-part shift with visible courier pursuit, feints, deliveries, timed recovery, co-op rescue and an optional high-risk bonus. Revised the button shapes, tool and gesture pickers, prompts, map and status. Runners can interrupt a close chase with a telegraphed shriek. Catch, lower and shovel poses run against existing character rigs. See the [plan and prompt](05_SOUL_HEIST.md), [player instructions](../OYNA.md) and [verification](../TEST_RESULTS.md).

# The Pallbearers’ Pact · 0.8.0

Audited a03872c and compared three routes in the [design report](../../GAMEPLAY_AUDIT.md). Added the optional lantern shortcut, guard, recoverable stowaway, answers and per-seat credit. Adjusted movement, camera recovery, carry clearance, action feedback and mistaken signs. Follow the [test results](../TEST_RESULTS.md) and [human plan](04_PACT.md). Start on codex/pallbearers with protocol 8.

# 12 December 2026 · The Long Night

- L1–L2. The new default keeps three physical coffins and rotates three client registers through nine plots. A shared timer and ledger survive both transitions. Echoes, lights and timed bells require trips to all nine stops. [Prompt and targets](03_LONG_NIGHT.md).
- L3. The first path probe ended on top of a pew. The probe now targets the platform from behind the portal wall and navigation samples at floor height. Both players baked 19/19 reachable destinations. A screenshot taken at the lantern centre exposed an obscured view. The near-camera model now hides in first person.
- L5–L6. Added one-time crew pay for an organ performance, two shipments and a water-assisted capture. The tool belt now draws after the dark skill background. Y and I let a player choose with the pointer or digits.
- L4. The gameplay revisions are 3389797 and 246e2cd. The [test report](../TEST_RESULTS.md) records the exact coverage and remaining playtest limits.

# 12 December 2026 · Lantern Relay

The implementation prompt and initial audit are in [02_GAMEPLAY.md](02_GAMEPLAY.md). The first HUD capture lost the bearing when scale transformed the arrow pivot. The revised display draws in logical coordinates. The first obstruction check ended at the front edge of the chapel wall. The updated fixture crosses the full wall and compares it with the open doorway. Changes to this fixture use the QA-only compilation symbol.

# 12 December 2026 · Midnight Parlour

- Replaced the worker cast with the selected lantern crew in Tools/Gameplay/lampkeepers.py. The portrait scene and the Unity export use the same rest geometry. Separate hands serve the first-person camera.
- Used measured glass bounds in the shader and attached a small light to each head. Added a hanging hand lantern, two-handed lobby book, individual tool poses and a lower camera target during a fall.
- Tested the production build and the QA player. [Recorded results](../TEST_RESULTS.md) include the boundaries of local testing. Continue from the [handover](../../NEXT_SESSION.md).

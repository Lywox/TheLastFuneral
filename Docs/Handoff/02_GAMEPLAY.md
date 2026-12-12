# Lantern Relay · 0.6.0 · 12 December 2026

## Implementation prompt

Act as gameplay lead for The Last Funeral. Make the walk back from a chase a decision the whole crew can share. Give each Lamplighter one active skill that can rescue a mistake. Make the captured skeleton passable to a colleague or into its own coffin. Add three optional last wishes that change the team's priorities and pay once. Give an isolated player a bearing to the current objective. Make the private ritual book usable without voice by letting its reader call one sign at a time. Keep solo completion, three burials, five modes, 06 art, gloves, wardrobe, ready gate and rematch. Run the multiplayer, map and input checks. Ship the code and validated playtest with evidence.

## Audit of the 0.5.0 Windows player and rules

- In a four-client 79-second Training victory the host performed 3 captures, 3 rites and 3 burials. Only one other player handled a coffin. The other two could spectate.
- Four roles have passive differences. Zero have a dedicated skill button. A carrier can place within 3 m or release. No passing.
- All three names use the same mandatory sequence. The optional shipment has no connection to the three clients.
- The reader sees four private signs. A generic ping carries no sign. A local route label vanishes outside the camera. The HUD offers a full map or a ledger.
- Baseline regression checks in Docs/TEST_RESULTS.md cover 2, 3 and 4 players, 9 stops, 19 paths and 60 fps at the spawn point.

## Work orders and acceptance

| ID | Change | Evidence required |
|---|---|---|
| G1 | Shift.cs and Relay.cs. Give each role a server-checked ability, cooldown and visible effects. | Exercise 4 abilities, reject repeated activation, reset on rematch. |
| G2 | Relay.cs and Procession.cs. Aim and pass a captured client, with a visible flight and no duplicate possession. Limit distance and reject obstructions, occupied targets and invalid states. | Transfer one skeleton across two network seats and deliver to the matching open coffin. Verify ownership, cooldown and payout limits. |
| G3 | Shift.cs, Routes.cs and Company.cs. Assign one wish per client, combine with existing rewards. | Test success and failure of all 3 wishes, a duplicate burial and a new shift. |
| G4 | Desk.cs, Relay.cs and Preferences.cs. Show bearing, range, skill, timer, wish ledger, next sign callout and results. | Inspect HUD and ledger in a visible 1080p run, verify a number from the private book reaches a second player and clears on step change. |
| G5 | NetworkCheck.cs and ParishBuild.cs. Keep test automation out of the Windows release. | Re-run Training to win and restart on 2, 3 and 4 processes. Verify tour, dance, archive and player. |

Preserve gameplay model source, world geometry, existing recordings, third-party packages, all Unity GUIDs and the prior Windows build. Limit gameplay edits to Core and the editor test build. The 0.6 protocol is separate from 0.5.

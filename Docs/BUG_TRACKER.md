## Company yard review

Retested · Visible two-process and headless four-process returns passed using the revised timing. The manual four-person check remains open. See [the QA scenario](Handoff/08_COMPANY_YARD.md).

# 0.8 playtest

An early design used the global one-second tick for a fresh sprint. It could charge the first second immediately. The host now starts an independent timer and the solo check exercises pause. The first payroll probe also treated the total as the pact's price. The new ledger and test distinguish a $30 pact from a simultaneous $20 wish. An intentional disconnect initially reloaded the automated guest via the normal menu path. Only the QA exit now suppresses a reload.

Open checks include real latency, collision during long paired hauls, movement through crowded rooms, unusual aspect ratios, fatigue over repeated shifts and reactions from uncoached players. See the [checklist](Handoff/04_PACT.md).

# Reproduction list

|ID|Reproduction at b698423|Priority|
|---|---|---|
|01|Turn toward a stone wall with a carried coffin. Its final anchor ignored hits.|P1|
|02|Leave the centre with a coffin. It returned to the loading bay before reaching the fence.|P1|
|03|Bell sign during cooldown gave conflicting feedback. Only three sequences.|P2|
|04|Escape or drop a skeleton to the side of the nave. Forced X clamping moved it through masonry.|P1|
|05|Shake the net repeatedly and observe per-action prefab creation and destruction.|P2|
|06|Close the visible baseline. Buffer and temporary allocation diagnostics in player log.|Open|
|07|Move into an obstacle during autonomous navigation. No path around it.|P1|
|08|Host joins with crowd. Remote PlayerInput briefly pairs before ownership callbacks.|P2|

## 0.4.0 disposition

| ID | Change | Follow-up |
|---|---|---|
| 01 | The host tests candidate coffin poses against scenery before accepting them and releases a blocked carrier who walks away. | Stress two players turning beside walls. |
| 02 | Rescue now uses the expanded bounds and allows the crypt floor. | Test carrying through both crypt ramps. |
| 03 | The bell sign explicitly retriggers the ritual effect. Generate all 24 orders. | Rule tests pass. |
| 04 | Escape samples the navigation mesh. Sight follows the floor level. | Check interactions around thin door frames. |
| 05 | Cache four first-person tools under the active glove rig. | Profile remote equipment swaps. |
| 06 | Disabled the GPU resident drawer on the PC pipeline. No old shutdown warnings in visible QA captures. | Monitor over repeated scene loads. Root cause remains unproven. |
| 07 | The host builds navigation paths from district collisions. | 19/19 destinations and 9/9 player visits passed. |
| 08 | Input on the employee prefab starts disabled and is enabled only after ownership is established. | No pairing warnings on the repeated runs. |
| 09 | The automated walk cut diagonally through a corner on the way to the workshop. | Short waypoint tracking corrected it. All stops passed on retest. |

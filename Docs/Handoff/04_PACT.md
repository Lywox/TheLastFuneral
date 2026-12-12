# Human playtest • The Pallbearers’ Pact

Use the [Windows 0.8.0 build](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.8.0-pact) on all PCs. Use a trusted LAN. Alternate the host between sessions. The release has no automated test controls. Note the chapter, crew size, named lane, role, weather and any water use. Do not publish player addresses or chat.

## Observe first

1. Give a new pair one goal, to lay three clients to rest. Let them choose the route. Record time to first catch and burial, who noticed the offer and whether the carrier waited for help. Can the other player describe where they need to go? If they ignore every offer, ask what they thought Q would do.
2. Repeat with four workers and then alone. Change the lead, reader and rescuer between coffins. Keep the register and role mix comparable when comparing routes. Ask each player what they contributed, what felt slow, which mistake made a good story and whether they want another shift.
3. Run an entire Long Night without travel assists. Log offers, completed pact burials, aborted attempts, rescues, mistaken signs and distinct contributors. Time all chapters, tower tuning and recovery after a failed sprint. Compare to an ordinary route. An automatic choice or long idle stretches warrant another tuning pass.

## Try to break it

- [ ] Compare all four locations. Turn the camera to face away from the target. Check the arrow, map, red warning, directional sound and caption with music high and low. Try the swapped interact key, 1280×720 and ultrawide.
- [ ] Take Q on a sealed carry. A distant tap, the lead acting as their own partner, an occupied worker and two simultaneous helpers should never settle the same lantern twice. Staging early must restore the regular four signs.
- [ ] Stun a guard, catch one and repeat with no water. Drop near the lane. Attempt a late rescue or stage while haunted. Check that the slow ends and the six-point penalty happens at most once. Run solo, pause mid-race and spend one splash at the lid.
- [ ] Have a second worker answer V from another district. Race a manual sign against a reply and repeat while a gust rolls back a verse. Check candles and book progress. Finish with manual signs even if a reader leaves.
- [ ] Carry together through the portal and crypt. Turn sharply near door jambs, release one end and reconnect only in the lobby. Leave as lead, helper, reader and flame courier in separate sessions. Verify nobody retains an invisible grip.
- [ ] Test latency and packet loss between real PCs. Capture both views around a late light, rescue or tower strike. Check for freezes or duplicate rewards. Compare both ledgers and awards. Run three rematches, profile CPU/GPU and memory, restart Windows player and inspect saved purchases.
- [ ] Win in Expedition, Nightmare and Chaos. Lose by timeout and exposure in an unassisted round. Record any repeatable stuck state with the preceding actions.

## Tuning and reproduction

Select the scene component **Funeral → Procession** in the Inspector. Start from 9 crew seconds, 4 extra solo, 1 second tighter per chapter, 6 for a rescue, $30 per paid pact, 2.4 m reach, 1.7 m guard radius, 0.64 carry multiplier, 3.2 m/s lure speed and 14 m hearing. Rebuild all clients together after changes. Change one setting per comparison.

Run from the project root with the Unity editor closed. These test-only players use local ports 7782–7795. The first command builds the standard QA folder. Later commands reuse it.

```powershell
./Tools/Verify.ps1 -Pact
./Tools/Verify.ps1 -PactSolo -ReuseBuild
./Tools/Verify.ps1 -Crew 4 -ReuseBuild
./Tools/Verify.ps1 -Crew 4 -Relay -ReuseBuild
./Tools/Verify.ps1 -LongNight -ReuseBuild
./Tools/Verify.ps1 -Tour -ReuseBuild
```

Keep a written record per session. The game does not upload telemetry. See [observed results](../TEST_RESULTS.md).

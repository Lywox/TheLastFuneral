# Gameplay audit • The Last Funeral

Baseline a03872c, Unity 6000.3.5f2, URP, Windows, NGO host authority. The core problem is how easily a player can optimize away their friends. More clients extend the same job without changing how it is solved.

## Evidence and priorities

A fresh two-process Training run completed and restarted. [Captured report](Docs/Screenshots/BeforePact.jpg). In 76 game seconds Rowan completed 3 catches, 3 rites and 3 burials, carried for 39 seconds and used no skills or passes. Mira held one box for 1 second. These are scripted actions, including a deliberate pickup and drop. This demonstrates what the rules allow. It does not measure bored humans. The 0.7 Long Night fixture likewise gives the host all nine rites and uses travel shortcuts. The owner's boredom report is the human evidence.

| Priority | Finding and cause | Change and check |
|---|---|---|
| P0 | Once the reader has the book, everyone else can ignore all 36 sign inputs in a long shift. Nine coffins share a single platform. | Let a distant responder act on a specific call. Add a risk branch that replaces three signs and rewards coordinated routes. Count accepted actions by seat. |
| P0 | A drop costs stability and can undo a delivery. Random countdown modulo 53 shakes a sealed lid even when parked. A gust can erase three correct signs. | Make bad outcomes visible, reversible and tied to player actions. Let a partner save the carrier. Test early exit, disconnect and solo fallback. |
| P1 | Ground interpolation uses one rate for start and stop. Air cap 27 m/s dwarfs a 5.2 m/s walk. Pausing leaves momentum. A held box instantly follows yaw while the grip is animated separately. | Brake promptly and limit carry jumps. Ease only validated poses and camera recovery. Exercise movement, stops, collision and two-handed carry. |
| P1 | Capture, special actions and tools share cooldowns. Dead presses and a generic label conceal the next step. Simultaneous input can act on a different target. | Provide prompts with remaps, isolate new commands, validate sender, target, distance, action generation and phase. |
| P1 | Most clients optimize a random flee direction or converge on the chapel. Outlying lanes only matter later. The witness loop polls the same sightline for each guest. | Let a loose client hear a toll, telegraph the obstruction and respond to water or capture. Bound searches. Use existing clear lanes and a single shared cue. |
| P1 | The wish and pass money chiefly changes coats. Fog, rain and escalating hazards rarely change who does what. | Trade time and a possible payout against a shorter rite and recoverable trouble. Scale response time by chapter. Pay once on burial, expose balances to the host. |
| P2 | Generic cues play globally. A lid warning uses subtle shake and text. Server movement updates can write a full snapshot. | Play distinct spatial knock, laughter and release sounds. Add a visible animated stowaway and local response. Keep the existing sound pool. Track frame samples and snapshot size. |

Reviewed root handoff, design and contracts, build automation, scene assets, packages, prefabs, movement, interaction, lobby, transport, state, roles, clocks, navigation, weather, camera, animations, ritual VFX and sound pool. Retain the six modes, lantern cast, village, accessibility settings, original media and Windows LAN setup. Leave separate-PC latency and human enjoyment as open questions.

## Transferable principles

Observations are based on the publishers' descriptions. The design choices are original proposals for Riverhill.

| Reference | Transfer to the parish |
|---|---|
| [Lethal Company](https://store.steampowered.com/app/1966720/) | Split risk and information. Let a remote worker shorten a ceremony. |
| [R.E.P.O.](https://store.steampowered.com/app/3241660/) | Let the shared object carry the stakes. The same lid can promise an advantage or spring open. |
| [PEAK](https://store.steampowered.com/app/3527290/) | Make a nearby player's intervention matter after a mistake. Preserve a solo route. |
| [Content Warning](https://store.steampowered.com/app/2881650/) | Give the crew a story to retell and recognize the rescuer in the report. |
| [Human Fall Flat](https://store.steampowered.com/app/477160/) | Make the joke legible through physical behavior, such as a client riding the lid. |
| [Phasmophobia](https://store.steampowered.com/app/739630/) | Turn a private clue into a useful team action. |
| [Sea of Thieves](https://store.steampowered.com/app/1172620/) | Let crew members choose jobs as the situation changes. |
| [Overcooked](https://store.steampowered.com/app/448510/) | Overlap work on the critical path. One person takes the coffin while another handles the light. |
| [PICO PARK](https://store.steampowered.com/app/1509960/) | One easily explained rule can make the second player indispensable for a shortcut. |

## Decision before implementation

Ratings are predictions. Complexity is cost, the other columns are potential.

| Direction | Enjoyment | Complexity | Replay | Originality | Project fit |
|---|---|---|---|---|---|
| Pallbearers' pact. Split up at the coffin, race a lantern, reunite to rescue | High | Medium | High | High | High |
| Mourner mystery. Interview witnesses to infer which grave belongs to whom | Medium | High | Medium | High | Medium |
| Rolling hearse. Steer and brake a shared wagon on the slopes | High | High | Medium | Medium | Low, narrow chapel and solo control |

Choose the pact. Let a carrier ask for help, make a choice visible before committing, then let someone else change the outcome. Keep the ordinary route useful under pressure. Keep valid solo play and avoid waiting for an idle partner. Do not charge a player twice for one mistake.

## Validation plan

Policy Riverhill.Pact v1, 0.8 Long Night. Primary measurement is completed shortcut burials per offer, split by solo and crew size. Also count distinct contributors, saves, abandoned offers and time to first burial. Compare regular and shortcut routes on the same register. Fail if a duplicate payment, blocked victory or lost input lock occurs. Revisit if uncoached players never opt in, always take the same route or fail to identify the rescuer. Automated fixtures establish feasibility. Observe people before making a balance or fun claim.

## What changed after testing

1. Exercised the host rules in isolation. An offer is spent when taken, the receipt lives on the coffin and the payout requires burial. Tested an early stage, a duplicate, an empty bottle and a missed rescue. Training keeps its simple route.
2. Ran a host and a guest. The guest could clear a guarded lantern with water, light the lantern, finish a verse remotely and rescue a different coffin. The owner of the carry still had to deliver the client. Screens showed that the aimed sign could disagree with the book.
3. Separated sprint timing from the global tick, exposed the correct sign when aiming at a different one, restored the right candles after a skip or rollback and gave one splash back at burial. Adjusted braking, camera return, air speed, grip lag and action cooldowns. The solo route, short match, nine stops and all nine burials passed their respective fixtures.
4. A combined $50 result exposed an ambiguous reward label. The ledger now separates the $30 pact and $20 wish. Removed repeated stowaway activation, kept an empty-handed solo crew from facing a guard with no water, checked a guest-led pair and reclaimed its coffin after disconnect.

See the [test matrix](Docs/TEST_RESULTS.md) for the extent of automated coverage and the [human checklist](Docs/Handoff/04_PACT.md) for the claims that remain open. No live players have rated this build.

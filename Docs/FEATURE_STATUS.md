# Company yard · active branch

[No active quests](Handoff/08_COMPANY_YARD.md). Earlier chapters below are historical. The new mission design awaits the owner’s choice.

# Odd Jobs · 0.10.0

Seven linked chapters with temporary, in-memory portrait previews, a four-step mimic routine, and a three-goal game using host-controlled ball movement. The photo preview stays on the photographer's PC. Teammates receive the result. The ball is confined to a marked courtyard with a moving goalkeeper. Shift pay includes the three commissions and tips. All previous modes are still in the lobby. See [controls](OYNA.md) and [tests](TEST_RESULTS.md).

# Soul Heist · 0.9.0

The default shift ends with the heart at South bridge. A tag makes a relic recoverable. A bonus seal changes pursuit speed and pays on escape. Skeleton shrieks are disabled in Training. The shovel and cradled carry use the existing rigs with runtime poses. All clients must run protocol 9. See [controls](OYNA.md) and [evidence](TEST_RESULTS.md). Older features below refer to classic modes.

# Riverhill feature status · 0.8.0

| Area | Available in the player | Boundary |
|---|---|---|
| Village | A 100 × 100 m district, 9 possible plots, 9 shipment stops, riverside market, 3 bridges, chapel, cemetery, four signed interiors, paths to the shrine and a sunken crypt | One connected world. Decorative houses, tower and gallery are closed. |
| Cast | Four staff, eight guests, runner and dancer bodies, four first-person arm rigs. Shared skeletal clips and two-handed reach on carried coffins. | The six AI types share two skeleton bodies and one guest disguise. Procedural posing can clip through props. |
| Session | Windows host, 1 for practice or 2–4 for co-op. Local friend directory, role requests, ready gate, countdown cancellation, LAN chat, pings and rematches. | The phone book saves IP addresses locally. No Internet matchmaking, voice, host migration or joining a shift in progress. |
| Pact | Offer and detour, lantern guard, timed rescue, solo splash, remote response, per-seat recognition | Training excludes the offer. All players need protocol 8. |
| Work | Capture, secure, assist, carry, four signs in 24 orders, visible digging and covering, warnings, escape, water, organ, bell, speeches, gear sharing, supply errands | Three burials in quick modes. Nine and a bell finale in Long Night. Role advantages do not block small crews. The numbered shortcuts still work at the platform. |
| AI | Host builds a navigation mesh. Runaways steer around walls, flee or pursue individual objectives. Guest sight checks feed suspicion. | Guests use seated reactions, alarm and a scripted departure. A full crowd simulation is outside this build. |
| Replay | Six mode presets, randomized plot assignments and register, weather, music and ritual events. Cash, wins, reputation, coat colours and awards | Local save per Windows profile. No real money, online identity, shared purchases or campaign. |
| Presentation | Lettered title, moving intro and end scenes, adaptive score, positional sounds, map, captions, controls and quality settings | English interface and Windows desktop controls. Rain slows carrying outdoors and adds visible streaks in the open. |


## The Long Night

The new default runs up to 24 minutes. Registers share a timer, crew record and bonus total. Each field objective takes place at a distinct landmark. The towers are tuning stations at existing landmarks. Use the gold row on M to find the corresponding lantern. Only one person needs to solve each task. A working crew may split up. Press Y for emotes, I for tools and hold Alt for a free pointer. The picker blocks movement while the shift continues. Esc pauses the countdown only in solo.

## Lantern Relay

- Right click or H activates the player's skill. Captured skeletons take priority over skills. The server chooses a legal target from the sender's facing, visibility and the available hands.
- A teammate transfer changes ownership immediately. A short arcing animation shows the exchange. This is an assisted pass, so an eligible friend need not press a catch key. Doors, ceilings and walls can interrupt the proposed lane before launch. The end of the visual arc follows a moving receiver.
- Tab shows each last wish. Only a burial pays a completed wish. Passing and sealing pays once per coffin. V from the active book reader publishes one sign, then a correct step or a reset clears the call.
- The compass uses the first useful navigation corner when a wall blocks the destination. The distance remains straight-line range.

## Presentation pass

Four playable Lamplighters have unique brass frames, warm glass and a shared emote system. A synchronized wave marks a teammate. Two dancers near the runaway dancer grant a timed bonus. Playing dead briefly suppresses pursuit reactions. A follow view and collision checks support third-person play. The front page uses a posed undertaker holding a lantern. The parlour uses an animated 3D set, role previews, inline responses to swap requests and separate wardrobe and invitation windows. Addresses stay inside the invitation sheet. A top-down view of the runtime village is captured when the player opens the map. A procedural print and icon layer draws the UI. The soundtrack uses CC0 recordings arranged into six themes, two endings and two ambient loops.

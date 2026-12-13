# THE LAST FUNERAL

*Four employees. Three coffins. Zero peace.*

A five-minute first-person co-op comedy set in a moonlit churchyard. Host a shift on Windows, bring up to three friends on your LAN and bury three unusually mobile customers. Hosting alone works for practice.

![A shift outside the chapel in the Unity player](Docs/Screenshots/Shift.png)

[Reception](Docs/Screenshots/Reception.png) · [Blessing](Docs/Screenshots/Bless.png) · [Escaped skeleton](Docs/Screenshots/Escape.png) · [Blender characters](Tools/Gameplay/Parade.png)

## Play

[Download the Windows playtest ZIP](https://github.com/Lywox/TheLastFuneral/releases/download/v0.1.0-test/TheLastFuneral-Windows-test.zip). Extract the whole ZIP and open TheLastFuneral.exe. Click **Host a shift** and share the host's LAN IPv4 address. Friends enter it in the address box and click **Join**. Use a trusted local network with UDP 7777 available. Pick a post, then the host starts. The original sample's cloud scenes are retained separately. The Parish uses direct IP without a cloud account or voice chat.

For **Ubuntu x86-64**, see the [Ubuntu guide](Docs/Ubuntu.md) for the Windows playtest via Wine or a native player built with **Funeral → Build Linux x86_64**. Cross-platform play still needs verification.

| Key | Job |
|---|---|
| WASD, mouse, Shift, Space | Move, look, sprint, jump |
| E | Act on the nearest target. Bless then seal a coffin. Dig then bury at its matching letter. Catch a runaway or ring the church bell. |
| F | Pick up or set down a coffin |
| Q | Use holy water to calm guests |
| Esc | Controls, sound and leave. The clock keeps running. |

Anyone can complete every task. The priest buys more time with the bell and water. The undertaker carries faster. The gravedigger works faster at graves. The hunter has a longer reach. A seal absorbs one escape. Catch a loose skeleton before finishing its burial. Suspicion at 100% or the end of the shift means failure.

## Open in Unity

Clone this repository and open the root folder with Unity **6000.3.5f2**. Let Unity Package Manager resolve dependencies. Open `Assets/_TheLastFuneral/Parish.unity` and press Play. The scene populates at runtime. Use **Funeral → Build Windows** to build into `Builds/Windows`. The project uses URP, the Input System, Netcode for GameObjects and Unity Transport.

Read [development status](DEVELOPMENT_STATUS.md), [game spec](GAME_SPEC.md), [module contracts](INTEGRATION_CONTRACT.md), [art direction](ART_DIRECTION.md), [credits](ASSET_CREDITS.md) and [license](LICENSE.md). Only the lead integrates main. Follow [AGENTS.md](AGENTS.md) for work on branches.

# THE LAST FUNERAL

*Four employees. Three coffins. Zero peace.*

A five-minute first-person co-op comedy set in a moonlit churchyard. Host a shift on Windows, bring up to three friends on your LAN and bury three unusually mobile customers. Hosting alone works for practice.

![The four crew members in the live lobby](Docs/Screenshots/CrewLobby.png)

[Friends menu](Docs/Screenshots/FriendsMenu.png) · [Midnight shift](Docs/Screenshots/Midnight.jpg)

[Gameplay trailer](Docs/Riverhill.mp4) · [Offline handbook](Docs/Handbook.html) · [Ritual](Docs/Screenshots/Book.jpg) · [Blender characters](Tools/Gameplay/Parade.png)

## Play

[Download the Windows crew lobby](https://github.com/Lywox/TheLastFuneral/releases/download/v0.3.0-lobby/TheLastFuneral-CrewLobby-Win64.zip) and extract the entire archive. Use the same lobby build on all PCs. The screenshots use sample names and the loopback address for a one-PC test. To play on separate computers, share the host’s LAN address. Earlier versions have a different network protocol. The game uses a trusted local network and UDP 7777.

1. Enter an optional nickname. One person selects **Create Lobby**, then **Copy IP**. If there are multiple adapters, choose the one on your friends' network with **Next**.
2. Send that IPv4 address to your friends. They can paste it into **Join Lobby**, or open **Friends**, add the host's name and IP and select **Join** from the saved list. The list is stored only on this PC. It is a LAN address book, without online accounts or delivery of invitations.
3. All four roles have a live character preview. Choose a dimmed role to take it. To switch places with another player use **Ask to swap** and **Accept swap**. A ready player must cancel readiness to swap. No duplicate roles.
4. Everyone, including the host, clicks **Ready**. Two to four connected players start after three seconds. Cancelling or changing the crew stops the countdown. The solo host can explicitly select **Practise alone**.
5. After a match the host can return everyone to the lobby to choose roles and ready up again.

| Key | Action |
|---|---|
| WASD, mouse, Shift, Space | Move, look, sprint, jump |
| Left click | Aim and cast the net. A caught customer travels with you. |
| E | Place in the matching coffin, seal the lid, stage inside the chapel, ring the bell, refill at the altar or finish a burial |
| Hold E | Dig at a lettered plot until ready |
| F | Carry a coffin, help a carrier, let go or release a captured skeleton |
| 1 / 2 / 3 / 4 | Light the left candles, apply water, light the right candles or ring the ritual bell near the platform |
| Q / R | Stun a runaway with water or distract the guests inside the chapel |
| L | Switch the tracking lamp on to reveal recent tracks. Use E at the tool shed to cycle equipment. |
| V / Tab | Ping ahead or hold to see the assignment ledger |
| Esc | Controls, sound and leave. The clock keeps running. |

Match Aldo, Belle and Cyril to A, B and C. A sealed coffin goes through the open church doors to the carpeted platform. Use E there. The reader calls the four numbers to the crew. Carry the blessed coffin back to its plot, dig and press E again. Complete three burials before time or 100% suspicion.

The priest has first choice of the book and a longer distraction. A teammate inherits the book when needed. The undertaker carries faster, the gravedigger needs fewer shovel strokes and the hunter casts farther. Keep two carriers close together. The bell freezes runners and sets Belle dancing. A guest who sees a runaway can raise suspicion again after 16 seconds.

## Open in Unity

Clone this repository and open the root folder with Unity **6000.3.5f2**. Let Unity Package Manager resolve dependencies. Open `Assets/_TheLastFuneral/Parish.unity` and press Play. The scene populates at runtime. Use **Funeral → Build Windows** to build into `Builds/Windows`. The project uses URP, the Input System, Netcode for GameObjects and Unity Transport.

Read [development status](DEVELOPMENT_STATUS.md), [game spec](GAME_SPEC.md), [module contracts](INTEGRATION_CONTRACT.md), [art direction](ART_DIRECTION.md), [credits](ASSET_CREDITS.md) and [license](LICENSE.md). Only the lead integrates main. Follow [AGENTS.md](AGENTS.md) for work on branches.

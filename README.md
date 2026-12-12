# THE LAST FUNERAL

*Four employees. Three coffins. Zero peace.*

A first-person co-op comedy set in a moonlit village. Host a shift on Windows, bring up to three friends on your LAN and bury three unusually mobile customers. Hosting alone works for practice.

## Midnight Parlour · 0.5.0

The four Lamplighters share the worst night shift in Riverhill. Identify the priest by a chapel window under his hood, the undertaker by a broad brim, the gravedigger by a round hurricane lamp and the hunter by a diamond lattice and rust-red scarf. The crew now meets in a candlelit hall. Browse the wardrobe before departure and listen for the turn of a page, the latch and the final call. [Short audio preview](Tools/Media/Preview.wav) · [Recording credits](Tools/Media/CC0.md) · [Blender room](Tools/World/SeasonRoom.jpg)

![The four Lamplighters](Docs/Screenshots/Lamplighters.png)

[Four players](Docs/Screenshots/CrewLobby.png) · [Main menu](Docs/Screenshots/Menu.jpg) · [Wardrobe](Docs/Screenshots/Coat.jpg) · [Friends menu](Docs/Screenshots/FriendsMenu.png) · [Midnight shift](Docs/Screenshots/Midnight.jpg) · [Village map](Docs/Screenshots/Chart.jpg) · [Expedition](Docs/Screenshots/Expedition.jpg) · [Guide](Docs/Screenshots/Guide.jpg)

[Gameplay trailer](Docs/Riverhill.mp4) · [Offline handbook](Docs/Handbook.html) · [Ritual](Docs/Screenshots/Book.jpg) · [The Lamplighters](Tools/Gameplay/Lamplighters.png) · [Blender source](Tools/Gameplay/Cast.blend) · [All characters](Tools/Gameplay/Cast.png)

## Play

[Download the Windows playtest](https://github.com/Lywox/TheLastFuneral/releases/download/v0.5.0-parlour/TheLastFuneral-Parlour-Win64.zip) and extract the entire archive. Use the same lobby build on all PCs. The screenshots use sample names and the loopback address for a one-PC test. To play on separate computers, share the host’s LAN address. Earlier versions have a different network protocol. The game uses a trusted local network and UDP 7777.

1. Enter an optional nickname. One person selects **Create lobby**, then **Invite friends → Copy address**. If there are multiple adapters, choose the one on your friends' network with **Next**.
2. Send that IPv4 address to your friends. They can paste it into **Join a lobby**, or open **Friends**, add the host's name and IP and select **Join** from the saved list. The list is stored only on this PC. It is a LAN address book, without online accounts or delivery of invitations.
3. All four roles have a live character preview. Select an open role by clicking the character. Select an occupied role to request a swap, then the other player chooses **Accept swap**. A ready player must cancel readiness to swap. No duplicate roles. Use **Wardrobe** before readying up to change colour. Two colours are free, and two more cost earnings from shifts.
4. The host selects a mode with the arrows in the lower left. Changing the mode clears ready votes. Everyone, including the host, clicks **Ready** or presses Enter. Two to four connected players start after three seconds. Cancelling or changing the crew stops the countdown. The solo host can explicitly select **Practise alone**.
5. After a match the host can return everyone to the lobby to choose roles and ready up again.

| Key | Action |
|---|---|
| WASD, mouse, Shift, Space | Move, look, sprint, jump |
| Left click | Aim and cast the net. A caught customer travels with you. |
| E | Place in the matching coffin, seal the lid, stage inside the chapel, ring the bell, refill at the altar or finish a burial |
| Hold E | Dig, lower a blessed coffin and cover the matching plot |
| F | Carry a coffin, help a carrier, let go or release a captured skeleton |
| 1 / 2 / 3 / 4 | Light the left candles, apply water, light the right candles or ring the ritual bell near the platform |
| Q / R | Stun a runaway with water or distract the guests inside the chapel |
| L | Switch the tracking lamp on to reveal recent tracks. Use E at the tool shed to cycle equipment. |
| V / Tab | Ping ahead or hold to see the assignment ledger |
| T | Toggle first-person and follow cameras |
| Z / X / C | Wave, dance or play dead in the lobby and during a shift |
| M / Enter | Toggle the village map or open team chat. Enter sends a message. |
| 1–4 outside the ritual area | Select book, lantern, shovel or net |
| G / B | Leave a spare tool or pick one up nearby |
| Left Ctrl / Space | Ctrl lowers your view and slows you down. Space skips the opening for everyone |
| Esc | Guide, settings, sound and leave. The clock keeps running. |

Match the first letters of tonight’s names to A, B and C. A sealed coffin goes through the open church doors to the carpeted platform. Use E there. The reader calls the four numbers to the crew. Carry the blessed coffin back to its plot, then hold E to finish digging and cover it. Complete three burials before time or 100% suspicion.

The priest has first choice of the book and a longer distraction. A teammate inherits the book when needed. The undertaker carries faster, the gravedigger needs fewer shovel strokes and the hunter casts farther. Keep two carriers close together. The bell freezes runners and sets Belle dancing. A guest who sees a runaway can raise suspicion again after 16 seconds.

## Make a scene

Leave your hands free for antics. A wave marks your position for the crew. Play dead and a runaway choosing an escape route will ignore you briefly. Move to break the pose. Two nearby players can start dancing together within nine metres of runaway B to buy seven seconds of distraction. There is a 12-second cooldown for the team bonus. The dancer stays put while the crew gets the net. A third-person camera swings around for the performance if there is enough space.

## Pick a shift

| Mode | Time | What changes |
|---|---|---|
| Training | 8 min | Central plots, smaller search area, lower suspicion gain |
| Normal | 6 min | Rotating plots, runners and a dancer |
| Nightmare | 5 min | Faster escapes and more frequent witness reports |
| Chaos | 6 min | More frequent disruptions |
| Expedition | 12 min | Search the office and underground crypt first |

The last three modes can assign a thief, impostor or prankster. Heavy clients slow a solo carrier. Keep light on footprints, use the organ to turn heads and look for a supply shipment on the map. Deliveries replenish resources and earn a bonus. The results page records team contributions. Company funds, wins and reputation are local to each PC.

![Blender overview of Riverhill](Tools/World/RiverhillOverview.jpg)

## Open in Unity

Check out `codex/midnight-parlour` for this milestone and open the root folder with Unity **6000.3.5f2**. Let Unity Package Manager resolve dependencies. Open `Assets/_TheLastFuneral/Parish.unity` and press Play. The scene populates at runtime. Use **Funeral → Build Windows** to build into `Builds/Windows`. The project uses URP, the Input System, Netcode for GameObjects and Unity Transport.

See the [test report](Docs/TEST_RESULTS.md) and [handover](NEXT_SESSION.md). Read [development status](DEVELOPMENT_STATUS.md), [game spec](GAME_SPEC.md), [module contracts](INTEGRATION_CONTRACT.md), [art direction](ART_DIRECTION.md), [credits](ASSET_CREDITS.md) and [license](LICENSE.md). Only the lead integrates main. Follow [AGENTS.md](AGENTS.md) for work on branches.

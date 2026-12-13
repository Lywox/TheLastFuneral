# THE LAST FUNERAL

## Internet rooms · [0.19.0 Windows](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.19.0-snare)

**Tracker · protocol 19** — One skeleton roams each ground floor. Take the keepsake with E, face a passage and press Q to set a net on the green line. Circle behind the runner to steer it across the gold mesh. Only the Tracker can secure the knot. Hold left click or E within 2.6 m before the countdown expires. Q moves the trap after cooldown. The same rules apply after a roadside escape.

Use the same build on all four PCs. The host selects **Internet → Create lobby → Invite friends → Copy room code**. Send the code privately. Guests use **Internet → Join a lobby**. Choose distinct roles and press **Ready**. Keep the host connected. Use **LAN** for offline solo or IPv4 play. Online builds require a linked Unity Cloud project with Authentication and Relay.

*The family wants a quiet service. The deceased has other plans.*

## Final Prayer · 0.17.1

[Windows playtest](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.17.1-amen) · [Azərbaycanca təlimat](Docs/OYNA.md) · [Design prompt](Docs/COMPANY_PROMPT.md) · [Verification](Docs/TEST_RESULTS.md)

**Create lobby → Start solo**, or have everyone choose a role and ready up on a trusted LAN with protocol 18, UDP 7777. Voice is opt-in. Hold P to talk. Hold Tab for case notes and M for the map.

The Driver takes the wheel, maintains the coach and locks the lid. The Tracker finds the keepsake and catches the client. The Porter handles every transfer and the grave. The Priest leads the service. Each post has one holder. For short crews and solo, press F5 as host to cover the current vacancy. Occupied roles stay locked. The original assignments return on payment. I shows only the active role’s kit. The server checks the sender before accepting work.

The Porter sets the coffin down in the west bay. The Priest lights two candles, matches two wishes to readings at a lectern, sounds the bell and delivers a blessing. At the coffin the Priest must then answer three knocks in the quiet band with Q, hold E to seal each end with wax, and finish a final prayer. Only then can the Porter dig the grave, fetch the coffin, lower it level and return the soil. Other workers can do optional jobs with R. Once the last load of soil is returned, the Priest stands at the foot of the closed grave and holds E for a nine-second final prayer. Only then is the family charged and the next order available.

The new Blender coach has four fixed seats. Driver and Priest sit in front, Porter and Tracker behind. If cargo escapes, the Tracker must recapture it and the Porter must take the stretcher handle before reloading.

New firms start with a $240 debt and owe $490 after every third burial. Press H at dispatch to visit the office or U to open the books. The host can spend the balance on eight upgrades. Completed services and purchases persist locally. The map has 24 addresses, including 12 upstairs studies. Contracts reuse authored locations and rules. Fifteen variants and ten client behaviours recur across unlimited shifts.

For source, check out `codex/house-calls` and open `Assets/_TheLastFuneral/Parish.unity` in Unity 6000.3.5f2. Blender 4.5 scripts and editable sources live in `Tools/World` and `Tools/Gameplay`. Use `-batchmode -nographics -quit -amenBuild -executeMethod ParishBuild.Build` with the project path for the Windows build. For scripted testing use `ParishBuild.Check`.

[Dispatch](Docs/Screenshots/CompanyDispatch.jpg) · [Office](Docs/Screenshots/CompanyOffice.jpg) · [Company books](Docs/Screenshots/CompanyBooks.jpg) · [Vigil](Docs/Screenshots/CompanyPrayer.jpg) · [Receipt](Docs/Screenshots/CompanyReceipt.jpg)

![Drive through Riverhill](Docs/Screenshots/CountyBend.jpg)

[Orders](Docs/Screenshots/CountyDispatch.jpg) · [Map](Docs/Screenshots/CountyAtlas.jpg) · [Inside Linden House](Docs/Screenshots/CountyInside.jpg) · [Stairs](Docs/Screenshots/CountyStair.jpg) · [Upstairs](Docs/Screenshots/CountyStudy.jpg)

Earlier House Calls frames · [Main menu](Docs/Screenshots/CallHouseMenu.jpg) · [Lobby](Docs/Screenshots/CallHouseLobby.jpg) · [Hearse](Docs/Screenshots/CallOutbound.jpg) · [Inside](Docs/Screenshots/CallLure.jpg) · [Case notes](Docs/Screenshots/CallLedger.jpg) · [Organ](Docs/Screenshots/CallOrgan.jpg) · [Burial](Docs/Screenshots/CallLower.jpg) · [Receipt](Docs/Screenshots/CallReceipt.jpg)

## Historical releases

The instructions, downloads, videos and mission descriptions below apply to previous versions. They are preserved for reference.

## Odd Jobs · 0.10.0

[Download the Windows playtest](https://github.com/Lywox/TheLastFuneral/releases/download/v0.10.0-jobs/TheLastFuneral-Jobs-Win64.zip) · [Gameplay audit](GAMEPLAY_AUDIT.md) · [Verification](Docs/TEST_RESULTS.md)

[Azərbaycan dilində idarəetmə](Docs/OYNA.md) · [Oyunçu sınağının nəticələri](Docs/OYUNCU_TESTI.md) · [Oyun planı və prompt](Docs/Handoff/05_SOUL_HEIST.md)

![Seven jobs on the shift sheet](Docs/Screenshots/JobList.jpg)

**Create lobby → Play solo** or ready up with 2–4 people on a LAN. All players need 0.10.0. Your first assignment starts with the three runaways. The company then sends you on six more jobs before dawn. Hold Tab to see the itinerary. M shows the map. The default clock allows up to 22 minutes.

| Chapter | What your crew does |
|---|---|
| 01 · The roundup | Catch a skeleton and press E at its matching coffin. Beat the shriek by catching it early, using Q or playing dead with C. |
| 02 · Last portraits | Find three ghosts. Face each from 2–9 m and click when the frame turns mint. Ask a friend to pose beside the subject for $10. |
| 03 · The theft | Divide up three lanterns. Dodge the Collector, pass to a free worker and rescue a trapped friend. |
| 04 · Wake rehearsal | Enter the courtyard ring. Copy your own Z, X or C prompt. Two different workers must take part within six clock ticks. Solo needs one. Finish four cues. |
| 05 · The burial | Help a friend carry with F. Hold E over each grave to dig and bury the coffin. |
| 06 · Pumpkin Cup | Face the marked gate and click near the pumpkin. Right click for a short pass. A goal after a handoff pays $10 extra. R returns a stopped pumpkin. Mind the keeper. |
| 07 · The escape | Take the heart to South bridge or steal the seal first for an extra $120 on escape. |

[Portrait](Docs/Screenshots/Print.jpg) · [Rehearsal](Docs/Screenshots/Rehearsal.jpg) · [Pumpkin Cup](Docs/Screenshots/Cup.jpg) · [Work orders](Docs/Handoff/06_ODD_JOBS.md)

## Soul Heist

Create a lobby and select **Play solo** or ready up with your LAN crew. For the shorter four-part route, choose **Soul Heist** with the lobby arrows. The limit is **16 minutes**.

1. **The roundup** — Cast with left click. A runner can wind up a shriek. Break sight, catch it, splash it with Q or play dead with C. A hit slows you for two countdown ticks and raises suspicion. Return A, B and C with E at their own coffins. The lids lock on return.
2. **The theft** — Open M. Split up to steal three lights and press E at each matching coffin. The Collector tracks visible couriers. Run around corners, tap R to leave a diversion, or dash with Q. Face an empty-handed coworker and right-click to pass. F sets a light down. A tag drops your light. A friend can free you with E, or you recover on your own.
3. **The burial** — Bring each coffin to its plot with F. Equip the shovel with 3 and hold E at the grave. Try T for an outside view of the crew at work.
4. **The escape** — Take the heart from the chapel. Press E at South bridge to leave. Risk a detour to the dollar marker for a seal worth another $120 if you escape. Taking it makes the Collector faster.

Use **I** for tools, **Y** for gestures and **Left Alt** for the clickable belt. The host and every guest need the same build.

[Lobby](Docs/Screenshots/HeistParty.jpg) · [Emotes](Docs/Screenshots/HeistEmotes.jpg) · [Tools](Docs/Screenshots/HeistTools.jpg) · [Warning](Docs/Screenshots/Shriek.jpg) · [Carrying a runner](Docs/Screenshots/Cradle.jpg) · [Shovel](Docs/Screenshots/DigUp.jpg) · [The hunt](Docs/Screenshots/Pursuit.jpg)

## The Pallbearers’ Pact · classic shifts

![An offer at the loading bay](Docs/Screenshots/Offer0.jpg)

While leading a sealed coffin more than six metres from the chapel platform, check the proposed lantern. **Q** takes the risk. Ignore the offer for the regular route. Training keeps the basic carry.

- **Split up** while the lead keeps carrying. A friend presses **E** by the marked light before staging. Solo carriers can do it themselves. You have 9, 8 or 7 seconds by chapter, plus four when alone. If a skeleton guards the light, splash it with Q or catch it and have a free player finish.
- **Get paid** by finishing the burial. A lit lantern leaves one sign at the chapel, adds $30 on burial and restores one splash up to capacity. Staging before the light cancels the attempt.
- **Recover** after a drop or a missed light. A stowaway slows the coffin. A friend has six seconds to press **E** at the lid, leaving two signs. Alone, spend a splash with E. Leaving the passenger adds six suspicion points and restores the ordinary route.
- **Answer the book** from anywhere. The reader calls with **V**. Once per rite a second, free worker can press **V** to complete that sign. The person at the altar can always continue with the numbered keys.

[Lantern rush](Docs/Screenshots/Rush.jpg) · [Solo approach](Docs/Screenshots/Lantern.jpg) · [Last sign](Docs/Screenshots/QuickRite.jpg) · [Pay breakdown](Docs/Screenshots/PactLedger.jpg) · [Stowaway](Docs/Screenshots/Stowaway.jpg) · [Playtest checklist](Docs/Handoff/04_PACT.md)

## The Long Night

Select **Create lobby → Play solo**, or invite your crew and ready up. Choose Long Night for a 24-minute limit. There is no minimum time. Your progress, wishes, relay rewards and team stats carry through all three registers.

1. **Midnight**. Catch A, B and C. Hold E at the matching coffin to place and seal. Carry with F, stage with E, follow the four signs, carry to the marked plot and hold E to bury.
2. **Lost names**. Find three echo lanterns marked on M. Use E to see a four-number sequence for three seconds, then repeat it with 1–4. Use E to replay. A mistake adds three suspicion and reveals the order again. Each success wakes a client at that lantern. Cast quickly during the five-second stun.
3. **Home fires**. Take a flame with E and light the matching plot with E. The client wakes there. Use F to send the flame back. A disconnected courier also returns it. Split the errands across the crew or do them alone.
4. **Last toll**. At nine burials, tune three village towers. Press E as the needle crosses the gold band twice at each tower. Then ring the chapel bell. Only this final toll breaks the curse.

Hold Tab for three shared side jobs. Play the chapel organ, recover two shipments, and use Q then catch the stunned client within four seconds. Each task pays $15 once. The controls below use the default layout.

| New controls | Action |
|---|---|
| Y | Open Emotes in the lobby or during play. Click Wave, Dance, Play dead or Laugh. |
| I / wheel | Pick a tool from the satchel or cycle the four slots. The book improves speeches, the lantern tracks, the shovel digs faster and the net reaches farther. |
| Left Alt | Hold to click the belt, Emotes or Tools during play. |
| Esc | Close a picker or pause. Only a solo shift stops the countdown. |
| M / Tab | Check marked districts or hold the job ledger open. |


[Default lobby](Docs/Screenshots/NightLobby.jpg) · [Emotes](Docs/Screenshots/Faces.jpg) · [Equipment](Docs/Screenshots/Satchel.jpg) · [Side jobs](Docs/Screenshots/Jobs.jpg) · [Echo challenge](Docs/Screenshots/Echo.jpg) · [Flame map](Docs/Screenshots/District2.jpg) · [Final bells](Docs/Screenshots/Tower.jpg)

![The first register and tool belt](Docs/Screenshots/NightHud.jpg)

## Lantern Relay · 0.6.0

A catch can now start a passing play. Face a teammate, check for the dotted arc and **right click** or press **H**. An empty-handed teammate within 8 m can receive the skeleton. You can also send it straight into its own uncarried coffin within 7 m. The host checks the target, distance and flight path. A blocked attempt leaves the skeleton with its carrier. Seal after a successful teammate pass for an extra $10, once per client.

![A pass to a teammate](Docs/Screenshots/Pass.jpg)

Use the same button without a captured skeleton for your role's skill. The current equipment does not change your skill.

| Role | Ability | Cooldown |
|---|---|---|
| Priest | Sanctuary reduces suspicion by 10, distracts witnesses for 10 seconds and absorbs the next wrong sign or ritual gust within 12 seconds. | 36 s |
| Undertaker | Steady hands protects sealed lids and speeds up all carriers for 10 seconds. | 28 s |
| Gravedigger | Break ground immediately prepares the nearest visible undug plot within 8 m. | 24 s |
| Bone Hunter | Snare reveals every free runaway for 10 seconds. Those in sight within 12 m stop for 5 seconds. | 26 s |

Hold **Tab** for the [three last wishes](Docs/Screenshots/Wishes.jpg). A swift delivery reaches the platform within 18 seconds of the first capture. A flawless ceremony avoids unprotected mistakes. An early plot must be ready before its blessing. Each fulfilled wish pays $20 on burial. In Training these belong to A, B and C in that order. Other modes rotate the assignments. The arrow below the clock points toward a nearby objective. The arrow follows a NavMesh turn when a wall blocks the destination. Its distance is straight-line range. As the reader, press **V** to call only the next sign for your team. [See a call](Docs/Screenshots/Called.jpg) · [Pass in flight](Docs/Screenshots/Flight.jpg) · [Sanctuary](Docs/Screenshots/Sanctuary.jpg)

[Work order and implementation prompt](Docs/Handoff/02_GAMEPLAY.md) · [Session checks](Docs/TEST_RESULTS.md) · [Windows build](https://github.com/Lywox/TheLastFuneral/releases/tag/v0.10.0-jobs)

## Midnight Parlour · 0.5.0

The four Lamplighters share the worst night shift in Riverhill. Identify the priest by a chapel window under his hood, the undertaker by a broad brim, the gravedigger by a round hurricane lamp and the hunter by a diamond lattice and rust-red scarf. The crew now meets in a candlelit hall. Browse the wardrobe before departure and listen for the turn of a page, the latch and the final call. [Short audio preview](Tools/Media/Preview.wav) · [Recording credits](Tools/Media/CC0.md) · [Blender room](Tools/World/SeasonRoom.jpg)

![The four Lamplighters](Docs/Screenshots/Lamplighters.png)

[Four players](Docs/Screenshots/CrewLobby.png) · [Main menu](Docs/Screenshots/Menu.jpg) · [Wardrobe](Docs/Screenshots/Coat.jpg) · [Friends menu](Docs/Screenshots/FriendsMenu.png) · [Midnight shift](Docs/Screenshots/Midnight.jpg) · [Village map](Docs/Screenshots/Chart.jpg) · [Expedition](Docs/Screenshots/Expedition.jpg) · [Guide](Docs/Screenshots/Guide.jpg)

[0.5 gameplay trailer](Docs/Riverhill.mp4) · [Offline handbook](Docs/Handbook.html) · [Ritual](Docs/Screenshots/Book.jpg) · [The Lamplighters](Tools/Gameplay/Lamplighters.png) · [Blender source](Tools/Gameplay/Cast.blend) · [All characters](Tools/Gameplay/Cast.png)

## Play

[Download the Windows playtest](https://github.com/Lywox/TheLastFuneral/releases/download/v0.10.0-jobs/TheLastFuneral-Jobs-Win64.zip) and extract the entire archive. Use the same lobby build on all PCs. The screenshots use sample names and the loopback address for a one-PC test. To play on separate computers, share the host’s LAN address. Earlier versions have a different network protocol. The game uses a trusted local network and UDP 7777.

1. Enter an optional nickname. One person selects **Create lobby**, then **Invite friends → Copy address**. If there are multiple adapters, choose the one on your friends' network with **Next**.
2. Send that IPv4 address to your friends. They can paste it into **Join a lobby**, or open **Friends**, add the host's name and IP and select **Join** from the saved list. The list is stored only on this PC. It is a LAN address book, without online accounts or delivery of invitations.
3. All four roles have a live character preview. Select an open role by clicking the character. Select an occupied role to request a swap, then the other player chooses **Accept swap**. A ready player must cancel readiness to swap. No duplicate roles. Use **Wardrobe** before readying up to change colour. Two colours are free, and two more cost earnings from shifts.
4. The host selects a mode with the arrows in the lower left. Changing the mode clears ready votes. Everyone, including the host, clicks **Ready** or presses Enter. Two to four connected players start after three seconds. Cancelling or changing the crew stops the countdown. The solo host can explicitly select **Play solo** or **Practise alone**.
5. After a match the host can return everyone to the lobby to choose roles and ready up again.

| Key | Action |
|---|---|
| WASD, mouse, Shift, Space | Move, look, sprint, jump |
| Left click | Aim and cast the net. A caught customer travels with you. |
| E | Place in the matching coffin, seal the lid, stage inside the chapel, ring the bell, refill at the altar or finish a burial |
| Hold E | Dig, lower a blessed coffin and cover the matching plot |
| F | Carry a coffin, help a carrier, let go or release a captured skeleton |
| 1 / 2 / 3 / 4 | Light the left candles, apply water, light the right candles or ring the ritual bell near the platform |
| Q / R in Soul Heist | Splash during the roundup, dash from the theft onward. Use R to lure the Collector during theft and escape |
| Q / R in classic shifts | Take an offered pact, otherwise stun a runaway with water. R distracts the guests inside the chapel |
| L | Switch the tracking lamp on to reveal recent tracks. Use E at the tool shed to cycle equipment. |
| Right click / H | Pass a skeleton or activate a role skill |
| V / Tab | Ping ahead, call or answer a ritual sign. Hold Tab for last wishes |
| T | Toggle first-person and follow cameras |
| Z / X / C | Wave, dance or play dead in the lobby and during a shift |
| M / Enter | Toggle the village map or open team chat. Enter sends a message. |
| 1–4 outside the ritual area | Select book, lantern, shovel or net |
| G / B | Leave a spare tool or pick one up nearby |
| Left Ctrl / Space | Ctrl lowers your view and slows you down. Space skips the opening for everyone |
| Esc | Guide, settings, sound and leave. In co-op the clock keeps running. |

For classic shifts, match the first letters of tonight’s names to A, B and C. A sealed coffin goes through the open church doors to the carpeted platform. Use E there. The reader calls the remaining numbers to the crew. Carry the blessed coffin back to its plot, then hold E to finish digging and cover it. In short jobs, complete three burials before time or 100% suspicion.

The priest has first choice of the book and a longer distraction. A teammate inherits the book when needed. The undertaker carries faster, the gravedigger needs fewer shovel strokes and the hunter casts farther. Keep two carriers close together. The bell freezes runners and sets Belle dancing. A guest who sees a runaway can raise suspicion again after 16 seconds.

## Make a scene

Leave your hands free for antics. A wave marks your position for the crew. Play dead and a runaway choosing an escape route will ignore you briefly. Move to break the pose. Two nearby players can start dancing together within nine metres of runaway B to buy seven seconds of distraction. There is a 12-second cooldown for the team bonus. The dancer stays put while the crew gets the net. A third-person camera swings around for the performance if there is enough space.

## Pick a shift

| Mode | Time | What changes |
|---|---|---|
| Odd Jobs | 22 min | Seven chapters including portrait photography, group choreography and a football match |
| Soul Heist | 16 min | Roundup, three light deliveries, burial and a chase to South bridge |
| Long Night | 24 min | Nine burials, echoes, flames and the bell finale |
| Training | 8 min | Central plots, smaller search area, lower suspicion gain |
| Normal | 6 min | Rotating plots, runners and a dancer |
| Nightmare | 5 min | Faster escapes and more frequent witness reports |
| Chaos | 6 min | More frequent disruptions |
| Expedition | 12 min | Search the office and underground crypt first |

The last three modes can assign a thief, impostor or prankster. Heavy clients slow a solo carrier. Keep light on footprints, use the organ to turn heads and look for a supply shipment on the map. Deliveries replenish resources and earn a bonus. The results page records team contributions. Company funds, wins and reputation are local to each PC.

![Blender overview of Riverhill](Tools/World/RiverhillOverview.jpg)

## Open in Unity

Check out `codex/odd-jobs` for this milestone and open the root folder with Unity **6000.3.5f2**. Let Unity Package Manager resolve dependencies. Open `Assets/_TheLastFuneral/Parish.unity` and press Play. The scene populates at runtime. Use **Funeral → Build Windows** to build into `Builds/Windows`. The project uses URP, the Input System, Netcode for GameObjects and Unity Transport.

See the [test report](Docs/TEST_RESULTS.md) and [handover](NEXT_SESSION.md). Read [development status](DEVELOPMENT_STATUS.md), [game spec](GAME_SPEC.md), [module contracts](INTEGRATION_CONTRACT.md), [art direction](ART_DIRECTION.md), [credits](ASSET_CREDITS.md) and [license](LICENSE.md). Only the lead integrates main. Follow [AGENTS.md](AGENTS.md) for work on branches.

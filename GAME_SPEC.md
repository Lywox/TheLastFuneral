# THE LAST FUNERAL — COMPLETE GAME DESIGN DOCUMENT

## 1. General Information

- **Game title:** The Last Funeral
- **Company name:** Riverhill Funeral Company
- **Primary slogan:** Four employees. Three coffins. Zero peace.
- **Secondary slogan:** Rest in peace? Not on our shift.
- **Genre:** Friendslop, cooperative comedy, supernatural horror-comedy, physics-based multiplayer.
- **Players:** Minimum 2, maximum 4.
- **Platform:** Windows PC.
- **Perspective:** First-person 3D.
- **Game engine:** Unity 6.
- **Match duration:** Approximately 5–8 minutes.
- **Development deadline:** 24-hour Game Jam.
- **Visual style:** Premium stylized 3D indie game.

The game takes inspiration from the spontaneous multiplayer comedy of R.E.P.O., the cooperative tension of Lethal Company, and the stylized environmental art direction of Sea of Thieves, while maintaining its own original identity.

## 2. Story and World

Riverhill is a small, isolated medieval village surrounded by forests and mountains.

Hundreds of years ago, a priest accidentally performed an ancient supernatural funeral ritual incorrectly, placing a mysterious curse upon the village cemetery.

Since that night, the dead have refused to remain dead.

Whenever the church bell rings at midnight, skeletons begin escaping from their coffins, wandering through the cemetery, dancing, stealing objects, and interrupting their own funeral ceremonies.

To manage this supernatural problem, the village established Riverhill Funeral Company, a business responsible for capturing restless skeletons, performing fictional supernatural rituals, and safely burying them.

Unfortunately, the company's experienced employees resigned after a disastrous funeral.

The company is now on the verge of bankruptcy and has hired a team of inexperienced, underqualified workers.

Those workers are the players.

On their first night, three funerals are scheduled. The families are already waiting inside the church, but all three deceased customers have escaped from their coffins.

The players must recover the skeletons, organize the ceremonies, perform the necessary rituals, and bury the coffins without allowing the guests to discover what is happening.

One successful night could save the company.

One disastrous night could destroy it.

## 3. Core Gameplay Philosophy

The game must not feel like a traditional horror game or a repetitive cleaning simulator.

Its primary source of entertainment must be spontaneous comedy created by player cooperation, misunderstandings, physical interactions, unexpected events, and mistakes.

Every player has a responsibility, but every mistake affects the entire team.

For example:

- A player drops a coffin, allowing a skeleton to escape.
- The Priest rings the church bell at the wrong moment, causing another skeleton to start dancing.
- The Gravedigger prepares the wrong grave and accidentally awakens another skeleton.
- The Bone Hunter misses a skeleton and catches a teammate's hat instead.
- Guests begin panicking while the Priest desperately attempts to continue the ceremony.

Players should naturally laugh, communicate, argue, panic, and blame each other.

The game should be entertaining even when the team loses.

## 4. Playable Characters and Roles

### 4.1 The Priest

The Priest is the ceremony coordinator and supernatural support character.

Appearance:

- Black clerical clothing.
- White collar.
- Practical ceremonial stole.
- Ritual book.
- Holy-water bottle.
- Expressive cartoon face.

Responsibilities:

- Read fictional ritual instructions.
- Coordinate the other players.
- Perform funeral ceremonies.
- Bless coffins.
- Use holy water to temporarily stun skeletons.
- Operate the church bell.
- Distract suspicious guests.
- Restore order during supernatural disturbances.

Special abilities:

**Holy Water**

Temporarily stuns a skeleton for approximately three seconds. The Priest has limited charges and can refill the bottle inside the church.

**Blessing**

Allows a correctly prepared coffin to be safely buried.

**Church Bell**

Temporarily freezes ordinary skeletons but causes Dancer Skeletons to become active.

**Guest Distraction**

Temporarily reduces guest suspicion. This ability has a cooldown and cannot be spammed.

The Priest is the only character who initially sees the complete ritual instructions.

### 4.2 The Undertaker

The Undertaker is responsible for transporting and securing coffins.

Appearance:

- Large, bulky body.
- Funeral company uniform.
- Dark vest.
- Heavy boots and gloves.
- Expressive mustache.
- Work hat.

Responsibilities:

- Collect empty coffins.
- Secure captured skeletons inside coffins.
- Close and lock coffin lids.
- Transport coffins to the church.
- Transport blessed coffins to grave plots.
- Help recover dropped objects.

Special ability:

The Undertaker can carry coffins more efficiently than other players.

However, unstable coffins can still require assistance from another player.

### 4.3 The Gravedigger

The Gravedigger prepares and completes burial locations.

Appearance:

- Practical work clothing.
- Muddy boots.
- Suspenders.
- Utility belt.
- Shovel.
- Energetic cartoon personality.

Responsibilities:

- Locate assigned grave plots.
- Dig graves.
- Prepare burial locations.
- Clear small obstacles.
- Help transport coffins.
- Bury blessed coffins.

Special ability:

The Gravedigger can prepare graves faster than other players.

Digging the wrong grave may trigger an additional skeleton escape event.

Grave digging should use a simple progress-based interaction with satisfying animations, dirt particles, and audio feedback rather than complex terrain deformation.

### 4.4 The Bone Hunter

The Bone Hunter is responsible for capturing escaped skeletons.

Appearance:

- Round glasses or goggles.
- Practical adventure clothing.
- Catching net.
- Lantern.
- Utility backpack.
- Comedic nervous personality.

Responsibilities:

- Locate escaped skeletons.
- Chase and capture them.
- Return captured skeletons to coffins.
- Prevent skeletons from entering the church.
- Assist teammates during chaotic situations.

Special abilities:

**Catching Net**

Captures a nearby skeleton when correctly aimed.

**Lantern**

Improves visibility in darker areas and highlights nearby skeleton tracks.

A missed net attack should have a short recovery time.

### 4.5 Player Count Scaling

The game must support two, three, and four players.

With four players, every player can select a separate role.

With fewer players, characters can use essential tools belonging to other roles, ensuring that no mandatory objective becomes impossible.

Role-specific advantages should improve efficiency rather than completely prevent other players from performing necessary actions.

## 5. Complete Game Loop

The main gameplay loop consists of the following stages:

1. Create or join a multiplayer lobby.
2. Select player roles.
3. Receive the night's funeral assignments.
4. Enter the churchyard.
5. Locate the escaped skeletons.
6. Chase and capture the skeletons.
7. Place skeletons inside their assigned coffins.
8. Secure coffin lids.
9. Transport coffins to the church.
10. Perform cooperative funeral rituals.
11. Prepare the correct grave plots.
12. Transport blessed coffins to the cemetery.
13. Bury the coffins.
14. Complete all three funerals.
15. Receive a performance rating.

During every stage, random supernatural events and player mistakes can interrupt progress.

The team must constantly adapt.

## 6. Coffin Carrying Mechanics

Coffins are important physical gameplay objects.

Each coffin contains:

- A wooden body.
- A separate animated lid.
- Front and rear carrying handles.
- A locking mechanism.
- A customer identification marker.
- A skeleton containment state.
- A blessing indicator.

Players can pick up, drop, rotate, and transport coffins.

A coffin may be carried by one player slowly or by two players more efficiently.

When two players carry a coffin, their movement must be coordinated.

If players move in opposite directions, turn too sharply, or drop the coffin, its stability decreases.

Skeletons inside coffins can:

- Shake the coffin.
- Push against the lid.
- Attempt to open the lid.
- Change the apparent weight distribution.
- Make suspicious noises.
- Escape when the coffin is unsecured.

A simple stability meter determines whether the coffin is safe.

The system should produce entertaining situations without relying on unstable or overly complicated networked physics.

Use synchronized carrying anchors and controlled animations when necessary.

## 7. Skeleton Capture Mechanics

Skeletons are non-lethal supernatural troublemakers.

Their goal is not to kill the players. Their goal is to avoid being buried and create chaos.

Players must chase, corner, stun, or capture skeletons.

The basic capture process:

1. Locate the escaped skeleton.
2. Chase it through the environment.
3. Use the catching net or holy water.
4. Pick up the captured skeleton.
5. Carry it to the correct coffin.
6. Place it inside.
7. Close and secure the lid.

Captured skeletons can escape again if players drop them or leave them unattended.

Skeletons should have expressive animations, oversized skulls, exaggerated reactions, humorous footsteps, and bone-rattling sounds.

## 8. Skeleton Types

### Runner Skeleton

A fast, nervous skeleton that constantly attempts to escape.

Behavior:

- Runs away from nearby players.
- Changes direction.
- Hides behind gravestones.
- Enters the church when possible.
- Attempts to escape unsecured coffins.

### Dancer Skeleton

A flamboyant skeleton wearing a top hat and bow tie.

Behavior:

- Reacts to church bells and music.
- Starts dancing during ceremonies.
- Attracts guest attention.
- Refuses to stop dancing until captured or stunned.

### Heavy Skeleton — Optional

A large skeleton that makes its coffin heavier and harder to transport.

It may require two players to carry efficiently.

### Impostor Skeleton — Optional

A skeleton that disguises itself as a funeral guest or decorative object.

Players must identify and capture it before the ceremony finishes.

For the Game Jam MVP, only Runner and Dancer Skeletons are mandatory.

## 9. The Signature Ritual Mechanic

The cooperative funeral ritual is the game's primary differentiating mechanic.

Every captured skeleton must be brought to the church before burial.

The Priest receives a randomly selected fictional ritual sequence inside a special book.

Other players cannot initially see the full sequence.

The Priest must communicate instructions to the team.

Example ritual:

1. Position the coffin on the ceremony platform.
2. Light the left candle.
3. Apply holy water to the coffin.
4. Light the right candle.
5. Ring the church bell.

Other ritual sequences may change the order or require different objects.

The other players must listen to the Priest while managing escaping skeletons and preparing the ceremony.

A successful ritual:

- Blesses the coffin.
- Temporarily calms the skeleton.
- Reduces guest suspicion.
- Unlocks the burial objective.

An incorrect ritual:

- Increases suspicion.
- May extinguish candles.
- May cause a skeleton to escape.
- May activate a Dancer Skeleton.
- May temporarily disable ritual equipment.

The rituals are fictional supernatural game mechanics, not simulations of actual religious ceremonies.

## 10. Guest Suspicion System

Funeral guests are seated inside the church.

They expect a peaceful, ordinary funeral.

A shared Guest Suspicion Meter ranges from 0 to 100.

Suspicion increases when:

- Guests witness an escaped skeleton.
- A coffin opens during a ceremony.
- Players perform an incorrect ritual.
- A skeleton dances inside the church.
- A coffin is dropped in front of guests.
- Guests experience supernatural disturbances.

Suspicion decreases when:

- The Priest successfully distracts guests.
- A ritual is completed.
- A funeral is successfully completed.

Example balancing values:

- Failed ritual: +15 suspicion.
- Skeleton enters guest area: +20 suspicion.
- Coffin opens during ceremony: +15 suspicion.
- Successful ritual: -10 suspicion.
- Completed funeral: -15 suspicion.

These values must be adjusted through playtesting.

Guest behavior stages:

- 0–25%: Calm.
- 26–50%: Suspicious.
- 51–75%: Alarmed.
- 76–99%: Panicking.
- 100%: Guests flee and the team loses.

For the MVP, use stationary guests, simple head-turn animations, reaction sounds, and detection zones rather than complicated crowd AI.

## 11. Distraction Mechanics

When the team is experiencing problems, the Priest can distract guests.

Possible distractions include:

- Delivering a fictional ceremony speech.
- Asking guests to bow their heads.
- Activating an organ or music system.
- Directing guests toward the altar.

While guests are distracted, teammates have a short opportunity to recover escaping skeletons or repair the ceremony.

Distractions should have limited durations and cooldowns.

The funniest situation should be a Priest attempting to maintain a professional ceremony while absolute chaos happens behind them.

## 12. Grave Digging and Burial

The cemetery contains three assigned grave plots.

Each grave has an identification marker matching a particular coffin.

Grave states:

- Unprepared.
- Digging.
- Ready.
- Occupied.
- Completed.

Players use a shovel to prepare graves.

Digging plays an animation and fills a progress indicator.

A completed grave can receive its matching blessed coffin.

Unblessed coffins cannot be successfully buried.

Attempting to bury a coffin in the wrong grave creates a warning and may trigger a supernatural disturbance.

When the correct coffin is placed inside a prepared grave, players complete a final burial interaction.

After all three funerals are completed, the team wins.

## 13. Random Supernatural Events

A lightweight event director creates unpredictable situations.

Possible events:

### Coffin Escape

A skeleton attempts to open its coffin from inside.

### Dancing Outbreak

The church bell triggers a Dancer Skeleton.

### Candle Blackout

Ritual candles suddenly extinguish.

### Unexpected Resurrection

A decorative grave releases an additional skeleton temporarily.

### Equipment Trouble

A tool is knocked out of a player's hands and must be recovered.

### Slippery Ground

Players temporarily slide on muddy paths.

### Ghostly Wind

A sudden wind extinguishes candles or moves lightweight objects.

### Suspicious Guest

A guest begins looking toward an area where players are hiding a skeleton.

Events should have cooldowns and clear warning cues.

Avoid overwhelming players with unavoidable failures.

For the 24-hour version, prioritize coffin escape, dancing outbreak, and candle blackout.

## 14. Map and Environment

The entire game takes place in one compact medieval churchyard.

The map should contain four interconnected areas.

### Church

Exterior:

- Small medieval stone church.
- Bell tower.
- Gothic windows.
- Wooden entrance doors.
- Warm lanterns.
- Stone steps.
- Ivy and moss.

Interior:

- Altar.
- Wooden benches.
- Funeral guests.
- Ritual table.
- Ritual book.
- Candles.
- Holy-water station.
- Church bell interaction point.
- Coffin ceremony platform.

### Cemetery

- Three active grave plots.
- Decorative gravestones.
- Open graves.
- Muddy paths.
- Fences.
- Trees.
- Bushes.
- Lanterns.
- Light ground fog.

### Morgue

- Coffin storage.
- Skeleton preparation tables.
- Equipment shelves.
- Wooden crates.
- Customer identification board.
- Spare coffin lids.

### Equipment Shed

- Shovels.
- Catching nets.
- Lanterns.
- Holy-water supplies.
- Repair equipment.

The map should be compact, interconnected, and easy to navigate.

Players must be able to travel between important locations quickly.

Do not create unnecessary buildings or a large open world.

## 15. Player Controls

Suggested default PC controls:

- WASD: Movement.
- Mouse: Look around.
- Left Shift: Sprint.
- Space: Jump.
- Left Control: Crouch.
- E: Interact.
- Hold E: Progress-based interaction.
- Left Mouse Button: Use equipped tool.
- Right Mouse Button: Secondary tool action.
- G: Drop held object.
- 1–4: Equipment selection.
- V: Push-to-talk, if voice chat is available.
- Tab: Team objectives.
- Escape: Pause menu.

Controls must be responsive, predictable, and easy to learn.

## 16. Multiplayer and Communication

The game must support 2–4 cooperative players.

Required systems:

- Host game.
- Join game.
- Lobby.
- Player role selection.
- Networked movement.
- Networked object interactions.
- Shared match timer.
- Synchronized skeleton AI.
- Synchronized coffin states.
- Shared ritual progress.
- Shared suspicion meter.
- Synchronized victory and defeat.
- Match restart.

Use host-authoritative networking for important gameplay states.

Proximity voice chat is highly desirable because communication is central to the gameplay.

If voice chat cannot be configured within the Game Jam deadline, include a simple ping system and allow players to communicate through external voice chat.

## 17. Visual Art Direction

The game must look like a polished stylized indie PC game.

Avoid:

- Generic AI-generated aesthetics.
- Overly decorative fantasy visuals.
- Excessive purple lighting.
- PS1-style pixelation.
- Default Unity materials.
- Empty environments.
- Inconsistent character models.
- Excessive bloom.
- Unreadably dark environments.

The desired style combines:

- Simplified expressive 3D characters.
- Chunky, readable silhouettes.
- Exaggerated facial expressions.
- Stylized medieval architecture.
- Grounded stone and wood materials.
- Cool blue moonlight.
- Warm amber lanterns.
- Moss green environmental accents.
- Restrained ghostly mint effects.
- Atmospheric fog.
- Soft shadows.

Use the provided concept-art images as the visual target.

The images are art-direction references, not actual gameplay screenshots or ready-to-use 3D models.

## 18. Main Menu

The main menu should show the actual 3D churchyard environment.

Background elements:

- Moonlit church.
- Moving fog.
- Flickering lanterns.
- A shaking coffin.
- An occasionally escaping skeleton.
- Subtle camera movement.

Menu options:

- Start Your Shift — Host Game.
- Join the Crew — Join Game.
- Company Policies — Settings.
- Credits.
- Resign — Exit Game.

The menu should have a distinctive supernatural funeral-company identity.

Use professional typography, subtle motion, clean composition, and responsive interaction feedback.

## 19. Gameplay HUD

The HUD should be minimal and readable.

Include:

- Match timer.
- Guest Suspicion Meter.
- Current objective.
- Funeral completion counter.
- Current player role.
- Equipped tool.
- Interaction prompt.
- Ability cooldowns.
- Teammate indicators.
- Ritual sequence for the Priest.

The interface should not occupy unnecessary screen space.

Important information must be visible during chaotic gameplay.

## 20. Results Screen

At the end of every match, display:

- Funerals completed.
- Skeletons captured.
- Coffins dropped.
- Rituals failed.
- Graves prepared.
- Final suspicion level.
- Completion time.
- Team performance rating.

Humorous player awards:

- Employee of the Night.
- Most Chaotic Employee.
- Professional Coffin Dropper.
- Certified Skeleton Hunter.
- Worst Priest of the Month.
- Completely Useless Employee.

Awards must be calculated from actual player statistics.

## 21. Victory and Defeat

### Victory

The team successfully captures, blesses, and buries all three skeletons before the timer expires.

Guests leave the church satisfied.

The company congratulates the players.

The final cinematic shows a peaceful cemetery before a mysterious knocking sound comes from one of the graves.

### Defeat

The team loses when:

- The match timer reaches zero.
- Guest suspicion reaches 100%.

Guests flee the church.

Skeletons celebrate and dance throughout the cemetery.

A message appears:

"You had one job."

Followed by:

"You're all fired."

Players can immediately restart the match.

## 22. Audio Design

Audio is essential for atmosphere, information, and comedy.

Required sounds:

- Church bells.
- Cemetery wind.
- Wooden footsteps.
- Muddy footsteps.
- Bone rattling.
- Coffin impacts.
- Coffin shaking.
- Skeleton laughter.
- Skeleton panic sounds.
- Shovel digging.
- Holy-water splashes.
- Candle ignition.
- Door creaking.
- Guest reactions.
- Ritual completion.
- UI sounds.
- Victory and defeat music.

Music should alternate between peaceful church-like ambience and fast, playful comedic music during chaotic events.

Use spatial audio so players can locate skeletons by sound.

## 23. Official Gameplay Trailer

Create a 35–45 second trailer using actual gameplay footage.

Opening:

A peaceful cinematic shot of the church and cemetery.

Text:

"Death is supposed to be peaceful."

A coffin begins shaking.

A skeleton suddenly escapes.

Text:

"Supposed to be."

Show the four roles working together.

Show coffin carrying, grave digging, skeleton capturing, and cooperative rituals.

The Priest rings the church bell.

A skeleton starts dancing in front of the guests.

The music becomes chaotic.

Show players panicking, dropping coffins, chasing skeletons, and attempting to finish the funeral.

End with the game logo:

THE LAST FUNERAL

Four employees. Three coffins. Zero peace.

2–4 PLAYER CO-OP.

The trailer must demonstrate real implemented gameplay rather than misleading concept footage.

## 24. Game Jam Presentation

Create a professional presentation using the same visual identity as the game.

The presentation should resemble the employee handbook of Riverhill Funeral Company.

Suggested slides:

1. The Last Funeral — title and key art.
2. The Story — a village where the dead refuse to remain dead.
3. Meet the Crew — four playable roles.
4. The World — church and cemetery.
5. Core Gameplay Loop.
6. Signature Cooperative Ritual Mechanic.
7. Teamwork Creates Chaos.
8. Official Gameplay Trailer.
9. Technical Development and Multiplayer.
10. Closing — Are You Ready for Your First Shift?

Use actual gameplay screenshots, consistent typography, restrained gothic visual elements, and minimal text.

The presentation should explain why the game is entertaining and how its mechanics create memorable multiplayer moments.

## 25. Mandatory Game Jam MVP

The 24-hour version must prioritize the following:

- One playable churchyard map.
- Church interior.
- Cemetery.
- Two-to-four-player multiplayer.
- Four distinguishable player roles.
- Three coffins.
- Three assigned graves.
- Runner Skeleton.
- Dancer Skeleton.
- Skeleton capturing.
- Coffin transportation.
- Cooperative rituals.
- Holy water.
- Church bell.
- Guest suspicion meter.
- Match timer.
- Victory and defeat.
- Functional main menu.
- Minimal gameplay HUD.
- Essential sound effects.
- Playable Windows build.
- Gameplay trailer.
- Presentation.

Advanced physics, additional skeleton variants, complex guest AI, multiple maps, progression, character customization, and procedural generation are optional.

Do not implement optional features until the mandatory gameplay loop works reliably.

## 26. Development Philosophy

Use existing multiplayer templates, legally reusable 3D assets, textures, animations, sound effects, Unity development skills, and editor automation wherever possible.

Do not recreate working systems unnecessarily.

The final project must prioritize:

1. Functionality.
2. Multiplayer reliability.
3. Entertaining cooperative gameplay.
4. Visual consistency.
5. Audio feedback.
6. Professional presentation.
7. Additional features.

The objective is to create a small, memorable, polished multiplayer experience that can be demonstrated convincingly to Game Jam judges.

The final experience should feel like a genuine indie game vertical slice rather than an unfinished technical demonstration.

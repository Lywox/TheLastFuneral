# Riverhill cast

![The Lamplighters](Lamplighters.png)

Concept 06 is the playable crew. Each lamp has a glass skin weighted to Head, a metal socket and a different outer case. The priest carries a pointed chapel under a hood, the undertaker wears a wide-brimmed hat over a fluted lamp, the gravedigger has a round hurricane globe and the hunter has a diamond lattice. The gravedigger wears rolled sleeves and a leather apron. The hunter wears a red scarf and a satchel. A pocket watch hangs from the undertaker's belt.

[All character skins](Cast.png) · [Editable Blender source](Cast.blend)

| Character | Height in metres | Coat swatch | Waistcoat swatch |
| --- | ---: | ---: | ---: |
| Priest | 1.99 | 24 | 1 |
| Undertaker | 1.96 | 48 | 50 |
| Gravedigger | 1.69 | 29 | 45 |
| Hunter | 1.88 | 35 | 33 |

Heights include the headdress. Guests stand 1.71–1.854 m tall. The dancer is 1.70 m tall, the runner 1.51 m. The longest coat panels follow the pelvis or torso. The rig uses no cloth simulation and boots can pass through long hems in wide strides.

Cast.blend opens in the four-person studio, with the rest of the cast behind the backdrop and hidden from the portrait render. Portrait.py configures Blender fabrics, posing and lighting. Unity uses URP materials with a custom amber pane shader and a small local light attached to each head. The two renderers differ in surface grain and lighting. The gameplay data uses the rest mesh before posing.

Cast.blend contains those armatures, 32 animation actions, plus four hidden first-person glove and sleeve rigs. In Blender select the dancer armature, open the Action Editor and choose a named action to preview it. The body and skeleton rigs share joint names. Character and tool production uses only original local geometry and materials.

From the repository root run

```powershell
blender -b --factory-startup -t 4 --python-exit-code 1 -P Tools/Gameplay/cast.py -- --review
python Tools/Gameplay/verify_cast.py
```

Omit the final review flag for exports without rendering. Character edits belong in cast.py, lampkeepers.py or motion.py. Regeneration overwrites Cast.blend. The older Parade source and TLF1 payloads remain for compatibility with prop generation. All character calls now select TLF2 assets from the new cast.

## Integration

- Call `Undertaking.Make(key)` to spawn a skinned model. Available keys are Priest, Undertaker, Gravedigger, Hunter, Runner, Bones, Guest0 through Guest7, and Arms0 through Arms3. Mourner falls back to Guest0. Feet are at zero, and actors face +Z.
- Call `Undertaking.Pose(actor, action, time)` once per rendered frame with the chosen motion key and elapsed seconds. Pass server time for phase-aligned locomotion or an action timer for an interaction. The rig interpolates between keyframes and blends into poses. See motion.py for the clip list.
- Call `Undertaking.Reach(actor, right, target)` after posing a body to solve its shoulder and elbow toward a world-space target. Parent props to `Undertaking.Grip(actor)` with a local offset of zero. Arms-only rigs go on the first-person camera at identity. Their right fist rests at (0.29, -0.21, 0.62).
- Each skin contains a single shared mesh with three material groups and up to two weights per vertex. Waist vertices use blended influence, and rigid elements use a single joint. The compact skin and animation readers in RiverhillRig.cs drive a Unity SkinnedMeshRenderer. There is no dependency on Unity Animator Controllers. Animation state dispatch and authoritative physics are owned by Core.
- Verify_cast.py checks 18 TLF2 models, the MOT1 library, normalized rotations, skin weights, material indices, vertex normals, joint ancestry, pivots, dimensions and GUIDs. The model handoff also passed compilation with the Unity 6000.3.5f2 Roslyn compiler. Watch foot contact, arm clipping and coat intersections when adjusting poses.

## Legacy prop generation

### The midnight procession

![Blender lineup of all nine original models](Parade.png)

This is a Blender studio render, separate from the Unity scene. All geometry and colours come from parade.py. Parade.blend is an editable copy of this collection, with a mesh per subject. No third-party textures, models, fonts or rigging are included. Character poses are static. Use the visual root for movement and effects.

From the repository root run the following commands with Blender 4.5 LTS and Python 3.

```powershell
blender -b --factory-startup -t 2 --python-exit-code 1 -P Tools/Gameplay/parade.py -- --review
python Tools/Gameplay/verify.py
```

Omit the final `-- --review` for exports without a render. The script updates the source blend, Unity payloads and inventory. Keep the Unity meta files in version control.

Call `Undertaking.Make("Casket")` or use any case-sensitive name in inventory.json. Add the visual beneath a gameplay object with local position and rotation zero and unit scale. Parent colliders and network state belong to Core. The model pivot is on the floor. Characters face positive Z. Plot headstones sit at negative Z, facing positive Z. Include Universal Render Pipeline/Lit and Universal Render Pipeline/Unlit in the build.

Each .bytes payload contains a TLF1 tag, 32 sRGB triplets, an int32 vertex count, then position and normal as six float32 values plus a palette byte per vertex. Three index streams for opaque, brass and luminous faces each start with int32 length followed by uint16 indices. Little-endian throughout. Shared geometry, palette and materials are reused across instances.

Local checks covered Blender mesh validation, the Cycles preview and independent binary readback including dimensions, normals, floor pivots, palette groups and GUIDs. Unity compilation and in-scene verification belong to the integration pass.
The standalone Unity 6000.3.5f2 Roslyn compilation of Undertaking.cs against UnityEngine.CoreModule and .NET Standard 2.1 passed.

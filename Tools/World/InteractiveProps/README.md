# Phase 6 interactive props

Import the project in Unity 6000.3.5f2 and open `Assets/_TheLastFuneral/World/InteractiveProps/Prefabs`. The folder contains 14 individual prop prefabs and `Coffin.prefab`, a closed assembly whose lid and handles are independently addressable children. The meshes are original Blender geometry with shared URP Lit materials. Amber and flame have emissive finishes.

## Pivots and sockets

All dimensions use metres, Y is up, and prefab scales are `(1, 1, 1)`. Named sockets are ordinary transforms under each prop's `Markers` child. Their rotations inherit the prop axes. Coffin front is `+Z`, and its hinge runs along local Z on the `+X` edge. The altar and grave marker face `-Z` to face the southern approach in Parish.

| Prefab | Root pivot | Attachment markers | Collider |
| --- | --- | --- | --- |
| `Coffin` | Ground at body centre | Body sockets and the individual lid and handle markers | One solid 0.96 × 0.66 × 2.05 m carry box |
| `CoffinBody` | Ground at body centre | `LidSocket`, `FrontHandleSocket`, `RearHandleSocket`, `CarryCenter`, `BlessTarget` | Solid body box |
| `CoffinLid` | Hinge line at rim height | `LidLatch`, `BlessFX` | Solid standalone lid box |
| `CoffinHandleFront`, `CoffinHandleRear` | Centre of the mounting plates | `Grip` | Grip trigger on each standalone handle |
| `Shovel` | Primary hand on shaft | `Grip`, `SupportGrip`, `BladeTip` | Solid shaft and blade boxes |
| `CatchingNet` | Primary hand on shaft | `Grip`, `SupportGrip`, `NetCenter` | Solid shaft box and catch-volume trigger |
| `HolyWaterBottle` | Centre of bottle base | `Grip`, `PourOrigin` | Solid bottle box |
| `RitualBook` | Centre of bottom cover | `Grip`, `SpinePivot`, `ReadingFocus` | Solid closed-book box |
| `Bell` | Top hanger | `HangPoint`, `ClapperPivot`, `StrikePoint`, `RopeSocket`, `RingFX` | Bell-volume trigger |
| `Candles` | Centre of tray base | `FlameLeft`, `FlameCenter`, `FlameRight`, `InteractionPoint` | Tray trigger |
| `Altar` | Ground at base centre | `BookSocket`, `CandlesLeftSocket`, `CandlesRightSocket`, `HolyWaterSocket`, `InteractFrom` | Solid pedestal and tabletop boxes |
| `GraveMarker` | Centre of plinth base | `InscriptionFocus`, `GroundAnchor` | Nonblocking marker trigger |
| `DirtMound` | Ground at mound centre | `GroundAnchor`, `DigPoint` | Nonblocking dig trigger |
| `Lantern` | Centre of lantern base | `GroundAnchor`, `HangPoint`, `Grip`, `LightOrigin` | Nonblocking lantern trigger |

## Gameplay handoff

- To fit the assembled coffin under the existing network actor, use its `CarryCenter` at local `(0, 0.33, 0)` and place the art root at `(0, -0.33, 0)` relative to that actor. Use the actor's existing `BoxCollider` and disable the assembly's preview collider on the instance. Rotate `CoffinLid` about its local Z axis. The separate handle prefabs use the body socket positions with identity rotation.
- Use the hand and effect markers when wiring tool animations and cues. The mounted bell's hanger aligns to its mount. Use the scene's existing world-space bell target at `(0, 0, 12)` for gameplay. Place altar props at their corresponding sockets with zero local offset. Use the lantern's `LightOrigin` for a point light or effect.
- These assets are ready for the lead to wire into the live scene. They contain collider shapes and attachment transforms. Tool input, damage, effects, physics ownership, and network replication remain with the existing game systems. Decorative triggers do not block the three carrying lanes. When using a solid tool prefab in a held view, let the equipment system disable its physical colliders for that instance.

## Source and checks

Regenerate the meshes, materials, and prefabs from the project root with `blender -b --factory-startup --python-exit-code 1 -P Tools/World/InteractiveProps/props.py`. Asset GUIDs are stable across regeneration. Set `FUNERAL_PROP_REVIEW_BLEND` to an absolute `.blend` path to save the generated Blender scene for review.

Blender 4.3.2 generated all meshes and rendered the props for visual review. Serialized asset checks verified the mesh buffers and normals, material references, GUIDs, unit scale, collider setup, and coffin socket alignment. `python Tools/World/verify.py` passed its existing lane-clearance checks. Unity Editor import and Play Mode checks are pending on a machine with Unity installed.

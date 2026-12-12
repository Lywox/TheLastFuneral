# The midnight procession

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

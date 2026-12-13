---
name: riverhill-props
description: Model interactive props and playable homes for Riverhill in Blender and validate their Unity imports.
---

# Riverhill Props

Read ART_DIRECTION.md. Inspect Tools/Gameplay/nightcrew.py and Tools/World/village.py. Model at metre scale. Preserve the house doorway and two-hand grip clearances. Give each moving part a real pivot and use the existing game-space mesh stream with flat colour groups. Make the interactive face readable from the player approach. Use brass for construction, mint for active feedback and dark paint for contrast.
Run Blender in background with factory startup and python-exit-code 1. Save source and generated data, keep Unity GUIDs stable, report bounds and triangles. Run Tools/World/verify.py and inspect rendered gameplay at the working distance before shipping.

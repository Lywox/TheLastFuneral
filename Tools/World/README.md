# Midnight parish and Riverhill

Blender 4.5 LTS generates the editable Midnight.blend, audit.json and the matching runtime geometry. Run Blender in background factory mode with -P Tools/World/belfry.py, then run Tools/World/verify.py with Python. The main script loads village.py for the outer district kit. The sign geometry comes from Blender's built-in Bfont outlines. All other geometry is original. Blender meshes include world-scale box-projected UVs. In Unity the parish shader uses world position, normals and vertex paint for surface grain, weathering, ground mist and swaying foliage. To produce the aerial image RiverhillOverview.jpg, run Blender with -P Tools/World/preview.py -- --overview. This art review render excludes dynamic actors. BlenderPreview.jpg shows the earlier courtyard.

## Coordinates

Use Unity X,Z in metres. The playable boundary is 100 by 100 m, with natural barriers at the edges and three paths across the river at X = -30, 0, 30. Original dock, guest, altar and bell sockets remain. The organ is near (-3.4,18.9). Rear doors open into a sheltered cloister toward the ossuary. Churchyard.FloorHeight returns the floor elevation under the crypt ramps. The 6.5 m approach starts at Z=27 and descends by 3.25 m. The chamber at (0,37) has a second stair to Z=47. Stay in the central aisle along X=0. Crypt ramps, floors and major obstacles use BoxColliders.

New east and west family plots are at X=±12 and X=±22 with Z=7 and at X=±22 with Z=-7. East mausoleum (30,15), the Grove shrine (12,39), the market well approach (0,-30) and the bridge (0,-40) support visits. Four signed through-buildings on Z=-22 are the office (X=-30), morgue (-21), workshop (+21) and tavern (+30). Side streets run along Z=0 and ±10.5. Decorative cottages are closed. The church upper tower and balcony are architectural scenery. Small ornaments may be traversable. The walls, water, railings, stairs, house doors and trees still require a player walkthrough.

## Data and checks

Midnight.bytes stores little-endian lamp count and xyz triples, collision count and xyz plus size sextuples, mesh count, then individual vertex counts and triangle streams. Counts are Int32, coordinates are Float32. Each vertex contains 3D world coordinates and four colour bytes. Alpha distinguishes ordinary, animated and emissive surfaces. Blender audit bounds use Blender XYZ. The loader splits renderers by district for culling. Nearby hero lanterns are evaluated analytically. Additional districts share a baked illumination field generated when the scene loads.

Headless Blender export and Python validation passed for 194,889 triangles, 340 generated obstacles plus Unity's floor and chapel colliders, 88 lamps, nine plot clearances and nine stop clearances. The script samples main carriageway clearances against exported obstacles. It does not launch Unity or validate AI or human traversal.

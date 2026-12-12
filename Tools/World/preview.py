"""Blender look development view only. Does not alter the .blend or game."""
import bpy, struct, sys
overview="--overview" in sys.argv
from mathutils import Vector
from pathlib import Path
here = Path(__file__).resolve().parent
bpy.ops.wm.open_mainfile(filepath=str(here/"Midnight.blend"))
scene = bpy.context.scene
scene.render.engine="CYCLES"
scene.cycles.samples=4 if overview else 5
scene.cycles.max_bounces=1
scene.cycles.use_denoising=True
scene.render.resolution_x=1600 if overview else 1056
scene.render.resolution_y=1216 if overview else 594
scene.render.resolution_percentage=100
scene.world = bpy.data.worlds.new("Twilight")
scene.world.color=(.081,.165,.35)
for mat in bpy.data.materials:
    if not mat.name.endswith("!"): continue
    mat.use_nodes=True
    shader=next(s for s in mat.node_tree.nodes if s.type=="BSDF_PRINCIPLED")
    shader.inputs["Emission Color"].default_value=mat.diffuse_color
    shader.inputs["Emission Strength"].default_value=3
def light(kind,pos,color,energy):
    bpy.ops.object.light_add(type=kind,location=pos)
    l=bpy.context.object
    l.data.color=color
    l.data.energy=energy
    if kind=="POINT": l.data.shadow_soft_size=.47
    else: l.rotation_euler=Vector((-.6,.46,-.8)).to_track_quat('-Z','Y').to_euler()
light("SUN",(0,0,15),(.44,.64,1),2)
with (here.parents[1]/"Assets/_TheLastFuneral/World/Resources/Midnight.bytes").open('rb') as f:
    for _ in range(struct.unpack("<i",f.read(4))[0]):
        x,y,z=struct.unpack("<3f",f.read(12))
        light("POINT",(-x,z,y+.2),(1,.46,.16),(520 if overview else 72) if y<1 else (740 if overview else 210))
bpy.ops.object.camera_add(location=(19,-88,109) if overview else (3,-12.5,2.4))
cam=scene.camera=bpy.context.object
cam.data.lens=19
cam.rotation_euler=(Vector((0,14,7))-cam.location).to_track_quat('-Z','Y').to_euler()
if overview:
    cam.data.type="ORTHO"
    cam.data.ortho_scale=134
    cam.rotation_euler=(Vector((0,0,1.4))-cam.location).to_track_quat('-Z','Y').to_euler()
    scene.view_settings.exposure=.62
    scene.cycles.max_bounces=2
scene.render.filepath=str(here/("RiverhillOverview.jpg" if overview else "BlenderPreview.jpg"))
scene.render.image_settings.file_format='JPEG'
scene.render.image_settings.quality=92
bpy.ops.render.render(write_still=True)

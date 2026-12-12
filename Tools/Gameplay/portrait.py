"""Render the four player models in Cast.blend. Does not change skin export geometry."""
studio=[]
def aged(m,i):
    m.use_nodes=True
    nodes=m.node_tree.nodes;connect=m.node_tree.links.new
    surface=next(n for n in nodes if n.type=='BSDF_PRINCIPLED')
    rgb=tuple((b/255)**2.2 for b in bytes.fromhex(palette[i]))
    metal=i>=56
    surface.inputs['Metallic'].default_value=.69 if metal else .0
    surface.inputs['Roughness'].default_value=.32 if metal else .71
    if not metal:surface.inputs['Sheen Weight'].default_value=.11
    coords=nodes.new('ShaderNodeTexCoord');coords.location=(-970,140)
    tex=nodes.new('ShaderNodeTexNoise');tex.location=(-740,140)
    tex.inputs['Scale'].default_value=32
    tex.inputs['Detail'].default_value=4
    tex.inputs['Roughness'].default_value=.73
    connect(coords.outputs['Object'],tex.inputs['Vector'])
    patina=nodes.new('ShaderNodeValToRGB');patina.location=(-490,240)
    for stop,t,k in zip(patina.color_ramp.elements,[.34,.675],[.46,1.3]):
        stop.position=t;stop.color=(*[a*k for a in rgb],1.)
    connect(tex.outputs['Fac'],patina.inputs[0])
    connect(patina.outputs[0],surface.inputs['Base Color'])
    bump=nodes.new('ShaderNodeBump');bump.location=(-415,-26)
    bump.inputs['Strength'].default_value=.29
    bump.inputs['Distance'].default_value=.003
    connect(tex.outputs['Fac'],bump.inputs['Height'])
    connect(bump.outputs['Normal'],surface.inputs['Normal'])
for i,mat in enumerate(materials[:61]):aged(mat,i)
glass=next(n for n in materials[62].node_tree.nodes if n.type=='BSDF_PRINCIPLED')
glass.inputs['Base Color'].default_value=(.87,.26,.021,1)
glass.inputs['Emission Color'].default_value=(1,.38,.057,1)
glass.inputs['Emission Strength'].default_value=4.2
scene.render.engine='CYCLES'
scene.cycles.samples=10
scene.render.resolution_x=1800;scene.render.resolution_y=961;scene.render.resolution_percentage=100
scene.world=bpy.data.worlds.new('Smoke');scene.world.color=(.058,.068,.096)
scene.view_settings.look='AgX - Medium High Contrast'
scene.render.filepath='//Lamplighters.png'
bpy.ops.object.camera_add(location=(0,-10.3,1.39))
cam=bpy.context.object;studio.append(cam)
cam.data.type='ORTHO';cam.data.ortho_scale=4.4
cam.rotation_euler=(V((0,0,1.025))-cam.location).to_track_quat('-Z','Y').to_euler()
scene.camera=cam
# A sweep keeps the studio horizon just behind the boots.
path=[(-9,0),(0,0),(.9,0),(1.2,.04),(1.48,.2),(1.64,.54),(1.67,3.4)]
sweep=bpy.data.meshes.new('Sweep')
sweep.from_pydata([(x,y,z) for y,z in path for x in [-6,6]],[],
    [(2*i,2*i+1,2*i+3,2*i+2) for i in range(len(path)-1)])
for poly in sweep.polygons:poly.use_smooth=True
sweep.update()
floor=bpy.data.objects.new('Studio floor',sweep);bpy.context.collection.objects.link(floor);studio.append(floor)
mat=bpy.data.materials.new('Smoke');mat.diffuse_color=(.066,.082,.113,1)
sweep.materials.append(mat)
for pos,col,power,aim in [((-3,-4,5),(1,.78,.58),420,(0,0,1)),
    ((3.7,-1.7,4),(.67,.8,1),250,(0,0,1)),((.4,1.1,3.2),(.71,.795,1),390,(0,0,1))]:
    bpy.ops.object.light_add(type='AREA',location=pos)
    l=bpy.context.object;l.data.color=col;l.data.energy=power;l.data.size=3.7
    l.rotation_euler=(V(aim)-l.location).to_track_quat('-Z','Y').to_euler()
    studio.append(l)
for i,r in enumerate(rigs):
    if i>=4:
        r.location=((i-4)%5*1.13-2.26,4+(i-4)//5*2.6,0)
        for child in r.children:child.hide_render=True
        continue
    r.location=((i-1.5)*1.04,0,0)
    r.rotation_euler.z=[.19,.12,-.14,-.23][i]
    def pose(label,a,b,c):
        q=Euler([v*pi/180 for v in (a,b,c)],'XYZ').to_quaternion()
        bone=r.pose.bones[label];bone.rotation_mode='QUATERNION'
        bone.rotation_quaternion=(q.w,q.x,-q.z,q.y)
    pose("Head",[-2,4,1,2][i],[2,-13,2,7][i],[-2,0,3,-1][i])
    pose("Spine",1,3-i*2,0)
    for side,label in ((-1,"L"),(1,"R")):
        pose("Arm"+label,3 if side>0 else 9,0,side*(4 if i!=2 else 7))
        pose("Forearm"+label,-9-side*4-(i==0)*10,0,-side*5)
        pose("Thigh"+label,side*3,side*8,side*[2,6,7,4][i])
        pose("Foot"+label,-side*3,0,-side*[2,6,7,4][i])
    bpy.ops.object.light_add(type='POINT',location=(r.location.x,-.185,r.pose.bones['Head'].head.z+.15))
    l=bpy.context.object;studio.append(l)
    l.data.color=(1,.36,.06);l.data.energy=3.5;l.data.shadow_soft_size=.18
# Leave the studio view ready to inspect on opening the source.
bpy.ops.object.select_all(action='DESELECT')
bpy.context.view_layer.objects.active=rigs[0]
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        area.spaces.active.region_3d.view_perspective='CAMERA'
        area.spaces.active.overlay.show_overlays=False
        area.spaces.active.shading.color_type='MATERIAL'
        area.spaces.active.shading.show_cavity=True

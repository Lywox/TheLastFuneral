"""Serialize static Blender meshes and configured Unity prefabs as native text assets."""
from hashlib import sha256
from struct import pack


HEADER = '%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n'
FIELDS = '''  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
'''


def asset_guid(path):
    return sha256(f'TheLastFuneral/World/InteractiveProps/{path}'.encode()).hexdigest()[:32]


def number(value):
    return f'{value:.7g}' if abs(value)>1e-9 else '0'


def vector(values, fields='xyz'):
    return '{' + ', '.join(f'{axis}: {number(value)}' for axis,value in zip(fields,values)) + '}'


def reference(local_id, path, kind=2):
    return '{fileID: %d, guid: %s, type: %d}' % (local_id,asset_guid(path),kind)


def local(local_id):
    return '{fileID: %d}' % local_id


def document(kind, local_id, name, fields):
    return f'--- !u!{kind} &{local_id}\n{name}:\n{FIELDS}{fields}'


def write(folder, path, content, importer, main_id=None, directory=False):
    target=folder/path
    if directory:
        target.mkdir(parents=True,exist_ok=True)
    else:
        yaml = '\n'.join(line.rstrip() for line in (HEADER + content).splitlines()) + '\n'
        target.write_text(yaml, encoding='utf-8', newline='\n')
    meta=f'fileFormatVersion: 2\nguid: {asset_guid(path)}\n'
    if directory:
        meta+='folderAsset: yes\n'
    meta+=f'{importer}:\n  externalObjects: {{}}\n'
    if main_id is not None:
        meta+=f'  mainObjectFileID: {main_id}\n'
    meta+='  userData:\n  assetBundleName:\n  assetBundleVariant:\n'
    target.with_name(target.name+'.meta').write_text(meta,encoding='utf-8',newline='\n')


def aabb(points, indent):
    low=tuple(map(min,zip(*points)))
    high=tuple(map(max,zip(*points)))
    return (f'{indent}m_Center: {vector((a+b)/2 for a,b in zip(low,high))}\n'
            f'{indent}m_Extent: {vector((b-a)/2 for a,b in zip(low,high))}\n')


def unity_xyz(point):
    x,y,z=point
    return x,z,-y


def mesh_document(name,obj,slots):
    mesh=obj.data
    positions=[unity_xyz(v.co) for v in mesh.vertices]
    vertices=[]
    lookup={}
    indices=[]
    submeshes=[]
    # Unity renders clockwise triangles. Normals point outward in both coordinate systems.
    for slot in range(len(slots)):
        start_index=len(indices)
        for triangle in mesh.loop_triangles:
            if triangle.material_index!=slot:
                continue
            normal=unity_xyz(triangle.normal)
            for vertex_id in reversed(triangle.vertices):
                vertex=positions[vertex_id]+normal
                if vertex not in lookup:
                    lookup[vertex]=len(vertices)
                    vertices.append(vertex)
                indices.append(lookup[vertex])
        subset=indices[start_index:]
        submeshes.append(f'''  - serializedVersion: 2
    firstByte: {start_index*2}
    indexCount: {len(subset)}
    topology: 0
    baseVertex: 0
    firstVertex: {min(subset)}
    vertexCount: {max(subset)-min(subset)+1}
    localAABB:
'''+aabb([vertices[i][:3] for i in subset],'      '))
    if len(vertices)>=65536:
        raise ValueError(f'{name} exceeds 16-bit indices')
    if any(t.area<1e-10 for t in mesh.loop_triangles):
        raise ValueError(f'{name} has a degenerate triangle')
    vertex_data=b''.join(pack('<6f',*vertex) for vertex in vertices)
    channels=''.join(f'    - stream: 0\n      offset: {12 if i==1 else 0}\n      format: 0\n      dimension: {3 if i<2 else 0}\n' for i in range(14))
    compressed=''
    for channel in ('Vertices','UV','Normals','Tangents','Weights','NormalSigns','TangentSigns','FloatColors','BoneIndices','Triangles'):
        compressed+=f'    m_{channel}:\n      m_NumItems: 0\n'
        if channel in ('Vertices','UV','Normals','Tangents','FloatColors'):
            compressed+='      m_Range: 0\n      m_Start: 0\n'
        compressed+='      m_Data: \n      m_BitSize: 0\n'
    fields=f'''  m_Name: {name}
  serializedVersion: 10
  m_SubMeshes:
{''.join(submeshes)}  m_Shapes:
    vertices: []
    shapes: []
    channels: []
    fullWeights: []
  m_BindPose: []
  m_BoneNameHashes:
  m_RootBoneNameHash: 0
  m_BonesAABB: []
  m_VariableBoneCountWeights:
    m_Data:
  m_MeshCompression: 0
  m_IsReadable: 0
  m_KeepVertices: 0
  m_KeepIndices: 0
  m_IndexFormat: 0
  m_IndexBuffer: {pack(f'<{len(indices)}H',*indices).hex()}
  m_VertexData:
    serializedVersion: 3
    m_VertexCount: {len(vertices)}
    m_Channels:
{channels}    m_DataSize: {len(vertex_data)}
    _typelessdata: {vertex_data.hex()}
  m_CompressedMesh:
{compressed}    m_UVInfo: 0
  m_LocalAABB:
{aabb(positions,'    ')}  m_MeshUsageFlags: 0
  m_BakedConvexCollisionMesh:
  m_BakedTriangleCollisionMesh:
  m_MeshMetrics[0]: 1
  m_MeshMetrics[1]: 1
  m_MeshOptimizationFlags: 1
  m_StreamData:
    serializedVersion: 2
    offset: 0
    size: 0
    path:
'''
    return document(43,4300000,'Mesh',fields)


def material_document(name,color,metal,roughness):
    rgb=tuple(int(color[i:i+2],16)/255 for i in (0,2,4))
    glow={'Amber':.85,'Flame':2.0}.get(name,0)
    return document(21,2100000,'Material',f'''  serializedVersion: 8
  m_Name: {name}
  m_Shader: {{fileID: 4800000, guid: 933532a4fcc9baf4fa0491de14d08ed7, type: 3}}
  m_Parent: {{fileID: 0}}
  m_ModifiedSerializedProperties: 0
  m_ValidKeywords: {'[_EMISSION]' if glow else '[]'}
  m_InvalidKeywords: []
  m_LightmapFlags: {0 if glow else 4}
  m_EnableInstancingVariants: 0
  m_DoubleSidedGI: 0
  m_CustomRenderQueue: -1
  stringTagMap:
    RenderType: Opaque
  disabledShaderPasses: []
  m_LockedProperties:
  m_SavedProperties:
    serializedVersion: 3
    m_TexEnvs: []
    m_Ints: []
    m_Floats:
    - _Cull: 2
    - _DstBlend: 0
    - _DstBlendAlpha: 0
    - _Metallic: {number(metal)}
    - _ReceiveShadows: 1
    - _Smoothness: {number(1-roughness)}
    - _SrcBlend: 1
    - _SrcBlendAlpha: 1
    - _Surface: 0
    - _WorkflowMode: 1
    - _ZWrite: 1
    m_Colors:
    - _BaseColor: {vector((*rgb,1),'rgba')}
    - _Color: {vector((*rgb,1),'rgba')}
    - _EmissionColor: {vector((*(n*glow for n in rgb),1),'rgba')}
  m_BuildTextureStacks: []
  m_AllowLocking: 1
''')


class Prefab:
    def __init__(self):
        self.next_id=100000
        self.nodes=[]

    def node(self,name,position=(0,0,0),parent=None,prop=None,slots=None,colliders=()):
        node={'id':self.next_id,'name':name,'position':position,'parent':parent,'children':[],
              'prop':prop,'slots':slots,'colliders':colliders}
        self.next_id+=100
        self.nodes.append(node)
        if parent:
            parent['children'].append(node)
        return node

    def prop(self,prop,slots,position=(0,0,0),parent=None,name=None,colliders=None):
        node=self.node(name or prop.name,position,parent,prop.name,slots,
                       prop.colliders if colliders is None else colliders)
        if prop.markers:
            markers=self.node('Markers',parent=node)
            for marker,point in prop.markers.items():
                self.node(marker,point,markers)
        return node

    def serialize(self):
        return ''.join(self.serialize_node(node) for node in self.nodes)

    def serialize_node(self,node):
        local_id=node['id']
        colliders=node['colliders']
        components=[local_id+1]
        if node['prop']:
            components.extend((local_id+2,local_id+3))
        components.extend(local_id+4+i for i in range(len(colliders)))
        component_list=''.join(f'  - component: {local(i)}\n' for i in components)
        contents=document(1,local_id,'GameObject',f'''  serializedVersion: 6
  m_Component:
{component_list}  m_Layer: 0
  m_Name: {node['name']}
  m_TagString: Untagged
  m_Icon: {{fileID: 0}}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
''')
        owner=f'  m_GameObject: {local(local_id)}\n'
        children='\n'+''.join(f"  - {local(child['id']+1)}\n" for child in node['children']) if node['children'] else ' []\n'
        parent=node['parent']
        contents+=document(4,local_id+1,'Transform',owner+f'''  serializedVersion: 2
  m_LocalRotation: {{x: 0, y: 0, z: 0, w: 1}}
  m_LocalPosition: {vector(node['position'])}
  m_LocalScale: {{x: 1, y: 1, z: 1}}
  m_ConstrainProportionsScale: 0
  m_Children:{children}  m_Father: {local(parent['id']+1 if parent else 0)}
  m_LocalEulerAnglesHint: {{x: 0, y: 0, z: 0}}
''')
        if mesh:=node['prop']:
            contents+=document(33,local_id+2,'MeshFilter',owner+f'  m_Mesh: {reference(4300000,f"Meshes/{mesh}.asset")}\n')
            materials=''.join(f'  - {reference(2100000,f"Materials/{name}.mat")}\n' for name in node['slots'])
            contents+=document(23,local_id+3,'MeshRenderer',owner+f'''  m_Enabled: 1
  m_CastShadows: 1
  m_ReceiveShadows: 1
  m_DynamicOccludee: 1
  m_MotionVectors: 1
  m_LightProbeUsage: 1
  m_ReflectionProbeUsage: 1
  m_RayTracingMode: 2
  m_RayTracingAccelStructBuildFlags: 1
  m_SmallMeshCulling: 1
  m_ForceMeshLod: -1
  m_RenderingLayerMask: 1
  m_RendererPriority: 0
  m_Materials:
{materials}  m_StaticBatchInfo:
    firstSubMesh: 0
    subMeshCount: 0
  m_StaticBatchRoot: {{fileID: 0}}
  m_ProbeAnchor: {{fileID: 0}}
  m_LightProbeVolumeOverride: {{fileID: 0}}
  m_ScaleInLightmap: 1
  m_ReceiveGI: 1
  m_PreserveUVs: 0
  m_StitchLightmapSeams: 1
  m_SelectedEditorRenderState: 3
  m_MinimumChartSize: 4
  m_AutoUVMaxDistance: 0.5
  m_AutoUVMaxAngle: 89
  m_SortingLayerID: 0
  m_SortingLayer: 0
  m_SortingOrder: 0
  m_AdditionalVertexStreams: {{fileID: 0}}
''')
        for i,(center,size,trigger) in enumerate(colliders):
            contents+=document(65,local_id+4+i,'BoxCollider',owner+f'''  m_Material: {{fileID: 0}}
  m_IncludeLayers:
    serializedVersion: 2
    m_Bits: 0
  m_ExcludeLayers:
    serializedVersion: 2
    m_Bits: 0
  m_LayerOverridePriority: 0
  m_IsTrigger: {int(trigger)}
  m_ProvidesContacts: 0
  m_Enabled: 1
  serializedVersion: 3
  m_Size: {vector(size)}
  m_Center: {vector(center)}
''')
        return contents


def write_assets(root,finishes,model,assembly):
    world=root/'Assets/_TheLastFuneral/World'
    folder='InteractiveProps'
    write(world,folder,None,'DefaultImporter',directory=True)
    folder=world/folder
    for name in ('Materials','Meshes','Prefabs'):
        write(folder,name,None,'DefaultImporter',directory=True)
    for name,settings in finishes.items():
        write(folder,f'Materials/{name}.mat',material_document(name,*settings),'NativeFormatImporter',2100000)
    for prop,obj,slots in model:
        write(folder,f'Meshes/{prop.name}.asset',mesh_document(prop.name,obj,slots),'NativeFormatImporter',4300000)
        standalone=Prefab()
        standalone.prop(prop,slots)
        write(folder,f'Prefabs/{prop.name}.prefab',standalone.serialize(),'PrefabImporter')
    records={prop.name:(prop,slots) for prop,_,slots in model}
    coffin=Prefab()
    # One shell collider matches the lead's existing NGO actor, expressed from this ground pivot.
    body=coffin.prop(*records['CoffinBody'],name='Coffin',colliders=[((0,.33,0),(.96,.66,2.05),False)])
    for name,position in assembly.items():
        coffin.prop(*records[name],position=position,parent=body,colliders=[])
    write(folder,'Prefabs/Coffin.prefab',coffin.serialize(),'PrefabImporter')

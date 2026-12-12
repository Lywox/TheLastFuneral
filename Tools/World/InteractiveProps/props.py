"""Build the original props in Blender. Coordinates here are Unity XYZ, in metres."""
import os
import sys
from dataclasses import dataclass, field
from math import cos, sin, tau
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))

import bpy
from mathutils import Vector

from unity_assets import write_assets


# Display colours are sRGB. Roughness is converted to smoothness for URP.
FINISHES = {
    'DarkOak': ('4A292A', 0, .77), 'OakEdge': ('88553E', 0, .64),
    'Walnut': ('342427', 0, .78), 'Brass': ('B4854E', .63, .48),
    'Iron': ('525B66', .67, .63), 'Velvet': ('572642', 0, .88),
    'Stone': ('747D83', 0, .85), 'StoneTrim': ('969A9A', 0, .77),
    'Moss': ('475743', 0, .94), 'Earth': ('5D463C', 0, .94),
    'EarthDark': ('3C302E', 0, .97), 'Cord': ('B6A180', 0, .90),
    'SeaGlass': ('426E68', .20, .22), 'Wax': ('E5D5AD', 0, .56),
    'Paper': ('D4B68F', 0, .85), 'Amber': ('FFB45C', 0, .50),
    'Flame': ('FFE8A8', 0, .43),
}


def blender_xyz(point):
    x, y, z = point
    return x, -z, y


@dataclass
class Prop:
    name: str
    markers: dict
    colliders: list
    vertices: list = field(default_factory=list)
    faces: list = field(default_factory=list)
    finishes: list = field(default_factory=list)

    def shape(self, vertices, faces, finish):
        offset = len(self.vertices)
        self.vertices.extend(blender_xyz(p) for p in vertices)
        self.faces.extend(tuple(offset + i for i in face) for face in faces)
        self.finishes.extend([finish] * len(faces))

    def rings(self, rings, finish, capped=True):
        count = len(rings[0])
        faces = [(i+j*count, (i+1)%count+j*count,
                  (i+1)%count+(j+1)*count, i+(j+1)*count)
                 for j in range(len(rings)-1) for i in range(count)]
        if capped:
            faces += [tuple(reversed(range(count))), tuple(range(len(rings)*count-count, len(rings)*count))]
        self.shape([p for ring in rings for p in ring], faces, finish)

    def profile(self, layers, finish, outline=None, position=(0, 0, 0), sides=16, capped=True):
        if outline is None:
            outline = [(cos(i*tau/sides), -sin(i*tau/sides)) for i in range(sides)]
        x, y, z = position
        self.rings([[(x+a*w, y+h, z+b*d) for a, b in outline] for h, w, d in layers], finish, capped)

    def box(self, center, size, finish, bevel=.018):
        x, y, z = (n/2 for n in size)
        b = min(bevel, x*.42, y*.42, z*.42)
        edge = 1-min(.22, b/min(x,z))
        outline = [(1,-edge),(edge,-1),(-edge,-1),(-1,-edge),(-1,edge),(-edge,1),(edge,1),(1,edge)]
        self.profile([(-y,x-b,z-b),(-y+b,x,z),(y-b,x,z),(y,x-b,z-b)], finish, outline, center)

    def rod(self, start, end, radius, finish, end_radius=None, sides=8):
        start, end = Vector(start), Vector(end)
        axis = (end - start).normalized()
        reference = Vector((0,1,0) if abs(axis.y)<.91 else (0,0,1))
        u = reference.cross(axis).normalized()
        v = axis.cross(u)
        ring = [cos(i*tau/sides)*u + sin(i*tau/sides)*v for i in range(sides)]
        self.rings([[a+r*p for p in ring] for a,r in ((start,radius),(end,end_radius or radius))], finish)

    def loop(self, points, radius, finish, sides=6):
        points = list(map(Vector, points))
        count = len(points)
        rings = []
        for i, point in enumerate(points):
            tangent = (points[(i+1)%count]-points[i-1]).normalized()
            ref = Vector((0,0,1))
            u = ref.cross(tangent).normalized()
            v = tangent.cross(u)
            rings.append([point + radius*(cos(j*tau/sides)*u+sin(j*tau/sides)*v) for j in range(sides)])
        self.rings(rings + [rings[0]], finish, capped=False)

    def mesh(self):
        mesh = bpy.data.meshes.new(self.name)
        mesh.from_pydata(self.vertices, [], self.faces)
        if mesh.validate():
            raise ValueError(f'Invalid geometry in {self.name}')
        obj = bpy.data.objects.new(self.name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        slots = list(dict.fromkeys(self.finishes))
        for name in slots:
            mesh.materials.append(bpy.data.materials[name])
        for poly, name in zip(mesh.polygons, self.finishes):
            poly.material_index = slots.index(name)
        mesh.calc_loop_triangles()
        return obj, slots


def solid(center, size):
    return center, size, False


def sensor(center, size):
    return center, size, True


# The wide shoulder sits toward +Z. The ends stay within the 2.05 m carry length.
COFFIN = [(1,.31),(.76,-.40),(.60,-1),(-.60,-1),(-.76,-.40),(-1,.31),(-.74,.94),(-.63,1),(.63,1),(.74,.94)]
LID = (.43, .438, 0)
FRONT = (0, .209, .98)
REAR = (0, .209, -.98)


def coffin_body():
    p = Prop('CoffinBody', {'LidSocket': LID, 'FrontHandleSocket': FRONT, 'RearHandleSocket': REAR,
                           'CarryCenter': (0,.33,0), 'BlessTarget': (0,.59,0)},
             [solid((0,.22,0),(.88,.44,1.97))])
    p.profile([(0,.405,.955),(.035,.44,.986),(.085,.445,.99),(.112,.416,.98)], 'Walnut', COFFIN)
    p.profile([(.09,.422,.98),(.12,.438,.987),(.387,.464,.998),(.406,.467,1.002),
               (.436,.468,1.003),(.436,.407,.941),(.399,.403,.935),(.126,.36,.908),(.102,.350,.900)],
              'DarkOak', COFFIN, capped=False)
    p.profile([(.100,.349,.899),(.123,.368,.916),(.135,.368,.916)], 'Velvet', COFFIN)
    for y, width, depth in ((.116,.443,.996),(.389,.469,1.004),(.425,.471,1.006)):
        p.profile([(y,width-.006,depth-.005),(y+.012,width,depth),(y+.022,width-.005,depth-.003)],
                  'OakEdge', COFFIN, capped=False)
    for side in (-1,1):
        for z,x in ((-.64,.286),(-.26,.362),(.31,.455),(.71,.385)):
            p.rod((side*x,.145,z),(side*(x+.021),.365,z),.006,'OakEdge',sides=5)
        for z in (-.79,.78):
            p.box((side*(.303 if z<0 else .36),.392,z),(.044,.06,.093),'Brass')
    return p


def coffin_lid():
    p = Prop('CoffinLid', {'LidLatch': (-.865,.072,0), 'BlessFX': (-.43,.16,.19)},
             [solid((-.43,.05,0),(.91,.10,2.01))])
    pos = (-.43,0,0)
    p.profile([(0,.469,1.009),(.022,.480,1.018),(.053,.477,1.016),(.077,.444,.991)], 'DarkOak', COFFIN, pos)
    p.profile([(.039,.481,1.019),(.049,.481,1.019),(.056,.477,1.014)], 'Brass', COFFIN, pos, capped=False)
    p.profile([(.076,.408,.933),(.10,.384,.903),(.126,.336,.876),(.137,.326,.85)], 'OakEdge', COFFIN, pos)
    p.profile([(.134,.292,.812),(.145,.265,.769)], 'DarkOak', COFFIN, pos)
    for x in (-.17,-.085,.085,.17):
        p.box((x-.43,.144,-.065),(.009,.008,1.09),'Walnut',.002)
    p.box((-.43,.153,.18),(.24,.024,.27),'Brass')
    p.box((-.43,.167,.18),(.184,.012,.21),'Walnut',.009)
    p.box((-.43,.177,.18),(.028,.014,.133),'Brass',.003)
    p.box((-.43,.177,.203),(.103,.014,.025),'Brass',.003)
    return p


def handle(name, direction):
    p = Prop(name, {'Grip': (0,-.028,direction*.083)},
             [sensor((0,-.023,direction*.055),(.30,.13,.15))])
    for x in (-.112,.112):
        p.box((x,0,direction*.022),(.086,.118,.042),'Iron')
        p.rod((x,0,direction*.039),(x,0,direction*.065),.025,'Brass')
    points = [(.112,.015,.055),(.137,-.025,.071),(.120,-.066,.094),(.08,-.077,.102),(-.08,-.077,.102),
              (-.120,-.066,.094),(-.137,-.025,.071),(-.112,.015,.055),(-.067,.008,.072),(.067,.008,.072)]
    p.loop([(x,y,direction*z) for x,y,z in points],.014,'Brass',8)
    return p


def shovel():
    p = Prop('Shovel', {'Grip': (0,0,0), 'SupportGrip': (0,-.35,0), 'BladeTip': (0,-1.065,0)},
             [solid((0,-.24,0),(.078,.99,.075)), solid((0,-.906,0),(.257,.31,.069))])
    p.rod((0,-.8,0),(0,.212,0),.027,'OakEdge',.032)
    p.rod((0,-.814,0),(0,-.634,0),.049,'Iron',.031)
    d = [(0,.179,0),(.057,.253,0),(.078,.325,0),(-.078,.325,0),(-.057,.253,0)]
    p.loop(d,.024,'Iron',8)
    p.rod((-.073,.325,0),(.073,.325,0),.028,'DarkOak')
    blade = [(-.074,-.78),(.077,-.78),(.129,-.835),(.116,-.954),(.081,-1.014),(0,-1.064),(-.081,-1.014),(-.116,-.954),(-.129,-.835)]
    n=len(blade)
    p.shape([(x,y,z+(abs(x)*.20)) for z in (-.022,.022) for x,y in blade],
            [tuple(range(n)),tuple(reversed(range(n,n*2)))]+[(i,i+n,(i+1)%n+n,(i+1)%n) for i in range(n)],'Iron')
    p.rod((0,-1.015,-.022),(0,-.768,-.035),.017,'StoneTrim',.028)
    return p


def catching_net():
    p = Prop('CatchingNet', {'Grip': (0,0,0), 'SupportGrip': (0,.35,0), 'NetCenter': (0,1.02,.02)},
             [solid((0,.088,0),(.072,1.25,.073)),sensor((0,1.03,.13),(.655,.77,.40))])
    p.rod((0,-.54,0),(0,.64,0),.028,'OakEdge',.019)
    p.rod((0,-.51,0),(0,.135,0),.032,'DarkOak',.024)
    p.rod((0,.53,0),(0,.665,0),.042,'Iron',.033)
    n = 20
    def ring(rx, ry, z, phase=0):
        return [(rx*cos(i*tau/n+phase),1.02+ry*sin(i*tau/n+phase),z) for i in range(n)]
    hoop = ring(.305,.38,.025)
    p.loop(hoop,.018,'OakEdge')
    contours = [hoop,ring(.251,.312,.13,tau/n/2),ring(.167,.214,.235),ring(.082,.105,.313,tau/n/2)]
    for j,(outer,inner) in enumerate(zip(contours,contours[1:])):
        for i in range(n):
            for offset in ((0,-1) if j%2==0 else (0,1)):
                p.rod(outer[i],inner[(i+offset)%n],.0046,'Cord',sides=4)
    for point in contours[-1]:
        p.rod(point,(0,1.02,.365),.0044,'Cord',sides=4)
    return p


def bottle():
    p = Prop('HolyWaterBottle', {'Grip': (0,.11,0), 'PourOrigin': (0,.272,0)},
             [solid((0,.13,0),(.177,.26,.139))])
    p.profile([(0,.068,.054),(.021,.087,.069),(.127,.087,.069),(.165,.071,.059),
               (.193,.033,.033),(.227,.032,.032),(.236,.043,.043),(.245,.041,.041)],'SeaGlass',sides=10)
    p.profile([(.239,.026,.026),(.26,.031,.031),(.274,.03,.03)],'OakEdge',sides=10)
    p.profile([(.037,.088,.070),(.134,.088,.070)],'Paper',sides=10,capped=False)
    p.box((0,.089,.071),(.022,.071,.007),'Velvet',.002)
    p.box((0,.097,.071),(.059,.017,.008),'Velvet',.002)
    p.profile([(.199,.036,.036),(.208,.036,.036)],'Brass',sides=10,capped=False)
    return p


def book():
    p = Prop('RitualBook', {'Grip': (-.125,.04,0), 'SpinePivot': (-.132,.041,0), 'ReadingFocus': (0,.089,.018)},
             [solid((0,.042,0),(.285,.084,.367))])
    p.box((0,.04,0),(.25,.048,.337),'Paper')
    for y in (.027,.039,.052):
        p.box((.12,y,0),(.012,.003,.312),'OakEdge',.001)
    for y in (.011,.072):
        p.box((0,y,0),(.284,.021,.368),'Velvet',.009)
    p.box((-.128,.041,0),(.042,.081,.367),'DarkOak')
    for x in (-.11,.108):
        for z in (-.151,.151):
            p.box((x,.083,z),(.046,.014,.049),'Brass',.007)
    p.box((0,.087,.025),(.024,.016,.136),'Brass',.005)
    p.box((0,.087,.052),(.085,.016,.026),'Brass',.005)
    p.box((.143,.044,-.016),(.025,.059,.057),'Brass',.006)
    return p


def bell():
    p = Prop('Bell', {'HangPoint': (0,0,0), 'ClapperPivot': (0,-.16,0),
                      'StrikePoint': (0,-.58,0), 'RopeSocket': (0,-.70,0), 'RingFX': (0,-.49,0)},
             [sensor((0,-.352,0),(.94,.73,.94))])
    radii = [(-.072,.13),(-.12,.185),(-.18,.257),(-.274,.302),(-.416,.347),(-.545,.411),
             (-.57,.456),(-.617,.47),(-.648,.454),(-.645,.410),(-.608,.398),(-.54,.368),
             (-.410,.306),(-.278,.267),(-.186,.218),(-.147,.115)]
    p.profile([(y,r,r) for y,r in reversed(radii)],'Brass',sides=28,capped=False)
    for y,r in ((-.498,.401),(-.564,.455),(-.619,.474),(-.178,.263)):
        p.profile([(y-.008,r-.006,r-.006),(y+.007,r,r)],'OakEdge',sides=28,capped=False)
    p.profile([(-.107,.134,.134),(-.084,.145,.145),(-.038,.123,.123)],'Iron',sides=18)
    p.loop([(cos(i*tau/14)*.076,-.057+sin(i*tau/14)*.049,0) for i in range(14)],.021,'Iron')
    p.rod((0,-.19,0),(0,-.633,0),.026,'Iron')
    p.profile([(-.705,.026,.026),(-.679,.061,.061),(-.642,.071,.071),(-.611,.045,.045)],'Iron',sides=14)
    return p


def candles():
    p = Prop('Candles', {'FlameLeft':(-.111,.249,.02),'FlameCenter':(.005,.327,.005),
                         'FlameRight':(.107,.198,-.045),'InteractionPoint':(0,.105,0)},
             [sensor((0,.155,0),(.386,.32,.214))])
    p.box((0,.017,0),(.365,.033,.197),'Brass')
    for x,z,h,r in ((-.111,.02,.232,.042),(.005,.005,.31,.048),(.107,-.045,.181,.034)):
        p.profile([(.029,r,r),(.062,r*1.14,r*1.14),(.073,r,r),(h-.014,r*.94,r*.94),(h,r*.84,r*.84)],
                  'Wax',position=(x,0,z),sides=12)
        p.rod((x+r*.80,h-.093,z+.014),(x+r*.83,h-.010,z+.014),.010,'Wax',.014,sides=6)
        p.rod((x,h, z),(x,h+.028,z),.005,'Walnut')
        p.profile([(h+.014,.009,.009),(h+.026,.015,.015),(h+.049,.009,.010),(h+.067,.002,.002)],
                  'Flame',position=(x,0,z),sides=8)
    return p


def altar():
    p = Prop('Altar', {'BookSocket':(0,1.039,.055),'CandlesLeftSocket':(-.55,1.039,.15),
                       'CandlesRightSocket':(.55,1.039,.15),'HolyWaterSocket':(.39,1.039,-.145),
                       'InteractFrom':(0,0,-.78)},
             [solid((0,.48,0),(1.45,.96,.69)),solid((0,.967,0),(1.76,.145,.83))])
    p.box((0,.074,0),(1.69,.148,.785),'StoneTrim',.058)
    p.box((0,.492,0),(1.42,.73,.618),'Stone',.043)
    p.box((0,.874,0),(1.55,.123,.704),'StoneTrim',.036)
    p.box((0,.973,0),(1.76,.132,.834),'Stone',.039)
    for x in (-.581,0,.581):
        p.box((x,.473,-.318),(.134,.713,.083),'StoneTrim',.024)
        p.box((x,.782,-.348),(.227,.103,.083),'Stone',.019)
    for x in (-.294,.294):
        p.box((x,.487,-.321),(.356,.515,.043),'Walnut',.025)
        p.box((x,.49,-.346),(.043,.297,.023),'Brass',.008)
        p.box((x,.528,-.346),(.19,.044,.023),'Brass',.008)
    p.box((0,1.033,.025),(.396,.011,.439),'Velvet',.005)
    p.box((0,.824,-.42),(.396,.34,.021),'Velvet',.009)
    p.box((0,.665,-.436),(.397,.025,.012),'Brass',.005)
    return p


def marker():
    p = Prop('GraveMarker', {'InscriptionFocus': (0,.55,-.115), 'GroundAnchor': (0,0,0)},
             [sensor((0,.43,0),(.58,.86,.28))])
    p.box((0,.06,0),(.584,.12,.275),'StoneTrim',.037)
    silhouette = [(-.236,.096),(.231,.096),(.221,.586),(.182,.701),(.093,.785),(-.025,.832),
                  (-.149,.768),(-.221,.672),(-.248,.56)]
    n=len(silhouette)
    p.shape([(x,y,z) for z in (-.098,.094) for x,y in silhouette],
            [tuple(reversed(range(n))),tuple(range(n,n*2))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)],'Stone')
    p.box((-.012,.591,-.103),(.042,.193,.025),'StoneTrim',.006)
    p.box((-.012,.607,-.110),(.133,.039,.026),'StoneTrim',.008)
    for y,w in ((.391,.237),(.342,.189),(.294,.151)):
        p.box((0,y,-.102),(w,.017,.017),'Iron',.004)
    for x,y,z,s in ((.214,.132,-.085,.088),(.16,.135,-.103,.06),(-.18,.172,-.093,.071),(-.244,.078,.104,.083)):
        p.box((x,y,z),(s,s*.52,s*.51),'Moss',.012)
    return p


def mound():
    p = Prop('DirtMound', {'GroundAnchor':(0,0,0),'DigPoint':(0,.235,0)},
             [sensor((0,.14,0),(1.24,.28,2.23))])
    outline = [(cos(i*tau/14)*(.95+.07*sin(i*5)), -sin(i*tau/14)*(.96+.08*cos(i*4))) for i in range(14)]
    p.profile([(-.012,.625,1.115),(.046,.57,1.015),(.155,.479,.881),(.252,.29,.69),(.267,.13,.45)],'Earth',outline)
    for i in range(19):
        a=i*2.399963
        s=.3+(i%6)*.11
        x,z = cos(a)*.49*s, sin(a)*.98*s
        y=.18-.077*s + .04*cos(i*3.4)
        radius=.047+(i%4)*.022
        p.profile([(0,radius,radius*.71),(.072+(i%3)*.012,radius*.42,radius*.43)],
                  'EarthDark' if i%3==0 else 'Earth',position=(x,y,z),sides=5)
    for x,z in ((.38,.65),(-.41,-.61),(.49,-.42),(-.34,.79)):
        p.box((x,.085,z),(.068,.043,.094),'Stone',.017)
    return p


def lantern():
    p = Prop('Lantern', {'GroundAnchor':(0,0,0),'HangPoint':(0,.595,0),'Grip':(0,.552,0),'LightOrigin':(0,.234,0)},
             [sensor((0,.277,0),(.366,.563,.366))])
    p.profile([(0,.14,.14),(.03,.166,.166),(.061,.166,.166),(.084,.134,.134)],'Iron',sides=8)
    p.profile([(.085,.112,.112),(.124,.122,.122),(.365,.122,.122),(.395,.109,.109)],'Amber',sides=8)
    for i in range(8):
        a=i*tau/8
        x,z=cos(a)*.135,sin(a)*.135
        p.rod((x,.062,z),(x,.407,z),.014,'Iron',.017,sides=6)
    p.profile([(.074,.143,.143),(.092,.148,.148)],'Brass',sides=8,capped=False)
    p.profile([(.370,.144,.144),(.393,.162,.162),(.418,.157,.157),(.497,.071,.071),(.512,.062,.062)],'Iron',sides=8)
    p.profile([(.454,.077,.077),(.525,.063,.063)],'Brass',sides=8,capped=False)
    p.loop([(cos(i*tau/16)*.071,.549+sin(i*tau/16)*.051,0) for i in range(16)],.013,'Iron',8)
    return p


def main():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    for name,(color,metal,roughness) in FINISHES.items():
        material=bpy.data.materials.new(name)
        rgb=tuple((int(color[i:i+2],16)/255)**2.2 for i in (0,2,4))
        material.diffuse_color=(*rgb,1)
        material.metallic=metal
        material.roughness=roughness
    props=[coffin_body(),coffin_lid(),handle('CoffinHandleFront',1),handle('CoffinHandleRear',-1),
           shovel(),catching_net(),bottle(),book(),bell(),candles(),altar(),marker(),mound(),lantern()]
    model=[(prop,*prop.mesh()) for prop in props]
    root=Path(__file__).resolve().parents[3]
    assembly={'CoffinLid':LID,'CoffinHandleFront':FRONT,'CoffinHandleRear':REAR}
    write_assets(root,FINISHES,model,assembly)
    if review := os.environ.get('FUNERAL_PROP_REVIEW_BLEND'):
        bpy.ops.wm.save_as_mainfile(filepath=review)


if __name__=='__main__':
    main()

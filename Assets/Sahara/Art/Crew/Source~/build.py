# Models the Sand Suckers cleaner and tools. All coordinates below are Unity-style: x right, y up, z forward.
import bpy, bmesh, math, sys, random
from mathutils import Vector, Matrix, noise
OUT = sys.argv[sys.argv.index('--') + 1]
bpy.ops.wm.read_factory_settings(use_empty=True)
random.seed(4)
B = lambda p: Vector((-p[0], -p[2], p[1]))          # Unity -> Blender (matches the FBX axis conversion)
COL = dict(denim=(.10,.24,.62), denimdark=(.06,.14,.38), thread=(1,.72,.2), shirt=(.93,.88,.74), stripe=(.80,.16,.13), skin=(.93,.60,.44), nose=(.90,.38,.30),
  hair=(.17,.08,.04), eyewhite=(.95,.95,.93), cap=(1,.68,.05), capdark=(.80,.48,.03), glove=(.98,.36,.56), glovein=(.80,.22,.42), boot=(.10,.11,.16), sole=(.95,.66,.10),
  brass=(.90,.62,.22), sack=(.70,.55,.36), rope=(.82,.68,.42), leather=(.36,.19,.10), white=(.94,.93,.89), black=(.035,.035,.04), darkgrey=(.14,.15,.17), chrome=(.80,.82,.85),
  red=(.82,.10,.08), pink=(.95,.38,.58), mint=(.38,.82,.66), yellow=(1,.70,.05), blue=(.10,.30,.80), cream=(.95,.88,.70), glass=(.75,.92,1), floral=(.86,.50,.56), tape=(.62,.64,.66),
  sand=(.85,.62,.38), wood=(.62,.40,.20), lamp=(1,.93,.65), mouth=(.30,.06,.06), tooth=(.98,.94,.80), green=(.42,.62,.42))
mats = {}
def mat(n):
    if n not in mats:
        m = bpy.data.materials.new(n); m.use_nodes = True; m.diffuse_color = (*COL[n], 1)
        b = m.node_tree.nodes.get('Principled BSDF')
        b.inputs['Base Color'].default_value = (*[c ** 2.2 for c in COL[n]], 1)
        b.inputs['Roughness'].default_value = .25 if n in ('eyewhite','glove','chrome','glass','red','boot','black') else .6
        b.inputs['Metallic'].default_value = 1 if n in ('brass','chrome') else 0
        mats[n] = m
    return mats[n]
parts = []
def finish(bm, m, bevel=0, seg=3, sub=0):
    me = bpy.data.meshes.new('p'); bm.normal_update(); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new('p', me); bpy.context.collection.objects.link(o); me.materials.append(mat(m))
    if bevel: d = o.modifiers.new('b','BEVEL'); d.width = bevel; d.segments = seg; d.limit_method = 'ANGLE'; d.angle_limit = math.radians(35)
    if sub: d = o.modifiers.new('s','SUBSURF'); d.levels = d.render_levels = sub
    apply(o); parts.append(o); return o
def apply(o):
    if not o.modifiers: return
    dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data = me
def rotm(e): return Matrix.Rotation(math.radians(e[1]),3,'Y') @ Matrix.Rotation(math.radians(e[0]),3,'X') @ Matrix.Rotation(math.radians(e[2]),3,'Z')
def place(bm, c, e=(0,0,0)):
    R = rotm(e)
    for v in bm.verts: v.co = B(R @ v.co + Vector(c))
    bm.normal_update()                                   # stale normals make recalc guess wrong after the mirroring above
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
def ell(c, s, m, e=(0,0,0), u=32, v=20):
    bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=u, v_segments=v, radius=.5)
    for w in bm.verts: w.co = Vector((w.co.x*s[0], w.co.z*s[1], w.co.y*s[2]))
    place(bm, c, e); return finish(bm, m)
def box(c, s, m, bevel=.01, e=(0,0,0), taper=1, sub=0):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1)
    for w in bm.verts:
        k = taper if w.co.z > 0 else 1
        w.co = Vector((w.co.x*s[0]*k, w.co.y*s[1]*k, w.co.z*s[2]))
    place(bm, c, e); return finish(bm, m, min(bevel, min(s)*.45), sub=sub)
def tube(pts, r, m, closed=False, res=12, smooth=True):
    """round tube through points; r is a number or a list"""
    P = [Vector(p) for p in pts]; R = r if isinstance(r, (list, tuple)) else [r]*len(P)
    if smooth and len(P) > 2:
        Q, S = [], []; n = len(P); last = n if closed else n-1
        for i in range(last):
            g = lambda k: P[k % n] if closed else P[max(0, min(n-1, k))]
            for k in range(6):
                t = k/6; a,b,c,d = g(i-1),g(i),g(i+1),g(i+2)
                Q.append(.5*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t**3)); S.append(R[i]*(1-t)+R[(i+1)%n]*t)
        if not closed: Q.append(P[-1]); S.append(R[-1])
        P, R = Q, S
    bm = bmesh.new(); rings = []; n = len(P); up = None
    for i,p in enumerate(P):
        d = (P[(i+1)%n]-P[i-1]) if closed else (P[min(n-1,i+1)]-P[max(0,i-1)]); d.normalize()
        if up is None: up = d.orthogonal().normalized()
        up = (up - d*up.dot(d)).normalized(); s = d.cross(up)
        rings.append([bm.verts.new(p + (up*math.cos(a)+s*math.sin(a))*R[i]) for a in [k*math.tau/res for k in range(res)]])
    for i in range(n if closed else n-1):
        a, b = rings[i], rings[(i+1)%n]
        for k in range(res): bm.faces.new((a[k],a[(k+1)%res],b[(k+1)%res],b[k]))
    if not closed: bm.faces.new(rings[0]); bm.faces.new(rings[-1])
    place(bm, (0,0,0)); return finish(bm, m)
def cyl(a, b, r1, r2, m, bevel=.006, res=36):
    a, b = Vector(a), Vector(b); d = (b-a); L = d.length; q = Vector((0,0,1)).rotation_difference(d.normalized())
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=res, radius1=r1, radius2=r2, depth=L)
    for v in bm.verts: v.co = q @ v.co + (a+b)/2
    place(bm, (0,0,0)); return finish(bm, m, bevel)
def ring(c, R, r, m, axis='y', sz=1, res=40):
    f = {'y': lambda a:(math.cos(a)*R,0,math.sin(a)*R*sz), 'z': lambda a:(math.cos(a)*R,math.sin(a)*R*sz,0), 'x': lambda a:(0,math.cos(a)*R,math.sin(a)*R*sz)}[axis]
    return tube([Vector(c)+Vector(f(k*math.tau/res)) for k in range(res)], r, m, closed=True, smooth=False)
def lathe(prof, m, c=(0,0,0), e=(0,0,0), res=48, sz=1):
    bm = bmesh.new(); rows = [[bm.verts.new((r*math.sin(a), y, r*math.cos(a)*sz)) for a in [k*math.tau/res for k in range(res)]] for r,y in prof]
    for a,b in zip(rows, rows[1:]):
        for k in range(res): bm.faces.new((a[k],a[(k+1)%res],b[(k+1)%res],b[k]))
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    place(bm, c, e); return finish(bm, m)
def blob(objs, m, vox=.012, it=6):
    """melt parts into one smooth organic shape"""
    for o in objs: parts.remove(o)
    o = joinobjs(objs); o.data.materials.clear(); o.data.materials.append(mat(m))
    d = o.modifiers.new('r','REMESH'); d.mode = 'VOXEL'; d.voxel_size = vox
    d = o.modifiers.new('s','SMOOTH'); d.iterations = it; d.factor = .6
    apply(o); o.data.materials.clear(); o.data.materials.append(mat(m))
    for f in o.data.polygons: f.material_index = 0
    parts.append(o); return o
def joinobjs(objs):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    if len(objs) > 1: bpy.ops.object.join()
    return bpy.context.view_layer.objects.active
def folds(o, amp, freq, stretch=(1,1,1)):
    for v in o.data.vertices:
        p = Vector((v.co.x*stretch[0], v.co.y*stretch[2], v.co.z*stretch[1]))*freq
        v.co += v.normal * (noise.noise(p) + .5*noise.noise(p*2.1)) * amp
def text(s, c, size, m, e=(0,0,0), depth=.004, bend=None):
    cu = bpy.data.curves.new('t','FONT'); cu.body = s; cu.size = size; cu.extrude = depth; cu.align_x = 'CENTER'; cu.align_y = 'CENTER'; cu.resolution_u = 3
    o = bpy.data.objects.new('t', cu); bpy.context.collection.objects.link(o); bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(o)
    bm = bmesh.new(); bm.from_mesh(me)
    for v in bm.verts:                                   # readable for someone looking at the front (+z)
        x,y,z = v.co; v.co = Vector((-x, y, z)) if bend is None else bend(-x, y, z)
    place(bm, c, e); return finish(bm, m)
def done(name, uv=.27, angle=40, off=None):
    global parts
    o = joinobjs(parts); parts = []; o.name = name; o.data.name = name
    if off: o.data.transform(Matrix.Translation(B(off)))
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.cube_project(cube_size=uv, correct_aspect=False); bpy.ops.object.mode_set(mode='OBJECT')
    o.data.polygons.foreach_set('use_smooth', [True]*len(o.data.polygons)); o.data.set_sharp_from_angle(angle=math.radians(angle))
    print('MODEL', name, len(o.data.polygons)); return o

# ------------------------------------------------------------------ body (origin 0.3 m above the ground)
def surf(a, y, off=0):
    t = max(-1, min(1, (y-.45)/.5)); k = math.sqrt(max(0, 1-t*t))**.9 * (1+.16*(.45-y))
    return Vector((math.sin(a)*(.475*k+off), y+off*t, math.cos(a)*(.43*k+off)))
def shell(y0, y1, off, m, rows=26, res=72, wob=0):
    pr = []; bm = bmesh.new(); rowsv = []
    for i in range(rows+1):
        y = y0+(y1-y0)*i/rows
        rowsv.append([bm.verts.new(surf(k*math.tau/res, y, off)) for k in range(res)])
    for a,b in zip(rowsv, rowsv[1:]):
        for k in range(res): bm.faces.new((a[k],a[(k+1)%res],b[(k+1)%res],b[k]))
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4); place(bm,(0,0,0)); o = finish(bm, m)
    if wob: folds(o, wob, 7, (1,.45,1))
    return o
def patch(a0, a1, y0, y1, off, thick, m, nx=14, ny=10, round_=.0):
    bm = bmesh.new(); g = []
    for o2 in (off, off+thick):
        g.append([[bm.verts.new(surf(a0+(a1-a0)*i/nx, y0+(y1-y0)*j/ny, o2)) for i in range(nx+1)] for j in range(ny+1)])
    for s in (0,1):
        for j in range(ny):
            for i in range(nx): bm.faces.new((g[s][j][i],g[s][j][i+1],g[s][j+1][i+1],g[s][j+1][i]))
    rim = [(0,i) for i in range(nx+1)]+[(j,nx) for j in range(1,ny+1)]+[(ny,i) for i in range(nx-1,-1,-1)]+[(j,0) for j in range(ny-1,0,-1)]
    for p,q in zip(rim, rim[1:]+rim[:1]): bm.faces.new((g[0][p[0]][p[1]],g[0][q[0]][q[1]],g[1][q[0]][q[1]],g[1][p[0]][p[1]]))
    place(bm,(0,0,0)); return finish(bm, m, .005, 2)
def seam(pts, off, m='thread', r=.0035, dash=True):
    P = [surf(a,y,off) for a,y in pts]
    if not dash: return tube(P, r, m, smooth=False, res=6)
    for a,b in zip(P[::2], P[1::2]): tube([a,b], r, m, smooth=False, res=6)
def path(a0,y0,a1,y1,n): return [(a0+(a1-a0)*i/n, y0+(y1-y0)*i/n) for i in range(n+1)]

shell(.05, .95, 0, 'shirt', wob=.004)
for i in range(6):                                         # knitted stripes on the shirt
    y = .60+.055*i; patch(0, math.tau, y, y+.024, .0045, .003, 'stripe', 72, 2)
shell(-.05, .60, .016, 'denim', wob=.012)
patch(0, math.tau, .565, .615, .020, .012, 'denimdark', 72, 3)                          # waistband
seam(path(0,.573,math.tau,.573,150), .034); seam(path(0,.607,math.tau,.607,150), .034)
patch(-.52,.52,.60,.815,.018,.014,'denim',18,10)                                         # bib
seam(path(-.49,.63,-.49,.80,22),.034); seam(path(.49,.63,.49,.80,22),.034); seam(path(-.49,.80,.49,.80,40),.034)
patch(-.27,.27,.625,.745,.034,.010,'denimdark',10,6)                                     # chest pocket
seam(path(-.25,.735,.25,.735,24),.046); seam(path(-.25,.635,.25,.635,24),.046)
for s in (-1,1):                                           # straps over the shoulders with brass clasps
    def over(x,z,o=.016):                                  # point on top of the shirt above (x,z)
        t = math.sqrt(max(0,1-(x/.445)**2-(z/.405)**2)); p = Vector((x,.45+.5*t,z)); return p+Vector((x,(p.y-.45)*.8,z)).normalized()*o
    F = [surf(s*.42,.80,.030)] + [over(s*(.15+.05*math.sin((.24-z)/.5*math.pi)),z) for z in (.22,.14,.05,-.04,-.13,-.21)] + [surf(s*2.62,.78,.022), surf(s*2.68,.69,.022), surf(s*2.70,.60,.026)]
    for d in (-.022,0,.022): tube([p+Vector((d*.9,0,0)) for p in F], .014, 'denimdark', res=8)
    c = surf(s*.42,.795,.052); ell(c,(.075,.075,.03),'brass'); ring(c+Vector((0,.012,.012)),.026,.006,'brass','z')
    patch(s*.95-.17, s*.95+.17, .36,.52,.024,.012,'denimdark',10,7)                      # hip pockets
    seam(path(s*.95-.15,.51,s*.95+.15,.51,20),.038); seam(path(s*.95-.15,.37,s*.95+.15,.37,20),.038)
    p = surf(s*1.57,.585,.042); ell(p,(.03,.05,.05),'brass')
patch(-.16,.10,.20,.33,.024,.010,'stripe',8,6); seam(path(-.15,.32,.09,.32,14),.036); seam(path(-.15,.21,.09,.21,14),.036)   # knee-ish patch, sewn on
text('KEVIN', surf(0,.685,.052), .062, 'cream', (-14,0,0), .003)
# spray bottle and cloth hanging off the belt
h = surf(2.05,.50,.09); lathe([(0,-.12),(.045,-.12),(.05,-.10),(.05,.02),(.022,.06),(.022,.075),(0,.075)],'mint',h)
cyl(h+Vector((0,.07,0)),h+Vector((0,.105,0)),.027,.027,'white'); box(h+Vector((0,.125,.02)),(.034,.04,.10),'red',.01); box(h+Vector((0,.095,.045)),(.014,.05,.014),'red',.004,(20,0,0))
o = patch(-2.25,-1.85,.24,.57,.034,.016,'yellow',12,12); folds(o,.016,16)
tube([surf(1.8,.56,.05),surf(2.05,.575,.07),surf(2.3,.56,.05)],.008,'leather')
done('Body')

# ------------------------------------------------------------------ sack on the back (unit size, scaled in game)
o = lathe([(0,-.5),(.18,-.49),(.34,-.43),(.46,-.28),(.5,-.08),(.47,.12),(.38,.27),(.24,.37),(.12,.42),(.10,.45),(.16,.52),(.20,.57),(.13,.565),(0,.53)],'sack',res=64); folds(o,.05,4.5,(1,.5,1))
from mathutils.bvhtree import BVHTree
tree = BVHTree.FromPolygons([v.co for v in o.data.vertices],[p.vertices for p in o.data.polygons])
def hug(p, off):                                           # Unity point -> just above the sack's skin
    p = B(p); axis = Vector((0,0,p.z)); d = (p-axis).normalized(); hit = tree.ray_cast(axis+d*2,-d)[0]
    return (hit if hit else p)+d*off
def wrap(o, off):
    for v in o.data.vertices:
        q = v.co; u = Vector((-q.x,q.z,-q.y)); v.co = hug(u, off+(.006 if v.co.y > o['mid'] else 0))
ring((0,.435,0),.125,.022,'rope'); ring((0,.40,0),.14,.022,'rope'); 
for T in ([(.01,.40,-.14),(.05,.33,-.2),(.06,.26,-.3),(.05,.18,-.4),(.07,.10,-.4)],[(-.01,.40,-.14),(-.07,.33,-.2),(-.10,.26,-.3),(-.09,.19,-.4)]):
    H = [hug(p,.014) for p in T]; tube([(-q.x,q.z,-q.y) for q in H],.016,'rope')
t = box((.17,-.20,-.47),(.20,.15,.02),'leather',0); d = t.modifiers.new('s','SUBSURF'); d.subdivision_type='SIMPLE'; d.levels=d.render_levels=3; apply(t); t['mid']=sum(v.co.y for v in t.data.vertices)/len(t.data.vertices); wrap(t,.004)
t = text('SAND',(0,.02,-.47),.24,'denimdark',(0,180,0),.004)
bm = bmesh.new(); bm.from_mesh(t.data); bmesh.ops.triangulate(bm,faces=bm.faces); bmesh.ops.subdivide_edges(bm,edges=[e for e in bm.edges if e.calc_length()>.05],cuts=3); bmesh.ops.triangulate(bm,faces=bm.faces); bm.to_mesh(t.data); bm.free()
t['mid']=sum(v.co.y for v in t.data.vertices)/len(t.data.vertices); wrap(t,.006)
done('Sack', .5)

# ------------------------------------------------------------------ head (origin at the neck)
blob([ell((0,.12,-.01),(.68,.66,.62),'skin'), ell((0,-.04,.05),(.58,.36,.52),'skin'), ell((-.17,-.02,.20),(.26,.22,.24),'skin'), ell((.17,-.02,.20),(.26,.22,.24),'skin'),
      ell((0,-.15,.19),(.30,.16,.22),'skin'), ell((0,-.22,0),(.40,.3,.38),'skin'),
      ell((-.355,.09,-.01),(.13,.22,.17),'skin',(0,-18,0)), ell((.355,.09,-.01),(.13,.22,.17),'skin',(0,18,0))],'skin',.014,5)
for s in (-1,1):
    ring((s*.40,.10,.012),.055,.014,'nose','x',.8); ell((s*.255,-.02,.265),(.12,.09,.05),'nose',(0,s*35,0))
blob([ell((0,.03,.38),(.21,.19,.20),'nose'), ell((-.075,.005,.345),(.12,.11,.12),'nose'), ell((.075,.005,.345),(.12,.11,.12),'nose')],'nose',.009,4)
ell((0,-.135,.285),(.15,.055,.06),'mouth'); box((-.022,-.118,.312),(.036,.034,.02),'tooth',.006); box((.024,-.12,.312),(.04,.038,.02),'tooth',.006)
for s in (-1,1):                                           # walrus moustache, strand by strand
    for i in range(15):
        t = i/14; x = s*(.012+.15*t); y = -.055-.012*t; z = .375-.075*t*t
        tube([(x,y+.012,z-.015),(x+s*(.03+.03*t),y-.035,z+.02),(x+s*(.06+.07*t),y-.075+.035*t,z-.01),(x+s*(.09+.10*t),y-.085+.08*t,z-.05)],[.012,.02,.015,.002],'hair',res=7)
    for i in range(16):                                    # hair sticking out under the cap
        a = s*(1.75+i*.092); r = .322; y = .29-.012*(i%4); c = Vector((math.sin(a)*r,y,math.cos(a)*r*.93))
        d = Vector((math.sin(a),0,math.cos(a))); tube([c,c+d*.045+Vector((0,-.05,0)),c+d*(.055+.02*(i%3))+Vector((s*.01,-.12-.02*(i%3),0))],[.022,.026,.002],'hair',res=7)
# cap
CZ=-.03; n0=len(parts)
lathe([(.362,.285),(.375,.30),(.372,.36),(.345,.44),(.29,.51),(.20,.555),(.10,.575),(0,.58)],'cap',(0,0,CZ),(0,0,0),64,.95)
lathe([(.366,.275),(.384,.28),(.386,.325),(.372,.33)],'capdark',(0,0,CZ),(0,0,0),64,.95)
for k in range(6):
    a = k*math.pi/3; tube([(math.sin(a)*r,y+.004,CZ+math.cos(a)*r*.95) for r,y in [(.374,.33),(.372,.36),(.345,.44),(.29,.51),(.20,.555),(.10,.575),(.02,.58)]],.005,'capdark',res=6)
bm = bmesh.new(); g = [[],[]]
for l,dy in ((0,0),(1,.018)):
    for j in range(9):
        r = j/8; row = []
        for i in range(25):
            a = (i/24-.5)*2.15; ext = .20*r*math.cos(a*.72)
            row.append(bm.verts.new((math.sin(a)*(.365+ext*.62), .298+dy-.05*r*r-.05*r*abs(math.sin(a))**2, CZ+math.cos(a)*.35+ext)))
        g[l].append(row)
for l in (0,1):
    for j in range(8):
        for i in range(24): bm.faces.new((g[l][j][i],g[l][j][i+1],g[l][j+1][i+1],g[l][j+1][i]))
rim = [(0,i) for i in range(25)]+[(j,24) for j in range(1,9)]+[(8,i) for i in range(23,-1,-1)]+[(j,0) for j in range(7,0,-1)]
for p,q in zip(rim,rim[1:]+rim[:1]): bm.faces.new((g[0][p[0]][p[1]],g[0][q[0]][q[1]],g[1][q[0]][q[1]],g[1][p[0]][p[1]]))
place(bm,(0,0,0)); finish(bm,'capdark',.005,2)
ell((0,.415,CZ+.325),(.22,.17,.05),'white',(-24,0,0)); text('SS',(0,.415,CZ+.352),.12,'red',(-24,0,0),.004)
for o in parts[n0:]:
    o.data.transform(Matrix.Translation(B((0,.055,-.035))) @ Matrix.Rotation(math.radians(-12),4,'X'))
done('Head')
for s in (-1,1):
    for i in range(12):
        t = i/11; x = s*(.06+.17*t); a = .035*math.sin(t*3)
        tube([(x,a-.012,.02-.09*t*t),(x+s*.03,a+.012,.045-.10*t*t),(x+s*.075,a,.02-.13*t*t)],[.012,.019,.002],'hair',res=7)
done('Brows')
lathe([(0,.0),(.125,.0),(.135,.012),(.13,.05),(.10,.10),(.055,.135),(.04,.17),(.03,.175),(0,.175)],'red'); ring((0,.012,0),.13,.010,'red')
cyl((0,.15,0),(0,.52,0),.022,.020,'wood'); ell((0,.52,0),(.046,.05,.046),'wood')
done('Plunger')
for s,n in ((-1,'LidL'),(1,'LidR')):                       # origin in the middle of the eyeball
    bm = bmesh.new(); bmesh.ops.create_uvsphere(bm,u_segments=32,v_segments=24,radius=.158)
    for v in bm.verts: v.co = Vector((v.co.x,v.co.z,v.co.y))
    bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.calc_center_median().y < .005],context='FACES')
    place(bm,(0,0,0)); o = finish(bm,'skin'); d = o.modifiers.new('t','SOLIDIFY'); d.thickness=.014; d.offset=-1; apply(o); done(n)
# ------------------------------------------------------------------ rubber gloves (origin = palm, fingers forward)
def glove(s, grip, name):
    P = [ell((0,0,-.01),(.21,.13,.22),'glove'), ell((0,0,-.10),(.15,.13,.14),'glove')]
    for i in range(4):
        x = (-.072+.048*i)*s; L = [.10,.125,.12,.09][i] if True else 0
        pts = [(x,.0,.05),(x*1.12,.028,.105),(x*1.12,-.005,.15),(x*1.05,-.055,.145),(x,-.075,.10)] if grip else [(x,0,.05),(x*1.25,.012,.09+L*.35),(x*1.4,-.004,.08+L*.8),(x*1.5,-.035,.08+L*1.05)]
        P.append(tube(pts,[.034,.034,.032,.030]+([.026] if grip else []),'glove')); e = Vector(pts[-1]); P.append(ell(e,(.058,.058,.058),'glove'))
    t = [(s*.07,.0,-.02),(s*.125,-.02,.03),(s*.115,-.06,.085),(s*.06,-.085,.10)] if grip else [(s*.07,0,-.02),(s*.135,.02,.02),(s*.165,.03,.07)]
    P.append(tube(t,[.040,.038,.034,.030][:len(t)],'glove')); P.append(ell(t[-1],(.066,.066,.066),'glove'))
    blob(P,'glove',.0085,4)
    lathe([(.070,-.12),(.088,-.16),(.105,-.205),(.108,-.235),(.098,-.238),(.09,-.205),(.075,-.17)],'glove',(0,0,0),(90,0,0)) if False else None
    for r,z in ((.078,-.125),(.088,-.15),(.098,-.178)): ring((0,0,z),r,.017,'glove','z')
    cyl((0,0,-.10),(0,0,-.215),.074,.112,'glove',.004); ring((0,0,-.215),.110,.013,'glovein','z')
    done(name)
glove(1,False,'GloveL'); glove(-1,True,'GloveR'); glove(-1,False,'GloveROpen')
# ------------------------------------------------------------------ boot (origin on the ground under the ankle)
blob([ell((0,.10,.09),(.27,.20,.36),'boot'), ell((0,.09,-.05),(.22,.18,.22),'boot'), cyl((0,.08,-.05),(0,.27,-.06),.105,.115,'boot')],'boot',.011,5)
ring((0,.275,-.06),.112,.017,'sole'); ring((0,.17,-.055),.113,.006,'darkgrey')
bm = bmesh.new(); bmesh.ops.create_circle(bm,cap_ends=True,segments=48,radius=1)
for v in bm.verts:
    a = v.co.x; b = v.co.y; v.co = Vector((a*(.145 if b>0 else .118),0,.045+b*.235))
r = bmesh.ops.extrude_face_region(bm,geom=bm.faces[:]); [setattr(v.co,'y',.045) for v in r['geom'] if isinstance(v,bmesh.types.BMVert)]
place(bm,(0,0,0)); finish(bm,'sole',.01)
for i in range(6): box((0,-.002,-.12+i*.075),(.17,.02,.03),'boot',.004)
for i in range(3): tube([(-.09,.135-.012*i,.12+.045*i),(0,.185-.016*i,.13+.045*i),(.09,.135-.012*i,.12+.045*i)],.007,'darkgrey')
done('Boot')

# ================================================================== tools (origin = grip, working end forward)
# 1 beach bucket
lathe([(0,-.32),(.145,-.32),(.155,-.31),(.205,-.03),(.225,-.03),(.232,-.015),(.225,0),(.195,0),(.142,-.295),(0,-.295)],'red',(0,0,.20),res=64)
for y,r in ((-.10,.196),(-.24,.172)): ring((0,y,.20),r,.008,'yellow')
for k in range(5):                                         # sand-castle turrets pressed into the side
    a = -1.0+k*.5; c = Vector((math.sin(a)*.187,-.17,.20+math.cos(a)*.187)); box(c,(.055,.07,.02),'yellow',.006,(8,math.degrees(a),0)); [box(c+Vector((math.cos(a)*d,.045,-math.sin(a)*d)),(.016,.025,.02),'yellow',.003,(8,math.degrees(a),0)) for d in (-.02,0,.02)]
for s in (-1,1): cyl((s*.205,-.03,.20),(s*.245,-.03,.20),.022,.022,'yellow')
tube([(-.235,-.03,.20),(-.225,.08,.20),(-.15,.20,.20),(0,.25,.20),(.15,.20,.20),(.225,.08,.20),(.235,-.03,.20)],.010,'chrome'); cyl((-.075,.247,.20),(.075,.247,.20),.024,.024,'white')
done('Tool1',off=(0,-.25,-.20))
# 2 dustpan deluxe
box((0,-.12,.52),(.62,.018,.42),'mint',.006,(6,0,0)); box((0,-.045,.305),(.62,.15,.02),'mint',.008); [box((s*.305,-.065,.47),(.018,.12,.35),'mint',.006,(8,0,0)) for s in (-1,1)]
box((0,-.142,.735),(.63,.02,.03),'darkgrey',.006); [box((-.24+i*.08,-.108,.52),(.012,.012,.36),'mint',.004,(6,0,0)) for i in range(7)]
tube([(0,-.02,.31),(0,.005,.2),(0,0,.05),(0,-.01,-.12)],[.03,.028,.030,.036],'wood'); ring((0,-.01,-.13),.022,.007,'brass','x'); [ring((0,0,z),.033,.006,'brass','z') for z in (.13,.16)]
box((0,-.035,.294),(.26,.06,.006),'brass',.003); text('DELUXE',(0,-.035,.288),.055,'black',(0,180,0),.002)
done('Tool2')
# 3 crumb sucker 3000
blob([ell((0,.0,.13),(.23,.22,.40),'pink'), ell((0,.015,-.02),(.17,.16,.26),'pink')],'pink',.010,5)
tube([(0,.07,.24),(0,.17,.17),(0,.185,.04),(0,.13,-.09),(0,.05,-.13)],[.03,.028,.027,.028,.032],'white')
lathe([(.112,0),(.118,.02),(.115,.16),(.10,.21),(.07,.23)],'glass',(0,-.012,.30),(90,0,0)); ring((0,-.012,.305),.118,.012,'chrome','z')
box((0,-.03,.60),(.27,.055,.20),'white',.018,(4,0,0)); box((0,-.035,.705),(.29,.045,.03),'darkgrey',.008); cyl((0,-.015,.50),(0,-.025,.56),.055,.075,'white')
for i in range(5): box((0,-.005+.0*i,-.115+.02*i),(.176-.01*abs(i-3),.10,.007),'darkgrey',.002)
cyl((0,.115,.235),(0,.128,.235),.022,.02,'red'); text('CRUMB\n3000',(.112,.01,.13),.045,'cream',(0,90,0),.003); text('CRUMB\n3000',(-.112,.01,.13),.045,'cream',(0,-90,0),.003)
for i in range(4): ell((.05-.033*i,.098,.31),(.014,.008,.014),'mint' if i>1 else 'darkgrey')
done('Tool3',off=(0,-.185,-.03))
# 4 grandma's vacuum
tube([(0,.05,-.20),(0,.03,-.08),(0,0,.05)],[.036,.030,.030],'black'); tube([(0,.0,.05),(0,-.17,.55),(0,-.33,1.02)],.026,'chrome')
ring((0,.045,.075),.045,.012,'brass','z'); ring((0,-.10,.61),.05,.012,'brass','z')
lathe([(0,-.12),(.12,-.12),(.15,-.09),(.15,.02),(.11,.075),(.05,.09),(0,.09)],'green',(0,-.32,1.0),(12,0,0))
box((0,-.40,1.16),(.72,.10,.25),'green',.035,(3,0,0),.94); box((0,-.445,1.16),(.74,.03,.27),'chrome',.012,(3,0,0)); box((0,-.455,1.285),(.70,.035,.03),'black',.01)
cyl((0,-.365,1.275),(0,-.37,1.315),.055,.062,'chrome'); ell((0,-.37,1.312),(.11,.11,.035),'lamp')
for s in (-1,1):
    cyl((s*.30,-.43,1.03),(s*.355,-.43,1.03),.055,.055,'black'); cyl((s*.35,-.43,1.03),(s*.362,-.43,1.03),.03,.03,'chrome')
for i in range(16): tube([(-.33+.044*i,-.46,1.20),(-.33+.044*i,-.505,1.215)],.009,'hair',res=6)
text('Hoovina',(0,-.352,1.13),.10,'cream',(-90,180,0),.003)
tube([(0,.04,-.18),(-.06,-.05,-.12),(-.09,-.16,.05),(-.05,-.18,.3),(-.12,-.28,.7),(-.06,-.32,.95)],.009,'black')
done('Tool4',off=(0,-.035,.08))
o = lathe([(.02,-.30),(.10,-.27),(.155,-.16),(.165,0),(.14,.15),(.08,.26),(.035,.30)],'floral',res=56); folds(o,.018,9,(1,.4,1))
for x,y in ((.05,.02),(-.06,-.10),(-.03,.13)):
    z = -.168 if y<.1 else -.152
    ell((x,y,z),(.03,.03,.03),'yellow'); [ell((x+.032*math.cos(k*1.257),y+.032*math.sin(k*1.257),z),(.036,.036,.018),'white') for k in range(5)]
done('Bag4')
# loose sand: unit heap (radius 1, height 1) and the filling of the crumb sucker
o = lathe([(1,-.12),(1.0,0),(.86,.16),(.68,.42),(.46,.72),(.24,.93),(0,1)],'sand',res=40); folds(o,.05,2.6)
done('Heap',1,180)
lathe([(0,-.105),(.8,-.105),(1,-.09),(1,.07),(.8,.10),(0,.105)],'sand',e=(90,0,0)); done('Fill3')
# 5 backwards leafblower
blob([ell((0,.0,-.02),(.44,.44,.50),'yellow'), ell((0,-.06,.18),(.30,.30,.36),'yellow')],'yellow',.014,4)
lathe([(0,0),(.17,0),(.185,.015),(.185,.05),(.165,.065),(0,.065)],'black',(.20,0,-.03),(0,0,-90)); [ring((.265,0,-.03),r,.007,'chrome','x') for r in (.05,.09,.13)]; [box((.268,0,-.03),(.012,.30,.012),'chrome',.004,(k*45,0,0)) for k in range(4)]
tube([(0,.19,.14),(0,.29,.08),(0,.31,-.06),(0,.25,-.19),(0,.12,-.24)],[.03,.03,.034,.03,.03],'black'); box((0,.265,.04),(.02,.05,.045),'red',.008,(20,0,0))
L = lathe([(.115,0),(.13,.02),(.12,.12),(.125,.14),(.125,.18),(.12,.20),(.13,.62),(.145,.64),(.145,.68),(.135,.70),(.15,.95)],'darkgrey',(0,-.09,.30),(95,0,0))
for z in (.46,.62,.78): ring((0,-.10-.012*(z-.3)*6,z),.129,.010,'black','z')
lathe([(.15,0),(.17,.0),(.30,.17),(.315,.17),(.32,.20),(.295,.20),(.15,.02)],'red',(0,-.165,1.20),(95,0,0)); ring((0,-.183,1.395),.31,.018,'yellow','z')
for k in range(5): tube([(math.cos(q)*.150,-.148-.012*k+math.sin(q)*.150,.90+.035*k+.02*math.sin(q*(1+k%2)+k)) for q in [j*math.tau/28 for j in range(28)]],.016,'tape',closed=True,smooth=False,res=8)
tube([(.10,-.05,.93),(.19,-.09,.97),(.23,-.17,.95)],[.016,.013,.004],'tape')
cyl((-.16,-.12,-.12),(-.30,-.14,-.16),.035,.03,'chrome'); ring((-.30,-.14,-.16),.028,.008,'black','x'); cyl((-.12,.17,-.08),(-.13,.235,-.09),.045,.045,'red'); ring((-.13,.235,-.09),.043,.01,'black')
box((0,-.235,-.02),(.26,.05,.34),'black',.02); tube([(.12,.12,-.18),(.20,.14,-.24),(.24,.05,-.22),(.26,0,-.14)],.008,'red')
box((-.215,.03,.02),(.012,.12,.22),'white',.004); text('THIS WAY',(-.223,.055,.02),.05,'black',(0,-90,0),.002); text('--->',(-.223,.005,.02),.07,'red',(0,-90,0),.002)
done('Tool5',off=(0,-.305,.03))

TEX = dict(denim='denim_fabric_03',denimdark='denim_fabric_03',shirt='cotton_jersey',stripe='cotton_jersey',cap='cotton_jersey',capdark='cotton_jersey',sack='hessian_230',floral='floral_jacquard',leather='brown_leather')
GLOSS = dict(eyewhite=.85,glove=.72,glovein=.6,chrome=.85,brass=.7,glass=.9,red=.7,boot=.68,black=.6,yellow=.6,pink=.7,mint=.55,white=.6,blue=.6,green=.62,nose=.5,skin=.42,lamp=.8,sole=.45,hair=.35,tooth=.8,wood=.4,tape=.5)
with open(OUT+'/crew.txt','w') as f:
    for n in mats: f.write('%s %g %g %g %g %g %s\n' % (n,*COL[n],GLOSS.get(n,.2),1 if n in ('chrome','brass') else 0,TEX.get(n,'-')))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=OUT+'/crew.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,mesh_smooth_type='FACE',use_tspace=False,add_leaf_bones=False)
# ------------------------------------------------------------------ preview
O = bpy.data.objects; U = lambda n,p: setattr(O[n],'location',B(p))
def dup(n,p,s=1):
    d = O[n].copy(); bpy.context.collection.objects.link(d); d.location = B(p); d.scale = (s,s,s); return d
U('Body',(0,.3,0)); U('Head',(0,1.32,0)); U('Sack',(0,.85,-.55)); O['Sack'].scale=(.6,.6,.6); U('GloveL',(-.62,.75,.15)); U('GloveR',(.62,.75,.15)); U('Boot',(-.2,0,.05)); dup('Boot',(.2,0,.05))
for i,n in enumerate(('Bag4','Heap','Fill3','GloveROpen')): O[n].location=B((-30-i*3,0,0))
U('Brows',(0,1.32+.40,.33)); U('Plunger',(0,1.32+.66,-.06))
for s,n in ((-1,'LidL'),(1,'LidR')):
    U(n,(s*.16,1.32+.23,.24)); ell((s*.16,1.55,.24),(.3,.3,.3),'eyewhite'); ell((s*.16,1.54,.37),(.12,.12,.08),'black')
for i in range(5): O['Tool%d'%(i+1)].location = B((1.5+(i%3)*1.0,1.5 if i<3 else .75,(-.3))) if i<3 else B((1.6+(i-3)*1.5,.62,-.2)); O['Tool%d'%(i+1)].rotation_euler=(0,0,math.radians(55))
sc = bpy.context.scene; w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value=(.55,.65,.8,1); w.node_tree.nodes['Background'].inputs[1].default_value=.7
l = bpy.data.lights.new('s','SUN'); l.energy = 3.5; l.angle=.1; lo = bpy.data.objects.new('s',l); lo.rotation_euler=(math.radians(50),0,math.radians(-35)); bpy.context.collection.objects.link(lo)
cam = bpy.data.cameras.new('c'); co = bpy.data.objects.new('c',cam); bpy.context.collection.objects.link(co); sc.camera = co
sc.render.engine='BLENDER_EEVEE'; sc.view_settings.view_transform='Standard'
def shot(n,p,t,lens,w,h):
    co.location=B(p); co.rotation_euler=(B(t)-B(p)).to_track_quat('-Z','Y').to_euler(); cam.lens=lens; sc.render.resolution_x=w; sc.render.resolution_y=h; sc.render.filepath=OUT+'/'+n; bpy.ops.render.render(write_still=True)
shot('front.png',(1.3,1.6,4.8),(0,1.15,0),62,800,900); shot('back.png',(-1.8,1.8,-4.6),(0,1.15,0),62,800,900); shot('tools.png',(2.5,1.4,6),(2.5,1.0,0),58,1300,800)

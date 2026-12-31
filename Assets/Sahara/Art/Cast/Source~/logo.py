import bpy, math, sys, os
from mathutils import Vector
OUT=sys.argv[sys.argv.index('--')+1]; HERE=os.path.dirname(os.path.abspath(__file__))
bpy.ops.wm.read_factory_settings(use_empty=True)
F=next(p for p in (HERE+'/font/PaytoneOne-Regular.ttf',HERE+'/../../../Resources/Fonts/PaytoneOne.ttf') if os.path.exists(p)); FONT=bpy.data.fonts.load(F)
def mat(n,c,r=.45,e=0):
    m=bpy.data.materials.new(n); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*[x**2.2 for x in c],1); b.inputs['Roughness'].default_value=r
    b.inputs['Emission Color'].default_value=(*[x**2.2 for x in c],1); b.inputs['Emission Strength'].default_value=e; return m
W=mat('w',(.98,.97,.94),.45,.25); Y=mat('y',(1,.70,.08),.4,.12); D=mat('d',(.17,.14,.16),.7); K=mat('k',(.09,.07,.08),.6); O=mat('o',(.93,.52,.06),.4,.1)
root=bpy.data.objects.new('root',None); bpy.context.collection.objects.link(root)
def add(o,m): o.data.materials.append(m); o.parent=root; return o
def letter(ch,x,y,s,rot,m,z=0):
    w=0
    for off,ext,mm,dz in ((.0,.10,m,.16),(.15,.12,D,-.12)):
        c=bpy.data.curves.new('t','FONT'); c.body=ch; c.font=FONT; c.size=s; c.align_x='CENTER'; c.extrude=ext; c.bevel_depth=.028 if off==0 else .03; c.bevel_resolution=4; c.offset=off-.02
        o=bpy.data.objects.new('t',c); bpy.context.collection.objects.link(o); add(o,mm); o.location=(x,y,z+dz); o.rotation_euler=(0,0,math.radians(rot))
def word(t,x,y,s,m,rots,sizes,track):
    for i,ch in enumerate(t):
        c=bpy.data.curves.new('m','FONT'); c.body=ch; c.font=FONT; c.size=s*sizes[i%len(sizes)]; o=bpy.data.objects.new('m',c); bpy.context.collection.objects.link(o); bpy.context.view_layer.update(); w=o.dimensions.x if ch!=' ' else s*.26; bpy.data.objects.remove(o)
        if ch!=' ': letter(ch,x+w/2,y,s*sizes[i%len(sizes)],rots[i%len(rots)],m)
        x+=w+track*s
    return x
word('VACUUM',0,-.15,2.75,W,(3,-2,2,-1,2,-2),(1.12,.98,1,1,1,1.03),.045)
word('THE SAHARA',.72,-1.80,1.80,Y,(2,-2,1,0,-3,2,-1,2,-2,2),(1,1,1,1,1.22,1,1,1,1,1),.045)
def tube(pts,r,m,z=0):
    c=bpy.data.curves.new('h','CURVE'); c.dimensions='3D'; c.bevel_depth=r; c.bevel_resolution=8; c.use_fill_caps=True; s=c.splines.new('BEZIER'); s.bezier_points.add(len(pts)-1)
    for p,q in zip(s.bezier_points,pts): p.co=(q[0],q[1],z); p.handle_left_type=p.handle_right_type='AUTO'
    o=bpy.data.objects.new('h',c); bpy.context.collection.objects.link(o); add(o,m); return o
P=[(-1.62,.35),(-1.45,1.45),(-.75,2.15),(.15,1.95),(.62,1.15)]
tube(P,.44,D,-.35); tube(P,.30,Y,-.05)
h=tube(P,.30,Y,.05); dg=bpy.context.evaluated_depsgraph_get()
def bez(t):
    n=len(P)-1; i=min(n-1,int(t*n)); f=t*n-i; g=lambda k:Vector(P[max(0,min(n,k))]); a,b,c,d=g(i-1),g(i),g(i+1),g(i+2); return .5*((2*b)+(c-a)*f+(2*a-5*b+4*c-d)*f*f+(3*b-a-3*c+d)*f**3)
def torus(c,R,r,m,ax,z=.05):
    bpy.ops.mesh.primitive_torus_add(major_radius=R,minor_radius=r,major_segments=48,minor_segments=14,location=(c[0],c[1],z)); o=bpy.context.object; o.rotation_mode='QUATERNION'; o.rotation_quaternion=Vector((0,0,1)).rotation_difference(ax); bpy.ops.object.shade_smooth(); return add(o,m)
for k in range(1,12): t=k/12; d=(bez(min(1,t+.02))-bez(t-.02)).normalized(); torus(bez(t),.295,.035,O,Vector((d.x,d.y,0)))
ax=Vector((-.42,-.74,.52)).normalized()
def cone(c,r1,r2,L,m):
    bpy.ops.mesh.primitive_cone_add(vertices=64,radius1=r1,radius2=r2,depth=L,location=c); o=bpy.context.object; o.rotation_mode='QUATERNION'; o.rotation_quaternion=Vector((0,0,-1)).rotation_difference(ax); d=o.modifiers.new('b','BEVEL'); d.width=.05; d.segments=4; bpy.ops.object.shade_auto_smooth() if hasattr(bpy.ops.object,'shade_auto_smooth') else None; return add(o,m)
c0=Vector((-1.68,.18,.05)); cone(c0-ax*-.10,.52,.34,.5,O); cone(c0+ax*.52,.98,.80,.55,Y); e=c0+ax*.80; cone(e,.86,.86,.06,K)
torus(e,.90,.10,Y,ax,e.z)
bpy.ops.mesh.primitive_circle_add(vertices=64,radius=1.14,fill_type='NGON',location=(e.x+.06,e.y+.18,-.6)); o=bpy.context.object; o.scale=(.93,.84,1); add(o,D)
for a,L in ((150,.34),(172,.30),(196,.34),(222,.30),(246,.36),(270,.28),(118,.32)):
    a=math.radians(a); bpy.ops.mesh.primitive_uv_sphere_add(radius=1,location=(e.x+math.cos(a)*1.52,e.y+.1+math.sin(a)*1.38,-.1)); o=bpy.context.object; o.scale=(L*.62,.11,.08); o.rotation_euler=(0,0,a); bpy.ops.object.shade_smooth(); add(o,Y)
root.rotation_euler=(0,0,math.radians(6))
sc=bpy.context.scene; w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[1].default_value=.9; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1)
l=bpy.data.lights.new('s','SUN'); l.energy=2.2; l.angle=.3; lo=bpy.data.objects.new('s',l); lo.rotation_euler=(math.radians(-38),math.radians(-18),0); bpy.context.collection.objects.link(lo)
cam=bpy.data.cameras.new('c'); cam.type='ORTHO'; cam.ortho_scale=12.9; co=bpy.data.objects.new('c',cam); co.location=(2.75,.25,20); bpy.context.collection.objects.link(co); sc.camera=co
sc.render.engine='BLENDER_EEVEE'; sc.render.film_transparent=True; sc.view_settings.view_transform='Standard'; sc.render.resolution_x=1800; sc.render.resolution_y=800; sc.render.filepath=OUT+'/logo.png'; sc.render.image_settings.color_mode='RGBA'
bpy.ops.render.render(write_still=True)

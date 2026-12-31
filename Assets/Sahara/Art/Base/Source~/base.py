# The outpost, after the user's picture: white plaster, orange trim, dark signs. Unity-style coordinates, fronts face -z.
import os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open((HERE+'/build.py') if os.path.exists(HERE+'/build.py') else HERE+'/../../Crew/Source~/build.py',encoding='utf8').read()
exec(src[:src.index('# ------------------------------------------------------------------ body')])
COL.update(plaster=(.87,.84,.79),plaster2=(.74,.71,.67),orange=(.96,.47,.11),orangedark=(.78,.34,.07),dark=(.19,.19,.21),mid=(.37,.36,.37),inside=(.10,.10,.115),screen=(.06,.08,.17),icon=(.45,.72,1),warm=(1,.74,.42),tank=(1,.60,.22),
  signwhite=(.97,.95,.90),signorange=(1,.52,.14),carpaint=(.9,.9,.88),carglass=(.07,.09,.12),tyre=(.06,.06,.065),lampwhite=(1,.95,.82),beacon=(1,.12,.08),glass=(.8,.93,1),rock=(.56,.35,.26),mesa=(.66,.38,.27),cactus=(.36,.56,.22),
  grass=(.66,.50,.24),crate=(.30,.27,.26),steel=(.52,.52,.55),barrel=(.17,.22,.32),concrete=(.55,.53,.52),button=(1,.60,.12))
EMIT = dict(icon=1.6,warm=.95,tank=.7,signwhite=.35,signorange=.35,lampwhite=2.2,beacon=3,screen=.25,button=.35)
FONT = bpy.data.fonts.load(HERE+'/font/PaytoneOne-Regular.ttf')
def T(s,c,size,m,depth=.03,e=(0,180,0),align='CENTER'):
    cu = bpy.data.curves.new('t','FONT'); cu.font = FONT; cu.body = s; cu.size = size; cu.extrude = depth; cu.align_x = align; cu.align_y = 'CENTER'; cu.resolution_u = 4
    o = bpy.data.objects.new('t',cu); bpy.context.collection.objects.link(o); bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(o)
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm,verts=bm.verts,dist=1e-5)     # caps and sides must be one solid, or half of the letters face inwards
    for v in bm.verts: v.co.x *= -1
    place(bm,c,e); return finish(bm,m)
def cham(w,d,c): w/=2; d/=2; return [(-w+c,-d),(w-c,-d),(w,-d+c),(w,d-c),(w-c,d),(-w+c,d),(-w,d-c),(-w,-d+c)]
def prism(poly,y0,y1,m,c=(0,0),k=1,bevel=.04):
    bm = bmesh.new(); a = [bm.verts.new((x+c[0],y0,z+c[1])) for x,z in poly]; b = [bm.verts.new((x*k+c[0],y1,z*k+c[1])) for x,z in poly]; n = len(poly)
    bm.faces.new(a); bm.faces.new(b); [bm.faces.new((a[i],a[(i+1)%n],b[(i+1)%n],b[i])) for i in range(n)]
    place(bm,(0,0,0)); return finish(bm,m,bevel,2)
def sign(c,w,h,z=0):
    x,y,zz = c; prism([(p,q) for p,q in cham(w,.22,.01)],y-h/2,y+h/2,'orange',(x,zz),1,.10)
    box((x,y,zz-.07),(w-.18,h-.18,.2),'dark',.08)
def crate(c,s,m='crate',e=0):
    x,y,z = c; w,h,d = s; box((x,y+h/2,z),(w*.92,h*.92,d*.92),m if m!='crate' else 'dark',.01,(0,e,0))
    R = rotm((0,e,0))
    for dx in (-1,1):
        for dz in (-1,1):
            p = R@Vector((dx*w*.45,0,dz*d*.45)); box((x+p.x,y+h/2,z+p.z),(w*.13,h,d*.13),'crate' if m=='crate' else 'orangedark',.02,(0,e,0))
    for yy in (.07,.93):
        for a,b,ss in ((0,1,(w,h*.12,d*.13)),(0,-1,(w,h*.12,d*.13)),(1,0,(w*.13,h*.12,d)),(-1,0,(w*.13,h*.12,d))):
            p = R@Vector((a*w*.45,0,b*d*.45)); box((x+p.x,y+h*yy,z+p.z),ss,'crate' if m=='crate' else 'orangedark',.02,(0,e,0))
UV=1

# ---- garages
W,D,H=16.4,6.0,3.9; F=-D/2
box((0,.03,.1),(W-.2,.06,D-.4),'inside',.01)
box((0,H/2,D/2-.12),(W,H,.24),'plaster',.05); box((0,1.6,D/2-.3),(W-.5,3,.1),'inside',.01)
for i in range(5):
    x = -W/2+.2+(W-.4)*i/4; w = .85 if 0<i<4 else .75; x2 = x+(.18 if i==0 else -.18 if i==4 else 0)
    box((x2,H/2,F+.35),(w,H,.7),'plaster',.05); box((x2,.38,F+.32),(w+.12,.76,.86),'orange',.05); box((x2,.02,F+.32),(w+.2,.14,.96),'dark',.03)
    box((x2,1.6,.3),(.22,3.1,D-.7),'inside' if 0<i<4 else 'plaster',.02)
    if i in (0,4): box((x+(-.1 if i==0 else .1),H/2,0),(.24,H,D),'plaster',.05)
for i in range(4):
    x = -W/2+.2+(W-.4)*(i+.5)/4
    box((x,2.78,F+.30),(3.3,.16,.5),'dark',.03); [box((x,2.62-.05*k,F+.55),(3.2,.04,.1),'mid',.01) for k in range(3)]
    box((x,3.32,F-.06),(1.05,.92,.2),'dark',.08); T(str(i+1),(x,3.32,F-.17),.78,'signwhite')
    box((x,2.72,-.4),(1.6,.06,.22),'lampwhite',.02); box((x-1.0,.55,D/2-.7),(.9,1.1,.5),'dark',.04); box((x+.9,1.0,D/2-.5),(1.2,.07,.35),'mid',.02)
box((0,3.33,F+.33),(W+.02,1.06,.68),'plaster',.05); box((0,3.32,F+.31),(W+.12,.36,.74),'orange',.05)
box((0,H+.05,0),(W+.4,.22,D+.4),'plaster2',.06); box((0,H+.22,F-.02),(W+.5,.24,.4),'plaster',.06); box((0,3.32,0),(W+.14,.36,D-.1),'orange',.05)
box((0,3.08,.35),(W-.5,.08,D-1.0),'inside',.01)
[box((x,H+.35,1.2),(1.3,.5,1.1),'mid',.06) for x in (-6,5.5)]; [box((x,H+.62,1.2),(1.0,.06,.8),'dark',.02) for x in (-6,5.5)]
sign((0,4.72,F+.1),5.6,1.35); T('GARAGE',(.68,4.70,F-.09),1.12,'signwhite')
cx=-1.75
box((cx,4.62,F-.085),(1.15,.26,.06),'signwhite',.05); prism([(-.36,0),(.30,0),(.18,.06),(-.26,.06)],0,.01,'signwhite',(cx,F-.1)) if False else box((cx-.03,4.86,F-.085),(.66,.26,.06),'signwhite',.06)
for s in (-1,1): cyl((cx+s*.33,4.5,F-.07),(cx+s*.33,4.5,F-.14),.14,.14,'signwhite'); cyl((cx+s*.33,4.5,F-.13),(cx+s*.33,4.5,F-.15),.065,.065,'dark'); box((cx-.03+s*.15,4.87,F-.115),(.2,.13,.02),'dark',.01)
done('Garage',UV,30)

# ---- jeep, nose towards -z
box((0,.72,.05),(1.62,.46,3.5),'carpaint',.09); box((0,1.0,-1.05),(1.5,.22,1.25),'carpaint',.08); box((0,1.0,.72),(1.62,.3,2.2),'carpaint',.07)
box((0,1.40,.72),(1.44,.62,1.95),'carglass',.10,taper=.90); box((0,1.75,.74),(1.42,.12,1.95),'carpaint',.05)
for s in (-1,1):
    for z in (-.18,.72,1.62): box((s*.695,1.42,z),(.09,.64,.10),'carpaint',.03,(0,0,s*6))
    for z in (-1.12,1.15):
        cyl((s*.62,.44,z),(s*.96,.44,z),.44,.44,'tyre',.07); cyl((s*.94,.44,z),(s*.985,.44,z),.22,.19,'steel',.02); cyl((s*.97,.44,z),(s*1.0,.44,z),.07,.06,'dark',.01)
        for k in range(14): a=k*math.tau/14; box((s*.79,.44+math.sin(a)*.435,z+math.cos(a)*.435),(.34,.07,.09),'tyre',.015,(-math.degrees(a)+90,0,0))
        box((s*.86,.93,z),(.30,.10,1.12),'dark',.04); [box((s*.86,.80,z+q*.55),(.30,.26,.09),'dark',.03,(q*-20,0,0)) for q in (-1,1)]
    box((s*.80,.50,0),(.16,.09,1.2),'dark',.03); cyl((s*.52,.86,-1.70),(s*.52,.86,-1.76),.15,.15,'lampwhite',.02); ring((s*.52,.86,-1.755),.155,.025,'dark','z'); box((s*.72,.84,1.81),(.12,.24,.05),'beacon',.02)
    box((s*.86,1.3,-.28),(.18,.14,.08),'dark',.03); box((s*.83,1.0,.35),(.03,.05,.16),'dark',.01); box((s*.62,1.86,.74),(.06,.1,1.8),'dark',.02)
box((0,.84,-1.71),(.72,.26,.06),'dark',.03); [box((-.27+.09*k,.84,-1.75),(.035,.2,.03),'steel',.008) for k in range(7)]
box((0,.50,-1.82),(1.72,.24,.22),'dark',.06); box((0,.50,1.86),(1.72,.22,.18),'dark',.06); box((0,.68,-1.93),(.8,.05,.05),'steel',.02); cyl((0,1.05,1.8),(0,1.05,2.02),.36,.36,'tyre',.06); cyl((0,1.05,2.0),(0,1.05,2.04),.17,.15,'steel',.02)
for k in range(4): box((0,1.92,.1+k*.42),(1.3,.05,.06),'dark',.015)
done('Jeep',UV,35)

# ---- headquarters
prism(cham(10.8,7.2,1.3),0,.35,'dark'); F=-3.4
def cut(o,c,size):
    # takes a box out of a finished part: the room behind the door is real
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1)
    for v in bm.verts: v.co=Vector((v.co.x*size[0],v.co.y*size[1],v.co.z*size[2]))
    place(bm,c); me=bpy.data.meshes.new('k'); bm.to_mesh(me); bm.free(); k=bpy.data.objects.new('k',me); bpy.context.collection.objects.link(k)
    d=o.modifiers.new('c','BOOLEAN'); d.operation='DIFFERENCE'; d.object=k; d.solver='EXACT'; bpy.context.view_layer.update(); apply(o); bpy.data.objects.remove(k)
wall=prism(cham(10.4,6.8,1.2),.3,3.7,'plaster'); cut(wall,(0,1.68,0),(8.5,2.96,5.36)); cut(wall,(0,1.49,-3.2),(2.72,2.58,2.4))
for x in (-3.9,3.9): box((x,1.95,F),(.5,3.4,.4),'mid',.05)
for s in (-1,1): box((s*5.1,.62,.2),(.5,.7,3.6),'orange',.06); box((s*5.18,2.35,.3),(.16,1.0,2.6),'dark',.05); [box((s*5.24,2.0+.22*k,.3),(.1,.07,2.4),'mid',.02) for k in range(4)]
prism(cham(11.6,8.0,1.5),3.62,3.86,'dark'); prism(cham(11.8,8.2,1.5),3.84,4.12,'orange'); prism(cham(11.6,8.0,1.5),4.1,4.62,'orange',(0,0),.80)
prism(cham(8.4,5.8,1.2),4.4,7.2,'plaster'); prism(cham(8.6,6.0,1.25),4.55,4.85,'mid'); prism(cham(8.56,5.96,1.24),6.1,6.42,'orange'); prism(cham(8.8,6.2,1.3),7.1,7.4,'plaster2')
prism(cham(5.4,3.8,.9),7.35,8.0,'orange',(0,.2),.45); box((-2.6,7.55,1.2),(1.2,.5,1.2),'mid',.05); box((2.7,7.6,-.9),(.9,.5,.9),'mid',.05)
# entrance
for m,c,size,b,g in (('dark',(0,1.75,F+.02),(3.7,3.2,.5),.06,.04),('orange',(0,1.60,F-.25),(3.1,2.75,.08),.03,.02)): cut(box(c,size,m,b),(0,1.49,F),(2.72-g,2.58-g,2))
box((0,3.12,F-.38),(.9,.09,.14),'lampwhite',.02); box((0,3.2,F-.3),(3.5,.14,.6),'orange',.04)
for k in range(3): box((0,.27-.11*k,F-.75-.42*k),(4.6+.5*k,.12,.9),'plaster2',.03)
# sign
sign((0,6.0,-3.1),5.6,2.05); T('VACUUM',(.72,6.38,-3.29),1.22,'signwhite'); T('THE SAHARA',(.78,5.52,-3.29),.74,'signorange')
tube([(-2.28,5.55,-3.30),(-2.1,5.95,-3.30),(-1.95,6.45,-3.30),(-1.68,6.66,-3.30),(-1.42,6.45,-3.30),(-1.52,6.12,-3.30),(-1.42,5.82,-3.30),(-1.20,5.72,-3.30)],.055,'signorange',res=10); box((-2.32,5.46,-3.30),(.5,.32,.08),'signorange',.06,(0,0,-22))
# pipes and aerial
for x,z,h in ((6.3,.6,4.9),(7.25,.9,4.4)):
    tube([(x,0,z),(x,1.5,z),(x,h-1,z),(x-.12,h-.35,z),(x-.6,h,z),(x-1.5,h,z),(3.6,h,z)],.34,'mid',res=20); [ring((x,y,z),.37,.07,'dark') for y in (.15,1.7,3.1)]
box((6.8,.35,.7),(2.2,.7,1.7),'dark',.06); tube([(6.2,.4,-.5),(7.4,.4,-.5),(8.0,.4,-.3),(8.1,.2,.2)],.14,'orangedark')
cyl((2.7,7.8,-.9),(2.7,11.0,-.9),.10,.06,'dark'); box((2.7,9.3,-.9),(.42,.55,.42),'dark',.05); box((2.7,9.9,-.9),(.3,.1,.3),'mid',.02); [tube([(2.7,8.9,-.9),(2.7+a,7.8,-.9+b)],.025,'dark',res=6) for a,b in ((.8,0),(-.7,.5),(0,-.8))]
done('HQ',UV,30)
# the two door leaves, each around its own hinge; only a very curious cleaner finds out that they open
for s,n in ((1,'HqDoorL'),(-1,'HqDoorR')):
    box((s*.67,1.55,.03),(1.33,2.42,.05),'inside',.01); box((s*.67,1.55,.0),(1.26,2.34,.03),'warm',.005); box((s*.67,1.55,.06),(1.33,2.42,.02),'dark',.005)
    for x,y,w,h,m in (((.56,.75,.9,.7,'orangedark'),(.41,1.3,.35,.35,'icon'),(.86,2.45,.86,.08,'lampwhite')) if s>0 else ((.61,.65,1.0,.5,'orangedark'),(.41,1.75,.5,.75,'plaster2'),(.86,2.45,.86,.08,'lampwhite'))): box((s*x,y,-.03),(w,h,.04),m,.01)
    for x in (.04,1.30): box((s*x,1.55,-.11),(.075,2.44,.09),'dark',.015)
    for y in (.38,2.72): box((s*.67,y,-.11),(1.33,.09,.09),'dark',.015)
    box((s*.67,1.55,-.10),(1.2,2.3,.02),'glass',.002); tube([(s*1.17,1.15,-.19),(s*1.17,1.95,-.19)],.025,'steel',res=8); [box((s*1.17,y,-.15),(.03,.03,.09),'steel',.005) for y in (1.2,1.9)]; done(n,UV,30)
ell((0,0,0),(.34,.34,.34),'beacon'); done('Beacon')
# dish, turns around its foot
cyl((0,0,0),(0,.5,0),.42,.34,'mid',.03); cyl((0,.5,0),(0,1.0,0),.16,.16,'dark'); [box((s*.24,1.15,0),(.10,.7,.3),'dark',.03) for s in (-1,1)]
lathe([(0,0),(.55,.06),(1.0,.24),(1.42,.52),(1.50,.52),(1.46,.62),(1.40,.60),(.98,.33),(.53,.15),(0,.09)],'plaster2',(0,1.45,-.15),(-55,0,0),40)
d=rotm((-55,0,0)); q=lambda x,y,z:tuple(d@Vector((x,y,z))+Vector((0,1.45,-.15)))
[tube([q(math.cos(a)*1.3,.5,math.sin(a)*1.3),q(0,1.45,0)],.03,'dark',res=6) for a in (.5,2.6,4.7)]; ell(q(0,1.45,0),(.24,.24,.24),'orange'); cyl(q(0,-.02,0),q(0,-.3,0),.4,.3,'dark')
done('Dish')
# terminal
box((0,.12,0),(1.25,.24,.95),'dark',.05); box((0,1.25,.05),(1.1,2.2,.75),'mid',.08); box((0,1.72,-.33),(.95,1.05,.12),'dark',.05); box((0,1.72,-.385),(.82,.9,.03),'screen',.01)
box((0,.98,-.42),(.95,.12,.42),'dark',.03,(-14,0,0)); [box((-.27+.13*(k%3),1.06-.03*(k//3)+.0,-.36-.11*(k//3)),(.09,.03,.07),'signwhite',.01,(-14,0,0)) for k in range(6)]; box((.25,1.06,-.42),(.24,.03,.12),'button',.01,(-14,0,0)); box((0,.62,-.34),(.7,.18,.05),'inside',.02); box((0,2.4,.0),(1.2,.14,.95),'orange',.05); box((.0,.35,-.34),(.8,.12,.04),'orange',.02)
done('Terminal')

# ---- sand sales tower with conveyor to the right (+x)
F=-2.25
prism(cham(5.2,4.7,.35),0,.3,'dark'); prism(cham(5.0,4.5,.35),.25,2.6,'plaster'); box((0,2.62,0),(5.2,.22,4.7),'plaster2',.05)
for sx in (-1,1):
    for sz in (-1,1): box((sx*2.1,3.95,sz*1.85),(.75,2.6,.75),'plaster',.06); box((sx*2.13,3.75,sz*1.88),(.86,.62,.86),'orange',.06); box((sx*2.2,.42,sz*1.95),(.8,.6,.8),'orange',.05)
box((0,3.95,1.95),(3.6,2.5,.14),'tank',.01); box((0,2.76,0),(3.7,.1,3.8),'inside',.01)
for z in (-1.98,): box((0,3.95,z),(3.5,2.45,.04),'glass',.002)
box((-2.2,3.95,0),(.04,2.45,3.1),'glass',.002)
for y in (2.85,5.05): box((0,y,-1.98),(3.6,.16,.18),'dark',.03); box((-2.2,y,0),(.18,.16,3.2),'dark',.03)
box((2.2,3.0,0),(.2,.5,3.0),'plaster',.03); box((2.2,4.95,0),(.2,.3,3.0),'plaster',.03); [box((2.2,3.95,s*1.15),(.2,2.4,.8),'plaster',.03) for s in (-1,1)]
box((0,5.35,0),(5.3,.5,4.8),'plaster',.08); box((0,5.62,0),(4.6,.14,4.1),'plaster2',.05)
cyl((-1.0,6.5,.6),(1.0,6.5,.6),.62,.62,'mid',.10); [ring((x,6.5,.6),.64,.07,'dark','x') for x in (-.75,0,.75)]; box((0,5.95,.6),(1.6,.6,1.0),'dark',.05)
tube([(-2.75,.3,.9),(-2.75,2,.9),(-2.75,4.7,.9),(-2.6,5.25,.9),(-2.1,5.3,.9)],.2,'mid'); [ring((-2.75,y,.9),.22,.05,'dark') for y in (.4,2.2,4)]
sign((0,6.15,F+.05),5.3,1.3); T('SELL SAND',(.42,6.13,F-.15),.92,'signwhite'); cyl((-2.02,6.15,F-.07),(-2.02,6.15,F-.16),.40,.40,'orange',.03); ring((-2.02,6.15,F-.16),.33,.02,'signwhite','z'); T('$',(-2.02,6.15,F-.17),.58,'signwhite')
box((0,1.45,F-.04),(3.3,1.85,.18),'mid',.10); box((0,1.45,F-.11),(3.1,1.65,.12),'dark',.08); box((0,1.0,F-.2),(2.3,.56,.12),'button',.09); T('DUMP IT  >',(0,1.0,F-.27),.36,'signwhite')
A=Vector((7.55,.75,0)); E=Vector((2.0,4.15,0)); L=(E-A).length; an=math.degrees(math.atan2(E.y-A.y,E.x-A.x))+180; M=(A+E)/2
box(M,(L,.08,1.15),'tyre',.01,(0,0,an)); [box(M+Vector((0,.06,s*.68)),(L+.1,.46,.17),'plaster',.05,(0,0,an)) for s in (-1,1)]; [box(M+Vector((0,-.20,s*.68)),(L+.1,.10,.20),'orange',.03,(0,0,an)) for s in (-1,1)]
for k in range(11): p=A.lerp(E,(k+.5)/11); cyl((p.x,p.y-.1,-.6),(p.x,p.y-.1,.6),.08,.08,'steel')
for t in (.22,.52,.80):
    p=A.lerp(E,t)
    for s in (-1,1): box((p.x,(p.y-.25)/2,s*.68),(.18,p.y-.25,.18),'dark',.03); box((p.x,.05,s*.68),(.4,.1,.4),'dark',.02)
    if t>.3: tube([(p.x,.2,-.68),(p.x,p.y-.5,.68)],.04,'dark',res=8)
lathe([(.62,.0),(1.55,.95),(1.68,.95),(1.68,1.08),(1.46,1.08),(.55,.12),(0,.10)],'orange',(8.0,.12,0),(0,45,0),4); [box((8.0+a*.95,.35,b*.95),(.16,.75,.16),'dark',.03) for a in (-1,1) for b in (-1,1)]
done('SellTower',UV,30)

# ---- upgrade kiosk
F=-1.45
box((0,.08,0),(6.0,.16,3.3),'dark',.04); box((0,1.5,.95),(5.6,2.8,.9),'plaster',.06)
for s in (-1,1): box((s*2.55,1.5,-.1),(.75,2.9,2.7),'plaster',.06); box((s*2.95,1.5,F+.12),(.14,2.9,.3),'orange',.03); box((s*2.55,.3,-.1),(.85,.45,2.8),'plaster2',.04)
box((0,.6,-.4),(4.5,1.1,1.7),'plaster2',.04); box((0,1.10,F-.02),(4.4,.16,.55),'orange',.04); box((0,1.85,F+.30),(4.4,1.42,.3),'mid',.08); box((0,1.85,F+.14),(4.15,1.18,.06),'screen',.03)
prism(cham(6.5,3.8,.12),2.9,3.35,'orange',(0,0),1,.08); prism(cham(6.4,3.7,.12),3.33,3.75,'orange',(0,0),.72,.06)
sign((0,3.5,F-.42),4.1,1.1); T('UPGRADES',(.36,3.47,F-.61),.74,'signwhite')
box((-1.55,3.36,F-.60),(.20,.42,.06),'signwhite',.02); bm=bmesh.new(); vs=[bm.verts.new(v) for v in ((-1.86,3.52,F-.62),(-1.24,3.52,F-.62),(-1.55,3.86,F-.62))]; vs2=[bm.verts.new(v.co+Vector((0,0,.06))) for v in vs]; bm.faces.new(vs); bm.faces.new(vs2); [bm.faces.new((vs[i],vs[(i+1)%3],vs2[(i+1)%3],vs2[i])) for i in range(3)]; place(bm,(0,0,0)); finish(bm,'signwhite')
z=F+.08
tube([(-1.35+math.cos(a)*.34,1.95+math.sin(a)*.34,z) for a in [math.radians(200-22*k) for k in range(11)]],.028,'icon',smooth=False); tube([(-1.35,1.93,z),(-1.17,2.12,z)],.03,'icon'); ell((-1.35,1.93,z),(.11,.11,.06),'icon'); [tube([(-1.35+math.cos(a)*.22,1.95+math.sin(a)*.22,z),(-1.35+math.cos(a)*.28,1.95+math.sin(a)*.28,z)],.016,'icon',smooth=False) for a in (.2,.9,1.57,2.3,2.95)]
hx=[(math.cos(math.radians(30+60*k))*.36,math.sin(math.radians(30+60*k))*.36+1.98) for k in range(6)]
for a,b in zip(hx,hx[1:]+hx[:1]): tube([(a[0],a[1],z),(b[0],b[1],z)],.028,'icon',smooth=False)
for k in (0,2,4): tube([(0,1.98,z),(hx[k][0],hx[k][1],z)],.028,'icon',smooth=False)
box((1.27,1.95,z),(.36,.62,.05),'icon',.03); box((1.27,2.10,z-.03),(.24,.18,.04),'screen',.01); box((1.27,1.63,z),(.5,.07,.05),'icon',.01); tube([(1.45,1.95,z),(1.56,1.93,z),(1.58,1.75,z),(1.68,1.75,z),(1.68,2.1,z),(1.56,2.22,z)],.024,'icon')
crate((3.75,.0,.4),(.95,.8,.95)); crate((3.75,.8,.45),(.8,.7,.8),'crate',12); crate((3.7,0,-.75),(.75,1.15,.6),'orange'); crate((-3.6,0,.3),(.75,1.0,.8)); crate((3.1,0,-2.0),(.9,.5,.65),'crate',-10)
done('Kiosk',UV,30)
# podium for the next tool
prism(cham(1.7,1.7,.4),0,.25,'dark'); prism(cham(1.45,1.45,.35),.2,.75,'plaster'); prism(cham(1.55,1.55,.38),.72,.86,'orange'); done('Podium',UV,30)

# ---- odds and ends
box((0,.18,0),(.75,.36,.75),'concrete',.05); box((0,.45,0),(.36,.3,.36),'dark',.04); box((0,2.8,0),(.17,4.9,.17),'dark',.03); box((0,5.2,-.3),(.12,.12,.8),'dark',.02); box((0,5.28,-.75),(1.0,.22,.72),'dark',.05,(-16,0,0)); box((0,5.16,-.78),(.82,.06,.55),'lampwhite',.02,(-16,0,0)); done('Lamp')
crate((0,0,0),(1,.9,1)); done('Crate'); crate((0,0,0),(1.5,.6,.9),'orange'); done('CrateLow')
lathe([(0,0),(.33,0),(.35,.03),(.35,.30),(.37,.33),(.35,.36),(.35,.62),(.37,.65),(.35,.68),(.35,.95),(.33,.98),(0,.96)],'barrel'); ring((0,.5,0),.355,.03,'orange'); done('Barrel')
for x in (-.75,.75):
    for z in (-.3,.3): box((x,1.05,z),(.09,2.1,.09),'dark',.02)
for y in (.25,.95,1.65): box((0,y,0),(1.6,.07,.7),'mid',.02)
box((-.35,.55,0),(.6,.5,.5),'crate',.04); box((.35,1.2,0),(.6,.42,.5),'orangedark',.04); box((-.3,1.18,0),(.45,.38,.5),'mid',.04); box((.1,1.86,0),(.7,.34,.5),'crate',.04); done('Rack')
def capsule(pts,r,m):
    P=[Vector(p) for p in pts]; tube(P,r,m,res=10); ell(P[-1],(2*r,2*r*1.1,2*r),m,u=10,v=8)
capsule([(0,-.2,0),(.02,1,0),(0,2.4,0)],.24,'cactus'); capsule([(0,1.05,0),(.5,1.0,.03),(.62,1.25,.03),(.62,1.95,.03)],.15,'cactus'); capsule([(0,.8,0),(-.45,.78,0),(-.56,1.0,0),(-.56,1.5,0)],.14,'cactus'); done('Cactus',UV,12)
for n,sd,sx,sy in (('Rock1',1,1.0,.62),('Rock2',7,1.15,.8)):
    bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=2,radius=1)
    for v in bm.verts: k=1+.32*noise.noise(v.co*1.3+Vector((sd,0,0))); v.co=Vector((v.co.x*sx*k,v.co.z*sy*k*1.1,v.co.y*.85*k))
    place(bm,(0,0,0)); finish(bm,'rock',.03,1); done(n,UV,8)
bm=bmesh.new(); rows=[]
for y,r in ((-.1,1.35),(.18,1.18),(.30,.98),(.62,.90),(.66,.84),(.98,.76),(1.0,.70)):
    rows.append([bm.verts.new((math.cos(a)*r*(1+.16*noise.noise(Vector((math.cos(a)*1.6,y*.4,math.sin(a)*1.6)))),y,math.sin(a)*r*.7*(1+.16*noise.noise(Vector((math.cos(a)*1.6,y*.4+4,math.sin(a)*1.6)))))) for a in [k*math.tau/18 for k in range(18)]])
for a,b in zip(rows,rows[1:]): [bm.faces.new((a[k],a[(k+1)%18],b[(k+1)%18],b[k])) for k in range(18)]
bm.faces.new(rows[-1]); place(bm,(0,0,0)); finish(bm,'mesa'); done('Mesa',UV,8)
for k in range(11): a=k*2.4; l=.35+.25*random.random(); tube([(0,-.05,0),(math.cos(a)*.12,l*.6,math.sin(a)*.12),(math.cos(a)*.3,l,math.sin(a)*.3)],[.035,.028,.003],'grass',res=5)
done('Grass')

with open(OUT+'/base.txt','w') as f:
    for n in mats: f.write('%s %g %g %g %g %g - %g\n'%(n,*COL[n],dict(glass=.95,carpaint=.7,carglass=.9,steel=.65,screen=.8).get(n,.22),.8 if n=='steel' else 0,EMIT.get(n,0)))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=OUT+'/base.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,mesh_smooth_type='FACE',use_tspace=False,add_leaf_bones=False)

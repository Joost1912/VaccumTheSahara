# Machines and upgrade props (the tools are in Art/Tools). Unity-style coordinates; machines and tools point towards +z.
import os
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = HERE+'/base.py' if os.path.exists(HERE+'/base.py') else HERE+'/../../Base/Source~/base.py'
src2 = open(BASE,encoding='utf8').read(); src2 = src2[:src2.index('# ---- garages')]
_me = __file__; __file__ = os.path.abspath(BASE); exec(src2); __file__ = _me
COL.update(gold=(1,.74,.20),elephant=(.50,.52,.60),elephin=(.86,.58,.62),purple=(.50,.24,.72),purplelight=(.74,.50,.92),shark=(.34,.46,.62),swirl=(.90,.70,.42),can=(.16,.55,.60),hole=(.01,.01,.02),
  glowblue=(.25,.65,1),glowgreen=(.35,1,.40),glowpurple=(.72,.35,1),glowhot=(1,.45,.10),harvest=(.20,.52,.24),bristle=(1,.74,.12),mole=(.34,.23,.20),moleskin=(.95,.55,.55),ufo=(.62,.68,.78),
  moon=(.72,.72,.70),key=(.92,.92,.90),coffee=(.22,.11,.05),beam=(.45,1,.65),glassgreen=(.6,1,.75),toxic=(.55,.95,.15))
EMIT.update(glowblue=1.8,glowgreen=1.7,glowpurple=1.8,glowhot=2.2,beam=.5,toxic=.9)
F0=(0,0,0)
def handle(y=0,z=0,h=.0): tube([(0,y-.16,z-.16),(0,y,z-.13),(0,y,z+.13),(0,y-.16,z+.16)],.035,'black')
def eyes(x,y,z,s,look=.0):
    for q in (-1,1): ell((q*x,y,z),(s,s,s),'eyewhite'); ell((q*x+look,y,z+s*.36),(s*.5,s*.5,s*.36),'black')
def nozzle(a,b,r1,r2,m,rim='black'): cyl(a,b,r1,r2,m); cyl(b,Vector(b)+(Vector(b)-Vector(a)).normalized()*.03,r2+.015,r2+.015,rim)

# ================================================================== machines, wheels on the ground, nose towards +z
COL.update(paint=(.86,.09,.07),racer=(.98,.74,.06),petal=(.30,.31,.36),tweed=(.47,.36,.22),tweeddark=(.30,.21,.13),board=(.07,.07,.12),cowwhite=(.95,.93,.89),cowblack=(.06,.055,.06),udder=(.97,.56,.62),hair=(.55,.27,.08),comb=(.95,.32,.55),brow=(.60,.58,.56),hoof=(.16,.13,.12),harvestdark=(.10,.30,.14))
def grid(fn,nu,nv,m,thick=0):
    bm=bmesh.new(); V=[[bm.verts.new(Vector(fn(i/nu,j/nv))) for i in range(nu+1)] for j in range(nv+1)]
    for j in range(nv):
        for i in range(nu): bm.faces.new((V[j][i],V[j][i+1],V[j+1][i+1],V[j+1][i]))
    if thick: bm.normal_update(); bmesh.ops.solidify(bm,geom=bm.faces[:],thickness=thick)
    place(bm,F0); return finish(bm,m)
def lidded(x,y,z,s,lid,low=20,look=(0,0),p=.46):
    """a big round eye; the lid ends low degrees above the middle"""
    ell((x,y,z),(s,s,s),'eyewhite',F0,32,20); ell((x+look[0],y+look[1],z+s*.39),(s*p,s*p,s*.26),'black',F0,20,12); ell((x+look[0]+s*.10,y+look[1]+s*.11,z+s*.50),(s*.13,s*.13,s*.06),'eyewhite',F0,10,8); R=s*.545
    grid(lambda u,v:(x+math.cos(u*math.pi)*R,y+math.sin(u*math.pi)*R*math.sin(math.radians(low+(200-low)*v)),z+math.sin(u*math.pi)*R*math.cos(math.radians(low+(200-low)*v))),24,16,lid,.012)
def arch(x,w,cy,cz,r,a0,a1,m,th=.03):
    """a mudguard over a wheel"""
    A=lambda u:math.radians(a0+(a1-a0)*u); grid(lambda u,v:(x-w/2+w*v,cy+math.sin(A(u))*r,cz+math.cos(A(u))*r),20,2,m,th); [tube([(x+q*w/2,cy+math.sin(A(k/14))*r,cz+math.cos(A(k/14))*r) for k in range(15)],th*.62,m,smooth=False,res=8) for q in (-1,1)]
def bolts(c,R,n,r,m='steel',axis='z'):
    for k in range(n): a=k*math.tau/n; o={'z':(math.cos(a)*R,math.sin(a)*R,0),'y':(math.cos(a)*R,0,math.sin(a)*R)}[axis]; ell(Vector(c)+Vector(o),(r,r,r),m,F0,8,6)

# --- helpers for sheet metal
def plate(pts,w,m,bevel=.03,x=0,wide=None,seg=2):
    """side view (z,y) pulled out to the width w; wide(y) makes it narrower or wider over the height"""
    bm=bmesh.new(); k=wide or (lambda z,y:1); A=[[bm.verts.new((x+s*w/2*k(z,y),y,z)) for z,y in pts] for s in (-1,1)]; n=len(pts)
    bm.faces.new(A[0]); bm.faces.new(A[1]); [bm.faces.new((A[0][i],A[0][(i+1)%n],A[1][(i+1)%n],A[1][i])) for i in range(n)]
    place(bm,F0); return finish(bm,m,bevel,seg)
def hazard(c,w,h,n,e=(0,0,0),d=.02):
    """orange and dark stripes; w along x before turning"""
    R=rotm(e); box(c,(w,h,d),'orange',.006,e)
    for k in range(n):
        x=-w/2+w*(k+.5)/n; bm=bmesh.new(); q=w/n*.25; t=h*.48; F=[(x-q-t*.5,-t),(x+q-t*.5,-t),(x+q+t*.5,t),(x-q+t*.5,t)]; F=[(max(-w/2+.005,min(w/2-.005,a)),b) for a,b in F]
        V=[[bm.verts.new((a,b,z)) for a,b in F] for z in (0,d*.5+.006)]; bm.faces.new(V[0]); bm.faces.new(V[1]); [bm.faces.new((V[0][i],V[0][(i+1)%4],V[1][(i+1)%4],V[1][i])) for i in range(4)]; place(bm,c,e); finish(bm,'dark')
def lamp(c,r,axis=1,m='lampwhite'):
    x,y,z=c; cyl((x,y,z-.07*axis),(x,y,z+.03*axis),r*1.22,r*1.22,'dark',.015,28); ring((x,y,z+.03*axis),r*1.1,r*.14,'steel','z',1,28); cyl((x,y,z),(x,y,z+.038*axis),r,r*.9,m,.008,28)
def coil(a,b,r,n,t,m):
    a,b=Vector(a),Vector(b); d=(b-a); q=Vector((0,1,0)).rotation_difference(d.normalized()); tube([a+d*(k/(n*10))+q@Vector((math.cos(k*.628)*r,0,math.sin(k*.628)*r)) for k in range(n*10+1)],t,m,smooth=False,res=8)
def tyre(r,w,n,name,rim,cap):
    """chunky off-road tyre on a dished steel rim"""
    b=w*.20; lathe([(r*.60,-w*.44),(r*.72,-w*.50),(r*.90,-w*.49),(r*.955,-w*.40),(r*.955,w*.40),(r*.90,w*.49),(r*.72,w*.50),(r*.60,w*.44)],'tyre',F0,(0,0,90),48)
    for k in range(n):
        a=k*math.tau/n
        for s in (-1,1):
            t=a+(s*.25)*math.tau/n; box((s*w*.25,math.sin(t)*r*.965,math.cos(t)*r*.965),(w*.44,r*.085,r*.17),'tyre',.012,(-math.degrees(t)+90,s*14,0)); box((s*w*.475,math.sin(t)*r*.90,math.cos(t)*r*.90),(w*.07,r*.13,r*.13),'tyre',.01,(-math.degrees(t)+90,0,0))
    for s in (-1,1):
        lathe([(r*.64,0),(r*.64,w*.05),(r*.585,w*.055),(r*.55,-w*.06),(r*.40,-w*.13),(r*.24,-w*.08),(r*.22,w*.02),(0,w*.03)],rim,(s*w*.46,0,0),(0,0,-s*90),40); ring((s*w*.50,0,0),r*.615,r*.022,'steel','x',1,40)
        for k in range(8): a=k*math.tau/8; cyl((s*w*.36,math.sin(a)*r*.47,math.cos(a)*r*.47),(s*w*.385,math.sin(a)*r*.47,math.cos(a)*r*.47),r*.055,r*.055,'dark',.004,16)
        for k in range(6): a=k*math.tau/6+.2; cyl((s*w*.44,math.sin(a)*r*.15,math.cos(a)*r*.15),(s*w*.52,math.sin(a)*r*.15,math.cos(a)*r*.15),r*.026,r*.026,'steel',.003,10)
        cyl((s*w*.44,0,0),(s*w*.58,0,0),r*.095,r*.075,cap,.01,24)
    done(name,UV,35)
tyre(.42,.34,18,'WheelB','orange','dark'); tyre(.46,.34,20,'WheelT','plaster2','orange'); tyre(.62,.46,22,'WheelL','orange','dark')

# --- 1 the buggy: a tube frame with a big engine at the back
plate([(1.50,.44),(1.66,.60),(1.58,.78),(.92,.96),(.62,1.00),(-.72,1.00),(-.84,.42)],1.12,'plaster',.05,0,lambda z,y:.62 if z>1.2 else 1); plate([(1.0,.36),(1.0,.47),(-1.45,.47),(-1.45,.36)],.90,'dark',.03)
plate([(1.30,.905),(.60,1.045),(.55,1.015),(1.28,.86)],.50,'orange',.01,0,lambda z,y:.72 if z>1.2 else 1); T('01',(0,.985,.98),.30,'signwhite',.006,(-79,0,0))
for s in (-1,1):
    plate([(.50,.58),(.50,.92),(-.68,.92),(-.68,.58)],.05,'orange',.02,s*.565); T('SAND FLEA',(s*.592,.755,-.09),.20,'signwhite',.006,(0,s*90,0)); box((s*.62,.44,-.12),(.20,.07,1.15),'dark',.03); [box((s*.62,.48,-.5+.19*k),(.17,.02,.05),'steel',.006) for k in range(5)]
    # cage
    A=[(s*.52,.98,.66),(s*.46,1.98,.14),(s*.46,2.02,-.58),(s*.50,1.02,-1.42)]; [tube([A[k],A[k+1]],.036,'dark',smooth=False) for k in range(3)]; [ell(p,(.095,.095,.095),'dark',F0,14,10) for p in A]; tube([A[2],(s*.53,.96,-.62)],.034,'dark'); tube([(s*.515,1.30,-.60),(s*.492,1.42,-1.08)],.026,'dark')
    # lights, arms and springs
    lamp((s*.235,.70,1.63),.095); tube([(s*.30,.46,1.45),(s*.34,.48,1.78)],.026,'steel',smooth=False)
    for z,t in ((1.10,.84),(-1.02,.98)):
        [tube([(s*.34,y,z+q*.20),(s*.68,.43,z)],.026,'steel',smooth=False) for q in (-1,1) for y in (.42,.56)]; top=(s*.40,t+.12,z); low=(s*.60,.50,z); cyl(top,low,.034,.034,'steel',.004,14); coil((s*.415,t+.08,z),(s*.585,.55,z),.070,6,.016,'orange'); ell(top,(.10,.10,.10),'dark',F0,12,8)
        arch(s*.80,.38,.42,z,.52,38,142,'plaster',.03); tube([(s*.56,.80,z),(s*.70,.92,z)],.020,'dark',smooth=False)
    tube([(s*.26,.66,-1.20),(s*.36,.62,-1.42),(s*.34,.80,-1.62),(s*.30,1.12,-1.66),(s*.30,1.22,-1.72)],[.045,.048,.05,.055,.062],'chrome',res=18); cyl((s*.30,1.215,-1.717),(s*.30,1.222,-1.722),.05,.05,'inside',0,16); box((s*.30,.86,-1.48),(.14,.08,.03),'beacon',.02)
tube([(-.50,.50,1.62),(-.42,.48,1.80),(.42,.48,1.80),(.50,.50,1.62)],.040,'dark',smooth=False); tube([(-.34,.48,1.78),(-.30,.88,1.74),(.30,.88,1.74),(.34,.48,1.78)],.026,'steel',smooth=False)
for p in ((.46,1.98,.14),(.46,2.02,-.58)): tube([(-p[0],p[1],p[2]),p],.036,'dark',smooth=False)
tube([(-.50,1.02,-1.42),(.50,1.02,-1.42)],.034,'dark'); tube([(-.49,1.40,-.60),(.49,1.40,-.60)],.028,'dark'); plate([(.16,2.02),(.14,2.065),(-.60,2.10),(-.62,2.06)],.94,'orange',.015); [box((x,2.095,-.22),(.05,.02,.62),'plaster',.006,(3,0,0)) for x in (-.28,0,.28)]
box((0,2.10,.20),(.86,.05,.07),'dark',.02); [lamp((x,2.155,.21),.070) for x in (-.33,-.11,.11,.33)]
box((0,1.08,-.60),(.66,.62,.14),'dark',.06,(-8,0,0)); box((0,1.12,-.535),(.44,.46,.06),'orangedark',.04,(-8,0,0)); box((0,1.44,-.66),(.36,.16,.12),'dark',.05,(-8,0,0))
plate([(.66,.98),(.62,1.12),(.40,1.14),(.36,.98)],.86,'dark',.03); [cyl((x,1.10,.375),(x,1.105,.355),.055,.055,'signwhite',.004,20) for x in (-.26,-.10)]; box((.20,1.08,.362),(.24,.07,.02),'screen',.01); tube([(0,1.02,.46),(0,1.17,.26)],.024,'dark'); ring((0,1.19,.235),.155,.022,'black','z',1,30); tube([(-.15,1.19,.235),(.15,1.19,.235)],.016,'steel'); tube([(.40,1.0,.10),(.42,1.20,.06)],.014,'steel'); ell((.42,1.22,.055),(.06,.06,.06),'orange',F0,12,8)
# engine and nitro
box((0,.74,-1.10),(.56,.36,.62),'mid',.05); [box((0,.58+.06*k,-1.10),(.60,.022,.66),'dark',.006) for k in range(6)]; box((0,.99,-1.06),(.34,.14,.44),'steel',.04); cyl((0,1.06,-1.06),(0,1.18,-1.06),.17,.17,'orange',.02,30); ring((0,1.12,-1.06),.172,.012,'dark'); cyl((0,1.18,-1.06),(0,1.20,-1.06),.12,.12,'steel',.006)
for s in (-1,1): [cyl((s*.22,.86,-1.26+.16*k),(s*.34,.98,-1.26+.16*k),.058,.050,'steel',.006,18) for k in range(3)]; [tube([(s*.33,.97,-1.26+.16*k),(s*.40,.88,-1.26+.16*k),(s*.30,.68,-1.24+.05*k)],.020,'chrome',res=10) for k in range(3)]
cyl((0,.66,-1.42),(0,.66,-1.46),.20,.20,'dark',.01); [box((math.cos(k*1.257)*.10,.66+math.sin(k*1.257)*.10,-1.47),(.19,.05,.015),'steel',.004,(0,0,math.degrees(k*1.257))) for k in range(5)]
cyl((-.16,1.34,-.78),(.16,1.34,-.78),.075,.075,'paint',.03,24); cyl((.16,1.34,-.78),(.22,1.34,-.78),.03,.03,'steel',.005,14); T('NITRO',(0,1.34,-.857),.072,'signwhite',.004); tube([(.22,1.34,-.78),(.30,1.20,-.90),(.14,1.10,-1.02)],.012,'dark',res=8)
tube([(-.44,1.02,-1.36),(-.46,1.8,-1.42),(-.46,2.42,-1.50)],.011,'dark',res=8); grid(lambda u,v:(-.46+.03*math.sin(u*6.3),2.24+.17*v,-1.49-.26*u),12,6,'orange',.008); done('Buggy',UV,35)

# --- the sand turret on its roof. Turret: the tub, it turns left and right. TurretGun1-3: tip up and down around the origin. TurretTank: stays on the back.
lathe([(0,.0),(.52,.0),(.56,.05),(.46,.06),(0,.06)],'dark',res=48); lathe([(0,.06),(.56,.06),(.66,.12),(.67,.46),(.71,.50),(.71,.56),(.61,.56),(.59,.48),(.58,.14),(0,.12)],'plaster',res=56); ring((0,.53,0),.665,.045,'orange',res=56)
for k in range(12):
    a=(k+.5)*math.tau/12; ell((math.cos(a)*.668,.20,math.sin(a)*.668),(.035,.035,.035),'steel',F0,8,6)
for s in (-1,1):
    box((s*.17,.66,.70),(.06,.36,.14),'dark',.02); cyl((s*.13,.80,.72),(s*.235,.80,.72),.065,.065,'steel',.008,20); box((s*.34,.34,.58),(.15,.20,.03),'orange',.01,(0,s*30,0)); box((s*.655,.32,0),(.05,.17,.66),'orange',.012); T('SAND TURRET',(s*.684,.32,0),.088,'signwhite',.006,(0,s*90,0))
box((0,.56,.66),(.44,.08,.20),'dark',.02); tube([(-.42,.56,-.44),(-.40,1.02,-.56),(.40,1.02,-.56),(.42,.56,-.44)],.028,'dark'); box((0,.95,-.56),(.56,.24,.07),'orangedark',.03); done('Turret',UV,35)
def grips(y=0,z=-.04):
    for s in (-1,1): tube([(s*.12,y,z+.06),(s*.27,y,z+.02)],.020,'steel',smooth=False); tube([(s*.27,y-.10,z),(s*.27,y+.10,z+.03)],.032,'black',smooth=False)
# 1: somebody's vacuum cleaner with a very long pipe
cyl((0,0,-.16),(0,0,.34),.125,.125,'orange',.03,32); [ring((0,0,z),.128,.012,'dark','z',1,32) for z in (-.08,.24)]; cyl((0,0,-.20),(0,0,-.15),.085,.11,'dark',.01,28); cyl((0,0,.34),(0,0,.44),.105,.075,'dark',.01,28); cyl((0,0,.42),(0,0,1.02),.062,.062,'chrome',.006,24); ring((0,0,.72),.066,.014,'orange','z',1,24); lathe([(.062,0),(.075,.06),(.17,.20),(.19,.24),(.17,.24),(.06,.08),(0,.06)],'dark',(0,0,1.0),(90,0,0),36)
tube([(0,-.12,.05),(0,-.30,.02),(.10,-.40,-.10)],.045,'tyre'); box((0,.135,.08),(.05,.03,.20),'dark',.01); grips(); done('TurretGun1',UV,35)
# 2: two of them, and a proper motor
box((0,0,.06),(.34,.25,.50),'plaster',.05); box((0,.13,.06),(.20,.05,.42),'orange',.02); [box((0,.16,-.08+.07*k),(.16,.02,.03),'dark',.004) for k in range(5)]
for s in (-1,1): cyl((s*.13,0,.28),(s*.13,0,.40),.115,.095,'dark',.012,28); cyl((s*.13,0,.38),(s*.13,0,1.10),.080,.080,'steel',.006,28); [ring((s*.13,0,z),.084,.014,'orange','z',1,28) for z in (.52,.66,.80)]; lathe([(.08,0),(.09,.05),(.155,.20),(.17,.24),(.15,.24),(.07,.07),(0,.05)],'dark',(s*.13,0,1.08),(90,0,0),32); tube([(s*.10,-.10,0),(s*.16,-.32,-.02),(s*.12,-.42,-.12)],.042,'tyre')
box((0,0,.90),(.16,.06,.10),'dark',.01); grips(); done('TurretGun2',UV,35)
# 3: a horn that swallows dunes
cyl((0,0,-.18),(0,0,.34),.19,.19,'plaster',.04,40); [ring((0,0,z),.195,.018,'orange','z',1,40) for z in (-.08,.24)]; cyl((0,0,-.22),(0,0,-.17),.12,.16,'dark',.01,32)
lathe([(.15,.30),(.13,.50),(.15,.72),(.22,.94),(.34,1.16),(.50,1.34),(.545,1.38),(.53,1.41),(.47,1.37),(.30,1.20),(.18,.98),(.09,.74),(0,.70)],'plaster',F0,(90,0,0),56); ring((0,0,1.385),.525,.032,'orange','z',1,56); lathe([(.462,1.372),(.295,1.205),(.172,.98),(0,.80)],'dark',(0,0,.006),(90,0,0),48); ell((0,0,.96),(.24,.24,.08),'glowblue')
for z,r in ((.46,.155),(.62,.160),(.80,.195)): ring((0,0,z),r+.03,.026,'glowblue','z',1,40)
for k in range(4):
    a=k*math.tau/4+.785; tube([(math.cos(a)*.18,math.sin(a)*.18,.30),(math.cos(a)*.25,math.sin(a)*.25,.62),(math.cos(a)*.37,math.sin(a)*.37,1.12)],.018,'steel')
for s in (-1,1): tube([(s*.12,-.14,0),(s*.20,-.34,-.02),(s*.14,-.44,-.14)],.050,'tyre')
grips(); done('TurretGun3',UV,35)
# the glass drum lies across the engine, the sand inside is the heap of the vehicle
cyl((-.40,1.70,-1.16),(.40,1.70,-1.16),.33,.33,'carglass' if 'carglass' in COL else 'glass',.01,44); [cyl((s*.38,1.70,-1.16),(s*.46,1.70,-1.16),.355,.34,'orange',.02,44) for s in (-1,1)]; [ring((x,1.70,-1.16),.335,.014,'dark','x',1,44) for x in (-.13,.13)]
for s in (-1,1): tube([(s*.36,1.40,-1.16),(s*.42,1.16,-1.12),(s*.40,1.00,-1.06)],.030,'dark'); box((s*.42,1.40,-1.16),(.07,.10,.42),'dark',.02)
tube([(0,2.02,-1.10),(0,2.18,-1.00),(0,2.16,-.74),(0,2.14,-.60)],.055,'tyre'); ring((0,2.02,-1.12),.07,.018,'orange'); done('TurretTank',UV,35)

# --- 2 the harvester (rollers are separate)
box((0,.70,-.25),(1.06,.34,3.0),'dark',.06); plate([(1.28,.86),(1.34,1.02),(1.24,1.16),(-.36,1.16),(-.36,.80),(1.0,.80)],1.44,'plaster',.05); plate([(-.30,.80),(-.30,1.36),(-1.96,1.36),(-1.96,1.02),(-1.70,.80)],1.34,'plaster',.05)
for s in (-1,1):
    # hopper: leaning walls with ribs, open at the top
    grid(lambda u,v:(s*(.70+.40*v**.8),1.30+.92*v,-1.92+1.54*u),8,8,'plaster',.05); [tube([(s*(.72+.40*(j/7)**.8),1.30+.92*j/7,-1.84+.276*k) for j in range(8)],.026,'plaster2',smooth=False,res=8) for k in range(6)]; box((s*1.075,1.93,-1.15),(.04,.30,1.16),'orange',.02,(0,0,-s*17)); T('THE BIG COMB',(s*1.112,1.93,-1.15),.145,'signwhite',.014,(0,s*90,0))
    arch(s*1.03,.54,.62,.42,.745,12,150,'orange',.045); tube([(s*.60,1.0,.42),(s*.86,1.30,.42)],.03,'dark'); arch(s*.86,.34,.44,-1.45,.56,30,140,'plaster',.03); cyl((s*.50,.62,.42),(s*.86,.62,.42),.10,.10,'steel',.01); cyl((s*.40,.44,-1.45),(s*.74,.44,-1.45),.065,.065,'steel',.01)
    # cabin: slim posts and lots of glass
    for (z0,z1) in ((1.18,1.06),(-.24,-.22)): box((s*.60,1.86,(z0+z1)/2),(.075,1.42,.085),'dark',.02,(-math.degrees(math.atan2(z0-z1,1.42)),0,0))
    box((s*.60,1.22,.46),(.06,.14,1.46),'plaster',.02); grid(lambda u,v:(s*.60,1.27+1.22*v,-.18+(1.28-.10*v)*u),2,2,'glass',.01); box((s*.635,1.78,.02),(.03,.05,.20),'steel',.01)
    tube([(s*.62,2.30,1.08),(s*.90,2.34,1.16),(s*.94,2.24,1.16)],.018,'dark',res=8); box((s*.95,2.06,1.15),(.17,.32,.05),'dark',.03); box((s*.95,2.06,1.122),(.14,.28,.01),'chrome',.02)
    lamp((s*.46,.98,1.34),.085); [lamp((s*x,2.66,1.13),.062) for x in (.18,.46)]; box((s*.56,1.16,-1.985),(.14,.20,.04),'beacon',.02); box((s*.38,1.16,-1.985),(.14,.12,.04),'orange',.02)
    tube([(s*.62,.74,1.20),(s*.96,.52,1.62)],.045,'dark',smooth=False); cyl((s*.52,.86,1.15),(s*.80,.66,1.50),.050,.050,'orange',.008,18); cyl((s*.76,.69,1.45),(s*.90,.58,1.64),.028,.028,'chrome',.004,14)
grid(lambda u,v:((u-.5)*1.18,1.27+1.24*v,1.17-.11*v),2,2,'glass',.01); box((0,1.86,-.30),(1.20,1.36,.06),'plaster',.03); grid(lambda u,v:((u-.5)*.8,1.78+.56*v,-.262),1,1,'carglass',.01)
plate([(1.24,2.53),(1.26,2.60),(1.10,2.70),(-.30,2.70),(-.38,2.60),(-.38,2.53)],1.34,'plaster',.04); plate([(1.27,2.545),(1.275,2.595),(-.39,2.595),(-.39,2.545)],1.38,'orange',.015)
cyl((.46,2.69,-.12),(.46,2.72,-.12),.08,.08,'dark'); ell((.46,2.745,-.12),(.12,.11,.12),'beacon')
[grid(lambda u,v,z=z,d=d:((u-.5)*2*(.70+.40*v**.8),1.30+.92*v,z+d*.06*v),8,8,'plaster',.05) for z,d in ((-1.90,-1),(-.42,1))]; tube([(-1.10,2.22,-1.97),(1.10,2.22,-1.97),(1.10,2.22,-.36),(-1.10,2.22,-.36)],.050,'orange',closed=True,smooth=False,res=12)
hazard((0,1.16,-1.985),.50,.16,5,(0,180,0)); T('02',(0,1.74,-2.005),.46,'orange',.02,(-4,180,0)); box((0,.62,-1.92),(1.5,.16,.14),'dark',.04); box((0,.62,-2.04),(.14,.10,.14),'steel',.03)
# exhaust, air filter, ladder
tube([(-1.14,1.10,-.12),(-1.17,1.5,-.16),(-1.17,2.30,-.16),(-1.17,2.42,-.26)],.05,'chrome',res=18); cyl((-1.17,1.60,-.16),(-1.17,2.06,-.16),.085,.085,'dark',.02,24); [box((-1.17,1.66+.07*k,-.073),(.09,.025,.02),'steel',.006) for k in range(6)]; tube([(-1.14,1.10,-.12),(-.70,1.0,-.10)],.05,'dark')
[box((.95,.40+.20*k,-.34),(.34,.035,.22),'steel',.01) for k in range(4)]; [tube([(1.12,.36,-.34+q*.12),(1.12,1.05,-.34+q*.12),(1.06,1.62,-.34+q*.12)],.018,'orange',res=8) for q in (-1,1)]
# feeder and hood over the roller
plate([(1.05,.84),(1.60,.60),(1.56,.34),(.90,.52)],.86,'mid',.04); [plate([(1.10+.11*k,.845-.048*k),(1.14+.11*k,.828-.048*k),(1.14+.11*k,.80-.048*k),(1.10+.11*k,.815-.048*k)],.90,'dark',.004) for k in range(4)]
grid(lambda u,v:((u-.5)*2.56,.50+math.sin(math.radians(62+78*v))*.47,1.72+math.cos(math.radians(62+78*v))*.47),4,14,'plaster',.045); hazard((0,.915,1.985),2.50,.10,20,(-28,0,0),.03)
box((0,.60,.52+.02),(.9,.1,.1),'dark',.02); tube([(0,1.16,.92),(0,1.62,.78)],.030,'dark'); ring((0,1.68,.755),.16,.022,'black','z',1,30); tube([(-.15,1.68,.755),(.15,1.68,.755)],.016,'steel'); plate([(1.05,1.16),(1.02,1.44),(.90,1.46),(.84,1.16)],.70,'dark',.03); [cyl((x,1.44,.90),(x,1.47,.895),.03,.03,m,.004,14) for x,m in ((-.22,'beacon'),(-.1,'orange'),(.1,'icon'),(.22,'mint'))]; box((0,1.42,-.06),(.60,.50,.12),'dark',.05); done('Harvester',UV,35)
def roller(L,name):
    cyl((-L/2,0,0),(L/2,0,0),.15,.15,'dark',.02); [cyl((s*(L/2-.05),0,0),(s*(L/2-.005),0,0),.34,.34,'orange',.01,36) for s in (-1,1)]; [cyl((s*(L/2-.01),0,0),(s*(L/2+.005),0,0),.12,.12,'steel',.004,20) for s in (-1,1)]
    for q in range(4):
        for k in range(int(L/.10)):
            x=-L/2+.07+.10*k; a=q*math.tau/4+x*1.5; c,s=math.cos(a),math.sin(a); box((x,s*.235,c*.235),(.030,.040,.24),'steel',.006,(-math.degrees(a),0,0),.6)
        tube([(x,math.sin(q*math.tau/4+x*1.5)*.15,math.cos(q*math.tau/4+x*1.5)*.15) for x in [-L/2+.05+(L-.1)*j/24 for j in range(25)]],.030,'orange',smooth=False,res=8)
    done(name,UV,35)
roller(2.70,'Roller'); roller(1.7,'RollerWing')

# --- 3 the dump truck
[box((s*.36,.66,-.15),(.14,.20,4.2),'dark',.03) for s in (-1,1)]; [box((0,.66,z),(.8,.12,.12),'dark',.02) for z in (-2.1,-1.1,.2,.9)]; [cyl((-.80,.46,z),(.80,.46,z),.07,.07,'steel',.01) for z in (1.42,-.62,-1.62)]; [ell((0,.46,z),(.34,.30,.34),'dark') for z in (-.62,-1.62)]
# cabin: closed below, glass above, a real roof
plate([(2.16,.56),(2.24,.70),(2.24,1.32),(2.18,1.46),(.92,1.46),(.92,.94),(1.00,.60),(1.04,.56)],2.10,'plaster',.06); plate([(2.27,1.02),(2.27,1.20),(.90,1.20),(.90,1.02)],2.14,'orange',.02)
plate([(2.02,2.44),(2.02,2.52),(1.86,2.64),(1.0,2.64),(.90,2.54),(.90,2.44)],2.04,'plaster',.05); plate([(2.30,2.36),(2.30,2.41),(1.98,2.50),(1.98,2.44)],1.90,'orange',.012); box((0,1.96,.93),(1.98,1.06,.06),'plaster',.03); grid(lambda u,v:((u-.5)*.9,1.80+.40*v,.966),1,1,'carglass',.008)
for s in (-1,1):
    for z0,z1 in ((2.19,2.00),(.95,.95)): box((s*.985,1.95,(z0+z1)/2),(.09,1.06,.10),'plaster',.025,(-math.degrees(math.atan2(z0-z1,1.06)),0,0))
    grid(lambda u,v:(s*.99,1.46+1.0*v,.99+(1.16-.17*v)*u),2,2,'glass',.01); box((s*1.06,1.30,1.16),(.03,.05,.18),'dark',.01); [tube([(s*1.055,.98,z),(s*1.055,1.44,z)],.008,'dark',res=6) for z in (1.0,2.06)]
    arch(s*.93,.40,.46,1.42,.58,-6,186,'dark',.05);
    box((s*.72,.84,2.25),(.36,.22,.05),'dark',.04); box((s*.77,.84,2.275),(.17,.15,.03),'lampwhite',.025); box((s*.62,.84,2.275),(.08,.13,.03),'orange',.02); [lamp((s*x,2.70,1.80),.065) for x in (.22,.50)]; cyl((s*.84,2.63,1.50),(s*.84,2.67,1.50),.085,.085,'dark'); ell((s*.84,2.70,1.50),(.14,.13,.14),'glowhot')
    tube([(s*1.0,2.30,2.06),(s*1.18,2.32,2.16),(s*1.18,1.72,2.18)],.022,'dark',res=8); box((s*1.18,2.02,2.16),(.16,.44,.07),'dark',.03); box((s*1.18,2.02,2.122),(.13,.38,.01),'chrome',.02)
    box((s*.90,.70,.70),(.30,.44,.34),'dark',.04); [box((s*1.06,.52+.18*k,.70),(.04,.03,.28),'steel',.008) for k in range(3)]; cyl((s*.88,.66,.28),(s*.88,.66,-.02),.17,.17,'steel',.03,28); [ring((s*.88,.66,z),.172,.014,'dark','z',1,28) for z in (.20,.06)]
    tube([(s*1.0,.86,.76),(s*1.03,1.2,.76),(s*1.03,2.62,.76),(s*1.03,2.74,.66)],.055,'chrome',res=18); cyl((s*1.03,1.40,.76),(s*1.03,2.05,.76),.085,.085,'dark',.02,24); [box((s*1.03,1.46+.08*k,.848),(.08,.028,.015),'steel',.006) for k in range(7)]
    # dump bed
    grid(lambda u,v:(s*(.98+.12*v),1.06+1.02*v,-2.30+2.90*u),10,6,'plaster',.06); [tube([(s*1.02,1.08,-2.18+.535*k),(s*1.135,2.04,-2.18+.535*k)],.045,'plaster2',smooth=False,res=4) for k in range(6)]; tube([(s*1.11,2.10,-2.36),(s*1.11,2.10,.62)],.062,'orange',smooth=False); box((s*1.145,1.62,-.85),(.05,.38,1.96),'orange',.02,(0,0,-s*7)); T('BIG BERTHA',(s*1.178,1.62,-.85),.27,'signwhite',.016,(0,s*90,0))
    arch(s*.93,.40,.46,-.62,.55,40,150,'dark',.035); arch(s*.93,.40,.46,-1.62,.55,30,140,'dark',.035); box((s*.93,.52,-2.18),(.36,.34,.03),'black',.01); box((s*.86,.88,-2.42),(.20,.13,.05),'beacon',.02); box((s*.64,.88,-2.42),(.16,.10,.05),'orange',.02); cyl((s*.42,.74,.42),(s*.42,1.06,.02),.065,.065,'orange',.01,18); cyl((s*.42,.98,.12),(s*.42,1.12,-.06),.04,.04,'chrome',.006,16)
grid(lambda u,v:((u-.5)*2*(.96+.11*v),1.46+.95*v,2.195-.18*v),2,2,'glass',.01); [tube([(x,1.50,2.235),(x+.34,1.86,2.15)],.012,'black',res=6) for x in (-.72,.10)]
box((0,1.02,2.255),(1.02,.56,.05),'dark',.04); [box((0,.82+.085*k,2.285),(.92,.030,.03),'steel',.010) for k in range(6)]; T('03',(0,1.37,2.245),.16,'orange',.01,F0); plate([(2.14,.34),(2.34,.38),(2.36,.60),(2.20,.68),(2.06,.66)],2.20,'dark',.04); hazard((0,.50,2.362),1.50,.15,12,(-4,0,0)); [ring((s*.55,.40,2.34),.05,.018,'steel','z',1,16) for s in (-1,1)]
box((0,1.05,-.85),(2.0,.10,2.95),'mid',.03); [box((0,.94,-2.1+.48*k),(1.9,.12,.10),'dark',.02) for k in range(6)]; grid(lambda u,v:((u-.5)*2*(.98+.12*v),1.06+1.40*v,.60+.06*v),4,6,'plaster',.06); tube([(-1.16,2.46,.66),(1.16,2.46,.66)],.055,'orange'); [box((x,1.80,.685),(.08,1.2,.06),'plaster2',.02) for x in (-.66,-.22,.22,.66)]
grid(lambda u,v:((u-.5)*2*(.98+.12*v),1.04+.80*v,-2.33-.05*v),4,4,'orange',.06); tube([(-1.11,1.86,-2.38),(1.11,1.86,-2.38)],.05,'dark'); [box((x,1.44,-2.395),(.07,.78,.05),'orangedark',.02,(-3,0,0)) for x in (-.98,.98)]; T('LOAD HERE',(0,1.60,-2.425),.29,'signwhite',.014,(-3,180,0))
for q in (-1,0,1): bm=bmesh.new(); V=[bm.verts.new((q*.42+a,b,c)) for c in (0,.02) for a,b in ((-.12,1.33),(.12,1.33),(0,1.17))]; bm.faces.new(V[:3]); bm.faces.new(V[3:]); [bm.faces.new((V[i],V[(i+1)%3],V[3+(i+1)%3],V[3+i])) for i in range(3)]; place(bm,(0,0,-2.43)); finish(bm,'signwhite')
hazard((0,.70,-2.36),1.90,.13,14,(0,180,0),.05); box((0,1.30,1.12),(1.5,.36,.12),'dark',.05); box((0,1.72,1.06),(.62,.62,.12),'dark',.06); plate([(2.10,1.46),(2.06,1.62),(1.88,1.64),(1.80,1.46)],1.80,'dark',.03); tube([(0,1.56,1.94),(0,1.72,1.82)],.03,'dark')
R_=.20; tube([(math.cos(k*math.tau/30)*R_,1.74+math.sin(k*math.tau/30)*R_*.62,1.79-math.sin(k*math.tau/30)*R_*.55) for k in range(30)],.022,'black',closed=True,smooth=False,res=10); tube([(-.19,1.74,1.79),(.19,1.74,1.79)],.016,'steel'); done('Truck',UV,35)

# --- 4 the saucer: four turbines around a glass cockpit
lathe([(.0,.50),(.52,.50),(.86,.62),(1.02,.76),(1.02,.84),(.90,.94),(.70,1.02),(.0,1.04)],'plaster',res=64); lathe([(.99,.735),(1.055,.755),(1.055,.845),(.99,.865)],'orange',res=64); lathe([(.50,.49),(.50,.44),(.66,.30),(.72,.30),(.60,.52)],'dark',res=48); ring((0,.315,0),.66,.032,'glowgreen',res=48); lathe([(0,.43),(.50,.45),(.50,.47),(0,.47)],'inside'); [ring((0,.40-.035*k,0),.50+.05*k,.012,'steel',res=40) for k in range(3)]
for k in range(8): a=k*math.tau/8+.3927; c,s=math.cos(a),math.sin(a); tube([(c*.72,1.018,s*.72),(c*.90,.945,s*.90),(c*1.0,.87,s*1.0)],.009,'dark',smooth=False,res=6)
for sx in (-1,1):
    for sz in (-1,1):
        x,z=sx*.92,sz*.92; lathe([(.36,.60),(.43,.56),(.475,.62),(.475,.84),(.43,.90),(.37,.87),(.36,.60)],'plaster',(x,0,z),res=40); ring((x,.885,z),.425,.030,'orange',res=40); ring((x,.575,z),.415,.022,'dark',res=40); [tube([(x+math.cos(a)*.37,.63,z+math.sin(a)*.37),(x-math.cos(a)*.37,.63,z-math.sin(a)*.37)],.018,'dark',smooth=False,res=8) for a in (.785,2.356)]; cyl((x,.58,z),(x,.70,z),.075,.085,'dark',.01,20)
        box((sx*.66,.74,sz*.66),(.34,.15,.50),'mid',.03,(0,sx*sz*45,0)); tube([(sx*.50,.86,sz*.64),(sx*.66,.90,sz*.78)],.02,'orange',res=8); ell((sx*1.262,.74,sz*1.262),(.09,.09,.09),'beacon' if sx<0 else 'glowgreen',F0,14,10)
for k in range(4):
    a=k*math.tau/4; c,s=math.cos(a),math.sin(a); tube([(c*.80,.58,s*.80),(c*1.02,.34,s*1.02),(c*1.10,.06,s*1.10)],.036,'steel',smooth=False); cyl((c*.84,.56,s*.84),(c*1.0,.36,s*1.0),.055,.055,'orange',.008,16); lathe([(0,.0),(.14,.0),(.15,.025),(.09,.055),(0,.07)],'dark',(c*1.10,0,s*1.10),res=24)
ring((0,1.045,0),.66,.045,'dark',res=48); ring((0,1.085,0),.64,.022,'orange',res=48); dm=lambda a:(math.cos(a)*.63,1.07+math.sin(a)*1.06); lathe([dm(k*math.pi/2/14) for k in range(15)],'glass',res=48)
for a0 in (.785,2.356): tube([(math.cos(a0)*dm(t)[0]*1.008,dm(t)[1],math.sin(a0)*dm(t)[0]*1.008) for t in [k*math.pi/20 for k in range(21)]],.018,'dark',smooth=False,res=8)
ring((0,1.07+math.sin(1.0)*1.06,0),math.cos(1.0)*.635,.016,'dark',res=40); cyl((0,2.12,0),(0,2.18,0),.12,.10,'plaster',.01); cyl((0,2.18,0),(0,2.22,0),.05,.04,'dark'); ell((0,2.25,0),(.09,.10,.09),'glowhot')
plate([(.56,1.05),(.52,1.24),(.36,1.28),(.30,1.05)],.56,'dark',.03); [box((-.15+.15*k,1.255,.43),(.11,.02,.09),m,.008,(-14,0,0)) for k,m in enumerate(('screen','icon','orange'))]; box((0,1.22,-.36),(.42,.44,.10),'dark',.05)
box((0,.90,-.985),(.60,.13,.04),'dark',.02,(28,0,0)); T('COW 9000',(0,.905,-1.012),.115,'signwhite',.005,(28,180,0)); T('04',(0,1.0,.80),.22,'orange',.006,(-62,0,0)); [lamp((s*.20,.80,1.035),.055) for s in (-1,1)]; [box((s*.985,.90,0),(.04,.10,.34),'dark',.02,(0,0,s*40)) for s in (-1,1)]; done('Ufo',UV,40)
for k in range(5): a=k*math.tau/5; box((math.cos(a)*.20,0,math.sin(a)*.20),(.30,.018,.13),'mid',.006,(24,-math.degrees(a),0))
lathe([(.085,-.05),(.085,.03),(.05,.075),(0,.09)],'orange'); ring(F0,.345,.010,'steel',res=36); done('Fan',UV,35)
for k in range(12): a=k*math.tau/12; ell((math.cos(a)*.79,.565,math.sin(a)*.79),(.11,.08,.11),('glowgreen','orange','glowhot')[k%3],F0,14,10)
done('UfoLights',UV,40)
lathe([(.0,1),(.28,1),(1,0),(.0,0)],'beam',res=48); done('Beam',UV,40)

# --- garage door, hinge line at the top
for k in range(11): box((0,-.13-.25*k,0),(3.24,.235,.10),'mid' if k not in (4,5,6) else 'orange',.035)
box((0,-2.72,-.02),(3.24,.10,.15),'dark',.02); [box((s*.5,-2.45,-.09),(.30,.05,.07),'dark',.02) for s in (-1,1)]; done('Door',UV,30)

# ================================================================== props for the team cards
box((0,.20,0),(.80,.40,.60),'yellow',.05); [box((-.32+.16*k,.20,.305),(.07,.38,.01),'dark',.002,(0,0,-25)) for k in range(5)]; cyl((0,.40,0),(0,.47,0),.24,.24,'chrome'); cyl((0,.45,0),(0,.62,0),.20,.19,'red',.03); T('TURBO',(0,.625,.01),.10,'signwhite',.006,(-90,180,0)); done('Turbo')
cyl((-.45,.42,0),(.45,.42,0),.32,.32,'glass',.02); cyl((-.42,.32,0),(.42,.32,0),.22,.22,'sand',.02); [cyl((x,.42,0),(x+s*.12,.42,0),.35,.30,'orange',.03) for x,s in ((-.45,-1),(.45,1))]; [ring((x,.42,0),.33,.022,'dark','x') for x in (-.2,.2)]; [box((x,.08,0),(.10,.16,.6),'dark',.02) for x in (-.3,.3)]; cyl((0,.74,0),(0,.86,0),.11,.13,'dark'); done('BigTank')
for a,c in ((-32,'red'),(0,'yellow'),(32,'mint')):
    q=math.radians(a); d=Vector((math.sin(q),0,math.cos(q))); tube([(0,.45,-.35),Vector((0,.50,-.1)),Vector((0,.35,0))+d*.30],.06,'mid'); p=Vector((0,.33,0))+d*.30; nozzle(p,p+d*.25+Vector((0,-.10,0)),.07,.17,c)
cyl((0,.45,-.55),(0,.45,-.30),.20,.17,'dark',.03); done('Nozzles')
lathe([(0,0),(.28,0),(.31,.04),(.31,.52),(.22,.62),(.22,.68)],'glass'); lathe([(0,.02),(.27,.02),(.285,.06),(.285,.44),(0,.50)],'sand'); cyl((0,.67,0),(0,.77,0),.25,.25,'red',.02); lathe([(.314,.16),(.318,.16),(.318,.42),(.314,.42)],'white')
box((0,.29,.315),(.42,.24,.02),'white',.01); T('LUXURY',(0,.345,.328),.085,'red',.004,F0); T('BEACH SAND',(0,.25,.328),.055,'dark',.004,F0); ell((.12,.545,.03),(.12,.05,.08),'pink'); done('Jar')
[cyl((0,y,0),(0,y+.07,0),.36,.36,'wood',.02) for y in (0,.93)]; lathe([(.0,.08),(.24,.09),(.27,.20),(.20,.36),(.035,.50),(.20,.64),(.27,.80),(.24,.91),(0,.92)],'glass'); lathe([(0,.10),(.22,.10),(.22,.20),(0,.34)],'sand'); lathe([(0,.52),(.10,.60),(.20,.72),(0,.72)],'sand'); cyl((0,.30,0),(0,.54,0),.012,.012,'sand'); [cyl((math.cos(a)*.31,.05,math.sin(a)*.31),(math.cos(a)*.31,.95,math.sin(a)*.31),.028,.028,'gold') for a in (.5,2.6,4.7)]; done('Hourglass')
bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=4,radius=.42)
CR=[(Vector((math.sin(i*2.1)*math.cos(i),math.cos(i*1.7),math.sin(i*2.1)*math.sin(i)+.3)).normalized(),.20+.07*(i%3)) for i in range(11)]
for v in bm.verts:
    n=v.co.normalized(); k=1
    for c,r in CR:
        d=(n-c).length
        if d<r: k-=.085*(1-(d/r)**2)
        elif d<r*1.3: k+=.02
    v.co=Vector((v.co.x*k,v.co.y*k+.45,v.co.z*k))
place(bm,F0); finish(bm,'moon'); cyl((0,.85,0),(0,1.30,0),.012,.012,'chrome'); box((.15,1.18,0),(.28,.18,.015),'orange',.004); T('SALE',(.15,1.18,.012),.09,'signwhite',.004,F0); done('Moon')
cyl((-.13,.36,0),(.13,.36,0),.36,.36,'tape',.015); [cyl((s*.128,.36,0),(s*.135,.36,0),.21,.21,'cream',0) for s in (-1,1)]; [cyl((s*.132,.36,0),(s*.138,.36,0),.17,.17,'dark',0) for s in (-1,1)]; tube([(0,.72,0),(0,.72,.22),(0,.66,.40)],.012,'tape') if False else box((0,.69,.22),(.25,.012,.46),'tape',.003,(8,0,0)); done('Tape')
box((0,.42,0),(.62,.74,.34),'blue',.14); box((0,.70,.03),(.64,.28,.38),'denimdark' if False else 'red',.11); [box((x,y,.20),(.24,.24,.12),m,.05) for x,y,m in ((-.16,.42,'yellow'),(.16,.42,'mint'),(-.16,.16,'orange'),(.16,.16,'pink'))]; [box((s*.35,.30,0),(.12,.34,.24),'yellow' if s>0 else 'mint',.05) for s in (-1,1)]; [box((s*.12,.60,.225),(.05,.16,.02),'dark',.008) for s in (-1,1)]; tube([(-.10,.80,-.05),(0,.92,-.05),(.10,.80,-.05)],.025,'dark'); done('Pockets')
lathe([(0,0),(.26,.01),(.36,.12),(.38,.28),(.28,.46),(.15,.56),(.20,.66),(.24,.70),(.16,.66),(.12,.58)],'purple'); ring((0,.555,0),.155,.028,'gold'); cyl((0,.60,0),(0,.62,0),.14,.14,'glowpurple',0); [box((math.sin(a)*.36,y,math.cos(a)*.36),(.07,.07,.03),'gold',.005,(0,math.degrees(a),45)) for a,y in ((-.5,.24),(.1,.14),(.6,.28),(1.6,.2),(3,.22),(4.2,.18))]; [ell((x,y,z),(.05,.05,.05),m,F0,10,8) for x,y,z,m in ((.08,.82,.02,'glowblue'),(-.1,.92,0,'glowhot'),(.02,1.02,.05,'glowpurple'))]; done('MagicBag')
for s in (-1,1):
    ell((s*.20,.10,.0),(.27,.08,.66),'mint'); ell((s*.20,.06,.0),(.28,.05,.67),'orange'); tube([(s*.20-.10,.13,-.02),(s*.20-.04,.20,.10),(s*.20,.15,.20)],.018,'pink'); tube([(s*.20+.10,.13,-.02),(s*.20+.04,.20,.10),(s*.20,.15,.20)],.018,'pink'); [tube([(s*.20+x,.09,-.28),(s*.20+x*1.4,.12,-.45),(s*.20+x*.6,.15,-.62-.1*(x==0))],[.05,.045,.004],'glowhot') for x in (-.07,0,.07)]
done('FlipFlops')
lathe([(0,.06),(.20,.06),(.30,.16),(.34,.42),(.32,.42),(.28,.18),(0,.10)],'white'); cyl((0,.36,0),(0,.37,0),.315,.315,'coffee',0); lathe([(0,.0),(.30,.0),(.44,.06),(.42,.07),(.28,.03),(0,.03)],'white'); tube([(.31,.36,0),(.46,.36,0),(.46,.20,0),(.29,.18,0)],.03,'white'); box((0,.27,.315),(.26,.13,.01),'red',.003); T('x40',(0,.27,.325),.12,'signwhite',.004,F0); [tube([(x,.42,0),(x+.05,.55,0),(x-.04,.68,0),(x+.03,.84,0)],[.022,.03,.026,.004],'cream') for x in (-.12,0,.12)]; done('Espresso')
for s in (-1,1):
    x=s*.24; tube([(x+math.cos(a)*.11,.03+a*.0115,math.sin(a)*.11) for a in [k*.4 for k in range(68)]],.018,'chrome',smooth=False,res=8); ell((x,.42,.08),(.26,.20,.50),'red'); cyl((x,.44,-.06),(x,.80,-.06),.12,.14,'red',.02); ring((x,.80,-.06),.14,.03,'yellow'); box((x,.335,.05),(.27,.05,.50),'black',.02); cyl((x,0,0),(x,.03,0),.15,.15,'black',.01)
done('SpringBoots')
def bob(hot):
    lathe([(0,.03),(.44,.03),(.50,.07),(.50,.17),(.45,.22),(0,.235)],'white' if not hot else 'darkgrey'); ring((0,.12,0),.505,.025,'orange' if not hot else 'toxic'); cyl((0,.22,0),(0,.245,0),.17,.17,'dark'); cyl((0,.24,0),(0,.25,0),.05,.05,'glowblue' if not hot else 'glowhot',0); eyes(.13,.34,.32,.17); [tube([(s*.13,.2,.3),(s*.13,.30,.30)],.02,'dark') for s in (-1,1)]; tube([(-.10,.13,.515),(0,.095,.53),(.10,.13,.515)],.013,'black')
    [tube([(s*.38,.05,.34),(s*(.56+.05*k),.03,.42+.08*k)],.012,'bristle',res=6) for s in (-1,1) for k in range(3)]
    if hot: cyl((0,.24,-.12),(0,.62,-.12),.17,.17,'glassgreen'); cyl((0,.26,-.12),(0,.58,-.12),.09,.09,'toxic'); [cyl((0,y,-.12),(0,y+.06,-.12),.20,.20,'yellow',.01) for y in (.24,.60)]; tube([(.17,.34,-.12),(.34,.36,-.12),(.36,.2,-.1)],.03,'mid')
    else: tube([(0,.24,-.2),(0,.52,-.24)],.012,'chrome'); ell((0,.55,-.245),(.07,.07,.07),'red')
bob(False); done('Bob'); bob(True); done('NuclearBob')

GLOSS=dict(glass=.95,glassgreen=.95,ufo=.72,gold=.78,chrome=.85,steel=.65,red=.7,blue=.65,yellow=.6,black=.6,eyewhite=.85,shark=.6,purple=.55,key=.5,white=.55,hole=.0,elephant=.3,can=.65,tyre=.2,paint=.75,racer=.7,harvest=.6,board=.4,cowwhite=.5,cowblack=.5,udder=.5,comb=.6)
with open(OUT+'/gear.txt','w') as f:
    for n in mats: f.write('%s %g %g %g %g %g - %g\n'%(n,*COL[n],GLOSS.get(n,.35),1 if n in ('chrome','gold') else .7 if n in ('steel','ufo') else 0,EMIT.get(n,0)))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=OUT+'/gear.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,mesh_smooth_type='FACE',use_tspace=False,add_leaf_bones=False)
# ------------------------------------------------------------------ preview
if '--shots' in sys.argv:
    O=bpy.data.objects
    def put(n,p,s=1,yaw=0,copy=False):
        o=O[n]
        if copy: o=o.copy(); bpy.context.collection.objects.link(o)
        o.location=B(p); o.scale=(s,s,s); o.rotation_euler=(0,0,math.radians(-yaw)); return o
    for o in list(O): o.location=(0,0,-500)
    X=-20
    def fig(x,yaw,*ps):
        for n,p,k in ps:
            o=O[n]
            if o.location.z>-400: o=o.copy(); bpy.context.collection.objects.link(o)
            a=math.radians(yaw); v=Vector(p); o.location=B(Vector((v.x*math.cos(a)+v.z*math.sin(a)+x,v.y,-v.x*math.sin(a)+v.z*math.cos(a)))); o.scale=(k,k,k); o.rotation_euler=(0,0,math.radians(-yaw))
    def cars(X,yaw):
        fig(X,yaw,('Buggy',F0,1),*[('WheelB',(s*.80,.42,1.10),1) for s in (-1,1)],*[('WheelB',(s*.82,.42,-1.02),1) for s in (-1,1)])
        fig(X-4.6,yaw,('Harvester',F0,1),('Roller',(0,.5,1.72),1),*[('WheelL',(s*1.02,.62,.42),1) for s in (-1,1)],*[('WheelB',(s*.86,.44,-1.45),1.048) for s in (-1,1)])
        fig(X-9.6,yaw,('Truck',F0,1),*[('WheelT',(s*.92,.46,z),1) for s in (-1,1) for z in (1.42,-.62,-1.62)]); fig(X-14.4,yaw,('Ufo',F0,1),('UfoLights',F0,1),*[('Fan',(a*.92,.72,b*.92),1) for a in (-1,1) for b in (-1,1)])
    cars(X,-32); cars(X-60,148)
    for k in (1,2,3): x=34.2+(2-k)*-4.0+4.0; fig(x,-35,('Buggy',F0,1),*[('WheelB',(q*.81,.42,z),1) for q in (-1,1) for z in (1.10,-1.02)],('Turret',(0,2.10,-.25),1),('TurretGun%d'%k,(0,2.90,.47),1),('TurretTank',F0,1))
    P2=['Turbo','BigTank','Nozzles','Jar','Hourglass','Moon','Tape','Pockets','MagicBag','FlipFlops','Espresso','SpringBoots','Bob','NuclearBob','Door']
    for i,n in enumerate(P2): put(n,(-50-(i%8)*1.35,(1.6 if i<8 else 0)+(.9 if n=='Door' else 0),0),1 if n!='Door' else .35,-30 if n!='Door' else 180)
    sc=bpy.context.scene; w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.45,.55,.7,1); w.node_tree.nodes['Background'].inputs[1].default_value=.8
    l=bpy.data.lights.new('s','SUN'); l.energy=3.2; lo=bpy.data.objects.new('s',l); lo.rotation_euler=(math.radians(50),0,math.radians(150)); bpy.context.collection.objects.link(lo)
    for m in bpy.data.materials:
        if m.name.startswith('glass') or m.name=='beam': b=m.node_tree.nodes['Principled BSDF']; b.inputs['Alpha'].default_value=.25; m.surface_render_method='BLENDED'
    cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); bpy.context.collection.objects.link(co); sc.camera=co; sc.render.engine='BLENDER_EEVEE'; sc.view_settings.view_transform='Standard'
    def shot(n,p,t,lens,w,h):
        co.location=B(p); co.rotation_euler=(B(t)-B(p)).to_track_quat('-Z','Y').to_euler(); cam.lens=lens; sc.render.resolution_x=w; sc.render.resolution_y=h; sc.render.filepath=OUT+'/'+n; bpy.ops.render.render(write_still=True)
    shot('g_turret.png',(38.4,3.6,11.5),(38.4,1.75,0),35,1800,760)
    shot('g_c1.png',(X-1.9,2.0,6.6),(X-1.9,1.05,0),32,1500,850); shot('g_c2.png',(X-11.6,2.4,7.6),(X-11.6,1.1,0),32,1500,850); shot('g_back.png',(X-67,4,15),(X-67,1.1,0),32,1800,620)

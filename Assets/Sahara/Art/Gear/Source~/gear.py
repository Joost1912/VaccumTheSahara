# Machines, crazy tools and upgrade props. Unity-style coordinates; machines and tools point towards +z.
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

# ================================================================== tools 6-15, grip at the origin
# 6 elephant
handle(); ell((0,-.32,.10),(.52,.50,.60),'elephant'); eyes(.15,-.24,.36,.13)
for s in (-1,1):
    ell((s*.40,-.28,.02),(.46,.52,.07),'elephant',(0,s*28,s*-12)); ell((s*.41,-.28,.045),(.34,.40,.05),'elephin',(0,s*28,s*-12))
    tube([(s*.13,-.42,.36),(s*.16,-.50,.52),(s*.15,-.46,.66)],[.035,.028,.006],'tooth')
tube([(0,-.33,.30),(0,-.36,.52),(0,-.50,.74),(0,-.60,.98),(0,-.55,1.22),(0,-.50,1.36)],[.15,.125,.10,.09,.095,.12],'elephant',res=20)
for k in range(7): ring((0,-.40-.028*k,.60+.07*k),.112-.003*k,.010,'darkgrey','z')
cyl((0,-.505,1.33),(0,-.495,1.375),.10,.10,'elephin'); tube([(0,-.10,-.20),(0,-.22,-.32),(.04,-.40,-.34)],.018,'elephant'); done('Tool6')
# 7 sandzooka
handle(0,0); cyl((0,-.27,-.55),(0,-.27,.75),.15,.15,'blue',.02); cyl((0,-.27,.55),(0,-.27,.80),.175,.175,'yellow',.02); lathe([(.15,0),(.17,.10),(.30,.34),(.32,.34),(.32,.38),(.27,.38),(.13,.12),(0,.10)],'yellow',(0,-.27,.78),(90,0,0)); cyl((0,-.27,-.62),(0,-.27,-.52),.19,.16,'yellow',.02)
for z in (-.35,-.1,.42): ring((0,-.27,z),.155,.018,'black','z')
cyl((0,-.10,.33),(0,.14,.33),.085,.085,'glass'); cyl((0,-.10,.33),(0,.05,.33),.07,.07,'sand'); cyl((0,.14,.33),(0,.18,.33),.095,.06,'yellow'); [box((s*.155,-.27,.15),(.02,.14,.40),'white',.01) for s in (-1,1)]
box((0,-.52,.10),(.07,.24,.10),'black',.02,(-12,0,0)); box((0,-.50,.45),(.07,.20,.10),'black',.02); box((.10,-.08,.05),(.05,.10,.16),'red',.02); text('SUCK!',(.168,-.27,.15),.13,'red',(0,90,0),.004); done('Tool7')
# 8 tornado in a can
handle(0,-.05); cyl((0,-.32,-.22),(0,-.32,.26),.21,.21,'can',.02); [ring((0,-.32,z),.212,.018,'chrome','z') for z in (-.22,.26)]; cyl((0,-.32,-.08),(0,-.32,.12),.214,.214,'white',0); text('TORNADO',(.222,-.32,.02),.09,'red',(0,90,0),.004); text('TORNADO',(-.222,-.32,.02),.09,'red',(0,-90,0),.004)
tube([(math.sin(a*1.0)*(.07+a*.0145),-.32+math.cos(a*1.0)*(.07+a*.0145)-.02*math.sin(a*.35),.26+a*.0385) for a in [k*.36 for k in range(78)]],[.035+.0007*k for k in range(78)],'swirl',smooth=False,res=8)
lathe([(.05,0),(.10,.25),(.17,.55),(.30,.85),(.42,1.08),(.38,1.08),(.26,.85),(.13,.55),(.06,.25)],'glass',(0,-.32,.26),(90,0,0)); tube([(.0,-.10,.27),(.0,.02,.36),(0,.06,.30)],.012,'chrome')
for p,m in (((.30,-.10,.95),'mint'),((-.28,-.45,1.10),'red'),((.05,.05,1.2),'yellow')): box(p,(.09,.05,.12),m,.015,(30,50,20))
done('Tool8')
# 9 octopus
handle(); ell((0,-.30,-.02),(.52,.48,.62),'purple'); eyes(.17,-.20,.24,.17); tube([(-.08,-.36,.29),(0,-.39,.31),(.08,-.36,.29)],.014,'black')
for k in range(8):
    a=k*math.tau/8+.2; c,s=math.cos(a),math.sin(a); e=(c*(.36+.07*(k%2)),-.38+s*.30,1.10+.14*(k%3))
    tube([(c*.16,-.36+s*.13,.18),(c*.36,-.40+s*.30,.44),(c*.46,-.40+s*.38,.72),(c*.38,-.38+s*.30,.94),e],[.075,.065,.052,.045,.042],'purple'); d=Vector(e); nozzle(e,d+Vector((c*.02,s*.02,.13)),.045,.085,('yellow','mint','red','blue')[k%4])
    [ell((c*(.36+.03*q)-s*0,-.40+s*(.30+.03*q)-.05,.44+.10*q),(.04,.03,.04),'purplelight',F0,10,8) for q in range(3)]
[ell((x,-.12+y,z),(.08,.05,.08),'purplelight',F0,12,8) for x,y,z in ((.12,.0,-.12),(-.13,.0,-.05),(.0,.035,.03))]; done('Tool9')
# 10 black hole in a jam jar
handle(0,-.12); tube([(0,-.12,-.05),(0,-.30,.10),(0,-.34,.30)],.03,'chrome'); lathe([(0,0),(.24,0),(.28,.04),(.28,.44),(.22,.52),(.22,.56)],'glass',(0,-.34,.22),(90,0,0)); lathe([(.22,.0),(.25,.0),(.25,.07),(.22,.07)],'gold',(0,-.34,.74),(90,0,0)); cyl((0,-.34,.19),(0,-.34,.23),.26,.27,'gold')
ell((0,-.34,.50),(.22,.22,.22),'hole'); [ring((0,-.34,.50),r,.012,m,'y',1) for r,m in ((.15,'glowhot'),(.18,'glowpurple'),(.215,'glowhot'))]; ring((0,-.34,.50),.125,.008,'glowhot','z')
box((0,-.055,.42),(.24,.012,.20),'white',.01); text('JAM?',(0,-.047,.42),.09,'red',(-90,180,0),.003)
tube([(math.sin(a)*(.10+a*.012),-.34+math.cos(a)*(.10+a*.012),.82+a*.028) for a in [k*.4 for k in range(40)]],[.02]*40,'glowpurple',smooth=False,res=8); done('Tool10')
# 11 shark
handle(.02,-.05); ell((0,-.30,.08),(.44,.46,1.10),'shark'); ell((0,-.40,.10),(.38,.34,.98),'white'); ell((0,-.20,.58),(.40,.24,.56),'shark',(-14,0,0)); ell((0,-.50,.50),(.32,.12,.46),'white',(12,0,0)); ell((0,-.35,.52),(.31,.22,.44),'mouth')
for s in (-1,1):
    for k in range(5): z=.42+.085*k; lathe([(.026,0),(.0,.08)],'tooth',(s*(.155-.022*k*k*.35),-.285+.012*k,z),(180,0,0),8); lathe([(.024,0),(.0,.07)],'tooth',(s*(.14-.02*k*k*.35),-.47,z-.03),F0,8)
    tube([(s*.18,-.38,.12),(s*.36,-.48,-.02),(s*.46,-.52,-.16)],[.07,.045,.008],'shark'); [tube([(s*.212,-.22,z),(s*.215,-.33,z-.03)],.008,'black') for z in (.12,.17,.22)]
tube([(0,-.08,-.22),(0,.10,-.32),(0,.20,-.42)],[.09,.06,.01],'shark'); tube([(0,-.30,-.42),(0,-.26,-.62),(0,-.02,-.80)],[.10,.06,.01],'shark'); tube([(0,-.28,-.56),(0,-.40,-.72)],[.06,.01],'shark'); eyes(.165,-.10,.52,.12); done('Tool11')
# 12 shrink ray
handle(0,-.02); lathe([(0,0),(.12,.02),(.22,.14),(.24,.30),(.18,.46),(.09,.54),(.07,.56),(.07,1.0),(0,1.0)],'red',(0,-.30,-.32),(90,0,0)); [ring((0,-.30,z),r,.022,'chrome','z') for z,r in ((.30,.17),(.44,.145),(.58,.12))]; ell((0,-.30,.76),(.17,.17,.17),'glowgreen'); ring((0,-.30,.72),.10,.02,'gold','z')
[tube([(0,-.30,-.30),(c*.13,-.30+s*.13,-.34),(c*.30,-.30+s*.30,-.26)],[.02,.03,.004],'yellow') for c,s in ((1,0),(-1,0),(0,-1))]; ell((.0,-.09,-.05),(.18,.16,.22),'glassgreen'); ell((0,-.09,-.05),(.09,.09,.12),'glowgreen'); box((0,-.56,-.08),(.07,.24,.11),'black',.02,(-14,0,0))
[ell((s*.235,-.30,-.02),(.03,.09,.09),'yellow') for s in (-1,1)]; box((0,-.30,1.02),(.10,.10,.10),'crate',.01); done('Tool12')
# 13 ctrl+z on a stick
handle(0,-.05); tube([(0,-.12,-.10),(0,-.28,.15),(0,-.30,.40)],.035,'chrome'); box((0,-.34,.66),(.98,.10,.52),'black',.04,(16,0,0))
for x,w,s in ((-.20,.50,'CTRL'),(.28,.36,'Z')): box((x,-.25,.66),(w,.16,.40),'key',.04,(16,0,0),.86); text(s,(x,-.163,.685),.15 if len(s)>1 else .22,'black',(-106,180,0),.004)
box((0,-.30,.94),(.94,.05,.05),'glowblue',.02,(16,0,0)); tube([(.10,-.42,.46),(.06,-.50,.20),(.0,-.45,.0),(0,-.2,-.12)],.018,'black'); done('Tool13')
# 14 portal
handle(0,-.05); tube([(0,-.12,-.10),(0,-.26,.15),(0,-.30,.50)],.035,'chrome'); ring((0,-.30,.62),.46,.065,'darkgrey','z'); ring((0,-.30,.66),.42,.03,'glowblue','z'); cyl((0,-.30,.605),(0,-.30,.625),.42,.42,'hole',0)
for q in range(3): tube([(math.cos(a+q*2.09)*(.39-a*.055),-.30+math.sin(a+q*2.09)*(.39-a*.055),.64) for a in [k*.3 for k in range(22)]],[.028-.001*k for k in range(22)],('glowblue','glowpurple','glowblue')[q],smooth=False,res=8)
for k in range(8): a=k*math.tau/8; box((math.cos(a)*.47,-.30+math.sin(a)*.47,.62),(.13,.10,.17),('yellow','dark')[k%2],.02,(0,0,math.degrees(a)))
box((0,-.03,.10),(.16,.10,.20),'yellow',.02,(12,0,0)); text('EXIT: MARS',(0,.028,.10),.04,'black',(-102,180,0),.002); done('Tool14')
# 15 the holy vacuum
handle(); ell((0,-.32,.0),(.44,.40,.62),'gold'); ring((0,-.32,.0),.222,.018,'white','y',1.4); cyl((0,-.32,.25),(0,-.36,.62),.08,.07,'gold'); tube([(0,-.36,.60),(0,-.40,.90),(0,-.46,1.10)],.065,'white'); box((0,-.50,1.18),(.90,.12,.24),'gold',.04); box((0,-.57,1.20),(.82,.04,.16),'black',.01); box((0,-.49,1.31),(.7,.05,.03),'lampwhite',.01)
for s in (-1,1):
    for k in range(6): a=.25+k*.20; tube([(s*.18,-.24,-.05-.03*k),(s*(.40+.07*k*math.cos(a)),-.10+.10*math.sin(a)*k*.6,-.12-.05*k),(s*(.62-.03*k),-.22+.145*k,-.16-.06*k)],[.05,.055,.012],'white')
ring((0,.22,-.02),.17,.022,'lampwhite'); [ell((x,-.14,z),(.06,.05,.06),m) for x,z,m in ((-.1,.1,'red'),(.0,.14,'glowblue'),(.1,.1,'mint'))]; done('Tool15')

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

# --- 1 trolley turbo
wire='chrome'; Y0,Y1=.62,1.22; X0,X1,Z0,Z1=.50,.62,-.95,.95
def rim(y,r):
    k=(y-Y0)/(Y1-Y0); x=X0+(X1-X0)*k; a,b=Z0-.05*k,Z1+.12*k; c=.07; tube([(-x+c,y,a),(x-c,y,a),(x,y,a+c),(x,y,b-c),(x-c,y,b),(-x+c,y,b),(-x,y,b-c),(-x,y,a+c)],r,wire,closed=True,smooth=False,res=8)
[rim(Y0+.60*k/5,.030 if k in (0,5) else .011) for k in range(6)]
for k in range(19): z=Z0+(Z1-Z0)*k/18; [tube([(s*X0,Y0,z),(s*X1,Y1,z*1.08)],.009,wire,res=6) for s in (-1,1)]
for k in range(11): x=-X0+2*X0*k/10; tube([(x,Y0,Z1),(x*1.2,Y1,Z1+.12)],.009,wire,res=6); tube([(x,Y0,Z0),(x*1.2,Y1,Z0-.05)],.009,wire,res=6)
box((0,.60,0),(1.0,.04,1.95),'petal',.01); [tube([(s*.36,.44,-1.05),(s*.40,.43,-.4),(s*.40,.43,.6),(s*.30,.40,1.45)],.048,'paint') for s in (-1,1)]; box((0,.45,-.05),(.66,.16,1.7),'paint',.06); [cyl((-.60,.34,z),(.60,.34,z),.035,.035,'dark') for z in (-.72,.78)]
for s in (-1,1):
    for z in (-.72,.78): arch(s*.67,.27,.34,z,.425,12,168,'paint',.026); tube([(s*.40,.45,z),(s*.60,.70,z)],.025,'dark')
    cyl((s*.632,.92,.02),(s*.652,.92,.02),.235,.235,'white',.006,36); ring((s*.650,.92,.02),.235,.018,'black','x',1,36); T('1',(s*.656,.92,.02),.34,'black',.004,(0,s*90,0))
    tube([(s*.40,.50,.35),(s*.80,.50,.20),(s*.86,.52,-.25),(s*.86,.62,-.80),(s*.88,.86,-1.22)],[.045,.050,.055,.055,.070],'chrome',res=16); cyl((s*.88,.855,-1.215),(s*.881,.87,-1.24),.055,.055,'glowhot',0,16); [ring((s*.86,.55+.03*k,-.35-.12*k),.060,.010,'dark','z',1,16) for k in range(3)]
    # little flames painted on the mudguards
    [grid(lambda u,v,q=q:(s*(.67+.10*(q-1)+(u-.5)*.075*(1-v)),.34+math.sin(math.radians(150-75*v))*.452,.78+math.cos(math.radians(150-75*v))*.452),4,8,'racer',.006) for q in range(3)]
tube([(-.62,1.22,-.95),(-.62,1.42,-1.15),(.62,1.42,-1.15),(.62,1.22,-.95)],.032,'paint',smooth=False); tube([(-.45,1.42,-1.15),(.45,1.42,-1.15)],.052,'racer'); [tube([(x,1.42,-1.15),(x+.02,1.42,-1.15)],.056,'black') for x in (-.30,-.10,.10,.30)]
# the jet engine
J=[(.17,-.98),(.26,-.94),(.315,-1.02),(.335,-1.18),(.325,-1.36),(.28,-1.56),(.235,-1.70)]; lathe([(r,-z) for r,z in J],'white',(0,.98,0),(-90,0,0)); lathe([(.29,1.55),(.285,1.545),(.24,1.70),(.262,1.71),(.31,1.55)],'dark',(0,.98,0),(-90,0,0)); [ring((0,.98,z),r,.020,m,'z') for z,r,m in ((-1.03,.316,'paint'),(-1.36,.327,'paint'),(-1.42,.317,'paint'))]
for k in range(12): a=k*math.tau/12; box((math.cos(a)*.235,.98+math.sin(a)*.235,-1.78),(.035,.115,.20),'petal',.01,(0,0,math.degrees(a)))
cyl((0,.98,-1.72),(0,.98,-1.70),.20,.20,'glowhot',0); lathe([(.10,0),(.09,.06),(0,.17)],'dark',(0,.98,-1.72),(-90,0,0)); cyl((0,.98,-.985),(0,.98,-.97),.20,.20,'dark',0); [box((math.cos(k*math.tau/9)*.11,.98+math.sin(k*math.tau/9)*.11,-.955),(.035,.16,.012),'steel',.004,(0,24,math.degrees(k*math.tau/9)-90)) for k in range(9)]; ell((0,.98,-.95),(.10,.10,.12),'paint')
[T('TURBO',(s*.334,1.0,-1.20),.115,'paint',.010,(0,s*90,0)) for s in (-1,1)]; [grid(lambda u,v:(s*(.30+.30*u),1.02+.12*u,-1.28-.32*v-.12*u*(1-v)),4,4,'paint',.022) for s in (-1,1)]; [tube([(s*.22,.76,-1.25),(s*.32,.50,-.95)],.032,'dark') for s in (-1,1)]
box((0,1.70,-1.62),(1.52,.045,.36),'racer',.02,(-9,0,0)); [box((s*.76,1.70,-1.62),(.03,.24,.44),'paint',.02,(-9,0,0)) for s in (-1,1)]; [tube([(s*.36,1.40,-1.14),(s*.36,1.55,-1.42),(s*.36,1.68,-1.58)],.022,'dark') for s in (-1,1)]; [box((x,1.727,-1.62),(.13,.008,.34),'black',.002,(-9,0,0)) for x in (-.52,-.26,0,.26,.52)]
# the face: googly eyes on springs over a grinning suction mouth
blob([box((0,.31,1.52),(1.62,.24,.36),'racer',.08),ell((0,.36,1.56),(1.2,.30,.42),'racer'),ell((0,.46,1.42),(.46,.34,.36),'racer')],'racer',.022,5); box((0,.175,1.56),(1.66,.07,.38),'black',.03); grid(lambda u,v:((u-.5)*1.08,.335-.055*(1-(2*u-1)**2)-.075*v*(1-(2*u-1)**4),1.79-.30*(2*u-1)**2*.55),26,4,'black',.012)
for k in range(9): u=(k+.5)/9; box(((u-.5)*.98,.330-.052*(1-(2*u-1)**2)-.012,1.798-.165*(2*u-1)**2),(.088,.050,.022),'tooth',.010,(0,(u-.5)*36,0))
for s in (-1,1):
    lidded(s*.27,1.02,1.22,.36,'racer',38 if s<0 else 26,(-s*.03,-.01)); tube([(s*.20+.045*math.cos(k*1.1),.60+.0072*k,1.30+.045*math.sin(k*1.1)) for k in range(38)],.012,'steel',smooth=False,res=6)
    cyl((s*.64,.40,1.62),(s*.64,.40,1.72),.075,.090,'chrome'); cyl((s*.64,.40,1.715),(s*.64,.40,1.728),.075,.075,'lampwhite')
tube([(0,.44,1.36),(0,.72,1.20),(0,1.10,1.02),(0,1.36,.90),(0,1.32,.70)],.10,'mid',res=18); [ring(p,.108,.018,'dark',ax) for p,ax in (((0,.62,1.27),'y'),((0,.76,1.18),'y'),((0,.90,1.12),'y'),((0,1.04,1.05),'y'),((0,1.18,.985),'y'))]
box((-.46,1.30,-1.06),(.11,.13,.09),'racer',.02); cyl((-.46,1.30,-1.005),(-.46,1.30,-1.0),.028,.028,'gold',0,14); tube([(-.46,1.24,-1.04),(-.44,1.10,-1.12),(-.36,1.05,-1.14),(-.28,1.14,-1.12)],.010,'steel',res=6); box((0,.80,1.11),(.44,.15,.015),'white',.01) if False else T('$1 DEPOSIT',(0,.55,1.60),.10,'black',.006,F0)
tube([(.60,1.2,-.9),(.62,2.2,-1.0)],.012,'chrome',res=6); grid(lambda u,v:(.62+.035*math.sin(u*6.3),1.96+.24*v,-1.0-.36*u),12,6,'paint',.008); ell((.62,2.22,-1.0),(.05,.05,.05),'gold')
D=Vector((.40,1.27,1.02)); ell(D+Vector((0,.06,0)),(.20,.15,.25),'racer'); ell(D+Vector((0,.18,.07)),(.14,.135,.14),'racer'); ell(D+Vector((0,.165,.145)),(.075,.025,.07),'orange'); [ell(D+Vector((s*.042,.205,.125)),(.028,.032,.018),'black',F0,8,6) for s in (-1,1)]; tube([D+Vector((0,.08,-.10)),D+Vector((0,.15,-.16))],[.05,.006],'racer'); done('Trolley',UV,35)
def wheel(r,w,rimc,n,name,hub):
    b=min(w,r)*.30; pts=[(r*.60,-w/2),(r-b,-w/2),(r-b*.3,-w/2+b*.3),(r,-w/2+b),(r,w/2-b),(r-b*.3,w/2-b*.3),(r-b,w/2),(r*.60,w/2)]; lathe(pts,'tyre',F0,(0,0,90),48); [ring((s*w*.49,0,0),r*.80,r*.018,'white' if r<.5 else 'dark','x',1,40) for s in (-1,1)]
    for k in range(n): a=k*math.tau/n; [box((s*w*.24,math.sin(a+s*.09)*r,math.cos(a+s*.09)*r),(w*.46,r*.12,r*.13),'tyre',.01,(-math.degrees(a+s*.09),s*16,0)) for s in (-1,1)]
    for s in (-1,1):
        lathe([(r*.63,0),(r*.63,w*.06),(r*.56,w*.07),(r*.52,-w*.10),(r*.20,-w*.05),(r*.17,w*.12),(0,w*.14)],rimc,(s*w*.46,0,0),(0,0,-s*90),40)
        for k in range(5): a=k*math.tau/5; tube([(s*w*.46,math.sin(a)*r*.15,math.cos(a)*r*.15),(s*w*.47,math.sin(a)*r*.56,math.cos(a)*r*.56)],r*.055,rimc,res=8); ell((s*w*.50,math.sin(a+.63)*r*.26,math.cos(a+.63)*r*.26),(.03,r*.07,r*.07),hub,F0,8,6)
        ell((s*w*.58,0,0),(w*.16,r*.24,r*.24),hub)
    done(name,UV,35)
wheel(.34,.20,'chrome',16,'WheelS','paint'); wheel(.62,.44,'yellow',18,'WheelL','red')

# --- 2 harvester (roller and side rollers are separate)
blob([box((0,1.03,.10),(1.44,.68,2.5),'harvest',.2),ell((0,1.06,1.02),(1.46,.86,.66),'harvest'),box((0,1.18,-1.05),(1.62,.62,1.6),'harvest',.2)],'harvest',.034,5); box((0,.72,-.25),(1.1,.36,2.9),'dark',.08); box((0,1.485,.35),(1.30,.10,1.25),'dark',.04); [box((0,1.538,-.10+.15*k),(1.16,.012,.05),'mid',.004) for k in range(7)]
for s in (-1,1):
    arch(s*1.04,.56,.62,.42,.76,8,172,'harvest',.05); arch(s*1.04,.60,.62,.42,.742,20,160,'yellow',.02); arch(s*.86,.36,.44,-1.45,.66,25,140,'harvest',.035)
    # hopper: leaning walls with ribs
    grid(lambda u,v:(s*(.84+.24*v),1.36+.88*v,-1.90+1.68*u),8,6,'harvest',.06); [tube([(s*.88,1.38,-1.82+.302*k),(s*1.115,2.20,-1.82+.302*k)],.034,'harvestdark',res=8) for k in range(6)]; box((s*1.075,1.86,-1.05),(.05,.34,1.20),'yellow',.02,(0,0,-s*15.5)); T('THE BIG COMB',(s*1.112,1.86,-1.05),.165,'harvestdark',.012,(0,s*90,0))
    cyl((s*.62,1.45,-.10),(s*.62,2.52,-.10),.062,.062,'chrome',.01,24); cyl((s*.62,1.62,-.10),(s*.62,2.10,-.10),.092,.092,'dark',.02,24); [box((s*.62,1.70+.085*k,-.005),(.10,.030,.02),'steel',.006) for k in range(5)]; tube([(s*.62,2.50,-.10),(s*.62,2.60,-.12),(s*.62,2.66,-.22)],.066,'chrome',res=18); cyl((s*.62,2.665,-.225),(s*.62,2.675,-.245),.052,.052,'inside',0,18)
    tube([(s*.66,1.50,.88),(s*1.02,1.78,.98),(s*1.18,1.98,1.0)],.020,'dark',res=8); box((s*1.20,2.06,1.0),(.20,.30,.05),'dark',.03); box((s*1.20,2.06,.972),(.16,.26,.01),'chrome',.02)
    [box((s*1.22,.40+.24*k,-.40),(.10,.035,.32),'steel',.01) for k in range(3)]; [box((s*1.22,.72,-.40+q*.16),(.03,.86,.03),'dark',.008) for q in (-1,1)]
    box((s*.78,1.08,-1.90),(.22,.16,.05),'beacon',.03); box((s*.52,1.08,-1.90),(.20,.12,.05),'orange',.03)
[grid(lambda u,v,z=z,d=d:((u-.5)*2*(.84+.24*v),1.36+.88*v,z+d*.10*v),8,6,'harvest',.06) for z,d in ((-1.86,-1),(-.26,1))]; tube([(-1.09,2.25,-1.97),(1.09,2.25,-1.97),(1.09,2.25,-.15),(-1.09,2.25,-.15)],.055,'yellow',closed=True,smooth=False,res=12); [ell((x,2.25,z),(.13,.13,.13),'yellow') for x in (-1.09,1.09) for z in (-1.97,-.15)]
box((0,1.88,-1.985),(1.70,.36,.03),'yellow',.02,(6,0,0)); T('THE BIG COMB',(0,1.88,-2.012),.20,'harvestdark',.008,(6,180,0)); cyl((-.95,2.28,-.22),(-.95,2.34,-.22),.075,.075,'dark'); ell((-.95,2.38,-.22),(.15,.20,.15),'glowhot')
tube([(0,1.45,.98),(0,1.74,.88)],.034,'dark'); ring((0,1.80,.86),.19,.026,'black','z'); [tube([(0,1.80,.86),(math.cos(a)*.18,1.80+math.sin(a)*.18,.86)],.016,'chrome',res=8) for a in (1.57,3.67,5.76)]; ell((0,1.80,.85),(.09,.09,.05),'red')
blob([box((0,1.60,.10),(.60,.16,.52),'black',.07),ell((0,1.61,.10),(.62,.12,.54),'black')],'black',.02,3)
# the face: sleepy eyes, a proud moustache and a parting
for s in (-1,1): lidded(s*.33,1.35,1.13,.42,'harvest',12,(-s*.02,-.03)); ring((s*.33,1.35,1.10),.235,.030,'yellow','z'); blob([tube([(s*.02,1.035,1.42),(s*.24,1.005,1.44),(s*.50,1.02,1.36),(s*.70,1.15,1.26),(s*.70,1.30,1.24),(s*.60,1.31,1.26)],[.080,.105,.080,.055,.035,.012],'hair',res=16),ell((s*.13,1.02,1.43),(.30,.17,.17),'hair')],'hair',.016,3)
ell((0,1.14,1.42),(.23,.19,.20),'yellow'); box((0,.86,1.38),(.80,.16,.06),'dark',.04); [box((-.33+.11*k,.86,1.415),(.05,.13,.03),'chrome',.01) for k in range(7)]
blob([ell((.10,1.60,1.03),(.78,.26,.34),'hair'),ell((.34,1.62,1.06),(.42,.32,.36),'hair'),ell((-.34,1.555,1.03),(.34,.18,.30),'hair'),tube([(.38,1.66,1.05),(.56,1.70,1.10),(.62,1.60,1.16)],[.15,.10,.03],'hair')],'hair',.018,3); [tube([(-.10+.12*k,1.70+.02*k-.012*k*k,.90),(-.02+.13*k,1.735+.025*k-.012*k*k,1.05),(.02+.14*k,1.66+.02*k-.010*k*k,1.19)],.013,'bristle',res=6) for k in range(4)]
box((-.36,1.72,1.00),(.38,.075,.030),'comb',.012,(0,14,18)); [box((-.52+.040*k,1.645+.013*k,1.037-.0100*k),(.018,.10,.018),'comb',.004,(0,14,18)) for k in range(9)]
# cutter
blob([box((0,.88,1.60),(2.90,.12,.62),'yellow',.05),box((0,.62,1.36),(2.90,.60,.12),'yellow',.05)],'yellow',.03,2); [grid(lambda u,v,k=k:(-1.36+.34*k+.17*u+.12*v,.952,1.36+.50*v),2,2,'black',.010) for k in range(8)]
for s in (-1,1): blob([box((s*1.46,.60,1.58),(.12,.66,.74),'red',.05),cyl((s*1.46,.44,1.80),(s*1.46,.28,2.22),.17,.03,'red')],'red',.022,4); cyl((s*1.51,.50,1.66),(s*1.560,.50,1.66),.17,.17,'dark',.01); [ell((s*1.565,.50+.11*math.sin(k*1.257),1.66+.11*math.cos(k*1.257)),(.02,.04,.04),'chrome',F0,8,6) for k in range(5)]
done('Harvester',UV,35)
def roller(L,name):
    cyl((-L/2,0,0),(L/2,0,0),.17,.17,'red',.02); [cyl((s*(L/2-.05),0,0),(s*(L/2-.01),0,0),.33,.33,'yellow',.01,32) for s in (-1,1)]
    for q in range(4):
        for k in range(int(L/.085)):
            x=-L/2+.05+.085*k; a=q*math.tau/4+x*1.6; c,s=math.cos(a),math.sin(a); box((x,s*.28,c*.28),(.045,.05,.30),'bristle',.008,(-math.degrees(a),0,0),.7)
    done(name,UV,35)
roller(2.70,'Roller'); roller(1.7,'RollerWing')

# --- 3 the mole
blob([ell((0,1.10,.55),(1.62,1.44,1.7),'mole'),ell((0,1.04,1.0),(1.30,1.16,1.0),'mole'),ell((0,1.36,.72),(1.30,.80,.86),'mole')],'mole',.036,6); ell((0,.92,1.24),(1.18,1.0,.66),'moleskin')
blob([ell((0,1.10,-.50),(2.04,1.66,2.5),'tweed'),ell((0,1.05,-1.1),(1.80,1.40,1.5),'tweed')],'tweed',.040,4)
[tube([(math.sin(a)*1.03,1.10+math.cos(a)*.835,z0) for a in [math.radians(-80+160*k/20) for k in range(21)] ],.010,'tweeddark',smooth=False,res=6) for z0 in (-.42,-.58)]
ring((0,1.10,.42),.86,.085,'white','z',.90); [grid(lambda u,v:(s*math.sin(math.radians(8+62*u))*(.93+.05*v),1.10+math.cos(math.radians(8+62*u))*(.80+.05*v),.40-.36*v*(1-.4*u)),14,5,'tweeddark',.03) for s in (-1,1)]
for s in (-1,1):
    lidded(s*.36,1.55,1.10,.44,'mole',22 if s>0 else 14,(-s*.03,-.02)); ring((s*.36,1.55,1.27),.265,.038,'black','z'); tube([(s*.61,1.58,1.25),(s*.80,1.62,.95),(s*.84,1.54,.55)],.028,'black'); blob([ell((s*(.20+.09*k),1.845+.02*math.sin(k*1.5)+.02*k,1.17-.02*k),(.17,.10,.13),'brow',(0,0,s*(12+6*k))) for k in range(5)],'brow',.016,1)
    [tube([(s*.50,.98,1.40),(s*.88,1.02+.12*(k-1),1.52),(s*1.20,1.06+.24*(k-1),1.42)],[.014,.011,.004],'black',res=6) for k in range(3)]
    blob([tube([(s*.74,1.02,.62),(s*.98,1.05,.92),(s*1.02,1.02,1.18)],[.20,.17,.19],'moleskin'),ell((s*1.03,1.0,1.24),(.48,.40,.30),'moleskin')],'moleskin',.02,4); [tube([(s*(.85+.12*k),1.05-.02*abs(k-1.5),1.34),(s*(.85+.13*k),1.02,1.52),(s*(.87+.13*k),.90,1.66)],[.058,.046,.008],'tooth') for k in range(4)]; ring((s*.90,1.035,.82),.21,.050,'white','z')
    ell((s*.985,1.20,-.05),(.09,.44,.36),'tweeddark'); box((s*.985,1.28,-.86),(.06,.32,.40),'tweeddark',.03,(0,0,s*10)); [cyl((s*1.0,1.36,-.96+.10*k),(s*.985,1.56,-.96+.10*k),.022,.022,('red','blue','yellow')[k],.004,12) for k in range(3)]
    # tracks
    L=1.20; r=.345; per=4*L+math.tau*r; N=36
    box((s*1.04,.42,-.25),(.40,.50,2*L+.10),'dark',.18)
    for k in range(N):
        d=(k+.5)/N*per
        if d<2*L: y,z,a=.42+r,-L+d,0
        elif d<2*L+math.pi*r: q=(d-2*L)/r; y,z,a=.42+r*math.cos(q),L+r*math.sin(q),q
        elif d<4*L+math.pi*r: y,z,a=.42-r,L-(d-2*L-math.pi*r),math.pi
        else: q=(d-4*L-math.pi*r)/r+math.pi; y,z,a=.42+r*math.cos(q),-L+r*math.sin(q),q
        box((s*1.04,y,z-.25),(.56,.075,.155),'tyre',.015,(math.degrees(a),0,0)); box((s*1.04,y+.045*math.cos(a),z-.25+.045*math.sin(a)),(.50,.05,.055),'mid',.012,(math.degrees(a),0,0))
    for z,R in ((-1.45,.25),(-.85,.19),(-.25,.19),(.35,.19),(.95,.25)): cyl((s*1.24,.42 if R>.2 else .34,z),(s*1.29,.42 if R>.2 else .34,z),R,R*.92,'yellow',.02); cyl((s*1.28,.42 if R>.2 else .34,z),(s*1.32,.42 if R>.2 else .34,z),R*.38,R*.30,'dark',.01); [ell((s*1.295,(.42 if R>.2 else .34)+R*.62*math.sin(q*1.257),z+R*.62*math.cos(q*1.257)),(.03,.045,.045),'dark',F0,8,6) for q in range(5)]
    box((s*1.06,.86,-.45),(.46,.06,1.9),'yellow',.03); [box((s*1.06,.893,-1.25+.28*k),(.44,.010,.13),'black',.002,(0,30,0)) for k in range(6)]
cyl((0,.92,1.36),(0,.92,1.64),.50,.47,'dark',.05); ring((0,.92,1.50),.50,.045,'yellow','z'); bolts((0,.92,1.645),.41,10,.055)
tube([(-.13,1.56,1.30),(0,1.60,1.345),(.13,1.56,1.30)],.032,'black')
# doctoral hat with a pit lamp
lathe([(.44,-.16),(.46,.02),(.43,.14),(0,.17)],'board',(0,1.93,.52),(12,0,0),40); box((0,2.115,.555),(1.16,.045,1.16),'board',.012,(12,38,0)); [ring((0,1.80,.50),.455,.024,'gold')]; ell((0,2.15,.56),(.09,.05,.09),'gold'); tube([(0,2.155,.56),(.36,2.10,.70),(.64,1.99,.86),(.66,1.80,.88)],.014,'gold',res=8); lathe([(.030,.0),(.055,-.05),(.065,-.24),(0,-.24)],'gold',(.66,1.82,.88)); cyl((0,1.90,.96),(0,1.885,1.08),.12,.145,'chrome'); cyl((0,1.885,1.075),(0,1.884,1.09),.125,.125,'lampwhite')
# the pipe is the exhaust
tube([(-.60,1.16,1.18),(-.82,1.18,1.36),(-.98,1.30,1.46)],[.030,.034,.05],'tweeddark',res=12); lathe([(0,-.06),(.09,-.04),(.125,.05),(.125,.22),(.10,.24),(.085,.22),(.085,.16),(0,.16)],'hair',(-1.02,1.32,1.48)); cyl((-1.02,1.47,1.48),(-1.02,1.50,1.48),.082,.080,'glowhot',.0,20)
lathe([(.46,0),(.57,0),(.57,.12),(.46,.12)],'chrome',(0,1.86,-.45)); bolts((0,1.985,-.45),.515,12,.045,'dark','y'); cyl((0,1.80,-.45),(0,1.90,-.45),.46,.46,'inside',0); box((0,1.62,-1.42),(1.3,.10,.9),'dark',.03)
for s in (-1,1): grid(lambda u,v:(s*(.60+.10*v),1.58+.44*v,-1.88+.92*u),4,4,'orange',.05); [tube([(s*.645,1.60,-1.80+.25*k),(s*.735,1.99,-1.80+.25*k)],.026,'orangedark',res=8) for k in range(4)]
[grid(lambda u,v,z=z,d=d:((u-.5)*2*(.60+.10*v),1.58+.44*v,z+d*.05*v),4,4,'orange',.05) for z,d in ((-1.86,-1),(-.98,1))]; tube([(-.71,2.03,-1.92),(.71,2.03,-1.92),(.71,2.03,-.92),(-.71,2.03,-.92)],.038,'orangedark',closed=True,smooth=False); box((0,1.78,-1.925),(1.0,.26,.02),'white',.02,(6,0,0)); T('PhD IN HOLES',(0,1.78,-1.945),.135,'dark',.005,(6,180,0))
tube([(0,.98,-1.75),(.05,.86,-2.05),(-.03,.92,-2.25),(.02,1.08,-2.36)],[.09,.07,.05,.015],'moleskin'); [box((s*.62,1.02,-1.79),(.18,.13,.05),'beacon',.03) for s in (-1,1)]; done('Mole',UV,35)
lathe([(0,0),(.58,0),(.60,.06),(.50,.22),(.0,1.02)],'steel',F0,(90,0,0)); [tube([(math.cos(a+q*math.pi)*r(a),math.sin(a+q*math.pi)*r(a),.10+.055*a) for a in [k*.25 for k in range(62)]],[.058-.0007*k for k in range(62)],'yellow',smooth=False,res=8) for q in (0,1) for r in ((lambda a:max(.02,.585*(1-.0605*a))),)]; ell((0,0,1.0),(.09,.09,.16),'chrome'); done('Drill',UV,35)

# --- 4 the saucer, dressed as a cow
TOP=[(1.46,.84),(1.42,.93),(1.30,.99),(1.05,1.075),(.86,1.135),(.72,1.18)]
def hy(r):
    for (r0,y0),(r1,y1) in zip(TOP,TOP[1:]):
        if r>=r1: t=(r0-r)/(r0-r1); return y0+(y1-y0)*max(0,min(1,t))
    return TOP[-1][1]
lathe([(0,.45),(.45,.42),(.62,.46),(.86,.54),(1.10,.63),(1.30,.72),(1.44,.79),(1.46,.84)],'ufo',res=72); lathe(TOP+[(.70,1.24),(.62,1.24),(.60,1.10),(0,1.06)],'cowwhite',res=72)
def patch(a0,r0,sz,seed,m='cowblack'):
    random.seed(seed); w=[random.uniform(.72,1.25) for _ in range(9)]; bm=bmesh.new(); n=36; rows=[]
    for j in range(6):
        row=[]
        for i in range(n):
            t=i/n*9; q=int(t); f=t-q; f=f*f*(3-2*f); R=sz*(w[q%9]*(1-f)+w[(q+1)%9]*f)*j/5; b=i/n*math.tau; r=max(.735,min(1.415,r0+math.sin(b)*R)); a=a0+math.cos(b)*R/r0; row.append(bm.verts.new((math.sin(a)*r,hy(r)+.009,math.cos(a)*r)))
        rows.append(row)
    for a,b in zip(rows,rows[1:]):
        for i in range(n): bm.faces.new((a[i],a[(i+1)%n],b[(i+1)%n],b[i]))
    bmesh.ops.remove_doubles(bm,verts=bm.verts,dist=1e-4); place(bm,F0); finish(bm,m)
[patch(a,r,z,k) for k,(a,r,z) in enumerate(((.55,1.10,.24),(1.5,1.18,.17),(2.25,1.02,.26),(3.3,1.16,.21),(4.15,1.05,.25),(5.0,1.20,.15),(5.75,1.08,.21),(1.05,.90,.10),(3.85,.88,.09)))]
ring((0,.845,0),1.47,.055,'orange',res=72); [ell((math.cos(k*math.tau/24)*1.515,.845,math.sin(k*math.tau/24)*1.515),(.045,.045,.045),'chrome',F0,8,6) for k in range(24)]; ring((0,1.215,0),.69,.052,'chrome'); [tube([(math.sin(a)*.50,.437,math.cos(a)*.50),(math.sin(a)*.86,.532,math.cos(a)*.86),(math.sin(a)*1.40,.766,math.cos(a)*1.40)],.010,'dark',res=6) for a in [k*math.tau/12 for k in range(12)]]
# udder: that is where the beam comes from
ell((0,.44,0),(.86,.40,.86),'udder'); ring((0,.40,0),.42,.030,'glowgreen'); [(tube([(math.sin(a)*.20,.30,math.cos(a)*.20),(math.sin(a)*.235,.20,math.cos(a)*.235),(math.sin(a)*.245,.13,math.cos(a)*.245)],[.075,.050,.045],'udder'),ell((math.sin(a)*.246,.125,math.cos(a)*.246),(.07,.05,.07),'glowgreen')) for a in [.785+k*1.5708 for k in range(4)]]
for k in range(4): a=.785+k*1.5708; c,s=math.sin(a),math.cos(a); tube([(c*.88,.58,s*.88),(c*1.02,.36,s*1.02),(c*1.08,.14,s*1.08)],[.085,.060,.062],'cowwhite',res=16); ell((c*1.03,.34,s*1.03),(.15,.13,.15),'cowwhite'); ell((c*1.045,.27,s*1.045),(.15,.08,.15),'cowblack') if k%2 else None; lathe([(.105,-.10),(.10,-.02),(.072,.045),(0,.05)],'hoof',(c*1.09,.10,s*1.09)); 
# face at the front: nose, nostrils, eyes, ears, horns
blob([ell((0,.90,1.42),(.66,.30,.34),'udder'),ell((0,.86,1.48),(.52,.24,.30),'udder')],'udder',.018,4); [ell((s*.14,.93,1.60),(.085,.065,.05),'hoof',(0,0,s*20)) for s in (-1,1)]; tube([(-.17,.815,1.60),(0,.785,1.635),(.17,.815,1.60)],.012,'hoof')
for s in (-1,1):
    lidded(s*.23,1.20,1.10,.27,'cowwhite' if s>0 else 'cowblack',24,(-s*.015,-.01)); blob([ell((s*.70,1.24,.78),(.42,.12,.22),'cowwhite' if s>0 else 'cowblack',(0,s*18,-s*16)),ell((s*.56,1.20,.80),(.20,.14,.18),'cowwhite' if s>0 else 'cowblack')],'cowwhite' if s>0 else 'cowblack',.014,3); ell((s*.72,1.225,.835),(.30,.07,.12),'udder',(0,s*18,-s*16))
    tube([(s*.40,1.24,.70),(s*.52,1.38,.72),(s*.54,1.54,.76),(s*.47,1.66,.80)],[.075,.062,.042,.008],'tooth',res=16)
    tube([(s*.30,2.06,-.10),(s*.40,2.32,-.12)],.013,'chrome'); [ring((s*(.30+.02*k),2.08+.045*k,-.10),.035,.007,'chrome','y',1,14) for k in range(5)]; ell((s*.405,2.35,-.12),(.13,.13,.13),'glowhot' if s>0 else 'glowgreen')
lathe([(.10,0),(.088,.03),(.070,.11),(.036,.155),(0,.16)],'gold',(0,.55,1.40)); ell((0,.55,1.40),(.05,.05,.05),'dark'); tube([(-.30,.76,1.36),(0,.70,1.40),(.30,.76,1.36)],.024,'red')
lathe([(.62,1.22)]+[(math.cos(a)*.64,1.22+math.sin(a)*.98) for a in [k*math.pi/2/12 for k in range(1,13)]],'glassgreen',res=48); [tube([(math.cos(a)*.645*c,1.22+math.sin(a)*.985,math.cos(a)*.645*s) for a in [k*math.pi/16 for k in range(17)]],.013,'chrome',smooth=False,res=8) for c,s in ((.707,.707),(.707,-.707))]; cyl((0,2.19,0),(0,2.24,0),.09,.06,'chrome')
box((0,1.20,.42),(.62,.16,.20),'dark',.05,(-20,0,0)); [ell((-.21+.105*k,1.29,.40),(.055,.04,.055),('glowgreen','red','yellow','glowblue','glowhot')[k],F0,10,8) for k in range(5)]
box((0,.98,-1.40),(.62,.20,.05),'yellow',.02,(24,0,0)); T('COW 9000',(0,.985,-1.432),.13,'dark',.005,(24,180,0)); tube([(0,.86,-1.48),(0,1.0,-1.70),(.05,.86,-1.88),(.03,.66,-1.86)],[.05,.035,.03,.03],'cowwhite'); blob([ell((.03,.58,-1.86),(.13,.22,.13),'cowblack'),ell((.05,.48,-1.86),(.07,.12,.07),'cowblack')],'cowblack',.012,2); done('Ufo',UV,40)
for k in range(12): a=(k+.5)*math.tau/12; lathe([(.10,0),(.095,.03),(0,.03)],'chrome',(math.cos(a)*1.30,.985,math.sin(a)*1.30),F0,20) if False else None; ring((math.cos(a)*1.30,1.0,math.sin(a)*1.30),.085,.016,'chrome',res=18); ell((math.cos(a)*1.30,1.005,math.sin(a)*1.30),(.155,.13,.155),('glowgreen','glowpurple','glowhot')[k%3],F0,16,12)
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
    for i in range(10): put('Tool%d'%(6+i),(-(i%5)*1.7,2.2-(i//5)*1.7,0),1,-58)
    X=-20
    def fig(x,yaw,*ps):
        for n,p,k in ps:
            o=O[n]
            if o.location.z>-400: o=o.copy(); bpy.context.collection.objects.link(o)
            a=math.radians(yaw); v=Vector(p); o.location=B(Vector((v.x*math.cos(a)+v.z*math.sin(a)+x,v.y,-v.x*math.sin(a)+v.z*math.cos(a)))); o.scale=(k,k,k); o.rotation_euler=(0,0,math.radians(-yaw))
    def cars(X,yaw):
        fig(X,yaw,('Trolley',F0,1),*[('WheelS',(x,.34,z),1) for x in (-.67,.67) for z in (-.72,.78)])
        fig(X-4.4,yaw,('Harvester',F0,1),('Roller',(0,.5,1.72),1),*[('WheelL',(s*1.02,.62,.42),1) for s in (-1,1)],*[('WheelS',(s*.82,.44,-1.45),1.3) for s in (-1,1)])
        fig(X-9.4,yaw,('Mole',F0,1),('Drill',(0,.92,1.60),1)); fig(X-14,yaw,('Ufo',F0,1),('UfoLights',F0,1))
    cars(X,-32); cars(X-60,148)
    P2=['Turbo','BigTank','Nozzles','Jar','Hourglass','Moon','Tape','Pockets','MagicBag','FlipFlops','Espresso','SpringBoots','Bob','NuclearBob','Door']
    for i,n in enumerate(P2): put(n,(-50-(i%8)*1.35,(1.6 if i<8 else 0)+(.9 if n=='Door' else 0),0),1 if n!='Door' else .35,-30 if n!='Door' else 180)
    sc=bpy.context.scene; w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.45,.55,.7,1); w.node_tree.nodes['Background'].inputs[1].default_value=.8
    l=bpy.data.lights.new('s','SUN'); l.energy=3.2; lo=bpy.data.objects.new('s',l); lo.rotation_euler=(math.radians(50),0,math.radians(150)); bpy.context.collection.objects.link(lo)
    for m in bpy.data.materials:
        if m.name.startswith('glass') or m.name=='beam': b=m.node_tree.nodes['Principled BSDF']; b.inputs['Alpha'].default_value=.25; m.surface_render_method='BLENDED'
    cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); bpy.context.collection.objects.link(co); sc.camera=co; sc.render.engine='BLENDER_EEVEE'; sc.view_settings.view_transform='Standard'
    def shot(n,p,t,lens,w,h):
        co.location=B(p); co.rotation_euler=(B(t)-B(p)).to_track_quat('-Z','Y').to_euler(); cam.lens=lens; sc.render.resolution_x=w; sc.render.resolution_y=h; sc.render.filepath=OUT+'/'+n; bpy.ops.render.render(write_still=True)
    shot('g_c1.png',(X-1.9,2.0,6.6),(X-1.9,1.05,0),32,1500,850); shot('g_c2.png',(X-11.6,2.4,7.6),(X-11.6,1.1,0),32,1500,850); shot('g_back.png',(X-67,4,15),(X-67,1.1,0),32,1800,620)

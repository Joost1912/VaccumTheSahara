# Finds, museum, casino and helpers. Unity-style coordinates; figures and vehicles look towards +z, buildings face -z.
import os
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = HERE+'/base.py' if os.path.exists(HERE+'/base.py') else HERE+'/../../Base/Source~/base.py'
src2 = open(BASE,encoding='utf8').read(); src2 = src2[:src2.index('# ---- garages')]
_me = __file__; __file__ = os.path.abspath(BASE); exec(src2); __file__ = _me
COL.update(gold=(1,.74,.20),felt=(.05,.36,.20),carpet=(.45,.05,.09),carpet2=(.62,.10,.12),panel=(.24,.10,.07),panel2=(.36,.16,.09),wallred=(.34,.05,.10),wheelred=(.78,.06,.06),wheelgreen=(.05,.55,.22),wheelblack=(.03,.03,.035),
  neonpink=(1,.20,.62),neonblue=(.20,.65,1),neongold=(1,.72,.18),glowgreen=(.35,1,.40),duck=(1,.80,.06),beak=(1,.42,.05),denimx=(.20,.32,.60),skinx=(.95,.70,.56),bone=(.93,.88,.76),egg=(.80,.88,.72),spot=(.36,.58,.42),
  banana=(1,.80,.10),meteor=(.22,.19,.20),camel=(.78,.54,.30),cameldark=(.52,.33,.17),dress=(.55,.32,.66),shawl=(.95,.62,.72),hairgrey=(.82,.82,.86),coon=(.45,.45,.50),coondark=(.13,.12,.14),coonlight=(.84,.83,.82),
  tapex=(.80,.70,.42),tape2=(.70,.59,.32),marble=(.90,.88,.84),helmet=(1,.78,.08),leaf=(.36,.56,.22),lapis=(.10,.22,.62),purple=(.50,.24,.72),bottle=(.22,.55,.34),cardboard=(.68,.50,.30))
EMIT.update(neonpink=2.2,neonblue=1.9,neongold=1.7,glowgreen=1.7,gold=.0)
F0=(0,0,0)
def eyes(x,y,z,s,look=.0,lid=None):
    for q in (-1,1):
        ell((q*x,y,z),(s,s,s),'eyewhite'); ell((q*x+look,y,z+s*.36),(s*.5,s*.5,s*.36),'black')
        if lid: ell((q*x,y+s*.10,z-.004),(s*1.08,s*.98,s*1.04),lid,(-28,0,0))
def flat(s,c,size,m,yaw=180,depth=.003): T(s,c,size,m,depth,(-90,yaw,0))

# ================================================================== finds, standing on the ground, about half a metre
def find(n): done('Find%d'%n,.27,35)
ell((0,.05,0),(.27,.09,.62),'mint'); ell((0,.03,0),(.29,.06,.64),'orange'); tube([(-.10,.08,-.03),(-.04,.16,.10),(0,.10,.21)],.018,'pink'); tube([(.10,.08,-.03),(.04,.16,.10),(0,.10,.21)],.018,'pink'); find(0)
for s in (-1,1): ring((s*.17,.17,.06),.13,.022,'black','z',.85); cyl((s*.17,.17,.055),(s*.17,.17,.065),.125,.125,'carglass',0); tube([(s*.30,.20,.06),(s*.31,.20,-.22),(s*.31,.13,-.32)],.016,'yellow')
tube([(-.05,.20,.06),(0,.225,.07),(.05,.20,.06)],.018,'black'); box((.17,.17,.075),(.012,.16,.005),'white',.002,(0,0,28)); find(1)
tube([(0,.52,-.02),(0,.32,-.02),(0,.15,.02),(0,.10,.16),(0,.095,.28)],[.10,.10,.105,.095,.075],'white',res=18); ell((0,.095,.27),(.17,.17,.16),'red'); ell((0,.10,-.03),(.19,.18,.19),'red'); [ring((0,y,-.02),.102,.014,'red') for y in (.50,.44)]; ell((.06,.19,.20),(.06,.05,.05),'black',F0,10,8); find(2)
ell((0,.17,-.02),(.38,.30,.48),'duck'); ell((0,.40,.12),(.27,.26,.27),'duck'); tube([(0,.22,-.20),(0,.33,-.33)],[.09,.01],'duck'); ell((0,.375,.26),(.15,.045,.14),'beak'); [ell((s*.18,.20,-.03),(.07,.17,.28),'yellow') for s in (-1,1)]; [ell((s*.085,.445,.225),(.055,.065,.03),'black',F0,12,8) for s in (-1,1)]; find(3)
for i in range(6): box((0,.035+.065*i,0),(.60-.095*i,.065,.60-.095*i),'tapex',.008)
box((0,.41,0),(.07,.05,.07),'gold',.01); box((0,.05,.303),(.10,.10,.01),'inside',.002); find(4)
cyl((0,.12,-.22),(0,.15,.16),.12,.12,'glass',.03); cyl((0,.15,.16),(0,.155,.26),.11,.045,'glass'); cyl((0,.155,.26),(0,.16,.36),.045,.045,'glass'); cyl((0,.16,.34),(0,.163,.41),.042,.05,'wood'); cyl((0,.12,-.16),(0,.145,.12),.055,.055,'white'); ring((0,.13,-.02),.058,.010,'red','z'); find(5)
box((0,.26,0),(.20,.42,.075),'lapis',.025); box((0,.34,.040),(.15,.15,.01),'glowgreen',.004); [box((-.05+.05*(k%3),.21-.045*(k//3),.040),(.036,.028,.012),'white',.004) for k in range(12)]; cyl((.07,.46,0),(.07,.60,0),.016,.013,'black'); find(6)
cyl((0,.02,0),(0,.36,0),.115,.115,'red',.012); cyl((0,.36,0),(0,.385,0),.112,.095,'chrome'); cyl((0,.0,0),(0,.02,0),.095,.112,'chrome'); box((0,.21,.112),(.13,.16,.02),'white',.008); T('SAND',(0,.22,.126),.055,'red',.003,F0); T('COLA',(0,.17,.126),.05,'red',.003,F0); find(7)
box((0,.07,0),(.17,.07,.52),'black',.02); [cyl((-.045+.045*(k%3),.10,.12-.06*(k//3)),(-.045+.045*(k%3),.118,.12-.06*(k//3)),.016,.016,('white','white','white')[k%3],.003,10) for k in range(12)]; cyl((0,.10,.20),(0,.12,.20),.025,.025,'red',.004,14); find(8)
lathe([(0,0),(.17,.0),(.19,.10),(.15,.26),(.10,.32),(0,.32)],'blue'); ell((0,.38,.02),(.20,.19,.19),'skinx'); lathe([(.135,0),(.12,.10),(.05,.26),(0,.34)],'red',(0,.42,0)); ell((0,.30,.09),(.20,.24,.12),'white'); ell((0,.375,.125),(.07,.06,.06),'nose'); [ell((s*.045,.42,.10),(.03,.035,.03),'black',F0,10,8) for s in (-1,1)]; [ell((s*.08,.03,.10),(.12,.08,.20),'black') for s in (-1,1)]; ring((0,.17,0),.178,.02,'black'); box((0,.17,.18),(.06,.05,.02),'gold',.005); find(9)
box((0,.17,0),(.50,.32,.07),'dark',.02); box((0,.20,.036),(.42,.18,.01),'cream',.005); box((0,.19,.040),(.24,.08,.01),'inside',.005)
for s in (-1,1): ring((s*.10,.19,.044),.032,.010,'white','z'); box((s*.12,.05,.036),(.08,.03,.012),'mid',.004)
T('DESERT HITS',(0,.265,.043),.045,'red',.003,F0); find(10)
tube([(0,.22,-.32),(0,.22,.10)],.018,'gold'); lathe([(.018,0),(.03,.10),(.07,.18),(.14,.23),(.13,.23),(.02,.10)],'gold',(0,.22,.10),(90,0,0)); tube([(0,.22,.06),(0,.10,.02),(0,.08,-.12),(0,.14,-.20),(0,.22,-.16)],.016,'gold'); [cyl((0,.18,z),(0,.30,z),.02,.02,'chrome') for z in (-.12,-.05,.02)]; lathe([(.012,0),(.028,.05),(.0,.05)],'gold',(0,.22,-.32),(-90,0,0)); [box((s*.10,.01,-.08),(.02,.02,.3),'dark',.005) for s in (-1,1)]; tube([(-.10,.02,-.08),(0,.10,-.08),(.10,.02,-.08)],.012,'dark'); find(11)
ell((0,.23,.0),(.30,.28,.34),'bone'); box((0,.09,.07),(.17,.11,.16),'bone',.03); [ell((s*.07,.23,.145),(.085,.095,.06),'inside') for s in (-1,1)]; ell((0,.155,.168),(.04,.05,.03),'inside'); [box((-.055+.037*k,.055,.152),(.028,.05,.012),'tooth',.004) for k in range(4)]; cyl((0,.335,-.01),(0,.355,-.01),.26,.25,'wood',.008); cyl((0,.35,-.01),(0,.47,-.01),.13,.10,'wood',.02); ring((0,.37,-.01),.128,.012,'red'); find(12)
cyl((0,.22,-.06),(0,.22,.06),.19,.19,'red',.02); cyl((0,.22,.058),(0,.22,.066),.16,.16,'white',.0); [cyl((s*.11,.42,0),(s*.13,.47,0),.075,.055,'gold') for s in (-1,1)]; tube([(-.06,.47,0),(0,.53,0),(.06,.47,0)],.014,'gold'); [tube([(s*.10,.07,0),(s*.15,.0,0)],.02,'gold') for s in (-1,1)]; box((0,.27,.072),(.016,.11,.008),'black',.002); box((.035,.22,.072),(.08,.014,.008),'black',.002); [cyl((math.cos(a)*.135,.22+math.sin(a)*.135,.066),(math.cos(a)*.135,.22+math.sin(a)*.135,.070),.010,.010,'black',0,8) for a in [k*math.tau/12 for k in range(12)]]; find(13)
lathe([(0,0),(.12,0),(.10,.03),(.05,.06),(.08,.09),(.19,.15),(.20,.20),(.13,.26),(.06,.28),(.05,.31),(.02,.35),(0,.36)],'gold'); tube([(0,.17,.16),(0,.18,.30),(0,.25,.38)],[.06,.035,.022],'gold'); tube([(0,.24,-.15),(0,.30,-.27),(0,.20,-.33),(0,.13,-.20)],.018,'gold'); ell((0,.375,0),(.05,.05,.05),'red',F0,12,8); tube([(0,.27,.40),(.04,.36,.42),(-.03,.46,.40),(.03,.56,.42)],[.018,.035,.03,.004],'neonblue'); find(14)
ell((0,.24,.02),(.26,.34,.26),'gold'); lathe([(.0,.0),(.24,.0),(.26,.16),(.20,.34),(.10,.42),(0,.43)],'gold',(0,.05,-.05),F0,24,.62)
for k in range(5): [box((s*(.17+.012*(4-k)),.09+.065*k,.05-.004*k),(.05,.03,.16),'lapis',.006) for s in (-1,1)]
[ell((s*.055,.27,.140),(.065,.035,.03),'white') for s in (-1,1)]; [ell((s*.055,.27,.152),(.028,.032,.02),'black',F0,10,8) for s in (-1,1)]; cyl((0,.12,.13),(0,.0,.15),.022,.03,'lapis'); tube([(0,.42,.06),(0,.47,.13),(0,.53,.12)],[.02,.028,.018],'neonblue'); find(15)
ell((0,.25,0),(.36,.50,.36),'egg'); random.seed(3)
for k in range(12): a=k*2.4; y=.06+.034*k; r=.178*math.sqrt(max(.05,1-((y-.25)/.25)**2)); ell((math.cos(a)*r,y,math.sin(a)*r),(.07,.07,.07),'spot',F0,10,8)
tube([(-.10,.43,.10),(-.04,.38,.155),(.0,.42,.13),(.05,.37,.15),(.10,.41,.10)],.006,'black',smooth=False); ring((0,.03,0),.17,.035,'wood'); find(16)
lathe([(.17,0),(.19,0),(.20,.12),(.18,.12)],'gold',(0,.02,0)); [lathe([(.035,0),(.0,.15)],'gold',(math.cos(a)*.185,.12,math.sin(a)*.185),F0,8) for a in [k*math.tau/7 for k in range(7)]]; [ell((math.cos(a)*.185,.285,math.sin(a)*.185),(.045,.045,.045),('red','neonblue','glowgreen')[k%3],F0,10,8) for k,a in enumerate([k*math.tau/7 for k in range(7)])]; [ell((math.cos(a)*.195,.075,math.sin(a)*.195),(.045,.045,.045),('red','lapis')[k%2],F0,10,8) for k,a in enumerate([(k+.5)*math.tau/8 for k in range(8)])]; ring((0,.03,0),.19,.018,'white'); find(17)
box((0,.17,0),(.46,.28,.26),'chrome',.05); box((0,.03,0),(.42,.05,.24),'black',.02); [box((0,.315,s*.055),(.32,.01,.05),'inside',.002) for s in (-1,1)]; [box((-.02,.36,s*.055),(.26,.18,.035),'tapex',.02) for s in (-1,1)]; [box((-.02,.365,s*.055),(.22,.14,.037),'cream',.015) for s in (-1,1)]; box((.245,.22,0),(.03,.03,.07),'black',.01); cyl((.232,.12,0),(.25,.12,0),.025,.025,'red'); find(18)
lathe([(0,0),(.17,0),(.18,.03),(.15,.10),(0,.10)],'wood'); ell((0,.25,0),(.36,.34,.36),'glass'); ell((0,.12,0),(.26,.06,.26),'white'); lathe([(.10,0),(.0,.13)],'leaf',(0,.14,0),F0,10); lathe([(.075,0),(.0,.12)],'leaf',(0,.21,0),F0,10); [ell((math.cos(k*2.4)*.12*(k%3+1)/3,.18+.02*k,math.sin(k*2.4)*.12*(k%3+1)/3),(.018,.018,.018),'white',F0,6,5) for k in range(9)]; find(19)
lathe([(0,.10),(.12,.10),(.30,.18),(.12,.25),(0,.25)],'chrome'); ell((0,.25,0),(.20,.20,.20),'glass'); ell((0,.27,0),(.09,.12,.09),'glowgreen'); [ell((s*.025,.29,.04),(.03,.045,.02),'black',F0,8,6) for s in (-1,1)]; [ell((math.cos(a)*.23,.17,math.sin(a)*.23),(.04,.03,.04),('neonpink','neonblue','neongold')[k%3],F0,8,6) for k,a in enumerate([k*math.tau/9 for k in range(9)])]; [tube([(math.cos(a)*.10,.12,math.sin(a)*.10),(math.cos(a)*.17,.0,math.sin(a)*.17)],.012,'mid') for a in (0,2.09,4.19)]; find(20)
tube([(0,.05,.27),(0,.10,.21),(0,.27,.02),(0,.37,-.16),(0,.46,-.20)],[.025,.055,.075,.05,.02],'gold',res=6); box((0,.03,.0),(.26,.06,.34),'black',.015); tube([(0,.06,0),(0,.22,.04)],.012,'chrome'); find(21)
bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=3,radius=.23)
for v in bm.verts: v.co*=1+.42*noise.noise(v.co*7); v.co.y=v.co.y*.85+.20
place(bm,F0); finish(bm,'meteor')
for k in range(9): y=1-2*(k+.7)/9.6; r=math.sqrt(1-y*y); d=Vector((math.cos(k*2.4)*r,y,math.sin(k*2.4)*r))*.23; q=d*(1+.42*noise.noise(d*7)); ell((q.x,q.y*.85+.20,q.z),(.07,.06,.07),'neonpink' if k%2 else 'neongold',F0,8,6)
find(22)
box((0,.05,0),(.26,.10,.26),'black',.015); T('No. 1',(0,.05,.133),.06,'gold',.003,F0); lathe([(.12,0),(.13,.02),(.10,.10),(.035,.13),(0,.13)],'gold',(0,.10,0)); cyl((0,.22,0),(0,.54,0),.022,.022,'gold'); ell((0,.55,0),(.06,.06,.06),'gold'); find(23)

# ================================================================== museum, walls 8.6 x 6.4 m, open to the front (-z)
W,D,H=8.6,6.4,3.7; F=-D/2
box((0,.04,0),(W+.3,.08,D+.3),'dark',.03); box((0,.09,0),(W-.3,.03,D-.3),'marble',.005)
for i in range(9): box((-W/2+.5+i*.95,.108,0),(.02,.004,D-.5),'plaster2',0)
box((0,H/2,D/2-.12),(W,H,.24),'plaster',.05); [box((s*(W/2-.12),H/2,0),(.24,H,D),'plaster',.05) for s in (-1,1)]
[box((s*3.0,H/2,F+.12),(2.6,H,.24),'plaster',.05) for s in (-1,1)]; box((0,3.3,F+.12),(W,.85,.24),'plaster',.05)
[box((s*(W/2-.0),.35,0),(.08,.6,D-.2),'orange',.03) for s in (-1,1)]; [box((s*3.0,.35,F-.02),(2.5,.6,.06),'orange',.03) for s in (-1,1)]
box((0,H+.10,0),(W+.5,.22,D+.5),'orange',.06); box((0,H+.24,0),(W+.1,.12,D+.1),'plaster2',.04)
for s in (-1,1):
    for x in (1.95,4.0): cyl((s*x,.10,F-.45),(s*x,3.55,F-.45),.20,.17,'marble',.02); box((s*x,.12,F-.45),(.56,.18,.56),'plaster2',.03); box((s*x,3.56,F-.45),(.50,.14,.50),'plaster2',.03)
box((0,3.72,F-.42),(W+.5,.24,.9),'plaster2',.05)
bm=bmesh.new(); a=[bm.verts.new((x,y,F-.75)) for x,y in ((-4.5,3.83),(4.5,3.83),(0,5.25))]; b=[bm.verts.new((x,y,F-.15)) for x,y in ((-4.5,3.83),(4.5,3.83),(0,5.25))]; bm.faces.new(a); bm.faces.new(b); [bm.faces.new((a[i],a[(i+1)%3],b[(i+1)%3],b[i])) for i in range(3)]; place(bm,F0); finish(bm,'orange',.05)
box((0,4.26,F-.80),(3.9,.66,.14),'dark',.06); T('MUSEUM',(0,4.26,F-.89),.62,'signwhite')
[box((0,.03+.035*k,F-.95+.28*k),(4.4-.3*k,.06,.6),'plaster2',.02) for k in range(2)]
# shelves: two boards at the back, one on each side
for y in (.72,1.72): box((0,y,D/2-.52),(7.6,.07,.60),'panel2',.015); box((0,y-.10,D/2-.80),(7.6,.20,.05),'dark',.01)
[box((x,.40,D/2-.50),(.08,.62,.5),'panel2',.01) for x in (-3.7,-1.25,1.25,3.7)]; [box((x,1.2,D/2-.30),(.08,.95,.12),'panel2',.01) for x in (-3.7,-1.25,1.25,3.7)]
for s in (-1,1):
    box((s*(W/2-.52),.95,-.35),(.60,.07,4.9),'panel2',.015); box((s*(W/2-.80),.85,-.35),(.05,.20,4.9),'dark',.01); [box((s*(W/2-.50),.5,z),(.5,.85,.08),'panel2',.01) for z in (-2.7,-.35,2.0)]
box((0,3.55,0),(W-.4,.06,D-.4),'plaster2',.01); [box((x,3.49,z),(1.3,.05,.18),'lampwhite',.01) for x in (-2.4,0,2.4) for z in (-1.3,1.2)]
box((0,.115,-.3),(2.4,.012,4.2),'carpet',.004); [box((s*1.12,.120,-.3),(.05,.012,4.2),'gold',.003) for s in (-1,1)]
done('Museum',UV,30)

# ================================================================== casino room inside the headquarters (floor y = 0, room 9.6 x 6.0 x 3.1, door in the front wall)
W,D,H=9.6,6.0,3.1; F=-D/2
box((0,.0,0),(W,.03,D),'carpet',0)
for i in range(9):
    for j in range(6):
        if (i+j)%2==0: box((-4.4+1.1*i,.016,-2.5+1.0*j),(.36,.01,.36),'carpet2',.002,(0,45,0))
def wall(c,w,yaw):
    x,z=c; R=rotm((0,yaw,0))
    def P(dx,y,dz): p=R@Vector((dx,0,dz)); return (x+p.x,y,z+p.z)
    box(P(0,.5,0),(w,1.0,.06),'panel',.01,(0,yaw,0)); box(P(0,1.04,-.02),(w,.07,.12),'gold',.02,(0,yaw,0)); box(P(0,2.05,.01),(w,2.1,.04),'wallred',.005,(0,yaw,0)); box(P(0,3.02,-.02),(w,.12,.12),'gold',.03,(0,yaw,0)); n=int(w/1.1)
    for k in range(n): box(P(-w/2+(k+.5)*w/n,.52,-.035),(w/n-.22,.66,.03),'panel2',.015,(0,yaw,0))
wall((0,D/2-.04),W,0); wall((-W/2+.04,0),D,-90); wall((W/2-.04,0),D,90)
[wall((s*3.12,F+.04),3.36,180) for s in (-1,1)]; box((0,2.75,F+.04),(2.9,.62,.06),'wallred',.005)
box((0,H+.0,0),(W,.04,D),'inside',.0); [box((x,H-.06,0),(.14,.10,D),'panel2',.02) for x in (-3.2,0,3.2)]
# neon over the back wall
T('LUCKY CACTUS',(0,2.42,D/2-.16),.52,'neonpink',.03); T('totally legal club',(0,1.93,D/2-.16),.24,'neonblue',.02)
ring((-2.75,2.35,D/2-.15),.34,.025,'neongold','z'); ring((2.75,2.35,D/2-.15),.34,.025,'neongold','z'); [T('$',(s*2.75,2.35,D/2-.15),.42,'neongold',.02) for s in (-1,1)]
# bar on the right
box((3.75,.55,.6),(.62,1.1,3.0),'panel2',.03); box((3.72,1.13,.6),(.82,.07,3.2),'gold',.02); [box((3.43,.55,-.5+.75*k),(.03,.8,.55),'panel',.01) for k in range(4)]
[box((4.55,1.25+.45*k,.6),(.30,.04,2.8),'panel2',.01) for k in range(3)]; random.seed(8)
for k in range(3):
    for q in range(9): z=-.62+.30*q; m=random.choice(['bottle','red','neongold','blue','mint','purple']); h=random.uniform(.18,.30); cyl((4.55,1.27+.45*k,z),(4.55,1.27+.45*k+h*.62,z),.055,.055,m,.01,12); cyl((4.55,1.27+.45*k+h*.6,z),(4.55,1.27+.45*k+h,z),.03,.02,m,.004,10)
[(cyl((2.95,0,z),(2.95,.72,z),.04,.04,'chrome'),cyl((2.95,.72,z),(2.95,.82,z),.21,.21,'red',.03),cyl((2.95,0,z),(2.95,.03,z),.22,.20,'chrome')) for z in (-.3,.6,1.5)]
# slot machines on the left
for k in range(3):
    z=-1.2+1.15*k; box((-4.35,.45,z),(.62,.9,.72),('red','purple','blue')[k],.05); box((-4.40,1.30,z),(.52,.85,.72),('red','purple','blue')[k],.06); box((-4.13,1.32,z),(.04,.36,.56),'signwhite',.01); [T('7',(-4.10,1.32,z-.17+.17*q),.24,'wheelred',.006,(0,90,0)) for q in range(3)]; ell((-4.40,1.78,z),(.30,.22,.50),'neongold'); box((-4.07,.92,z),(.22,.05,.62),'gold',.02); tube([(-4.35,1.0,z+.40),(-4.35,1.45,z+.42)],.02,'chrome'); ell((-4.35,1.49,z+.42),(.10,.10,.10),'red')
# chandelier and velvet ropes
cyl((-.6,H-.05,.5),(-.6,2.55,.5),.02,.02,'gold'); ring((-.6,2.50,.5),.42,.03,'gold'); ring((-.6,2.62,.5),.24,.025,'gold'); [ell((-.6+math.cos(a)*.42,2.57,.5+math.sin(a)*.42),(.09,.14,.09),'lampwhite',F0,10,8) for a in [k*math.tau/8 for k in range(8)]]
for s in (-1,1):
    for z in (-2.55,-1.35): cyl((s*1.75,0,z),(s*1.75,.85,z),.03,.03,'gold'); ell((s*1.75,.89,z),(.10,.10,.10),'gold'); cyl((s*1.75,0,z),(s*1.75,.03,z),.14,.12,'gold')
    tube([(s*1.75,.80,-2.55),(s*1.75,.58,-1.95),(s*1.75,.80,-1.35)],.03,'wheelred')
done('Casino',UV,30)
# --- the table: wheel on the left, felt on the right; players stand in front (-z)
lathe([(0,0),(.42,.0),(.40,.05),(.16,.10),(.14,.62),(.30,.74),(0,.74)],'panel2',(-.95,0,0)); lathe([(0,0),(.42,.0),(.40,.05),(.16,.10),(.14,.62),(.30,.74),(0,.74)],'panel2',(.85,0,0))
box((.45,.80,0),(2.6,.12,1.35),'panel2',.05); box((.62,.865,0),(2.16,.02,1.16),'felt',.004); tube([(-.42,.88,-.66),(1.74,.88,-.66),(1.80,.88,0),(1.74,.88,.66),(-.42,.88,.66)],.055,'panel',smooth=False)
lathe([(.0,.74),(.60,.74),(.70,.84),(.70,.96),(.665,.98),(.63,.96),(.56,.90),(.52,.885),(0,.87)],'panel2',(-.95,0,0),F0,64); lathe([(.665,.985),(.63,.966),(.575,.915),(.565,.92),(.62,.975),(.655,.99)],'gold',(-.95,0,0),F0,64)
for x,m,s in ((-.05,'wheelred','RED'),(.62,'wheelblack','BLACK'),(1.29,'wheelgreen','GREEN')):
    box((x,.878,-.22),(.60,.008,.50),'signwhite',.002); box((x,.880,-.22),(.57,.010,.47),m,.002); flat(s,(x,.887,-.17),.145,'signwhite'); flat('x 36' if s=='GREEN' else 'x 2',(x,.887,-.33),.11,'neongold')
flat('LUCKY CACTUS',(.62,.877,.30),.20,'gold'); done('RouletteTable',UV,30)
# --- the turning part: pocket k is at angle k/37 of a turn, European order
ORDER=[0,32,15,19,4,21,2,25,17,34,6,27,13,36,11,30,8,23,10,5,24,16,33,1,20,14,31,9,22,18,29,7,28,12,35,3,26]; REDS={1,3,5,7,9,12,14,16,18,19,21,23,25,27,30,32,34,36}
def sector(a0,a1,r0,y0,r1,y1,m,n=3):
    bm=bmesh.new(); A=[bm.verts.new((math.sin(a0+(a1-a0)*k/n)*r0,y0,math.cos(a0+(a1-a0)*k/n)*r0)) for k in range(n+1)]; C=[bm.verts.new((math.sin(a0+(a1-a0)*k/n)*r1,y1,math.cos(a0+(a1-a0)*k/n)*r1)) for k in range(n+1)]
    fs=[bm.faces.new((A[k],A[k+1],C[k+1],C[k])) for k in range(n)]; place(bm,F0)
    for f in bm.faces:
        if f.normal.z<0: f.normal_flip()
    finish(bm,m)
for k,num in enumerate(ORDER):
    a=k*math.tau/37; h=math.tau/74; m='wheelgreen' if num==0 else 'wheelred' if num in REDS else 'wheelblack'
    sector(a-h,a+h,.39,.030,.515,.045,m); sector(a-h,a+h,.27,.0,.39,.004,m); s,c=math.sin(a),math.cos(a)
    T(str(num),(s*.455,.043,c*.455),.062,'signwhite',.003,(-90+7,math.degrees(a),0)); q=a+h; tube([(math.sin(q)*.27,.012,math.cos(q)*.27),(math.sin(q)*.395,.034,math.cos(q)*.395)],.0045,'gold',res=6)
ring((0,.034,0),.392,.006,'gold','y',1,74); ring((0,.046,0),.517,.006,'gold','y',1,74)
lathe([(.275,.0),(.26,.03),(.14,.075),(.07,.10),(.05,.18),(.035,.20),(.03,.24),(0,.26)],'panel2',F0,F0,48); [tube([(0,.17,0),(math.sin(a)*.16,.165,math.cos(a)*.16)],.012,'gold') for a in [k*math.tau/4 for k in range(4)]]; [ell((math.sin(a)*.165,.165,math.cos(a)*.165),(.04,.04,.04),'gold',F0,12,8) for a in [k*math.tau/4 for k in range(4)]]; ell((0,.265,0),(.06,.06,.06),'gold'); done('RouletteWheel',UV,30)
cyl((0,0,0),(0,.018,0),.045,.045,'wheelred',.003,24); [box((math.cos(a)*.040,.009,math.sin(a)*.040),(.014,.019,.014),'signwhite',.001,(0,-math.degrees(a),0)) for a in [k*math.tau/6 for k in range(6)]]; cyl((0,.018,0),(0,.0195,0),.026,.026,'signwhite',0,20); done('Chip')

# ================================================================== helpers. Moving parts are models of their own, with the joint at the origin.
COL.update(blush=(.96,.50,.46),sockx=(.70,.62,.80),curler=(.98,.45,.68),apron=(.97,.93,.86),sack=(.74,.58,.34),rope=(.52,.36,.18),soot=(.10,.10,.10),cactus=(.25,.52,.20),cactuslight=(.42,.68,.28),tongue=(.90,.35,.40),lash=(.09,.06,.05),sandheap=(.93,.66,.32),khaki=(.66,.52,.28),teal=(.10,.55,.58))
def prof(pts):
    """radius at a height, smooth between the points"""
    def f(y):
        if y<=pts[0][1]: return pts[0][0]
        for (r0,y0),(r1,y1) in zip(pts,pts[1:]):
            if y<=y1: t=(y-y0)/(y1-y0); t=t*t*(3-2*t); return r0+(r1-r0)*t
        return pts[-1][0]
    return f
def grid(fn,nu,nv,m,thick=0):
    bm=bmesh.new(); V=[[bm.verts.new(Vector(fn(i/nu,j/nv))) for i in range(nu+1)] for j in range(nv+1)]
    for j in range(nv):
        for i in range(nu): bm.faces.new((V[j][i],V[j][i+1],V[j+1][i+1],V[j+1][i]))
    if thick: bm.normal_update(); bmesh.ops.solidify(bm,geom=bm.faces[:],thickness=thick)
    place(bm,F0); return finish(bm,m)
def turned(f,y0,y1,m,off=0,n=26,sz=1): return lathe([(0,y0)]+[(f(y0+(y1-y0)*k/n)+off,y0+(y1-y0)*k/n) for k in range(n+1)]+[(0,y1)],m,sz=sz)
def wrap(f,a0,a1,y0,y1,off,m,sz=1,thick=.012): return grid(lambda u,v:(math.sin(math.radians(a0+(a1-a0)*u))*(f(y0+(y1-y0)*v)+off),y0+(y1-y0)*v,math.cos(math.radians(a0+(a1-a0)*u))*(f(y0+(y1-y0)*v)+off)*sz),14,8,m,thick)
def on(f,a,y,off=0,sz=1): a=math.radians(a); return Vector((math.sin(a)*(f(y)+off),y,math.cos(a)*(f(y)+off)*sz))
def goggle(x,y,z,s,lid,k=.42,look=(0,0),p=.46):
    """a big round eye with a lid"""
    ell((x,y,z),(s,s,s*.9),'eyewhite',F0,28,18); ell((x+look[0],y+look[1],z+s*.36),(s*p,s*p,s*.26),'black',F0,18,12); ell((x+look[0]+s*.10,y+look[1]+s*.11,z+s*.47),(s*.13,s*.13,s*.06),'eyewhite',F0,10,8)
    R=s*.54; low=66-95*k
    if lid: grid(lambda u,v:(x+math.cos(u*math.pi)*R,y+math.sin(u*math.pi)*R*math.sin(math.radians(low+(200-low)*v)),z+math.sin(u*math.pi)*R*.92*math.cos(math.radians(low+(200-low)*v))),22,14,lid,s*.035)

# The crew wears the overalls of the base and is built like the six players: one round shape, big eyes, few details.
COL.update(hotlamp=(1,.45,.10),suit=(.93,.85,.73),suitdark=(.80,.70,.58),strap=(.20,.19,.21),glove=(.95,.42,.09),boot=(.17,.15,.16),sole=(.10,.09,.10),cactus=(.30,.60,.25),cactuslight=(.50,.78,.34),camel=(.86,.62,.36),cameldark=(.55,.35,.19),camellight=(.95,.80,.58),line=(.16,.08,.07),hivis=(.98,.47,.08),reflect=(.95,.96,.90))
EMIT.update(hotlamp=2.2)
def egg(R,y0,yc,y1,p0=2.6,p1=2.5): return lambda y:R*max(0,1-(abs(yc-y)/(yc-y0) if y<yc else (y-yc)/(y1-yc))**(p0 if y<yc else p1))**.5
def skin(f,y0,y1,m,off=0,n=30,res=64):
    ys=[y0+(y1-y0)*(.5-.5*math.cos(math.pi*k/n)) for k in range(n+1)]; return lathe([(0,ys[0])]+[(f(y)+off*(1 if 0<k<n else .2),y) for k,y in enumerate(ys)]+[(0,ys[-1])],m,res=res)
def strip(f,y0,y1,m,off): return skin(f,y0,y1,m,off,8)
def eye(x,y,z,s,lid,low=18,look=(0,0),p=.50,turn=0):
    """big eye with a heavy lid, like the players have them"""
    ell((x,y,z),(s,s,s),'eyewhite',F0,36,24); d=Vector((look[0]+math.sin(math.radians(turn))*.40,look[1],.40)); q=Vector((x,y,z))+d*s; ell(q,(s*p,s*p,s*.26),'black',(0,turn,0),24,14); ell(q+Vector((s*.10,s*.11,s*.10)),(s*.14,s*.14,s*.07),'eyewhite',F0,12,8); R=s*.545
    grid(lambda u,v:(x+math.cos(u*math.pi)*R,y+math.sin(u*math.pi)*R*math.sin(math.radians(low+(200-low)*v)),z+math.sin(u*math.pi)*R*math.cos(math.radians(low+(200-low)*v))),26,18,lid,s*.045)
def mitt(c,m,k=1,side=1): x,y,z=c; return blob([ell((x,y,z),(.17*k,.16*k,.18*k),m),ell((x-side*.07*k,y+.05*k,z+.03*k),(.08*k,.10*k,.08*k),m)],m,.011,4)
def bootpair(y,s=1):
    """one foot, hanging from the hip at the origin down to -y"""
    cyl((0,.05,0),(0,-y+.13,0),.088*s,.082*s,'suit',.02,28); ring((0,-y+.15,0),.090*s,.018,'hivis',res=28); blob([ell((0,-y+.085,.075),(.21*s,.17,.30*s),'boot'),ell((0,-y+.10,-.01),(.18*s,.19,.19*s),'boot')],'boot',.011,4); ell((0,-y+.018,.055),(.235*s,.05,.37*s),'sole')

# ---- grandma
G=egg(.43,.15,.60,1.60,2.7,2.5); skin(G,.95,1.60,'skinx'); skin(G,.15,.985,'suit',.014); strip(G,.955,1.005,'hivis',.032); strip(G,.475,.555,'strap',.030); box((0,.515,.470),(.13,.105,.04),'hivis',.02); box((0,.515,.492),(.07,.05,.02),'steel',.008)
tube([(0,y,G(y)+.018) for y in [.575+.05*k for k in range(8)]],.008,'suitdark',res=8); [cyl((0,.90,G(.9)+.015),(0,.90,G(.9)+.035),.022,.022,'hivis',.005,14)]
a=-30; q=on(G,a,.76,.018); box(q,(.17,.13,.02),'suitdark',.012,(-3,a,0)); box(q+Vector((math.sin(math.radians(a))*.008,.035,math.cos(math.radians(a))*.008)),(.17,.04,.022),'hivis',.01,(-3,a,0)); a=27; box(on(G,a,.80,.022),(.16,.085,.014),'signwhite',.008,(-3,a,0)); [box(on(G,a+5-4*k,.80,.030),(.018,.030,.006),'line',.003,(-3,a,0)) for k in range(3)]
[ell((s*.215,1.10,.262),(.115,.075,.04),'blush',(0,s*38,0)) for s in (-1,1)]; ell((0,1.17,.385),(.115,.105,.11),'blush'); tube([on(G,a,y,.006) for a,y in ((-19,1.085),(-10,1.052),(0,1.042),(10,1.052),(19,1.085))],.013,'line',res=10)
for s in (-1,1): eye(s*.125,1.285,.235,.215,'skinx',34,(-s*.03,-.02)); ring((s*.128,1.285,.352),.122,.016,'hivis','z',1,40); cyl((s*.128,1.285,.346),(s*.128,1.285,.350),.118,.118,'glass',0,32); tube([(s*.245,1.285,.345),(s*.35,1.28,.22),(s*.345,1.27,.06)],.013,'hivis'); ell((s*.355,1.20,.03),(.06,.12,.09),'skinx'); ell((s*.375,1.13,.035),(.045,.045,.045),'gold',F0,12,8)
tube([(-.012,1.30,.358),(0,1.305,.362),(.012,1.30,.358)],.014,'hivis')
H_=[]
for k in range(11): t=math.radians(64+232*k/10); H_+=[ell((math.sin(t)*G(1.33)*1.0,1.33,math.cos(t)*G(1.33)),(.19,.26,.19),'hairgrey'),ell((math.sin(t)*G(1.16)*1.0,1.16,math.cos(t)*G(1.16)),(.13,.20,.13),'hairgrey')]
for k in range(12): t=math.radians(30*k); H_.append(ell((math.sin(t)*.20,1.50,math.cos(t)*.20-.01),(.22,.17,.20),'hairgrey'))
H_+=[ell((0,1.55,-.02),(.44,.20,.42),'hairgrey'),ell((0,1.72,-.06),(.28,.25,.27),'hairgrey')]; blob(H_,'hairgrey',.014,4); ring((0,1.635,-.05),.105,.028,'hivis',res=30); tube([(-.19,1.66,-.07),(.20,1.80,-.03)],.011,'strap'); ell((-.20,1.655,-.07),(.05,.05,.05),'hivis',F0,12,8); ell((.21,1.805,-.03),(.05,.05,.05),'hivis',F0,12,8)
# the dust tank on her back
box((0,.74,-.45),(.42,.50,.18),'strap',.07); cyl((-.10,.52,-.56),(-.10,.94,-.56),.095,.095,'suit',.03,30); cyl((.12,.52,-.56),(.12,.88,-.56),.085,.085,'glass',.02,30); cyl((.12,.53,-.56),(.12,.74,-.56),.074,.074,'sandheap',.01,26); [cyl((x,y,-.56),(x,y+.04,-.56),.10,.10,'hivis',.01,30) for x,y in ((-.10,.68),(.12,.50),(.12,.87))]; tube([(-.10,.95,-.56),(-.10,1.02,-.55),(-.34,.96,-.40),(-.47,.80,-.12)],.026,'strap')
[tube([on(G,s*152,1.0-.02,.03),on(G,s*110,.985,.045),on(G,s*52,.93,.04),on(G,s*40,.75,.035),on(G,s*52,.56,.03)],.024,'strap') for s in (-1,1)]; done('Grandma',.27,45)
bootpair(.30,1.05); done('GrandmaFoot',.27,45)
# both arms and the vacuum: pushed to and fro; the origin is between the shoulders
for s in (-1,1): tube([(s*.37,-.02,.02),(s*.50,-.16,.14),(s*.34,-.24,.36),(s*.10,-.16+.05*s,.47)],[.095,.092,.078,.062],'suit',res=20); ring((s*.145,-.175+.045*s,.452),.066,.018,'hivis','x',1,20); mitt((s*.045,-.155+.055*s,.49),'glove',.85,s)
tube([(0,.02,.40),(0,-.12,.49),(0,-.46,.64),(0,-.78,.84)],.026,'steel'); tube([(0,.0,.41),(0,.07,.36),(0,.05,.28)],.032,'strap'); blob([ell((0,-.44,.62),(.24,.42,.22),'suit',(-25,0,0)),ell((0,-.60,.70),(.22,.24,.20),'suit',(-25,0,0))],'suit',.013,4); cyl((0,-.30,.66),(0,-.46,.735),.088,.088,'glass',.02,28); cyl((0,-.37,.69),(0,-.46,.733),.076,.076,'sandheap',.01,24); [cyl((0,y,z),(0,y-.026,z+.012),.095,.095,'hivis',.006,28) for y,z in ((-.285,.652),(-.455,.732))]
blob([box((0,-.835,.90),(.62,.11,.27),'hivis',.05),ell((0,-.785,.86),(.34,.19,.27),'hivis')],'hivis',.014,3); box((0,-.880,.90),(.66,.035,.31),'strap',.015); [lathe([(.04,0),(.04,.02),(0,.025)],'lampwhite',(s*.17,-.825,1.03),(90,0,0),18) for s in (-1,1)]; [cyl((s*.30,-.855,.82),(s*.35,-.855,.82),.06,.06,'sole',.012,22) for s in (-1,1)]; done('GrandmaVac',.27,45)

# ---- camel: legs at (+-.2,.95,.40/-.48), head at (0,1.30,.52)
blob([ell((0,1.27,-.04),(.78,.74,1.40),'camel'),ell((0,1.30,.42),(.62,.70,.60),'camel'),ell((0,1.26,-.48),(.70,.68,.66),'camel'),ell((0,1.68,-.08),(.52,.62,.62),'camel'),ell((0,1.36,.66),(.40,.52,.38),'camel')],'camel',.022,7); blob([ell((0,1.06,-.02),(.54,.36,1.12),'camellight')],'camellight',.02,3)
tube([(0,1.36,-.76),(0,1.20,-.90),(.03,1.02,-.90)],[.040,.032,.026],'camel'); blob([ell((.035,.95,-.90),(.12,.20,.12),'cameldark'),ell((.035,.87,-.90),(.07,.12,.07),'cameldark')],'cameldark',.012,2)
def cloth(rx,ry,a,z0,z1,m,th=.022,cy=1.27): return grid(lambda u,v:(math.sin(math.radians(-a+2*a*u))*rx,cy+math.cos(math.radians(-a+2*a*u))*ry,z0+(z1-z0)*v),32,4,m,th)
cloth(.418,.425,125,.20,.50,'suit'); cloth(.428,.435,125,.235,.275,'hivis'); cloth(.428,.435,125,.425,.465,'hivis'); cloth(.368,.345,120,-.56,-.34,'suit'); cloth(.377,.354,120,-.47,-.43,'hivis')
for s in (-1,1):
    # a real hopper on each side instead of a basket
    grid(lambda u,v:(s*(.40+.02*(1-v)),.90+.50*v,-.36+.58*u),2,2,'hivis',.03); grid(lambda u,v:(s*(.62+.14*v),.90+.50*v,-.36+.58*u),2,2,'hivis',.03); [grid(lambda u,v,z=z:(s*(.41+(.21+.14*v)*u),.90+.50*v,z),2,2,'hivis',.03) for z in (-.36,.22)]; box((s*.52,.90,-.07),(.24,.04,.60),'strap',.015); tube([(s*.40,1.40,-.37),(s*.77,1.40,-.37),(s*.77,1.40,.23),(s*.40,1.40,.23)],.024,'strap',closed=True,smooth=False)
    box((s*.715,1.16,-.07),(.02,.20,.42),'suit',.01,(0,0,-s*15.6)); T('EXPRESS',(s*.738,1.165,-.07),.095,'line',.004,(0,s*90,0)); [box((s*.655,.97,-.07+q*.27),(.05,.10,.05),'strap',.01) for q in (-1,1)]
    [tube([(0,1.73+(.14 if z<0 else 0),z),(s*.27,1.64,z),(s*.42,1.44,z)],.024,'strap') for z in (-.28,.14)]
cyl((0,1.96,-.08),(0,2.005,-.08),.10,.095,'strap',.012,28); lathe([(.078,0),(.078,.07),(.055,.115),(0,.13)],'hotlamp',(0,2.0,-.08),res=28); done('Camel',.27,45)
[blob([ell((s*.575,1.35,-.07),(.34,.16,.54),'sandheap'),ell((s*.57,1.40,-.05),(.24,.18,.34),'sandheap')],'sandheap',.018,5) for s in (-1,1)]; done('CamelSand',.27,45)
blob([tube([(0,-.02,.02),(0,-.04,.24),(0,.12,.42),(0,.36,.48),(0,.58,.48)],[.27,.215,.175,.155,.16],'camel',res=22),ell((0,.72,.52),(.46,.44,.48),'camel'),ell((0,.62,.76),(.34,.28,.36),'camel')],'camel',.018,6); blob([ell((0,.585,.86),(.37,.27,.28),'camellight'),ell((0,.60,.76),(.34,.25,.26),'camellight')],'camellight',.014,4)
tube([(-.13,.555,.965),(-.06,.522,.992),(0,.514,.998),(.06,.522,.992),(.13,.555,.965)],.011,'line',res=10); [box((s*.028,.500,.985),(.046,.05,.02),'tooth',.008) for s in (-1,1)]; [ell((s*.065,.655,.985),(.045,.032,.03),'line',(0,0,s*25),10,8) for s in (-1,1)]
for s in (-1,1):
    eye(s*.130,.845,.640,.235,'camel',40,(-s*.03,-.03)); tube([(s*.17,.82,.44),(s*.29,.88,.42),(s*.38,.80,.41)],[.055,.065,.018],'camel',res=14); tube([(s*.20,.825,.475),(s*.29,.868,.465),(s*.35,.81,.445)],[.022,.036,.010],'blush',res=10)
    cyl((s*.215,.80,.50),(s*.265,.80,.50),.085,.085,'strap',.02,26); cyl((s*.262,.80,.50),(s*.275,.80,.50),.055,.055,'hivis',.005,22)
tube([(.25,.76,.54),(.27,.62,.76),(.20,.56,.96)],.011,'strap'); ell((.19,.555,.975),(.055,.05,.05),'strap',F0,12,8)
lathe([(.205,0),(.215,.02),(.205,.10),(.165,.155),(0,.175)],'suit',(0,.915,.52),(6,0,0)); lathe([(.214,.012),(.222,.02),(.220,.055),(.210,.055)],'hivis',(0,.915,.52),(6,0,0)); grid(lambda u,v:(math.sin(-1.0+2.0*u)*(.20+.15*v),.935-.045*v-.03*v*v,.52+math.cos(-1.0+2.0*u)*(.20+.15*v)),18,4,'hivis',.016); box((0,1.005,.715),(.13,.07,.02),'strap',.012,(-14,0,0)); T('SE',(0,1.005,.727),.050,'signwhite',.003,(-14,0,0))
ring((0,.15,.435),.185,.030,'hivis',res=32); lathe([(.070,0),(.062,.02),(.050,.075),(.028,.105),(0,.11)],'gold',(0,.0,.615)); ell((0,.0,.615),(.04,.04,.04),'line',F0,8,6); done('CamelHead',.27,45)
blob([tube([(0,.06,0),(0,-.16,.02),(0,-.40,.03)],[.165,.135,.105],'camel',res=20),tube([(0,-.38,.03),(0,-.62,0),(0,-.76,0)],[.105,.085,.088],'camel',res=20)],'camel',.015,4); ring((0,-.745,0),.095,.024,'hivis',res=26); blob([ell((0,-.84,.045),(.25,.20,.32),'boot'),ell((0,-.80,-.01),(.21,.20,.21),'boot')],'boot',.013,3); ell((0,-.928,.04),(.27,.05,.36),'sole'); done('CamelLeg',.27,45)

# ---- boomer
H=egg(.36,.18,.80,1.56,3.0,2.6)
def ribbed(a,y): return H(y)*(1+.050*abs(math.cos(a*5)))
grid(lambda u,v:(lambda y,a:(math.sin(a)*ribbed(a,y),y,math.cos(a)*ribbed(a,y)))(.18+1.38*(.5-.5*math.cos(math.pi*v)),u*math.tau),120,34,'cactus')
for k in range(10):
    a=(k+.5)*math.tau/10; a=k*math.tau/10
    for y in (1.10,1.28):
        if k in (0,1,9): continue
        p=Vector((math.sin(a),0,math.cos(a)))*ribbed(a,y)+Vector((0,y,0)); d=Vector((math.sin(a),0,math.cos(a))); [tube([p,p+d*.085+Vector((math.cos(a)*o*.035,e*.035,-math.sin(a)*o*.035))],[.010,.002],'cream',res=6) for o,e in ((1,1),(-1,1),(0,-1))]
# hi-vis vest, open at the front, and a belt with the tools of the trade
Vf=lambda y:max(H(y)*1.05,.20)+.020
def vest(a0,a1,y0,y1,off,m,th=.022): return grid(lambda u,v:(lambda y,a:(math.sin(a)*(Vf(y)+off),y,math.cos(a)*(Vf(y)+off)))(y0+(y1-y0)*v,math.radians(a0+(a1-a0)*u)),48,8,m,th)
vest(16,344,.46,.965,0,'hivis'); vest(16,344,.72,.775,.008,'reflect',.016); [vest(s*30,s*46,.46,.965,.008,'reflect',.016) for s in (-1,1)]; [vest(s*16,s*19,.46,.965,.006,'strap',.020) for s in (-1,1)]
strip(lambda y:H(y)*1.05,.375,.455,'strap',.045); box((0,.415,.415),(.13,.11,.05),'steel',.02)
for a in (-52,-34,34,52): p=Vector((math.sin(math.radians(a))*.435,.425,math.cos(math.radians(a))*.435)); cyl(p-Vector((0,.12,0)),p+Vector((0,.13,0)),.046,.046,'red',.010,20); cyl(p+Vector((0,.13,0)),p+Vector((0,.145,0)),.036,.036,'tapex',.003,18); tube([p+Vector((0,.14,0)),p+Vector((.012,.19,.01)),p+Vector((-.008,.23,0))],.007,'eyewhite',res=6)
eye(-.130,1.175,.255,.235,'cactus',12,(.03,-.02),.44); eye(.130,1.175,.255,.235,'cactus',26,(-.03,-.02),.44); [tube([(s*.27,1.345,.235),(s*.15,1.320,.335),(s*.04,1.270,.360)],[.018,.030,.022],'line') for s in (-1,1)]; [ell((s*.245,1.035,.285),(.10,.065,.04),'cactuslight',(0,s*40,0)) for s in (-1,1)]
grid(lambda u,v:((u-.5)*.30,1.030+.030*(2*u-1)**2-.085*v*(1-(2*u-1)**2)**.6,.386-.40*(u-.5)**2*.9),24,6,'line',.018); [box((-.088+.044*k,1.012+.030*((k-2)/2.6)**2,.397-.9*((k-2)*.044)**2),(.041,.036,.014),'tooth',.007,(0,(k-2)*9,0)) for k in range(5)]
# the helmet with a lamp
lathe([(.395,0),(.405,.018),(.368,.045),(.355,.14),(.285,.255),(.14,.315),(0,.325)],'suit',(0,1.355,-.01),(-5,0,0)); grid(lambda u,v:(math.sin(-1.0+2*u)*(.35+.15*v),1.385-.03*v,-.01+math.cos(-1.0+2*u)*(.35+.15*v)),20,4,'suit',.020); [tube([(x*.95,1.41,.345-.25*abs(x)),(x,1.60,.235-.25*abs(x)),(x*.85,1.695,.0),(x,1.60,-.24),(x*.95,1.42,-.36)],.024,'hivis',res=10) for x in (-.11,.11)]; box((0,1.525,.315),(.15,.12,.06),'strap',.02,(-16,0,0)); cyl((0,1.525,.335),(0,1.535,.385),.058,.066,'steel',.008,24); cyl((0,1.535,.380),(0,1.536,.388),.056,.056,'lampwhite',.002,22)
[ell((.31+.045*math.cos(k*1.2566),1.47+.048*math.sin(k*1.2566),.185),(.065,.065,.035),'curler',(0,58,0),12,8) for k in range(5)]; ell((.322,1.47,.192),(.050,.050,.05),'yellow',F0,12,8)
# the left arm holds the button
tube([(-.30,.74,0),(-.43,.695,.02),(-.525,.725,.045),(-.566,.80,.065),(-.573,.885,.075)],[.115,.113,.108,.102,.097],'cactus',res=22); ring((-.572,.875,.075),.098,.022,'hivis',res=26); mitt((-.575,.945,.08),'boot',1.05,-1); cyl((-.575,1.00,.08),(-.575,1.13,.08),.045,.045,'strap',.01,20); cyl((-.575,1.13,.08),(-.575,1.165,.08),.030,.030,'steel',.004,16); ell((-.575,1.185,.08),(.085,.055,.085),'red',F0,18,12); done('BoomCactus',.27,40)
def sticks():
    for k in range(3): a=k*2.094; x,z=.056*math.cos(a),.056*math.sin(a); cyl((x,-.15,z),(x,.15,z),.052,.052,'red',.008,18); cyl((x,.15,z),(x,.165,z),.044,.044,'tapex',.002,16); cyl((x,-.165,z),(x,-.15,z),.044,.044,'tapex',.002,16)
sticks(); [ring((0,y,0),.108,.013,'black',res=24) for y in (-.06,.06)]; box((0,0,.115),(.12,.075,.03),'apron',.006); T('BOOM',(0,0,.134),.042,'red',.002,F0); tube([(0,.15,0),(.04,.22,.02),(-.02,.28,.0)],.009,'white',res=6); ell((-.02,.29,0),(.07,.07,.07),'neongold',F0,10,8); done('Dynamite')
tube([(0,0,0),(.13,-.055,.03),(.225,-.03,.075),(.268,.045,.115),(.275,.125,.135)],[.115,.113,.108,.102,.097],'cactus',res=22); ring((.275,.115,.135),.098,.022,'hivis',res=26); mitt((.28,.185,.15),'boot',1.05,1); cyl((.28,.16,.15),(.28,.47,.15),.050,.050,'red',.010,22); cyl((.28,.47,.15),(.28,.485,.15),.042,.042,'tapex',.003,18); tube([(.28,.48,.15),(.30,.55,.15),(.27,.60,.15)],.009,'eyewhite',res=6); ell((.27,.61,.15),(.065,.065,.065),'neongold',F0,12,8); done('BoomerArm',.27,42)
bootpair(.28,1.08); done('BoomerFoot',.27,45)

# ---- the break: a sun lounger under a parasol, and what comes out of a sleeper
[cyl((x,.0,z),(x*.9,.28,z),.022,.022,'wood',.004,12) for x in (-.36,.36) for z in (-.38,.72)]; [box((x,.29,.17),(.045,.05,1.26),'wood',.01) for x in (-.36,.36)]; [box((x,.52,-.66),(.045,.05,.76),'wood',.01,(40,0,0)) for x in (-.36,.36)]
for k in range(8): box((0,.325,-.36+.145*k),(.68,.05,.146),('teal','apron')[k%2],.015); 
for k in range(5): box((0,.375+.095*k,-.45-.113*k),(.68,.05,.148),('apron','teal')[k%2],.015,(40,0,0))
ell((0,.80,-.86),(.46,.12,.20),'curler',(40,0,0)); done('Lounger',.27,40)
cyl((0,0,0),(0,2.55,0),.030,.026,'wood',.004,16); ell((0,.03,0),(.62,.16,.62),'sandheap')
bm=bmesh.new(); n=16
for k in range(n):
    m='red' if k%2 else 'apron'; grid(lambda u,v,k=k:(math.sin((k+u)*math.tau/n)*1.28*v,2.60-.50*v*v-.05*v*math.sin(u*math.pi),math.cos((k+u)*math.tau/n)*1.28*v),4,8,m,.014); a=(k+.5)*math.tau/n; ell((math.sin(a)*1.265,2.075,math.cos(a)*1.265),(.40,.15,.035),m,(0,math.degrees(a),0),12,8)
bm.free(); ell((0,2.63,0),(.10,.13,.10),'gold'); done('Parasol',.27,40)
cyl((0,0,0),(0,.30,0),.02,.02,'wood',.003,10); cyl((0,.30,0),(0,.325,0),.17,.17,'wood',.006,24); lathe([(.045,.325),(.065,.45),(.06,.45),(.042,.335),(0,.335)],'glass'); lathe([(0,.335),(.043,.335),(.056,.42),(0,.42)],'orange'); tube([(.02,.34,0),(.045,.50,0),(.09,.53,0)],.007,'red',res=8); ell((-.05,.455,0),(.075,.075,.02),'yellow',(0,0,20),14,10); done('Drink',.27,40)
T('Z',(0,0,.03),.5,'eyewhite',.02,F0); T('Z',(0,0,-.03),.5,'eyewhite',.02,(0,180,0)); done('SleepZ',.27,30)
# a freed cactus gets a face and feet (added to Base/Cactus)
eyes(.12,1.75,.20,.17); tube([(-.10,1.52,.235),(0,1.46,.255),(.10,1.52,.235)],.018,'black'); done('CactusFace'); ell((0,.09,.06),(.24,.18,.40),'red'); ell((0,.03,.06),(.25,.07,.42),'white'); cyl((0,.10,0),(0,.32,0),.07,.07,'leaf'); done('CactusShoe')

GLOSS=dict(curler=.5,glass=.95,gold=.78,chrome=.85,steel=.65,red=.7,blue=.65,yellow=.6,duck=.6,black=.6,eyewhite=.85,carglass=.9,panel=.55,panel2=.6,marble=.6,helmet=.6,wheelred=.6,wheelblack=.65,wheelgreen=.6,banana=.5,bottle=.8,lapis=.6)
with open(OUT+'/fun.txt','w') as f:
    for n in mats: f.write('%s %g %g %g %g %g - %g\n'%(n,*COL[n],GLOSS.get(n,.28),1 if n in ('chrome','gold') else .7 if n=='steel' else 0,EMIT.get(n,0)))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=OUT+'/fun.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,mesh_smooth_type='FACE',use_tspace=False,add_leaf_bones=False)
if '--shots' in sys.argv:
    O=bpy.data.objects
    def put(n,p,s=1,yaw=0):
        o=O[n]; o.location=B(p); o.scale=(s,s,s); o.rotation_euler=(0,0,math.radians(-yaw)); return o
    for o in list(O): o.location=(0,0,-500)
    for i in range(24): put('Find%d'%i,(-(i%8)*.75,1.6-(i//8)*.75,0),1,-25)
    def fig(x,yaw,k,*ps):
        for n,p in ps:
            o=O[n]; o=o if (o.location.z<-400) else o.copy()
            if o.name not in bpy.context.collection.objects: bpy.context.collection.objects.link(o)
            a=math.radians(yaw); v=Vector(p)*k; q=Vector((v.x*math.cos(a)+v.z*math.sin(a),v.y,-v.x*math.sin(a)+v.z*math.cos(a)))
            o.location=B(q+Vector((x,0,0))); o.scale=(k,k,k); o.rotation_euler=(0,0,math.radians(-yaw))
    X=-30
    def crew(x,yaw):
        fig(x,yaw,1.25,('Grandma',F0),('GrandmaVac',(0,.90,0)),('GrandmaFoot',(-.13,.30,.03)),('GrandmaFoot',(.13,.30,.03)))
        fig(x-4.4,yaw,1.15,('Camel',F0),('CamelSand',F0),('CamelHead',(0,1.30,.52)),*[('CamelLeg',(a,.95,b)) for a in (-.2,.2) for b in (.40,-.48)])
        fig(x-6.7,yaw,1.3,('BoomCactus',F0),('BoomerArm',(.29,.70,0)),('BoomerFoot',(-.14,.28,.03)),('BoomerFoot',(.14,.28,.03)))
    crew(X,-28); crew(X-20,150); fig(X-9.2,-30,1,('Lounger',F0),('Parasol',(-.75,0,-.3)),('Drink',(.7,0,.1)),('SleepZ',(0,1.4,0)),('Dynamite',(1.3,.3,0)))
    put('Museum',(-80,0,0),1,180); put('RouletteTable',(-110,0,0),1,180); w=put('RouletteWheel',(-110+.95,.885,0),1,180); put('Casino',(-140,0,0),1,180)
    sc=bpy.context.scene; w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.55,.6,.7,1); w.node_tree.nodes['Background'].inputs[1].default_value=.8
    l=bpy.data.lights.new('s','SUN'); l.energy=3; lo=bpy.data.objects.new('s',l); lo.rotation_euler=(math.radians(50),0,math.radians(150)); bpy.context.collection.objects.link(lo)
    for m in bpy.data.materials:
        if m.name=='glass': b=m.node_tree.nodes['Principled BSDF']; b.inputs['Alpha'].default_value=.25; m.surface_render_method='BLENDED'
        if EMIT.get(m.name,0)>0: b=m.node_tree.nodes['Principled BSDF']; b.inputs['Emission Color'].default_value=(*COL[m.name],1); b.inputs['Emission Strength'].default_value=1
    cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); bpy.context.collection.objects.link(co); sc.camera=co; sc.render.engine='BLENDER_EEVEE'; sc.view_settings.view_transform='Standard'
    def shot(n,p,t,lens,w,h):
        co.location=B(p); co.rotation_euler=(B(t)-B(p)).to_track_quat('-Z','Y').to_euler(); cam.lens=lens; sc.render.resolution_x=w; sc.render.resolution_y=h; sc.render.filepath=OUT+'/'+n; bpy.ops.render.render(write_still=True)
    shot('f_finds.png',(-2.6,1.8,9),(-2.6,1.1,0),46,1700,700); shot('f_crew.png',(X-4.6,2.0,9.5),(X-4.6,1.25,0),30,1900,640); shot('f_back.png',(X-23.4,2.4,9),(X-23.4,1.2,0),34,1700,640); shot('f_c1.png',(X-1.0,1.5,4.2),(X-1.0,1.15,0),38,1300,900); shot('f_c2.png',(X-5.6,1.9,5.2),(X-5.6,1.3,0),36,1500,900)
    if '--all' in sys.argv: shot('f_museum.png',(-83,3.4,13),(-85,2.2,0),28,1500,700); shot('f_table.png',(-110,2.6,2.0),(-110,.8,0),30,1300,800); shot('f_casino.png',(-140,1.8,2.7),(-140,1.3,-3),16,1500,800)

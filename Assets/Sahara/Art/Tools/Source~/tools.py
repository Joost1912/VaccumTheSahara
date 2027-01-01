# The 15 tools, the sand wave and the notes of the tuba. Unity-style coordinates, working end towards +z, the grip at the origin.
# blender -b --factory-startup -P tools.py -- <output folder> [--shots]
import os
HERE = os.path.dirname(os.path.abspath(__file__)); _me = __file__
BASE = HERE+'/../../Base/Source~/base.py'
_s = open(BASE,encoding='utf8').read(); _s = _s[:_s.index('# ---- garages')]
__file__ = os.path.abspath(BASE); exec(_s); __file__ = _me
F0=(0,0,0); sin,cos,pi,tau=math.sin,math.cos,math.pi,math.tau
COL.update(rubber=(.07,.07,.08),steel=(.60,.62,.66),gun=(.24,.26,.30),chrome=(.82,.84,.88),gold=(1,.72,.22),brass=(.88,.62,.24),copper=(.85,.45,.28),
  aqua=(.10,.66,.74),aquadark=(.05,.42,.52),coral=(1,.42,.34),lacquer=(.72,.05,.09),lacquerdark=(.42,.02,.06),walnut=(.34,.18,.09),leather=(.44,.24,.12),bristle=(.96,.88,.70),
  rocket=(.96,.30,.28),ivory=(.96,.92,.82),skyblue=(.45,.76,.92),plum=(.42,.08,.24),plumdark=(.26,.04,.15),headlamp=(1,.92,.66),patch1=(.92,.42,.50),patch2=(.40,.66,.72),patch3=(.97,.80,.40),
  lime=(.55,.84,.10),limedark=(.32,.56,.05),exhaust=(.42,.36,.34),hide=(.52,.53,.62),hidelight=(.70,.69,.76),earpink=(.93,.60,.62),velvet=(.56,.06,.34),velvetdark=(.36,.03,.22),peanut=(.84,.60,.32),
  army=(.30,.36,.20),armydark=(.18,.22,.12),chick=(1,.80,.12),beak=(1,.50,.08),comb=(.90,.10,.10),straw=(.90,.72,.34),egg=(.98,.93,.84),
  soda=(.10,.34,.86),sodalight=(.35,.66,1),storm=(.62,.68,.78),stormlight=(.84,.88,.94),grass=(.35,.66,.22),octo=(.93,.34,.26),octolight=(1,.66,.52),navy=(.08,.12,.30),
  gingham=(.86,.16,.16),paper=(.97,.94,.84),hole=(.005,.005,.01),shark=(.28,.42,.56),sharkdark=(.18,.29,.42),belly=(.90,.92,.92),gum=(.80,.24,.28),plaster=(.96,.78,.62),
  toyred=(.93,.14,.14),toyyellow=(1,.80,.10),toyblue=(.16,.42,.92),fur=(.95,.58,.22),furdark=(.76,.36,.10),furlight=(1,.92,.80),pad=(.98,.56,.62),claw=(.95,.93,.86),collar=(.16,.52,.90),
  ceramic=(.90,.92,.95),graphite=(.13,.14,.18),mars=(.86,.34,.16),stain1=(.95,.20,.24),stain2=(.16,.44,.95),stain3=(.14,.78,.42),feather=(.98,.97,.94),pearl=(.93,.90,.95),
  sandwave=(.93,.66,.34),foam=(1,.92,.76),glowred=(1,.10,.08),glowcyan=(.20,.85,1),glowviolet=(.62,.28,1),glowhot=(1,.48,.10),halo=(1,.86,.42),glow=(1,.90,.60),glass=(.80,.94,1),glassblue=(.55,.80,1))
EMIT.update(glowred=2.6,glowcyan=2.0,glowviolet=2.0,glowhot=2.4,halo=2.0,glow=1.4,headlamp=1.0,stain1=.6,stain2=.6,stain3=.6)
V=Vector
def grip(m='rubber',r=.036,z0=-.17,z1=.17,drop=.17,mount='gun',ribs=True):
    "the bar in the fist, with two feet down to the machine"
    tube([(0,-drop,z0-.05),(0,-.05,z0-.03),(0,0,z0+.05),(0,0,z1-.05),(0,-.05,z1+.03),(0,-drop,z1+.05)],[r*.95,r*.9,r,r,r*.9,r*.95],mount,res=16)
    tube([(0,0,z0+.055),(0,0,z1-.055)],r*1.18,m,smooth=False,res=20)
    if ribs: [ring((0,0,z0+.075+k*(z1-z0-.15)/7),r*1.2,r*.17,m,'z',1,20) for k in range(8)]
def screws(c,R,n,r,m='chrome',axis='z',a0=0):
    for k in range(n):
        a=a0+k*tau/n; o={'z':(cos(a)*R,sin(a)*R,0),'y':(cos(a)*R,0,sin(a)*R),'x':(0,cos(a)*R,sin(a)*R)}[axis]; ell(V(c)+V(o),(r*2,r*2,r*2),m,F0,10,6)
def eye(x,y,z,s,look=(0,0),lid=None,low=25,tilt=0,pupil=.5):
    ell((x,y,z),(s,s,s),'eyewhite',F0,28,18); ell((x+look[0]*s,y+look[1]*s,z+s*.37),(s*pupil,s*pupil,s*.30),'black',F0,18,12); ell((x+look[0]*s+s*.11,y+look[1]*s+s*.13,z+s*.49),(s*.15,s*.15,s*.08),'eyewhite',F0,10,8)
    if lid:
        R=s*.54; bm=bmesh.new(); n,m_=20,10; A=[]
        for off in (0,.012):
            A.append([[bm.verts.new((x+cos(i/n*pi)*(R+off),y+sin(i/n*pi)*(R+off)*sin(math.radians(low+(195-low)*j/m_))+cos(i/n*pi)*tilt*s*(1-j/m_),z+sin(i/n*pi)*(R+off)*cos(math.radians(low+(195-low)*j/m_)))) for i in range(n+1)] for j in range(m_+1)])
        for q in (0,1):
            for j in range(m_):
                for i in range(n): bm.faces.new((A[q][j][i],A[q][j][i+1],A[q][j+1][i+1],A[q][j+1][i]))
        for i in range(n): bm.faces.new((A[0][0][i],A[0][0][i+1],A[1][0][i+1],A[1][0][i]))
        place(bm,F0); finish(bm,lid)
def bell(c,pts,m,pitch=90): return lathe(pts,m,c,(pitch,0,0))
def coil(a,b,r,n,t,m):
    a,b=V(a),V(b); d=b-a; q=V((0,1,0)).rotation_difference(d.normalized()); tube([a+d*(k/(n*12))+q@V((cos(k*tau/12)*r,0,sin(k*tau/12)*r)) for k in range(n*12+1)],t,m,smooth=False,res=8)
def star(c,r,d,m,e=F0,n=5,inner=.45):
    bm=bmesh.new(); P=[(sin(k*pi/n)*(r if k%2==0 else r*inner),cos(k*pi/n)*(r if k%2==0 else r*inner)) for k in range(2*n)]; A=[[bm.verts.new((x,y,z)) for x,y in P] for z in (-d/2,d/2)]
    bm.faces.new(A[0]); bm.faces.new(A[1]); [bm.faces.new((A[0][i],A[0][(i+1)%(2*n)],A[1][(i+1)%(2*n)],A[1][i])) for i in range(2*n)]; place(bm,c,e); return finish(bm,m,r*.06,2)
def along(pts,n):
    "n evenly spaced points with directions on a smooth line"
    P=[V(p) for p in pts]; out=[]
    for i in range(n):
        t=i/(n-1)*(len(P)-1); k=min(int(t),len(P)-2); t-=k; a,b,c,d=P[max(0,k-1)],P[k],P[k+1],P[min(len(P)-1,k+2)]
        out.append((.5*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t**3),((c-a)*(1-t)+(d-b)*t).normalized()))
    return out

# ================================================================== 1 beach bucket: a little castle with a crab on it
Z=.20
lathe([(0,-.32),(.140,-.32),(.152,-.31),(.200,-.05),(.216,-.045),(.222,-.03),(.222,0),(.196,0),(.142,-.295),(0,-.295)],'aqua',(0,0,Z),res=72)
ring((0,-.012,Z),.212,.014,'aquadark','y',1,64); ring((0,-.305,Z),.150,.012,'aquadark','y',1,56); [ring((0,-.07-.022*k,Z),.200-.0042*k,.005,'aquadark','y',1,56) for k in range(2)]
for k in range(12):
    a=k*tau/12; box((sin(a)*.208,.018,Z+cos(a)*.208),(.058,.05,.026),'aqua',.008,(0,math.degrees(a),0))
R=lambda y:.196-(-.05-y)*.185
def on(a,y,o=0): return V((sin(a)*(R(y)+o),y,Z+cos(a)*(R(y)+o)))
for q,(a0,y0) in enumerate(((0,-.185),(pi,-.185))):
    c=on(a0,y0,.006); ell(c,(.115,.082,.05),'coral',(0,math.degrees(a0),0)); side=V((cos(a0),0,-sin(a0))); out=V((sin(a0),0,cos(a0)))
    for s in (-1,1):
        ell(c+side*s*.022+V((0,.046,0))+out*.02,(.024,.03,.024),'eyewhite',F0,14,10); ell(c+side*s*.022+V((0,.048,0))+out*.031,(.011,.014,.008),'black',F0,10,8)
        for k in range(3): b=c+side*s*.05+V((0,-.012-.014*k,0)); tube([b,b+side*s*.028+V((0,-.004,0)),b+side*s*.038+V((0,-.022,0))],.006,'coral',res=8)
        b=c+side*s*.055+V((0,.012,0)); tube([b,b+side*s*.03+V((0,.025,0))],.008,'coral',res=8); ell(b+side*s*.036+V((0,.044,0)),(.036,.042,.024),'coral',(0,math.degrees(a0),s*25),14,10)
    tube([c+side*-.018+out*.024+V((0,-.008,0)),c+out*.027+V((0,-.018,0)),c+side*.018+out*.024+V((0,-.008,0))],.0035,'black',res=6)
for a0,m in ((pi/2,'toyyellow'),(-pi/2,'toyyellow')): star(on(a0,-.19,.006),.05,.022,m,(-10,math.degrees(a0),0))
for a0,y0,m in ((pi/4,-.25,'ivory'),(-pi/4,-.13,'ivory'),(3*pi/4,-.14,'ivory'),(-3*pi/4,-.25,'ivory')): [ell(on(a0+(k-2)*.045,y0+.004*(4-(k-2)**2),.004),(.014,.05-.006*abs(k-2),.016),m,(0,math.degrees(a0),(k-2)*-14),10,8) for k in range(5)]
for s in (-1,1): cyl((s*.205,-.03,Z),(s*.250,-.03,Z),.024,.024,'toyyellow'); ell((s*.25,-.03,Z),(.02,.034,.034),'toyyellow')
tube([(-.238,-.03,Z),(-.232,.08,Z),(-.16,.20,Z),(0,.25,Z),(.16,.20,Z),(.232,.08,Z),(.238,-.03,Z)],.012,'toyyellow',res=14); cyl((-.085,.25,Z),(.085,.25,Z),.028,.028,'aquadark',.008); [ring((x,.25,Z),.029,.004,'aqua','x',1,20) for x in (-.06,-.03,0,.03,.06)]
done('Tool1',off=(0,-.25,-.20))

# ================================================================== 2 dustpan deluxe: red lacquer, gold, a walnut handle
def pan(y0,y1,z0,z1,w0,w1,m,t):
    bm=bmesh.new(); P=[(-w0/2,y0,z0),(w0/2,y0,z0),(w1/2,y1,z1),(-w1/2,y1,z1)]; A=[[bm.verts.new((x,y+d,z)) for x,y,z in P] for d in (0,-t)]
    bm.faces.new(A[0]); bm.faces.new(A[1]); [bm.faces.new((A[0][i],A[0][(i+1)%4],A[1][(i+1)%4],A[1][i])) for i in range(4)]; place(bm,F0); return finish(bm,m,.006,2)
pan(-.098,-.142,.30,.74,.54,.66,'lacquer',.022); box((0,-.035,.300),(.56,.15,.028),'lacquer',.012,(-8,0,0))
for s in (-1,1):
    bm=bmesh.new(); P=[(.29,.040),(.29,-.118),(.735,-.158),(.735,-.128),(.56,-.03),(.40,.035)]; A=[[bm.verts.new((s*(.272+.060*(z-.30)/.44+o),y,z)) for z,y in P] for o in (0,.022)]
    bm.faces.new(A[0]); bm.faces.new(A[1]); [bm.faces.new((A[0][i],A[0][(i+1)%6],A[1][(i+1)%6],A[1][i])) for i in range(6)]; place(bm,F0); finish(bm,'lacquer',.007,2)
    tube([(s*.284,.042,.29),(s*.297,.037,.40),(s*.318,-.028,.56),(s*.342,-.128,.735)],.011,'gold'); ell((s*.345,-.135,.745),(.036,.036,.036),'gold')
    [star((s*(.305+.03*k),-.06-.035*k,.40+.12*k),.022,.012,'gold',(0,s*82,0)) for k in range(2)]
tube([(-.285,.042,.290),(0,.052,.286),(.285,.042,.290)],.012,'gold'); box((0,-.148,.742),(.66,.014,.030),'gold',.005,(6,0,0)); [tube([(x*.82,-.096,.34),(x,-.138,.70)],.0045,'gold',smooth=False,res=8) for x in (-.24,-.12,0,.12,.24)]
ell((0,-.030,.278),(.25,.085,.022),'gold'); ell((0,-.030,.270),(.225,.066,.018),'lacquerdark'); T('DELUXE',(0,-.030,.262),.046,'gold',.004,(0,180,0))
lathe([(0,0),(.052,0),(.056,.012),(.045,.03),(.034,.05),(.040,.075),(.040,.082),(.028,.09)],'gold',(0,-.012,.285),(-98,0,0))
tube([(0,-.008,.21),(0,0,.14),(0,.004,.03),(0,0,-.08),(0,-.006,-.15)],[.027,.033,.037,.035,.030],'walnut',res=20); [ring((0,.003,z),.038,.006,'leather','z',1,24) for z in [-.06+.022*k for k in range(8)]]
lathe([(.030,0),(.040,.008),(.040,.02),(.028,.03),(.046,.055),(.052,.08),(.040,.105),(0,.115)],'gold',(0,-.006,-.145),(-90,0,0)); ell((0,-.006,-.262),(.036,.036,.03),'stain1'); ring((0,-.006,-.235),.05,.006,'gold','z',1,28)
# a hand brush rides along under the handle
box((0,-.115,.10),(.085,.035,.26),'walnut',.014); [tube([(x,-.13,z),(x*1.3,-.195,z+.01*sin(z*90))],.0085,'bristle',smooth=False,res=6) for x in (-.03,-.01,.01,.03) for z in [-.01+.022*k for k in range(11)]]; [tube([(-.045,-.10,z),(0,-.045,z),(.045,-.10,z)],.006,'gold',res=8) for z in (.02,.18)]
done('Tool2')

# ================================================================== 3 crumb sucker: a little chrome rocket from the fifties (round tank at z .28-.49, radius .105)
C=-.197
lathe([(0,-.36),(.030,-.35),(.060,-.31),(.100,-.20),(.118,-.08),(.116,.02),(.112,.06)],'rocket',(0,C,.22),(90,0,0),56); lathe([(.1175,-.09),(.1225,-.085),(.1225,-.055),(.1175,-.05)],'ivory',(0,C,.22),(90,0,0),56); lathe([(.108,-.18),(.1125,-.175),(.1165,-.145),(.112,-.14)],'ivory',(0,C,.22),(90,0,0),56)
lathe([(.103,0),(.1075,0),(.1075,.21),(.103,.21)],'glass',(0,C,.28),(90,0,0),48)
for z in (.278,.492): lathe([(.100,-.014),(.120,-.014),(.124,0),(.120,.014),(.100,.014)],'chrome',(0,C,z),(90,0,0),56)
[tube([(cos(a)*.113,C+sin(a)*.113,.28),(cos(a)*.113,C+sin(a)*.113,.49)],.0055,'chrome',smooth=False,res=8) for a in (pi/4,3*pi/4,5*pi/4,7*pi/4)]
lathe([(.110,0),(.104,.03),(.070,.085),(.050,.11),(.050,.13)],'rocket',(0,C,.50),(90,0,0),48); ring((0,C,.625),.052,.009,'chrome','z',1,32)
bm=bmesh.new(); rows=[]                                     # the flat crevice mouth grows out of the round nose
for z,w,h in ((.62,.05,.05),(.66,.075,.043),(.70,.115,.036),(.75,.135,.034)): rows.append([bm.verts.new((cos(a)*w*(1 if abs(cos(a))<.5 else 1),C-(z-.62)*.16+math.copysign(abs(sin(a))**.7,sin(a))*h,z)) for a in [k*tau/32 for k in range(32)]])
[bm.faces.new((a[k],a[(k+1)%32],b[(k+1)%32],b[k])) for a,b in zip(rows,rows[1:]) for k in range(32)]; bm.faces.new(rows[0]); place(bm,F0); finish(bm,'ivory')
tube([(cos(a)*.137,C-.021+math.copysign(abs(sin(a))**.7,sin(a))*.036,.752) for a in [k*tau/32 for k in range(32)]],.010,'rubber',closed=True,smooth=False,res=10); ell((0,C-.021,.748),(.25,.055,.02),'hole')
for a,s in ((pi/2,1),(pi/2+2.2,.9),(pi/2-2.2,.9)):           # tail fins
    d=V((cos(a),sin(a),0)); p=V((0,C,0)); bm=bmesh.new(); n_=V((-sin(a),cos(a),0))*.008; P=[p+d*.085+V((0,0,.08)),p+d*(.19*s)+V((0,0,-.10)),p+d*(.20*s)+V((0,0,-.19)),p+d*.05+V((0,0,-.10))]
    A=[[bm.verts.new(q+n_*o) for q in P] for o in (-1,1)]; bm.faces.new(A[0]); bm.faces.new(A[1]); [bm.faces.new((A[0][i],A[0][(i+1)%4],A[1][(i+1)%4],A[1][i])) for i in range(4)]; place(bm,F0); finish(bm,'skyblue',.006,2); ell(p+d*(.20*s)+V((0,0,-.19)),(.032,.032,.05),'chrome')
lathe([(.032,0),(.05,-.02),(.058,-.06),(.05,-.062),(.03,-.02)],'chrome',(0,C,-.13),(90,0,0)); ell((0,C,-.165),(.07,.07,.05),'glowhot')
grip('ivory',.030,-.13,.15,.115,'chrome'); [cyl((s*.108,C+.01,.14),(s*.126,C+.01,.14),.040,.036,'chrome',.004) for s in (-1,1)]; [star((s*.128,C+.01,.14),.030,.008,'toyyellow',(0,90,0)) for s in (-1,1)]
cyl((0,-.105,.215),(0,-.06,.215),.026,.022,'toyyellow',.008); lathe([(.045,0),(.05,.004),(.05,.012),(.0,.014)],'ivory',(0,-.088,-.005),F0,32); tube([(0,-.076,-.005),(.018,-.074,.018)],.004,'toyred',res=6)
done('Tool3')

# ================================================================== 4 grandma's vacuum: a plum coloured limousine on a stick
S=[(0,.0,.05),(0,-.185,.52),(0,-.37,.99)]
tube([(0,.035,-.24),(0,.03,-.14),(0,.010,-.02),(0,.0,.06)],[.040,.034,.031,.030],'walnut',res=18); ell((0,.035,-.245),(.085,.085,.06),'brass'); [ring((0,.022-.10*(z+.1)*.3,z),.035,.005,'leather','z',1,24) for z in [-.12+.02*k for k in range(7)]]
tube(S,.024,'chrome',smooth=False,res=18); [lathe([(.026,-.02),(.040,-.014),(.040,.014),(.026,.02)],'brass',V(S[0]).lerp(V(S[2]),k),(90+21.5,0,0),28) for k in (.03,.5,.93)]
HY=-.43
bm=bmesh.new(); rows=[]                                     # the body: a low car, widest at the front
for z,w,h,y in ((.80,.10,.05,.02),(.84,.19,.10,.035),(.92,.25,.145,.05),(1.02,.285,.150,.045),(1.12,.325,.120,.025),(1.22,.345,.095,.008),(1.285,.340,.075,0),(1.31,.325,.055,0)):
    rows.append([bm.verts.new((math.copysign(abs(cos(a))**.55,cos(a))*w,HY+y+math.copysign(abs(sin(a))**.75,sin(a))*h*(1 if sin(a)>0 else .55),z)) for a in [k*tau/44 for k in range(44)]])
[bm.faces.new((a[k],a[(k+1)%44],b[(k+1)%44],b[k])) for a,b in zip(rows,rows[1:]) for k in range(44)]; bm.faces.new(rows[0]); bm.faces.new(rows[-1]); place(bm,F0); finish(bm,'plum',sub=1)
tube([(-.345,HY-.030,1.12),(-.350,HY-.034,1.26),(-.30,HY-.036,1.335),(0,HY-.036,1.345),(.30,HY-.036,1.335),(.350,HY-.034,1.26),(.345,HY-.030,1.12)],.020,'chrome',res=12)
for s in (-1,1):
    lathe([(.0,0),(.052,.0),(.060,.012),(.060,.035),(.045,.085),(0,.10)],'chrome',(s*.235,HY+.045,1.325),(-90,0,0),32); ell((s*.235,HY+.045,1.326),(.098,.098,.045),'headlamp')
    cyl((s*.325,HY-.045,.93),(s*.375,HY-.045,.93),.070,.070,'rubber',.014); cyl((s*.372,HY-.045,.93),(s*.384,HY-.045,.93),.046,.036,'chrome',.004); ell((s*.385,HY-.045,.93),(.014,.028,.028),'toyred')
    bm=bmesh.new(); P=[(.80,.075),(.72,.155),(.76,.03),(1.0,.05)]; A=[[bm.verts.new((s*(.215+o),HY+y,z)) for z,y in P] for o in (0,.026)]; bm.faces.new(A[0]); bm.faces.new(A[1]); [bm.faces.new((A[0][i],A[0][(i+1)%4],A[1][(i+1)%4],A[1][i])) for i in range(4)]; place(bm,F0); finish(bm,'plumdark',.008,2); ell((s*.228,HY+.085,.755),(.036,.05,.03),'glowred')
    tube([(s*.22,HY+.13,.90),(s*.285,HY+.105,1.02),(s*.325,HY+.070,1.16),(s*.325,HY+.05,1.26)],.007,'chrome',res=8)
[tube([(-.145+.029*k,HY-.015,1.325),(-.145+.029*k,HY+.055,1.318)],.007,'chrome',smooth=False,res=8) for k in range(11)]; tube([(-.16,HY+.062,1.312),(.16,HY+.062,1.312)],.009,'chrome',smooth=False)
tube([(0,HY+.165,1.06),(0,HY+.155,1.16),(0,HY+.18,1.21),(0,HY+.20,1.17)],[.008,.012,.010,.003],'chrome'); [tube([(0,HY+.17,1.14),(s*.05,HY+.20,1.08),(s*.07,HY+.215,1.02)],[.010,.008,.002],'chrome') for s in (-1,1)]
for k in range(24): x=-.31+.027*k; tube([(x,HY-.05,1.19),(x,HY-.098,1.21)],.010,'bristle',smooth=False,res=6)
# her doily and the cable
for r,n in ((.085,18),(.055,12)): [ring((sin(k*tau/n)*r,HY+.196+(-.010 if r>.07 else 0),1.0+cos(k*tau/n)*r),.014,.0045,'ivory','y',1,10) for k in range(n)]
tube([(.03,-.02,-.10),(.10,-.12,-.02),(.07,-.20,.16),(.02,-.16,.34),(.05,-.28,.66),(.03,-.38,.86)],.009,'rubber'); T('Hoovina',(0,HY+.149,1.145),.085,'gold',.006,(-102,180,0)); done('Tool4')
# the dust bag: a patchwork quilt (stands on y, hangs under the stick)
def bagr(y): return .030+.140*max(0,1-abs((y+.04)/.34)**2.4)**.75
o=lathe([(.0,-.325)]+[(bagr(-.32+.64*k/30),-.32+.64*k/30) for k in range(31)]+[(0,.325)],'patch1',res=64); folds(o,.006,9,(1,.4,1))
for i in range(8):
    for j in range(5):
        if (i+j)%2==0: continue
        a0,y0=i*tau/8,-.25+j*.10; bm=bmesh.new(); G=[[bm.verts.new((sin(a0+u*tau/8/6)*(bagr(y0+v*.1/5)+.011),y0+v*.1/5,cos(a0+u*tau/8/6)*(bagr(y0+v*.1/5)+.011))) for u in range(7)] for v in range(6)]; [bm.faces.new((G[v][u],G[v][u+1],G[v+1][u+1],G[v+1][u])) for v in range(5) for u in range(6)]; place(bm,F0); finish(bm,('patch2','patch3','ivory')[(i*2+j)%3])
for j in range(1,5): y0=-.25+j*.10; [ell((sin(i*tau/8)*(bagr(y0)+.014),y0,cos(i*tau/8)*(bagr(y0)+.014)),(.022,.022,.022),'brass',F0,10,8) for i in range(8)]
ring((0,.30,0),.042,.014,'plum'); ring((0,-.31,0),.05,.012,'plum'); done('Bag4')

# ================================================================== 5 backwards leafblower: a two-stroke brute with a turbine
Y=-.30
bm_=[ell((0,Y+.02,-.06),(.40,.36,.46),'lime'),ell((0,Y+.00,.16),(.30,.30,.30),'lime'),box((0,Y+.10,-.02),(.24,.20,.34),'lime',.04)]; blob(bm_,'lime',.013,5)
lathe([(0,0),(.165,0),(.185,.012),(.185,.045),(.160,.065),(.05,.075),(0,.075)],'gun',(.155,Y+.01,-.06),(0,0,-90),48); ring((.226,Y+.01,-.06),.168,.012,'limedark','x',1,48); [tube([(.232,Y+.01+cos(a)*.03,-.06+sin(a)*.03),(.236,Y+.01+cos(a+.5)*.10,-.06+sin(a+.5)*.10),(.226,Y+.01+cos(a+.8)*.158,-.06+sin(a+.8)*.158)],.009,'steel',res=8) for a in [k*tau/9 for k in range(9)]]; ell((.235,Y+.01,-.06),(.03,.07,.07),'toyred')
[box((-.185-.010*(k%2),Y+.05,-.16+.032*k),(.085,.20,.014),'steel',.004) for k in range(7)]; box((-.215,Y+.05,-.065),(.030,.13,.25),'gun',.010); cyl((-.20,Y+.16,-.06),(-.20,Y+.215,-.06),.022,.018,'ivory',.004); ell((-.20,Y+.225,-.06),(.04,.03,.04),'rubber'); tube([(-.20,Y+.225,-.06),(-.16,Y+.24,.03),(-.08,Y+.19,.08)],.008,'toyred')
tube([(-.17,Y-.09,-.12),(-.24,Y-.13,-.20),(-.22,Y-.12,-.32)],[.034,.036,.034],'exhaust',res=16); ring((-.22,Y-.12,-.325),.033,.008,'copper','z',1,24); ell((-.22,Y-.12,-.318),(.05,.05,.02),'hole')
box((0,Y-.17,-.06),(.26,.10,.34),'gun',.03); cyl((.07,Y-.15,-.235),(.07,Y-.15,-.262),.034,.034,'toyred',.006,20); [box((s*.10,Y-.235,-.05),(.045,.035,.36),'rubber',.014) for s in (-1,1)]
grip('rubber',.034,-.17,.15,.14,'gun'); box((0,-.045,.07),(.020,.055,.035),'toyred',.008,(20,0,0)); ell((0,.046,.10),(.035,.02,.05),'toyred')
lathe([(.130,0),(.145,.02),(.135,.10),(.125,.14)],'gun',(0,Y-.01,.24),(96,0,0)); D=V((0,-sin(math.radians(6)),cos(math.radians(6)))); O=V((0,Y-.01,.24))
pts=[(.122,.10)]+[(.122+(.012 if k%2 else 0),.14+.026*k) for k in range(15)]+[(.125,.54)]; lathe(pts,'rubber',O,(96,0,0),40)
lathe([(.125,.52),(.142,.53),(.142,.57),(.128,.58),(.132,.84)],'lime',O,(96,0,0),44); lathe([(.130,.66),(.138,.665),(.138,.70),(.130,.705)],'limedark',O,(96,0,0),44)
lathe([(.130,.83),(.155,.84),(.155,.87),(.19,.93),(.265,1.02),(.325,1.06),(.335,1.085),(.318,1.095),(.25,1.05),(.17,.95),(.13,.88)],'steel',O,(96,0,0),56); ring(O+D*1.088,.325,.016,'toyred','z',1,56)
for k in range(8): a=k*tau/8; p=O+D*1.03; tube([O+D*.93,p+V((cos(a)*.15,sin(a)*.15,0)),O+D*1.075+V((cos(a)*.318,sin(a)*.318,0))],.006,'gun',res=8)
ell(O+D*.94,(.10,.10,.08),'gun'); [tube([O+D*(.60+.03*k)+V((cos(q)*.147,sin(q)*.147,.012*sin(q*3+k))) for q in [j*tau/26 for j in range(26)]],.013,'ivory',closed=True,smooth=False,res=8) for k in range(3)]; tube([O+D*.63+V((.13,.07,0)),O+D*.66+V((.20,.10,0)),O+D*.63+V((.235,.05,.02))],[.013,.011,.004],'ivory')
box((-.005,Y+.215,.10),(.20,.012,.11),'ivory',.004,(0,0,0)); T('THIS WAY',(-.005,Y+.223,.115),.040,'black',.003,(-90,180,0)); T('<---',(-.005,Y+.223,.075),.055,'toyred',.003,(-90,180,0)); done('Tool5')

# ================================================================== 6 rent-an-elephant
G=[ell((0,-.31,.06),(.50,.48,.56),'hide'),ell((0,-.24,.26),(.40,.38,.34),'hide'),ell((.11,-.36,.34),(.20,.18,.22),'hide'),ell((-.11,-.36,.34),(.20,.18,.22),'hide'),ell((0,-.13,.28),(.26,.16,.22),'hide')]
TR=[(0,-.33,.34),(0,-.36,.50),(0,-.45,.70),(0,-.56,.92),(0,-.575,1.12),(0,-.52,1.30),(0,-.49,1.38)]; G.append(tube(TR,[.135,.122,.105,.092,.088,.098,.108],'hide',res=20))
for s in (-1,1): G.append(ell((s*.17,-.52,-.06),(.16,.16,.18),'hide')); G.append(ell((s*.17,-.50,.16),(.15,.14,.16),'hide'))
blob(G,'hide',.013,7)
for p,d in along(TR,24)[5:22]: q=V((0,0,1)).rotation_difference(d); r=.122-.0018*((p.z-.3)*16); tube([p+q@V((cos(a)*(r+.001),sin(a)*(r+.001),0)) for a in [pi*.08+k*pi*.84/12 for k in range(13)]],.0055,'hidelight',smooth=False,res=6)
p,d=along(TR,24)[-1]; q=V((0,0,1)).rotation_difference(d); tube([p+q@V((cos(a)*.098,sin(a)*.098,0)) for a in [k*tau/28 for k in range(28)]],.022,'earpink',closed=True,smooth=False); [ell(p+d*.012+V((s*.040,.0,0)),(.055,.07,.03),'hole') for s in (-1,1)]; ell(p+V((0,.105,.02)),(.06,.05,.07),'earpink')
for s in (-1,1):
    e=blob([ell((s*.42,-.22,.05),(.40,.44,.07),'hide',(0,s*30,s*-14)),ell((s*.47,-.38,.03),(.26,.26,.06),'hide',(0,s*34,s*10))],'hide',.012,5); ell((s*.425,-.24,.085),(.28,.34,.035),'earpink',(0,s*30,s*-14)); ell((s*.465,-.37,.062),(.16,.18,.03),'earpink',(0,s*34,s*10))
    eye(s*.135,-.19,.425,.115,(s*-.06,-.05),'hide',38,s*.10); tube([(s*.085,-.125,.47),(s*.14,-.105,.485),(s*.20,-.13,.46)],[.008,.015,.006],'graphite')
    tube([(s*.135,-.43,.40),(s*.175,-.52,.54),(s*.17,-.52,.68),(s*.14,-.45,.77)],[.036,.034,.026,.006],'ivory',res=16); ring((s*.158,-.49,.49),.037,.010,'gold','z',1,24)
    for z in (-.06,.16): [ell((s*(.17+.045*k),-.585,z+.075-abs(k)*.015),(.042,.035,.03),'ivory',F0,10,8) for k in (-1,0,1)]
# a maharaja's blanket, a tassel cap and a bag of peanuts
def over(u,v,o): a=(u-.5)*2.5; return (sin(a)*(.262+o),-.31+cos(a)*(.252+o),-.17+v*.30)
for m,o,u0,u1,v0,v1 in (('velvet',.006,0,1,0,1),('velvetdark',.016,.06,.94,.10,.90),('velvet',.022,.14,.86,.22,.78)):
    bm=bmesh.new(); g=[[bm.verts.new(over(u0+(u1-u0)*i/28,v0+(v1-v0)*j/4,o)) for i in range(29)] for j in range(5)]; [bm.faces.new((g[j][i],g[j][i+1],g[j+1][i+1],g[j+1][i])) for j in range(4) for i in range(28)]; place(bm,F0); finish(bm,m)
for v in (0,1): tube([over(k/28,v,.010) for k in range(29)],.011,'gold',smooth=False,res=8)
for u in (0,1): tube([over(u,k/6,.010) for k in range(7)],.011,'gold',smooth=False,res=8); [(ell(over(u,k/5,.012),(.03,.03,.03),'gold',F0,10,8),tube([over(u,k/5,.012),V(over(u,k/5,.02))+V((0,-.055,0))],[.008,.016],'gold',smooth=False,res=8)) for k in range(6)]
lathe([(.085,0),(.075,.05),(.055,.085),(0,.095)],'velvet',(0,-.075,.27),(14,0,0)); lathe([(.082,0),(.092,.004),(.090,.020),(.080,.022)],'gold',(0,-.076,.27),(14,0,0)); ell((0,-.06,.375),(.036,.05,.03),'stain2'); tube([(0,.015,.295),(.05,.02,.32),(.075,-.03,.33)],.005,'gold'); tube([(.075,-.03,.33),(.078,-.075,.335)],[.008,.018],'gold',smooth=False)
grip('leather',.034,-.17,.13,.08,'gold'); tube([(0,-.25,-.20),(0,-.24,-.29),(.05,-.33,-.34),(.06,-.42,-.33)],[.024,.018,.014,.012],'hide'); ell((.06,-.445,-.33),(.045,.08,.04),'graphite'); done('Tool6')

# ================================================================== 7 pogo of doom: a jackhammer with a clown's boot (held upright: +z points down, +y forwards)
X=-.17
tube([(X-.25,0,0),(X+.25,0,0)],.030,'chrome',smooth=False,res=18)
for s in (-1,1): tube([(X+s*.10,0,0),(X+s*.26,0,0)],.040,'toyred',smooth=False,res=20); [ring((X+s*(.125+.030*k),0,0),.041,.006,'lacquerdark','x',1,20) for k in range(5)]; ell((X+s*.27,0,0),(.095,.095,.095),'toyred')
tube([(X,0,-.02),(X,0,.26)],.036,'chrome',smooth=False,res=18); lathe([(.0,-.03),(.055,-.03),(.060,.0),(.055,.03),(0,.03)],'toyblue',(X,0,0),(90,0,0),28)
# the motor, with a face that has seen too many landings
lathe([(0,.14),(.07,.14),(.120,.17),(.135,.21),(.135,.42),(.120,.46),(.085,.50),(0,.50)],'toyyellow',(X,0,0),(90,0,0),48)
for z in (.20,.43): ring((X,0,z),.135,.011,'graphite','z',1,44)
for k in range(10):
    a=pi+pi*(k+.5)/10; box((X+cos(a)*.140,sin(a)*.140,.315),(.014,.040,.17),'graphite',.004,(0,0,math.degrees(a)))
for s in (-1,1): eye2=V((X+s*.058,.128,.265)); ell(eye2,(.098,.070,.098),'eyewhite',F0,24,16); ell(eye2+V((s*-.012,.030,.012)),(.038,.024,.038),'black',F0,16,10); tube([eye2+V((-.045,.028,-.046-s*.016)),eye2+V((.045,.028,-.046+s*.016))],.011,'graphite',smooth=False)
tube([(X-.055,.128,.392),(X-.02,.142,.375),(X+.02,.142,.375),(X+.055,.128,.392)],.010,'graphite'); box((X+.012,.142,.385),(.022,.012,.022),'ivory',.003)
for s in (-1,1): tube([(X+s*.10,-.06,.45),(X+s*.16,-.13,.36),(X+s*.15,-.16,.20)],[.024,.026,.030],'copper',res=14); lathe([(.030,0),(.040,-.06),(.032,-.06),(.02,0)],'gun',(X+s*.15,-.16,.20),(90,0,0),20)
for s in (-1,1): tube([(X,0,.545),(X+s*.19,0,.545)],.022,'chrome',smooth=False); box((X+s*.15,0,.545),(.11,.10,.040),'rubber',.012)
# the spring
S=[(X+cos(a)*.072,sin(a)*.072,.56+a*.30/(tau*5.5)) for a in [k*tau/22 for k in range(122)]]; tube(S,.016,'glowcyan',res=10); tube([(X,0,.50),(X,0,.95)],.028,'chrome',smooth=False,res=16)
lathe([(0,.545),(.10,.545),(.10,.575),(0,.575)],'graphite',(X,0,0),(90,0,0),32)
# the boot
blob([ell((X,.13,.985),(.26,.46,.20),'toyred'),ell((X,.0,.93),(.20,.20,.26),'toyred'),ell((X,.27,.985),(.30,.26,.22),'toyred')],'toyred',.011,5)
blob([ell((X,.12,1.045),(.29,.58,.09),'ivory'),ell((X,.27,1.045),(.33,.30,.09),'ivory')],'ivory',.011,4); ring((X,0,.845),.082,.026,'ivory','z',1,32)
for k in range(3): tube([(X-.065,.075+.045*k,.885+.018*k),(X,.10+.045*k,.868+.018*k),(X+.065,.075+.045*k,.885+.018*k)],.010,'toyyellow')
ell((X,.345,.90),(.075,.075,.075),'toyyellow'); done('Tool7')

# ================================================================== 8 tornado in a can
Y=-.32
lathe([(0,-.275),(.135,-.275),(.16,-.262),(.172,-.235),(.205,-.205),(.212,-.19),(.212,.19),(.205,.205),(.170,.235),(.170,.250),(.160,.262),(.150,.25),(.150,.235),(0,.235)],'soda',(0,Y,.02),(90,0,0),64); [lathe([(.168,z-.012),(.178,z-.008),(.178,z+.008),(.168,z+.012)],'chrome',(0,Y,.02),(90,0,0),56) for z in (-.25,.25)]
def wrap(a0,a1,z0,z1,o,m,f=lambda u,v:(u,v)):
    bm=bmesh.new(); g=[]
    for j in range(9):
        r=[]
        for i in range(25): u,v=f(i/24,j/8); a=a0+(a1-a0)*u; r.append(bm.verts.new((cos(a)*(.212+o),Y+sin(a)*(.212+o),z0+(z1-z0)*v)))
        g.append(r)
    [bm.faces.new((g[j][i],g[j][i+1],g[j+1][i+1],g[j+1][i])) for j in range(8) for i in range(24)]; place(bm,F0); return finish(bm,m)
for k in range(3): wrap(k*tau/3,k*tau/3+1.1,-.16,.20,.003,'sodalight',lambda u,v:(u*.55+v*1.0,v)); wrap(k*tau/3+.75,k*tau/3+1.1,-.16,.20,.004,'ivory',lambda u,v:(u*.6+v*3.1,v))
for s in (-1,1): ell((s*.208,Y+.0,-.02),(.022,.20,.27),'toyred'); T('TORNADO',(s*.221,Y+.025,-.02),.060,'ivory',.004,(0,90*s,0)); T('extra dry',(s*.221,Y-.040,-.02),.034,'toyyellow',.003,(0,90*s,0))
tube([(.05,Y+.10,.27),(.06,Y+.17,.30),(.0,Y+.21,.33),(-.06,Y+.17,.30),(-.05,Y+.10,.27)],.011,'chrome'); [ell((cos(a)*.09,Y+sin(a)*.09,-.262),(.02,.02,.012),'steel',F0,8,6) for a in [k*tau/8 for k in range(8)]]
# the storm itself: three ribbons wound around each other
for q,(m,w) in enumerate((('storm',.040),('stormlight',.030),('storm',.022))):
    N=96; P=[]; RR=[]
    for k in range(N): u=k/(N-1); r=.045+.36*u**1.55; a=u*tau*3.4+q*tau/3; P.append((cos(a)*r+.05*sin(u*5),Y+sin(a)*r+.03*sin(u*7),.25+u*.95)); RR.append(w*(.55+1.1*u)*min(1,(1-u)*9+.15))
    tube(P,RR,m,smooth=False,res=10)
for k in range(5): u=.25+.17*k; ring((.05*sin(u*5),Y+.03*sin(u*7),.25+u*.95),.045+.36*u**1.55-.035,.007,'stormlight','z',1,40)
def cow(c,e,k):
    R=rotm(e); g=lambda p:V(c)+R@(V(p)*k); ell(g((0,0,0)),(.5*k,.5*k,.85*k),'ivory',e,18,12); ell(g((.12,.10,-.1)),(.32*k,.32*k,.36*k),'black',e,14,10); ell(g((0,.18,.52)),(.32*k,.32*k,.36*k),'ivory',e,16,10); ell(g((0,.10,.68)),(.26*k,.20*k,.18*k),'earpink',e,14,10)
    [tube([g((s*.16,-.12,z)),g((s*.2,-.52,z+.05*s))],[.065*k,.05*k],'ivory',smooth=False,res=8) for s in (-1,1) for z in (-.28,.26)]; [ell(g((s*.16,.34,.48)),(.16*k,.08*k,.06*k),'black',e,10,8) for s in (-1,1)]
cow((.27,Y+.16,.96),(20,60,35),.17)
box((-.28,Y-.12,1.04),(.12,.10,.12),'ivory',.006,(20,30,25)); prism([(0,.0),(.1,0),(.05,.0)],0,.01,'toyred') if False else box((-.305,Y-.055,1.045),(.135,.045,.135),'toyred',.010,(20,30,25),.35); box((.02,Y-.33,1.0),(.05,.012,.16),'walnut',.003,(30,50,10)); ell((-.12,Y+.31,1.0),(.13,.13,.13),'grass',F0,12,8); tube([(-.12,Y+.25,1.0),(-.10,Y+.16,.99)],.014,'walnut',smooth=False)
grip('rubber',.034,-.16,.14,.13,'chrome'); done('Tool8')

# ================================================================== 9 octo-vac: the captain
G=[ell((0,-.27,-.06),(.46,.44,.54),'octo'),ell((0,-.30,.14),(.36,.32,.28),'octo')]; ends=[]
for k in range(8):
    a=k*tau/8+.22; c,s=cos(a),sin(a); q=1+.14*(k%2); w=.05*sin(k*2.3); h=.35 if s>0 else 1; P=[(c*.13,-.38+s*.09*h,.14),(c*.27*q,-.42+s*.20*h,.34),(c*(.39*q),-.42+s*.32*q*(h+1)/2,.58),(c*(.39*q)+w,-.40+s*.34*q,.82),(c*.30*q+w,-.38+s*.25*q,1.02),(c*.30*q+w,-.38+s*.24*q,1.14)]; G.append(tube(P,[.085,.075,.060,.050,.043,.040],'octo',res=14)); ends.append((P,a))
blob(G,'octo',.0125,5)
for k,(P,a) in enumerate(ends):
    c,s=cos(a),sin(a)
    for p,d in along(P,15)[4:13]: b=(V((-c,-s,0))-d*d.dot(V((-c,-s,0)))).normalized(); r=.052-.010*(p.z-.3)*1.2; q=V((0,1,0)).rotation_difference(b); lathe([(.012,0),(.020,.0),(.018,.012),(.008,.010)],'octolight',p+b*(r-.002),tuple(math.degrees(x) for x in (0,0,0)),12) if False else ell(p+b*(r-.004),(.034,.034,.034),'octolight',F0,12,8)
    e=V(P[-1]); m=('toyyellow','aqua','toyred','lime')[k%4]; lathe([(.044,0),(.052,.006),(.050,.035),(.062,.07),(.088,.115),(.092,.135),(.080,.135),(.05,.07)],m,e-V((0,0,.02)),(90,0,0),28); ring(e+V((0,0,.115)),.088,.009,'rubber','z',1,28); cyl(e+V((0,0,.055)),e+V((0,0,.062)),.05,.05,'hole',0,20); ring(e+V((0,0,-.012)),.046,.008,'chrome','z',1,24)
for s in (-1,1): eye(s*.105,-.195,.235,.165,(s*-.07,-.03),'octo',58,s*.10,.44)
tube([(-.07,-.335,.285),(-.02,-.352,.298),(.04,-.345,.295),(.085,-.318,.28)],.010,'velvetdark'); [ell((x,-.29+y,z),(.07,.04,.06),'octolight',F0,14,10) for x,y,z in ((.16,.14,-.14),(-.17,.12,-.10),(.20,.02,-.20),(-.20,.0,-.24),(0,.02,-.325))]
# captain's hat, pushed back so that the handle has room
lathe([(.10,0),(.112,.005),(.112,.04),(.10,.045)],'navy',(0,-.075,.10),(10,0,-4),40); lathe([(.10,.04),(.15,.062),(.155,.078),(.12,.10),(0,.105)],'ivory',(0,-.075,.10),(10,0,-4),40); ring((0,-.045,.105),.114,.006,'gold','y',1,40); blob([ell((0,-.088,.215),(.20,.016,.10),'graphite',(16,0,0)),ell((0,-.080,.18),(.19,.02,.07),'graphite',(16,0,0))],'graphite',.006,2); star((0,-.040,.218),.026,.012,'gold',(-5,0,0))
tube([(.10,-.325,.27),(.15,-.345,.36),(.16,-.335,.40)],[.012,.013,.015],'walnut'); lathe([(.020,-.02),(.030,-.01),(.030,.035),(.022,.035),(.018,0)],'walnut',(.163,-.315,.415),F0,20)
grip('rubber',.034,-.20,.04,.10,'navy'); done('Tool9')

# ================================================================== 10 black hole jam
Y,Z=-.34,.48
lathe([(0,-.27),(.20,-.27),(.245,-.255),(.262,-.22),(.262,.16),(.245,.20),(.205,.225),(.205,.27),(.195,.27),(.195,.22),(.235,.19),(.25,.155),(.25,-.215),(.235,-.245),(0,-.255)],'glass',(0,Y,Z),(90,0,0),56)
lathe([(0,-.31),(.235,-.31),(.262,-.30),(.270,-.27),(.262,-.24),(.24,-.235)],'gold',(0,Y,Z),(90,0,0),56); [tube([(cos(a)*.266,Y+sin(a)*.266,Z-.295),(cos(a)*.266,Y+sin(a)*.266,Z-.245)],.007,'brass',smooth=False,res=6) for a in [k*tau/40 for k in range(40)]]
o=lathe([(.262,-.225),(.285,-.25),(.325,-.222),(.330,-.212),(.290,-.235),(.262,-.215)],'gingham',(0,Y,Z),(90,0,0),72)
for v in o.data.vertices: p=v.co; a=math.atan2(p.z-Y,-p.x); r=V((-p.x,p.z-Y)).length; k=(r-.262)*.55*cos(a*14); v.co.y-=k
ring((0,Y,Z-.238),.268,.010,'ivory','z',1,48)
ell((0,Y,Z-.01),(.20,.20,.20),'hole'); [tube([(cos(a)*r,Y+sin(a)*r*.30+cos(a)*r*.30,Z-.01+sin(a)*r*.95) for a in [j*tau/48 for j in range(48)]],t,m,closed=True,smooth=False,res=8) for r,t,m in ((.128,.012,'glow'),(.155,.011,'glowhot'),(.180,.009,'glowhot'),(.202,.007,'glowviolet'),(.222,.005,'glowviolet'))]; ring((0,Y,Z-.01),.112,.007,'glow','z',1,48)
for k in range(3):
    P=[];RR=[]
    for j in range(46): u=j/45; a=k*tau/3+u*5.5; r=.04+.20*u; P.append((cos(a)*r,Y+sin(a)*r,Z+.14+.34*u)); RR.append(.022*(1-u)+.006)
    tube(P,RR,('glowviolet','glowhot','glowviolet')[k],smooth=False,res=8)
for a,r,z,s,m in ((.5,.15,.74,.035,'mars'),(2.4,.19,.80,.028,'ivory'),(4.2,.12,.68,.022,'glowcyan'),(5.4,.22,.86,.03,'toyyellow')): ell((cos(a)*r,Y+sin(a)*r,z),(s*2,s*2,s*2),m,F0,14,10)
for c in ((2.4,.19,.80),): ring((cos(c[0])*c[1],Y+sin(c[0])*c[1],c[2]),.045,.005,'gold','y',1,24)
def label(a0,a1,z0,z1,o,m):
    bm=bmesh.new(); g=[[bm.verts.new((cos(a0+(a1-a0)*i/16)*(.262+o),Y+sin(a0+(a1-a0)*i/16)*(.262+o),z0+(z1-z0)*j/2)) for i in range(17)] for j in range(3)]; [bm.faces.new((g[j][i],g[j][i+1],g[j+1][i+1],g[j+1][i])) for j in range(2) for i in range(16)]; place(bm,F0); finish(bm,m)
label(pi/2-.42,pi/2+.42,Z-.14,Z+.08,.003,'gingham'); label(pi/2-.37,pi/2+.37,Z-.125,Z+.065,.006,'paper'); T('JAM?',(0,Y+.272,Z-.005),.085,'lacquer',.004,(-90,180,0)); T('best before: never',(0,Y+.270,Z-.085),.020,'black',.002,(-90,180,0))
for s in (-1,1): tube([(s*.23,Y+.05,Z-.30),(s*.29,Y+.06,Z-.28),(s*.285,Y+.06,Z+.20),(s*.22,Y+.05,Z+.235)],.011,'steel',res=10); cyl((s*.285,Y+.06,Z-.05),(s*.32,Y+.06,Z-.05),.03,.024,'toyred',.005,20)
cyl((0,Y,.10),(0,Y,.18),.13,.19,'gun',.01); screws((0,Y,.135),.16,8,.010,'brass'); tube([(0,Y,.12),(0,Y+.03,0),(0,Y+.12,-.12),(0,-.06,-.20)],[.055,.045,.036,.032],'gun',res=16); tube([(.05,Y+.01,.10),(.12,Y+.04,-.02),(.07,-.10,-.14)],.011,'glowviolet'); grip('rubber',.034,-.17,.13,.15,'gun'); done('Tool10')

# ================================================================== 11 hungry shark
G=[ell((0,-.30,.02),(.42,.42,.86),'shark'),ell((0,-.24,.38),(.38,.28,.56),'shark',(-10,0,0)),ell((0,-.27,-.36),(.22,.24,.46),'shark'),tube([(0,-.27,-.45),(0,-.25,-.62)],[.07,.045],'shark',smooth=False)]; blob(G,'shark',.013,6)
ell((0,-.395,.02),(.36,.28,.80),'belly'); blob([ell((0,-.52,.42),(.30,.10,.48),'belly',(14,0,0)),ell((0,-.47,.20),(.32,.16,.30),'belly')],'belly',.012,5); ell((0,-.385,.43),(.315,.24,.44),'gum'); ell((0,-.385,.33),(.20,.16,.30),'hole'); blob([ell((0,-.455,.46),(.13,.045,.30),'earpink',(10,0,0)),ell((0,-.445,.58),(.12,.045,.10),'earpink')],'earpink',.008,3)
for row,(o,n) in enumerate(((0,15),(.028,13))):
    for k in range(n):
        a=-1.45+2.9*k/(n-1); x=sin(a)*(.168-o); z=.42+cos(a)*(.235-o)-row*.01; lathe([(.021,0),(.014,.028),(.0,.066)],'claw',(x,-.315+.012*cos(a)*2+row*.005,z),(180,0,0),8)
        lathe([(.019,0),(.012,.026),(.0,.058)],'claw',(x*.90,-.492-.018*cos(a),z-.02),F0,8)
def fin(P,t,m='shark'): tube(P,t,m,res=14)
def blade(pts,x,t,m,lean=0):
    bm=bmesh.new(); n=len(pts); A=[[bm.verts.new((x+s*t/2+lean*(y-pts[0][1]),y,z)) for z,y in pts] for s in (-1,1)]; bm.faces.new(A[0]); bm.faces.new(A[1]); [bm.faces.new((A[0][i],A[0][(i+1)%n],A[1][(i+1)%n],A[1][i])) for i in range(n)]; place(bm,F0); finish(bm,m,t*.42,3)
blade([(-.16,-.12),(-.27,.02),(-.36,.11),(-.34,-.02),(-.37,-.14)],0,.055,'sharkdark'); blade([(-.56,-.25),(-.72,-.02),(-.80,.08),(-.74,-.16),(-.70,-.26),(-.78,-.42),(-.84,-.50),(-.70,-.42),(-.56,-.30)],0,.05,'sharkdark')
for s in (-1,1):
    bm=bmesh.new(); P=[(.17,-.38,.12),(.40,-.47,-.02),(.52,-.53,-.16),(.36,-.49,-.13),(.17,-.42,-.08)]; A=[[bm.verts.new((s*x,y+d,z)) for x,y,z in P] for d in (-.018,.018)]; bm.faces.new(A[0]); bm.faces.new(A[1]); [bm.faces.new((A[0][i],A[0][(i+1)%5],A[1][(i+1)%5],A[1][i])) for i in range(5)]; place(bm,F0); finish(bm,'sharkdark',.014,3)
    [tube([(s*(.205-.004*k),-.22,.10+.045*k),(s*(.212-.004*k),-.28,.085+.045*k),(s*(.200-.004*k),-.34,.09+.045*k)],.007,'sharkdark') for k in range(4)]; eye(s*.150,-.165,.395,.110,(s*.06,-.04),'sharkdark',48,s*-.16,.38); ell((s*.05,-.165,.635),(.022,.016,.02),'hole')
for a in (-25,65): box((-.105,-.092,.16),(.12,.014,.036),'plaster',.005,(8,a,22)); 
box((-.105,-.088,.16),(.036,.016,.036),'ivory',.004,(8,20,22)); tube([(.10,-.10,.22),(.14,-.125,.13)],.005,'belly',smooth=False); [tube([(.10+.012*k,-.093-.008*k,.20-.03*k),(.135+.01*k,-.112-.008*k,.205-.03*k)],.004,'belly',smooth=False,res=6) for k in range(3)]
tube([(0,-.135,-.13),(.17,-.20,-.13),(.212,-.33,-.12),(0,-.52,-.11),(-.212,-.33,-.12),(-.17,-.20,-.13)],.016,'toyred',closed=True); ell((0,-.545,-.10),(.07,.07,.02),'gold'); T('GARY',(0,-.545,-.086),.022,'black',.002,F0); grip('rubber',.034,-.14,.16,.13,'toyred'); done('Tool11')

# ================================================================== 12 hammer of oops: squeaky, and far too big
tube([(0,-.02,-.30),(0,0,-.12),(0,0,.14),(0,0,.90)],[.040,.034,.034,.040],'toyblue',res=20); [ring((0,0,-.14+.030*k),.036,.008,'toyyellow','z',1,24) for k in range(11)]; ell((0,-.02,-.31),(.12,.12,.10),'toyred'); [lathe([(.040,-.03),(.060,-.022),(.060,.022),(.040,.03)],'toyyellow',(0,0,z),(90,0,0),28) for z in (.24,.66)]
HZ=1.02
for s in (-1,1):                                            # two bellows and two thick pads, the blow goes down
    P=[(.17,.09)]; [P.extend([(.225,.105+.044*k),(.180,.127+.044*k)]) for k in range(4)]; lathe([(r,y*s) for r,y in P],'toyyellow',(0,0,HZ),F0,56)
    lathe([(.175,s*.265),(.262,s*.268),(.285,s*.290),(.285,s*.365),(.262,s*.392),(.0,s*.400)],'toyred',(0,0,HZ),F0,56); ring((0,s*.328,HZ),.286,.014,'ivory','y',1,56); star((0,s*.402,HZ),.13,.022,'toyyellow',(90,0,0)); screws((0,s*.398,HZ),.215,12,.014,'ivory','y')
lathe([(0,-.11),(.20,-.11),(.222,-.09),(.222,.09),(.20,.11),(0,.11)],'toyblue',(0,0,HZ),F0,56); ring((0,0,HZ),.224,.016,'chrome','y',1,56)
for s in (-1,1): eye(s*.085,.03,HZ-.205,.10,(0,0)) if False else None
for s in (-1,1): ell((s*.221,0,HZ),(.03,.15,.24),'ivory'); T('OOPS',(s*.238,0,HZ),.082,'toyred',.006,(0,90*s,0))
ell((0,0,HZ+.222),(.24,.15,.03),'ivory'); T('OOPS',(0,0,HZ+.238),.082,'toyred',.006,F0); ell((0,.0,HZ-.222),(.19,.13,.03),'ivory'); T('SQUEAK',(0,0,HZ-.240),.040,'toyblue',.004,(0,180,0))
tube([(.05,-.05,.30),(.13,-.12,.24),(.10,-.20,.10),(.02,-.14,-.10),(0,-.06,-.27)],.008,'ivory'); box((.11,-.225,.10),(.10,.065,.012),'paper',.004,(10,20,0)); done('Tool12')

# ================================================================== 13 tuba of doom: brass, bad weather and very big cheeks
Y=-.20
lathe([(.050,-.30),(.056,-.10),(.070,.10),(.098,.28),(.140,.44),(.200,.57),(.285,.67),(.370,.725),(.392,.728),(.400,.715),(.385,.700),(.290,.640),(.195,.535),(.128,.40),(.085,.25),(.055,.08),(.0,.06)],'gold',(0,Y,.16),(90,0,0),72)
ring((0,Y,.885),.396,.017,'brass','z',1,72); lathe([(.370,.716),(.285,.655),(.200,.555),(.140,.425),(.095,.27),(0,.20)],'lacquer',(0,Y,.168),(90,0,0),64); ell((0,Y,.50),(.20,.20,.05),'hole')
# coils
for x,R,r in ((-.115,.165,.040),(.115,.140,.034)): ring((x,Y-.05,-.02),R,r,'gold','x',1,56); [ring((x,Y-.05+sin(a)*R,-.02+cos(a)*R),r*1.05,.008,'brass','y' if k%2==0 else 'z',1,24) for k,a in enumerate((0,pi/2,pi,3*pi/2))]
tube([(0,Y,-.13),(-.02,Y-.03,-.24),(-.10,Y-.10,-.20)],[.050,.046,.040],'gold',res=20); tube([(.115,Y+.09,-.03),(.10,Y+.12,-.18),(.04,Y+.13,-.30),(.0,Y+.14,-.40)],[.032,.028,.022,.018],'gold',res=18); lathe([(.018,0),(.022,.03),(.040,.065),(.044,.07),(.030,.07),(.010,.03)],'chrome',(0,Y+.14,-.39),(-90,0,0),28)
# valves with pearl buttons
for k in range(3): z=-.02+.085*k; cyl((.125,Y-.12,z),(.125,Y+.10,z),.034,.034,'chrome',.004,28); cyl((.125,Y+.10,z),(.125,Y+.145,z),.010,.010,'chrome',.002,14); lathe([(0,0),(.028,0),(.030,.010),(.024,.018),(0,.020)],('stain1','stain2','stain3')[k],(.125,Y+.145,z),F0,24); ring((.125,Y+.09,z),.034,.007,'brass','y',1,24); ring((.125,Y-.11,z),.034,.007,'brass','y',1,24)
# the storm inside looks out: two angry eyes on the bell, little clouds round the rim
for s in (-1,1): e=V((s*.105,Y+.205,.56)); ell(e,(.130,.140,.10),'eyewhite',F0,28,18); ell(e+V((s*-.016,.004,.040)),(.055,.060,.036),'black',F0,18,12); ell(e+V((s*-.016+.014,.020,.055)),(.018,.018,.010),'eyewhite',F0,10,8); tube([e+V((s*.075,.090,.020)),e+V((s*-.055,.040,.045))],[.020,.014],'graphite')
for a0 in (.95,2.9,4.6): blob([ell((cos(a0+d)*.40,Y+sin(a0+d)*.40,.885+z),(w,w*.85,w*.8),'storm') for d,z,w in ((-.20,0,.12),(0,.02,.17),(.19,0,.13),(.06,.05,.12))],'stormlight',.010,4)
tube([(cos(4.6)*.40,Y+sin(4.6)*.40-.06,.90),(cos(4.6)*.40+.03,Y-.52,.90),(cos(4.6)*.40-.02,Y-.53,.90),(cos(4.6)*.40+.02,Y-.60,.90)],[.014,.012,.012,.003],'glow',smooth=False)
ring((0,Y,.30),.108,.014,'velvet','z',1,40); [tube([(s*.02,Y-.11,.30),(s*.06,Y-.20,.29),(s*.05,Y-.29,.31)],[.022,.030,.012],'velvet',res=10) for s in (-1,1)]
grip('velvetdark',.033,-.14,.12,.11,'brass'); done('Tool13')

# what it blows over the desert: a breaking wave of sand, one metre wide, running towards +z, standing on the ground
W=[sin(pi*(k+.5)/23)**.55 for k in range(23)]; A=[-.62+k*1.24/22 for k in range(23)]
def crest(h,back): return [(sin(a)*.86,h*w,cos(a)*.86-.86+back) for a,w in zip(A,W)]
# one smooth wall: wide at the foot, hollow in front, tipping over at the top
blob([tube(crest(.03+.30*u,-.10+.02*u+.20*u**3),[(.115-.070*u)*w+.008 for w in W],'sandwave',res=18) for u in [k/11 for k in range(12)]],'sandwave',.013,10)
C=crest(.345,.145); [ell(V(C[k])+V((0,.010*(-1)**k,.012*(k%3))),(.095*W[k]+.01,.055*W[k]+.01,.085*W[k]+.01),'foam',F0,14,10) for k in range(1,22)]; done('Wave')
for s in (-1,1): ell((.0 if s<0 else .36,0,0),(.26,.19,.14),'graphite',(0,0,22),24,16); box((.105 if s<0 else .465,.28,0),(.045,.56,.06),'graphite',.01)
box((.285,.545,0),(.405,.10,.065),'graphite',.012,(0,0,0)); done('Note')

# ================================================================== 14 portal to mars
Y,Z=-.30,.62
lathe([(.385,-.06),(.47,-.06),(.50,-.035),(.50,.035),(.47,.06),(.385,.06),(.375,.03),(.375,-.03)],'ceramic',(0,Y,Z),(90,0,0),72); ring((0,Y,Z+.056),.412,.014,'glowcyan','z',1,72); ring((0,Y,Z-.056),.412,.010,'glowcyan','z',1,72)
for k in range(8):
    a=k*tau/8+tau/16; p=V((cos(a)*.495,Y+sin(a)*.495,Z)); box(p,(.11,.16,.17),'graphite',.018,(0,0,math.degrees(a))); box(p+V((cos(a)*.056,sin(a)*.056,0)),(.014,.09,.10),'glowhot',.004,(0,0,math.degrees(a)))
    for z in (-.062,.062): box((cos(a+tau/16)*.447,Y+sin(a+tau/16)*.447,Z+z),(.045,.07,.012),'graphite',.003,(0,0,math.degrees(a+tau/16)+45*(k%2)))
cyl((0,Y,Z-.012),(0,Y,Z+.004),.385,.385,'mars',0,64)
for s_,zz in ((1,.012),(-1,-.022)):
    for q in range(4):
        P=[];RR=[]
        for j in range(40): u=j/39; a=q*tau/4+u*4.2*s_; r=.37*(1-u)**.8+.01; P.append((cos(a)*r,Y+sin(a)*r,Z+zz)); RR.append(.004+.022*sin(pi*min(1,u*1.15+.05))*(1-u*.6))
        tube(P,RR,('glowhot','glowcyan','glowviolet','glowcyan')[q],smooth=False,res=8)
    ell((0,Y,Z+zz),(.10,.10,.03),'glow')
for a,r,s in ((.7,.25,.05),(2.6,.30,.035),(4.4,.22,.045),(5.6,.31,.03)): bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=1,radius=s); place(bm,(cos(a)*r,Y+sin(a)*r,Z+.10)); finish(bm,'mars',.004,1)
tube([(0,Y+.02,-.16),(0,Y+.02,.04)],[.085,.095],'ceramic',smooth=False,res=32); [ring((0,Y+.02,z),.096,.012,'graphite','z',1,36) for z in (-.14,-.08)]; lathe([(.05,0),(.085,.0),(.085,-.03),(0,-.045)],'glowcyan',(0,Y+.02,-.155),(90,0,0),28); [tube([(s*.06,Y+.03,.02),(s*.20,Y+.10*t,.22),(s*.34,Y+.26*t,.48),(s*.345,Y+.285*t,.58)],[.030,.026,.024,.030],'graphite',res=14) for s in (-1,1) for t in (-1,1)]; [tube([(s*.07,Y+.05,-.02),(s*.24,Y+.02,.20),(s*.38,Y+.03,.52)],.011,'glowcyan',res=8) for s in (-1,1)]
box((0,-.085,.245),(.21,.10,.030),'graphite',.010,(22,0,0)); box((0,-.079,.229),(.18,.072,.008),'ceramic',.003,(22,0,0)); T('EXIT: MARS',(0,-.0768,.2245),.026,'mars',.002,(-22,180,0)); tube([(0,-.14,.25),(0,Y+.10,.10)],.014,'graphite',smooth=False)
tube([(.11,-.09,.25),(.15,-.04,.25),(.14,.05,.25)],.006,'steel'); ell((.14,.06,.25),(.03,.03,.03),'glowred'); grip('rubber',.034,-.17,.13,.16,'graphite'); done('Tool14')

# ================================================================== 15 the holy vacuum
Y=-.32
lathe([(0,-.34),(.035,-.335),(.05,-.30),(.10,-.285),(.17,-.20),(.205,-.06),(.205,.10),(.17,.22),(.10,.285),(.085,.32)],'pearl',(0,Y,.0),(90,0,0),64); [lathe([(r,-.013),(r+.014,-.009),(r+.014,.009),(r,.013)],'gold',(0,Y,z),(90,0,0),56) for r,z in ((.200,-.09),(.203,.12),(.150,.245),(.098,-.285))]; ell((0,Y,-.345),(.06,.06,.08),'gold')
for k in range(8):                                          # church windows all around
    a=k*tau/8+tau/16; d=V((cos(a),sin(a),0)); q=math.degrees(a)-90; c=V((0,Y,.015))+d*.206
    for m,w,l,o in (('gold',.088,.175,0),(('stain1','stain2','stain3','halo')[k%4],.066,.15,.006)): ell(c+d*o,(w,.022,l),m,(0,0,q),20,10)
    tube([c+d*.016+V((0,0,-.07)),c+d*.018+V((0,0,.07))],.0045,'gold',smooth=False,res=6); tube([c+d*.016+V((-sin(a)*.03,cos(a)*.03,.015)),c+d*.016-V((-sin(a)*.03,cos(a)*.03,-.015))],.0045,'gold',smooth=False,res=6)
tube([(0,Y,.30),(0,Y-.02,.50),(0,Y-.08,.78),(0,Y-.15,1.04)],[.075,.058,.055,.065],'pearl',res=24); [ring((0,Y-.02-(z-.5)*.24 if z>.5 else Y-.005,z),.066,.012,'gold','z',1,36) for z in (.34,.52,.90)]
for q in range(2): tube([(cos(u*tau*3+q*pi)*.066,Y-.02-max(0,z_-.5)*.235+sin(u*tau*3+q*pi)*.066,z_) for u,z_ in [(j/50,.53+.36*j/50) for j in range(51)]],.009,'gold',smooth=False,res=8)
HY=-.50; bm=bmesh.new(); A=[]
for z,w,y0,y1 in ((1.00,.16,-.05,.06),(1.08,.34,-.065,.065),(1.20,.46,-.07,.05),(1.30,.47,-.07,.02)): A.append([bm.verts.new(p) for p in ((-w,HY+y0,z),(w,HY+y0,z),(w,HY+y1,z),(w*.45,HY+y1+.035,z),(0,HY+y1+.06,z),(-w*.45,HY+y1+.035,z),(-w,HY+y1,z))])
[bm.faces.new((a[i],a[(i+1)%7],b[(i+1)%7],b[i])) for a,b in zip(A,A[1:]) for i in range(7)]; bm.faces.new(A[0]); bm.faces.new(A[-1]); place(bm,F0); finish(bm,'pearl',.014,3)
tube([(-.47,HY-.06,1.305),(-.47,HY+.02,1.305),(-.21,HY+.055,1.305),(0,HY+.085,1.305),(.21,HY+.055,1.305),(.47,HY+.02,1.305),(.47,HY-.06,1.305)],.014,'gold',smooth=False); box((0,HY-.065,1.20),(.92,.022,.20),'gold',.006)
for k in range(9): x=-.40+.10*k; h=.05+.028*(1-abs(k-4)/4); tube([(x-.034,HY-.05,1.312),(x-.034,HY-.05+h*.6,1.312),(x,HY-.05+h*1.25,1.312),(x+.034,HY-.05+h*.6,1.312),(x+.034,HY-.05,1.312)],.006,'gold',res=8); ell((x,HY-.02,1.306),(.056,h*1.35,.014),('glow','halo')[k%2],F0,14,10)
for s in (-1,1):                                            # layered feathers
    W=[(s*.16,Y+.10,-.02),(s*.30,Y+.24,-.08),(s*.46,Y+.30,-.16),(s*.62,Y+.24,-.26)]; tube(W,[.050,.046,.038,.020],'feather',res=14)
    for j,(p,d) in enumerate(along(W,11)):
        for row,(l,m,o) in enumerate(((.36+.02*j,'feather',0),(.24+.012*j,'pearl',.018),(.14,'feather',.034))):
            if row and j>9: continue
            dr=V((s*(.16+.075*j),-1+.065*j,-.34)).normalized(); n_=V((0,.20,1)).normalized(); tube([p+n_*-o*-1+V((0,0,0)),p+dr*l*.35+n_*o,p+dr*l*.8+n_*o*.8,p+dr*l+n_*o*.6],[.018,.036-.005*row,.030-.004*row,.005],m,res=8)
    ell((s*.165,Y+.10,-.02),(.10,.10,.10),'gold')
tube([(cos(a)*.17,.235+.0*sin(a),-.02+sin(a)*.17) for a in [k*tau/56 for k in range(56)]],.020,'halo',closed=True,smooth=False,res=14); tube([(0,-.10,-.20),(0,.10,-.235),(0,.235,-.19)],.007,'gold'); [lathe([(.010,0),(.006,.03),(0,.055)],'gold',(cos(a)*.17,.25,-.02+sin(a)*.17),F0,8) for a in [k*tau/12 for k in range(12)]]
grip('gold',.034,-.17,.15,.13,'pearl'); done('Tool15')

GLOSS=dict(chrome=.88,gold=.80,brass=.72,copper=.7,steel=.62,gun=.55,glass=.95,rubber=.35,aqua=.72,aquadark=.6,coral=.6,lacquer=.90,lacquerdark=.8,walnut=.55,leather=.35,bristle=.15,rocket=.85,ivory=.55,skyblue=.8,plum=.90,plumdark=.8,lime=.72,limedark=.6,hide=.25,hidelight=.25,velvet=.12,velvetdark=.12,
  chick=.70,beak=.7,comb=.6,egg=.55,straw=.1,army=.40,armydark=.35,soda=.88,sodalight=.85,octo=.72,octolight=.65,shark=.70,sharkdark=.65,belly=.6,gum=.75,claw=.8,toyred=.82,toyyellow=.80,toyblue=.82,fur=.12,furdark=.12,furlight=.12,pad=.45,ceramic=.82,graphite=.6,pearl=.85,feather=.25,hole=0,paper=.1,gingham=.1,eyewhite=.9,black=.7,storm=.3,stormlight=.3,patch1=.1,patch2=.1,patch3=.1,plaster=.2)
with open(OUT+'/tools.txt','w') as f:
    for n in mats: f.write('%s %g %g %g %g %g - %g\n'%(n,*COL[n],GLOSS.get(n,.5),1 if n in ('chrome','gold','brass','copper') else .7 if n in ('steel','gun') else 0,EMIT.get(n,0)))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=OUT+'/tools.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,mesh_smooth_type='FACE',use_tspace=False,add_leaf_bones=False)

# ------------------------------------------------------------------ preview
if '--shots' in sys.argv:
    O=bpy.data.objects
    for o in list(O): o.location=(0,0,-500)
    def put(n,p,s=1,yaw=0,pitch=0): o=O[n]; o.location=B(p); o.scale=(s,s,s); o.rotation_euler=(math.radians(pitch),0,math.radians(-yaw)); return o
    for i in range(15): put('Tool%d'%(i+1),(-(i%5)*1.75,3.6-(i//5)*1.8,0),1,-58)
    O['Bag4'].location=B((0,-500,0)); b=put('Bag4',(-5.25-.42*.85+.0,3.6-.035,.42*.53),1,-58); b.rotation_euler=(0,0,0); b.location=B((-5.25,-8,0))
    put('Wave',(-20,1,0),1.6,-30); put('Note',(-20,2,0),.5); put('Bag4',(-22,1,0),1.6)
    sc=bpy.context.scene; w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.45,.55,.7,1); w.node_tree.nodes['Background'].inputs[1].default_value=.8
    l=bpy.data.lights.new('s','SUN'); l.energy=3.0; lo=bpy.data.objects.new('s',l); lo.rotation_euler=(math.radians(50),0,math.radians(150)); bpy.context.collection.objects.link(lo)
    for m in bpy.data.materials:
        b=m.node_tree.nodes['Principled BSDF']; b.inputs['Roughness'].default_value=1-GLOSS.get(m.name,.5); b.inputs['Metallic'].default_value=1 if m.name in ('gold','chrome','brass','copper') else 0
        if EMIT.get(m.name): b.inputs['Emission Color'].default_value=b.inputs['Base Color'].default_value; b.inputs['Emission Strength'].default_value=EMIT[m.name]
        if m.name.startswith('glass'): b.inputs['Alpha'].default_value=.22; m.surface_render_method='BLENDED'
    cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); bpy.context.collection.objects.link(co); sc.camera=co; sc.render.engine='BLENDER_EEVEE'; sc.view_settings.view_transform='Standard'
    def shot(n,p,t,lens,w,h): co.location=B(p); co.rotation_euler=(B(t)-B(p)).to_track_quat('-Z','Y').to_euler(); cam.lens=lens; sc.render.resolution_x=w; sc.render.resolution_y=h; sc.render.filepath=OUT+'/'+n; bpy.ops.render.render(write_still=True)
    for r in range(3): shot('t%d.png'%r,(-3.3,3.9-r*1.8,8.2),(-3.3,3.3-r*1.8,0),37,2000,420)
    for o in list(O):
        if o.name.startswith('Tool'): o.location=(0,0,-500)
    put('Tool7',(-60,1.0,0),1,20,90); put('Tool7',(-61.2,1.0,0),1,-60,90); put('Tool13',(-62.5,.5,0),1,-25); o=O['Tool13'].copy(); bpy.context.scene.collection.objects.link(o); o.location=B((-63.9,.5,0)); o.rotation_euler=(0,0,math.radians(-155))
    shot('close.png',(-61.9,1.0,5.2),(-61.9,.42,0),36,1700,760); shot('extra.png',(-21,2.2,5),(-20.6,1.3,0),36,1200,600)

# The six mascots, after the user's reference picture. Feet at y=0, faces look towards +z. "skin" is dyed in the game.
import os
HERE = os.path.dirname(os.path.abspath(__file__))
B1 = HERE+'/build.py' if os.path.exists(HERE+'/build.py') else HERE+'/../../Crew/Source~/build.py'
_s = open(B1,encoding='utf8').read(); exec(_s[:_s.index('# ------------------------------------------------------------------ body')])
COL.clear(); COL.update(skin=(.52,.78,.10), suit=(.93,.85,.73), suitdark=(.80,.70,.58), orange=(.95,.42,.09), strap=(.29,.20,.17), pack=(.20,.19,.21), packgrey=(.40,.39,.42), black=(.05,.045,.05), lens=(.03,.03,.035),
  boot=(.17,.15,.16), sole=(.10,.09,.10), eyewhite=(.97,.97,.95), mouth=(.30,.05,.06), tongue=(.93,.30,.25), tooth=(.98,.96,.90), line=(.13,.07,.08), mark=(.92,.10,.10), zzz=(.27,.27,.33), bang=(1,.45,.08), steel=(.62,.62,.66))
F0=(0,0,0)
class Prof:
    """round body: radius over height, with points on its surface"""
    def __init__(s,f,y0,y1,sz=1): s.f,s.y0,s.y1,s.sz=f,y0,y1,sz
    def p(s,a,y,off=0):
        e=.004; r=max(0,s.f(y)); k=(s.f(min(s.y1,y+e))-s.f(max(s.y0,y-e)))/(min(s.y1,y+e)-max(s.y0,y-e)); n=Vector((math.sin(a),-k,math.cos(a)/s.sz)).normalized()
        return Vector((math.sin(a)*r,y,math.cos(a)*r*s.sz))+n*off
    def flat(s,u,y,off=0): return s.p(u/max(.05,s.f(y)),y,off)
    def solid(s,m,n=40,res=48):
        ys=[s.y0+(s.y1-s.y0)*(.5-.5*math.cos(math.pi*k/n)) for k in range(n+1)]
        return lathe([(0,s.y0)]+[(max(0,s.f(y)),y) for y in ys]+([(0,s.y1)] if s.f(s.y1)>1e-3 else []),m,res=res,sz=s.sz)
def keys(*pts):
    """smooth curve through (y, r)"""
    P=list(pts)
    def f(y):
        y=max(P[0][0],min(P[-1][0],y))
        for i in range(len(P)-1):
            if y<=P[i+1][0]:
                a,b=P[i],P[i+1]; t=(y-a[0])/(b[0]-a[0]); s=lambda k:(P[min(len(P)-1,k+1)][1]-P[max(0,k-1)][1])/(P[min(len(P)-1,k+1)][0]-P[max(0,k-1)][0])*(b[0]-a[0])
                return a[1]*(2*t**3-3*t*t+1)+s(i)*(t**3-2*t*t+t)+b[1]*(3*t*t-2*t**3)+s(i+1)*(t**3-t*t)
    return f
def dome(R,H,p,low=0): return Prof(lambda y:(R*(1-low*(1-min(1,max(0,y)/(H*.35)))**2))*max(0,1-(max(0,y)/H)**p)**.5,-.06,H)
def slab(pr,poly,m,off=.012,base=-.01,rings=5):
    """a patch that hugs the body: poly are (sideways, height) points, star shaped"""
    n=len(poly); cx=sum(q[0] for q in poly)/n; cy=sum(q[1] for q in poly)/n; bm=bmesh.new(); R=[]
    for k in range(1,rings+1): t=k/rings; R.append([bm.verts.new(pr.flat(cx+(q[0]-cx)*t,cy+(q[1]-cy)*t,off*(1 if k<rings else .75))) for q in poly])
    c=bm.verts.new(pr.flat(cx,cy,off)); B0=[bm.verts.new(pr.flat(q[0],q[1],base)) for q in poly]; R.append(B0)
    for i in range(n): bm.faces.new((c,R[0][i],R[0][(i+1)%n]))
    for a,b in zip(R,R[1:]):
        for i in range(n): bm.faces.new((a[i],b[i],b[(i+1)%n],a[(i+1)%n]))
    place(bm,F0); return finish(bm,m)
def rrect(cx,cy,w,h,r,n=6,sk=0):
    out=[]
    for sx,sy,a0 in ((1,1,0),(-1,1,90),(-1,-1,180),(1,-1,270)):
        for k in range(n+1): a=math.radians(a0+90*k/n); x=sx*(w/2-r)+math.cos(a)*r; y=sy*(h/2-r)+math.sin(a)*r; out.append((cx+x,cy+y+sk*x))
    d=[]
    for a,b in zip(out,out[1:]+out[:1]): L=math.hypot(a[0]-b[0],a[1]-b[1]); c=max(1,int(L/.025)); d+=[(a[0]+(b[0]-a[0])*k/c,a[1]+(b[1]-a[1])*k/c) for k in range(c)]
    return d
def band(pr,y0,y1,m,off=.018,n=5): return lathe([(pr.f(y0)-.02,y0)]+[(pr.f(y0+(y1-y0)*k/n)+off*(1 if 0<k<n else .6),y0+(y1-y0)*k/n) for k in range(n+1)]+[(pr.f(y1)-.02,y1)],m,sz=pr.sz)
def line(pr,pts,r,m='line',off=.0): return tube([pr.flat(x,y,off) for x,y in pts],r,m,res=8)

# ------------------------------------------------------------------ shared pieces
def hand(name,s,kind):
    """s=1 right, -1 left; fingers towards +z, thumb on the inside"""
    o=[]
    if kind=='open':
        o=[ell((0,0,0),(.19,.10,.19),'skin'),ell((0,0,-.07),(.13,.11,.14),'skin')]+[tube([(s*x*.7,0,.05),(s*x,.0,.13),(s*x*1.08,-.012,.20)],[.041,.043,.036],'skin') for x in (-.058,.004,.066)]+[ell((s*x*1.08,-.012,.20),(.078,.076,.078),'skin') for x in (-.058,.004,.066)]
        o+=[tube([(-s*.05,0,-.01),(-s*.115,.008,.045),(-s*.14,.015,.10)],[.04,.042,.036],'skin'),ell((-s*.14,.015,.10),(.076,.076,.078),'skin')]
    else:
        o=[ell((0,-.01,0),(.17,.17,.20),'skin'),ell((0,0,-.08),(.13,.12,.13),'skin')]
        for z in (-.045,.025,.09): o.append(tube([(s*.03,.075,z),(s*.095,.04,z+.004),(s*.10,-.035,z+.004),(s*.03,-.08,z)],[.036,.040,.040,.034],'skin'))
        if kind=='thumb': o+=[tube([(-s*.02,.05,.01),(-s*.03,.12,.015),(-s*.045,.195,.0)],[.042,.044,.040],'skin'),ell((-s*.045,.195,0),(.086,.09,.086),'skin')]
        else: o+=[tube([(-s*.06,.02,-.03),(-s*.06,.07,.04),(-s*.01,.092,.09)],[.038,.04,.034],'skin')]
    blob(o,'skin',.0085,7); ring((0,0,-.125),.068,.022,'orange','z'); done(name,1,60)
for s,c in ((1,'R'),(-1,'L')): hand('HandOpen'+c,s,'open'); hand('HandFist'+c,s,'fist')
hand('HandThumbL',-1,'thumb')
blob([ell((0,.085,.07),(.24,.17,.31),'boot'),ell((0,.08,-.04),(.20,.16,.20),'boot'),cyl((0,.07,-.03),(0,.17,-.035),.092,.10,'boot')],'boot',.011,5)
sb=bmesh.new(); bmesh.ops.create_circle(sb,cap_ends=True,segments=48,radius=1)
for v in sb.verts: a,b=v.co.x,v.co.y; v.co=Vector((a*(.122 if b>0 else .104),0,.042+b*(.190 if b>0 else .188)))
r=bmesh.ops.extrude_face_region(sb,geom=sb.faces[:]); [setattr(v.co,'y',.036) for v in r['geom'] if isinstance(v,bmesh.types.BMVert)]
place(sb,F0); finish(sb,'sole',.010); done('Shoe',1,50)
box((0,0,-.15),(.44,.50,.24),'pack',.09); box((0,.0,-.16),(.47,.16,.25),'orange',.05); box((0,.0,-.29),(.20,.34,.05),'packgrey',.02); [box((0,.10-.07*k,-.315),(.14,.025,.02),'black',.006) for k in range(4)]
for s in (-1,1): cyl((s*.235,-.19,-.14),(s*.235,.20,-.14),.075,.075,'packgrey',.03); [ring((s*.235,y,-.14),.077,.013,'black') for y in (-.12,.13)]; cyl((s*.235,.19,-.14),(s*.235,.25,-.14),.035,.03,'black')
tube([(-.10,.22,-.15),(-.09,.31,-.15),(.09,.31,-.15),(.10,.22,-.15)],.022,'black'); done('Pack',1,40)
def stalk(name,L,r,sway,re):
    tube([(0,-.05,0),(sway*.3,L*.5,0),(sway,L,0)],[r*1.25,r,r*.95],'skin'); ell((sway,L+re*.88,-re*.20),(re*2.14,re*2.14,re*2.0),'skin'); done(name,1,60)
stalk('StalkG',.20,.036,0,.140); stalk('StalkS',.27,.034,0,.135)
ell(F0,(2,2,2),'eyewhite',u=40,v=26); done('Eye',1,60)
def lid(name,out):
    bm=bmesh.new(); bmesh.ops.create_uvsphere(bm,u_segments=40,v_segments=26,radius=1)
    for v in bm.verts: v.co=Vector((v.co.x,v.co.z,v.co.y))
    bmesh.ops.delete(bm,geom=[v for v in bm.verts if v.co.y<-.02],context='VERTS'); bmesh.ops.recalc_face_normals(bm,faces=bm.faces)
    o=[]; me=bpy.data.meshes.new('l')
    for v in bm.verts: v.co*=out
    for v in bm.verts: v.co=B(v.co)
    bm.to_mesh(me); bm.free(); ob=bpy.data.objects.new('l',me); bpy.context.collection.objects.link(ob); me.materials.append(mat('skin')); d=ob.modifiers.new('s','SOLIDIFY'); d.thickness=.06; d.offset=0; apply(ob); parts.append(ob); done(name,1,60)
lid('EyeLid',1.055)
ell(F0,(1,1,.34),'black'); ell((.20,.24,.14),(.26,.26,.12),'eyewhite'); done('Pupil',1,60)
text('Z',F0,.30,'zzz',(0,0,8),.035); done('Zed',1,30)
for s in (-1,1): tube([(s*.05,.10,0),(s*.09,.34,0)],[.028,.05],'bang',res=12); ell((s*.036,.02,0),(.07,.07,.06),'bang')
done('Bang',1,50)
for k in range(4): a=k*math.pi/2; c,s=math.cos(a),math.sin(a); g=lambda x,y:(x*c-y*s,x*s+y*c,0); tube([g(.035,.15),g(.05,.05),g(.15,.035)],[.020,.026,.020],'mark',res=10)
done('Anger',1,50)

# ------------------------------------------------------------------ bodies: suit, belt, straps, collar
def collar(pr,y,m='orange'): r=pr.f(y); ring((0,y,0),r+.015,.042,m); ring((0,y-.055,0),r+.028,.020,'strap')
def straps(pr,y0,y1,a=.62,r=.024):
    for s in (-1,1):
        top=pr.y1; R=pr.f(y1)
        P=[pr.p(s*a*.95,y0,.006),pr.p(s*a,(y0*2+y1)/3,.012),pr.p(s*a*1.05,(y0+2*y1)/3,.012),pr.p(s*(a+.1),y1,.016),Vector((s*R*.88,y1+.055,0)),pr.p(s*(math.pi-a),y1,.016),pr.p(s*(math.pi-a),(y0+y1)/2,.012),pr.p(s*(math.pi-a),y0,.006)]
        tube(P,r,'strap',res=10); q=pr.p(s*a,(y0+y1)/2+.03,.022); ell(q,(.066,.05,.05),'orange',(0,math.degrees(s*a),0),16,10)
def belt(pr,y,h=.085,bw=.15):
    band(pr,y-h/2,y+h/2,'strap'); slab(pr,rrect(0,y,bw,h*1.32,.022),'orange',.040); slab(pr,rrect(0,y,bw*.58,h*.66,.012),'bang',.047); [slab(pr,rrect(s*pr.f(y)*.85,y-.005,.075,h*1.15,.02),'strap',.042) for s in (-1,1)]
def seam(pr,y0,y1,x=0): line(pr,[(x,y0+(y1-y0)*k/6) for k in range(7)],.0055,'suitdark',.001)
# green ones
G=Prof(keys((.27,.0),(.29,.13),(.35,.235),(.46,.272),(.62,.262),(.80,.235),(.93,.215)),.27,.93)
def green(extra):
    G.solid('suit'); belt(G,.50); straps(G,.54,.84); collar(G,.925); seam(G,.55,.88); extra(); done('BodyGreen'+('' if extra is plain else extra.__name__),1,50)
def plain(): slab(G,rrect(.045,.72,.085,.17,.018),'orange',.012); slab(G,rrect(.045,.725,.05,.10,.012),'strap',.018)
def Cool(): slab(G,rrect(-.10,.74,.085,.085,.018),'strap',.013); line(G,[(-.125,.75),(-.10,.735),(-.075,.75)],.007,'orange',.014); slab(G,rrect(.06,.74,.05,.20,.015),'orange',.012)
def Rage(): slab(G,rrect(.09,.73,.11,.10,.018),'strap',.013); [slab(G,rrect(.09,.755-.035*k,.075,.014,.006),'orange',.018) for k in range(2)]
green(plain); green(Cool); green(Rage)
# chonko
C=Prof(keys((.16,.0),(.18,.22),(.24,.37),(.36,.455),(.50,.470),(.64,.445),(.76,.405),(.82,.385)),.16,.82,.92)
C.solid('suit'); belt(C,.43,.13,.24); collar(C,.815,'strap'); ring((0,.85,0),.385,.026,'orange'); straps(C,.50,.70,.70,.030); seam(C,.50,.74); slab(C,rrect(.16,.655,.13,.10,.02),'suitdark',.010); slab(C,rrect(.16,.70,.15,.03,.01),'orange',.016); done('BodyChonko',1,50)
# sleepy: a long skirt instead of legs
S=Prof(keys((0,.235),(.03,.262),(.10,.248),(.24,.215),(.42,.200),(.60,.205),(.78,.200),(.94,.185)),0,.94)
S.solid('skin'); band(S,.46,.90,'suit',.020,12); belt(Prof(lambda y:S.f(y)+.018,0,.94),.49,.075,.12); J=Prof(lambda y:S.f(y)+.018,0,.94); straps(J,.53,.84,.66,.021); collar(S,.925,'strap'); seam(J,.53,.86); slab(J,rrect(.055,.72,.06,.09,.014),'orange',.012); done('BodySleepy',1,50)
# bubbles
U=Prof(keys((.09,.0),(.10,.20),(.16,.345),(.27,.425),(.38,.440),(.48,.425),(.54,.405)),.09,.54,.95)
U.solid('suit'); belt(U,.265,.080,.13); collar(U,.535,'orange'); straps(U,.31,.45,.80,.024); slab(U,rrect(.03,.415,.17,.21,.02),'orange',.012); slab(U,rrect(.03,.42,.075,.13,.014),'strap',.020); line(U,[(.012,.445),(.03,.43),(.048,.445)],.006,'orange',.022); seam(U,.31,.50,-.10); done('BodyBubbles',1,50)

# ------------------------------------------------------------------ heads (origin at the neck) and mouths
HG=dome(.272,.45,2.7,.10); HC=dome(.415,.64,2.25,.06); HS=dome(.196,.70,6.5); HU=dome(.415,.54,2.5,.05)
HG.solid('skin'); done('HeadGreen',1,60)
HC.solid('skin'); done('HeadChonko',1,60)
HS.solid('skin'); done('HeadSleepy',1,60)
HU.solid('skin'); done('HeadBubbles',1,60)
tube([(0,-.03,0),(-.005,.06,0),(.01,.13,0),(.055,.165,.01),(.10,.150,.02)],[.05,.038,.034,.036,.045],'skin'); ell((.105,.142,.02),(.125,.115,.115),'skin'); done('Antenna',1,60)
def shades(pr,y,w,h,name,sk=.0):
    for s in (-1,1): slab(pr,rrect(s*w*.265,y,w*.50,h,h*.30,6,-s*-.05+sk*0),'black',.050,.012,6); slab(pr,rrect(s*w*.265,y-.002,w*.42,h*.74,h*.24,6,s*.05),'lens',.057,.03,6); slab(pr,rrect(s*w*.265-w*.07,y+h*.17,w*.13,h*.10,h*.045,4,s*.05),'packgrey',.0585,.05,3)
    slab(pr,rrect(0,y+h*.16,w*.14,h*.24,.01),'black',.046,.012); slab(pr,rrect(0,y+h*.40,w*.98,h*.17,h*.07),'black',.054,.012)
    for s in (-1,1): r=pr.f(y); tube([pr.flat(s*w*.49,y+h*.30,.035),pr.p(s*1.45,y+h*.26,.024),pr.p(s*1.95,y+h*.10,.010)],h*.085,'black',res=10)
    done(name,1,45)
shades(HU,.285,.66,.205,'ShadesBubbles'); shades(HG,.225,.46,.150,'ShadesSandy')
def smile(w,top,h,sag=.25,n=22):
    """open laughing mouth: slightly sagging upper lip, deep round lower one"""
    up=[(-w+2*w*k/n,top-sag*h*(1-(2*k/n-1)**2)) for k in range(n+1)]; lo=[(w*math.cos(a),top-h*math.sin(a)**.8) for a in [math.pi*k/n for k in range(1,n)]]
    return up+lo
def laugh(pr,name,cx,top,w,h,sag=.22,teeth=False,tongue=True):
    P=[(cx+x,y) for x,y in smile(w,top,h,sag)]; slab(pr,[(cx+(x-cx)*1.07,top-h*.45+(y-top+h*.45)*1.09) for x,y in P],'line',.004,-.02); slab(pr,P,'mouth',.0075,-.02)
    if tongue: slab(pr,[(cx+w*.05+w*.56*math.cos(a),top-h*.72+h*.20*math.sin(a)) for a in [k*math.tau/24 for k in range(24)]],'tongue',.013,-.02)
    if teeth: slab(pr,rrect(cx,top-h*(sag+.10),w*1.05,h*.17,h*.06),'tooth',.012,-.02)
    done(name,1,50)
def curve(pr,name,pts,r=.0095,ends=True,fang=None):
    line(pr,pts,r)
    if ends: [ell(pr.flat(x,y,.0),(r*2.7,r*2.7,r*2.2),'line',F0,12,8) for x,y in (pts[0],pts[-1])]
    if fang: x,y,l=fang; slab(pr,[(x-.017,y),(x+.017,y),(x+.002,y+l)],'tooth',.013,-.01,3)
    done(name,1,50)
arc=lambda w,y,d,cx=0,t=0:[(cx+w*(k/6-1),y+d*((k/6-1)**2)+t*(k/6-1)) for k in range(13)]
laugh(HG,'Mouth_Blinky_0',0,.285,.118,.150); laugh(HG,'Mouth_Blinky_1',0,.300,.128,.185,.16)
curve(HG,'Mouth_Sandy_0',arc(.075,.080,.022,.01,.012)); laugh(HG,'Mouth_Sandy_1',.01,.118,.085,.070,.18,True,False)
curve(HG,'Mouth_Rage_0',[(-.125,.150),(-.09,.185),(-.04,.196),(.01,.180),(.05,.188),(.095,.205),(.13,.190)],.0105,True,(.055,.190,-.042))
P=[(x,.40-y) for x,y in smile(.125,.20,.125,.10)]
slab(HG,[(x*1.08,.137+(y-.262)*1.10+.125-.0) for x,y in P],'line',.004,-.02); slab(HG,P,'mouth',.0075,-.02); [slab(HG,[(x-.018,yy),(x+.018,yy),(x,yy+l)],'tooth',.013,-.01,3) for x,yy,l in ((-.07,.285,-.045),(.07,.285,-.045),(-.035,.21,.035),(.035,.21,.035))]; done('Mouth_Rage_1',1,50)
curve(HC,'Mouth_Chonko_0',arc(.165,.165,.038),.0105); laugh(HC,'Mouth_Chonko_1',0,.225,.155,.150)
laugh(HS,'Mouth_Sleepy_0',.03,.315,.058,.060,.14); laugh(HS,'Mouth_Sleepy_1',0,.340,.062,.125,-.45)
curve(HU,'Mouth_Bubbles_0',arc(.085,.120,.028,.0,.010)); laugh(HU,'Mouth_Bubbles_1',0,.165,.088,.085)

# ------------------------------------------------------------------ props the mascots pose with, and the menu backdrop
COL.update(wood=(.55,.34,.20), wooddark=(.38,.23,.14), white=(.95,.92,.87), flag=(.98,.42,.08))
Z=lambda z,x=0,y=0:(x,y,z)
cyl(Z(-.30),Z(.10),.052,.052,'packgrey'); cyl(Z(.08),Z(.34),.075,.080,'orange'); [ring(Z(z),.078,.016,'black','z') for z in (.08,.21,.34)]
cyl(Z(.34),Z(.46),.070,.095,'black'); cyl(Z(.46),Z(.80),.095,.235,'pack'); cyl(Z(.80),Z(.90),.235,.245,'pack'); ring(Z(.90),.222,.034,'pack','z'); cyl(Z(.895),Z(.903),.205,.205,'black',.001); ring(Z(.895),.15,.012,'packgrey','z')
cyl((0,-.13,0),(0,-.02,0),.030,.034,'strap'); cyl((0,-.13,.26),(0,-.05,.26),.028,.030,'strap'); box((0,.075,-.08),(.05,.05,.20),'strap',.015); done('Cannon',1,50)
box((0,.01,.06),(.10,.12,.36),'packgrey',.03); cyl((0,.02,.22),(0,-.02,.46),.045,.050,'pack'); cyl((0,-.02,.45),(0,-.13,.60),.055,.060,'black'); ring((0,-.02,.45),.052,.013,'packgrey','z'); cyl((0,.01,-.12),(0,.01,-.24),.042,.034,'pack'); box((0,-.10,-.02),(.055,.13,.07),'pack',.02,(12,0,0)); cyl((0,.09,-.03),(0,.09,.17),.030,.030,'black'); box((0,.02,.06),(.108,.035,.20),'orange',.012); done('Blaster',1,50)
cyl((0,0,0),(0,5.2,0),.06,.045,'pack'); ell((0,5.25,0),(.17,.17,.17),'flag')
bm=bmesh.new(); g=[[bm.verts.new((.05+u*1.75/16,5.0-v*1.05/8-.05*math.sin(u*.45)*u/16,.10*math.sin(u*.62+v*.12)*(u/16)**.5)) for v in range(9)] for u in range(17)]
for u in range(16):
    for v in range(8): bm.faces.new((g[u][v],g[u+1][v],g[u+1][v+1],g[u][v+1]))
place(bm,F0); fo=finish(bm,'flag'); d=fo.modifiers.new('s','SOLIDIFY'); d.thickness=.03; apply(fo)
fw=lambda x,y,s:(x,y-.05*math.sin((x-.05)/1.75*16*.45)*(x-.05)/1.75,.10*math.sin((x-.05)/1.75*16*.62+(5-y)/1.05*8*.12)*((x-.05)/1.75)**.5+s*.035)
for s in (-1,1): tube([fw(.62+x,4.30+y,s) for x,y in ((0,.0),(-.02,.22),(.08,.42),(.30,.46),(.46,.34),(.50,.16))],.042,'white'); tube([fw(.62+x,4.30+y,s) for x,y in ((.34,.12),(.50,.17),(.68,.10))],.055,'white')
done('Flag',1,50)
for k,(m,a,b) in enumerate((('white',0,.34),('flag',.34,.66),('white',.66,1))):
    n=14; lathe([(1.05*math.sin(math.pi*min(1,max(0,(a+(b-a)*i/n))))**.62,-2.3+4.6*(a+(b-a)*i/n)) for i in range(n+1)],m,res=40)
for o in parts:
    for v in o.data.vertices: q=v.co.copy(); u=(-q.x,q.z,-q.y); v.co=B((u[1],-u[0],u[2]))
    o.data.update()
for e in ((0,1),(1,0),(0,-1),(-1,0)): box((-1.95,e[0]*.75,e[1]*.75),(.75,.9 if e[0] else .07,.9 if e[1] else .07),'flag',.03)
box((.1,-1.22,0),(1.25,.36,.46),'pack',.10); box((.1,-1.16,0),(1.1,.13,.48),'packgrey',.02); [cyl((x,-1.05,0),(x,-.8,0),.04,.04,'pack') for x in (-.3,.5)]; done('Blimp',1,50)
for x in (-1,1):
    for z in (-1,1): cyl((x*1.25,0,z*1.25),(x*.85,4.2,z*.85),.10,.09,'wood')
for y in (1.0,2.4):
    k=1.25-.4*y/4.2
    for s in (-1,1): cyl((-k,y,s*k),(k,y+1.1,s*(k-.1)),.05,.05,'wooddark'); cyl((s*k,y+1.1,-(k-.1)),(s*(k),y,k),.05,.05,'wooddark')
box((0,4.25,0),(2.5,.16,2.5),'wood',.03)
for x in (-1,1):
    for z in (-1,1): cyl((x*1.1,4.3,z*1.1),(x*1.1,6.1,z*1.1),.07,.07,'wood')
for s in (-1,1): [box((0,y,s*1.12),(2.3,.10,.06),'wooddark',.02) for y in (4.75,5.1)]; [box((s*1.12,y,0),(.06,.10,2.3),'wooddark',.02) for y in (4.75,5.1)]
bm=bmesh.new(); bmesh.ops.create_cone(bm,cap_ends=True,segments=4,radius1=2.1,radius2=.12,depth=1.15)
for v in bm.verts: a=math.pi/4; x,y=v.co.x,v.co.y; v.co=Vector((x*math.cos(a)-y*math.sin(a),v.co.z+6.6,x*math.sin(a)+y*math.cos(a)))
place(bm,F0); finish(bm,'flag',.05); done('Watchtower',1,40)
for i in range(3): box((i*1.7-1.7,.48,0),(.24,1.05,.24),'wood',.05,(0,0,(3,-2,4)[i])); box((i*1.7-1.7,1.0,0),(.29,.08,.29),'wooddark',.03)
for y,t in ((.38,2),(.75,-2)): box((0,y,-.12),(3.9,.17,.09),'wood',.03,(0,0,t))
done('Fence',1,40)

GLOSS=dict(eyewhite=.88,black=.72,lens=.94,skin=.42,boot=.4,orange=.4,steel=.7,pack=.4,packgrey=.5,tongue=.6,tooth=.7,mark=.4)
with open(OUT+'/cast.txt','w') as f:
    for n in mats: f.write('%s %g %g %g %g %g - %g\n'%(n,*COL[n],GLOSS.get(n,.18),0,{'mark':.6,'bang':.25}.get(n,0)))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=OUT+'/cast.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,mesh_smooth_type='FACE',use_tspace=False,add_leaf_bones=False)
print('TRIS',sum(len(o.data.polygons) for o in bpy.data.objects))
if '--shots' in sys.argv:
    O=bpy.data.objects
    for o in list(O): o.location=(0,0,-500)
    dye={}
    def skin(c):
        if c not in dye: m=mat('skin').copy(); m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(*[q**2.2 for q in c],1); m.name='d'; dye[c]=m
        return dye[c]
    def put(n,p,c,s=(1,1,1),e=F0):
        o=O[n].copy(); o.data=o.data.copy(); bpy.context.collection.objects.link(o); s=s if isinstance(s,tuple) else (s,)*3
        o.scale=(s[0],s[2],s[1]); R=rotm(e); o.location=B(p); M=Matrix(((-1,0,0),(0,0,-1),(0,1,0))); o.rotation_euler=(M@R@M.inverted()).to_euler()
        for sl in o.data.materials: pass
        for i,m in enumerate(o.data.materials):
            if m.name=='skin': o.data.materials[i]=skin(c)
    green_,purple,yellow,blue=(.52,.78,.10),(.50,.25,.76),(1,.62,.05),(.13,.52,.88)
    def eye(p,r,c,lidrot,roll=0,look=(0,0)): put('Eye',p,c,r); put('EyeLid',p,c,r,(lidrot,0,roll)); d=Vector((look[0],look[1],1)).normalized(); put('Pupil',tuple(Vector(p)+d*r*.93),c,r*.88)
    def limbs(x,c,sh,hx,hy,hip,shoe=True):
        for s in (-1,1):
            a=(x+s*sh[0],sh[1],0); h=(x+s*hx,hy,.12); m=((a[0]+h[0])/2+s*.05,(a[1]+h[1])/2,0)
            tube([a,m],[.085,.075],'suit'); parts.clear(); tube([m,h],[.062,.055],'orange'); parts.clear(); put('HandOpen'+'LR'[s>0],h,c,.9,(60,0,0))
            if shoe: tube([(x+s*hip[0],hip[1]+.08,0),(x+s*hip[0]*1.08,.14,0)],[.105,.095],'suit'); parts.clear(); put('Shoe',(x+s*hip[0]*1.1,0,.02),c,1,(0,s*14,0))
    D=1.55
    for i,(b,h,mo) in enumerate((('BodyGreen','HeadGreen','Mouth_Blinky_0'),('BodyChonko','HeadChonko','Mouth_Chonko_0'),('BodySleepy','HeadSleepy','Mouth_Sleepy_0'),('BodyBubbles','HeadBubbles','Mouth_Bubbles_0'),('BodyGreenCool','HeadGreen','Mouth_Sandy_0'),('BodyGreenRage','HeadGreen','Mouth_Rage_0'))):
        x=i*D; c=(green_,purple,yellow,blue,green_,green_)[i]; ny=(.93,.84,.93,.53,.93,.93)[i]
        put(b,(x,0,0),c); put(h,(x,ny,0),c); put(mo,(x,ny,0),c); put('Pack',(x,(.68,.62,.70,.36,.68,.68)[i],-(.20,.36,.16,.33,.20,.20)[i]),c,(.95,1.05,.8,.9,.95,.95)[i])
        if i in (0,4,5):
            for s,t in ((-1,4),(1,26)):
                R=rotm((0,0,-t)); base=Vector((x+s*.12,ny+.40,0)); put('StalkG',tuple(base),c,1,(0,0,-t)); eye(tuple(base+R@Vector((0,.20+.123,0))+Vector((0,0,.02))),.135,c,-78 if i<5 else -18,(0 if i<5 else -s*20))
        if i==1: eye((x,ny+.37,.255),.165,c,-22); put('Antenna',(x-.02,ny+.62,0),c)
        if i==2:
            for s,t in ((-1,-7),(1,22)): R=rotm((0,0,-t)); base=Vector((x+s*.08,ny+.66,0)); put('StalkS',tuple(base),c,1,(0,0,-t)); eye(tuple(base+R@Vector((0,.27+.119,0))+Vector((0,0,.02))),.13,c,-6,0,(0,-.12))
        if i==3: put('ShadesBubbles',(x,ny,0),c)
        if i==4: put('ShadesSandy',(x,ny,0),c)
        if i==5: put('Anger',(x+.42,1.75,.1),c,1.0)
        limbs(x,c,((.22,.80),(.40,.70),(.20,.80),(.42,.42),(.22,.80),(.22,.80))[i],(.42,.66,.36,.64,.42,.42)[i],(.52,.45,.55,.28,.52,.52)[i],((.13,.30),(.24,.18),(0,0),(.20,.08),(.13,.30),(.13,.30))[i],i!=2)
    for k,n in enumerate(('HandOpenR','HandFistR','HandThumbL','HandOpenL','Shoe','Cannon','Zed','Bang','Mouth_Rage_1','Mouth_Blinky_1','Mouth_Chonko_1','Mouth_Sleepy_1','Mouth_Bubbles_1','Mouth_Sandy_1')): put(n,(k*.55,-1.2,0),green_,1,(0,30 if k<6 else 0,0))
    sc=bpy.context.scene; w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.75,.72,.68,1); w.node_tree.nodes['Background'].inputs[1].default_value=.75
    l=bpy.data.lights.new('s','SUN'); l.energy=3.4; l.angle=.15; lo=bpy.data.objects.new('s',l); lo.rotation_euler=(math.radians(48),0,math.radians(150)); bpy.context.collection.objects.link(lo)
    cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); bpy.context.collection.objects.link(co); sc.camera=co; sc.render.engine='BLENDER_EEVEE'; sc.view_settings.view_transform='Standard'
    def shot(n,p,t,lens,w,h):
        co.location=B(p); co.rotation_euler=(B(t)-B(p)).to_track_quat('-Z','Y').to_euler(); cam.lens=lens; sc.render.resolution_x=w; sc.render.resolution_y=h; sc.render.filepath=OUT+'/'+n; bpy.ops.render.render(write_still=True)
    X=D*2.5; shot('c_front.png',(X,1.4,11),(X,.98,0),40,1900,560); shot('c_side.png',(X+7,2.0,-8),(X,.95,0),40,1900,560); [put(n,(k*4.2-6,-9,0),green_,1,(0,20,0)) for k,n in enumerate(('Flag','Blimp','Watchtower','Fence'))]; put('Cannon',(12,-7,0),green_,2.4,(0,60,0)); put('Blaster',(14,-7,0),green_,3,(0,60,0)); put('Shoe',(12,-9,0),green_,4,(0,40,0)); shot('c_props.png',(3,-5,24),(3.5,-6,0),40,1700,800); shot('c_parts.png',(3.6,-1.0,9),(3.6,-1.15,0),40,1700,330)

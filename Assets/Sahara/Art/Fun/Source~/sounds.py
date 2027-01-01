# Makes every sound of the game from scratch (numpy only, nothing sampled or downloaded).
# python sounds.py <output folder>
import numpy as np, wave, sys, os
R=44100; OUT=sys.argv[1]; os.makedirs(OUT,exist_ok=True); rng=np.random.default_rng(7); TAU=2*np.pi; made={}
def t(s): return np.arange(int(s*R))/R
def noise(s): return rng.standard_normal(int(s*R))
def band(x,lo=0,hi=20000,soft=.35):
    "smooth band-pass in the frequency domain (wraps around, so loops stay loops)"
    f=np.fft.rfftfreq(len(x),1/R)+1e-9; g=1/(1+(lo/f)**(2/soft)) if lo else 1.0; return np.fft.irfft(np.fft.rfft(x)*g/(1+(f/hi)**(2/soft)),len(x))
def tilt(x,p):
    f=np.fft.rfftfreq(len(x),1/R); f[0]=f[1]; return np.fft.irfft(np.fft.rfft(x)*(f/1000)**p,len(x))
def norm(x,p=.9): return x/(np.max(np.abs(x))+1e-9)*p
def env(s,a,d,curve=5): x=t(s); return np.minimum(1,x/max(a,1e-4))*np.exp(-np.maximum(0,x-a)*curve/d)
def phase(f): return np.cumsum(f)/R*TAU
def sweep(s,a,b,p=1): return a*(b/a)**((t(s)/s)**p)
def saw(ph,n=14,roll=1): return sum(np.sin(k*ph)/k**roll for k in range(1,n+1))
def sat(x,k=2): return np.tanh(x*k)/np.tanh(k)
def mix(*parts):
    n=max(int(at*R)+len(x) for at,x in parts); y=np.zeros(n)
    for at,x in parts: i=int(at*R); y[i:i+len(x)]+=x
    return y
def fade(x,a=.0004,b=.02):
    x=x.copy(); i,j=int(a*R),int(b*R); x[:i]*=np.linspace(0,1,i); x[-j:]*=np.linspace(1,0,j); return x
def room(x,s=.5,wet=.22,dark=4200):
    ir=band(noise(s)*np.exp(-t(s)*6/s),180,dark); ir/=np.sqrt(np.sum(ir**2)); n=len(x)+len(ir); return np.concatenate([x,np.zeros(len(ir))])+wet*np.fft.irfft(np.fft.rfft(x,n)*np.fft.rfft(ir,n),n)
def save(n,x,peak=.9,loop=False):
    x=norm(np.asarray(x,float),peak)
    if not loop: x=fade(x)
    made[n]=len(x)/R
    with wave.open(f'{OUT}/{n}.wav','wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(R); w.writeframes((x*32767).astype('<i2').tobytes())
def cyc(s,f): return round(f*s)/s        # nearest frequency that fits a loop exactly
def lfo(s,f,ph=0): return np.sin(TAU*cyc(s,f)*t(s)+ph)
def grains(s,rate,lo,hi,d,loop=False):
    "many tiny clicks: sand grains"
    n=int(s*R); y=np.zeros(n+R)
    for i in rng.integers(0,n,int(rate*s)): L=int(d*R*rng.uniform(.4,1.4)); g=rng.standard_normal(L)*np.exp(-np.arange(L)/L*6)*rng.uniform(.1,1)**2; y[i:i+L]+=g
    if loop: y[:R]+=y[n:n+R]
    return band(y[:n],lo,hi)
def tone(f,s,d,parts=((1,1),(2,.4),(3,.18)),a=.004): x=t(s); return sum(g*np.sin(TAU*f*k*x)*np.exp(-x*5/d*(1+.35*(k-1))) for k,g in parts)*np.minimum(1,x/a)
def bell(f,s=1.2): return tone(f,s,s,((1,1),(2.76,.45),(5.4,.22),(8.9,.08)),.002)
def pluck(f,s=.7,bright=.5,damp=.996):
    "plucked string (Karplus-Strong)"
    n=int(R/f); b=band(rng.standard_normal(n),0,1500+9000*bright); y=np.zeros(int(s*R)); y[:n]=b
    for i in range(n,len(y),n-1):
        j=min(len(y),i+n-1); seg=y[i-n:j-n+1]; y[i:j]=damp*.5*(seg[:-1]+seg[1:]) if len(seg)>j-i else 0
    return y
NOTE={'C':0,'D':2,'E':4,'F':5,'G':7,'A':9,'B':11}
def hz(n): return 440*2**((NOTE[n[0]]+(1 if '#' in n else -1 if 'b' in n else 0)+12*(int(n[-1])-4)-9)/12)
def voice(f0,vowels,s,breath=.05,rough=0):
    "a throat: glottal pulses through moving formants. vowels = list of (f1,f2,f3)"
    n=int(s*R); f=np.interp(np.linspace(0,1,n),np.linspace(0,1,len(f0)),f0)*(1+.012*np.sin(TAU*5.5*t(s)))
    if rough: f=f*(1+rough*band(noise(s),0,60)/.1*.1)
    src=saw(phase(f),40,1.1)+breath*8*noise(s)*.12; y=np.zeros(n); B=1024; win=np.hanning(B); src=np.concatenate([src,np.zeros(B)]); y=np.zeros(n+B); fr=np.fft.rfftfreq(B,1/R); V=np.array(vowels,float)
    for i in range(0,n,B//4):
        q=i/n*(len(V)-1); k=min(int(q),len(V)-2) if len(V)>1 else 0; F=V[k]*(1-(q-k))+V[k+1]*(q-k) if len(V)>1 else V[0]
        g=sum(a/(1+((fr-c)/w)**2) for c,w,a in zip(F,(70,100,150),(1,.7,.35)))+.02; y[i:i+B]+=np.fft.irfft(np.fft.rfft(src[i:i+B]*win)*g,B)*win
    return y[:n]
AH,OH,EE,UH,EH,OO=(760,1250,2600),(480,900,2500),(300,2300,3000),(600,1100,2400),(560,1850,2550),(320,800,2300)

# ---------------------------------------------------------------- surroundings
s=16; w=tilt(noise(s),-.75); g=.55+.25*lfo(s,.13)+.2*lfo(s,.31,1.3); hiss=band(noise(s),900,5200)*(.35+.3*lfo(s,.19,2)+.2*lfo(s,.44))**2
save('wind',band(w,60,620)*g/np.std(band(w,60,620))+hiss*.55/np.std(hiss),.7,True)
s=8; y=band(noise(s),1800,6000)*.02
for k in range(26): p=.12*(1+.0*k); y+=np.roll(np.pad(np.sin(TAU*(4300+60*(k%3))*t(.05))*np.hanning(len(t(.05))),(0,len(y)-len(t(.05)))),int((k*8/26)*R))*(.5 if k%13<9 else 0)
save('crickets',y,.35,True)
def loopmotor(name,s,f,buzz,hum,air,wob=0,rattle=0):
    ph=phase(cyc(s,f)*(1+wob*lfo(s,7)/50*0+0)*np.ones(int(s*R))); y=hum*saw(ph,18,.9)*(1+.10*lfo(s,cyc(s,f/9)))+buzz*np.sin(TAU*cyc(s,f*7.3)*t(s)+.6*lfo(s,11))
    a=band(noise(s),*air); y=y/np.std(y)+a/np.std(a)*.95; y*=1+wob*lfo(s,5.5)
    if rattle: q=grains(s,rattle,1500,9000,.006,True); y+=q/np.std(q)*.5
    save(name,sat(y*.33,1.3),.7,True)
loopmotor('motor_small',2,232,.35,.5,(900,7000),.04)
loopmotor('motor_grandma',2,118,.25,.9,(350,4200),.05,60)
loopmotor('motor_blower',2,86,.2,.8,(220,3600),.10)
loopmotor('motor_beast',2,58,.15,1.1,(140,2600),.16)
s=2; x=t(s); y=sum(np.sin(TAU*cyc(s,f)*x+2*lfo(s,m))*g for f,m,g in ((110,3,.8),(165,4.5,.6),(277,6,.4),(554,8,.25))); y=y/np.std(y)+.5*band(noise(s),1500,8000)/1; save('motor_magic',sat(y*.3),.65,True)
s=2; y=grains(s,900,1200,11000,.004,True); y+=.5*grains(s,260,500,5000,.012,True); save('suck_sand',y,.6,True)
def engine(name,f,cyl,rough,noi,lo,hi):
    s=2; f=cyc(s,f); x=t(s); fire=np.zeros(len(x))
    for k in range(int(f*s)): i=int(k/f*R); L=int(.05*R); a=1+(.35 if k%cyl==0 else -.1*(k%2)); L=min(L,len(x)); g=np.exp(-np.arange(L)/R*70)*np.sin(TAU*f*1.7*np.arange(L)/R)*a; idx=(i+np.arange(L))%len(x); fire[idx]+=g
    n_=band(noise(s),lo,hi)*(1+.5*np.sin(TAU*f*x)); save(name,sat(fire/np.std(fire)*.5+n_/np.std(n_)*noi,1.4+rough),.7,True)
engine('engine_trolley',46,2,.6,.16,400,3000); engine('engine_harvester',25,4,1.2,.22,120,1600); engine('engine_mole',34,3,.9,.26,200,2400)
s=4; x=t(s); y=np.sin(phase(cyc(s,210)+18*lfo(s,3)))+.6*np.sin(phase(cyc(s,315)+26*lfo(s,4)))+.35*np.sin(phase(cyc(s,633)+40*lfo(s,6)))+.4*np.sin(TAU*cyc(s,55)*x); save('engine_ufo',y*(1+.25*lfo(s,7)),.6,True)
s=2; y=band(noise(s),150,1800); z=band(noise(s),2000,9000); save('jet',sat(y/np.std(y)*.8+z/np.std(z)*.35+.3*np.sin(TAU*cyc(s,1480)*t(s)),1.4),.65,True)
s=2; x=t(s); y=sum(np.sin(TAU*cyc(s,f)*x+1.6*np.sin(TAU*cyc(s,8)*x)) for f in (440,554,659,880))*(1+.4*lfo(s,16)); save('beam',y,.45,True)
s=2; y=.6*band(noise(s),90,900)*(1+.6*np.sign(lfo(s,9))*.5); q=grains(s,340,900,7000,.007,True); y=y/np.std(y)+q/np.std(q)*.8; save('conveyor',y,.6,True)
s=2; y=band(noise(s),300,2600)*(1+.8*lfo(s,14)); save('ball_roll',y/np.std(y)+.5*np.sin(TAU*cyc(s,410)*t(s))*(1+lfo(s,14)),.5,True)
s=2; y=saw(TAU*cyc(s,40)*t(s),12,.8)*(1+.4*lfo(s,12))+band(noise(s),200,1500)*1.2; save('door_motor',y,.5,True)

# ---------------------------------------------------------------- feet
for i in range(4):
    s=.22; y=band(noise(s),700,5200)*env(s,.03,.13)+.8*grains(s,900,1500,9000,.004)*env(s,.05,.16)*3+.9*np.sin(phase(sweep(s,95,55)))*env(s,.005,.05); save(f'step_sand{i+1}',y,.55)
    s=.13; y=band(noise(s),250+40*i,2600)*env(s,.002,.03)+1.2*np.sin(phase(sweep(s,190-12*i,90)))*env(s,.001,.035); save(f'step_hard{i+1}',y,.6)
    s=.16; y=tone(620+70*i,s,.06,((1,1),(2.4,.5),(4.1,.2)),.001)*.5+band(noise(s),900,6000)*env(s,.001,.018)+.7*np.sin(phase(sweep(s,170,90)))*env(s,.001,.03); save(f'step_tile{i+1}',room(y,.18,.25),.5)
s=.28; save('jump',.6*np.sin(phase(sweep(s,210,520,.7)))*env(s,.01,.2)+band(noise(s),500,3000)*env(s,.02,.1)*.7,.5)
s=.35; save('land',np.sin(phase(sweep(s,130,42)))*env(s,.002,.13)*1.3+band(noise(s),400,4000)*env(s,.004,.12)+grains(s,1200,1500,8000,.004)*env(s,.03,.25)*2,.7)

# ---------------------------------------------------------------- sand and hands
for i in range(3):
    s=.36; y=band(noise(s),600+150*i,5200)*np.sin(np.pi*np.clip(t(s)/.26,0,1))**1.5+grains(s,1800,1600,10000,.004)*env(s,.09,.25)*2.4; save(f'scoop{i+1}',y,.7)
    s=.42; y=grains(s,3800,900,8500,.005)*np.sin(np.pi*t(s)/s)+.35*band(noise(s),300,2600)*np.sin(np.pi*t(s)/s); save(f'pour{i+1}',y,.6)
s=.5; save('full',mix((0,sat(np.sin(phase(sweep(.16,300,250))),3)*env(.16,.004,.3)),(.17,sat(np.sin(phase(sweep(.30,235,150))),3)*env(.30,.004,.35))),.45)
s=.45; save('swell',np.sin(phase(sweep(s,120,340,1.4)))*np.sin(np.pi*t(s)/s)+.4*band(noise(s),900,2500)*np.sin(np.pi*t(s)/s),.5)

# ---------------------------------------------------------------- buttons and money
save('click',mix((0,tone(1250,.06,.03)+band(noise(.06),1500,8000)*env(.06,.0005,.008)*.6),(.028,tone(1850,.07,.035)*.7)),.5)
save('hover',tone(980,.05,.022),.18); save('open',mix((0,tone(523,.18,.14)),(.06,tone(784,.22,.18)),(.12,tone(1046,.3,.25))),.45); save('close',mix((0,tone(784,.16,.12)),(.07,tone(523,.24,.18))),.42)
save('deny',mix((0,sat(saw(TAU*155*t(.12),8),1.5)*env(.12,.003,.3)),(.14,sat(saw(TAU*116*t(.22),8),1.5)*env(.22,.003,.3))),.4)
def coin(f): return tone(f,.35,.22,((1,1),(2.01,.5),(3.93,.35),(5.7,.2)),.001)
save('cash1',mix((0,coin(1960)),(.07,coin(2610)*.8)),.45); save('cash2',mix((0,coin(1760)),(.06,coin(2350)),(.12,coin(3130)*.8)),.45)
drawer=band(noise(.16),500,5000)*env(.16,.05,.08)+np.sin(phase(sweep(.16,240,140)))*env(.16,.09,.05)
save('buy',room(mix((0,drawer),(.10,bell(2093,.9)*.8),(.10,bell(2637,.9)*.6),(.22,coin(2350)*.6),(.29,coin(2960)*.6)),.4,.18),.65)
save('bigbuy',room(mix((0,drawer),*[(.08+.09*i,tone(hz(n),.6,.45,((1,1),(2,.5),(3,.3),(4,.15)))) for i,n in enumerate(('C4','E4','G4','C5','E5','G5'))],(.62,bell(2093,1.4)*.7),(.62,tone(hz('C5'),1.2,1.0))),.7,.25),.7)
save('radio',mix((0,band(noise(.10),1200,3800)*.5*env(.1,.01,.3)),(.05,sat(np.sin(TAU*880*t(.09)),2)*np.hanning(len(t(.09)))*.8),(.17,sat(np.sin(TAU*1175*t(.12)),2)*np.hanning(len(t(.12)))*.8),(.30,band(noise(.08),1200,3800)*.35*env(.08,.01,.2))),.32)

# ---------------------------------------------------------------- finds and museum
save('sparkle',room(mix(*[(.055*i,bell(f,.6)*(.5+.08*i)) for i,f in enumerate((1568,1976,2349,2960,3951))]),.6,.3,8000),.4)
save('pickup',mix((0,np.sin(phase(sweep(.09,480,900)))*env(.09,.004,.2)),(.07,tone(1318,.12,.09)),(.13,tone(1976,.3,.2))),.5)
save('museum',room(mix((0,np.sin(phase(sweep(.12,180,90)))*env(.12,.001,.04)*1.4),(.0,band(noise(.05),800,5000)*env(.05,.001,.01)),*[(.16+.10*i,tone(hz(n),.7,.6,((1,1),(2,.6),(3,.4),(4,.25),(5,.12)),.012)) for i,n in enumerate(('G4','C5','E5','G5'))]),.9,.3),.6)
def brass(f,s): x=t(s); return saw(TAU*f*x+.05*np.sin(TAU*5*x),10,1.0+0)*np.minimum(1,x/.035)*np.minimum(1,(s-x)/.08)
fan=[(0,'G4',.16),(.17,'G4',.16),(.34,'G4',.16),(.51,'C5',.5),(1.02,'G4',.3),(1.34,'C5',.22),(1.58,'E5',.22),(1.82,'G5',1.6)]
save('fanfare',room(mix(*[(a,brass(hz(n),d)) for a,n,d in fan],*[(a,.6*brass(hz(n)/2,d)) for a,n,d in fan],(1.82,.6*brass(hz('E5'),1.6)),(1.82,.6*brass(hz('C5'),1.6)),*[(1.82+.06*i,band(noise(.05),1500,7000)*(.2+.06*i)*env(.05,.001,.02)) for i in range(8)],(2.3,band(noise(1.4),3000,12000)*env(1.4,.002,1.0)*.8)),1.2,.3),.75)
save('finale',room(mix(*[(a*1.25,brass(hz(n),d*1.25)) for a,n,d in fan],*[(2.3+b*.55,g*brass(hz(n),.52 if b<7 else 2.6)) for b,ns in enumerate((('C5','E5','G5'),('F4','A4','C5','F5'),('G4','B4','D5','G5'),('C5','E5','G5'),('A4','C5','E5','A5'),('F4','A4','C5','F5'),('G4','B4','D5','G5'),('C4','C5','E5','G5','C6'))) for n,g in zip(ns,(.6,.6,.6,.7,.7))],*[(2.3+b*.55,np.sin(phase(sweep(.5,110,48)))*env(.5,.002,.3)*2) for b in range(8)],(6.15,band(noise(2.4),2500,12000)*env(2.4,.002,1.9)*1.4)),1.8,.32),.8)
sq=lambda a,b,s: (np.sin(phase(sweep(s,a,b,.6)))+.35*np.sin(2*phase(sweep(s,a,b,.6)))+.2*band(noise(s),2000,6000))*np.sin(np.pi*t(s)/s)**.6
save('squeak1',mix((0,sq(900,1750,.13)),(.17,sq(1500,850,.15))),.5); save('squeak2',mix((0,sq(1050,2100,.11)),(.13,sq(1900,1000,.16))),.5)

# ---------------------------------------------------------------- what stands in the desert
for i in range(2):
    s=.9; y=np.zeros(int(s*R))
    for k in range(9): a=.02*k+rng.uniform(0,.05)+(.25 if k>5 else 0); f=rng.uniform(140,520); L=.2; j=int(a*R); q=tone(f,L,.06,((1,1),(1.7,.6),(2.9,.4)),.001)+band(noise(L),300,4500)*env(L,.001,.05)*1.2; y[j:j+len(q)]+=q*rng.uniform(.4,1)
    save(f'rock{i+1}',room(y+np.sin(phase(sweep(s,110,38)))*env(s,.002,.2),.4,.2),.75)
save('cactus1',voice([420,760,900,820,600],[OH,AH,AH,EH],.75,.08),.6); save('cactus2',voice([520,980,700,1000,640],[UH,AH,EH,AH],.7,.08),.6)
save('grass',band(noise(.2),1500,8000)*env(.2,.03,.1)+tone(700,.2,.06)*.4,.4)
sneeze=mix((0,voice([190,230,300],[AH,EH],.55,.25)*.7),(.62,voice([330,200],[EE,UH],.16,.6)),(.64,band(noise(.6),900,7000)*env(.6,.004,.35)*2.2),(.66,np.sin(phase(sweep(.5,120,45)))*env(.5,.003,.25)*2))
save('sneeze',room(sneeze,1.6,.55,2600),.8)
s=5; x=t(s); flap=.5+.5*np.sign(np.sin(phase(sweep(s,34,13)))); y=band(noise(s),300,3400)*(.35+.65*band(flap,0,300))+.5*np.sin(phase(np.interp(x,[0,1,2,3,4,5],[420,520,380,460,260,140])*(1+.03*np.sin(TAU*9*x))))*(.4+.6*band(flap,0,400)); save('deflate',(y/np.std(y)+.9*band(noise(s),25,110)/np.std(band(noise(s),25,110)))*np.minimum(1,x/.1)*np.minimum(1,(s-x)/.8),.75)
for i in range(2):
    s=2.2; b=band(noise(s),25,900)*env(s,.004,1.0); y=sat(b/np.std(b)*.5+1.7*np.sin(phase(sweep(s,95,26,.5)))*env(s,.002,.8),2.4)+.25*band(noise(s),1500,9000)*env(s,.001,.10)+.35*grains(s,500,800,6000,.01)*env(s,.35,1.2)*3; save(f'boom{i+1}',y,.9)
s=1.6; save('fuse',band(noise(s),2500,11000)*(.6+.4*band(noise(s),0,40)/np.std(band(noise(s),0,40))*.4),.35)

# ---------------------------------------------------------------- helpers
save('camel',voice([95,120,150,110,80],[UH,AH,OH,UH],1.3,.25,.5)*(1+.5*np.sin(TAU*17*t(1.3))),.6)
save('camelbell',room(mix((0,bell(880,.5)),(.22,bell(932,.5)*.7)),.3,.2),.3)
save('grandma',mix((0,voice([330,300],[UH],.10,.1)),(.16,voice([330,290],[UH],.10,.1)),(.36,voice([360,420,300],[EH,EE,UH],.42,.12))),.5)
save('boomer',mix((0,voice([190,260],[OH,AH],.18,.1)),(.22,voice([260,180],[AH,OH],.26,.1))),.5)

# ---------------------------------------------------------------- vehicles and doors
save('board',mix((0,np.sin(phase(sweep(.14,160,70)))*env(.14,.001,.05)*1.4+band(noise(.14),500,3500)*env(.14,.001,.03)),(.18,sat(saw(phase(sweep(.5,28,70)),10),1.2)*np.sin(np.pi*t(.5)/.5)*.7)),.6)
save('leave',mix((0,sat(saw(phase(sweep(.35,64,24)),10),1.2)*env(.35,.01,.4)*.6),(.30,np.sin(phase(sweep(.14,150,70)))*env(.14,.001,.05)*1.3+band(noise(.14),500,3500)*env(.14,.001,.03))),.6)
s=.5; save('crash',tone(310,s,.2,((1,1),(1.52,.8),(2.71,.6),(4.33,.4)),.001)*.8+band(noise(s),300,5000)*env(s,.001,.08)*1.4+np.sin(phase(sweep(s,120,45)))*env(s,.001,.12)*1.5,.7)
save('bounce',np.sin(phase(np.interp(t(.45),[0,.1,.45],[95,260,120])))*env(.45,.004,.3)*1.2+.3*np.sin(phase(np.interp(t(.45),[0,.1,.45],[190,520,240])))*env(.45,.004,.2),.7)
save('whistle',mix((0,(np.sin(phase(np.interp(t(.35),[0,.2,.35],[1500,2300,2250])))+.12*band(noise(.35),2000,5000))*np.minimum(1,t(.35)/.03)*np.minimum(1,(.35-t(.35))/.05)),(.42,(np.sin(phase(np.interp(t(.45),[0,.15,.45],[2300,2700,1500])))+.12*band(noise(.45),2000,5000))*np.minimum(1,t(.45)/.03)*np.minimum(1,(.45-t(.45))/.08))),.42)
kn=lambda f:tone(f,.16,.05,((1,1),(1.8,.6),(3.1,.3)),.001)+band(noise(.16),600,4000)*env(.16,.0005,.01)
save('knock',room(mix((0,kn(210)),(.17,kn(205)),(.42,kn(215)*1.1)),.35,.35,2500),.65)
s=1.4; cr=np.interp(t(s),[0,.3,.6,1.0,1.4],[240,330,280,420,300])*(1+.02*band(noise(s),0,50)/np.std(band(noise(s),0,50))); y=sat(saw(phase(cr),16,.7),1)*np.interp(t(s),[0,.05,.5,.7,1.2,1.4],[0,.7,1,.5,.8,0]); save('door_creak',room(mix((0,kn(120)),(.08,band(y,300,3500)*.6)),.5,.3),.5)
save('whoosh',band(noise(.8),250,2600)*np.sin(np.pi*t(.8)/.8)**2+.3*np.sin(phase(sweep(.8,140,420)))*np.sin(np.pi*t(.8)/.8)**2,.5); save('whoosh_down',(band(noise(.7),250,2600)*np.sin(np.pi*t(.7)/.7)**2+.3*np.sin(phase(sweep(.7,420,120)))*np.sin(np.pi*t(.7)/.7)**2),.5)

# ---------------------------------------------------------------- casino
save('chip',mix((0,tone(2900,.06,.02,((1,1),(1.6,.7),(2.7,.4)),.0005)),(.035,tone(3300,.07,.025,((1,1),(1.6,.7),(2.7,.4)),.0005)*.8)),.42)
save('tick',tone(2100,.04,.012,((1,1),(2.3,.6)),.0004)+band(noise(.04),2500,9000)*env(.04,.0004,.004)*.6,.4)
save('drop',mix(*[(a,(tone(1500+200*(i%2),.06,.02,((1,1),(2.3,.6)),.0005)+.5*tone(420,.06,.02))*g) for i,(a,g) in enumerate(((0,1),(.11,.8),(.19,.65),(.25,.5),(.295,.4),(.33,.3)))]),.5)
save('win',room(mix(*[(.09*i,tone(hz(n),.45,.35,((1,1),(2,.5),(3,.35),(4,.2)))) for i,n in enumerate(('C5','E5','G5','C6','G5','C6','E6'))],*[(.35+.06*i,coin(rng.choice([1760,1976,2349,2637,3136]))*.5) for i in range(18)]),.6,.25),.65)
save('jackpot',room(mix(*[(.08*i,tone(hz(n),.4,.3,((1,1),(2,.6),(3,.4),(4,.25)))) for i,n in enumerate(('C5','E5','G5','C6','E5','G5','C6','E6','G5','C6','E6','G6','C6','E6','G6','C7'))],*[(.1*i,bell(1046 if i%2 else 1318,.3)*.6) for i in range(26)],*[(.4+.05*i,coin(rng.choice([1760,1976,2349,2637,3136,3520]))*.5) for i in range(50)]),.8,.28),.75)
def trom(a,b,s): x=t(s); return saw(phase(np.linspace(a,b,len(x))*(1+.015*np.sin(TAU*6*x))),12,.9)*np.minimum(1,x/.04)*np.minimum(1,(s-x)/.08)
save('lose',room(band(mix((0,trom(294,291,.32)),(.36,trom(277,274,.32)),(.72,trom(262,259,.32)),(1.08,trom(247,220,1.0))),120,1900),.5,.22),.5)
# ---------------------------------------------------------------- emotes
save('emote_wave',voice([260,380,340],[EH,EE],.32,.08),.5)
save('emote_laugh',mix(*[(.15*i,voice([330-14*i,270-12*i],[AH,UH],.12,.18)*(1-.07*i)) for i in range(8)]),.55)
save('emote_flex',mix((0,voice([150,190,170],[UH,AH],.35,.2,.4)),(.38,np.sin(phase(sweep(.2,140,60)))*env(.2,.001,.08)*1.2)),.55)
slap=band(noise(.12),700,6500)*env(.12,.0006,.02)+np.sin(phase(sweep(.12,260,110)))*env(.12,.001,.03)*.7
save('emote_facepalm',room(mix((0,slap*1.3),(.25,voice([170,150,110],[OH,UH],.8,.2)*.5)),.25,.2),.55)
s=3; x=t(s); save('emote_sleep',(band(noise(s),180,1500)*(.5+.5*np.sign(np.sin(TAU*31*x)))*np.clip(np.sin(TAU*x/3),0,1)**1.2+.25*np.sin(phase(np.interp(x,[0,1.6,1.8,2.7,3],[600,600,900,620,600])))*np.clip(np.sin(TAU*(x-1.6)/2.6),0,1)*(x>1.6)),.42,True)
beat=[]; 
for b in range(8):
    beat.append((b*.25,(np.sin(phase(sweep(.2,150,46)))*env(.2,.001,.12)*1.6 if b%2==0 else (band(noise(.16),900,7000)*env(.16,.001,.07)*1.1)))); beat.append((b*.25+.125,band(noise(.05),6000,14000)*env(.05,.001,.02)*.5))
for a,n in ((0,'A2'),(.375,'A2'),(.5,'C3'),(.75,'D3'),(1.0,'E3'),(1.375,'E3'),(1.5,'D3'),(1.75,'C3')): beat.append((a,sat(saw(TAU*hz(n)*t(.17),8),1.2)*env(.17,.004,.25)*.7))
for a,n in ((.25,'A4'),(.375,'C5'),(.75,'E5'),(1.25,'D5'),(1.5,'C5'),(1.625,'A4')): beat.append((a,tone(hz(n),.18,.14,((1,1),(3,.35),(5,.18)))*.5))
def wrap(parts,s): y=mix(*parts); n=int(s*R); z=np.zeros(n); 
def looped(parts,s):
    y=mix(*parts); n=int(round(s*R)); z=np.zeros(n)
    for i in range(0,len(y),n): q=y[i:i+n]; z[:len(q)]+=q
    return z
save('emote_dance',looped(beat,2),.6,True)
riff=[(0,'E2',.3),(.33,'G2',.3),(.66,'A2',.5),(1.32,'E2',.3),(1.65,'G2',.3),(1.98,'Bb2',.14),(2.14,'A2',.6)]
y=mix(*[(a,pluck(hz(n),d+.25,.9,.999)+pluck(hz(n)*1.5,d+.25,.9,.999)+pluck(hz(n)*2,d+.25,.9,.999)*.7) for a,n,d in riff]); save('emote_guitar',room(band(sat(y*2.2,5),90,4200),.5,.2),.55)
save('emote_spin',mix(*[(.22*i,band(noise(.22),500+120*i,3500)*np.sin(np.pi*t(.22)/.22)**2) for i in range(7)]),.4)

# ---------------------------------------------------------------- music
def pad(f,s): x=t(s); return (np.sin(TAU*f*x)+.5*np.sin(TAU*f*2.003*x)+.25*np.sin(TAU*f*.998*x))*np.minimum(1,x/.8)*np.minimum(1,(s-x)/.9)
# A lazy desert tune: plucked strings, a soft drum and a whistled melody. Phrygian dominant on D, 84 bpm, 16 bars
b=60/84; M=[]; chords=[('D3','F#3','A3'),('Eb3','G3','Bb3'),('D3','F#3','A3'),('C3','Eb3','G3'),('D3','F#3','A3'),('G3','Bb3','D4'),('Eb3','G3','Bb3'),('D3','F#3','A3')]
for bar in range(16):
    c=chords[bar%8]; a=bar*4*b
    for i,k in enumerate((0,2,1,2,0,2,1,2)): M.append((a+i*b/2+rng.uniform(0,.008),pluck(hz(c[k]),1.3,.35,.997)*(.7 if i%4 else 1)))
    M.append((a,pluck(hz(c[0])/2,2.0,.15,.998)*1.3)); [M.append((a,pad(hz(n),4*b)*.10)) for n in c]
    for q,g in ((0,1),(1.5,.6),(2,.8),(3,.35),(3.5,.5)): M.append((a+q*b,np.sin(phase(sweep(.22,130,68)))*env(.22,.002,.12)*g*.8))
    for q in range(8): M.append((a+(q+.5)*b/2,band(noise(.05),5000,13000)*env(.05,.004,.025)*(.16 if q%2 else .09)))
mel=[(0,'A4',1.5),(1.5,'Bb4',.5),(2,'A4',1),(3,'G4',1),(4,'F#4',2),(6,'G4',1),(7,'Eb4',1),(8,'D4',3),(11,'F#4',1),(12,'G4',1.5),(13.5,'A4',.5),(14,'Bb4',1),(15,'G4',1),(16,'A4',2),(18,'D5',1),(19,'C5',1),(20,'Bb4',1.5),(21.5,'A4',.5),(22,'G4',2),(24,'G4',1),(25,'Bb4',1),(26,'A4',1),(27,'G4',1),(28,'F#4',1),(29,'Eb4',1),(30,'D4',2)]
for off in (32,):
    for a,n,d in mel: s=d*b*.95; x=t(s); f=hz(n)*2*(1+.006*np.sin(TAU*5.2*x)*np.minimum(1,x/.3)); M.append(((a+off)*b,(np.sin(phase(f))+.10*np.sin(2*phase(f))+.03*noise(s)[:len(x)])*np.minimum(1,x/.05)*np.minimum(1,(s-x)/.07)*.42))
save('music_desert',looped([(a,x) for a,x in M]+[(0,np.zeros(10))],64*b),.6,True)
# Lounge: walking bass, brushes, electric piano, 112 bpm swing
b=60/112; M=[]; prog=[('D3',('F3','A3','C4','E4')),('G2',('F3','A3','B3','E4')),('C3',('E3','G3','B3','D4')),('A2',('G3','C#4','E4','F4'))]; walk=dict(D3=('D2','F2','A2','G#2'),G2=('G2','F2','D2','C#2'),C3=('C2','E2','G2','Bb2'),A2=('A2','G2','E2','Eb2'))
def rhodes(f,s): x=t(s); return (np.sin(TAU*f*x+1.1*np.exp(-x*5)*np.sin(TAU*f*x))+.18*np.sin(TAU*f*14*x)*np.exp(-x*26))*np.exp(-x*2.2)*np.minimum(1,x/.004)*np.minimum(1,(s-x)/.05)*(1+.18*np.sin(TAU*4.6*x))
for bar in range(12):
    r,c=prog[bar%4]; a=bar*4*b
    for q,n in enumerate(walk[r]): x=t(b*.95); M.append((a+q*b,(np.sin(TAU*hz(n)*x)+.35*np.sin(TAU*2*hz(n)*x)*np.exp(-x*8))*np.exp(-x*2.6)*np.minimum(1,x/.006)*1.1)); M.append((a+q*b,band(noise(.18),3000,11000)*env(.18,.01,.10)*(.28 if q%2 else .15)))
    for q in (1,3): M.append((a+(q+.66)*b,band(noise(.07),4500,13000)*env(.07,.002,.03)*.25))
    for q in ((0,1.66) if bar%2 else (.66,2.66)): [M.append((a+q*b+.006*i,rhodes(hz(n),b*1.7)*.24)) for i,n in enumerate(c)]
for a,n,d in ((0,'A4',.66),(.66,'C5',.34),(1,'E5',1.6),(3,'D5',.66),(3.66,'C5',.34),(4,'B4',2),(7,'A4',.66),(7.66,'B4',.34),(8,'G4',1.6),(10,'E4',.66),(10.66,'G4',.34),(11,'B4',.8),(12,'C#5',1.66),(14,'E5',1.8),(32,'F5',.66),(32.66,'E5',.34),(33,'D5',1),(34,'C5',.66),(34.66,'A4',1.2),(36,'B4',.66),(36.66,'D5',.34),(37,'F5',1.5),(40,'E5',.66),(40.66,'D5',.34),(41,'B4',1),(42,'G4',1.6),(44,'E4',.66),(44.66,'G4',.34),(45,'C#5',.66),(45.66,'E5',.34),(46,'A5',1.6)):
    s=d*b+.12; x=t(s); M.append((a*b,band(saw(phase(hz(n)*(1+.006*np.sin(TAU*5.4*x)*np.minimum(1,x/.25))),9,1.2),150,2300)*np.minimum(1,x/.03)*np.minimum(1,(s-x)/.10)*.26))
save('music_casino',looped(M,48*b),.6,True)
# ---------------------------------------------------------------- the three odd tools: pogo stick, hammer, tuba
s=.55; x=t(s); w=phase(np.interp(x,[0,.05,.55],[150,430,260])*(1+.16*np.sin(TAU*13*x)*np.exp(-x/.25))); save('boing',(np.sin(w)+.45*np.sin(2*w)+.25*np.sin(3.01*w))*env(s,.003,.22)+.4*band(noise(s),300,2500)*env(s,.001,.02),.6)
s=.34; save('swing',band(noise(s),300,2600)*np.sin(np.pi*t(s)/s)**2.2*(.4+.6*np.sin(np.pi*t(s)/s)),.5)
s=.9; save('bonk',mix((0,np.sin(phase(sweep(s,150,42,.5)))*env(s,.001,.35)*1.6+band(noise(s),120,1600)*env(s,.001,.05)*2.2),(.05,sq(520,1500,.17)*.9),(.24,sq(1350,560,.34)*.8)),.85)
s=1.1; b=band(noise(s),30,800)*env(s,.002,.35); save('stomp',sat(b/np.std(b)*.4+1.8*np.sin(phase(sweep(s,125,32,.5)))*env(s,.002,.4),2.2)+.3*grains(s,400,700,5000,.01)*env(s,.1,.5)*3,.9)
def tuba(a,b,s): x=t(s); f=np.interp(x,[0,.05,s*.7,s],[a*.82,a,a,b])*(1+.012*np.sin(TAU*6*x)); y=sat(band(saw(phase(f),18),40,1500)*(1+.25*np.sin(TAU*31*x)),2.6)+.7*np.sin(phase(f)); return y*np.minimum(1,x/.025)*np.minimum(1,(s-x)/.12)
save('tuba1',room(tuba(58.3,55,.62),.5,.22,2200),.9); save('tuba2',room(tuba(77.8,73.4,.58),.5,.22,2200),.9); save('tuba3',room(mix((0,tuba(65.4,65.4,.22)),(.20,tuba(87.3,49,.45))),.5,.22,2200),.9)
s=1.1; x=t(s); y=band(noise(s),120,900)*(1-x/s)+band(noise(s),700,4200)*np.sin(np.pi*x/s)**2*.8; save('gust',y*np.minimum(1,x/.08)*(1-x/s)**.7,.6)
print(len(made),'sounds',round(sum(made.values())),'s'); bad=[n for n in made if made[n]<.03]; print('short',bad)

# Haritadaki esyalar: fener diregi, kuyu, mezarlar, can, ciftlik, kaplar. Yerleri PropFactory'deki gruplarla ayni.
def sahne(n):
    s=bpy.data.scenes.get(n) or bpy.data.scenes.new(n); bpy.context.window.scene=s; return s
class Kit(Kit):  # burada tornalar kapaksiz: cemberlerin ici dolu gorunmesin
    def lathe(s,*a,caps=False,**k): super().lathe(*a,caps=caps,**k)
sahne('Harita'); F='Harita'; X=[0]
def bitir(k,dx=3): o=k.done(F); o.location=(X[0],0,0); X[0]+=dx
cs,sn=math.cos,math.sin
def kova(k,c=(0,0,0),r=.17,h=.32):
    k.lathe([(0,.02),(r*.82,.02),(r*.82,0),(r,h),(r*.9,h),(r*.75,.05),(0,.05)],'Ahsap',c=c,n=10)
    for y,q in((.06,.87),(h*.8,.98)): k.lathe([(r*q,y),(r*q+.008,y+.005),(r*q+.01,y+.03),(r*q+.002,y+.035)],'Demir',c=c,n=10)
    k.tube([(c[0]+r*cs(a),c[1]+h-.03+r*1.1*sn(a),c[2]) for a in [i*math.pi/7 for i in range(8)]],.007,'Demir',4,caps=False)
def fener_basi(k,y,ic='Isik',w=.17):
    k.box((0,y,0),(w*2.2,.05,w*2.2),'Demir',ch=.01); k.lathe([(.05,y-.16),(.12,y-.03)],'Demir',n=8)
    for a in(-1,1):
        for b in(-1,1): k.box((a*w,y+.27,b*w),(.028,.5,.028),'Demir',ch=0)
    for s in(-1,1):
        for q in(0,1): e=(s*w*.97,y+.27,0) if q else (0,y+.27,s*w*.97); k.box(e,(.012,.48,w*1.9) if q else (w*1.9,.48,.012),ic,ch=0); g=(s*w,y+.27,0) if q else (0,y+.27,s*w); k.box(g,(.02,.018,w*2) if q else (w*2,.018,.02),'Demir',ch=0)
    P=[(-1,-1),(1,-1),(1,1),(-1,1)]; z=w*1.5
    for i in range(4): a,b=P[i],P[(i+1)%4]; k.add([(a[0]*z,y+.52,a[1]*z),(b[0]*z,y+.52,b[1]*z),(b[0]*z*.35,y+.74,b[1]*z*.35),(a[0]*z*.35,y+.74,a[1]*z*.35)],[([0,1,2,3],[(0,0),(1,0),(1,1),(0,1)],'Demir',False)])
    k.box((0,y+.52,0),(z*2.04,.025,z*2.04),'Demir',ch=.006); k.lathe([(.07,y+.73),(.065,y+.78),(.02,y+.82),(.035,y+.87),(0,y+.93)],'Demir',n=7)
def kaide(k):
    k.box((0,.02,0),(.82,.2,.82),'KoyuTas',ch=.04,jit=.01); k.box((0,.19,0),(.64,.18,.64),'Tas',ch=.035,jit=.008)
def direk(k,top,ucu=True):
    k.lathe([p for p in [(.17,.27),(.17,.33),(.12,.40),(.135,.52),(.09,.66),(.075,.78),(.1,.82),(.1,.86),(.07,.9),(.062,1.8),(.09,1.84),(.09,1.89),(.06,1.93),(.052,3.0),(.085,3.05),(.05,3.12),(.05,3.3)] if p[1]<=top],'Demir',n=10)
def lamba():
    k=Kit('LambaDirek',61); kaide(k); direk(k,9); fener_basi(k,3.48)
    for s in(-1,1): k.tube([(s*.05,2.72,0),(s*.22,2.78,0),(s*.3,2.95,0),(s*.22,3.08,0),(s*.16,2.98,0)],[.016,.015,.014,.012,.008],'Demir',5); k.tube([(0,2.9,s*.05),(0,2.86,s*.35)],.014,'Demir',5)
    bitir(k)
def lamba_kirik():
    k=Kit('LambaKirik',62); r=k.r; kaide(k); direk(k,.9); k.tube([(0,.9,0),(.005,1.2,0),(.03,1.36,.01)],[.066,.064,.06],'Demir',9,capmat='Pas')
    for i in range(5): a=i*1.26; k.box((.03+cs(a)*.055,1.39,.01+sn(a)*.055),(.03,r.uniform(.05,.14),.012),'Pas',rot=(r.uniform(-20,20),-math.degrees(a),r.uniform(-25,25)),ch=0,taper=.2)
    k.push((.4,.1,1.4),(88,25,4)); k.tube([(0,-1.2,0),(0,-.1,.0),(.03,.9,.02)],[.06,.056,.052],'Demir',9,capmat='Pas'); k.push((.03,-2.55,.02)); fener_basi(k,3.48,'Cam'); k.pop(); k.pop()
    for i in range(11): k.prism([(0,0),(r.uniform(.05,.13),r.uniform(-.02,.02)),(r.uniform(.0,.1),r.uniform(.05,.12))],0,.006,'Cam') if False else k.box((r.uniform(-.2,1.5),.015,r.uniform(1.6,3.1)),(r.uniform(.04,.12),.008,r.uniform(.04,.1)),'Cam',rot=(r.uniform(-9,9),r.uniform(0,180),0),ch=0,taper=.4)
    bitir(k,4)
lamba(); lamba_kirik()
def halka(k,h,R0=1.1,th=.35,eksik=None,seed=1):
    r=random.Random(seed); sir=max(1,round(h/.28)); hh=h/sir
    for j in range(sir):
        n=15; o=j*.5
        for i in range(n):
            if eksik and eksik(i+o,j,r): continue
            a=(i+o)*2*math.pi/n; w=2*math.pi*R0/n; k.box((R0*cs(a),hh*(j+.5)-(.06 if j==0 else 0),R0*sn(a)),(th*r.uniform(.94,1.06),hh-.012+(.12 if j==0 else 0),w*r.uniform(.96,1.0)),'KoyuTas' if r.random()<.3 else 'Tas',rot=(r.uniform(-2,2),-math.degrees(a),r.uniform(-2,2)),ch=.022,jit=.008)
def kuyu():
    k=Kit('KuyuSaglam',63); r=k.r; halka(k,.78); n=12
    for i in range(n): a=i*2*math.pi/n; k.box((1.1*cs(a),.83,1.1*sn(a)),(.44,.1,2*math.pi*1.13/n),'Tas',rot=(0,-math.degrees(a),0),ch=.022,jit=.006)
    k.lathe([(0,.48),(.96,.48)],'Su',n=16); k.lathe([(.93,.0),(.93,.8)],'KoyuTas',n=16)
    for s in(-1,1):
        k.box((s*1.0,1.5,0),(.18,2.95,.18),'Kalas',ch=.018,jit=.005)
        for z in(-1,1): k.box((s*1.0,2.5,z*.26),(.09,.62,.09),'Kalas',rot=(z*42,0,0),ch=.008)
        k.box((s*1.0,2.86,0),(.15,.13,1.6),'Kalas',ch=.012)
    k.box((0,3.42,0),(2.5,.11,.11),'Kalas',ch=.01)
    k.tube([(-1.14,2.1,0),(1.14,2.1,0)],.062,'Ahsap',9); k.tube([(x,2.1+.085*cs(i*1.26),.085*sn(i*1.26)) for i,x in enumerate(np.linspace(-.32,.32,38))],.019,'Ip',4,caps=False)
    k.tube([(1.1,2.1,0),(1.28,2.1,0),(1.28,1.83,.0),(1.46,1.83,0)],.018,'Demir',6); k.cyl((1.42,1.83,0),.05,.16,'Ahsap',rot=(0,0,90),n=6)
    k.tube([(.05,2.06,.09),(.04,1.6,.06),(0,1.16,.0)],.014,'Ip',4,caps=False); kova(k,(0,.80,0))
    for s in(-1,1):
        rows=5; sl=1.02; an=math.radians(37)
        k.push((0,3.46,0),(0,0,0))
        for i in range(rows):
            d=(i+.5)*sl/rows
            for j in range(11): k.box((-1.3+j*.26+r.uniform(-.01,.01),-d*sn(an)+.035+r.uniform(0,.012),s*d*cs(an)),(.25,.024,sl/rows*1.35),'Kiremit',rot=(s*(math.degrees(an)-5),r.uniform(-2,2),0),ch=0)
        k.box((0,-sl*.5*sn(an)-.0,s*sl*.5*cs(an)),(2.66,.03,sl),'KoyuAhsap',rot=(s*math.degrees(an),0,0),ch=0); k.pop()
    for j in range(8): k.box((-1.2+j*.34,3.52,0),(.36,.05,.17),'Kiremit',ch=.015,rot=(0,0,r.uniform(-2,2)))
    bitir(k,4)
def kuyu_kirik():
    k=Kit('KuyuKirik',64); r=k.r; halka(k,.56,eksik=lambda i,j,q:(j>0 and (q.random()<.35 or 3<i<9)),seed=4); k.lathe([(0,.28),(.96,.28)],'Su',n=16); k.lathe([(.93,-.05),(.93,.34)],'KoyuTas',n=16)
    for i in range(11): a=r.uniform(0,6.28); q=r.uniform(1.4,2.2); k.box((q*cs(a),.07,q*sn(a)),(r.uniform(.2,.38),r.uniform(.16,.26),r.uniform(.25,.45)),r.choice(['Tas','KoyuTas']),rot=(r.uniform(-25,25),r.uniform(0,180),r.uniform(-25,25)),ch=.03,jit=.015)
    k.box((1.75,.13,.6),(.16,.16,2.2),'Kalas',rot=(4,30,20),ch=.016,jit=.008); k.box((-1.6,.12,-.9),(.16,.16,2.0),'Kalas',rot=(-3,-20,10),ch=.016,jit=.008); k.tube([(-1.9,.1,1.0),(-1.0,.22,1.75)],.06,'Ahsap',8)
    k.push((1.3,.17,-1.35),(82,35,0)); kova(k,(0,-.1,0),.19,.36); k.pop()
    P=[(.24*cs(i*.7)*(1-.004*i)-.6,.03+.0016*i+.012*(i%2),.24*sn(i*.7)*(1-.004*i)+1.65) for i in range(40)]; k.tube(P,.016,'Ip',4); bitir(k,5)
kuyu(); kuyu_kirik()
# ---- mezarlik ----
def cizik(k,y,z,w,n,r):
    for i in range(n): k.box((r.uniform(-.02,.02),y-i*.085,z),(w*r.uniform(.6,1),.016,.006),'Karanlik',ch=0)
def dip(k,r,w=.42,d=.24,n=9):
    for i in range(n): a=i*6.28/n; k.lathe([(0,-.08),(r.uniform(.09,.15),-.05),(r.uniform(.06,.1),r.uniform(.02,.06)),(0,r.uniform(.05,.09))],r.choice(['Toprak','Toprak','Yosun']),c=(w*cs(a),0,d*sn(a)),n=6,wob=.15)
def mezarlar():
    k=Kit('Mezar1',71); r=k.r; n=9; pts=[(-.3,-.15)]+[(.3,-.15)]+[(.3*cs(a),.86+.3*sn(a)) for a in [i*math.pi/n for i in range(n+1)]]; k.prism(pts,-.075,.075,'Mezar')
    q=[(.235*cs(a),.84+.235*sn(a)) for a in [i*math.pi/n for i in range(n+1)]]; k.tube([(.235,.3,.075)]+[(x,y,.075) for x,y in q]+[(-.235,.3,.075)],.013,'Mezar',4); k.box((0,.93,.08),(.03,.2,.016),'Karanlik',ch=0); k.box((0,.97,.08),(.12,.03,.016),'Karanlik',ch=0); cizik(k,.72,.076,.34,4,r); dip(k,r); bitir(k,2)
    k=Kit('Mezar2',72); r=k.r; k.box((0,.0,0),(.52,.3,.34),'Mezar',ch=.03,jit=.01); k.box((0,.67,0),(.15,1.2,.13),'Mezar',ch=.022,jit=.006); k.box((0,.9,0),(.62,.15,.128),'Mezar',ch=.022,jit=.006)
    for x,y in((.33,.9),(-.33,.9),(0,1.28)): k.box((x,y,0),(.11,.2,.15) if y<1 else (.21,.1,.15),'Mezar',ch=.02)
    k.tube([(.2*cs(a),.9+.2*sn(a),0) for a in [i*math.pi/8 for i in range(17)]],.028,'Mezar',5,caps=False); dip(k,r,.36,.26); bitir(k,2)
    k=Kit('Mezar3',73); r=k.r; k.box((0,.02,0),(.72,.2,.72),'KoyuTas',ch=.03,jit=.01); k.box((0,.22,0),(.56,.24,.56),'Mezar',ch=.03,jit=.006); k.box((0,.9,0),(.34,1.15,.34),'Mezar',ch=.02,taper=.72); k.lathe([(.175,1.465),(.0,1.66)],'Mezar',n=4,smooth=False) if False else k.box((0,1.6,0),(.25,.28,.25),'Mezar',ch=0,taper=.05); cizik(k,.95,.166,.2,4,r); dip(k,r,.46,.46,11); bitir(k,2)
    k=Kit('Mezar4',74); r=k.r; k.sheet(lambda u,v:((u-.5)*.95,-.06+.27*(1-(2*u-1)**2)**.6*(1-(2*v-1)**4)**.6*(1+.18*sn(u*13+v*9)+.12*sn(v*23)),(v-.5)*1.9),7,10,'Toprak',(1,2),.02)
    for i in range(9): a=i/9; k.lathe([(0,-.06),(.1,-.03),(.07,.05),(0,.07)],'Tas',c=((.47 if i%2 else -.47)+r.uniform(-.04,.04),0,-.75+a*1.6),n=6,wob=.2)
    k.box((0,.3,-.88),(.5,.75,.11),'Mezar',rot=(-7,0,3),ch=.03,jit=.012); cizik(k,.52,-.79,.3,3,r); bitir(k,2)
    k=Kit('AcikMezar',75); r=k.r; k.box((0,.012,0),(.98,.02,1.96),'Karanlik',ch=0)
    for i in range(26): t=i/26*4; s=int(t); f=t-s; x,z=[(-.52,-1+2*f),(-.52+1.04*f,1),(.52,1-2*f),(.52-1.04*f,-1)][s]; k.lathe([(0,-.07),(r.uniform(.1,.17),-.03),(r.uniform(.07,.11),r.uniform(.04,.09)),(0,r.uniform(.07,.12))],'Toprak',c=(x,0,z),n=6,wob=.18)
    k.sheet(lambda u,v:(1.22+(u-.5)*1.15,-.06+.52*(1-(2*u-1)**2)**.7*(1-(2*v-1)**2)**.6*(1+.16*sn(u*11+v*8)+.1*sn(v*19+u*5)),(v-.5)*2.2),9,12,'Toprak',(1.2,2.2),.02)
    k.push((1.05,.62,.8),(20,0,-15)); k.tube([(0,-.55,0),(0,.62,0)],.02,'Ahsap',7); k.cyl((0,.66,0),.03,.2,'Ahsap',rot=(0,0,90),n=6); k.tube([(0,-.4,0),(0,-.62,0)],.026,'Pas',6); k.sheet(lambda u,v:((u-.5)*.24*(1-.45*max(0,v-.6)),-.58-v*.32,.025*(1-(2*u-1)**2)),4,4,'Pas',(.2,.3),.006); k.pop()
    for z,a in((-.5,4),(.35,-6)): k.box((0,.05,z),(1.5,.045,.17),'KoyuAhsap',rot=(0,a,2),ch=.006)
    k.box((0,.36,-1.16),(.52,.9,.13),'Mezar',rot=(-15,0,8),ch=.035,jit=.015); bitir(k,4)
mezarlar()
def can():
    k=Kit('Can',76); k.lathe([(.0,.36),(.12,.35),(.26,.3),(.36,.18),(.40,.0),(.43,-.25),(.48,-.45),(.585,-.6),(.63,-.68),(.6,-.69),(.5,-.6),(.4,-.4),(.33,0),(0,.2)],'Altin',n=18)
    for y,q in((-.5,.51),(-.1,.415),(.12,.385)): k.lathe([(q,y-.018),(q+.014,y),(q,y+.018)],'Altin',n=18)
    k.tube([(0,.3,0),(.0,-.5,0)],.02,'Demir',5); k.lathe([(0,-.74),(.1,-.68),(.12,-.6),(.07,-.5),(0,-.46)],'Demir',n=8); k.tube([(-.1,.33,0),(-.11,.5,0),(0,.56,0),(.11,.5,0),(.1,.33,0)],.032,'Demir',6); k.box((0,.62,0),(.75,.14,.16),'Kalas',ch=.015); bitir(k,2)
can()
# ---- ciftlik ----
def korkuluk(karga):
    k=Kit('KorkulukKarga' if karga else 'Korkuluk',81); r=k.r; k.tube([(.01,-.2,0),(0,1.2,0),(.015,2.1,0)],[.055,.05,.042],'Kabuk',7); k.tube([(-.93,1.79,.01),(0,1.75,0),(.95,1.73,0)],[.032,.04,.03],'Kabuk',6)
    k.lathe([(0,1.05),(.36,.98),(.33,1.1),(.27,1.3),(.29,1.55),(.27,1.74),(.16,1.86),(.09,1.9)],'Cuval',n=14,wob=.07,sq=(1,.58)); k.lathe([(0,.88),(.30,.80),(.34,.95),(.29,1.2),(.27,1.28)],'Ceket',n=14,wob=.1,sq=(1,.6))
    for s in(-1,1):
        k.tube([(s*.16,1.76,0),(s*.5,1.74,0),(s*.84,1.70,0)],[.13,.105,.115],'Cuval',9,sq=(1,.85));
        for i in range(9): a=i*.7; k.tube([(s*.83,1.71,0),(s*(.95+r.uniform(0,.1)),1.69+.09*sn(a),.09*cs(a))],[.010,.003],'Saman',3,caps=False)
    for i in range(13): a=i*.483; k.tube([(.33*cs(a),.83,.2*sn(a)),(.36*cs(a+.1),.62-r.uniform(0,.14),.23*sn(a+.1))],[.034,.006],r.choice(['Ceket','Cuval']),3,sq=(1,.25),caps=False)
    for i in range(3): k.lathe([(.022,0),(.022,.008)],'KoyuAhsap',c=(0,0,0),n=6) if False else k.cyl((.0,1.2+i*.17,.178),.035,.012,'KoyuAhsap',rot=(90,0,0),n=6)
    k.lathe([(.07,1.86),(.085,1.92),(.17,2.0),(.212,2.14),(.2,2.28),(.12,2.39),(0,2.42)],'Cuval',n=13,wob=.05,sq=(1,.95)); k.tube([(.1*cs(a),1.915,.1*sn(a)) for a in [i*math.pi/5 for i in range(11)]],.017,'Ip',5,caps=False)
    for s in(-1,1):
        for q in(-1,1): k.box((s*.085,2.2,.199),(.095,.016,.012),'Karanlik',rot=(0,s*22,q*45),ch=0)
    P=[(-.14,2.07,.158),(-.07,2.03,.196),(0,2.02,.208),(.07,2.03,.196),(.14,2.075,.158)]; k.tube(P,.006,'Karanlik',3)
    for x,y,z in[(-.1,2.047,.183),(-.05,2.025,.204),(0,2.02,.212),(.05,2.025,.204),(.1,2.05,.183)]: k.box((x,y,z),(.008,.06,.008),'Karanlik',ch=0)
    k.push((0,2.33,0),(5,0,-7)); k.lathe([(0,-.01),(.40,-.035),(.41,-.02),(.28,.015),(.19,.03),(.185,.1),(.15,.24),(.07,.31),(0,.3)],'Saman',n=15,wob=.045); k.lathe([(.196,.035),(.197,.085)],'Ceket',n=15); k.pop()
    if karga:
        k.push((.6,1.80,0),(0,60,0)); k.lathe([(0,-.11),(.05,-.07),(.07,0),(.045,.09),(0,.13)],'Karanlik',n=8) if False else k.tube([(0,.1,-.2),(0,.11,-.08),(0,.13,.03),(0,.19,.1)],[.012,.05,.062,.03],'Karga',7); k.lathe([(0,-.035),(.037,0),(0,.037)],'Karga',c=(0,.225,.115),n=7); k.tube([(0,.222,.14),(0,.21,.2)],[.013,.002],'Demir',4);
        for s in(-1,1): k.tube([(s*.02,.08,.02),(s*.022,-.02,.025)],.005,'Demir',3)
        k.box((0,.1,-.26),(.06,.012,.16),'Karga',ch=0); k.pop()
    bitir(k,3)
korkuluk(False); korkuluk(True)
def saman():
    k=Kit('SamanBalya',83); r=k.r; n=16; k.push((0,.58,0),(0,0,90)); k.lathe([(0,-.655),(.50,-.66),(.585,-.6),(.60,-.2),(.585,0),(.60,.3),(.58,.62),(.5,.66),(0,.655)],'Saman',n=n,wob=.015)
    for y in(-.35,.35): k.lathe([(.596,y-.018),(.614,y),(.596,y+.018)],'Ip',n=n)
    for s in(-1,1): k.tube([((.05+.0115*i)*cs(i*.55),s*.665,(.05+.0115*i)*sn(i*.55)) for i in range(38)],.018,'Saman',3,caps=False)
    for i in range(26): a=r.uniform(0,6.28); y=r.uniform(-.6,.6); k.tube([(.58*cs(a),y,.58*sn(a)),(r.uniform(.64,.72)*cs(a+.1),y+r.uniform(-.1,.1),r.uniform(.64,.72)*sn(a+.1))],[.007,.002],'Saman',3,caps=False)
    k.pop(); bitir(k,2)
    k=Kit('SamanYigini',84); r=k.r; k.lathe([(1.12,-.1),(1.25,.2),(1.3,.6),(1.24,1.1),(1.05,1.6),(.72,2.1),(.3,2.5),(.06,2.62)],'Saman',n=20,wob=.03,lump=lambda a,y:.03*sn(a*7+y*5)+.025*sn(a*13-y*9)); k.tube([(0,2.4,0),(.03,3.05,0)],[.04,.03],'Kabuk',6)
    for i in range(70): a=r.uniform(0,6.28); t=r.random(); y=t*2.2; q=1.27-.12*t-.42*max(0,t-.45)/.55*1.5; k.tube([(q*cs(a),y,q*sn(a)),((q+r.uniform(.05,.12))*cs(a+.06),y-r.uniform(.08,.25),(q+r.uniform(.05,.12))*sn(a+.06))],[.009,.002],'Saman',3,caps=False)
    for i in range(16): a=r.uniform(0,6.28); q=r.uniform(1.2,1.7); k.box((q*cs(a),.01,q*sn(a)),(.3,.02,.18),'Saman',rot=(r.uniform(-9,9),r.uniform(0,180),0),ch=0,taper=.5)
    bitir(k,4)
saman()
def araba():
    k=Kit('Teker',85); R=.53; n=20; k.push((0,0,0)); k.lathe([(R-.075,-.04),(R,-.04),(R,.04),(R-.075,.04),(R-.075,-.04)],'Ahsap',n=n,smooth=False); k.lathe([(R+.001,-.036),(R+.016,-.03),(R+.016,.03),(R+.001,.036)],'Demir',n=n); k.lathe([(.05,-.13),(.07,-.12),(.095,-.05),(.095,.05),(.07,.12),(.05,.13)],'KoyuAhsap',n=10,caps=True); k.cyl((0,0,0),.05,.3,'Demir',n=7)
    for i in range(10): a=i*36; k.box((.27*cs(math.radians(a)),0,.27*sn(math.radians(a))),(.4,.035,.045),'Ahsap',rot=(0,-a,0),ch=0)
    k.pop(); bitir(k,2)
    k=Kit('ArabaKasa',86); r=k.r
    for i in range(7): k.box((-.69+i*.23,0,r.uniform(-.02,.02)),(.222,.05,2.8),'Ahsap',ch=.006,jit=.003)
    for z in(-1.05,0,1.05): k.box((0,-.07,z),(1.6,.09,.11),'Kalas',ch=.01)
    for s in(-1,1):
        for y in(.14,.36): k.box((s*.79,y,0),(.035,.17,2.84),'Ahsap',ch=.006,jit=.004)
        for z in(-1.3,-.45,.45,1.3): k.box((s*.825,.21,z),(.05,.58,.07),'Kalas',ch=.008)
        for y in(.14,.36): k.box((0,y,s*1.4),(1.56,.17,.035),'Ahsap',ch=.006,jit=.004)
        k.box((s*.35,-.1,1.9),(.085,.085,2.9),'Kalas',rot=(-5,0,0),ch=.014); k.box((s*.35,.018,3.3),(.1,.02,.1),'Demir',ch=0)
    k.box((0,.03,3.1),(.82,.06,.06),'Kalas',ch=.01); k.cyl((0,-.3,0),.08,2.0,'Kalas',rot=(0,0,90),n=7)
    for s in(-1,1): k.box((s*.55,-.18,0),(.12,.2,.16),'Kalas',ch=.01)
    bitir(k,3)
araba()
# ---- kaplar ----
def fici():
    k=Kit('FiciGovde',91); n=16; pr=[(.27,.0),(.29,.06),(.325,.25),(.34,.5),(.325,.75),(.29,.94),(.275,1.0),(.25,1.0),(.25,.95)]; k.lathe(pr,'Ahsap',n=n,smooth=False)
    k.lathe([(0,.955),(.255,.955)],'KoyuAhsap',n=n)
    for y,q in((.09,.302),(.28,.332),(.72,.331),(.91,.30)): k.lathe([(q-.004,y-.028),(q+.009,y-.026),(q+.011,y+.022),(q-.004,y+.026)],'Demir',n=n)
    bitir(k,1.5); k=Kit('FiciKapak',92)
    for i in range(5): x=-.216+i*.108; w=2*math.sqrt(max(.01,.282**2-(abs(x)+.02)**2)); k.box((x,0,0),(.104,.035,w),'Ahsap',ch=.004)
    k.box((0,.03,.12),(.44,.03,.06),'KoyuAhsap',ch=.006); k.box((0,.03,-.12),(.44,.03,.06),'KoyuAhsap',ch=.006); bitir(k,1.5)
def sandik(kilit):
    w=1.0 if kilit else .9; h=.5; d=.55; a='Kilitli' if kilit else ''; bant='Demir' if kilit else 'Pas'; ah='KoyuAhsap' if kilit else 'Ahsap'
    k=Kit(a+'SandikGovde',93+kilit); r=k.r
    for j in range(3):
        y=.04+(h-.04)*(j+.5)/3; hh=(h-.04)/3-.004
        for s in(-1,1): k.box((0,y,s*(d/2-.015)),(w-.02,hh,.03),ah,ch=.005,jit=.002); k.box((s*(w/2-.015),y,0),(.03,hh,d-.06),ah,ch=.005,jit=.002)
    k.box((0,.06,0),(w-.04,.03,d-.04),'KoyuAhsap',ch=0); k.box((0,.2,0),(w-.07,.26,d-.07),'Cuval',ch=.05,jit=.02); k.box((0,.025,0),(w+.04,.05,d+.04),'Kalas',ch=.008)
    for x in(-.35*w,.35*w):
        for s in(-1,1): k.box((x,h/2+.01,s*(d/2+.004)),(.06,h-.02,.012),bant,ch=0); [k.lathe([(.011,-.004),(.0,.008)],bant,c=(0,0,0),n=5) if False else k.box((x,y,s*(d/2+.013)),(.018,.018,.01),bant,ch=0) for y in(.1,.25,.4)]
    for s in(-1,1):
        for z in(-1,1): k.box((s*(w/2-.012),.26,z*(d/2-.012)),(.05,.46,.05),bant if kilit else 'Kalas',ch=.005)
        k.tube([(s*(w/2+.005),.34,-.09),(s*(w/2+.035),.28,-.07),(s*(w/2+.035),.28,.07),(s*(w/2+.005),.34,.09)],.012,'Demir' if kilit else 'Ip',5)
    if kilit: k.box((0,h-.09,d/2+.02),(.17,.17,.03),'Demir',ch=.008)
    bitir(k,1.5)
    k=Kit(a+'SandikKapak',95+kilit); n=6; D=d+.02; H=.15 if not kilit else .17
    arc=[(D/2-D/2*cs(i*math.pi/n),.012+H*sn(i*math.pi/n)) for i in range(n+1)]
    def yay(x0,x1,f,m):  # kubbeli kapak parcasi
        P=[(x,y*f+(.0 if f==1 else -.0),D/2+(z-D/2)*f) for x in(x0,x1) for z,y in arc]; q=n+1; Fs=[]
        for i in range(n): t=(.2*(i%8)+.01)/1.6; Fs.append(([i,i+1,q+i+1,q+i],[(x0/1.6,t),(x0/1.6,t+.11),(x1/1.6,t+.11),(x1/1.6,t)],m,False))
        for o in(0,q): Fs.append(([o+i for i in range(q)],[(arc[i][0]/1.6,arc[i][1]/1.6+.01) for i in range(q)],m,False))
        Fs.append(([0,n,q+n,q],[(0,0),(.3,0),(.3,.1),(0,.1)],'KoyuAhsap',False)); k.add(P,Fs)
    yay(-w/2-.01,w/2+.01,1,ah)
    for x in(-.35*w,.35*w): yay(x-.033,x+.033,1.045,bant)
    for x in(-w/2-.005,w/2+.005): yay(x-.02,x+.02,1.03,bant if kilit else 'Kalas')
    if kilit: k.box((0,.03,d+.03),(.09,.15,.02),'Altin',ch=.005); k.box((0,-.06,d+.045),(.13,.13,.045),'Altin',ch=.012); k.tube([(-.04,.0,d+.045),(-.04,.06,d+.045),(.04,.06,d+.045),(.04,.0,d+.045)],.011,'Demir',5); k.box((0,-.065,d+.07),(.018,.045,.006),'Karanlik',ch=0)
    else: k.box((0,0,d+.025),(.09,.12,.015),'Pas',ch=.003); k.lathe([(0,-.02),(.018,0),(0,.02)],'Pas',c=(0,-.02,d+.04),n=6)
    bitir(k,1.5)
fici(); sandik(0); sandik(1)
def bank():
    k=Kit('Bank',97); r=k.r
    for i in range(3): k.box((0,.45,-.155+i*.155),(1.84+r.uniform(-.03,.03),.05,.146),'Ahsap',ch=.008,jit=.003)
    for i in range(2): k.box((0,.70+i*.17,-.23-i*.03),(1.8,.14,.035),'Ahsap',rot=(-10,0,0),ch=.008,jit=.003)
    for s in(-1,1):
        k.box((s*.74,.22,.15),(.09,.44,.08),'Kalas',ch=.01); k.box((s*.74,.46,-.21),(.09,.98,.08),'Kalas',rot=(-9,0,0),ch=.01); k.box((s*.74,.39,-.02),(.07,.07,.42),'Kalas',ch=.008); k.box((s*.74,.15,-.02),(.05,.05,.36),'Kalas',ch=0)
    k.box((0,.15,-.02),(1.44,.05,.05),'Kalas',ch=0); bitir(k,2.5)
def bebek():
    k=Kit('Bebek',98); r=k.r; k.lathe([(0,-.005),(.088,-.005),(.092,.01),(.06,.09),(.042,.16),(.05,.19),(.02,.215)],'BeyazBez',n=12,wob=.09,sq=(1,.85)); k.lathe([(.001,.2),(.045,.215),(.066,.26),(.063,.3),(.04,.34),(0,.35)],'Ten',n=12,sq=(1,.95))
    for s in(-1,1): k.lathe([(0,-.013),(.0135,0),(0,.013)],'Karanlik',c=(s*.026,.283,.056),n=7); k.tube([(s*.04,.185,0),(s*.085,.13,.03),(s*.095,.08,.06)],[.018,.015,.012],'BeyazBez',6); k.lathe([(0,-.014),(.014,0),(0,.014)],'Ten',c=(s*.097,.068,.065),n=6); k.tube([(s*.035,.02,.05),(s*.045,.015,.13)],[.02,.016],'Ten',6); k.lathe([(0,-.02),(.02,0),(0,.018)],'Deri',c=(s*.045,.018,.15),n=6)
    k.tube([(-.02,.247,.061),(0,.242,.066),(.02,.247,.061)],.003,'Karanlik',3); k.tube([(.035,.33,.04),(.02,.29,.066),(.03,.265,.062)],.0022,'Karanlik',3)
    for i in range(15): a=-2.6+i*.37-.0;
    for i in range(18): a=2.2+i*.12 if False else math.pi*.06+i*math.pi*.88/17+math.pi; k.tube([(0,.35,-.005),(.06*cs(a),.315,.06*sn(a)),(.075*cs(a),.25,.075*sn(a)),(.07*cs(a),.17+r.uniform(-.03,.03),.072*sn(a))],[.012,.014,.011,.003],'Saman',3,caps=False)
    bitir(k,1)
bank(); bebek()
def odun(no):
    k=Kit(f'Odun{no}',99+no); r=k.r; k.tube([(.0,-.5,0),(r.uniform(-.015,.015),0,r.uniform(-.015,.015)),(0,.5,0)],[.5,.485,.495],'Kabuk',11,capmat='Ahsap')
    for s in(-1,1):
        for q in(.33,.2,.1): k.lathe([(q-.012,s*.5004),(q+.012,s*.5004)],'KoyuAhsap',n=11)
    bitir(k,1.2)
odun(1); odun(2)

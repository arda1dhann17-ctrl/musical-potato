# Ev parcalari: pencere, kepenk, kapi, fener, baca, cicek, cuval, yatak, sandalye...
# kit.py calistirildiktan sonra ayni ortamda calisir
def sahne(n):
    s=bpy.data.scenes.get(n) or bpy.data.scenes.new(n); bpy.context.window.scene=s; return s
sahne('Evler'); F='Evler'
def pencere(name,kirik,seed):
    k=Kit(name,seed); r=k.r
    for x in(-.44,.44): k.box((x,0,.045),(.1,1.04,.1),'Kalas',ch=.012,jit=.003)
    k.box((0,.53,.055),(1.08,.11,.13),'Kalas',ch=.014,jit=.004); k.box((0,.6,.07),(1.18,.035,.19),'Kalas',rot=(8,0,0),ch=0)
    k.box((0,-.565,.1),(1.16,.07,.24),'Kalas',rot=(5,0,0),ch=.012,jit=.004); k.box((0,-.645,.04),(1.0,.09,.06),'Kalas',ch=0)
    for x in(-.4,.4): k.prism([(x-.03,-.6),(x+.03,-.6),(x+.03,-.74),(x-.03,-.7)],.0,.09,'Kalas',1)
    k.box((0,0,.06),(.05,.98,.045),'Kalas',ch=0); k.box((0,.12,.058),(.8,.04,.04),'Kalas',ch=0); k.box((0,-.2,.058),(.8,.04,.04),'Kalas',ch=0)
    k.box((0,0,.004),(.84,1.0,.008),'Karanlik' if kirik else 'Cam',ch=.001)
    if kirik:
        for x0 in(-.21,.21):
            for y0,hh in((.315,.17),(-.04,.14),(-.35,.14)):
                if r.random()<.3: continue
                # kenarda kalan cam kirigi
                a=r.randrange(4); P=[(-.18,-hh),(.18,-hh),(.18,hh),(-.18,hh)]; P=P[a:]+P[:a]; c=(r.uniform(-.06,.06),r.uniform(-.05,.05))
                q=[P[0],P[1],(P[1][0]*.4+c[0],P[1][1]*.3),c,(P[0][0]*.3+c[0]*2,P[0][1]*.55)]; k.prism([(x0+u,y0+v) for u,v in q],.03,.034,'Cam')
    k.done(F)
pencere('Pencere',False,3); pencere('PencereKirik',True,9)
def kepenk(name,kirik,seed):
    k=Kit(name,seed); r=k.r
    for i in range(4):
        if kirik and i==2: k.box((-.185+i*.123,-.33,0),(.115,.34,.028),'KoyuAhsap',ch=0,jit=.004); continue
        l=1.02+r.uniform(-.03,.03); k.box((-.185+i*.123,r.uniform(-.01,.01),0),(.117,l,.028),'KoyuAhsap',ch=0,jit=.004)
    for y in(-.34,.34): k.box((0,y,.026),(.48,.075,.026),'Kalas',ch=0,jit=.003)
    k.box((0,0,.024),(.07,.74,.022),'Kalas',rot=(0,0,-31),ch=0)
    for y in(-.34,.34):
        k.box((.05,y,.043),(.36,.03,.008),'Demir',ch=0)
    k.done(F)
kepenk('Kepenk',False,4); kepenk('KepenkKirik',True,6)
def kapi():
    k=Kit('KapiKanat',11); r=k.r; x=.02
    for i,w in enumerate((.25,.22,.24,.21,.24)):
        k.box((x+w/2,1.09+r.uniform(-.006,.006),0),(w-.006,2.15,.055),'KoyuAhsap',ch=.009,jit=.002); x+=w
    for z in(1,-1):
        for y in(.32,1.1,1.88): 
            if z<0: k.box((.6,y,z*.04),(1.08,.13,.03),'Kalas',ch=0)
        if z<0: k.box((.6,.71,-.038),(.12,1.0,.026),'Kalas',rot=(0,0,-52),ch=0); k.box((.6,1.49,-.038),(.12,1.0,.026),'Kalas',rot=(0,0,-52),ch=0)
    for y in(.32,1.88):  # dovme demir mentese
        k.prism([(.0,y-.035),(.62,y-.022),(.72,y-.05),(.82,y),(.72,y+.05),(.62,y+.022),(.0,y+.035)],.026,.038,'Demir')
        for xx in(.08,.25,.42,.58,.74): k.lathe([(.016,0),(.011,.008),(0,.011)],'Demir',c=(0,0,0),n=6) if False else k.cyl((xx,y,.042),.026,.014,'Demir',rot=(90,0,0),n=4,d2=.012)
        k.cyl((0,y,.02),.035,.13,'Demir',n=6)
    for z in(1,-1):
        zz=.036 if z>0 else -.033; k.box((1.06,1.05,zz),(.09,.24,.012),'Demir',ch=.004)
        k.tube([(1.06+.055*math.sin(a),1.03+.055*math.cos(a)-.02,zz+z*.022) for a in [i*2*math.pi/8 for i in range(9)]],.0085,'Demir',4,caps=False); k.cyl((1.06,1.07,zz+z*.014),.03,.03,'Demir',rot=(90,0,0),n=6)
    k.box((1.06,.965,.043),(.014,.034,.004),'Karanlik',ch=.001)
    for i in range(4): k.cyl((.16+r.random()*.9,r.choice((.3,1.1,1.9))+r.uniform(-.03,.03),.03),.014,.01,'Demir',rot=(90,0,0),n=4)
    k.done(F)
kapi()
def fener(name,cam):
    k=Kit(name,5)
    k.box((0,.33,-.4),(.06,.22,.02),'Demir',ch=.004); k.tube([(0,.3,-.4),(0,.33,-.28),(0,.38,-.12),(0,.385,-.02),(0,.36,.0)],.0125,'Demir',4); k.tube([(0,.23,-.4),(0,.26,-.3),(0,.34,-.2)],.009,'Demir',3)
    k.tube([(.024*math.sin(a),.318+.028*math.cos(a),0) for a in [i*2*math.pi/8 for i in range(9)]],.006,'Demir',3,caps=False)
    k.lathe([(.16,.14),(.155,.155),(.06,.235),(.04,.28),(0,.29)],'Demir',n=6,smooth=False)
    k.lathe([(.11,-.165),(.135,-.15),(.135,-.13),(.1,-.125)],'Demir',n=6,smooth=False)
    k.lathe([(.088,-.128),(.1,0),(.098,.142)],cam,n=6,smooth=False)
    for i in range(6): a=i*math.pi/3; k.tube([(.098*math.cos(a),-.135,.098*math.sin(a)),(.11*math.cos(a),0,.11*math.sin(a)),(.108*math.cos(a),.145,.108*math.sin(a))],.007,'Demir',3)
    k.tube([(.107*math.cos(i*math.pi/3),.02,.107*math.sin(i*math.pi/3)) for i in range(7)],.004,'Demir',3,caps=False)
    k.done(F)
fener('Fener','Isik'); fener('FenerSonuk','Cam')
def baca():  # ust ucu y=0, asagi dogru 2.6 m
    k=Kit('Baca',8); r=k.r; y=0; 
    k.box((0,-.06,0),(.8,.12,.8),'KoyuTas',ch=.03,jit=.012); k.box((0,-.16,0),(.7,.09,.7),'KoyuTas',ch=.02,jit=.008)
    P=[];N=8
    for i in range(N):
        h=(2.45)/N; w=.6+r.uniform(-.02,.025)+(.0 if i<7 else .02); k.box((r.uniform(-.01,.01),-.2-h*(i+.5),r.uniform(-.01,.01)),(w,h-.004,w+r.uniform(-.015,.015)),'Tas',rot=(0,r.uniform(-1.5,1.5),0),ch=.022,jit=.008)
    for x,h in((-.15,.34),(.16,.26)): k.lathe([(.11,0),(.115,.03),(.095,.05),(.085,h-.05),(.105,h-.03),(.105,h),(.075,h),(.07,h-.12)],'Kiremit',c=(x,-.01,r.uniform(-.05,.05)),n=7)
    k.done(F)
baca()
def cicek():  # pencere altı kutusu; merkez = kutu merkezi
    k=Kit('CicekKutusu',12); r=k.r
    for z in(-.1,.1): k.box((0,0,z),(.9,.18,.022),'Ahsap',ch=0)
    for x in(-.44,.44): k.box((x,0,0),(.022,.18,.2),'Ahsap',ch=0)
    k.box((0,.05,0),(.86,.03,.18),'Toprak')
    for i in range(12):
        x,z=r.uniform(-.4,.4),r.uniform(-.06,.07); h=r.uniform(.1,.24); dx,dz=r.uniform(-.1,.1),r.uniform(-.02,.14); d=r.uniform(.0,.12)
        k.tube([(x,.06,z),(x+dx*.6,.06+h,z+dz*.5),(x+dx*1.2,.06+h-d,z+dz)],[.005,.004,.0],'KuruAgac' if i%3==0 else 'Yaprak',3,caps=False)
        if i%2==0:
            a=r.uniform(0,360); k.push((x+dx*.6,.06+h,z+dz*.5),(r.uniform(-50,50),a,r.uniform(-30,30))); k.prism([(0,-.05),(.028,0),(0,.06),(-.028,0)],0,.003,'Yaprak'); k.pop()
    k.done(F)
cicek()
def cuval():
    k=Kit('Cuval',14); w=lambda a,y: .05*math.sin(a*2+y*5)+.035*math.sin(a*5+y*9)+(.05*math.sin(a*9) if y>.42 else 0)
    k.lathe([(.17,0),(.25,.03),(.275,.12),(.27,.25),(.24,.37),(.17,.46),(.085,.52),(.062,.555),(.085,.6),(.115,.65),(.08,.655),(.03,.6)],'Cuval',n=11,sq=(1,.84),lump=w)
    k.tube([(.07*math.cos(a),.553+.006*math.sin(a*2),.06*math.sin(a)) for a in [i*2*math.pi/10 for i in range(11)]],.012,'Ip',5,caps=False); k.tube([(.06,.55,.03),(.12,.5,.07),(.15,.4,.1)],.007,'Ip',4)
    k.done(F)
cuval()
def yatak():  # bas ucu -Z
    k=Kit('Yatak',15); r=k.r
    for x in(-.45,.45):
        k.box((x,.28,0),(.05,.16,1.9),'KoyuAhsap',ch=.012,jit=.003)
        k.box((x,.5,-.96),(.08,1.0,.08),'KoyuAhsap',ch=.014); k.lathe([(.03,0),(.05,.03),(.045,.07),(0,.1)],'KoyuAhsap',c=(x,1.0,-.96),n=5)
        k.box((x,.32,.95),(.08,.64,.08),'KoyuAhsap',ch=.014); k.lathe([(.03,0),(.05,.03),(.045,.07),(0,.1)],'KoyuAhsap',c=(x,.64,.95),n=5)
    for y in(.45,.62,.79): k.box((0,y,-.96),(.84,.14,.035),'KoyuAhsap',ch=0)
    k.box((0,.92,-.96),(.86,.1,.05),'KoyuAhsap',ch=.014); k.box((0,.46,.95),(.84,.2,.035),'KoyuAhsap',ch=0)
    k.sheet(lambda u,v:(-.43+.86*u,.35+.13*min(1,6*min(u,1-u))**.5*min(1,12*min(v,1-v)+.2)**.5+.012*math.sin(u*9+v*4),-.92+1.82*v),4,5,'BeyazBez',(.9,1.8),-.14)
    k.sheet(lambda u,v:(-.26+.52*u,.5+.1*(math.sin(math.pi*u)**.5)*(math.sin(math.pi*v)**.5)+.01*math.sin(u*8),-.86+.34*v),4,4,'BeyazBez',(.5,.34),-.03)
    def yor(u,v):
        e=abs(u-.5)*2; x=-.53+1.06*u; dr=max(0,(e-.8)/.2); return (x*(1-.05*dr)+.02*math.sin(v*7),.53-.2*dr**1.3-.0+.022*math.sin(u*11+v*5)+.018*math.sin(v*13+u*3)-.04*max(0,v-.9)*10*.3,-.28+.04*math.sin(u*6)+1.16*v)
    k.sheet(yor,10,7,'Cuval',(1.2,1.2),.02)
    k.done(F)
yatak()
def sandalye():
    k=Kit('Sandalye',16); r=k.r
    for i in range(3): k.box((-.14+i*.14,.45,0),(.135,.03,.42),'Ahsap',ch=0)
    for x in(-.18,.18):
        k.tube([(x,0,.18),(x*.96,.44,.17)],[.019,.025],'KoyuAhsap',5); k.tube([(x,0,-.2),(x*.97,.44,-.18),(x,.75,-.2),(x*1.02,1.0,-.25)],[.019,.025,.022,.018],'KoyuAhsap',5)
        k.tube([(x*.98,.18,.175),(x*.98,.18,-.19)],.011,'KoyuAhsap',4)
    k.tube([(-.17,.25,.175),(.17,.25,.175)],.011,'KoyuAhsap',4)
    for y,h in((.93,.1),(.75,.07),(.6,.07)): k.box((0,y,-.2-.05*(y-.6)/.35),(.37,h,.02),'Ahsap',rot=(-6,0,0),ch=0)
    k.done(F)
sandalye()
for i,n in enumerate(('Pencere','PencereKirik','Kepenk','KepenkKirik','KapiKanat','Fener','FenerSonuk','Baca','CicekKutusu','Cuval','Yatak','Sandalye')): bpy.data.objects[n].location.x=-(i*1.5); bpy.data.objects[n].location.z={'Baca':2.6,'Pencere':1.2,'PencereKirik':1.2,'Kepenk':1.2,'KepenkKirik':1.2,'Fener':1.2,'FenerSonuk':1.2,'CicekKutusu':1.2}.get(n,0)

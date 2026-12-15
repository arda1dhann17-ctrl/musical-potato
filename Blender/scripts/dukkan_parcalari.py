# Dukkan: tezgah, raflar, tabela, asili esyalar, sepet
def sahne(n):
    s=bpy.data.scenes.get(n) or bpy.data.scenes.new(n); bpy.context.window.scene=s; return s
sahne('Dukkan'); F='Dukkan'
def kavanoz(k,x,y,z,r,h,ic,kapak='Ahsap'):
    k.lathe([(r*.9,0),(r,.02),(r,h*.72),(r*.72,h*.86),(r*.72,h*.9)],ic,c=(x,y,z),n=8); k.lathe([(r*.8,h*.88),(r*.84,h*.9),(r*.8,h)],kapak,c=(x,y,z),n=8)
def sise(k,x,y,z,r,h,m='Cam'):
    k.lathe([(r,0),(r,h*.55),(r*.35,h*.75),(r*.32,h*.94)],m,c=(x,y,z),n=7); k.cyl((x,y+h*.97,z),r*.55,h*.08,'Ahsap',n=5)
def mumluk(k,x,y,z,h=.12):
    k.lathe([(.055,0),(.06,.012),(.02,.018),(.022,.04)],'Demir',c=(x,y,z),n=8); k.lathe([(.019,.02),(.017,.02+h*.8),(.012,.02+h)],'BeyazBez',c=(x,y,z),n=7); k.lathe([(.004,0),(.0085,.016),(0,.05)],'Mum',c=(x,y+.02+h,z),n=5)
def halat(k,x,y,z,r=.1,t=.016,tur=3,rot=(0,0,0)):
    k.push((x,y,z),rot)
    for i in range(tur): k.tube([((r-i*.006)*math.cos(a),i*t*1.7+t,(r-i*.006)*math.sin(a)) for a in [j*2*math.pi/10 for j in range(11)]],t,'Ip',5,caps=False)
    k.pop()
def tezgah():  # orijin: tezgahin yer hizasindaki ortasi
    k=Kit('Tezgah',21); r=k.r
    for i in range(4): k.box((r.uniform(-.015,.015),1.145+r.uniform(-.003,.003),-.36+i*.24),(3.66+r.uniform(-.04,.04),.055,.234),'KoyuAhsap',ch=.012,jit=.003)
    n=15; w=3.36/n
    for i in range(n): k.box((-1.68+w*(i+.5),.56,.375),(w-.006,.98,.03),'Ahsap',ch=0)
    for s in(-1,1):
        for j in range(3): k.box((s*1.66,.56,-.27+j*.26),(.03,.98,.254),'Ahsap',ch=0)
        for z in(-.36,.38): k.box((s*1.66,.56,z),(.12,1.12,.12),'Kalas',ch=.015,jit=.003)
    k.box((0,.1,.4),(3.3,.2,.04),'Kalas',ch=.01); k.box((0,1.05,.4),(3.3,.12,.045),'Kalas',ch=.01); k.box((0,.56,.398),(.12,.8,.04),'Kalas',ch=.01)
    for s in(-1,1): k.box((s*.84,.56,.394),(.07,1.06,.03),'Kalas',rot=(0,0,s*58),ch=0)
    # sarkan ortu
    k.sheet(lambda u,v:(-1.22+.62*u+.015*math.sin(v*9),(1.178 if v<.55 else 1.178-(v-.55)*.95-.05*abs(math.sin(u*9))*(v>.9)),-.40+v*1.56 if v<.55 else .462+.012*math.sin(u*14)),9,9,'Cuval',(.62,1.2),.008)
    y=1.175
    # kasa
    k.box((-.98,y+.095,-.02),(.34,.17,.27),'Kalas',ch=.012); k.box((-.98,y+.19,-.02),(.36,.025,.29),'KoyuAhsap',ch=.006); k.box((-.98,y+.07,.12),(.28,.09,.015),'Ahsap',ch=0); k.cyl((-.98,y+.07,.135),.028,.02,'Altin',rot=(90,0,0),n=6)
    k.tube([(-.80,y+.1,-.02),(-.765,y+.1,-.02),(-.765,y+.17,-.02),(-.73,y+.17,-.02)],.008,'Demir',5)
    for i in range(5): k.cyl((-.72+r.uniform(-.05,.05),y+.006,.16+r.uniform(-.06,.06)),.03,.006,'Altin',n=8)
    # terazi
    k.lathe([(.1,0),(.1,.018),(.03,.035),(.016,.06),(.013,.38),(.022,.40),(0,.43)],'Altin',c=(1.28,y,-.02),n=9); k.tube([(1.02,y+.375,-.02),(1.15,y+.405,-.02),(1.28,y+.39,-.02),(1.41,y+.365,-.02),(1.54,y+.325,-.02)],.009,'Altin',5)
    for x,yy in((1.02,.375),(1.54,.325)):
        for a in(0,2.1,4.2): k.tube([(x,y+yy,-.02),(x+.085*math.cos(a),y+yy-.25,-.02+.085*math.sin(a))],.003,'Demir',3,caps=False)
        k.lathe([(.0,0),(.06,.006),(.095,.025),(.09,.027),(.055,.012),(0,.008)],'Altin',c=(x,y+yy-.272,-.02),n=10)
    for x,h in((1.52,.06),(1.58,.045)): k.lathe([(.022,0),(.022,h*.7),(.009,h*.8),(.013,h)],'Demir',c=(x,y,.22),n=7)
    # defter ve hokka
    for s in(-1,1): k.sheet(lambda u,v,s=s:(.79+s*u*.17,y+.012+.02*math.sin(math.pi*min(1,u*1.1))**.6,.02+(v-.5)*.25),4,1,'Kagit',(.17,.25),.006,smooth=False)
    k.box((.79,y+.005,.02),(.37,.01,.27),'Deri',ch=0)
    for i in range(7):
        for s in(-1,1): k.box((.79+s*.085,y+.0385,-.065+i*.026),(.105-.02*(i%3),.0012,.003),'Karanlik',ch=0)
    k.lathe([(.03,0),(.032,.03),(.015,.04),(.017,.05)],'Cam',c=(1.02,y,.1),n=7); k.tube([(1.02,y+.03,.1),(1.05,y+.16,.08),(1.06,y+.24,.07)],.004,'Kagit',3)
    mumluk(k,.52,y,.24,.10); mumluk(k,-.55,y,.22,.06)
    kavanoz(k,-1.50,y,-.15,.075,.21,'Yiyecek'); kavanoz(k,-1.33,y,-.2,.065,.18,'Cam'); sise(k,-1.62,y,.02,.04,.25); sise(k,-.36,y,-.22,.035,.2)
    for x,z,a in((-1.52,.16,20),(-1.36,.2,-15)): k.push((x,y+.045,z),(0,a,0)); k.lathe([(0,-.045),(.05,-.04),(.062,0),(.045,.03),(0,.038)],'Deri',n=9,sq=(1.7,1),wob=.04); k.pop()
    k.done(F)
tezgah()
def raf(name,seed):
    k=Kit(name,seed); r=k.r
    for s in(-1,1): k.box((s*.61,1.2,0),(.04,2.4,.40),'KoyuAhsap',ch=.008)
    for i in range(5): k.box((-.48+i*.24,1.2,-.185),(.234,2.36,.018),'KoyuAhsap',ch=0)
    Y=[.34,.9,1.5,2.1]
    for y in Y: k.box((0,y,0),(1.2,.035,.40),'Ahsap',ch=.006,jit=.002); k.box((0,y+.045,.19),(1.2,.014,.012),'Kalas',ch=0)
    k.box((0,2.42,.02),(1.36,.05,.48),'Kalas',ch=.012)
    for q,y in enumerate(Y):
        x=-.52; y+=.018
        while x<.48:
            t=r.choice(['k','k','s','s','b','t','m','h','z'] if q else ['b','b','c','h']); z=r.uniform(-.05,.05)
            if t=='k': R=r.uniform(.055,.075); kavanoz(k,x+R,y,z,R,r.uniform(.17,.26),r.choice(['Yiyecek','Cam','Cam','Toprak']),r.choice(['Ahsap','Demir'])); x+=2*R+.02
            elif t=='s':
                for j in range(r.choice((2,3))): sise(k,x+.04,y,z+r.uniform(-.03,.06),.036,r.uniform(.2,.3)); x+=.085
            elif t=='b': w,h=r.uniform(.16,.24),r.uniform(.13,.2); k.box((x+w/2,y+h/2,z),(w,h,.24),r.choice(['Ahsap','Kalas']),rot=(0,r.uniform(-8,8),0),ch=0); k.box((x+w/2,y+h*.5,z+.122),(w*.6,h*.4,.004),'Kagit',ch=0); x+=w+.03
            elif t=='t':
                for j in range(3): k.box((x+.11,y+.025+j*.05,z),(.22-j*.01,.046,.24),['Cuval','BeyazBez','Ceket'][(j+seed)%3],rot=(0,r.uniform(-5,5),0),ch=.015)
                x+=.25
            elif t=='m':
                for j in range(4): k.cyl((x+.03+(j%2)*.045,y+.075,z+(j//2)*.05),.032,.15,'BeyazBez',n=6,d2=.028)
                x+=.12
            elif t=='h': halat(k,x+.1,y,z,.085,.015,3); x+=.22
            elif t=='c': k.lathe([(.10,0),(.14,.05),(.15,.16),(.13,.2)],'Cuval',c=(x+.14,y,z),n=9,wob=.06); x+=.3
            elif t=='z': k.lathe([(.05,0),(.058,.01),(.058,.11),(.05,.115)],'Demir',c=(x+.06,y,z),n=8); k.lathe([(.05,.0),(.056,.01),(.056,.10),(.05,.105)],'Pas',c=(x+.06,y+.117,z+.01),n=8); x+=.14
    k.done(F)
raf('RafSol',31); raf('RafSag',44)
def tabela():
    k=Kit('Tabela',23)
    for i,(y,h) in enumerate(((.22,.22),(0,.22),(-.22,.22))): k.box((0,y,0),(2.72,h-.004,.05),'KoyuAhsap',ch=.006,jit=.002)
    for y in(-.335,.335): k.box((0,y,.012),(2.84,.07,.1),'Kalas',ch=.012,jit=.003)
    for x in(-1.365,1.365): k.box((x,0,.012),(.08,.74,.1),'Kalas',ch=.012,jit=.003)
    for x in(-1.1,1.1):  # sacaga tutturan demirler
        k.box((x,0,-.032),(.06,.74,.012),'Demir',ch=0); k.box((x,.374,.01),(.06,.012,.1),'Demir',ch=0); k.box((x,-.3,-.13),(.06,.012,.2),'Demir',ch=0)
    k.done(F)
tabela()
def asili():  # orijin: kirisin ortasi; esyalar asagi sarkar
    k=Kit('AsiliEsya',24); r=k.r
    k.box((0,0,0),(7.1,.13,.11),'Kalas',ch=.015,jit=.004)
    def ip(x,l): k.tube([(x,-.06,.0),(x,-l,.0)],.005,'Ip',3,caps=False)
    def tava(x,l,R): ip(x,l); k.tube([(x,-l,0),(x,-l-.2,0)],.009,'Demir',5); k.push((x,-l-.2-R,0),(90,0,0)); k.lathe([(R*.8,-.02),(R,.02),(R*.95,.02),(R*.75,-.01),(0,-.012)],'Demir',n=12); k.pop()
    def sarmisak(x,l):
        ip(x,l)
        for i in range(9): a=i*2.1; k.lathe([(0,-.028),(.027,-.012),(.024,.008),(.006,.028),(0,.034)],'BeyazBez',c=(x+.028*math.cos(a),-l-.02-i*.032,.028*math.sin(a)),n=6)
    def ot(x,l):
        ip(x,l)
        for i in range(9): a=i*.7; s=r.uniform(.04,.09); k.tube([(x,-l,0),(x+s*.5*math.cos(a),-l-.14,s*.5*math.sin(a)),(x+s*math.cos(a),-l-r.uniform(.22,.32),s*math.sin(a))],[.006,.011,.002],r.choice(['KuruAgac','Saman']),3,caps=False)
    def et(x,l): ip(x,l); k.lathe([(0,-.36),(.05,-.35),(.085,-.27),(.07,-.17),(.03,-.07),(.018,-.02),(0,0)],'Deri',c=(x,-l,0),n=9,wob=.1)
    def balik(x,l): ip(x,l); k.lathe([(.0,-.27),(.018,-.25),(.034,-.17),(.026,-.08),(.008,-.035),(.032,0),(0,.0)],'Demir',c=(x,-l,0),n=7,sq=(1,.4))
    tava(-1.95,.10,.115); tava(-1.62,.12,.09); sarmisak(-1.32,.12); ot(-2.28,.1); balik(-1.1,.14); balik(-1.0,.11)
    et(1.18,.12); sarmisak(1.46,.1); ot(1.72,.1); ot(1.95,.12); tava(2.25,.1,.1)
    k.push((.0,-.2,.0),(90,0,0)); k.pop(); halat(k,2.95,-.21,0,.11,.013,3,(90,0,0)); halat(k,-2.95,-.22,0,.12,.013,3,(90,0,0))
    k.done(F)
asili()
def sepet(name,ic,seed):
    k=Kit(name,seed); r=k.r
    k.lathe([(.17,0),(.2,.02),(.235,.2),(.25,.22),(.235,.235),(.215,.2),(.19,.12)],'Ip',n=12)
    for y,R in((.07,.213),(.14,.228)): k.tube([(R*math.cos(a),y,R*math.sin(a)) for a in [j*2*math.pi/12 for j in range(13)]],.009,'Ahsap',4,caps=False)
    for i in range(17):
        a=r.uniform(0,6.28); q=.16*math.sqrt(r.random()); R=r.uniform(.04,.052); k.lathe([(0,-R*.9),(R*.75,-R*.6),(R,0),(R*.75,R*.6),(0,R*.85)],ic,c=(q*math.cos(a),.19+r.uniform(0,.05)+(.16-q)*.25,q*math.sin(a)),n=6,sq=(1,1.15))
    k.done(F)
sepet('SepetPatates','Deri',25); sepet('SepetElma','Kiremit',26)
for n,x,y in(('Tezgah',0,0),('RafSol',-2.6,0),('RafSag',2.6,0),('Tabela',0,3.4),('AsiliEsya',0,2.9),('SepetPatates',-4,0),('SepetElma',4,0)): bpy.data.objects[n].location=(-x,-.9 if n=='Tezgah' else (0 if 'Raf' in n else -1.8),y)

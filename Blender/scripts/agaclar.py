# Orman: camlar, kuru agaclar, yaprakli agaclar, cali, kayalar, kutukler. _Uzak = uzaktan gorunen hafif hali
def sahne(n):
    s=bpy.data.scenes.get(n) or bpy.data.scenes.new(n); bpy.context.window.scene=s; return s
sahne('Orman'); F='Harita'; X=[0]
def bitir(k,dx=5): o=k.done(F); o.location=(X[0],0,0); X[0]+=dx
nrm=lambda v:np.array(v,float)/(np.linalg.norm(v)+1e-9)
def cam(no,seed,uzak=False):
    k=Kit(f'Cam{no}'+('_Uzak' if uzak else ''),seed); r=random.Random(seed); k.merkez=3.2; k.tac=2.; H=r.uniform(6.6,7.4); ex,ez=r.uniform(-.15,.15),r.uniform(-.15,.15)
    g=lambda y:np.array([ex*math.sin(y/H*2.6),y,ez*math.sin(y/H*2.1)]); ys=[-.25,.12,.8,2.6,4.8,H*.97] if not uzak else [-.25,1.5,H*.95]
    k.tube([g(y) for y in ys],[.30,.21,.185,.135,.075,.012] if not uzak else [.23,.18,.012],'Kabuk',8 if not uzak else 4,caps=False)
    n=6 if uzak else 12
    if not uzak:
        for i in range(6): a=r.uniform(0,6.28); y=r.uniform(.6,1.5); l=r.uniform(.25,.7); k.tube([g(y),g(y)+[math.cos(a)*l,-.05*l,math.sin(a)*l]],[.022,.006],'KuruAgac',3,caps=False)
    for i in range(n):
        t=i/(n-1); y=1.35+(H-1.75)*t**.92; L=(1.95*(1-t)**.8+.38)*r.uniform(.88,1.1); m=5 if uzak else (6 if t<.7 else 5); a0=r.uniform(0,6.28)
        for j in range(m):
            a=a0+j*6.283/m+r.uniform(-.22,.22); l=L*r.uniform(.8,1.15); d=np.array([math.cos(a),0,math.sin(a)]); tw=r.uniform(-.35,.35); sd=nrm(np.array([-d[2],tw,d[0]]))*l*(.44 if not uzak else .62)
            dr=.42-.55*t+r.uniform(-.08,.08); p=g(y+r.uniform(-.12,.12)); rows=[(p,sd),(p+d*l*.55+[0,-dr*l*.38,0],sd),(p+d*l+[0,-dr*l*1.02,0],sd)]
            k.dal(rows if not uzak else [rows[0],rows[2]],'CamDal',(.22,.78))
    for a in(0,1.57): s_=np.array([math.cos(a),0,math.sin(a)])*.3; k.dal([(g(H-.95),s_),(g(H)+[0,.12,0],s_*.9)],'CamDal',(.22,.78))
    bitir(k)
def dallan(k,r,p,d,l,w,kat,mat,uc,nk,uzak,egri=.28):
    P=[np.array(p,float)];W=[w];d=nrm(d); s=2 if uzak or kat<1 else 3
    for i in range(s): d=nrm(d+np.array([r.uniform(-egri,egri),r.uniform(-.08,.2),r.uniform(-egri,egri)])); P.append(P[-1]+d*l/s); W.append(w*(1-.5*(i+1)/s))
    if kat==0: W[-1]=.004
    k.tube(P,W,mat,(5 if kat>1 else 4 if kat else 3) if not uzak else 3,caps=False); uc.append((P[-1],kat))
    if kat<=0: return
    for j in range(nk):
        t=r.uniform(.45,1.) if j else 1.; f=t*(len(P)-1); fi=min(int(f),len(P)-2); q=P[fi]+(P[fi+1]-P[fi])*(f-fi); a=r.uniform(0,6.28); e=nrm(d+np.array([math.cos(a),r.uniform(.0,.5),math.sin(a)])*.85)
        dallan(k,r,q,e,l*r.uniform(.55,.8),W[-1]*(.95 if t==1. else .75),kat-1,mat,uc,nk,uzak,egri)
def kuru(no,seed,uzak=False):
    k=Kit(f'KuruAgac{no}'+('_Uzak' if uzak else ''),seed); r=random.Random(seed); P=[np.array([0,-.25,0]),np.array([0,.15,0])]; W=[.40,.26]; 
    for i in range(5): P.append(P[-1]+[r.uniform(-.12,.12),.72,r.uniform(-.12,.12)]); W.append(.235-.032*i)
    k.tube(P if not uzak else P[::3]+[P[-1]],W if not uzak else W[::3]+[W[-1]],'KuruAgac',9 if not uzak else 4,caps=False); u=[]
    if not uzak:
        for i in range(5): a=i*1.26+r.uniform(-.3,.3); k.tube([(math.cos(a)*.12,.28,math.sin(a)*.12),(math.cos(a)*.34,.08,math.sin(a)*.34),(math.cos(a)*.68,-.14,math.sin(a)*.68)],[.12,.09,.03],'KuruAgac',5,caps=False)
        k.lathe([(.001,-.02),(.085,-.02),(.10,0),(.085,.015)],'Karanlik',c=(0,0,0),n=7) if False else None
    for i in range(7):
        t=r.uniform(.45,1) if i>1 else 1.; q=3+int(t*(len(P)-4)); a=i*2.4+r.uniform(-.4,.4); e=[math.cos(a),r.uniform(.45,1.1),math.sin(a)]; dallan(k,r,P[q],e,r.uniform(1.0,1.6),W[q]*.62,1 if uzak else 2,'KuruAgac',u,2 if uzak or i>3 else 3,uzak,.42)
    bitir(k)
def yaprakli(no,seed,uzak=False):
    k=Kit(f'Agac{no}'+('_Uzak' if uzak else ''),seed); r=random.Random(seed); k.merkez=3.6; k.tac=2.2; P=[np.array([0,-.25,0]),np.array([0,.15,0])]; W=[.38,.25]
    for i in range(4): P.append(P[-1]+[r.uniform(-.1,.1),.62,r.uniform(-.1,.1)]); W.append(.225-.02*i)
    k.tube(P if not uzak else [P[0],P[-1]],W if not uzak else [.25,.15],'Kabuk',9 if not uzak else 4,caps=False); u=[]
    for i in range(6): a=i*1.05+r.uniform(-.3,.3); dallan(k,r,P[-1-(i%2)],[math.cos(a),r.uniform(.5,1.3),math.sin(a)],r.uniform(1.1,1.5),.11,1,'Kabuk',u,3,uzak)
    C=[p for p,q in u if q==0]+[p for p,q in u if q==1]; r.shuffle(C); C=C[:12 if uzak else 22]
    for p in C:
        z=r.uniform(.75,1.05)*(1.35 if uzak else 1); a=r.uniform(0,3.14); up=nrm([r.uniform(-.5,.5),1,r.uniform(-.5,.5)])
        for b in((0,) if uzak else (0,1.57)): sd=np.array([math.cos(a+b),r.uniform(-.2,.2),math.sin(a+b)])*z; k.dal([(p+up*z*1.15,sd),(p-up*z*.75,sd)],'YaprakDal',(0,1),True)
    bitir(k)
def cali(no,seed):
    k=Kit(f'Cali{no}',seed); r=random.Random(seed); k.merkez=.2; k.tac=.7
    for i in range(6): a=i*1.05+r.uniform(-.2,.2); k.tube([(0,-.05,0),(math.cos(a)*.3,.35,math.sin(a)*.3),(math.cos(a)*.6,.6+r.uniform(0,.3),math.sin(a)*.6)],[.022,.014,.004],'Kabuk',3,caps=False)
    for i in range(9): a=i*2.4; q=.12+.36*(i/8); z=r.uniform(.42,.62); c=np.array([math.cos(a)*q,0,math.sin(a)*q]); sd=np.array([math.cos(a+1.2+r.uniform(-.4,.4)),0,math.sin(a+1.2)])*z; ln=np.array([math.cos(a),0,math.sin(a)])*r.uniform(.1,.35); k.dal([(c+ln+[0,z*1.6,0],sd),(c-[0,.12,0],sd)],'YaprakDal',(0,1),True)
    bitir(k,3)
def kaya(no,seed):
    r=random.Random(seed); bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=3,radius=.5); from mathutils import noise as N, Vector as V_
    cut=[(nrm([r.uniform(-1,1),r.uniform(-.3,1),r.uniform(-1,1)]),r.uniform(.3,.42)) for _ in range(8)]; P=[]
    for v in bm.verts:
        p=np.array([v.co.x,v.co.y,v.co.z]); p*=1+.22*N.noise(V_(p*2.2+seed))
        for n,d in cut: e=p@n-d; p=p-n*max(0,e)*.92
        p=p*(1+.05*N.noise(V_(p*9+seed))); p[1]*=.8; P.append(p)
    k=Kit(f'Kaya{no}',seed); Fs=[]
    for f in bm.faces:
        i=[v.index for v in f.verts]; a,b,c=[P[q] for q in i]; n=np.abs(np.cross(b-a,c-a)); ax=int(n.argmax()); u,w=[q for q in range(3) if q!=ax]; Fs.append((i,[(P[q][u]*.55+seed*.37,P[q][w]*.55) for q in i],'Kaya',False))
    bm.free(); k.add(P,Fs); m=k.name; o=k.done(F); mo=o.modifiers.new('d','DECIMATE'); mo.ratio=.3; bpy.context.view_layer.objects.active=o; bpy.ops.object.modifier_apply(modifier='d')
    me=o.data; me.shade_smooth(); me.set_sharp_from_angle(angle=math.radians(38)); bpy.ops.export_scene.fbx(filepath=PROJ+'/Assets/_Proje/Models/Harita/'+m+'.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,bake_anim=False,mesh_smooth_type='OFF',use_tspace=False); print(m,len(me.polygons),'ucgen son'); o.location=(X[0],0,0); X[0]+=2
def mantar(k,r,p,h):
    k.tube([p,np.array(p)+[r.uniform(-.01,.01),h,0]],[h*.16,h*.12],'Kagit',5,caps=False); k.lathe([(h*.55,0),(h*.5,h*.16),(h*.28,h*.32),(0,h*.38)],'Deri',c=(p[0],p[1]+h*.9,p[2]),n=7)
def kutuk():
    k=Kit('Kutuk',3); r=k.r; lm=lambda a,y:(.28*max(0,math.cos(a*5+1))**3*max(0,1-y/.32))
    k.lathe([(.40,-.12),(.37,.06),(.345,.2),(.335,.42),(.33,.49)],'Kabuk',n=16,lump=lm); k.lathe([(.325,.485),(.29,.505),(0,.5)],'Ahsap',n=14)
    for i in range(4): a=r.uniform(0,6.28); k.box((math.cos(a)*.27,.52,math.sin(a)*.27),(.05,r.uniform(.05,.16),.02),'Ahsap',rot=(0,-math.degrees(a)+90,0),ch=0,taper=.3)
    for i in range(5): a=1+i*.22; mantar(k,r,(math.cos(a)*(.43+.05*(i%2)),.0,math.sin(a)*(.43+.05*(i%2))),r.uniform(.06,.11))
    bitir(k,2)
def devrik():  # 4 m, z boyunca
    k=Kit('DevrikKutuk',5); r=k.r; n=9; pts=[(.05*math.sin(i),.27+.03*math.cos(i*1.7),-2+i*4/(n-1)) for i in range(n)]; k.tube(pts,[.33,.30,.31,.29,.30,.28,.27,.26,.24],'Kabuk',11,capmat='KoyuAhsap')
    for i in range(6): a=r.uniform(.3,2.8); z=r.uniform(-1.7,1.8); l=r.uniform(.12,.5); k.tube([(math.cos(a)*.2,.27+math.sin(a)*.2,z),(math.cos(a)*(.28+l),.27+math.sin(a)*(.28+l),z+.1)],[.045,.02],'Kabuk',5)
    for i in range(9): a=r.uniform(0,6.28); k.box((math.cos(a)*.2,.27+math.sin(a)*.2,-2.05),(.05,.04,r.uniform(.1,.35)),'KoyuAhsap',ch=0,taper=.3)
    for z,w in((-1.1,.5),(.4,.7),(1.4,.35)): k.sheet(lambda u,v,z=z,w=w:(.315*math.cos(.6+2*u)*(1+.04*math.sin(v*9)),.28+.315*math.sin(.6+2*u)+.01*math.sin(u*9),z+(v-.5)*w*(1-.5*abs(u-.5)*2)),5,4,'Yosun',(.6,w),.018)
    for i in range(6): mantar(k,r,(.3+r.uniform(0,.12),.0,-.2+i*.12),r.uniform(.06,.12))
    bitir(k,3)
for u in(False,True):
    for i,s in enumerate((11,12,13)): cam(i+1,s,u)
    for i,s in enumerate((21,22,25)): kuru(i+1,s,u)
    for i,s in enumerate((31,32)): yaprakli(i+1,s,u)
cali(1,41); cali(2,42)
for i in range(4): kaya(i+1,51+i)
kutuk(); devrik()

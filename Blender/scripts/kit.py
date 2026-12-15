# Parca kurucu: Unity olculeriyle (metre, Y yukari, +Z on) calisir, Blender'da ag yapar ve FBX cikarir.
import bpy, bmesh, math, random, os
import numpy as np
PROJ=os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..')) if '__file__' in globals() else PROJ
TEX=PROJ+'/Assets/_Proje/Models/Evler/Doku_'
# malzeme: (renk, doku, kac metrede tekrar, parlaklik, isik)  -- adlar Unity'deki malzemelerle ayni
MATS={'Ahsap':((.33,.23,.15),'Ahsap',1.6,0),'KoyuAhsap':((.14,.1,.07),'Ahsap',1.6,0),'Kalas':((.17,.11,.07),'Ahsap',1.6,0),
 'Demir':((.12,.12,.13),None,1,0),'Pas':((.3,.15,.08),None,1,0),'Cam':((.05,.07,.09),None,1,0),'Isik':((1,.75,.4),None,1,3),'Karanlik':((.005,.004,.004),None,1,0),
 'Tas':((.36,.35,.33),'Tas',2,0),'KoyuTas':((.2,.2,.2),'Tas',2,0),'Kiremit':((.3,.12,.08),'Saman',1.2,0),'Cuval':((.42,.35,.24),'Kumas',.5,0),'BeyazBez':((.65,.64,.6),'Kumas',.5,0),
 'Ip':((.45,.37,.24),'Kumas',.5,0),'Yaprak':((.07,.11,.06),None,1,0),'Toprak':((.13,.09,.06),None,1,0),'Altin':((.8,.6,.2),None,1,0),'Yiyecek':((.6,.42,.18),None,1,0),
 'Kabuk':((.15,.11,.08),'Kabuk',1,0),'Saman':((.55,.45,.22),'Saman',1.2,0),'Kagit':((.7,.66,.55),None,1,0),'Deri':((.28,.17,.1),None,1,0),'Ten':((.55,.42,.34),None,1,0),
 'KuruAgac':((.22,.2,.18),'Kabuk',1,0),'Cam_Agac':((.04,.08,.05),None,1,0),'Ceket':((.16,.14,.12),'Kumas',.5,0),'Mezar':((.3,.31,.29),'@Zemin_Kaya',1.6,0),'Yosun':((.12,.16,.08),None,1,0),'Kul':((.08,.075,.07),'Kabuk',1,0),'Mum':((1,.9,.7),None,1,3),
 'Su':((.01,.015,.02),None,1,0),'Karga':((.012,.012,.014),None,1,0),'Kaya':((.25,.245,.23),'@Zemin_Kaya',2.2,0),
 'CamDal':((.1,.16,.1),'#Cam_Dal',1,0),'YaprakDal':((.2,.2,.1),'#Yaprak_Dal',1,0)}
YESIL={'CamDal','YaprakDal'}
WOOD={'Ahsap','KoyuAhsap','Kalas'}
def bmat(n):
    m=bpy.data.materials.get('K_'+n)
    if m: return m
    c,t,s,e=MATS[n]; m=bpy.data.materials.new('K_'+n); m.use_nodes=True; nt=m.node_tree
    b=next(x for x in nt.nodes if x.type=='BSDF_PRINCIPLED'); b.inputs['Roughness'].default_value=.45 if n in('Demir','Cam','Altin') else .9
    lin=lambda v: v**2.2
    col=[lin(v) for v in c]+[1]; b.inputs['Base Color'].default_value=col
    if n in('Demir','Altin'): b.inputs['Metallic'].default_value=.6
    if e: b.inputs['Emission Color'].default_value=col; b.inputs['Emission Strength'].default_value=e
    if t and t[0] in '#@':
        im=nt.nodes.new('ShaderNodeTexImage'); im.image=bpy.data.images.load(PROJ+'/Assets/_Proje/Models/Harita/'+t[1:]+'.png',check_existing=True); nt.links.new(im.outputs[0],b.inputs['Base Color'])
        if t[0]=='#': nt.links.new(im.outputs[1],b.inputs['Alpha'])
    elif t:
        im=nt.nodes.new('ShaderNodeTexImage'); im.image=bpy.data.images.load(TEX+t+'.png',check_existing=True)
        mx=nt.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.blend_type='MULTIPLY'; mx.inputs[0].default_value=1
        ci=[i for i in mx.inputs if i.type=='RGBA']; nt.links.new(im.outputs[0],ci[0]); ci[1].default_value=[min(1,v/lin(.62)) for v in col[:3]]+[1]
        nt.links.new(next(o for o in mx.outputs if o.type=='RGBA'),b.inputs['Base Color'])
        ni=nt.nodes.new('ShaderNodeTexImage'); ni.image=bpy.data.images.load(TEX+t+'_N.png',check_existing=True); ni.image.colorspace_settings.name='Non-Color'
        nm=nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(ni.outputs[0],nm.inputs['Color']); nt.links.new(nm.outputs[0],b.inputs['Normal'])
    m.diffuse_color=(*c,1); return m
def rotm(e):  # Unity sirasi: Z, X, Y
    x,y,z=[math.radians(a) for a in e]; cx,sx,cy,sy,cz,sz=math.cos(x),math.sin(x),math.cos(y),math.sin(y),math.cos(z),math.sin(z)
    Rx=np.array([[1,0,0],[0,cx,-sx],[0,sx,cx]]);Ry=np.array([[cy,0,sy],[0,1,0],[-sy,0,cy]]);Rz=np.array([[cz,-sz,0],[sz,cz,0],[0,0,1]])
    return Ry@Rx@Rz
class Kit:
    def __init__(s,name,seed=1): s.name=name; s.P=[]; s.F=[]; s.r=random.Random(seed); s.T=[(np.eye(3),np.zeros(3))]
    merkez=3.; tac=2.
    def dal(s,rows,mat,uv=(0,1),cap=False):
        """cift yuzlu yaprak/dal karti; rows: [(merkez, yan vektor)], doku boyunca ilerler"""
        m=len(rows)
        for yon in(1,-1):
            P=[];F=[]
            for c,w in rows: P+= [np.array(c,float)-np.array(w,float),np.array(c,float)+np.array(w,float)]
            def U(i,k): t=i/(m-1); a=uv[0]+(uv[1]-uv[0])*k; return (a,t) if cap else (t,a)
            for i in range(m-1):
                q=[(i,0),(i,1),(i+1,1),(i+1,0)][::yon]; F.append(([a*2+b for a,b in q],[U(a,b) for a,b in q],mat,True))
            s.add(P,F)
    def push(s,pos=(0,0,0),rot=(0,0,0)): R,t=s.T[-1]; s.T.append((R@rotm(rot),R@np.array(pos,float)+t))
    def pop(s): s.T.pop()
    def add(s,P,F):  # F: (indexler, uvler, malzeme, yumusak)
        R,t=s.T[-1]; b=len(s.P); s.P+=[R@np.array(p,float)+t for p in P]; s.F+=[([b+i for i in f],uv,m,sm) for f,uv,m,sm in F]
    def box(s,c,size,mat,rot=(0,0,0),ch=.008,jit=0.,taper=1.):
        r=s.r; h=np.array(size,float)/2; ch=max(1e-9,min(ch,h.min()*.45)); V=[];idx={}
        R=rotm(rot); c=np.array(c,float); L=int(np.argmax(h)); o=np.array([r.random()*3,r.random()*3]); pl=r.randrange(8)*.2+.1
        for sx in(-1,1):
            for sy in(-1,1):
                for sz in(-1,1):
                    q=np.array([sx,sy,sz]); j=np.array([r.uniform(-jit,jit) for _ in range(3)])
                    for a in range(3):
                        p=q*(h-ch); p[a]=q[a]*h[a]; tp=taper if q[L]>0 else 1.
                        p=np.array([p[i]*(tp if i!=L else 1) for i in range(3)])+j
                        idx[(sx,sy,sz,a)]=len(V); V.append(p)
        F=[]
        for a in range(3):
            b,d=[i for i in range(3) if i!=a]
            for q in(-1,1):
                f=[]
                for u,v in((-1,-1),(1,-1),(1,1),(-1,1)):
                    k=[0,0,0];k[a]=q;k[b]=u;k[d]=v; f.append(idx[(*k,a)])
                F.append((f,a))
        for a in range(3):  # a ekseni boyunca kenarlar
            b,d=[i for i in range(3) if i!=a]
            for u in(-1,1):
                for v in(-1,1):
                    k0=[0]*3;k0[a]=-1;k0[b]=u;k0[d]=v;k1=list(k0);k1[a]=1
                    F.append(([idx[(*k0,b)],idx[(*k1,b)],idx[(*k1,d)],idx[(*k0,d)]],b))
        for sx in(-1,1):
            for sy in(-1,1):
                for sz in(-1,1): F.append(([idx[(sx,sy,sz,a)] for a in range(3)],0))
        sc=MATS[mat][2]; out=[]
        for f,a in F:
            b,d=[i for i in range(3) if i!=a]
            if mat in WOOD:
                g=L if L!=a else (b if h[b]>h[d] else d); w=d if g==b else b
                uv=[]
                for i in f:
                    t=V[i][w]; t=pl+(max(-.092,min(.092,t)) if h[w]<=.12 else t); uv.append(((V[i][g]+o[0])/sc,t/sc))
            else:
                g,w=(b,d) if d==1 or a==1 else ((d,b) if b==1 else (b,d)); uv=[((V[i][g]+o[0])/sc,(V[i][w]+o[1])/sc) for i in f]
            out.append((f,uv,mat,False))
        s.add([R@p+c for p in V],out)
    def tube(s,pts,rad,mat,n=8,caps=True,sq=(1,1),smooth=True,capmat=None):
        """noktalar boyunca boru; rad sayi ya da liste"""
        pts=[np.array(p,float) for p in pts]; m=len(pts); rad=[rad]*m if np.isscalar(rad) else rad
        P=[];F=[];sc=MATS[mat][2]; ln=0; off=s.r.random(); ref=None; per=max(1,round(2*math.pi*max(rad)/sc*4)/4) if MATS[mat][1] else 1
        for i,p in enumerate(pts):
            d=pts[min(i+1,m-1)]-pts[max(i-1,0)]; d/=np.linalg.norm(d)
            if ref is None: ref=np.array([0,0,1.]) if abs(d[2])<.9 else np.array([1.,0,0])
            u=np.cross(d,ref); u/=np.linalg.norm(u); v=np.cross(u,d); ref=v
            if i: ln+=np.linalg.norm(p-pts[i-1])
            for k in range(n+1):
                a=2*math.pi*k/n; P.append((p+(u*math.cos(a)*sq[0]+v*math.sin(a)*sq[1])*rad[i],(k/n*per+off,ln/sc)))
        Q=[];UV=[]
        ring=lambda i,k:i*n+k%n
        Q=[P[i*(n+1)+k][0] for i in range(m) for k in range(n)]
        wood=mat in WOOD
        for i in range(m-1):
            for k in range(n):
                f=[ring(i,k),ring(i,k+1),ring(i+1,k+1),ring(i+1,k)]; uv=[P[i*(n+1)+k][1],P[i*(n+1)+k+1][1],P[(i+1)*(n+1)+k+1][1],P[(i+1)*(n+1)+k][1]]
                if wood: uv=[(b,.01+.105*(a%1 if a-off<1 else 1)) for a,b in uv]; 
                F.append((f,uv,mat,smooth))
        if caps:
            for i in(0,m-1):
                if rad[i]>1e-4: F.append(([ring(i,k) for k in range(n)],[(math.cos(2*math.pi*k/n)*rad[i]/sc*.9+.2,math.sin(2*math.pi*k/n)*rad[i]/sc*.5+.06) for k in range(n)],capmat or mat,False))
        s.add(Q,F)
    def cyl(s,c,d,h,mat,rot=(0,0,0),n=10,d2=None,**k):
        R=rotm(rot); a=R@np.array([0,-h/2,0]); s.tube([np.array(c)+a,np.array(c)-a],[d/2,(d if d2 is None else d2)/2],mat,n,**k)
    def lathe(s,prof,mat,c=(0,0,0),n=10,wob=0.,sq=(1,1),smooth=True,lump=None,caps=True):
        """prof: (yaricap,y) alttan uste"""
        P=[];F=[];sc=MATS[mat][2]; ln=0; ph=s.r.random()*6; R=max(p[0] for p in prof); per=max(.25,round(2*math.pi*R/sc*4)/4)
        for i,(r,y) in enumerate(prof):
            for k in range(n):
                a=2*math.pi*k/n; q=r*(1+wob*math.sin(a*3+ph+y*4)+ (lump(a,y) if lump else 0)); P.append((c[0]+q*math.cos(a)*sq[0],c[1]+y,c[2]+q*math.sin(a)*sq[1]))
        L=[0]
        for i in range(1,len(prof)): L.append(L[-1]+math.hypot(prof[i][0]-prof[i-1][0],prof[i][1]-prof[i-1][1]))
        for i in range(len(prof)-1):
            for k in range(n):
                F.append(([i*n+k,i*n+(k+1)%n,(i+1)*n+(k+1)%n,(i+1)*n+k],[(k/n*per,L[i]/sc),((k+1)/n*per,L[i]/sc),((k+1)/n*per,L[i+1]/sc),(k/n*per,L[i+1]/sc)],mat,smooth))
        for i in(0,len(prof)-1) if caps else ():
            if prof[i][0]>1e-4: F.append(([i*n+k for k in range(n)],[(P[i*n+k][0]/sc,P[i*n+k][2]/sc) for k in range(n)],mat,False))
        s.add(P,F)
    def prism(s,poly,z0,z1,mat,wood_u=0):
        """XY duzleminde cokgen, z0..z1 kalinlik"""
        n=len(poly); sc=MATS[mat][2]; o=s.r.random()*3; pl=s.r.randrange(8)*.2+.1
        P=[(x,y,z0) for x,y in poly]+[(x,y,z1) for x,y in poly]; uv=lambda i:((P[i][0]+o)/sc,(P[i][1]+pl)/sc) if wood_u==0 else ((P[i][1]+o)/sc,(P[i][0]+pl)/sc)
        F=[([*range(n)],[uv(i) for i in range(n)],mat,False),([*range(n,2*n)],[uv(i) for i in range(n,2*n)],mat,False)]
        for i in range(n): j=(i+1)%n; F.append(([i,j,n+j,n+i],[uv(i),uv(j),(uv(j)[0],uv(j)[1]+.01),(uv(i)[0],uv(i)[1]+.01)],mat,False))
        s.add(P,F)
    def sheet(s,fn,nu,nv,mat,size=(1,1),th=.02,smooth=True):
        """fn(u,v)->(x,y,z); kalinlikli bez/yuzey"""
        G=[[np.array(fn(i/nu,j/nv),float) for j in range(nv+1)] for i in range(nu+1)]; N=lambda i,j:i*(nv+1)+j; P=[];sc=MATS[mat][2]
        nr=[]
        for i in range(nu+1):
            for j in range(nv+1):
                a=G[min(i+1,nu)][j]-G[max(i-1,0)][j]; b=G[i][min(j+1,nv)]-G[i][max(j-1,0)]; c=np.cross(a,b); nr.append(c/(np.linalg.norm(c)+1e-9))
        fl=[G[i][j] for i in range(nu+1) for j in range(nv+1)]; m=len(fl); P=fl+[p+q*th for p,q in zip(fl,nr)]
        uv=lambda i,j:(i/nu*size[0]/sc,j/nv*size[1]/sc); F=[]
        for i in range(nu):
            for j in range(nv):
                q=[(i,j),(i+1,j),(i+1,j+1),(i,j+1)]
                for o in(0,m): F.append(([N(*a)+o for a in q],[uv(*a) for a in q],mat,smooth))
        ed=[((i,0),(i+1,0)) for i in range(nu)]+[((i,nv),(i+1,nv)) for i in range(nu)]+[((0,j),(0,j+1)) for j in range(nv)]+[((nu,j),(nu,j+1)) for j in range(nv)]
        for a,b in ed: F.append(([N(*a),N(*b),N(*b)+m,N(*a)+m],[uv(*a),uv(*b),uv(*b),uv(*a)],mat,False))
        s.add(P,F)
    def done(s,folder,at=(0,0,0),scene=None):
        sc=bpy.context.scene; old=bpy.data.objects.get(s.name)
        if old: bpy.data.objects.remove(old,do_unlink=True)
        me=bpy.data.meshes.new(s.name); me.from_pydata([(-p[0],-p[2],p[1]) for p in s.P],[],[f[0] for f in s.F])
        names=[];uvl=me.uv_layers.new(name='UV'); k=0
        for i,(f,uv,m,sm) in enumerate(s.F):
            if m not in names: names.append(m); me.materials.append(bmat(m))
            pg=me.polygons[i]; pg.material_index=names.index(m); pg.use_smooth=sm
            for a,li in enumerate(pg.loop_indices): uvl.data[li].uv=uv[a]
        bm=bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm,faces=[f for f in bm.faces if names[f.material_index] not in YESIL])
        bad=[f for f in bm.faces if f.calc_area()<1e-7]; bmesh.ops.delete(bm,geom=bad,context='FACES_ONLY'); bm.to_mesh(me); bm.free()
        if any(n in YESIL for n in names):  # yapraklarin normali tacin disina baksin: yumusak golge
            me.update(); cn=[(0,0,0)]*len(me.loops)
            for pg in me.polygons:
                if names[pg.material_index] in YESIL:
                    for li in pg.loop_indices:
                        v=me.vertices[me.loops[li].vertex_index].co; q=np.array([v.x,v.y,(v.z-s.merkez)*.6+.35*s.tac]); cn[li]=tuple(q/(np.linalg.norm(q)+1e-9))
            me.normals_split_custom_set(cn)
        o=bpy.data.objects.new(s.name,me); sc.collection.objects.link(o)
        for x in sc.objects: x.select_set(x==o)
        bpy.context.view_layer.objects.active=o; d=PROJ+'/Assets/_Proje/Models/'+folder; os.makedirs(d,exist_ok=True)
        bpy.ops.export_scene.fbx(filepath=d+'/'+s.name+'.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,bake_anim=False,mesh_smooth_type='OFF',use_tspace=False)
        o.location=(-at[0],-at[2],at[1]); t=sum(len(p.vertices)-2 for p in me.polygons); print(s.name,t,'ucgen',names); return o

# KARACAM - monster. All coordinates are written in Unity space (x right, y up, z forward).
import bpy, bmesh, numpy as np, math, random
from mathutils import Vector
import openvdb as vdb
random.seed(7); np.random.seed(7)
PROJ=globals().get("PROJE") or bpy.path.abspath("//..")  # Blender/Karacam_Modeller.blend dosyasinin bir ustu

# ---------- scene ----------
name='Canavar'
if name in bpy.data.scenes:
    sc=bpy.data.scenes[name]
    for o in list(sc.objects): bpy.data.objects.remove(o,do_unlink=True)
else: sc=bpy.data.scenes.new(name)
bpy.context.window.scene=sc
def to_b(v): return (-v[0],-v[2],v[1])

# ---------- distance primitives ----------
prims=[] # (bone, kind, params, k, colour tag, bbox)
APOSE=math.radians(18)  # arms are modelled away from the body; Unity binds them in the same pose
def apose(b,p):
    if not b.startswith(('upper','fore','finger')): return p
    s=-1 if b.rstrip('0123456789').endswith('L') else 1; q=s*APOSE; x,y=p[0]-s*.27,p[1]-2.0
    return (s*.27+x*math.cos(q)-y*math.sin(q),2.0+x*math.sin(q)+y*math.cos(q),p[2])
def cone(b,a,c,ra,rb,k=.03,tag='skin'):
    a=apose(b,a); c=apose(b,c)
    a=np.array(a,float);c=np.array(c,float);r=max(ra,rb)
    prims.append((b,'cone',(a,c,ra,rb),k,tag,(np.minimum(a,c)-r,np.maximum(a,c)+r)))
def ell(b,c,r,k=.03,tag='skin'):
    c=apose(b,c)
    c=np.array(c,float);r=np.array(r if hasattr(r,'__len__') else (r,)*3,float)
    prims.append((b,'ell',(c,r),k,tag,(c-r,c+r)))
def dist(kind,p,P):
    if kind=='cone':
        a,c,ra,rb=p; d=c-a; L=max(d@d,1e-9)
        t=np.clip(((P-a)@d)/L,0,1); return np.linalg.norm(P-a-t[...,None]*d,axis=-1)-(ra+(rb-ra)*t)
    c,r=p; q=(P-c)/r; n=np.linalg.norm(q,axis=-1); return (n-1)*np.minimum(r.min()*1.0+0*(n),r.min()) if False else n*(n-1)/np.maximum(np.linalg.norm(q/r,axis=-1),1e-6)

for s,S in ((-1,'L'),(1,'R')):
    th,sh,up,fo='thigh'+S,'shin'+S,'upper'+S,'fore'+S
    cone(th,(s*.13,1.20,0),(s*.17,.60,.03),.092,.048); cone(th,(s*.17,1.02,.035),(s*.172,.76,.035),.066,.05)
    ell(th,(s*.17,.585,.045),(.052,.06,.05),.025,'bone')
    cone(sh,(s*.17,.55,.02),(s*.17,.08,-.01),.046,.027); cone(sh,(s*.172,.46,-.035),(s*.17,.24,-.022),.045,.026)
    cone(sh,(s*.17,.5,.052),(s*.17,.12,.022),.013,.011,.018,'bone')
    cone(sh,(s*.17,.07,-.01),(s*.17,.018,.14),.034,.026); cone(sh,(s*.17,.06,-.01),(s*.17,.012,-.075),.03,.026)
    for t in(-1,0,1):
        cone(sh,(s*.17+t*.022,.018,.12),(s*.17+t*.05,.022,.20),.018,.015,.014); cone(sh,(s*.17+t*.05,.022,.20),(s*.17+t*.062,.0,.27),.015,.010,.01)
    cone('torso',(s*.07,1.30,.075),(s*.145,1.23,.03),.026,.03,.03,'bone')
    # rib cage
    for i in range(8):
        y=1.60+i*.052; w=.150+.052*math.sin((i+.6)/8*math.pi); dz=.100+.042*math.sin((i+.8)/8*math.pi)
        pts=[]
        for j in range(8):
            a=math.radians(-78+j*22.5)  # back -> front
            pts.append((s*w*math.cos(a),y+.045*math.cos(a)*.6-.045*(j/7)+(0.02 if j<2 else 0),dz*math.sin(a)+.005))
        for j in range(7): cone('torso',pts[j],pts[j+1],.0125,.0125,.016,'bone')
    cone('torso',(s*.018,2.035,.11),(s*.25,2.045,.005),.017,.016,.02,'bone')
    ell('torso',(s*.115,1.89,-.125),(.062,.10,.022),.03,'bone')
    cone('torso',(s*.03,2.13,-.02),(s*.24,2.03,-.01),.05,.042,.04)
    cone('torso',(s*.09,1.95,.07),(s*.2,1.98,.03),.04,.04,.04)
    # arm
    ell(up,(s*.272,2.0,0),(.058,.06,.055),.035,'bone')
    cone(up,(s*.27,1.97,0),(s*.27,1.27,0),.044,.027); cone(up,(s*.272,1.80,.014),(s*.27,1.52,.01),.042,.03)
    ell(up,(s*.27,1.245,-.012),(.035,.045,.04),.02,'bone')
    cone(fo,(s*.27,1.22,0),(s*.27,.43,0),.034,.02); cone(fo,(s*.275,1.13,.005),(s*.27,.86,0),.04,.026)
    cone(fo,(s*.272,1.18,-.03),(s*.27,.48,-.02),.011,.010,.016,'bone')
    ell(fo,(s*.27,.365,0),(.056,.068,.022),.02)
    tx=s*.27-s*.05
    cone(fo,(tx,.385,.008),(tx-s*.035,.30,.03),.015,.013,.015); cone(fo,(tx-s*.035,.30,.03),(tx-s*.035,.215,.045),.013,.008,.008)
    for f in range(4):
        x=s*.27+(f-1.5)*.035; b=f'finger{S}{f}'; L=1.0-.07*abs(f-1.5)
        cone(fo,(x*.9+s*.027,.37,-.008),(x,.315,-.004),.011,.0125,.012)
        y=.31; seg=[.125*L,.10*L,.07*L]; r=.0125; z=0
        ell(b,(x,y,-.004),(.0145,.016,.0155),.006,'bone')
        for q in seg:
            cone(b,(x,y,z),(x,y-q,z+.004),r,r-.002,.005); y-=q; z+=.004; r-=.0018
            ell(b,(x,y,z-.001),(r+.003,r+.004,r+.003),.004,'bone')
    # head details
    cone('neck',(s*.05,2.05,.075),(s*.052,2.43,.045),.012,.011,.02,'bone')
    ell('head',(s*.087,2.525,.125),(.033,.022,.036),.03,'face')
    cone('head',(s*.01,2.622,.188),(s*.092,2.628,.135),.018,.02,.03,'face')
    cone('head',(s*.088,2.52,.12),(s*.07,2.455,.12),.018,.014,.02,'face')
    cone('jaw',(s*.085,2.475,.035),(s*.074,2.375,.10),.021,.019,.02,'face'); cone('jaw',(s*.074,2.375,.10),(0,2.335,.178),.021,.027,.025,'face'); cone('jaw',(s*.05,2.385,.145),(0,2.385,.175),.018,.018,.02,'face')
for s in(-1,1):
    for q in range(5):
        a=random.uniform(.03,.12); cone('torso',(s*a,1.62+random.uniform(-.02,.03),.085-a*.4),(s*(a*.9+.01),1.27,.07-a*.25),random.uniform(.006,.011),random.uniform(.006,.010),.022)
    for q in range(4):
        z=random.uniform(-.05,.06); cone('upper'+('L' if s<0 else 'R'),(s*.272,1.95,z*.7),(s*(.27+random.uniform(-.015,.02)),1.30,z*.5),.010,.008,.018)
    for q in range(5):
        z=random.uniform(-.05,.07); x=s*(.16+random.uniform(-.05,.05)); cone('thigh'+('L' if s<0 else 'R'),(x,1.13,z),(s*(.17+random.uniform(-.02,.02)),.62,z*.6+.02),.014,.010,.02)
    cone('torso',(s*.10,2.03,.06),(s*.20,1.62,.09*.5),.014,.010,.02)
ell('torso',(0,1.20,0),(.145,.085,.09)); cone('torso',(0,1.24,-.012),(0,1.55,-.03),.083,.072,.05)
ell('torso',(0,1.78,0),(.168,.245,.112),.05); cone('torso',(0,1.63,.118),(0,1.99,.128),.014,.018,.02,'bone')
for i in range(12):
    t=i/11; y=1.16+t*.93; z=-.085-.05*math.sin(t*math.pi)**.8
    ell('torso',(0,y,z),(.024,.026,.03),.02,'bone'); cone('torso',(0,y,z-.01),(0,y-.018,z-.042),.013,.007,.012,'bone')
cone('neck',(0,2.06,.015),(0,2.44,.035),.052,.04)
for i in range(4): ell('neck',(0,2.14+i*.075,-.03),(.018,.02,.022),.015,'bone')
ell('head',(0,2.665,.01),(.118,.172,.150),.03,'face'); ell('head',(.03,2.74,-.04),(.075,.08,.08),.05,'face'); ell('head',(0,2.53,.09),(.094,.125,.098),.045,'face')
cone('head',(-.05,2.465,.145),(.05,2.465,.145),.022,.022,.02,'face')
ell('jaw',(0,2.372,.10),(.064,.022,.07),.03,'face')

carve=[('ell',(np.array((s*.055,2.585+.004*s,.185)),np.array((.045+.003*s,.044,.058))),.018) for s in(-1,1)]
carve+=[('ell',(np.array((s*.012,2.515,.2)),np.array((.0115,.026,.03))),.01) for s in(-1,1)]
carve+=[('ell',(np.array((s*.098,2.63,.06)),np.array((.018,.05,.05))),.03) for s in(-1,1)]  # temples
carve+=[('ell',(np.array((0,1.46,.115)),np.array((.11,.14,.05))),.05)]                        # hollow belly
carve+=[('ell',(np.array((0,2.437,.115)),np.array((.070,.034,.085))),.01)]                      # mouth cavity

def slit(P):  # mouth line, widens towards the front
    z=P[...,2]; half=.008+.016*np.clip((z-.05)/.12,0,1)
    return np.maximum(np.abs(P[...,1]-(2.437+.25*np.maximum(0,.10-z)))-half,.066-z)
def field(P,only=None):
    d=np.full(P.shape[:-1],9.0)
    for b,kind,p,k,tag,bb in prims:
        if only and b!=only: continue
        e=dist(kind,p,P); h=np.maximum(k-np.abs(d-e),0)/k; d=np.minimum(d,e)-h*h*k*.25
    return d

# ---------- voxel grid ----------
vx=.005; lo=np.array((-.96,-.06,-.24)); hi=np.array((.96,2.86,.34)); n=np.ceil((hi-lo)/vx).astype(int)
D=np.full(n,1.0,np.float32)
ax=[lo[i]+vx*np.arange(n[i]) for i in range(3)]
def box(bb,m):
    a=np.clip(((bb[0]-m-lo)/vx).astype(int),0,n); b=np.clip(((bb[1]+m-lo)/vx).astype(int)+2,0,n)
    sl=tuple(slice(a[i],b[i]) for i in range(3)); G=np.stack(np.meshgrid(*[ax[i][sl[i]] for i in range(3)],indexing='ij'),-1); return sl,G
for b,kind,p,k,tag,bb in prims:
    sl,G=box(bb,k+.02); e=dist(kind,p,G); d=D[sl]; h=np.maximum(k-np.abs(d-e),0)/k; D[sl]=np.minimum(d,e)-h*h*k*.25
for kind,p,k in carve:
    sl,G=box((p[0]-p[1],p[0]+p[1]),k+.02); e=-dist(kind,p,G); d=D[sl]; h=np.maximum(k-np.abs(d-e),0)/k; D[sl]=np.maximum(d,e)+h*h*k*.25
sl,G=box((np.array((-.13,2.38,.05)),np.array((.13,2.50,.25))),.0); D[sl]=np.maximum(D[sl],-slit(G))
g=vdb.FloatGrid(background=.05); g.copyFromArray(np.clip(D,-.05,.05).astype(np.float32))
pts,quads=g.convertToQuads(isovalue=0.0); pts=pts*vx+lo; print('high',len(pts),len(quads))

from mathutils import noise as N
def fr(P,f,o,off=0): return np.array([N.fractal(Vector((p[0]*f[0]+off,p[1]*f[1],p[2]*f[2])),.8,2.1,o) for p in P])
import numpy.linalg as la
nr=np.zeros_like(pts); q0,q1,q2,q3=(pts[quads[:,i]] for i in range(4)); fn=np.cross(q2-q0,q3-q1)
for i in range(4): np.add.at(nr,quads[:,i],fn)
nr/=np.maximum(la.norm(nr,axis=1),1e-9)[:,None]
if ((pts-pts.mean(0))*nr).sum()<0: nr=-nr
hd=np.clip((pts[:,1]-2.30)/.1,0,1)
fing=(np.abs(pts[:,0])>.62)&(pts[:,1]<.62)
n1=fr(pts,(9,9,9),3); n2=fr(pts,(38,13,38),4,5.); n3=fr(pts,(55,55,55),3,9.)
amp=np.where(fing,.25,1.0)
base=pts.copy()
pts=pts+nr*((n1*.0065*(1-.5*hd)+(-np.abs(n2))*.0075*(1-.65*hd)+n3*.0016)*amp)[:,None]
# colour per vertex: nearest tagged primitive
def tagfield(P,tag):
    d=np.full(len(P),9.0)
    for b,kind,p,k,t,bb in prims:
        if t==tag: d=np.minimum(d,dist(kind,p,P))
    return d
def ss(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
rough=pts; pts=base; bone=1-ss(.0,.014,tagfield(pts,'bone')); face=1-ss(.0,.05,tagfield(pts,'face'))
cav=np.minimum(dist('ell',carve[0][1],pts),dist('ell',carve[1][1],pts)); nos=np.minimum(dist('ell',carve[2][1],pts),dist('ell',carve[3][1],pts))
mouth=((np.abs(pts[:,0])<.085)&(np.abs(pts[:,1]-2.437)<.04)&(pts[:,2]>.03)&(np.minimum(np.abs(slit(pts)),dist('ell',carve[7][1],pts)**1)<.006)).astype(float)
skin=np.array((.017,.014,.0135)); bonec=np.array((.070,.058,.047)); facec=np.array((.31,.285,.235)); red=np.array((.16,.012,.01))
col=np.tile(skin,(len(pts),1)); hands=1-ss(.45,1.0,pts[:,1])*1.0; hands*=(np.abs(pts[:,0])>.2)&(pts[:,1]>.0)&(np.abs(pts[:,2])<.1)
col*= (1-.45*(hands*(1-ss(.0,.02,tagfield(pts,'skin')*0)))[:,None]*0+0)
col=col*(1-.75*bone[:,None])+bonec*.75*bone[:,None]; col=col*(1-face[:,None])+facec*face[:,None]
dark=1-ss(-.004,.012,cav); col*=(1-.96*dark)[:,None]; col*=(1-.95*(1-ss(-.002,.005,nos)))[:,None]
tear=np.zeros(len(pts))
for s in(-1,1):
    tx=s*(.057+.010*np.sin(pts[:,1]*90)); tear=np.maximum(tear,(1-ss(.003,.008,np.abs(pts[:,0]-tx)))*(pts[:,1]<2.56)*(pts[:,1]>2.455)*(pts[:,2]>.12))
col=col*(1-.9*tear[:,None])+np.array((.10,.008,.006))*.9*tear[:,None]
lip=(1-ss(.004,.022,np.abs(slit(pts))))*(pts[:,2]>.06)*(face>.3); col=col*(1-.8*lip[:,None])+np.array((.11,.02,.016))*.8*lip[:,None]
col=col*(1-mouth[:,None])+red*mouth[:,None]

stain=np.clip(.55+n1*.55+n2*.35,0,1)
grime=ss(-.05,.45,n1*.8+n3*.5); col*=(1-.62*grime)[:,None]; col*=(.72+.5*stain)[:,None]
veins=1-ss(.0,.05,np.abs(fr(pts,(16,16,16),2,31.))); col=col*(1-.55*(veins*face*(1-mouth))[:,None])+np.array((.09,.03,.035))*.55*(veins*face*(1-mouth))[:,None]
crown=ss(2.70,2.84,pts[:,1])*face; col*=(1-.6*crown*stain)[:,None]
pts=rough
def mk(nm,P,F,smooth=True):
    me=bpy.data.meshes.new(nm); me.from_pydata([to_b(p) for p in P],[],[tuple(f) for f in F]); me.validate(); 
    if smooth: me.shade_smooth()
    o=bpy.data.objects.new(nm,me); sc.collection.objects.link(o); return o
high=mk('Canavar_Yuksek',pts,quads)
def fixn(o):
    bm=bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(o.data); bm.free()
fixn(high)
at=high.data.color_attributes.new('Renk','FLOAT_COLOR','POINT'); at.data.foreach_set('color',np.c_[col,np.ones(len(col))].astype(np.float32).ravel())
# drop tiny floating islands
bm=bmesh.new(); bm.from_mesh(high.data); seen=set(); isl=[]
for v in bm.verts:
    if v in seen: continue
    st=[v]; seen.add(v); c=[]
    while st:
        q=st.pop(); c.append(q)
        for e in q.link_edges:
            w=e.other_vert(q)
            if w not in seen: seen.add(w); st.append(w)
    isl.append(c)
isl.sort(key=len,reverse=True); print('islands',[len(i) for i in isl][:8])
for c in isl[1:]: bmesh.ops.delete(bm,geom=c,context='VERTS')
bm.to_mesh(high.data); bm.free()
# low
low=high.copy(); low.data=high.data.copy(); low.name='Canavar'; low.data.name='Canavar'; sc.collection.objects.link(low)
tri=sum(len(p.vertices)-2 for p in low.data.polygons)
# decimate with the head enlarged, so that it keeps more triangles; the map is undone afterwards
def warp(o,inv):
    c=np.empty(len(o.data.vertices)*3); o.data.vertices.foreach_get('co',c); c=c.reshape(-1,3); K=1.5
    z=np.where(c[:,2]>2.30,2.30+(c[:,2]-2.30)/(1+K),c[:,2]) if inv else c[:,2]
    s=1+K*ss(2.30,2.42,z)
    if inv: c[:,0]/=s; c[:,1]=(c[:,1]+.05)/s-.05; c[:,2]=z
    else: c[:,0]*=s; c[:,1]=(c[:,1]+.05)*s-.05; c[:,2]=np.where(z>2.30,2.30+(z-2.30)*(1+K),z)
    o.data.vertices.foreach_set('co',c.ravel()); o.data.update()
warp(low,False)
m=low.modifiers.new('d','DECIMATE'); m.ratio=11800/tri
dg=bpy.context.evaluated_depsgraph_get(); me=bpy.data.meshes.new_from_object(low.evaluated_get(dg)); low.modifiers.clear(); low.data=me; me.name='Canavar'
warp(low,True); print('head tris',sum(len(p.vertices)-2 for p in me.polygons if p.center[2]>2.35))
print('low tris',sum(len(p.vertices)-2 for p in me.polygons))

# teeth, claws, eyes, cloth, skin weights, armature, bake. Runs after canavar.py with the same globals.
bev=bpy.data
def addmesh(nm,P,F,bones,mat):
    o=mk(nm,P,F); fixn(o); o['b']=0
    for b in sorted(set(bones)):
        g=o.vertex_groups.new(name=b); g.add([i for i,x in enumerate(bones) if x==b],1.0,'REPLACE')
    o.data.materials.append(mat); return o
def mat(nm,c,rough=.6,em=None):
    m=bpy.data.materials.get(nm) or bpy.data.materials.new(nm); m.use_nodes=True
    b=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'); b.inputs['Base Color'].default_value=(*c,1); b.inputs['Roughness'].default_value=rough
    if em: b.inputs['Emission Color'].default_value=(*em,1); b.inputs['Emission Strength'].default_value=3
    m.diffuse_color=(*c,1); return m
Mteeth=mat('Canavar Dis',(.55,.48,.30),.35); Meye=mat('Canavar Goz',(.6,.05,.03),.2,(1,.08,.04)); Mcloth=mat('Canavar Pacavra',(.045,.04,.036),.95); Mskin=mat('Canavar Deri',(.1,.1,.1),.6)
def spikes(L,sides):
    P=[];F=[];B=[]
    for base,tip,r,bend,bone in L:
        base=apose(bone,base); tip=apose(bone,tip)
        base=np.array(base,float);tip=np.array(tip,float);d=tip-base;u=np.cross(d,(.3,.2,1.));u/=la.norm(u);v=np.cross(d,u);v/=la.norm(v); s0=len(P)
        for t,rr in((0,1),(.5,.72)):
            c=base+d*t+np.array(bend)*(t*(1-t)*4)
            for k in range(sides): a=k*2*math.pi/sides; P.append(c+(u*math.cos(a)+v*math.sin(a))*r*rr)
        P.append(tip); 
        for k in range(sides):
            j=(k+1)%sides; F.append((s0+k,s0+j,s0+sides+j,s0+sides+k)); F.append((s0+sides+k,s0+sides+j,s0+2*sides))
        B+= [bone]*(2*sides+1)
    return P,F,B
T=[]
for i in range(15):
    a=math.radians(-84+i*12+random.uniform(-3,3)); x=.076*math.sin(a); z=.085+.088*math.cos(a); L=random.choice((.034,.045,.06,.072))*(.75+.35*math.cos(a))
    T.append(((x,2.468,z),(x*.96+random.uniform(-.006,.006),2.468-L,z+random.uniform(.0,.01)),.0068,(0,0,.005),'head'))
for i in range(13):
    a=math.radians(-78+i*13+random.uniform(-3,3)); x=.066*math.sin(a); z=.088+.080*math.cos(a); L=random.choice((.03,.042,.055))*(.75+.35*math.cos(a))
    T.append(((x,2.395,z),(x+random.uniform(-.006,.006),2.395+L,z+random.uniform(-.004,.006)),.0062,(0,0,.004),'jaw'))
for s,S in((-1,'L'),(1,'R')):
    for f in range(4):
        x=s*.27+(f-1.5)*.035; L=1.0-.07*abs(f-1.5); y=.31-.295*L
        T.append(((x,y+.012,.012),(x,y-.085,.030),.0085,(0,0,-.012),f'finger{S}{f}'))
    T.append(((s*.185,.222,.044),(s*.175,.155,.062),.008,(0,0,-.008),'fore'+S))
    for t in(-1,0,1): T.append(((s*.17+t*.062,.004,.262),(s*.17+t*.07,-.022,.335),.010,(0,.018,0),'shin'+S))
teeth=addmesh('Disler',*spikes(T,5),Mteeth)
P=[];F=[];B=[]
for s in(-1,1):
    c=np.array((s*.053,2.585,.150)); s0=len(P); P.append(c+(0,0,.0075))
    for rr,zz in((.0052,.005),(.0072,0)):
        for k in range(8): a=k*math.pi/4; P.append(c+np.array((math.cos(a)*rr,math.sin(a)*rr,zz)))
    for k in range(8): j=(k+1)%8; F+=[(s0,s0+1+k,s0+1+j),(s0+1+k,s0+9+k,s0+9+j,s0+1+j)]; 
    B+=['head']*17
eyes=addmesh('Gozler',P,F,B,Meye)
# cloth: torn mantle (torso) with seven hanging strips (cloth bones)
P=[];F=[];B=[];UVc=[]
def sheet(rows,bonesrow):
    s0=len(P); w=len(rows[0]); nr_=len(rows)
    for side in(0,1):
        for r_,row in enumerate(rows):
            for p in row: P.append(np.array(p)+np.array((0,0,-.0015 if side else .0015))); B.append(bonesrow[r_])
    off=w*nr_
    for r_ in range(nr_-1):
        for c_ in range(w-1):
            a=s0+r_*w+c_; q=(a,a+1,a+w+1,a+w); F.append(q); F.append(tuple(x+off for x in reversed(q)))
for i in range(7):
    a=(i/6-.5)*2.6; px=math.sin(a)*.22; ln=random.uniform(.75,1.25); wd=random.uniform(.10,.15); rows=[];bn=[]
    nrow=9
    for r_ in range(nrow):
        t=r_/(nrow-1); y=2.06-ln*t; zz=-.20+.10*abs(math.sin(a))-.035*math.sin(t*3)+.02*random.uniform(-1,1)*t; w=wd*(1-.55*t)*random.uniform(.8,1.12); cx=px*(1+.12*t)+random.uniform(-.015,.015)*t
        tear_=0 if r_<nrow-1 else 1
        rows.append([(cx+(u-.5)*w,y-(random.uniform(0,.12) if tear_ else 0),zz+.018*math.sin(u*6+i)) for u in(0,.33,.66,1)]); bn.append('torso' if r_==0 else f'cloth{i}')
    sheet(rows,bn)
rows=[]
for r_ in range(6):   # mantle around the shoulders
    t=r_/5; row=[]
    for c_ in range(17):
        a=math.radians(-158+c_*(316/16)); rx=.085+.245*t**.8; rz=.085+.085*t**.7; sag=.0
        y=2.17-.11*t-.16*t*t*(1+.35*math.cos(a)*-1)+(random.uniform(-.05,.03) if r_==5 else random.uniform(-.006,.006)); row.append((math.sin(a)*rx,y,-math.cos(a)*rz-.005+random.uniform(-.005,.005)))
    rows.append(row)
sheet(rows,['torso']*6)
cloth=addmesh('Pacavra',P,F,B,Mcloth)
print('tris',[(o.name,sum(len(p.vertices)-2 for p in o.data.polygons)) for o in(low,teeth,eyes,cloth)])

# ---------- weights ----------
J={'body':((0,0,0),None),'torso':((0,1.15,0),'body'),'neck':((0,2.10,.04),'torso'),'head':((0,2.42,.04),'neck'),'jaw':((0,2.45,.04),'head')}
for s,S in((-1,'L'),(1,'R')):
    J['thigh'+S]=((s*.17,1.15,0),'body'); J['shin'+S]=((s*.17,.55,0),'thigh'+S); J['upper'+S]=((s*.27,2.0,0),'torso'); J['fore'+S]=((s*.27,1.24,0),'upper'+S)
    for f in range(4): J[f'finger{S}{f}']=((s*.27+(f-1.5)*.035,.31,0),'fore'+S)
for i in range(7): a=(i/6-.5)*2.6; J[f'cloth{i}']=((math.sin(a)*.22,2.0,-.05*math.cos(a)-.06),'torso')
J={b:(apose(b,p),q) for b,(p,q) in J.items()}
def from_b(v): return np.array((-v[0],v[2],-v[1]))
V=np.array([from_b(v.co) for v in low.data.vertices]); names=[b for b in J if not b.startswith('cloth') and b!='body']
FD=np.stack([field(V,b) for b in names],1); prim=FD.argmin(1); W=np.zeros((len(V),len(names))); W[np.arange(len(V)),prim]=1
ix={b:i for i,b in enumerate(names)}
jy=V[:,1]<2.437+.25*np.maximum(0,.10-V[:,2])
hj=np.isin(prim,[ix['head'],ix['jaw']]); fr_=ss(.035,.075,V[:,2])
W[hj]=0; W[hj&jy,ix['jaw']]=fr_[hj&jy]; W[hj&jy,ix['head']]=1-fr_[hj&jy]; W[hj&~jy,ix['head']]=1
def blend(par,ch,axis,R,lim=.05):
    c=np.array(J[ch][0]); a=np.array(axis,float); a/=la.norm(a); t=(V-c)@a; w=ss(-R,R,t); p,q=ix[par],ix[ch]
    m=(prim==p)&(FD[:,q]<lim); W[m]=0; k=w*np.exp(-(np.maximum(FD[:,q],0)/(lim*.5))**2); W[m,q]=k[m]; W[m,p]=1-k[m]
    m=(prim==q)&(t<R); W[m]=0; W[m,q]=w[m]; W[m,p]=1-w[m]
for s,S in((-1,'L'),(1,'R')):
    blend('torso','thigh'+S,(s*.15,-1,0),.09,.07); blend('thigh'+S,'shin'+S,(0,-1,0),.05); blend('torso','upper'+S,(s,-.35,0),.06,.07); blend('upper'+S,'fore'+S,(s*math.sin(APOSE),-math.cos(APOSE),0),.045)
blend('torso','neck',(0,1,0),.05,.08); blend('neck','head',(0,1,.2),.035,.04)
E=np.array([e.vertices[:] for e in low.data.edges]); deg=np.bincount(E.ravel(),minlength=len(V))[:,None]
lock=(V[:,1]>2.38)&(V[:,1]<2.50)&(V[:,2]>.07)
for _ in range(3):
    A=np.zeros_like(W); np.add.at(A,E[:,0],W[E[:,1]]); np.add.at(A,E[:,1],W[E[:,0]]); N2=.5*W+.5*A/np.maximum(deg,1); N2[lock]=W[lock]; W=N2
# legs hang on "body", not on the leaning torso: hips follow the torso, thighs keep their own bone
for b in names:
    g=low.vertex_groups.new(name=b); w=W[:,ix[b]]
    for i in np.nonzero(w>.01)[0]: g.add([int(i)],float(w[i]),'REPLACE')

# ---------- armature ----------
ad=bpy.data.armatures.new('Iskelet'); arm=bpy.data.objects.new('Iskelet',ad); sc.collection.objects.link(arm)
bpy.context.view_layer.objects.active=arm; bpy.ops.object.mode_set(mode='EDIT')
for b,(p,par) in J.items():
    e=ad.edit_bones.new(b); e.head=to_b(p); e.tail=Vector(to_b(p))+Vector((0,0,.08))
    if par: e.parent=ad.edit_bones[par]
bpy.ops.object.mode_set(mode='OBJECT')

# ---------- uv + bake ----------
for o in sc.objects: o.select_set(False)
low.hide_set(False); low.hide_render=False; low.select_set(True); bpy.context.view_layer.objects.active=low
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='DESELECT'); bpy.ops.object.mode_set(mode='OBJECT')
isH=[p.center[2]>2.36 for p in low.data.polygons]
for want in(True,False):
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='DESELECT'); bpy.ops.object.mode_set(mode='OBJECT')
    low.data.polygons.foreach_set('select',[h==want for h in isH]); bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(66),island_margin=.003,area_weight=.3); bpy.ops.object.mode_set(mode='OBJECT')
uvl=low.data.uv_layers.active.data
def scl(want):
    A3=A2=0
    for p,h in zip(low.data.polygons,isH):
        if h!=want: continue
        A3+=p.area; u=[uvl[i].uv for i in p.loop_indices]; A2+=abs(sum(u[i-1][0]*u[i][1]-u[i][0]*u[i-1][1] for i in range(len(u))))/2
    return math.sqrt(A3/A2)
for want,boost in((True,2.3),(False,1.0)):
    k=scl(want)*boost
    for p,h in zip(low.data.polygons,isH):
        if h==want:
            for i in p.loop_indices: uvl[i].uv=uvl[i].uv*k
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(rotate=True,scale=True,margin=.004); bpy.ops.object.mode_set(mode='OBJECT')
# the face gets more texels
low.data.shade_smooth()
m=bpy.data.materials.new('CanavarYuksekMat'); m.use_nodes=True; nt=m.node_tree; nt.nodes.clear()
out=nt.nodes.new('ShaderNodeOutputMaterial'); vc=nt.nodes.new('ShaderNodeVertexColor'); vc.layer_name='Renk'; ao=nt.nodes.new('ShaderNodeAmbientOcclusion'); ao.inputs['Distance'].default_value=.10; ao.samples=8
em=nt.nodes.new('ShaderNodeEmission'); pw=nt.nodes.new('ShaderNodeMath'); pw.operation='POWER'; pw.inputs[1].default_value=1.3; mx=nt.nodes.new('ShaderNodeVectorMath'); mx.operation='SCALE'
L=nt.links.new; L(ao.outputs['AO'],pw.inputs[0]); L(vc.outputs[0],mx.inputs[0]); L(pw.outputs[0],mx.inputs['Scale']); L(mx.outputs[0],em.inputs[0]); L(em.outputs[0],out.inputs[0])
nz=nt.nodes.new('ShaderNodeTexNoise'); nz.inputs['Scale'].default_value=230; nz.inputs['Detail'].default_value=4; bp=nt.nodes.new('ShaderNodeBump'); bp.inputs['Strength'].default_value=.35; bp.inputs['Distance'].default_value=.002
df=nt.nodes.new('ShaderNodeBsdfDiffuse'); L(nz.outputs[0],bp.inputs['Height']); L(bp.outputs[0],df.inputs['Normal'])
high.data.materials.clear(); high.data.materials.append(m)
low.data.materials.clear(); low.data.materials.append(Mskin)
sn=Mskin.node_tree; tn=sn.nodes.new('ShaderNodeTexImage'); sn.nodes.active=tn
def img(nm,nc):
    i=bpy.data.images.get(nm)
    if i: bpy.data.images.remove(i)
    i=bpy.data.images.new(nm,1024,1024); 
    if nc: i.colorspace_settings.name='Non-Color'
    return i
alb=img('Canavar_Renk',False); nrm=img('Canavar_Normal',True)
sc.render.engine='CYCLES'; sc.cycles.samples=12
for o in(teeth,eyes,cloth,arm): o.hide_render=True
high.hide_set(False); high.select_set(True); bpy.context.view_layer.objects.active=low
kw=dict(use_selected_to_active=True,cage_extrusion=.012,max_ray_distance=.03,margin=6)
tn.image=alb; bpy.ops.object.bake(type='EMIT',**kw)
L(df.outputs[0],out.inputs[0]); tn.image=nrm; bpy.ops.object.bake(type='NORMAL',**kw)
MD=PROJ+'/Assets/_Proje/Models/Canavar/'
for i in(alb,nrm): i.filepath_raw=MD+i.name+'.png'; i.file_format='PNG'; i.save(); i.pack()
bs=next(n for n in sn.nodes if n.type=='BSDF_PRINCIPLED'); tn.image=alb; sn.links.new(tn.outputs[0],bs.inputs['Base Color'])
t2=sn.nodes.new('ShaderNodeTexImage'); t2.image=nrm; nm_=sn.nodes.new('ShaderNodeNormalMap'); sn.links.new(t2.outputs[0],nm_.inputs['Color']); sn.links.new(nm_.outputs[0],bs.inputs['Normal'])
for o in(teeth,eyes,cloth,arm): o.hide_render=False
high.hide_set(True); high.hide_render=True
# ---------- join + export ----------
for o in(teeth,eyes,cloth):
    uv=o.data.uv_layers.new(name=low.data.uv_layers[0].name)
for o in sc.objects: o.select_set(o in(low,teeth,eyes,cloth))
bpy.context.view_layer.objects.active=low; bpy.ops.object.join()
md=low.modifiers.new('Iskelet','ARMATURE'); md.object=arm; low.parent=arm
for o in sc.objects: o.select_set(o in(low,arm))
bpy.ops.export_scene.fbx(filepath=MD+'Canavar.fbx',use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',add_leaf_bones=False,bake_anim=False,mesh_smooth_type='OFF',use_tspace=True,use_armature_deform_only=False)
print('total tris',sum(len(p.vertices)-2 for p in low.data.polygons),[m.name for m in low.data.materials])

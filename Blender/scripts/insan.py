# Insan yontucu: bolgeli mesafe alanindan (deri, ceket, sakal...) ag + boyanmis doku.
# kit.py'den sonra ayni ortamda calisir. Olculer Unity'deki gibi: x sag, y yukari, z on.
import numpy.linalg as la
import openvdb as vdb
from mathutils import Vector, noise as NZ
def ss(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def to_b(v): return (-v[0],-v[2],v[1])
class Insan:
    def __init__(s,name,vx=.0045): s.name=name; s.vx=vx; s.reg={}; s.order=[]; s.cut=[]; s.col={}; s.amp={}
    def bolge(s,n,col,amp=(0,0)): s.reg[n]=[]; s.order.append(n); s.col[n]=np.array(col,float); s.amp[n]=amp; s.cur=n; return s
    def cone(s,a,b,ra,rb,k=.02):
        a=np.array(a,float);b=np.array(b,float);r=max(ra,rb); s.reg[s.cur].append(('c',(a,b,ra,rb),k,np.minimum(a,b)-r,np.maximum(a,b)+r)); return s
    def ell(s,c,r,k=.02,rot=None):
        c=np.array(c,float); r=np.array(r if hasattr(r,'__len__') else (r,)*3,float); R=rotm(rot) if rot else np.eye(3); m=r.max() if rot else r
        s.reg[s.cur].append(('e',(c,r,R),k,c-m,c+m)); return s
    def oy(s,reg,c,r,k=.01,rot=None): s.cut.append((reg,('e',(np.array(c,float),np.array(r,float),rotm(rot) if rot else np.eye(3)),k))); return s
    @staticmethod
    def d(kind,p,P):
        if kind=='c':
            a,c,ra,rb=p; d=c-a; L=max(d@d,1e-9); t=np.clip(((P-a)@d)/L,0,1); return la.norm(P-a-t[...,None]*d,axis=-1)-(ra+(rb-ra)*t)
        c,r,R=p; q=((P-c)@R)/r; n=la.norm(q,axis=-1); return n*(n-1)/np.maximum(la.norm(q/r,axis=-1),1e-6)
    def alan(s,n,P):
        D=np.full(P.shape[:-1],9.)
        for kind,p,k,lo,hi in s.reg[n]:
            e=s.d(kind,p,P); h=np.maximum(k-np.abs(D-e),0)/k; D=np.minimum(D,e)-h*h*k*.25
        for reg,(kind,p,k) in s.cut:
            if reg!=n: continue
            e=-s.d(kind,p,P); h=np.maximum(k-np.abs(D-e),0)/k; D=np.maximum(D,e)+h*h*k*.25
        return D
    def kur(s,folder,tris,headY,boya,tex=1024,headK=1.4,seed=3):
        """boya(pts, renk, bolge_no, gurultu) -> renk"""
        vx=s.vx; A=[x for r in s.reg.values() for x in r]; lo=np.min([x[3] for x in A],0)-.03; hi=np.max([x[4] for x in A],0)+.03; n=np.ceil((hi-lo)/vx).astype(int); ax=[lo[i]+vx*np.arange(n[i]) for i in range(3)]
        D=np.full(n,9.,np.float32)
        for nm in s.order:
            E=np.full(n,9.,np.float32)
            for kind,p,k,a,b in s.reg[nm]:
                i0=np.clip(((a-k-.02-lo)/vx).astype(int),0,n); i1=np.clip(((b+k+.02-lo)/vx).astype(int)+2,0,n); sl=tuple(slice(i0[i],i1[i]) for i in range(3))
                G=np.stack(np.meshgrid(*[ax[i][sl[i]] for i in range(3)],indexing='ij'),-1); e=s.d(kind,p,G); d=E[sl]; h=np.maximum(k-np.abs(d-e),0)/k; E[sl]=np.minimum(d,e)-h*h*k*.25
            for reg,(kind,p,k) in s.cut:
                if reg!=nm: continue
                m=p[1].max()+k+.01; i0=np.clip(((p[0]-m-lo)/vx).astype(int),0,n); i1=np.clip(((p[0]+m-lo)/vx).astype(int)+2,0,n); sl=tuple(slice(i0[i],i1[i]) for i in range(3))
                G=np.stack(np.meshgrid(*[ax[i][sl[i]] for i in range(3)],indexing='ij'),-1); e=-s.d(kind,p,G); d=E[sl]; h=np.maximum(k-np.abs(d-e),0)/k; E[sl]=np.maximum(d,e)+h*h*k*.25
            D=np.minimum(D,E)
        g=vdb.FloatGrid(background=.05); g.copyFromArray(np.clip(D,-.05,.05).astype(np.float32)); P,Q=g.convertToQuads(isovalue=0.); P=P*vx+lo
        F=np.stack([s.alan(nm,P) for nm in s.order],1); rg=F.argmin(1); so=np.sort(F,1); gap=so[:,1]-so[:,0] if F.shape[1]>1 else np.ones(len(P))
        nr=np.zeros_like(P); q=[P[Q[:,i]] for i in range(4)]; fn=np.cross(q[2]-q[0],q[3]-q[1])
        for i in range(4): np.add.at(nr,Q[:,i],fn)
        nr/=np.maximum(la.norm(nr,axis=1),1e-9)[:,None]
        if ((P-P.mean(0))*nr).sum()<0: nr=-nr
        def fr(f,o,off=0): return np.array([NZ.fractal(Vector((p[0]*f[0]+off,p[1]*f[1],p[2]*f[2])),.8,2.1,o) for p in P])
        N={'iri':fr((7,5,7),3,seed),'kat':fr((16,5,16),3,seed+4),'tel':fr((70,9,70),3,seed+8),'ince':fr((60,60,60),3,seed+12)}
        a=np.array([s.amp[nm] for nm in s.order])[rg]
        col=np.array([s.col[nm] for nm in s.order])[rg]
        col=boya(P,col,rg,N,s); col=np.clip(col,0,1); col*=(.55+.45*ss(0,.012,gap))[:,None]
        H=P+nr*(-np.abs(N['kat'])*a[:,0]+N['tel']*a[:,1]+N['ince']*.0008)[:,None]
        sc=bpy.context.scene
        for nm in (s.name,s.name+'_Yuksek'):
            if nm in bpy.data.objects: bpy.data.objects.remove(bpy.data.objects[nm],do_unlink=True)
        me=bpy.data.meshes.new(s.name+'_Yuksek'); me.from_pydata([to_b(p) for p in H],[],[tuple(f) for f in Q]); me.shade_smooth(); high=bpy.data.objects.new(s.name+'_Yuksek',me); sc.collection.objects.link(high)
        at=me.color_attributes.new('Renk','FLOAT_COLOR','POINT'); at.data.foreach_set('color',np.c_[col,np.ones(len(col))].astype(np.float32).ravel())
        bm=bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free()
        low=high.copy(); low.data=me.copy(); low.name=low.data.name=s.name; sc.collection.objects.link(low)
        zc=-P[P[:,1]>headY][:,2].mean(); tri=len(Q)*2
        def warp(o,inv):
            c=np.empty(len(o.data.vertices)*3); o.data.vertices.foreach_get('co',c); c=c.reshape(-1,3); K=headK; z=np.where(c[:,2]>headY,headY+(c[:,2]-headY)/(1+K),c[:,2]) if inv else c[:,2]; w=1+K*ss(headY,headY+.08,z)
            if inv: c[:,0]/=w; c[:,1]=(c[:,1]-zc)/w+zc; c[:,2]=z
            else: c[:,0]*=w; c[:,1]=(c[:,1]-zc)*w+zc; c[:,2]=np.where(z>headY,headY+(z-headY)*(1+K),z)
            o.data.vertices.foreach_set('co',c.ravel()); o.data.update()
        warp(low,False); m=low.modifiers.new('d','DECIMATE'); m.ratio=tris/tri; dg=bpy.context.evaluated_depsgraph_get(); m2=bpy.data.meshes.new_from_object(low.evaluated_get(dg)); low.modifiers.clear(); low.data=m2; m2.name=s.name; warp(low,True)
        if 'Renk' in m2.color_attributes: m2.color_attributes.remove(m2.color_attributes['Renk'])
        # uv: kafa daha cok yer alir
        for o in sc.objects: o.select_set(o==low)
        bpy.context.view_layer.objects.active=low; isH=[p.center[2]>headY+.02 for p in m2.polygons]
        for want in(True,False):
            bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='DESELECT'); bpy.ops.object.mode_set(mode='OBJECT'); m2.polygons.foreach_set('select',[h==want for h in isH]); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.uv.smart_project(angle_limit=math.radians(66),island_margin=.003); bpy.ops.object.mode_set(mode='OBJECT')
        uvl=m2.uv_layers.active.data
        for want,bo in((True,2.4),(False,1.)):
            A3=A2=0
            for p,h in zip(m2.polygons,isH):
                if h==want: A3+=p.area; u=[uvl[i].uv for i in p.loop_indices]; A2+=abs(sum(u[i-1][0]*u[i][1]-u[i][0]*u[i-1][1] for i in range(len(u))))/2
            k=math.sqrt(A3/max(A2,1e-9))*bo
            for p,h in zip(m2.polygons,isH):
                if h==want:
                    for i in p.loop_indices: uvl[i].uv=uvl[i].uv*k
        bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(rotate=True,scale=True,margin=.004); bpy.ops.object.mode_set(mode='OBJECT'); m2.shade_smooth()
        # pisirme
        mt=bpy.data.materials.new('yk'); mt.use_nodes=True; nt=mt.node_tree; nt.nodes.clear(); L=nt.links.new; nd=nt.nodes.new
        out=nd('ShaderNodeOutputMaterial'); vc=nd('ShaderNodeVertexColor'); vc.layer_name='Renk'; ao=nd('ShaderNodeAmbientOcclusion'); ao.inputs['Distance'].default_value=.08; mx=nd('ShaderNodeVectorMath'); mx.operation='SCALE'; em=nd('ShaderNodeEmission'); df=nd('ShaderNodeBsdfDiffuse')
        L(vc.outputs[0],mx.inputs[0]); L(ao.outputs['AO'],mx.inputs['Scale']); L(mx.outputs[0],em.inputs[0]); L(em.outputs[0],out.inputs[0]); high.data.materials.clear(); high.data.materials.append(mt)
        old=bpy.data.materials.get('M_'+s.name)
        if old: bpy.data.materials.remove(old)
        ml=bpy.data.materials.new('M_'+s.name); ml.use_nodes=True; sn=ml.node_tree; low.data.materials.clear(); low.data.materials.append(ml); tn=sn.nodes.new('ShaderNodeTexImage'); sn.nodes.active=tn
        im=[]
        for sf,nc in(('_Renk',0),('_Normal',1)):
            i=bpy.data.images.get(s.name+sf)
            if i: bpy.data.images.remove(i)
            i=bpy.data.images.new(s.name+sf,tex,tex); im.append(i)
            if nc: i.colorspace_settings.name='Non-Color'
        eng=sc.render.engine; sc.render.engine='CYCLES'; sc.cycles.samples=10
        for o in sc.objects: o.select_set(o in(high,low)); o.hide_render=o not in(high,low)
        bpy.context.view_layer.objects.active=low; kw=dict(use_selected_to_active=True,cage_extrusion=.012,max_ray_distance=.03,margin=6)
        tn.image=im[0]; bpy.ops.object.bake(type='EMIT',**kw); L(df.outputs[0],out.inputs[0]); tn.image=im[1]; bpy.ops.object.bake(type='NORMAL',**kw)
        sc.render.engine=eng; d=PROJ+'/Assets/_Proje/Models/'+folder+'/'; os.makedirs(d,exist_ok=True)
        for i in im: i.filepath_raw=d+i.name+'.png'; i.file_format='PNG'; i.save(); i.pack()
        for o in sc.objects: o.hide_render=False
        bpy.data.objects.remove(high,do_unlink=True)  # ham yontu dosyayi sisirmesin; betikten yeniden cikar
        bs=next(x for x in sn.nodes if x.type=='BSDF_PRINCIPLED'); bs.inputs['Roughness'].default_value=.85; tn.image=im[0]; sn.links.new(tn.outputs[0],bs.inputs['Base Color']); t2=sn.nodes.new('ShaderNodeTexImage'); t2.image=im[1]; nm=sn.nodes.new('ShaderNodeNormalMap'); sn.links.new(t2.outputs[0],nm.inputs['Color']); sn.links.new(nm.outputs[0],bs.inputs['Normal'])
        for o in sc.objects: o.select_set(o==low)
        bpy.context.view_layer.objects.active=low
        bpy.ops.export_scene.fbx(filepath=d+s.name+'.fbx',use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,bake_anim=False,mesh_smooth_type='OFF',use_tspace=False)
        print(s.name,sum(len(p.vertices)-2 for p in low.data.polygons),'ucgen yuksek',tri); return low
def kafa(h,c,yas=1.,burun=1.,skin='deri',goz='goz'):
    """c: kafa merkezi; yuz +z. yas arttikca cokuk yanak, kalin kas"""
    x0,y0,z0=c; E=lambda x,y,z,r,k=.02,rot=None:h.ell((x0+x,y0+y,z0+z),r,k,rot); C=lambda a,b,ra,rb,k=.015:h.cone((x0+a[0],y0+a[1],z0+a[2]),(x0+b[0],y0+b[1],z0+b[2]),ra,rb,k)
    h.cur=skin
    E(0,.035,-.015,(.077,.092,.095)); E(0,-.03,.03,(.06,.075,.065),.035); E(0,-.095,.055,(.026,.02,.024),.03)
    for s in(-1,1):
        E(s*.048,-.018,.062,(.02,.015,.018),.02); C((s*.006,.022,.085),(s*.05,.026,.07),.011,.010,.018)
        C((s*.062,-.035,.0),(s*.035,-.085,.045),.016,.015,.025)
        E(s*.079,-.012,-.008,(.009,.03,.019),.008,(0,s*18,s*-8)); h.oy(skin,(x0+s*.083,y0-.012,z0+.001),(.005,.018,.01),.006)
        h.oy(skin,(x0+s*.031,y0+.004,z0+.089),(.019,.0125,.017),.012); h.oy(skin,(x0+s*.058,y0-.052,z0+.06),(.016,.026+.01*yas,.016),.03)
        C((s*.013,.0105,.083),(s*.046,.009,.072),.0045,.004,.005); C((s*.015,-.0065,.083),(s*.045,-.005,.072),.0045,.004,.006)
        C((s*.018,-.018,.087),(s*.034,-.06,.075),.006,.005,.014)
    C((0,.018,.086),(0,-.022,.104+.012*burun),.0085,.0115,.014); E(0,-.028,.104+.012*burun,(.0125,.0115,.0125),.01)
    for s in(-1,1): E(s*.012,-.031,.096+.008*burun,(.0085,.008,.011),.008)
    C((-.02,-.058,.083),(.02,-.058,.083),.0065,.0065,.008); C((-.018,-.068,.081),(.018,-.068,.081),.0065,.0065,.006)
    h.cur=goz
    for s in(-1,1): E(s*.031,.002,.066,(.0155,.0155,.0155),.002)

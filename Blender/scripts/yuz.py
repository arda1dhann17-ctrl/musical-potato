# Camera, lights and open-jaw pose for the jumpscare face
import bpy,math
from mathutils import Matrix,Vector
sc=bpy.data.scenes['Canavar']; arm=next(o for o in sc.objects if o.type=='ARMATURE')
def rot(b,deg,ax=(1,0,0)):
    pb=arm.pose.bones[b]; r=Matrix.Rotation(math.radians(deg),4,ax); rest=pb.bone.matrix_local.to_3x3().to_4x4()
    pb.rotation_mode='QUATERNION'; pb.rotation_quaternion=(rest.inverted()@r@rest).to_quaternion()
def get(nm,mk):
    o=bpy.data.objects.get(nm) or bpy.data.objects.new(nm,mk())
    if o.name not in sc.objects: sc.collection.objects.link(o)
    return o
JAW=globals().get('JAW',50); rot('jaw',JAW)
cam=get('YuzKam',lambda:bpy.data.cameras.new('YuzKam')); cam.data.lens=62; cam.location=(0,-1.12,2.47); cam.rotation_euler=(math.radians(90),0,0); sc.camera=cam
sc.render.resolution_x=sc.render.resolution_y=1024
for nm,loc,e,c,sz in(('K1',(.22,-.9,2.12),7,(1,.86,.68),.12),('K2',(-.7,.25,2.95),12,(.5,.6,1),.3)):
    l=get(nm,lambda:bpy.data.lights.new(nm,'AREA')); l.location=loc; l.data.energy=e; l.data.color=c; l.data.size=sz
    l.rotation_euler=(Vector((0,-.1,2.5))-l.location).to_track_quat('-Z','Y').to_euler()
w=bpy.data.worlds.get('Siyah') or bpy.data.worlds.new('Siyah'); w.use_nodes=True
for n in w.node_tree.nodes:
    if n.type=='BACKGROUND': n.inputs[0].default_value=(0,0,0,1)
sc.world=w; sc.render.engine='BLENDER_EEVEE'

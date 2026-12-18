"""Original stylized humanoid with deform rig and right-hand bottle attachment."""
import bpy, math, os, json
from mathutils import Vector, Matrix
OUT=os.path.dirname(os.path.abspath(__file__))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
scene.unit_settings.scale_length=1
model=bpy.data.collections.new('CHARACTER_AND_BOTTLE')
scene.collection.children.link(model)

def material(name,color,roughness=.5,metallic=0):
    m=bpy.data.materials.new(name)
    m.diffuse_color=(*color,1)
    m.use_nodes=True
    s=m.node_tree.nodes.get('Principled BSDF')
    s.inputs['Base Color'].default_value=(*color,1)
    s.inputs['Roughness'].default_value=roughness
    s.inputs['Metallic'].default_value=metallic
    return m
skin=material('Skin - warm brown',(.50,.27,.15))
shirt=material('Shirt - deep teal',(.025,.34,.32))
pants=material('Trousers - navy',(.035,.065,.12))
shoe=material('Sneakers - coral',(.9,.19,.08))
sole=material('Soles and eye whites',(.91,.92,.86))
hair=material('Hair and pupils',(.022,.014,.012))
accent=material('Shirt trim',(.09,.62,.51))
bottle_mat=material('Bottle - blue reusable aluminum',(.04,.30,.57),.3,.5)
cap_mat=material('Bottle cap - dark blue',(.018,.07,.12),.35)
label=material('Bottle label - ivory',(.92,.88,.68))
parts=[]
def register(obj,name,mat,bone):
    obj.name=name
    for c in list(obj.users_collection): c.objects.unlink(obj)
    model.objects.link(obj)
    obj.data.materials.append(mat)
    for p in obj.data.polygons: p.use_smooth=True
    if bone: parts.append((obj,bone))
    return obj

def ellipsoid(name,loc,scale,mat,bone):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=20,ring_count=12,radius=1,location=loc)
    o=bpy.context.object
    o.scale=scale
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    return register(o,name,mat,bone)

def limb(name,a,b,r1,r2,mat,bone):
    a,b=Vector(a),Vector(b)
    bpy.ops.mesh.primitive_cone_add(vertices=20,radius1=r1,radius2=r2,depth=(b-a).length,location=(a+b)/2)
    o=bpy.context.object
    o.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler()
    bevel=o.modifiers.new('Rounded edge','BEVEL');bevel.width=min(r1,r2)*.32;bevel.segments=3
    bpy.context.view_layer.objects.active=o
    bpy.ops.object.modifier_apply(modifier=bevel.name)
    return register(o,name,mat,bone)

# Bone rest positions already form a comfortable holding pose.
bones={}
def bone(name,a,b,parent=None): bones[name]=(a,b,parent)
bone('root',(0,0,0),(0,0,.16))
bone('hips',(0,0,.86),(0,0,1.00),'root')
bone('spine',(0,0,1.00),(0,0,1.20),'hips')
bone('chest',(0,0,1.20),(0,0,1.45),'spine')
bone('neck',(0,0,1.45),(0,0,1.54),'chest')
bone('head',(0,0,1.54),(0,0,1.79),'neck')
for side,x in [('L',.105),('R',-.105)]:
    hip=(x,0,.91);knee=(x,-.015,.51);ankle=(x,0,.13)
    bone('thigh.'+side,hip,knee,'hips')
    bone('shin.'+side,knee,ankle,'thigh.'+side)
    bone('foot.'+side,ankle,(x,-.18,.08),'shin.'+side)
    limb('Trouser thigh '+side,hip,knee,.085,.071,pants,'thigh.'+side)
    ellipsoid('Knee '+side,knee,(.071,.071,.075),pants,'shin.'+side)
    limb('Trouser shin '+side,knee,ankle,.069,.052,pants,'shin.'+side)
    ellipsoid('Sneaker '+side,(x,-.065,.077),(.075,.145,.065),shoe,'foot.'+side)
    ellipsoid('Sole '+side,(x,-.065,.035),(.078,.148,.027),sole,'foot.'+side)
    for z in (.095,.12):
        ellipsoid('Lace '+side,(x,-.145,z),(.04,.009,.006),sole,'foot.'+side)

ellipsoid('Hips',(0,0,.935),(.19,.12,.13),pants,'hips')
ellipsoid('Shirt body',(0,0,1.235),(.235,.135,.27),shirt,'chest')
ellipsoid('Shirt hem',(0,0,1.025),(.19,.12,.035),accent,'spine')
limb('Neck',(0,0,1.44),(0,0,1.57),.065,.065,skin,'neck')
ellipsoid('Collar',(0,0,1.455),(.09,.085,.022),accent,'chest')
ellipsoid('Head',(0,-.005,1.65),(.123,.108,.151),skin,'head')
ellipsoid('Hair cap',(0,.014,1.746),(.125,.103,.066),hair,'head')
ellipsoid('Hair sweep',(-.045,-.060,1.756),(.082,.052,.045),hair,'head')
for x in (-.123,.123): ellipsoid('Ear',(x,0,1.65),(.025,.022,.039),skin,'head')
for x in (-.045,.045):
    ellipsoid('Eye white',(x,-.101,1.675),(.028,.014,.032),sole,'head')
    ellipsoid('Pupil',(x,-.113,1.675),(.012,.007,.017),hair,'head')
    ellipsoid('Eyebrow',(x,-.104,1.718),(.031,.008,.007),hair,'head')
ellipsoid('Nose',(0,-.115,1.641),(.019,.022,.025),skin,'head')
ellipsoid('Smile',(0,-.105,1.602),(.034,.008,.006),hair,'head')

for side,shoulder,elbow,wrist,tip in [
    ('R',(-.225,0,1.40),(-.385,-.06,1.15),(-.43,-.34,1.16),(-.43,-.42,1.16)),
    ('L',(.225,0,1.40),(.30,0,1.16),(.32,-.045,.95),(.32,-.06,.87))]:
    bone('clavicle.'+side,(0,0,1.42),shoulder,'chest')
    bone('upper_arm.'+side,shoulder,elbow,'clavicle.'+side)
    bone('forearm.'+side,elbow,wrist,'upper_arm.'+side)
    bone('hand.'+side,wrist,tip,'forearm.'+side)
    ellipsoid('Sleeve '+side,shoulder,(.087,.085,.105),shirt,'upper_arm.'+side)
    limb('Upper arm '+side,shoulder,elbow,.065,.048,skin,'upper_arm.'+side)
    ellipsoid('Elbow '+side,elbow,(.049,.049,.049),skin,'forearm.'+side)
    limb('Forearm '+side,elbow,wrist,.048,.035,skin,'forearm.'+side)
    if side=='R':
        ellipsoid('Right palm',(-.43,-.383,1.16),(.047,.055,.034),skin,'hand.R')
    else:
        ellipsoid('Left palm',(.32,-.055,.902),(.043,.028,.062),skin,'hand.L')

# Four curled fingers close around the blue bottle; each has three pose bones.
for i,z in enumerate((1.124,1.145,1.166,1.187)):
    pts=[(-.469,-.404,z),(-.480,-.448,z),(-.451,-.489,z),(-.419,-.489,z)]
    parent='hand.R'
    for j in range(3):
        name=f'finger_{i+1}_{j+1}.R'
        bone(name,pts[j],pts[j+1],parent)
        limb(name,pts[j],pts[j+1],.010,.009,skin,name)
        ellipsoid(name+'_joint',pts[j+1],(.010,.010,.010),skin,name)
        parent=name
thumb=[(-.395,-.391,1.155),(-.387,-.433,1.193),(-.405,-.463,1.193)]
for j in range(2):
    name=f'thumb_{j+1}.R'
    bone(name,thumb[j],thumb[j+1],'hand.R' if j==0 else 'thumb_1.R')
    limb(name,thumb[j],thumb[j+1],.014,.012,skin,name)
    ellipsoid(name+'_joint',thumb[j+1],(.012,.012,.012),skin,name)
for i,x in enumerate((.290,.310,.330,.350)):
    pts=[(x,-.06,.88),(x,-.066,.84),(x,-.080,.814)]
    for j in range(2):
        name=f'finger_{i+1}_{j+1}.L'
        bone(name,pts[j],pts[j+1],'hand.L' if j==0 else f'finger_{i+1}_1.L')
        limb(name,pts[j],pts[j+1],.009,.008,skin,name)
bone('thumb_1.L',(.281,-.055,.921),(.268,-.073,.875),'hand.L')
limb('Left thumb',(.281,-.055,.921),(.268,-.073,.875),.013,.011,skin,'thumb_1.L')

# Closed lathed bottle, separate from the body and rigidly bound to hand.R.
profile=[(0,1.04),(.032,1.04),(.042,1.049),(.042,1.235),(.038,1.25),(.024,1.27),(.022,1.285),(0,1.285)]
verts=[];faces=[];segments=32
for r,z in profile:
    for i in range(segments):
        angle=2*math.pi*i/segments
        verts.append((-.43+r*math.cos(angle),-.451+r*math.sin(angle),z))
for j in range(len(profile)-1):
    for i in range(segments):
        faces.append((j*segments+i,j*segments+(i+1)%segments,(j+1)*segments+(i+1)%segments,(j+1)*segments+i))
mesh=bpy.data.meshes.new('Bottle lathe mesh');mesh.from_pydata(verts,[],faces);mesh.update()
obj=bpy.data.objects.new('Bottle - removable prop',mesh);model.objects.link(obj)
register(obj,obj.name,bottle_mat,'hand.R')
limb('Bottle screw cap',(-.43,-.451,1.28),(-.43,-.451,1.309),.025,.025,cap_mat,'hand.R')
limb('Bottle ivory label',(-.43,-.451,1.07),(-.43,-.451,1.105),.0426,.0426,label,'hand.R')

bpy.ops.object.armature_add(enter_editmode=True,location=(0,0,0))
rig=bpy.context.object;rig.name='Humanoid_Rig'
for c in list(rig.users_collection): c.objects.unlink(rig)
model.objects.link(rig)
rig.data.edit_bones.remove(rig.data.edit_bones[0])
for name,(a,b,parent) in bones.items():
    eb=rig.data.edit_bones.new(name);eb.head=a;eb.tail=b
    if parent: eb.parent=rig.data.edit_bones[parent]
bpy.ops.object.mode_set(mode='OBJECT')
rig.show_in_front=True;rig.data.display_type='OCTAHEDRAL'
for obj,name in parts:
    group=obj.vertex_groups.new(name=name)
    group.add(list(range(len(obj.data.vertices))),1,'REPLACE')
    mod=obj.modifiers.new('Humanoid skin','ARMATURE');mod.object=rig
    obj.parent=rig
rig['Bottle_attachment_bone']='hand.R'
rig['Rig_style']='Segmented stylized humanoid; rigid weights; pose-ready; no animations included'
bpy.ops.object.empty_add(type='PLAIN_AXES',location=(-.43,-.451,1.16))
grip=bpy.context.object;grip.name='BottleGrip.R'
for c in list(grip.users_collection): c.objects.unlink(grip)
model.objects.link(grip)
grip.empty_display_size=.06
constraint=grip.constraints.new('CHILD_OF');constraint.target=rig;constraint.subtarget='hand.R'
constraint.inverse_matrix=rig.pose.bones['hand.R'].matrix.inverted()

bpy.ops.object.select_all(action='DESELECT')
for obj in model.objects: obj.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT,'Bottle_Holder_Humanoid.fbx'),use_selection=True,
    object_types={'ARMATURE','MESH','EMPTY'},add_leaf_bones=False,bake_anim=False,
    axis_forward='-Z',axis_up='Y',apply_unit_scale=True)
bpy.ops.export_scene.gltf(filepath=os.path.join(OUT,'Bottle_Holder_Humanoid.glb'),
    export_format='GLB',use_selection=True,export_animations=False)

# Separate studio objects for the preview only.
studio=bpy.data.collections.new('PREVIEW_STUDIO');scene.collection.children.link(studio)
def move_studio(obj):
    for c in list(obj.users_collection): c.objects.unlink(obj)
    studio.objects.link(obj)
def aim(obj,p): obj.rotation_euler=(Vector(p)-obj.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,.005))
o=bpy.context.object;o.name='Preview floor';o.data.materials.append(material('Backdrop',(.095,.13,.16)));move_studio(o)
for loc,power,size in [((-3,-4,5),500,4),((3,-1,3),350,3),((0,3,4),650,3)]:
    bpy.ops.object.light_add(type='AREA',location=loc);o=bpy.context.object
    o.data.energy=power;o.data.shape='DISK';o.data.size=size;aim(o,(0,0,1));move_studio(o)
bpy.ops.object.camera_add(location=(-2.7,-5,2.6));o=bpy.context.object
aim(o,(-.05,-.05,.96));o.data.type='ORTHO';o.data.ortho_scale=2.23;scene.camera=o;move_studio(o)
scene.render.engine='CYCLES';scene.cycles.samples=40;scene.cycles.use_denoising=True
scene.render.resolution_x=1100;scene.render.resolution_y=1300;scene.render.resolution_percentage=100
scene.world.color=(.18,.18,.18)
scene.render.image_settings.file_format='PNG';scene.render.filepath=os.path.join(OUT,'Character_Preview.png')
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        area.spaces.active.region_3d.view_distance=3
        area.spaces.active.region_3d.view_location=(0,0,1)
        area.spaces.active.shading.type='MATERIAL'
bpy.ops.object.select_all(action='DESELECT');rig.select_set(True);bpy.context.view_layer.objects.active=rig
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT,'Bottle_Holder_Humanoid.blend'))
bpy.ops.render.render(write_still=True)
triangles=sum(len(p.vertices)-2 for o,_ in parts for p in o.data.polygons)
with open(os.path.join(OUT,'model_info.json'),'w') as f:
    json.dump({'bones':len(bones),'triangles':triangles,'mesh_parts':len(parts),'height_m':1.812,
      'attachment_bone':'hand.R','weighting':'Rigid segment weights','animations':0},f,indent=2)
print('CHARACTER_COMPLETE',len(bones),'bones',triangles,'triangles')

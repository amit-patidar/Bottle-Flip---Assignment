import bpy, os, math, json
from mathutils import Vector
out=os.path.dirname(os.path.abspath(__file__))
bpy.ops.wm.open_mainfile(filepath=os.path.join(out,'Bottle_Holder_Humanoid.blend'))
rig=bpy.data.objects['Humanoid_Rig']
prop=bpy.data.objects['Bottle - removable prop']
foot=bpy.data.objects['Sneaker L']
def point(o):
    graph=bpy.context.evaluated_depsgraph_get()
    ev=o.evaluated_get(graph)
    return ev.matrix_world @ ev.data.vertices[10].co
before=point(prop);foot_before=point(foot)
hand=rig.pose.bones['hand.R'];hand.rotation_mode='XYZ'
hand.rotation_euler.x=math.radians(25)
bpy.context.view_layer.update()
movement=(point(prop)-before).length
assert movement>.005, f'Bottle did not follow hand: {movement}'
assert (point(foot)-foot_before).length<1e-5
hand.rotation_euler.x=0
bpy.context.view_layer.update()
assert (point(prop)-before).length<1e-5
print('POSE_CHECK_PASS',movement)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=os.path.join(out,'Bottle_Holder_Humanoid.glb'))
rigs=[o for o in bpy.context.scene.objects if o.type=='ARMATURE']
assert len(rigs)==1
assert 'hand.R' in rigs[0].data.bones
prop=bpy.data.objects.get('Bottle - removable prop')
assert prop and any(m.type=='ARMATURE' for m in prop.modifiers)
assert not any(o.type in ('CAMERA','LIGHT') for o in bpy.context.scene.objects)
print('GLB_REIMPORT_PASS',len(rigs[0].data.bones),'bones')

"""Run with Blender --background --python create_table.py."""
import bpy
import math
import os
import json
from mathutils import Vector
import numpy as np

OUT = os.path.dirname(os.path.abspath(__file__))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)

# An original, tileable wood texture shared by the portable exports.
n = 512
y, x = np.mgrid[0:n, 0:n].astype(float) / n
rng = np.random.default_rng(17)
warp = x + .005 * np.sin(2*math.pi*y) + .003 * np.sin(6*math.pi*y)
grain = .035*np.sin(2*math.pi*64*warp) + .018*np.sin(2*math.pi*139*warp)
grain += .025*np.sin(2*math.pi*(4*x + .15*np.sin(2*math.pi*y)))
grain += rng.normal(0, .008, (n,n))
rgba = np.ones((n,n,4), dtype=np.float32)
for c, base in enumerate((.54, .31, .15)):
    rgba[:,:,c] = np.clip(base + grain*(1 if c == 0 else .75),0,1)
tex = bpy.data.images.new('Warm_Oak_BaseColor', width=n, height=n)
tex.pixels.foreach_set(rgba.ravel())
tex.filepath_raw = os.path.join(OUT, 'Table_Wood_BaseColor.png')
tex.file_format = 'PNG'
tex.save()

wood = bpy.data.materials.new('Warm Oak')
wood.use_nodes = True
shader = wood.node_tree.nodes.get('Principled BSDF')
shader.inputs['Roughness'].default_value = .48
image_node = wood.node_tree.nodes.new('ShaderNodeTexImage')
image_node.image = tex
wood.node_tree.links.new(image_node.outputs['Color'], shader.inputs['Base Color'])
wood.diffuse_color = (.54,.31,.15,1)

model = bpy.data.collections.new('TABLE_MODEL')
bpy.context.scene.collection.children.link(model)

def box(name, location, size, bevel):
    bpy.ops.mesh.primitive_cube_add(size=1, location=location)
    obj = bpy.context.object
    obj.name = name
    obj.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    for coll in list(obj.users_collection):
        coll.objects.unlink(obj)
    model.objects.link(obj)
    obj.data.materials.append(wood)
    mod = obj.modifiers.new('Soft manufactured edges', 'BEVEL')
    mod.width = bevel
    mod.segments = 3
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=mod.name)
    mod = obj.modifiers.new('Weighted corner normals', 'WEIGHTED_NORMAL')
    bpy.ops.object.modifier_apply(modifier=mod.name)
    return obj

# Dimensions in meters. One continuous tabletop for a clean playable surface.
box('Tabletop', (0,0,.735), (1.8,.9,.05), .009)
for x in (-.76,.76):
    for y in (-.31,.31):
        box('Leg_%s_%s' % ('L' if x<0 else 'R','Front' if y<0 else 'Back'),
            (x,y,.355), (.075,.075,.71), .004)
for y in (-.31,.31):
    box('Long_Apron_Front' if y<0 else 'Long_Apron_Back',
        (0,y,.65), (1.445,.035,.12), .003)
for x in (-.76,.76):
    box('Short_Apron_Left' if x<0 else 'Short_Apron_Right',
        (x,0,.65), (.035,.545,.12), .003)

scene = bpy.context.scene
scene.unit_settings.system = 'METRIC'
scene.unit_settings.scale_length = 1
bpy.ops.object.select_all(action='DESELECT')
for obj in model.objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = model.objects['Tabletop']
# Preserve object placement while placing every component pivot at floor center.
scene.cursor.location = (0,0,0)
bpy.ops.object.origin_set(type='ORIGIN_CURSOR')

bpy.ops.export_scene.fbx(filepath=os.path.join(OUT,'Wooden_Table.fbx'),
    use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y',
    apply_unit_scale=True, bake_anim=False, path_mode='COPY', embed_textures=True)
bpy.ops.export_scene.gltf(filepath=os.path.join(OUT,'Wooden_Table.glb'),
    export_format='GLB', use_selection=True)

# Studio setup kept in a separate collection; never included in exports.
studio = bpy.data.collections.new('PREVIEW_STUDIO')
scene.collection.children.link(studio)
def studio_object(obj):
    for coll in list(obj.users_collection):
        coll.objects.unlink(obj)
    studio.objects.link(obj)

bpy.ops.mesh.primitive_plane_add(size=200, location=(0,0,-.006))
floor = bpy.context.object
floor.name = 'Preview floor (not exported)'
studio_object(floor)
mat = bpy.data.materials.new('Studio warm gray')
mat.diffuse_color=(.15,.17,.19,1)
floor.data.materials.append(mat)

def aim(obj, point):
    obj.rotation_euler = (Vector(point)-obj.location).to_track_quat('-Z','Y').to_euler()

for name, loc, power, size in [('Key', (0,-3,4), 500, 4),
                               ('Fill', (-3,1,2.5), 350, 3),
                               ('Rim', (2,2,3), 550, 2)]:
    bpy.ops.object.light_add(type='AREA', location=loc)
    obj=bpy.context.object
    obj.name=name
    obj.data.energy=power
    obj.data.shape='DISK'
    obj.data.size=size
    aim(obj,(0,0,.4))
    studio_object(obj)
bpy.ops.object.camera_add(location=(2.6,-3,2))
camera=bpy.context.object
aim(camera,(0,0,.39))
camera.data.type='ORTHO'
camera.data.ortho_scale=2.7
studio_object(camera)
scene.camera=camera
scene.render.engine='CYCLES'
scene.cycles.samples=48
scene.cycles.use_denoising=True
scene.render.resolution_x=1400
scene.render.resolution_y=1100
scene.render.resolution_percentage=100
scene.world.color=(.22,.22,.22)
scene.render.image_settings.file_format='PNG'
scene.render.filepath=os.path.join(OUT,'Wooden_Table_Preview.png')
scene.view_settings.view_transform='AgX'

for area in bpy.context.screen.areas:
    if area.type == 'VIEW_3D':
        area.spaces.active.region_3d.view_distance=3
        area.spaces.active.region_3d.view_location=(0,0,.4)
        area.spaces.active.shading.type='MATERIAL'
tex.pack()
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT,'Wooden_Table.blend'))
bpy.ops.render.render(write_still=True)

triangles = sum(len(p.vertices)-2 for obj in model.objects for p in obj.data.polygons)
with open(os.path.join(OUT,'model_info.json'),'w') as f:
    json.dump({'dimensions_m':[1.8,.9,.76], 'mesh_objects':len(model.objects),
               'triangles':triangles,'pivot':'floor center','texture':'512 x 512 base color'},f,indent=2)
print('TABLE_EXPORT_COMPLETE', triangles, 'triangles')

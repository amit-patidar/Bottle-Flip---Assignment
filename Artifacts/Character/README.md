# Bottle holder humanoid

Original stylized character created in Blender 5.3. Approximately 1.8 metres tall.

- `Bottle_Holder_Humanoid.blend`: editable source, rig, bottle, and preview studio.
- `Bottle_Holder_Humanoid.fbx`: character, skeleton, and bottle export.
- `Bottle_Holder_Humanoid.glb`: portable character, skeleton, bottle, and materials.
- `Character_Preview.png`: rendered holding pose.

Select `Humanoid_Rig` and enter Pose Mode to pose the body and fingers.
The character starts in a bottle-holding pose. Rotate `forearm.R` or `hand.R`
to move the held bottle. `BottleGrip.R` marks its grip location.

The bottle, cap, and label are separate meshes rigidly weighted to `hand.R`.
To replace the prop, hide these three meshes and attach your replacement to
the same bone. For a physics release, detach the replacement in your game.

This is a segmented stylized rig with rigid weights, rather than a continuous
skin with blended joint deformation. No animations, IK controls, colliders,
or game scripts are included. Unity Humanoid avatar mapping has not been tested.
Studio lighting, camera, and floor are excluded from FBX and GLB.

Run `create_character.py` with Blender in background mode to regenerate files.

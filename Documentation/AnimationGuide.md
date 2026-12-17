# Bottle animation editing

The bottle throw uses native Unity Animation Clips and `CapGripAnimator.controller` in `Assets/FlipStrike/Animations`. DOTween is not required. These are original editable keyframes created with Codex assistance, not imported bottle-flip footage or an imported flip animation.

Select **FirstPersonPlayer** in the saved `FlipStrike` scene, then open **Window → Animation → Animation**. Choose a clip from the dropdown. The Animator has six states. A click starts the selected flip clip immediately; there is no scoop stage.

| Clip | Keyframes to edit |
| --- | --- |
| `CapGripIdle` | Small hand offset while the cap is held. |
| `ReverseFlipOne` | Near-throw rotation and flight curves. |
| `ReverseFlipTwo` | Longer-throw preset, retaining the user's reduced rotation keys. The name does not regenerate or enforce an extra rotation. |
| `BottleLand` | Small contact dip and settling rotation. |
| `BottleMiss` | Tip and sink on water. |
| `CapRetrieve` | Return to the cap grip and close the fingers. |

The `Travel` X curve is normalized progress from release to impact; Y is the height above that path in metres. Code adapts the path to the clicked point and moving target. The clips own timing, height, reverse spin, finger poses and hand offsets. Hand offsets are converted to the current camera view by the arm posing code. Inspect the full throw in Play Mode after changing it.

Keep flight rotation keys in Euler mode and preview the full curve after editing it. Intermediate keys determine the direction and number of rotations. Keep the trajectory under the HUD. Test both a target hit and a water miss after editing.

The **Configure Bottle Animations** menu only wires the saved assets and removes the retired scoop state. Keyframe-generation code has been removed, so it cannot recreate deleted clips or overwrite edited keys. Scoring still happens at impact, and another click is ignored until the bottle has returned.

Suggested accurate submission wording: “Original Unity keyframe animations and Animator playback, created with AI assistance; gameplay code adapts each throw to the selected landing point.” Update that disclosure to match any further work you perform yourself.

This revision is for Editor review. No new player build has been created.

## Remaining runtime code

The old procedural spin axis, spin-angle calculation, flight-duration field and arc-height fields are removed. Animation keyframes supply the bottle's full rotations. Runtime `releaseRotation` and `retrieveRotation` are still used to align the parent with the target and return from a tipped water miss to the cap grip. Hand/forearm rotation calculations keep the model connected and framed to the camera. Removing those active calculations would break alignment; they are not duplicate flip animation.

The old court-local input adapter, target-screen-position helper, temporary bottle/progress accessors, cached landing fields, instant-score fallback and unused round landing event have also been removed. Feedback now follows the bottle's actual impact directly.

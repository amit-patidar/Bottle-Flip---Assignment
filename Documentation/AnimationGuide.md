# Bottle animation editing

The bottle throw uses native Unity Animation Clips and `CapGripAnimator.controller` in `Assets/FlipStrike/Animations`. DOTween is not required. These are original editable keyframes created with Codex assistance, not imported bottle-flip footage or an imported flip animation.

Select **FirstPersonPlayer** in the saved `FlipStrike` scene, then open **Window → Animation → Animation**. Choose a clip from the dropdown. The Animator window shows the seven states; gameplay selects the relevant state when a throw starts or lands.

| Clip | Keyframes to edit |
| --- | --- |
| `CapGripIdle` | Small hand offset while the cap is held. |
| `CapScoop` | `HandPose` drops then rises; `GripSwing` swings the hanging bottle around its cap; fingers open at release. |
| `ReverseFlipOne` | Bottle local X rotation goes from 0 to **−360°**. |
| `ReverseFlipTwo` | Bottle local X rotation goes from 0 to **−720°**. |
| `BottleLand` | Small contact dip and settling rotation. |
| `BottleMiss` | Tip and sink on water. |
| `CapRetrieve` | Return to the cap grip and close the fingers. |

The `Travel` X curve is normalized progress from release to impact; Y is the height above that path in metres. Code adapts the path to the clicked point and moving target. The clips own timing, height, reverse spin, finger poses and hand offsets. Hand offsets are converted to the current camera view by the arm posing code, so inspect the full scoop in Play Mode after changing it.

Keep the flight rotation keys in Euler mode and retain the negative 360/720-degree endpoints. Quarter-turn/intermediate keys prevent an unintended shortest-path rotation. Keep the trajectory under the HUD. Test both a target hit and a water miss after editing.

The authoring menu creates missing clips but preserves existing clip assets and subsequent keyframe edits. Native clips can also be inspected directly in the Project window. Scoring still happens at impact, and another click is ignored until the bottle has returned.

Suggested accurate submission wording: “Original Unity keyframe animations and Animator playback, created with AI assistance; gameplay code adapts each throw to the selected landing point.” Update that disclosure to match any further work you perform yourself.

This revision is for Editor review. No new player build has been created.

# Implementation review

## Scope

Only the two screens required by the supplied Flip Strike assignment are implemented. Levels 2–5 are represented only by the required progress path and Level 2 preview. There is no menu, separate game-over screen, bottle simulation, combo system, audio system, save system or online service.

## Checks completed in Unity

- Compiled successfully with Unity 6000.7.0f1.
- Confirmed actual frame progression with a Pipeline wait on `Time.frameCount` (`met: true`, two frames observed).
- Verified Space starts Level 1 and restarts from the result using simulated Input System key-down/key-up events.
- Verified mouse input hits the drifting target using camera-projected screen coordinates.
- Asserted a miss awards no score and consumes no progress.
- Asserted two hits complete the round and subsequent landings cannot add points.
- Asserted a completion with 24.8 seconds left gives 200 flip points + 240 time bonus = 440 total.
- Asserted one-hit timeout gives 100 points and zero bonus.
- Asserted zero-hit timeout gives zero points and zero bonus.
- Asserted replay resets hits, bonus, score and duration.
- Reviewed the timer warning state with fewer than ten seconds remaining.
- Verified exactly one Canvas and one EventSystem, and positive dimensions for all active text elements.
- Reviewed 1920×1080 gameplay, hit feedback, successful completion and timeout completion captures.

The rules were asserted through temporary Editor C# evaluations. No validation hooks or logging were added to the runtime scripts, and no testing packages were installed.

## Visual review

Pass 1 identified insufficient separation between animated water and the edge HUD, small bottle silhouettes, and the previous HUD showing through the result screen. Pass 2 added dark HUD bands, enlarged the bottle symbols, reduced water highlight intensity and hid the gameplay group when the result appeared. Fresh captures confirmed the changes.

This is a top-down graphic game without a 3D character. The craft scorecard's lighting and silhouette axes are interpreted as outline consistency and target/icon recognition.

Palette discipline: 4/5 — named aquatic, lime, ivory and coral palette throughout.

Style uniformity: 4/5 — vector court, target, icons and broadcast typography share one treatment.

Outline discipline: 4/5 — dark target rim and interior bottle surround remain legible over the water.

Silhouette: 4/5 — one circular landing target, bottle progress symbols and distinct check/lock states.

UI intentionality: 4/5 — large aligned values, two visual progress slots, edge HUD and consistent result hierarchy.

Feedback visibility: 4/5 — captured impact rings, droplets, rising +100 and filled progress slot.

These are internal craft assessments, not user-testing results. The brief's first-time-player, three-second comprehension test still benefits from a human observer.

## References used

Unity skill guides: `using-unity`, `craft-game-floors`, `unity-cli`, `unity-package-management`, `create-ui`, uGUI guide, UI visual design, art direction, playable loop, play-mode verification and visual scorecard. Installed uGUI documentation: Canvas, Canvas Scaler, Basic Layout and Designing UI for Multiple Resolutions. Official online references: [Canvas Scaler](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-CanvasScaler.html), [Mouse input](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/Mouse.html), and [Emscripten's documented binding-library link option](https://emscripten.org/docs/porting/connecting_cpp_and_javascript/embind.html). Unity CLI 1.3.0 was installed for live Editor control; TMP Essentials were imported.

The initial Web build reached native linking and failed on missing `_embind_register_class` symbols. The unused starter `com.unity.ai.inference` package was removed, and the documented `-lembind` option was added to Web Player Settings. No runtime packages were added. A minimal original Web template was also added so the required 1920×1080 buffer scales into desktop browser viewports without cropping.

## Submission work

Public hosting, recording upload, applicant details and the filled submission PDF are not completed by the local implementation. The original task PDF remains unchanged. The root README includes the design notes, font credit and AI disclosure for the applicant to incorporate in their submission.

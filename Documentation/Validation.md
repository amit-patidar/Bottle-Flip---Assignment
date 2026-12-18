# Implementation review

## Bounds-based target movement — 2026-12-17

Replaced the fixed sine/cosine XZ route with random destinations inside the water mesh bounds and Vector2.MoveTowards at moveSpeed × deltaTime. The movement area excludes the outer rim's transformed bounds plus edgeMargin. Bounds are evaluated in water space so target scaling, water scaling and table rotation are accounted for. The existing visual tilt, hit bounce and water effects remain. Inspector settings: Move Speed (0.85 water-local units/second), Edge Margin (0.35), Surface Height (0.17), Bob Height (0.035) and Bob Speed (1.8 radians/second). Distances scale with the water transform. Reset starts at the water bounds centre and selects a fresh destination. Click rejection uses the same water bounds rather than fixed width/depth constants.

A temporary Play Mode check simulated 12,000 steps across the original layout, resized water, rotated table and enlarged target. All rim corners remained within the requested edge clearance, speed stayed within the configured step, and 49 destination changes occurred. Zero speed stayed still; an oversized margin collapsed the available movement axes to the centre without invalid ranges. A target physically larger than the water cannot fit; the code centres it on that axis rather than producing inverted limits. No test code is included under Assets.

The advancing-frame gameplay regression also passed mouse miss, delayed impact scoring, both flip presets, retrieval, two-hit completion, replay and timeout. Current Console reports zero errors/warnings. Native animation assets were not edited. API references consulted: Unity 6000.7 Vector2.MoveTowards and Renderer bounds. No new package or player build.

## Reference cleanup — 2026-12-17

Audited all six gameplay scripts, saved gameplay scenes, serialized fields, native animation bindings and asset dependencies. Removed four one-time scene/animation setup scripts; three prefabs with no remaining asset references; the unused flat CourtWater material/shader; 21 disabled 2D splash objects and their fields/methods; unused target/total-score accessors and palette helpers. Internal throw stage and clip selection are private, and ThrowAt no longer returns an unused result. Removed the obsolete Edit Mode reset branch after deleting its only authoring callers. Active travel, target alignment, retrieval and arm posing remain required.

All six animation clips and the Animator controller are byte-for-byte unchanged from the pre-cleanup restore copy. Both gameplay scenes have zero missing scripts, unassigned gameplay object fields or unresolved animation paths. Play Mode verification passed actual advancing frames, mouse miss, scoring only at animated impact, retrieval, both clip presets, two-hit completion, replay and timeout with zero bonus. No new Console errors or warnings. No player build was created. Temporary checks remain outside Assets; the Editor is stopped on the saved scene. Restore copies are in Temp/restore/CodeCleanup (temporary, removed by Unity on restart).

CLI references consulted: common-workflows.md, playmode-verification-loop.md and the installed Pipeline commands/scripts.md.

## Runtime variable and helper cleanup

Audited the former animation code and all production references. Procedural spin axis/angle, duration, arc fields and trigonometric bottle rotation were already removed. Removed the remaining unused court-local click adapter, target projection accessor, bottle/progress accessors, cached landing coordinates/flag, old round landing event and instant-scoring fallback. Impact now directly updates scoring and feedback. Active parent rotation interpolation is retained for surface alignment and re-gripping, along with camera-relative arm alignment. Native clip keys were not changed. No build was created.

Unity's assembly reload was locked, so the Editor was saved and restarted before final verification. Reflection confirmed the removed APIs were absent from the loaded assembly. The updated code then passed actual Play Mode checks for direct animation, delayed impact, repeated clicks, upright landing, completion, miss, timeout and replay, with zero console errors or warnings. Native animation assets have no diff from the user's saved revision.

## Direct flip cleanup — current Editor review

Removed the scoop field, windup state, pre-flip delay and unused grip-swing runtime reference. Clicking captures the held bottle's release position and immediately plays the selected saved flip clip. Removed the old editor keyframe factories; the setup now only binds six existing assets. The deleted scoop asset is not recreated, and its Animator state was removed.

SHA-256 checks before and after configuration confirmed that all six remaining `.anim` files were unchanged, including the user's reduced `ReverseFlipTwo` keys and simplified idle/retrieval keys. A live first throw entered `Flying` immediately, selected that edited clip, accumulated approximately −347° between sampled frames and produced one scoring impact. No additional procedural spin was applied. Repeat-click lock, upright contact, two-hit completion, water miss, timeout and replay passed. Actual frames advanced in the Editor. No build was created.

## Previous cap grip and native animation revision (historical)

The hand now holds the cap while the body hangs below it. `CapScoop` keys a downward dip followed by an upward swing. The flight clips key reverse Euler X rotations of −360° and −720°. Seven `.anim` assets and `CapGripAnimator.controller` drive the motion; runtime code fits their travel curve to the target. No DOTween or other package was installed. Existing user camera, player-root, bottle-material and alternate-scene edits were preserved.

Editor checks passed for cap-to-hand attachment (error below 0.000001 metres), body below hand, downward/upward scoop, negative reverse rotation, upright impact, delayed scoring, duplicate clicks, two-hit completion, water miss, timeout and replay. The sampled two-flip flight accumulated approximately −681° after the scoop; sampling and the return from the release tilt account for the difference from the authored −720° curve. The native asset curves remain editable. See `AnimationGuide.md` for the clip tracks and truthful assistance disclosure.

The hand fill was reduced after the closer camera position made the left hand overexposed. The grip is fitted to the user's current camera rather than reverting the camera to its earlier framing. No build was created; Editor review remains required.

## First-person bottle revision — Editor review

The user's latest instructions supersede the earlier physical-bottle interpretation: a first-person player visibly holds and throws a virtual bottle. The existing Level 1 and shared result rules remain. The table is about 3.53 × 1.85 metres, with a 3.36 × 1.68 metre water surface; the camera is one metre above the water, facing the long side.

The hands breathe while idle, wind up and release the modelled bottle. A target click starts a one- or two-turn arc, tracks the clicked point on the moving target and settles the bottle upright. Water clicks animate misses. Points are awarded at impact; repeated clicks during a throw are ignored. Retrieval restores the held bottle. No movement controls, extra levels or new screens were added.

Editor assertions verified idle motion, delayed scoring, one/two flips, repeat-click locking, upright target contact, two-hit completion and bonus, water misses, timeout during flight and replay. Sampled rotation during the two-flip flight was approximately 712 degrees (sampling omits part of the first/last frame). Bottle base height at contact was 0.191 metres above the target surface, within settling tolerance of the 0.185 metre pivot-to-base distance. Actual frames advanced in the Editor.

Visual fixes moved the held bottle away from the target, softened hand lighting, darkened the floor and lowered the arc to keep the rotation below the HUD. Original bottle geometry includes a transparent shell, water fill, label, ribs and cap. Skill references: `character-motion.md`, `camera-rigs.md`, `art-direction.md`, `visual-scorecard.md` and `playmode-verification-loop.md`. The existing static camera was reframed; no camera package was added. Perspective picking follows [Unity's ScreenPointToRay API](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/camera/screenpointtoray).

**No build was created for this revision. Editor review and explicit user authorization must precede a new build.** Earlier build files are not previews of these changes.

Final Editor console: zero errors and zero warnings. Final two-turn sample: 712.6 degrees rotation; conservative projected bottle bounds remained between viewport y=0.522 and y=0.816 during flight. The two-turn arc was lowered from the first review, where the bottle disappeared behind the HUD.

Palette discipline: 4/5 — aquatic materials, ivory label, lime target and deliberate skin tone.

Style uniformity: 3/5 — original stylized hands, bottle and table geometry share the existing UI palette.

Lighting depth: 3/5 — directional shadows plus soft fill keep the hands and clear bottle readable.

Silhouette: 3/5 — fingers, cap, neck and bottle body are visible from the gameplay camera.

UI intentionality: 4/5 — existing aligned HUD remains clear of the throw arc.

Feedback visibility: 4/5 — rotating bottle, upright contact, splash, +100 and progress fill were captured.

## Previous 3D tabletop revision (historical)

The user clarified that this is a physical bottle flipped onto a table screen, with mouse clicks simulating landings. The presentation was rebuilt as a genuine 3D tabletop: a perspective camera, raised frame, thick floating target, animated mesh water, realtime studio lighting, specular reflections, target shadows and world-space splash particles. The bottle remains physical, outside the application. No virtual throwing mechanic or additional playable levels were added.

`TabletopCourt` maps mouse rays onto the water and the raised, tilting target disc. A landing on the disc scores; another water landing misses; clicks outside the water are ignored. The former flat target and water graphics were removed from the saved scene. The existing Level 1 rules, HUD and shared result flow were retained.

The first 3D review found the lowest wave troughs intersecting the table base. The base was lowered to leave clearance below the water. A second review calibrated the key light to reveal moving water highlights, and retained camera-space HUD rendering for sharp text. Original mesh geometry and Unity particle systems provide the visual depth and feedback.

Current craft assessment: palette 4/5, style 4/5, lighting depth 4/5, target silhouette 4/5, UI 4/5 and feedback 4/5. These are internal assessments, not the brief's human comprehension test.

The revised interaction passed Editor assertions for a water miss, a target hit projected through the perspective camera and HUD coordinate conversion, two-hit completion, one-hit timeout with zero bonus, and replay resetting to zero hits and 30 seconds. Actual frame advancement was confirmed, and fresh 1920×1080 gameplay, impact and result captures were reviewed. The README images show the 3D revision.

The 3D WebGL build succeeded in 364.7 seconds with zero errors, three TMP native compilation advisory warnings, and 50,345,086 output bytes. The refreshed local build is in `Builds/WebGL`; `Builds/FlipStrike-WebGL.zip` contains the same files for hosting.

The built player was opened over local HTTP in the in-app browser. Space started the round, water clicks produced miss feedback without points, and two target clicks reached the shared result with 200 flip points, 290 time bonus and 490 total. This is a local browser check; desktop Chrome and public hosting remain submission checks.

The sections below record the initial rules and UI verification; their scoring, replay and timer requirements remain applicable to the 3D revision.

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

## Initial flat prototype visual review (historical)

Pass 1 identified insufficient separation between animated water and the edge HUD, small bottle silhouettes, and the previous HUD showing through the result screen. Pass 2 added dark HUD bands, enlarged the bottle symbols, reduced water highlight intensity and hid the gameplay group when the result appeared. Fresh captures confirmed the changes.

That prototype used top-down graphics. Its assessment below predates the 3D tabletop revision described above.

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

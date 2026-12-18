# Flip Strike

A Unity 6 assignment implementation with a **first-person bottle throw across a rectangular water table**, Level 1 gameplay and one shared Level Complete screen. At the user's request, visible hands hold a virtual bottle. Clicking the target releases it through one or two flips and lands it upright on the moving target. This interaction supersedes the PDF's physical-bottle/click-simulation setup.

**Editor review pending:** this revision has not been built. Existing files in `Builds` belong to the earlier tabletop-only version. A new build must wait for the user's explicit request after Editor approval.

The current grip holds the cap with the bottle hanging below the hand. A click starts the edited reverse flip immediately, with no scoop stage. Six native Unity `.anim` clips and an Animator control the motion; see [animation editing instructions](Documentation/AnimationGuide.md). Code adapts the animated path to the clicked landing point and awards points at impact. The user's reduced keys are preserved; no procedural spin is added.

![Level 1 hit feedback](Documentation/gameplay.png)

## Run

Open with **Unity 6000.7.0f1**, open `Assets/FlipStrike/Scenes/FlipStrike.unity`, and enter Play mode. Press **Space** to start. Left-click the target to throw the bottle onto it; left-click other water to throw a miss. Scoring happens at impact. Wait for the bottle to return to the hand before throwing again. Press Space on the result screen to replay Level 1.

The Web build profile is `Assets/Settings/Build Profiles/WebGL.asset`. Build output belongs in `Builds/WebGL` (ignored by Git). Serve the build over HTTP; opening `index.html` directly from disk does not load WebAssembly correctly. Compression is disabled for simple static hosting.

The original `FlipStrike` Web template fits the desktop browser viewport at 16:9 while preserving a 1920×1080 render buffer. Click the game to restore keyboard focus when needed.

## Rules

- Level 1: two hits, 30 seconds, one large slowly drifting target.
- Each correct flip earns 100 points. A miss costs nothing.
- Two hits or an expired timer ends the round. Both use `LEVEL COMPLETE`.
- Completion earns 10 points for each whole second remaining (rounded down). Timeout earns no time bonus.
- The final ten seconds use a coral timer pulse. Both progress slots and the score react to hits.
- The result previews Level 2 and shows a short ready countdown. Only Level 1 is playable.

## Implementation

- `RoundState`: input-independent state, timer and scoring rules.
- `BottleThrowPlayer`: Animator playback, cap attachment, camera-relative arm posing, dynamic landing position and throw state. Native clips own reverse rotation, flight curves, finger poses, contact and retrieval. Near and longer throws select their respective saved presets. Input is locked during the sequence.
- `TabletopCourt`: animated 3D water mesh, bounds-based buoy movement, perspective ray-to-surface click mapping and world-space splash feedback. The buoy picks random destinations inside the water mesh, with its outer rim size and an edge margin excluded. Speed, margin, resting height and bobbing are Inspector settings in water-local units.
- `FlipStrikeController`: Input System polling, landing events, HUD presentation and result choreography.
- Standard uGUI `Image` components with imported Tabler sprites for the target pictogram, timer, progress slots, effects and completion icons.
- `StrikeEffects`: pooled score/miss popups; the 3D court supplies splash particles and impact rings.
- `TableWater`: procedural 3D water shading with animated highlights and target shadows; no video, GIF or pre-animated imports.

The HUD Canvas scales from 1920×1080 in screen space; the court is genuine world-space mesh geometry under a perspective camera. A raised table frame, a thick buoy, small wave displacement, specular highlights, realtime lighting and shadows establish depth. The HUD stays outside the landing region. The saved scene contains the complete rig and target. Obsolete scene-generation scripts, unreferenced prefabs, flat-court assets and disabled 2D splash objects have been removed. No external runtime packages were added. The unused starter AI inference package was removed while resolving WebGL build compatibility. The Web settings explicitly link Emscripten's binding library (`-lembind`) for Unity 6.7's generated native bindings.

## Design notes and disclosure

Flip Strike uses the visual language of a televised water sport: deep aquatic blues, crisp white typography, fluorescent lime scoring accents and coral urgency. The bullseye combines a dark rim, bright landing surface and bottle silhouette so the landing point reads immediately. Two oversized bottle slots show the goal with shape and colour. Dark edging and quiet court markings keep attention on the target. Slow layered drift, soft water highlights, expanding impact rings, an elastic target response and rising score feedback provide motion without covering the play area. The same result layout celebrates either ending while accurately reporting achieved flips and bonus.

3D geometry and shader work are authored in the project. UI sprites are MIT-licensed Tabler icons; see [credits and license](Documentation/ThirdParty/Tabler/README.md). Bottle motion uses native Unity animation clips, including the user's edited keys. Environment and feedback motion also use C# and shader time. Font: **Liberation Sans**, distributed with TextMesh Pro, SIL Open Font License (license included in TMP resources). AI assistance: OpenAI Codex was used to interpret the brief and assist with C#, shader, scene construction, documentation and validation. This assistance should be disclosed in the submitted notes.

## Submission checklist

- Public GitHub project with normal commit history, excluding `Library`, `Temp`, logs and builds.
- WebGL build at 1920×1080, hosted publicly and playable in desktop Chrome without login.
- 1080p recording lasting 1–2 minutes: moving target, miss, correct flips, completion by two hits, replay and completion by timeout.
- Copy of the supplied assignment PDF with name/contact, Unity version, repository, hosted game and recording links; append the design notes and AI/font disclosure. Export as `FlipStrike_YourName.pdf`.
- Check every submitted link in an incognito window.

Publishing, recording and submission require final links and the applicant's details; they are separate from the local implementation.

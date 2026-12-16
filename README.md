# Flip Strike

A Unity 6 assignment implementation: Level 1 gameplay and one shared Level Complete screen.

![Level 1 hit feedback](Documentation/gameplay.png)

## Run

Open with **Unity 6000.7.0f1**, open `Assets/FlipStrike/Scenes/FlipStrike.unity`, and enter Play mode. Press **Space** to start. Left-click the target for a correct flip; left-click other water for a miss. Press Space on the result screen to replay Level 1. The same inputs work in WebGL; click the embedded player first if the browser has not given it keyboard focus.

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
- `FlipStrikeController`: Input System polling, circle hit testing, HUD presentation, target motion and result choreography.
- `CourtGraphic`: original vector meshes for target, bottle, check and lock icons.
- `StrikeEffects`: pooled Unity UI splash geometry, droplets and score/miss popups.
- `CourtWater`: procedural animated water shader; no video, GIF or pre-animated imports.
- `FlipStrikeBuilder`: editor-only scene authoring utility. It refuses to replace an existing authored scene. The saved scene and prefabs are the runtime deliverables; the builder is not needed by the player.

The Canvas scales from 1920×1080 with camera-space rendering. The HUD sits outside the landing region. Target and landing effects have reusable prefab assets. No external runtime packages were added. The unused starter AI inference package was removed while resolving WebGL build compatibility. The Web settings explicitly link Emscripten's binding library (`-lembind`) for Unity 6.7's generated native bindings.

## Design notes and disclosure

Flip Strike uses the visual language of a televised water sport: deep aquatic blues, crisp white typography, fluorescent lime scoring accents and coral urgency. The bullseye combines a dark rim, bright landing surface and bottle silhouette so the landing point reads immediately. Two oversized bottle slots show the goal with shape and colour. Dark edging and quiet court markings keep attention on the target. Slow layered drift, soft water highlights, expanding impact rings, an elastic target response and rising score feedback provide motion without covering the play area. The same result layout celebrates either ending while accurately reporting achieved flips and bonus.

All art is original procedural/vector geometry and shader work. All animation is generated inside Unity using C# and shader time. Font: **Liberation Sans**, distributed with TextMesh Pro, SIL Open Font License (license included in TMP resources). AI assistance: OpenAI Codex was used to interpret the brief and assist with C#, shader, scene construction, documentation and validation. This assistance should be disclosed in the submitted notes.

## Submission checklist

- Public GitHub project with normal commit history, excluding `Library`, `Temp`, logs and builds.
- WebGL build at 1920×1080, hosted publicly and playable in desktop Chrome without login.
- 1080p recording lasting 1–2 minutes: moving target, miss, correct flips, completion by two hits, replay and completion by timeout.
- Copy of the supplied assignment PDF with name/contact, Unity version, repository, hosted game and recording links; append the design notes and AI/font disclosure. Export as `FlipStrike_YourName.pdf`.
- Check every submitted link in an incognito window.

Publishing, recording and submission require final links and the applicant's details; they are separate from the local implementation.

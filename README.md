# Spatial Toolkit

## Overview

Spatial Toolkit is a mixed reality workbench for measuring and planning changes to a physical room. It overlays measurement paths, furniture-sized boxes, picture layouts, and level guides on PICO video passthrough, using the scanned room mesh for surface placement and collision checks.

The app targets **PICO OS 6 / Project Swan** through Unity's native PICO XR runtime on Android. The current build is **1.1.6 (Android version code 23)**, built with **PICO Unity XR SDK 6.2.0**. It is developed with **Unity 6000.3.11f1**. The project uses `picoxr` mode; Spatial Adapter is also installed, but this app runs in PICO XR mode.

Created by **Diego Medina Molina and the PICO Vibe Lab**.

## Features

- **Guided tutorial:** Follow 23 illustrated and text-based steps through controls, measurement tools, room storage, and settings. The tutorial opens on first use and can be replayed from Controls.
- **Smart Measure:** Place connected measurement nodes on scanned surfaces, read segment lengths, and close planar outlines to calculate area. Supports concave outlines, node editing, and metric or imperial units. Invalid or nonplanar areas are rejected.
- **Fit Check:** Enter exact furniture width, height, and depth, then place, rotate, drag, or resize a translucent box in the room. The selected main hand owns the placement preview, even while the off-hand holds and drags a dimension beyond the menu. Its thumbstick rotates the preview smoothly before placement; the placed box keeps that exact orientation. Collision checks reject overlapping placements and resizes; blocked drag previews turn red.
- **Picture Hanging:** Preview and place groups of one to eight equal-sized frames with exact dimensions, spacing, and hanger inset. Frame outlines and individual nail crosshairs update as values change.
- **Level & Plumb:** Automatically preview and place a wall grid or horizontal grid according to the pointed surface, with connected paths and angle readouts. Horizontal grids start aligned to a nearby scanned vertical face when available, support stepped wrist rotation and continuous two-hand rotation, and include a 1.2 m center plumb line plus two vertical half-grids. The half-grids fade smoothly when viewed edge-on and remain more transparent than the floor grid. Wall grids retain their gravity alignment. Controller orientation or approximate finger alignment supplies the live level reference; the app does not automatically recognize physical object edges.
- **Flexible input:** Use controllers, native hand rays, eye gaze with pinch, head aim with pinch, or hands-free dwell. The selected hand places new measurements; both hands can operate menus and select or drag placed items. The off-hand pointer appears over interactable targets, including in wrist mode. Two hands rotate a Fit box smoothly without scaling it; single-hand wrist twists rotate in 15-degree steps. Eye input depends on supported hardware, calibration, and permission. Gaze dots use 0.6 alpha to keep covered text readable.
- **Wrist and floating menus:** Reveal the wrist palette with a wristwatch gesture, pin it in space, or minimize it to a compact bar. Floating panels can be dragged from their header or compact background and stay upright facing the user.
- **Selection and editing:** Select placed items to edit their values, drag nodes and objects, delete individual items, or start new paths from existing nodes. Tap and release a dimension row for the keypad, or hold for 0.25 seconds and drag horizontally for millimeter adjustments with live previews. One complete drag is one undo step. Select a Fit Check box or Hang layout and choose **Edit** to change its readout name or color. Choose a furniture preset for Fit Check, a wall-object preset for Hang, or enter a custom name. Drag the hue–saturation square or brightness slider, or tap RGB to enter six hexadecimal digits. Moving outside a held control freezes the value. Re-entering that control resumes adjustment until release. While holding the color circle, the active pointer dot and its visible ray preview the selected color. Back returns to the tool. Save room includes the edited properties.
- **Undo and workspace controls:** Undo up to 50 actions. Hold Undo to clear the live workspace, or hold Load room to delete the saved room and its anchors. Clearing the workspace is undoable and preserves the saved room.
- **Room persistence:** Save room geometry locally with a PICO spatial anchor and restore it after relocalization. Tracking loss hides anchored overlays and blocks placement; a failed load preserves the current workspace. Saved room geometry uses no cloud service or account.
- **Visual preferences:** Choose from three presets, including a high-contrast option, and retain input, handedness, units, and wrist-gesture preferences between sessions.
- **App identity:** The headset launcher displays **Spatial Toolkit**, with a minimalist ruler-and-bubble-level icon in Color 1's mint, lavender, and dark navy. The source artwork is `Assets/SpatialToolkit/Art/SpatialToolkitIcon.png`; its built-in image-generation prompt is saved alongside it in `IconGeneration.txt`.
- **Steady readouts:** Measurements, areas, Fit/Hang dimensions, Level angles, and reach always use three decimal places, equal-width digit cells, and reserved integer columns, including after release. Imperial lengths consistently use whole feet and inches rounded to three decimals. Fit dimensions use separate Width/Height/Depth lines in the world, including on the placement preview.
- **Dimension grids:** Fit and Hang menu dimensions use left-aligned labels, fixed feet and final-unit columns, and matching outside margins. The final unit column is shared by inches and meters; the inches field reserves two whole digits and three decimals. Fit box and placement-preview labels use the same grid. Hang previews and placed layouts display frame width, height, gap and hanger inset in the same grid alongside their nail labels.
- **Hide menu:** Hide the menu and pointers before using the headset's capture feature. Release and select again to restore the menu without placing an item; dwell users get automatic restoration after eight seconds. In-app snapshots were removed because this build has no PICO Platform app ID and no verified supported alternative for triggering the native passthrough capture. No snapshot timer is exposed.
- **Editor preview:** Try the tools in an explicitly simulated room in Unity Play Mode. This room is excluded from headset runtime.

Measurements depend on room scanning and tracking quality. Physical measurement accuracy, hand ergonomics, stereo presentation, and anchor relocalization require acceptance testing on the target headset. Fit Check uses constrained placement rather than a free-falling furniture simulation. Picture Hanging uses the hanger inset you provide; it does not infer wire sag or fastener suitability.

### Running and building

1. Open the repository with Unity **6000.3.11f1**, with Android Build Support installed, and wait for compilation.
2. Open `Assets/Scenes/SpatialToolkitWorkbench.unity`.
3. Press Play for the simulated desktop room, or select **PICO > Project > Build Release APK** for a release or **Build Development APK** for debugging. Keep the Android build target and configure signing credentials in Unity when required.
4. Find the APK at `Builds/Android/spatial-toolkit.apk`. The build helper records its result in `Logs/AndroidBuildResult.json`.

Tutorial controls: Each step lists the relevant actions for the active input. Circular pointers identify menu targets. Open **Controls > Tutorial** to replay the walkthrough. Use **Previous** or **Next** to move one step. Select **×** to jump to the welcome at the end, then **Finish** to return to the tools. Wristwatch Gesture starts disabled for the walkthrough. You can enable it in the Settings lesson. Entering a new tool lesson clears the live workspace, so save any measurements you want to keep before replaying.

Desktop controls: left click places or selects, right drag moves an item, **Z** undoes, **B** toggles snapping, and the mouse wheel changes pointer reach. Click and release a dimension row to enter a value, or hold and drag left/right to adjust it.

Controller controls: the selected hand's trigger places new measurements; either trigger selects UI or placed items, and grip drags. **A/X** undoes, **B/Y** toggles snapping, thumbstick up/down changes pointer reach, and left/right turns the live Fit preview or selected Fit box at a constant **30 degrees per second** without snapping. Before placement, only the selected main hand's stick rotates the preview. Pinch selects with either hand; hold a pinch on an item to drag, then release to drop. While holding a Fit box with one pinch, turn your wrist like a dial. A clockwise twist turns the box clockwise as viewed from above, in 15-degree steps. Grab the same box with both hands for continuous rotation without scaling. Releasing either hand continues the grab with the remaining hand. In Settings, use the Reach −/+ buttons for half-meter steps, select the center value to enter a distance, or hold and drag it sideways for fine adjustment. Changing handedness keeps a floating or pinned menu in place. With wrist attachment enabled, the menu follows the new off-hand.

See [SETUP.txt](SETUP.txt) for MR configuration, emulator and device installation, controller-free operation, and command-line helpers. See [APP-NOTES.txt](APP-NOTES.txt) for implementation details and historical verification records; the changelog below describes subsequent changes to earlier behavior.

When another input mode is selected, pressing a trigger, grip, face button, menu button, or thumbstick click on either controller automatically selects and saves **Auto/controllers**. The recovery press is suppressed until release to prevent an accidental placement, grab, or shortcut. Connecting a controller or moving its stick alone does not change the selected mode. System-reserved buttons are handled by the headset and may not reach the app.

## Changelog

All numbered builds recorded to date are listed newest first. Earlier changes and verification are reconstructed from the repository's implementation notes and build records. Verification counts describe checks recorded for each build.

### 1.1.6 — Tutorial fades and live pointer color

- All nine tutorial animations open on a visible first frame and begin immediately. Each holds its final pose through a half-second fade-out, resets invisibly, and fades its stationary opening pose back in over half a second before replaying.
- Holding the hue–saturation circle previews its color on the active interaction dot and any visible ray. The normal pointer color returns on release. Measure placement instructions and actions now align with their node-selection counterparts.
- Unity Play Mode checks sampled all nine animations at opening, fade-out, reset, fade-in and replay. Separate checks covered circle-only color preview state, holding outside, release, brightness exclusion and Measure row positions.
- The Android release build succeeded with existing SDK warnings. The APK and installed PICO Space Pro package reported 1.1.6 (code 23). The headset accepted an in-place update and cold-launched the app. Physical visual and interaction acceptance remains pending.

### 1.1.5 — Picker drag, Hang labels and tutorial loop

- The welcome illustration repeats every 7.55 seconds. Hang anchors the bottom of its dimension readout 5 mm above the frame tops and keeps nail labels below the top edges.
- Hang offers Picture Frame, Painting, TV, Mirror, Poster, Tapestry and Decor after HANG and Custom Name. Fit Check retains its furniture list.
- The larger color marker switches between near-white and near-black outlines. The square and brightness slider have square highlights and retain the original drag target through pointer exit and re-entry.
- Settings uses the same 39-unit edge gap between the color controls, Reach, About and Back.
- Unity Play Mode checks verified the welcome animation cycle, Hang anchor and names, marker size and contrast, square highlights, both controls’ drag exit, re-entry and release behavior, and Settings spacing.
- The Android release build succeeded with existing SDK warnings. The APK and installed package reported 1.1.5 (code 22). The connected PICO B3110 accepted an in-place installation and cold-launched the app. Physical visual and interaction acceptance remains pending.

### 1.1.4 — Tool tabs and measurement properties

- Four square illustrated tabs, more room for Hang actions, accent-colored Delete buttons, and increased spacing between About and Back.
- Fit Check and Hang support per-item names and colors. Hang adds a world-space dimension readout to both the preview and the placed layout.

- Verified Android runtime script compilation and Unity Play Mode checks for both object types, including tab dimensions, action-button spacing, preset and custom names, canceled edits, hexadecimal and picker input, world readouts, and a room JSON round trip. Unity completed the Android release build. The APK manifest and installed headset package both reported 1.1.4 (code 21). An in-place update from 1.1.3 succeeded on the connected PICO B3110, Android reported a successful cold launch, and the Unity process was running afterward. Physical acceptance of the new controls remains pending.

### 1.1.3 — Tutorial navigation and pointer reach

- Changing handedness preserves the floating or pinned menu position. In Settings, Reach supports half-meter steps, fine dragging and keypad entry.
- Previous clears the current selection so Fit Check and Hang placement lessons stay open. Measure Area runs more slowly and explains closing an area and moving a node. Quick edits points to Units, Undo and Snap in top-to-bottom order.
- Fit Check placement explains thumbstick rotation for controllers. Level explains how to place the grid origin. Settings covers the wristwatch toggle, colors and reach. The final panel clarifies how to finish.
- Unity completed the Android release build. Play Mode checks traversed all 23 pages and checked revised copy, Previous/Next navigation, Reach keypad entry, step changes and range validation. The user confirmed successful installation and startup on the Space Pro. Physical acceptance of the individual changes remains unverified.

### 1.1.2 — Tutorial controls and tracking

- Added input-specific control lists, larger illustrations, circular accent-colored pointers, and a square-unit readout when the animated area closes. Quick edits points to Units, Snap and Undo from the upper left. Fit Check explains continuous thumbstick rotation.
- Eye gaze now smooths small direction changes and responds faster to larger shifts. The menu holds its orientation until the viewing angle changes by about 30°, then smoothly turns to face the user.
- Built the Android release, verified the APK manifest, installed code 19 on the Space Pro, and confirmed the Unity activity resumed with a running process. Unity Play Mode checks passed for all 23 control lists, three Quick edits pointers and grid guidance. Physical assessment of gaze stability, menu comfort and callout legibility is pending. No emulator run was performed.

### 1.1.1 — Interrupted tutorial patch

- Android version code 18 was assigned. The computer crashed after Android player script compilation and before Unity packaged the release APK. This attempt failed.

### 1.1.0 — Guided tutorial

- Added a first-use walkthrough with 23 pages across 12 topics. Animated diagrams show placement and editing, and callouts point to live menu controls. Replay it from **Controls > Tutorial**.
- Built the Android release APK successfully. Automated Unity Play Mode checks traversed all 23 pages and verified menu shortcuts, Previous, replay, skip, and Finish.
- Installed on the connected Space Pro and verified version 1.1.0 (code 17), a running process, and the resumed Unity activity. Physical headset acceptance is pending. No emulator run was performed.

### 1.0.1 — PICO Unity XR SDK 6.2.0

- Built the signed Android release with PICO Unity XR SDK 6.2.0, upgraded from 6.1.1. The first build attempt succeeded.
- Verified version 1.0.1, Android version code 16, and the APK v2 signature. Unity reported 16 KB alignment warnings for three PICO spatial audio libraries.
- Installed 1.0.1 (code 16) on the Swan headset and verified a successful cold launch, running process, and resumed foreground activity. Physical acceptance testing is pending. No emulator run was performed.

### 1.0.0 — First release

- A clockwise one-hand wrist twist turns a held Fit Check box clockwise when viewed from above. Each step is 15 degrees.
- All 14 Unity hand and menu replay checks passed, including the signed box rotation and unchanged position during a stationary twist. Physical acceptance of the wrist gesture is pending.
- The release build menu uses the configured Android signing key and disables Unity development and script debugging options. The signed 1.0.0 release APK (Android version code 15) built successfully on its first attempt. Unity warned about the unconfigured PICO app ID and native audio library alignment, among other SDK warnings. Installed on the Swan headset and verified the installed version, successful cold launch, running process, and resumed foreground activity. No emulator run was performed.

### 0.4.8 — Fixed dimension grids

Android version code **14**.

- Fit Check's Width/Height/Depth menu labels share a fixed left edge close to the previous label positions. The outside gap after the final unit matches the label inset. Feet units, inches decimals, and inches units occupy fixed columns; meters use the same final-unit column and decimal position. Inches reserve two whole digits, including `11.999`, without pushing the feet column.
- Applied the same fixed layout to placed and preview Fit box W/H/D labels, keeping the title centered. Hang's menu rows use matching left/right margins with room for the full Hanger below top label. Hang world guides and Measure layout retain their existing presentation.
- Verification: **1,832 automated checks passed in Unity**: 799 grid mesh checks, 411 existing numeric mesh/formatting checks, 18 geometry checks, and 604 Play Mode interaction/input/regression checks. Grid checks verify actual label/unit vertices, symmetric margins, metric/inches decimal alignment, feet-unit alignment across different labels and changing values, and two-digit-inch clearance. Visually reviewed six rendered views: Fit and Hang menus and Fit world labels, each in metric and imperial (`.tools/checks/grid-*.png`). No emulator run was performed.
- Android development APK built successfully on its first numbered attempt (`Logs/AndroidBuildResult.json`, succeeded at **2026-11-18T23:54:51Z**). Existing SDK/app ID, controller-prefab, shader, native-audio alignment, unused Spatial Adapter/Pipeline, and desktop-only USD warnings remain. Verified APK version/name and retention of the explicit launcher bitmap with `aapt2`. Installed **0.4.8 / code 14** on the connected Swan headset and verified a successful cold launch. Physical headset acceptance of the new column spacing remains outstanding.
- Startup verification also confirmed a running process and foreground resumed activity. The sampled process log (`Logs/Toolkit048Startup.log`) contains no Unity/AndroidRuntime error or fatal entries; native/vendor diagnostics remain.

### 0.4.7 — Default steady numbers and explicit launcher icon

Android version code **13**.

- The steady readout layout is now permanent. Menu and world labels keep three decimal places, tabular digits, and integer padding after release. Imperial lengths use the same thousandth-inch rounding while adjusting and at rest, removing the previous nearest-eighth rounding transition.
- The user reported the Unity logo still appeared in the PICO app library/dock despite the prior APK containing the custom adaptive artwork. Added a late Android Gradle-generation hook that packages the original artwork under a distinct drawable resource and assigns it explicitly to the application, round icon, and Unity launch activity. This gives the launcher a direct bitmap resource instead of depending on inherited/adaptive icon handling. The app remains **Spatial Toolkit** with the same package identifier.
- Verification: **1,033 automated Unity checks passed**: 411 real text-mesh/formatting checks, 18 geometry checks, and 604 Play Mode interaction/input/regression checks. Added default-versus-adjusting equality checks and changed release checks to require the steady menu and world layout. No emulator run was performed.
- Android development APK built successfully on its first numbered attempt (`Logs/AndroidBuildResult.json`, succeeded at **2026-11-18T23:30:21Z**). Existing SDK/app ID, controller-prefab, shader, native-audio alignment, unused Spatial Adapter/Pipeline, and desktop-only USD warnings remain. `aapt2` confirms both the application icon and launch activity icon resolve directly to `res/drawable-nodpi-v4/spatial_toolkit_launcher.png`; extracted and visually inspected that packaged image (`.tools/checks/toolkit047-packaged-icon.png`).
- Installed **0.4.7 / code 13** on the connected Swan headset, refreshed the PICO launcher process without clearing app data, and verified a successful cold launch, running process, and foreground resumed activity. The sampled startup log (`Logs/Toolkit047Startup.log`) contains no Unity/AndroidRuntime error or fatal entries. Device screenshot capture was rejected, so visual confirmation of the PICO library/dock icon requires headset inspection. No physical readout acceptance has been claimed.

### 0.4.6 — App identity and steady live numbers

Android version code **12**.

- Replaced the Unity launcher logo with a minimalist lavender ruler and mint bubble level on dark navy, matching Color 1. Configured the default icon and every Android legacy, round, and adaptive icon slot. The launcher name is now **Spatial Toolkit**; the Android application identifier is unchanged.
- Live line lengths, dragged polygon areas, Level path angles, controller/finger alignment angles, Fit/Hang dimension controls, and continuously adjusted reach use three decimal places with equal-width numeric cells and reserved integer columns. Crossing a digit boundary or imperial inch/foot carry keeps decimal points and units in place. Released dimensions and placed measurements trim trailing zeros; settled imperial lengths retain nearest-eighth-inch rounding.
- World Fit labels show Width/Height/Depth on separate lines, and the placement preview now includes the same dimension readout. Both menu and world Fit labels return to compact formatting when a dimension drag ends. Imperial reach fits its Settings field without wrapping.
- Verification: **1,029 automated checks passed in Unity**, comprising 407 actual Legacy Text mesh/formatting checks, 18 measurement geometry checks, and 604 Play Mode input, menu, dimension-drag/release, selection, preview, and horizontal Level checks. Checks cover digit boundaries, metric/imperial formatting, inch carry, font atlas rebuilds, and immediate compact formatting after release. Reviewed the rendered compact Fit menu (`.tools/checks/numeric-fit-review.png`). No emulator run was performed.
- Android development APK built successfully on its first numbered attempt (`Logs/AndroidBuildResult.json`, succeeded at **2026-11-18T23:22:37Z**). Build warnings included SDK/app ID configuration, unused Spatial Adapter/Pipeline setup, controller-prefab scripts, shaders, native-audio alignment, legacy/round icon deprecation, and desktop-only USD support. Verified the packaged app label, version, and adaptive icon resource using `aapt2`, and inspected the generated icon foreground.
- Installed **0.4.6 / code 12** on the connected Swan headset. Verified a successful cold launch, a running process, and the foreground resumed activity. The sampled process startup log (`Logs/Toolkit046Startup.log`) contains no Unity/AndroidRuntime error or fatal entries; native/vendor diagnostics remain. Physical headset acceptance of the launcher appearance and live readout ergonomics remains outstanding.

### 0.4.5 — Horizontal Level grids

Android version code **11**.

- Level automatically switches its preview between wall and horizontal surfaces. A placed horizontal grid retains its linked angle path, floor pose, and rotation in saved-room data; older saved grids remain wall grids.
- Added a 1.2 m square floor grid with a 1.2 m center plumb line and two perpendicular vertical half-grids. Vertical grid lines use a maximum alpha of 0.12 and smoothly fade to zero as the viewing direction approaches their plane. The existing wall-grid geometry is unchanged.
- Initial horizontal heading uses the nearest vertical face found by sixteen raycasts through the same scanned-room colliders used for placement, within 8 m. App-owned geometry is ignored. Without a suitable face, the room coordinate frame supplies the heading. This is a geometric best effort and may follow furniture or another vertical scanned face instead of a structural wall.
- Horizontal grids share Fit Check's rotation controls: main-hand thumbstick before placement; thumbstick or 15-degree menu steps after selection; single-hand wrist twists while dragging; and continuous two-hand rotation. Moving the grid also moves the linked first path node. New paths started from a horizontal node retain its grid type.
- Verification before the APK build: **412 automated checks passed** in Unity Play Mode: 213 horizontal Level checks, 132 existing menu/path/selection/hand/room-feedback checks, 45 dual-hand/dimension checks, and 22 Fit preview-rotation checks. Coverage includes automatic switching, room-wall alignment, exact preview placement under a rotated anchor, both main hands, grip/pinch/two-hand rotation, save-data round-trip, older saves, wall-grid regression, and orbit-dependent fading. Unity Editor and Android C# compilation passed; the standalone Android compile retained its netstandard assembly-version assumption warning. Reviewed a rendered floor grid (`.tools/checks/horizontal-level-review.png`); the Unity Console had no errors. No emulator run was performed.
- Android development APK built successfully on its first attempt for this feature (`Logs/AndroidBuildResult.json`, succeeded at **2026-11-11T23:38:10Z**). Unity reported SDK configuration, controller-prefab, shader, native-audio alignment, and desktop-only USD warnings; the recorded build outcome is succeeded.
- Installed **0.4.5 / code 11** on the connected Swan headset. Verified the installed version, a successful cold launch, a running process, and the foreground resumed activity. The sampled startup log (`Logs/Toolkit045Startup.log`) contains no Unity/AndroidRuntime error entries; native/vendor diagnostics remain. Physical headset acceptance of horizontal placement, scanned-room alignment, rotation, and stereo fading is still outstanding.

### 0.4.4 — Additional build of controller and wrist-menu fixes

Android version code **10**.

- A delayed build request from the previous device-build task executed after the directly invoked 0.4.3 build. It completed successfully before the horizontal Level source edits, so it contains the controller recovery and wrist-menu fixes from 0.4.3, without the horizontal Level feature.
- Build record: `Logs/AndroidBuildResult.json`, succeeded at **2026-11-11T23:22:39Z**. Version record and Player Settings both report **0.4.4 / code 10**. This APK was not installed or tested on the headset; a subsequent device query still reported **0.4.3 / code 9**. No separate emulator run or physical acceptance was performed for this additional build.

### 0.4.3 — Controller recovery and wrist menu stability

Android version code **9**.

- Fixed a brief wrist-menu size jump after selecting options: rebuilding the panel now retains its current scale and visibility until the next tracking update. Previously the rebuilt panel briefly used the floating-menu scale, making the wrist panel 25% larger for a frame. Hidden wrist panels also stay hidden when rebuilt.
- Wrist-menu verification: reproduced the scale regression before the fix; all **28 palette rebuild checks passed** afterward in Unity Play Mode, covering navigation, Controls, keypad input, hidden-menu rebuilds, and floating-menu scale.

- Controller button presses are checked independently of the selected input mode and the runtime's active input source. A new press on either controller restores Auto/controllers, saves that preference, refreshes Settings, and cancels any active interaction.
- The recovery press cannot also place, grab, undo, or toggle snapping; controller actions rearm after release. Held buttons do not repeatedly override a manually selected mode.
- Input verification: all **60 input replay checks passed** in Unity, including 32 new controller recovery checks. Unity Editor and Android C# compilation passed; the standalone Android compile emitted a netstandard assembly-version assumption warning. These checks and the 28 menu checks total **88 automated checks** for this patch. No emulator run was performed.
- Android development APK built successfully on its first numbered attempt. Build warnings included PICO appID configuration, unused Spatial Adapter/Pipeline setup, a controller prefab missing script, shader diagnostics, native audio library alignment, and desktop-only USD support; the recorded build outcome is succeeded (`Logs/AndroidBuildResult.json`).
- Installed on the connected Swan headset and verified **0.4.3 / code 9**, a successful cold launch, a running process, and the foreground resumed activity. The sampled startup log (`Logs/Toolkit043Startup.log`) contains no Unity/AndroidRuntime error entries. Native unsupported-extension/scheduler diagnostics and vendor controller-resource JSON warnings remain. Physical headset acceptance of controller recovery and wrist-menu stability is still outstanding.

### 0.4.2 — Thumbstick rotation before Fit placement

Android version code **8**.

- Added constant 30-degree-per-second thumbstick rotation to the live Fit preview, without snapping. The selected main hand controls the preview angle, including while the off-hand holds a dimension drag beyond the menu. Selected-box and grabbed-box rotation remain available.
- Placement now preserves the preview's exact world orientation, including when the saved room anchor is rotated. Preview overlap warnings, blocked-placement status, and final placement checks all use that rotation instead of an axis-aligned box. Rotating a preview creates no placed-item undo record.
- Updated the documented controller controls. Verification: **359 automated checks passed**: the existing 337 checks plus 22 preview-rotation checks covering both main hands, direction and speed, snapping independence, off-hand dimension dragging, exact placement orientation, rotated wall collision, and rotated room anchors. Editor and Android C# compilation passed. No emulator run was performed for this patch.
- Android APK built successfully on its first attempt and installed on the connected Swan headset. Verified installed version **0.4.2 / code 8**, a successful cold launch, and the foreground resumed activity. The sampled startup log (`Logs/Toolkit042Startup.log`) contains no Unity/AndroidRuntime error entries; previously observed native extension/scheduler diagnostics remain. Physical controller acceptance of preview rotation still requires headset testing.

### 0.4.1 — Main-hand preview ownership fix

Android version code **7**.

- Fixed unplaced previews jumping to the off-hand's surface when a held dimension drag leaves the menu. Preview surface sampling now uses the selected main hand independently of the captured editing hand. Off-hand drags remain active beyond the entire panel until release; dimensions continue updating the preview live, and moving the main hand still moves that preview.
- Applied main-hand preview ownership across the tools and preserved the interaction ray and surface target used for editing placed items. Release returns to normal interaction without an accidental placement.
- Restricted new placement and unplaced previews to the selected main hand, including when the input reader temporarily falls back to the other tracked hand. Existing-item and menu interaction with either hand and hands-free dwell remain available.
- Verification: **337 automated checks passed**, including 100 new preview-ownership checks across left/right main hands, controller/pinch input, and unplaced Fit/Hang tools; the 237 existing geometry, input, editing, selection, room, and full placement/save/restore workflow checks also passed. Editor and Android C# compilation passed. No emulator run was performed for this patch.
- Android APK built successfully on its first attempt, then installed on the connected Swan headset. Verified installed version **0.4.1 / code 7**, a successful cold launch, and the app's foreground resumed activity. The sampled startup log (`Logs/Toolkit041Startup.log`) has no Unity/AndroidRuntime error entries; vendor controller-resource JSON warnings and native extension/scheduler diagnostics are present. Physical acceptance of off-hand dragging beyond the menu still requires headset testing.

### 0.4.0 — Two-hand interaction and precision editing

Android version code **6**.

- Added independent input sampling for both hands/controllers. Left/Right still selects the placement hand and opposite menu wrist. Either hand can select UI, nodes, and placed objects; the off-hand ray and dot appear over interactable targets, including in wrist mode. Eye/head pinch accepts either hand. One hand owns each interaction through release, and a second hand can join a Fit box grab.
- Added continuous, rigid two-hand Fit rotation without scaling. Both simultaneous pinches and later second-hand grabs work. Releasing one hand transfers the grab to the remaining hand without a position jump. Fit boxes stay upright, maintain floor contact, and retain collision checks.
- Added constant 30-degree-per-second thumbstick left/right rotation without snapping, including during controller grabs. A sustained selected-box rotation is one undo step.
- Replaced hand-forward yaw with wrist twist around the captured pinch ray, with 15-degree steps and a small hysteresis band to reduce jitter. Single-hand pinch rotation snaps regardless of placement snapping.
- Moved Fit rotation buttons above Delete in the selected box's panel. Width, Height, Depth, Rotate, and Delete use equal gaps, with a larger separation before the persistent controls. Moved Reach from Controls to Settings.
- Added tap-and-release keypad entry and hold-and-drag dimension editing. Hold 0.25 seconds, then drag horizontally for millimeter adjustments. Selected objects and placement previews update live; a whole drag is one undo step. Focus or tracking loss cancels unfinished edits, and overlap checks still reject invalid Fit sizes.
- Added a gravity-aligned wall-grid preview for Level, retaining its wall pose while the menu is targeted. Fit previews also retain their floor pose while dimensions are edited in the menu.
- Set gaze/dwell dot alpha to 0.6. Hand switching now clears floating/pinned and cached wrist state and attaches the menu to the new wrist immediately.
- Replaced the nonworking snapshot action with **Hide menu**, removing its Platform capture code and avoiding a nonfunctional Snapshot Timer. The installed Highlights API requires Platform initialization, and `Assets/Resources/PXR_PlatformSetting.asset` has no app ID. No supported equivalent of the native passthrough capture was verified for this consumer build; Enterprise capture and developer/ADB capture are not shipped as app workarounds. Use the headset capture feature while the menu is hidden. Release and select to restore without placing; dwell restores after eight seconds.
- Verification: **237 automated checks passed**: 18 geometry, 28 input replay, 33 menu/path, 42 selection/menu drag, 14 hand/menu, 43 room/selection feedback, 45 new dual-hand/dimension checks, and 14 full interactive workflow checks. Updated the legacy yaw replay to test the newly requested wrist twist. Editor and Android C# compilation passed. Rendered and inspected the selected Fit menu's control layout.
- Android APK built successfully on its first attempt. Installed on the connected Swan headset and verified installed version **0.4.0 / code 6**. Cold launch returned `Status: ok`, and the app was the foreground resumed activity. No Unity/AndroidRuntime errors or exceptions were found in the sampled process startup log (`Logs/Toolkit040Startup.log`). Native runtime also emitted unsupported FB triangle-mesh entry-point probes and scheduler diagnostics, which are present in the earlier `Logs/PicoDeviceRuntime.log` too. Physical headset acceptance of gesture feel, two-hand ergonomics, placement accuracy, and native screenshots with the menu hidden remains outstanding. No emulator run was performed for this update.

### 0.3.2 — Room controls and selection feedback

Android version code **5**.

- Kept wrist, pinned, fallback, and dragged menus upright with world-up orientation while facing the player. Dragging preserves the exact cursor anchor as the panel turns.
- Changed eye/head aiming and dwell to show a dot only; hands and controllers retain both the ray and dot.
- Unified selection accents across Measure and Level nodes, Fit boxes, and Hang layouts. Added hover outlines and node halos across visual presets.
- Enlarged node hit targets to 1.5 times their visible radius without changing visible size or snapping. Nearby nodes take priority over a level grid's background collider.
- Restored the preferred menu hand immediately when tracking returns, with release required before held input can activate again after a source change.
- Changed a physical Load room press to load on release. Holding now offers **Delete Room (Hold)** with progress and cancellation on aim, focus, or tracking loss.
- Added saved-room deletion, including its backup and temporary files and persisted PICO anchors, while retaining current live measurements.
- Fixed workspace coordinates so empty geometry does not rebase the room. Saving an active path now rebuilds its visuals.
- Fixed Clear All to detach the live anchor, restore visibility, clear transient path/selection state, and remove orphaned visuals even in an already-empty workspace. The saved room remains available.
- Added the Room and Selection Feedback regression suite. Recorded verification: **192 automated checks passed**, Editor and Android C# compilation passed, and camera inspection confirmed upright menus, pointer visibility, and selection feedback.
- Built, installed, and cold-launched on a Swan headset; verified the installed version and foreground activity with no Unity or AndroidRuntime errors in the sampled startup logs. Gesture acceptance remains a physical headset check.

### 0.3.1 — Hand and menu hotfix

Android version code **4**.

- Restored the pre-0.3 native PICO hand aim poses, Auto mode's optional eye/head fallback policy, and captured ray direction during pinched dragging, replacing the wrist-to-knuckle aiming introduced in 0.3.0.
- Retained hand rotation for Fit box yaw and hand translation for moving the captured ray.
- Started the visible hand ray between the thumb and index fingertips when valid poses are available, ending at the actual system-pointer hit dot without changing hit testing or snapping to button centers.
- Fixed full and minimized menu dragging to preserve the exact local grab point as the panel moves and turns toward the user. The pointer dot remains at that point.
- Narrowed the header drag handle from 490 to 360 UI units to leave more clearance at the corners.
- Added the Hand and Menu Hotfix regression suite. Recorded verification: **149 automated checks passed**, including the complete placement, collision, dragging, keypad, and save/load workflow.
- Built, installed, and launched on a Swan headset; confirmed the version and resumed activity with no Unity or AndroidRuntime errors in the sampled startup logs. Hand-control feel remained a user acceptance check.

### 0.3.0 — Selection editing and interaction

Android version code **3**. Built on **2026-10-28**.

- Added short-pinch selection and an **Edit Selection** panel for placed items. Fit and Hang edits load the selected item's actual values and update only that item in real time.
- Added selected-node actions to finish a path, start a new path while preserving the original, and delete. Fit resizing preserves floor contact and rejects overlaps; edits and deletes remain undoable.
- Improved active measurement completion: selecting the current or previous node finishes the path; returning to an earlier node closes a valid area. Closing a suffix retains earlier segments as a separate open measurement. Invalid closures stay active with a reason.
- Allowed a node from another path to provide a closing vertex when it produces a valid area.
- Added pinch-hold dragging after 0.22 seconds with movement, or 0.4 seconds held. Controller grip continues to drag directly.
- Linked Level paths to their gravity grids, with compatibility for older saves. Deleting an intermediate node reconnects the line; deleting the gridded first node removes its path and grid; moving it also moves the grid.
- Added dragging for floating menus through the top margin and minimized background. Short pinches still expand the compact menu; wrist menus remain attached to the wrist.
- Added a 0.7-second pose hold during brief menu-wrist occlusion.
- Introduced wrist-to-middle-knuckle hand aiming with fallback poses and smoothing in Auto and Hands Only modes. **This aiming change was reverted in 0.3.1.** Hand presence became independent of SDK aim-ray validity.
- Rendered the interaction ray and dot above opaque menus while retaining ordinary depth testing for measurement geometry.
- Added the Selection and Menu Drag regression suite. Recorded verification: **135 automated checks passed**, with camera captures confirming pointer visibility over the high-contrast editing menus.
- Built, installed, and launched on a Swan headset; verified the installed version and foreground activity with no Unity or AndroidRuntime errors in the sampled startup logs.

### 0.2.0 — Menu, appearance, and path tools

Android version code **2**. Built on **2026-10-28**.

- Added Settings and About pages, creator credits, and the running application version.
- Added a persistent wristwatch-gesture toggle and three visual presets: the original palette, blue/amber/orange, and a high-contrast black/white/gray/yellow option. Presets update existing and future artifacts and retain text cues for meaningful states.
- Made the wrist panel 20% smaller and moved it 10 cm farther outward and 3 cm higher. Disabling the gesture enables the world-pinned fallback behavior even with two tracked hands.
- Added a compact menu with the current tool, Undo, units, and handedness, keeping shared actions in consistent positions between layouts.
- Made the full panel block placement rays. UI pointer endpoints now follow the actual ray intersection instead of turning toward control centers.
- Added hold-to-clear on Undo: a 0.45-second grace period followed by a 1.2-second progress fill. Release, leaving the button, tracking/focus loss, or navigation cancels it. Clearing all artifacts remains undoable.
- Added double-press completion within 0.32 seconds for Measure and Level paths, plus completion through an existing node. Close Area remains an explicit action.
- Added editable, saveable Level angle paths with horizontal and vertical angles calculated from their endpoints, alongside the gravity grid.
- Made Hang previews use the same frame and nail drawing as placed layouts, updating live with numeric edits.
- Added automatic build versioning for menu, Build Profile, and batch builds: an explicitly advanced feature version is retained once, subsequent attempts increment the patch, and every attempt increments the Android version code. Version state is stored in `ProjectSettings/ToolkitBuildVersion.json`.
- Added the Menu and Path Feature regression suite. Recorded verification: **18 geometry, 27 input replay, 33 menu/path, and 14 interactive workflow checks passed**; Editor and Android runtime compilation passed and menu layouts were reviewed through camera captures.
- Built the Android APK successfully. This build was recorded as not installed or tested on a physical headset.

### 0.1.0 — Initial mixed reality workbench

Initial numbered build; subsequent build records begin at 0.2.0 / Android code 2.

- Introduced the four core tools: chained distance and planar-area measurement, collision-aware furniture fit boxes, multi-frame picture layouts with nail guides, and a gravity-aligned level/plumb grid.
- Added exact numeric dimension entry, metric and imperial units, 1 cm or half-inch snapping, 15-degree Fit yaw snapping, and eighth-inch rounding for imperial length readouts.
- Added validation for invalid area outlines, including crossing, duplicate, collinear, and nonplanar geometry, with a 2 cm coplanarity tolerance. Placement requires a mapped surface.
- Added the wrist palette, controller placement and dragging, handedness switching, pointer reach adjustment, throw-behind deletion, and a 50-action undo history. Workspaces support up to 100 artifacts and measurement paths up to 128 nodes.
- Established passthrough rendering with one native PICO XR Origin, controller models, an invisible collidable room mesh, spatial-data permission, and spatial-anchor support. Used MultiPass stereo rendering with HDR disabled.
- Added local room save/load using persisted PICO anchors and room-local geometry, ongoing localization updates, tracking-loss handling, input validation, staged writes, and a backup save. Editor saves are marked simulated and cannot load on device.
- Added Android snapshots through the PICO Platform Highlight API and Editor screenshots, hiding the menu and pointer during capture.
- Added translucent panels, colored tool accents, readable world labels, stereo-aware overlay shaders, and an Editor-only simulated room with desktop controls.
- Added repeatable MR setup, development APK builds, emulator/device helper commands, and geometry and interactive workflow checks. Recorded baseline verification: **18 geometry checks and 14 interactive checks passed**, with Editor and Android runtime compilation passing.
- The initial development APK was recorded as built, installed, and brought to the foreground in the emulator on **2026-10-21**. Physical headset measurement, tracking, anchor, and snapshot acceptance remained outstanding.

### Keeping this README current

For every new numbered build or patch, prepend its entry immediately below the Changelog introduction. Record the exact app version and Android version code, meaningful additions/changes/fixes, build outcome, and verification actually performed. Build retries consume version numbers too; document failed attempts honestly when they produce a new numbered build. Update the current version, overview, features, controls, and setup details whenever the app changes. Preserve older entries and newest-first ordering.

using UnityEngine;
using UnityEngine.UI;

namespace SpatialToolkit
{
    public sealed partial class ToolkitPalette : MonoBehaviour
    {
        SpatialToolkitApp app;
        Canvas canvas;
        Text status, reachReadout;
        bool pinned;
        Sprite rounded;
        string editing, number;
        bool replaceNumber;
        bool controls, fallbackPlaced, settings, about, minimized;
        Text undoLabel, loadLabel;
        Image undoProgress, loadProgress;
        Sprite pill;
        string inputSource;
        ToolkitPaletteAction highlighted;
        Color highlightColor;
        Color highlightTextColor;
        public bool Visible => canvas && canvas.gameObject.activeSelf;
        public void Initialize(SpatialToolkitApp owner) { app = owner; Build(); }
        public void Rebuild()
        {
            // Selections rebuild after UpdatePose. Keep the current presentation until
            // the next pose sample instead of flashing the default floating-menu size.
            Vector3 scale = canvas ? canvas.transform.localScale : Vector3.one * 0.0006f;
            bool visible = !canvas || canvas.gameObject.activeSelf;
            Highlight(null, 0);
            undoLabel = loadLabel = reachReadout = null; undoProgress = loadProgress = null;
            if (canvas) { canvas.gameObject.SetActive(false); Destroy(canvas.gameObject); }
            Build();
            canvas.transform.localScale = scale;
            canvas.gameObject.SetActive(visible);
        }
        public void Navigate(string page)
        {
            CloseProperties();
            settings = page == "settings"; about = page == "about";
            controls = false; editing = null; minimized = page == "minimize";
            Rebuild();
        }
        public void ResetWristPose()
        {
            CancelMenuDrag(); pinned = false; fallbackPlaced = false; AttachedToWrist = false;
            wristLastSeen = -10; lastWristUp = Vector3.zero; inputSource = null;
        }
        public void UndoHold(float progress, bool loading)
        {
            if (undoLabel) { undoLabel.text = loading ? "Clear All (Hold)" : "Undo"; undoLabel.fontSize = loading ? 17 : 23; }
            if (undoProgress) { undoProgress.gameObject.SetActive(loading); undoProgress.fillAmount = progress; }
        }
        public void LoadHold(float progress, bool loading)
        {
            if (loadLabel) { loadLabel.text = loading ? "Delete Room (Hold)" : "Load room"; loadLabel.fontSize = loading ? 17 : 23; }
            if (loadProgress) { loadProgress.gameObject.SetActive(loading); loadProgress.fillAmount = progress; }
        }
        public void ToggleControls() { controls = !controls; Rebuild(); }
        public void TogglePin() { pinned = !pinned; Rebuild(); }
        public void Highlight(ToolkitPaletteAction action, float progress)
        {
            if (capturedPicker != null && (!action || action.Action != capturedPicker)) action = null;
            if (action != highlighted)
            {
                if (highlighted)
                {
                    highlighted.GetComponent<Image>().color = highlightColor;
                    var oldOutline = highlighted.GetComponent<Outline>();
                    if (oldOutline) oldOutline.enabled = false;
                    var oldText = highlighted.GetComponentInChildren<Text>();
                    if (oldText) oldText.color = highlightTextColor;
                }
                highlighted = action;
                if (highlighted)
                {
                    highlightColor = highlighted.GetComponent<Image>().color;
                    var text = highlighted.GetComponentInChildren<Text>();
                    if (text) highlightTextColor = text.color;
                }
            }
            if (highlighted)
            {
                var text = highlighted.GetComponentInChildren<Text>();
                highlighted.GetComponent<Image>().color = text ? Color.Lerp(highlightColor, ToolkitVisuals.Mint, 0.55f + 0.45f * progress) : highlightColor;
                if (text) text.color = Color.black;
                var outline = highlighted.GetComponent<Outline>();
                if (!outline) outline = highlighted.gameObject.AddComponent<Outline>();
                outline.enabled = true; outline.effectColor = ToolkitVisuals.Mint; outline.effectDistance = new Vector2(2, -2);
            }
        }
        void Build() { BuildMenu(); BuildTutorial(); }
        void BuildMenu()
        {
            if (!rounded) rounded = RoundedSprite();
            var panel = new GameObject("Wrist palette", typeof(RectTransform), typeof(Canvas), typeof(ToolkitOwned));
            panel.transform.SetParent(transform, false);
            panel.transform.localScale = Vector3.one * 0.0006f;
            canvas = panel.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;
            var rect = panel.GetComponent<RectTransform>(); rect.sizeDelta = new Vector2(620, 942);
            if (minimized) { BuildPill(panel.transform, rect); return; }
            var background = Image(panel.transform, rect.sizeDelta, Vector2.zero, ToolkitVisuals.Panel);
            AddHitTarget(background, "block", rect.sizeDelta, 14);
            if (!controls && editing == null && !settings && !about)
            {
                IconButton(panel.transform, new Vector2(-265, 426), "settings", true);
                IconButton(panel.transform, new Vector2(265, 426), "minimize", false);
            }
            if (!about)
            {
                var dragMargin = Image(panel.transform, new Vector2(360, 14), new Vector2(0, 460), ToolkitVisuals.WithAlpha(ToolkitVisuals.Mint, 0.16f));
                AddHitTarget(dragMargin, "dragmenu", new Vector2(360, 14));
            }
            ToolkitVisuals.Text(panel.transform, new Vector2(450, 35), new Vector2(0, 426), "S P A T I A L   T O O L K I T", 22, ToolkitVisuals.Mint);
            ToolkitVisuals.Text(panel.transform, new Vector2(560, 50), new Vector2(0, 381), app.Selection != null ? "EDIT SELECTION" : app.InputSource, 24, Color.white);
            if ((settings || about) && editing == null)
            {
                BuildSettings(panel.transform);
                status = ToolkitVisuals.Text(panel.transform, new Vector2(560, 65), new Vector2(0, -426), app.Status, 21, ToolkitVisuals.Mint);
                return;
            }
            if (controls)
            {
                BuildControls(panel.transform);
                status = ToolkitVisuals.Text(panel.transform, new Vector2(560, 65), new Vector2(0, -426), app.Status, 21, ToolkitVisuals.Mint);
                return;
            }
            if (editing != null)
            {
                BuildKeypad(panel.transform);
                status = ToolkitVisuals.Text(panel.transform, new Vector2(560, 70), new Vector2(0, -426), app.Status, 21, ToolkitVisuals.Mint);
                return;
            }
            string[] titles = { "Measure", "Fit Check", "Hang", "Level" };
            for (int i = 0; i < titles.Length; i++)
                BuildTab(panel.transform, i, titles[i]);
            var selection = app.Selection;
            float y = selection != null && app.Tool == ToolkitTool.Fit ? 175 : selection != null && app.Tool == ToolkitTool.Hang ? 165 : selection != null ? 130 : 155;
            if (propertyItem != null && propertyItem != selection) CloseProperties();
            if (propertyItem != null) BuildProperties(panel.transform);
            else if (selection != null && SpatialToolkitApp.IsPath(selection))
            {
                BuildPathEdit(panel.transform);
            }
            else if (app.Tool == ToolkitTool.Measure)
            {
                ToolkitVisuals.Text(panel.transform, new Vector2(550, 85), new Vector2(0, PathTextY), (app.DwellInput ? "Dwell on a surface to add a node." : app.HandsInput ? "Aim, then pinch to add a node." : "Point at a surface. Trigger to add a node.") + "\nDouble-press or select a node to finish.", 24, Color.white);
                Button(panel.transform, new Vector2(-140, PathActionsY), new Vector2(260, 58), "Finish path", "finish");
                Button(panel.transform, new Vector2(140, PathActionsY), new Vector2(260, 58), "Close area", "close");
            }
            else if (app.Tool == ToolkitTool.Fit)
            {
                Row("Width", app.FurnitureDimensions.x, y, "width");
                Row("Height", app.FurnitureDimensions.y, y - 60, "height");
                Row("Depth", app.FurnitureDimensions.z, y - 120, "depth");
                if (selection != null)
                {
                    Button(panel.transform, new Vector2(-140, y - 180), new Vector2(265, 48), "Rotate -15°", "rotate:-1");
                    Button(panel.transform, new Vector2(140, y - 180), new Vector2(265, 48), "Rotate +15°", "rotate:1");
                }
                if (selection == null) ToolkitVisuals.Text(panel.transform, new Vector2(550, 60), new Vector2(0, y - 210), (app.DwellInput ? "Dwell to place or pick up; dwell again to drop." : app.HandsInput ? "Pinch floor to place. Pinch a box and drag." : "Trigger on floor to place. Grip to move.") + "\nBlocked placements show an overlap warning.", 21, Color.white);
            }
            else if (app.Tool == ToolkitTool.Hang)
            {
                Row("Frame width", app.FrameDimensions.x, y, "framewidth");
                Row("Frame height", app.FrameDimensions.y, y - 58, "frameheight");
                Row("Gap", app.FrameGap, y - 116, "gap");
                Row("Hanger below top", app.FrameInset, y - 174, "inset");
                Button(panel.transform, new Vector2(-240, y - 232), new Vector2(60, 48), "−", "count:-1");
                ToolkitVisuals.Text(panel.transform, new Vector2(350, 48), new Vector2(0, y - 232), app.FrameCount + " equal frames", 24, Color.white);
                Button(panel.transform, new Vector2(240, y - 232), new Vector2(60, 48), "+", "count:1");
            }
            else
            {
                ToolkitVisuals.Text(panel.transform, new Vector2(550, 120), new Vector2(0, y - 15), "Place wall or horizontal nodes for line angles.\nDouble-press or select a node to finish.\nHorizontal grids rotate like Fit check.", 24, Color.white);
                Button(panel.transform, new Vector2(0, y - 115), new Vector2(260, 48), "Finish path", "finish");
                if (app.Selection?.horizontalLevel == true) BuildLevelRotation(panel.transform, y - 185);
                else ToolkitVisuals.Text(panel.transform, new Vector2(550, 70), new Vector2(0, y - 185), "The grid follows gravity.\nThe app does not track the physical object.", 21, ToolkitVisuals.Lavender);
            }
            if (propertyItem == null && selection != null && !SpatialToolkitApp.IsPath(selection))
            {
                bool editable = selection.kind == ToolkitItemKind.Furniture || selection.kind == ToolkitItemKind.Frames;
                if (editable) Button(panel.transform, new Vector2(-72, app.Tool == ToolkitTool.Fit ? -76 : -140), new Vector2(132, 48), "Edit", "prop:open");
                Button(panel.transform, new Vector2(editable ? 72 : 0, app.Tool == ToolkitTool.Fit ? -76 : -140), new Vector2(editable ? 132 : 260, 48), "Delete", "delete");
            }
            Button(panel.transform, new Vector2(-190, -231), new Vector2(175, 50), "Undo", "undo");
            Button(panel.transform, new Vector2(0, -231), new Vector2(175, 50), app.Preferences.imperial ? "Feet / inches" : "Meters", "units");
            Button(panel.transform, new Vector2(190, -231), new Vector2(175, 50), app.Preferences.leftHanded ? "Left hand" : "Right hand", "hand");
            Button(panel.transform, new Vector2(-190, -296), new Vector2(175, 55), app.Snapping ? "Snap on" : "Snap off", "snap");
            Button(panel.transform, new Vector2(0, -296), new Vector2(175, 55), "Save room", "save");
            Button(panel.transform, new Vector2(190, -296), new Vector2(175, 55), "Load room", "load");
            Button(panel.transform, new Vector2(-140, -361), new Vector2(265, 55), "Hide menu", "hidemenu", ToolkitVisuals.Lavender);
            Button(panel.transform, new Vector2(145, -361), new Vector2(265, 55), "Controls", "controls");
            status = ToolkitVisuals.Text(panel.transform, new Vector2(560, 65), new Vector2(0, -426), app.Status, 21, ToolkitVisuals.Mint);
        }
        const float PathTextY = 120, PathActionsY = 15;
        void BuildPathEdit(Transform panel)
        {
            ToolkitVisuals.Text(panel, new Vector2(540, 65), new Vector2(0, PathTextY), "Node " + (app.SelectedNode + 1) + " selected\nHold and move to adjust its position.", 24, Color.white);
            Button(panel, new Vector2(-140, PathActionsY), new Vector2(260, 58), app.SelectedPathActive ? "Finish path" : "Start new path", app.SelectedPathActive ? "finish" : "startpath");
            Button(panel, new Vector2(140, PathActionsY), new Vector2(260, 58), "Delete", "delete");
            if (app.RotationSelection?.horizontalLevel == true) BuildLevelRotation(panel, -65);
        }
        void BuildLevelRotation(Transform panel, float y)
        {
            Button(panel, new Vector2(-140, y), new Vector2(265, 48), "Rotate -15°", "rotate:-1");
            Button(panel, new Vector2(140, y), new Vector2(265, 48), "Rotate +15°", "rotate:1");
        }
        void BuildPill(Transform panel, RectTransform rect)
        {
            rect.sizeDelta = new Vector2(840, 100);
            if (!pill) pill = RoundedSprite(31);
            var background = Image(panel, rect.sizeDelta, Vector2.zero, ToolkitVisuals.Panel);
            background.sprite = pill;
            background.pixelsPerUnitMultiplier = 0.64f;
            AddHitTarget(background, "expand", rect.sizeDelta, 14);
            ToolkitVisuals.Text(panel, new Vector2(180, 65), new Vector2(-315, 0), new[] { "Measure", "Fit Check", "Hang", "Level" }[(int)app.Tool], 25, ToolkitVisuals.Mint);
            Button(panel, new Vector2(-125, 0), new Vector2(175, 62), "Undo", "undo");
            Button(panel, new Vector2(65, 0), new Vector2(175, 62), app.Preferences.imperial ? "Feet / inches" : "Meters", "units");
            Button(panel, new Vector2(255, 0), new Vector2(175, 62), app.Preferences.leftHanded ? "Left hand" : "Right hand", "hand");
            status = null;
        }
        void BuildSettings(Transform panel)
        {
            Button(panel, new Vector2(0, -312), new Vector2(540, 58), "Back", about ? "settings" : "main");
            if (about)
            {
                ToolkitVisuals.Text(panel, new Vector2(540, 60), new Vector2(0, 215), "ABOUT", 30, ToolkitVisuals.Mint);
                ToolkitVisuals.Text(panel, new Vector2(540, 190), new Vector2(0, 50), "Spatial Toolkit\n\nDeveloped by Diego Medina Molina\nAs part of the PICO Vibe Lab", 27, Color.white);
                ToolkitVisuals.Text(panel, new Vector2(540, 60), new Vector2(0, -110), "Version " + Application.version, 25, ToolkitVisuals.Lavender);
                return;
            }
            ToolkitVisuals.Text(panel, new Vector2(540, 50), new Vector2(0, 262), "SETTINGS", 30, ToolkitVisuals.Mint);
            ToolkitVisuals.Text(panel, new Vector2(340, 60), new Vector2(-90, 157), "Wristwatch Gesture", 25, Color.white);
            var toggle = Image(panel, new Vector2(110, 52), new Vector2(205, 157), WristDisabled ? ToolkitVisuals.Button : ToolkitVisuals.Mint);
            if (!pill) pill = RoundedSprite(31);
            toggle.sprite = pill; toggle.pixelsPerUnitMultiplier = 32f / 26;
            AddHitTarget(toggle, "wrist", new Vector2(110, 52));
            var knob = Image(toggle.transform, new Vector2(38, 38), new Vector2(WristDisabled ? -27 : 27, 0), WristDisabled ? Color.white : Color.black);
            knob.sprite = pill; knob.pixelsPerUnitMultiplier = 32f / 19;
            ToolkitVisuals.Text(panel, new Vector2(540, 48), new Vector2(0, 97), WristDisabled ? "Off — menu floats in the room" : "On — raise your wrist to show the menu", 21, ToolkitVisuals.Lavender);
            ToolkitVisuals.Text(panel, new Vector2(540, 50), new Vector2(0, 22), "Color Settings", 25, Color.white);
            Button(panel, new Vector2(-225, -43), new Vector2(70, 54), "<", "colors:-1");
            ToolkitVisuals.Text(panel, new Vector2(340, 54), new Vector2(0, -43), "Option " + (app.Preferences.colorOption + 1), 27, ToolkitVisuals.Mint);
            Button(panel, new Vector2(225, -43), new Vector2(70, 54), ">", "colors:1");
            reachReadout = Row("Reach", app.Reach, -133, "reach");
            Button(panel, new Vector2(0, -220), new Vector2(540, 48), "About", "about");
        }
        void AddHitTarget(Image image, string action, Vector2 size, float depth = 8)
        {
            image.gameObject.AddComponent<ToolkitPaletteAction>().Action = action;
            var collider = image.gameObject.AddComponent<BoxCollider>(); collider.size = new Vector3(size.x, size.y, depth);
            // Background sits behind controls on the camera-facing side of the canvas.
            if (depth > 8) collider.center = new Vector3(0, 0, 12);
        }
        void IconButton(Transform panel, Vector2 position, string action, bool gear)
        {
            var image = Image(panel, new Vector2(55, 55), position, ToolkitVisuals.Button);
            AddHitTarget(image, action, new Vector2(55, 55));
            // Geometry avoids font-dependent icon glyphs.
            if (!gear) { Image(image.transform, new Vector2(25, 4), new Vector2(0, -7), Color.white); return; }
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4;
                var tooth = Image(image.transform, new Vector2(7, 13), new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * 15, Color.white);
                tooth.rectTransform.localRotation = Quaternion.Euler(0, 0, -i * 45);
            }
            Image(image.transform, new Vector2(29, 29), Vector2.zero, Color.white);
            Image(image.transform, new Vector2(13, 13), Vector2.zero, ToolkitVisuals.Button);
        }
        void BuildControls(Transform panel)
        {
            string[] names = { "Auto: controllers / hands", "Hands only: hand ray + pinch", "Eye gaze + pinch (head fallback)", "Head aim + pinch", "Hands-free: gaze / head dwell" };
            for (int i = 0; i < names.Length; i++)
                Button(panel, new Vector2(0, 242 - i * 52), new Vector2(555, 46), names[i], "input:" + i,
                    (int)app.Preferences.inputMode == i ? ToolkitVisuals.Mint : ToolkitVisuals.Button);
            string help = app.DwellInput ? "Hold focus 1.3 s; button brightens. Look away to repeat.\nDwell on item to move; dwell on surface to drop." :
                app.HandsInput ? "Pinch selects. Hold a pinched item and move to drag.\nRelease to drop. Look elsewhere without losing the item." : "Trigger selects. Grip moves. A/X undo. B/Y snap.";
            ToolkitVisuals.Text(panel, new Vector2(550, 65), new Vector2(0, -15), help, 21, Color.white);
            Button(panel, new Vector2(0, -145), new Vector2(540, 48), pinned ? "Unpin menu" : "Pin menu", "pin");
            Button(panel, new Vector2(0, -212), new Vector2(540, 48), "Tutorial", "tutorial");
            Button(panel, new Vector2(0, -280), new Vector2(555, 55), "Back to tools", "controls", ToolkitVisuals.Lavender);
        }
        Text Row(string label, float value, float y, string action)
        {
            Button(canvas.transform, new Vector2(-245, y), new Vector2(55, 48), "−", action + ":-1");
            var text = Button(canvas.transform, new Vector2(0, y), new Vector2(420, 48), label + "   " + ToolkitGeometry.Distance(value, app.Preferences.imperial, app.DimensionAdjusting), "edit:" + action);
            // The button's text rectangle has a four-unit inset of its own.
            ToolkitDimensionGrid.Configure(text, (app.Tool == ToolkitTool.Hang ? ToolkitDimensionGrid.HangMenuInset : ToolkitDimensionGrid.FitMenuInset) - 4);
            Button(canvas.transform, new Vector2(245, y), new Vector2(55, 48), "+", action + ":1");
            return text;
        }
        public void RefreshDimension(string key, float value)
        {
            foreach (var action in GetComponentsInChildren<ToolkitPaletteAction>())
            {
                if (action.Action != "edit:" + key) continue;
                var text = action.GetComponentInChildren<Text>();
                if (text) text.text = text.text.Split(new[] { "   " }, System.StringSplitOptions.None)[0] + "   " + ToolkitGeometry.Distance(value, app.Preferences.imperial, app.DimensionAdjusting);
            }
        }
        public void BeginNumeric(string property, float meters)
        {
            editing = property;
            replaceNumber = true;
            number = (app.Preferences.imperial ? meters / 0.0254f : meters * 100).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
            Rebuild();
        }
        void BuildKeypad(Transform panel)
        {
            ToolkitVisuals.Text(panel, new Vector2(540, 50), new Vector2(0, 220), editing.ToUpperInvariant() + (app.Preferences.imperial ? "  •  INCHES" : "  •  CENTIMETERS"), 25, ToolkitVisuals.Lavender);
            ToolkitVisuals.Text(panel, new Vector2(540, 70), new Vector2(0, 150), string.IsNullOrEmpty(number) ? "0" : number, 42, Color.white);
            for (int i = 1; i <= 9; i++)
                Button(panel, new Vector2(-180 + ((i - 1) % 3) * 180, 60 - ((i - 1) / 3) * 70), new Vector2(160, 60), i.ToString(), "num:" + i);
            Button(panel, new Vector2(-180, -150), new Vector2(160, 60), ".", "num:.");
            Button(panel, new Vector2(0, -150), new Vector2(160, 60), "0", "num:0");
            Button(panel, new Vector2(180, -150), new Vector2(160, 60), "Delete", "num:delete");
            Button(panel, new Vector2(-140, -240), new Vector2(260, 60), "Cancel", "num:cancel");
            Button(panel, new Vector2(140, -240), new Vector2(260, 60), "Apply", "num:apply", ToolkitVisuals.Mint);
        }
        public void NumericKey(string key)
        {
            if (editing == null) return;
            if (key == "cancel") editing = null;
            else if (key == "delete") { number = number.Length > 0 ? number.Substring(0, number.Length - 1) : ""; replaceNumber = false; }
            else if (key == "apply")
            {
                if (!float.TryParse(number, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out var value))
                { app.Message("Enter a number first."); return; }
                if (!app.SetDimension(editing, app.Preferences.imperial ? value * 0.0254f : value / 100)) return;
                editing = null;
            }
            else if (key == ".") { if (replaceNumber) { number = "0"; replaceNumber = false; } if (!number.Contains(".")) number += "."; }
            else { if (replaceNumber) { number = ""; replaceNumber = false; } if (number.Length < 9) number = number == "0" ? key : number + key; }
            Rebuild();
        }
        Image Image(Transform parent, Vector2 size, Vector2 position, Color color)
        {
            var go = new GameObject("Glass", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            var rect = go.GetComponent<RectTransform>(); rect.SetParent(parent, false);
            rect.sizeDelta = size; rect.anchoredPosition = position;
            var image = go.GetComponent<Image>(); image.sprite = rounded; image.type = UnityEngine.UI.Image.Type.Sliced;
            image.color = color; image.raycastTarget = false; return image;
        }
        Text Button(Transform parent, Vector2 pos, Vector2 size, string label, string action, Color? tint = null)
        {
            if (action == "delete") tint = ToolkitVisuals.Coral;
            var image = Image(parent, size, pos, tint ?? ToolkitVisuals.Button);
            AddHitTarget(image, action, size);
            var labelText = ToolkitVisuals.Text(image.transform, size - new Vector2(8, 0), Vector2.zero, label, 23,
                tint.HasValue && tint.Value.grayscale > 0.45f ? new Color(0.04f, 0.08f, 0.12f) : Color.white);
            if (action == "undo" || action == "load")
            {
                var progress = Image(image.transform, new Vector2(size.x - 12, 5), new Vector2(0, -size.y / 2 + 7), ToolkitVisuals.Mint);
                progress.type = UnityEngine.UI.Image.Type.Filled; progress.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
                progress.fillOrigin = 0; progress.gameObject.SetActive(false);
                if (action == "undo") { undoLabel = labelText; undoProgress = progress; }
                else { loadLabel = labelText; loadProgress = progress; }
            }
            return labelText;
        }

        public void UpdatePose(ToolInput input, Transform head)
        {
            if (!canvas) return;
            if (reachReadout) reachReadout.text = "Reach   " + ToolkitGeometry.Distance(app.Reach, app.Preferences.imperial, app.ReachAdjusting || app.DimensionAdjusting);
            if (app.MenuHidden) { canvas.gameObject.SetActive(false); return; }
            
            bool freshPose = inputSource == null;
            if (inputSource != input.Source) { inputSource = input.Source; Rebuild(); }
            if (input.PaletteTracked) { wristLastSeen = Time.unscaledTime; lastWristUp = input.PaletteUp; }
            bool wristGrace = AttachedToWrist && !input.PaletteTracked && Time.unscaledTime - wristLastSeen < 0.7f && !input.Dwell;
            if (input.PinMenu && input.PaletteTracked && !WristDisabled) pinned = !pinned;
            bool wrist = !pinned && !WristDisabled && !input.Dwell && (input.PaletteTracked || wristGrace);
            AttachedToWrist = wrist;
            bool reveal = !wrist || controls || settings || about || Vector3.Dot(wristGrace ? lastWristUp : input.PaletteUp, Vector3.up) > 0.35f;
            canvas.gameObject.SetActive(reveal);
            canvas.transform.localScale = Vector3.one * (wrist ? 0.00048f : 0.0006f);
            if (wristGrace) { FacePlayer(head); if (status) status.text = app.Status; return; }
            if (!pinned && head && !menuPending && !menuDragging)
            {
                if (!wrist && fallbackPlaced && Vector3.Distance(transform.position, head.position) < 1.8f) { FacePlayer(head); if (status) status.text = app.Status; return; }
                Vector3 target = wrist ? input.PalettePosition + Vector3.up * 0.25f + (input.PalettePosition - head.position).normalized * 0.10f :
                    head.position + head.forward * 0.8f + head.right * (input.MenuOnly ? 0 : -0.32f);
                transform.position = wrist && !freshPose ? Vector3.Lerp(transform.position, target, 1 - Mathf.Exp(-18 * Time.unscaledDeltaTime)) : target;
                fallbackPlaced = !wrist;
            }
            FacePlayer(head);
            if (status) status.text = app.Status;
        }
        Sprite RoundedSprite(int radius = 12)
        {
            var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
            {
                float dx = Mathf.Max(radius - x, x - (63 - radius), 0), dy = Mathf.Max(radius - y, y - (63 - radius), 0);
                float alpha = Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy));
                texture.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 64, 64), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect, new Vector4(radius + 1, radius + 1, radius + 1, radius + 1));
        }
        void BuildTab(Transform panel, int index, string title)
        {
            var label = Button(panel, new Vector2(-225 + index * 150, 282), new Vector2(138, 138),
                title, "tool:" + index, (int)app.Tool == index ? ToolkitVisuals.Mint : ToolkitVisuals.Button);
            label.rectTransform.sizeDelta = new Vector2(130, 36);
            label.rectTransform.anchoredPosition = new Vector2(0, -45);
            Color ink = new Color(.035f, .065f, .10f), mint = ToolkitVisuals.Mint, lilac = ToolkitVisuals.Lavender;
            Transform art = Image(label.transform.parent, new Vector2(108, 78), new Vector2(0, 16), ink).transform;
            Transform Part(Transform parent, float x, float y, float w, float h, Color c, float angle = 0)
            {
                var shape = Image(parent, new Vector2(w,h), new Vector2(x,y), c);
                shape.pixelsPerUnitMultiplier = 5;
                shape.transform.localRotation = Quaternion.Euler(0,0,angle);
                return shape.transform;
            }
            if (index == 0)
            {
                var ruler = Part(art,0,0,82,24,lilac,32);
                for (int i=0;i<8;i++) Part(ruler,-32+i*9,8,3,i%2==0?10:6,ink);
            }
            else if (index == 3)
            {
                Part(art,0,0,86,28,mint);
                Part(art,0,0,45,17,ink);
                Part(art,0,0,10,10,mint);
                Part(art,-11,0,2,11,lilac); Part(art,11,0,2,11,lilac);
            }
            else if (index == 2)
            {
                void Frame(float x,float y,Color color)
                {
                    Part(art,x-7,y+18,20,3,color,37); Part(art,x+7,y+18,20,3,color,-37);
                    Part(art,x,y,36,29,color); Part(art,x,y,28,21,ink);
                    Part(art,x-4,y-1,15,4,color,38); Part(art,x+5,y-2,12,4,color,-38);
                }
                Frame(-21,3,lilac); Frame(20,-6,mint);
            }
            else
            {
                Part(art,-46,-2,14,5,lilac); Part(art,-42,-14,4,22,lilac);
                Part(art,45,0,7,51,lilac); Part(art,50,23,6,4,lilac);
                Part(art,43,-1,6,4,mint);
                Part(art,0,24,60,3,mint); Part(art,0,-26,60,3,mint);
                Part(art,-29,-1,3,50,mint); Part(art,29,-1,3,50,mint);
                Part(art,0,5,33,23,lilac); Part(art,0,-7,38,11,lilac);
                Part(art,-18,-2,8,17,lilac); Part(art,18,-2,8,17,lilac);
                Part(art,-14,-16,5,8,lilac); Part(art,14,-16,5,8,lilac);
            }
        }

        ToolkitItemData propertyItem;
        string propertyPage, draft;
        bool upperCase, replaceHex;
        string capturedPicker;
        float hue, saturation, brightness;
        Color original;
        static readonly string[] furnitureNames = { "Sofa", "Chair", "Table", "Dresser", "Cabinet", "Bed", "Desk", "Bookcase" };
        static readonly string[] wallNames = { "Picture Frame", "Painting", "TV", "Mirror", "Poster", "Tapestry", "Decor" };
        string[] NameOptions => propertyItem.kind == ToolkitItemKind.Frames ? wallNames : furnitureNames;
        void CloseProperties() { propertyItem = null; propertyPage = null; capturedPicker = null; }
        void BuildProperties(Transform panel)
        {
            Text Caption(float x,float y,float width,string value) =>
                ToolkitVisuals.Text(panel,new Vector2(width,36),new Vector2(x,y),value,22,Color.white);
            Text Control(float x,float y,float width,float height,string value,string command) =>
                Button(panel,new Vector2(x,y),new Vector2(width,height),value,"prop:"+command);
            if (propertyPage == "names")
            {
                Caption(-175,182,180,"Name"); Control(185,182,150,40,"Back","home");
                for (int i=0;i<NameOptions.Length+2;i++)
                {
                    string value = i==0 ? propertyItem.DefaultName : i==1 ? "Custom Name..." +
                        (string.IsNullOrEmpty(propertyItem.customName) ? "" : " ("+propertyItem.customName+")") : NameOptions[i-2];
                    var option = Control(0,140-i*36,518,34,value,"option"+i);
                    FitText(option);
                }
                return;
            }
            if (propertyPage == "name" || propertyPage == "hex")
            {
                bool hex = propertyPage == "hex";
                Caption(0,181,520,hex?"RGB hexadecimal":"Custom name");
                var field = Image(panel,new Vector2(532,48),new Vector2(0,133),ToolkitVisuals.Button);
                FitText(ToolkitVisuals.Text(field.transform,new Vector2(510,44),Vector2.zero,(hex?"#":"")+draft,25,Color.white));
                string[] rows = hex ? new[]{"0123","4567","89AB","CDEF"} :
                    new[]{"1234567890","qwertyuiop","asdfghjkl","zxcvbnm-'"};
                for (int r=0;r<rows.Length;r++)
                {
                    var row = upperCase && !hex ? rows[r].ToUpperInvariant() : rows[r];
                    float stride = hex ? 91 : 54;
                    for (int c=0;c<row.Length;c++)
                        Control((c-(row.Length-1)*.5f)*stride,80-r*44,stride-4,40,row[c].ToString(),"key"+row[c]);
                }
                if (!hex) { Control(-183,-99,123,42,upperCase?"abc":"ABC","shift"); Control(-14,-99,196,42,"Space","space"); }
                Control(hex?0:175,-99,142,42,"Backspace","erase");
                Control(-138,-157,262,48,"Cancel","home"); Control(138,-157,262,48,"Confirm","confirm");
                return;
            }
            Caption(-160,178,240,"Properties"); Control(191,178,144,42,"Back","back");
            Caption(-203,119,120,"Name");
            FitText(Control(56,119,416,46,propertyItem.Title+"  ▾","names"));
            Caption(-174,66,160,"Color");
            BuildPicker(panel);
        }

        static void FitText(Text text)
        {
            text.resizeTextForBestFit = true; text.resizeTextMinSize = 12;
            text.resizeTextMaxSize = text.fontSize;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
        }

        public void PropertyCommand(string command)
        {
            if (command=="open")
            {
                var item=app.Selection;
                if (item==null || (item.kind!=ToolkitItemKind.Frames && item.kind!=ToolkitItemKind.Furniture)) return;
                propertyItem=item; original=item.Tint; propertyPage=null;
                Color.RGBToHSV(original,out hue,out saturation,out brightness);
            }
            else if (propertyItem==null || propertyItem!=app.Selection) return;
            else if (command=="back") CloseProperties();
            else if (command=="home") propertyPage=null;
            else if (command=="names") propertyPage="names";
            else if (command.StartsWith("option"))
            {
                int index=int.Parse(command.Substring(6));
                if (index==1) { propertyPage="name"; draft=propertyItem.customName??""; upperCase=false; }
                else { app.Remember(); propertyItem.displayName=index==0?null:NameOptions[index-2]; app.RenderItem(propertyItem); propertyPage=null; }
            }
            else if (command=="hex") { propertyPage="hex"; draft=ColorUtility.ToHtmlStringRGB(propertyItem.Tint); replaceHex=true; }
            else if (command=="shift") upperCase=!upperCase;
            else if (command=="erase") { replaceHex=false; if (draft.Length>0) draft=draft.Substring(0,draft.Length-1); }
            else if (command=="space" || command.StartsWith("key"))
            {
                bool hex=propertyPage=="hex";
                if (hex && replaceHex) { draft=""; replaceHex=false; }
                if (draft.Length<(hex?6:32)) draft+=command=="space"?" ":command.Substring(3);
            }
            else if (command=="confirm")
            {
                if (propertyPage=="hex")
                {
                    if (draft.Length!=6 || !ColorUtility.TryParseHtmlString("#"+draft,out var tint)) { app.Message("Enter six hexadecimal digits."); return; }
                    app.Remember(); propertyItem.colorHex=draft; Color.RGBToHSV(tint,out hue,out saturation,out brightness);
                }
                else { if (string.IsNullOrWhiteSpace(draft)) { app.Message("Enter a name first."); return; }
                    app.Remember(); propertyItem.customName=propertyItem.displayName=draft.Trim(); }
                app.RenderItem(propertyItem); propertyPage=null;
            }
            else if (command=="hs" || command=="value") { ApplyPick(command,hoverPick,true); return; }
            Rebuild();
        }
        Texture2D spectrum, valueRamp;
        RawImage square, slider;
        Image cursor, cursorFill, valueMark, newColor;
        Text rgb;
        Vector2 hoverPick;
        static Texture2D Gradient(int width,int height,bool spectrum)
        {
            var texture=new Texture2D(width,height,TextureFormat.RGBA32,false) { wrapMode=TextureWrapMode.Clamp };
            var pixels=new Color32[width*height];
            for (int y=0;y<height;y++) for (int x=0;x<width;x++)
            {
                float t=(float)y/(height-1);
                pixels[y*width+x]=spectrum ? Color.HSVToRGB((float)x/(width-1),t,1) : Color.Lerp(Color.black,Color.white,t);
            }
            texture.SetPixels32(pixels); texture.Apply(false,true); return texture;
        }
        void ReleasePickerTextures() { if (spectrum) Destroy(spectrum); if (valueRamp) Destroy(valueRamp); }
        void BuildPicker(Transform panel)
        {
            if (!spectrum) spectrum=Gradient(129,65,true);
            if (!valueRamp) valueRamp=Gradient(1,65,false);
            RawImage Surface(string key,Vector2 pos,Vector2 size,Texture texture)
            {
                var hit=Image(panel,size,pos,Color.white);
                hit.sprite = null;
                hit.type = UnityEngine.UI.Image.Type.Simple;
                AddHitTarget(hit,"prop:"+key,size);
                var go=new GameObject(key,typeof(RectTransform),typeof(RawImage));
                var raw=go.GetComponent<RawImage>(); raw.transform.SetParent(hit.transform,false);
                raw.rectTransform.sizeDelta=size; raw.texture=texture; raw.raycastTarget=false; return raw;
            }
            square=Surface("hs",new Vector2(-154,-60),new Vector2(204,204),spectrum);
            slider=Surface("value",new Vector2(0,-60),new Vector2(32,204),valueRamp);
            cursor=Image(square.transform,new Vector2(22,22),Vector2.zero,Color.white);
            cursorFill=Image(cursor.transform,new Vector2(16,16),Vector2.zero,Color.white);
            if (!pill) pill=RoundedSprite(31);
            cursor.sprite=cursorFill.sprite=pill; cursor.type=cursorFill.type=UnityEngine.UI.Image.Type.Simple;
            valueMark=Image(slider.transform,new Vector2(42,4),Vector2.zero,Color.white);
            foreach (bool old in new[]{true,false})
            {
                float x=old?107:208;
                ToolkitVisuals.Text(panel,new Vector2(100,34),new Vector2(x,25),old?"Old":"New",21,Color.white);
                var swatch=Image(panel,new Vector2(90,53),new Vector2(x,-21),original);
                if (!old) newColor=swatch;
            }
            ToolkitVisuals.Text(panel,new Vector2(195,35),new Vector2(157,-81),"RGB",21,Color.white);
            rgb=Button(panel,new Vector2(157,-130),new Vector2(194,48),"","prop:hex");
            RefreshPicker();
        }
        void RefreshPicker()
        {
            Color tint=Color.HSVToRGB(hue,saturation,brightness);
            square.color=new Color(brightness,brightness,brightness);
            slider.color=Color.HSVToRGB(hue,saturation,1);
            cursor.rectTransform.anchoredPosition=new Vector2(hue-.5f,saturation-.5f)*204;
            var linear = tint.linear;
            float luminance = .2126f * linear.r + .7152f * linear.g + .0722f * linear.b;
            cursor.color = luminance > .18f ? new Color(.08f,.08f,.08f) : new Color(.95f,.95f,.95f);
            cursorFill.color=newColor.color=tint;
            valueMark.rectTransform.anchoredPosition=new Vector2(0,(brightness-.5f)*204);
            rgb.text="#"+ColorUtility.ToHtmlStringRGB(tint);
        }
        public bool HoldingColorCircle => capturedPicker == "prop:hs" && propertyItem != null && propertyItem == app.Selection;
        public Color PickedColor => Color.HSVToRGB(hue, saturation, brightness);
        public void ReleasePicker() => capturedPicker = null;
        public bool PickColor(ToolkitPaletteAction hit,Vector3 point,ToolInput input)
        {
            if (propertyItem==null || propertyItem!=app.Selection || propertyPage!=null || input.SourceChanged)
            { capturedPicker=null; return false; }
            if (capturedPicker!=null && !input.TriggerHeld && !input.TriggerDown)
            { capturedPicker=null; return true; }
            bool surface=hit && (hit.Action=="prop:hs" || hit.Action=="prop:value");
            if (!surface || (capturedPicker!=null && hit.Action!=capturedPicker)) return capturedPicker!=null;
            var rect=(RectTransform)hit.transform;
            Vector2 local=rect.InverseTransformPoint(point);
            hoverPick=new Vector2(Mathf.Clamp01(local.x/rect.rect.width+.5f),Mathf.Clamp01(local.y/rect.rect.height+.5f));
            if (input.Dwell) return false;
            if (input.TriggerDown) capturedPicker=hit.Action;
            if (capturedPicker==null) return false;
            ApplyPick(hit.Action.Substring(5),hoverPick,input.TriggerDown); return true;
        }
        void ApplyPick(string key,Vector2 position,bool remember)
        {
            if (remember) app.Remember();
            if (key=="hs") { hue=position.x; saturation=position.y; } else brightness=position.y;
            string hex=ColorUtility.ToHtmlStringRGB(Color.HSVToRGB(hue,saturation,brightness));
            if (propertyItem.colorHex!=hex) { propertyItem.colorHex=hex; app.RenderItem(propertyItem); }
            RefreshPicker();
        }

        void OnDestroy() { ReleasePickerTextures(); if (rounded) { Destroy(rounded.texture); Destroy(rounded); } if (pill) { Destroy(pill.texture); Destroy(pill); } }
    }
}

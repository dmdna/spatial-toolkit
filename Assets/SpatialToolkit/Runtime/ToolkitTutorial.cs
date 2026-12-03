using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace SpatialToolkit
{
    public sealed partial class ToolkitPalette
    {
        struct Lesson
        {
            public string title, body, target;
            public Lesson(string title, string body, string target = null)
            { this.title = title; this.body = body; this.target = target; }
        }

        static readonly Lesson[] Lessons = {
            new Lesson("Welcome to Spatial Toolkit!", "Let’s get started with the basics."),
            new Lesson("Choose your controls", "Open Controls to choose how you point and select.", "controls"),
            new Lesson("Choose your controls", "Choose a control scheme, then select Next. Pressing a controller button switches back to controllers. {mode}", "input:"),
            new Lesson("Main Menu", "Move the floating panel using its top handle, or minimize it to a compact bar.", "dragmenu"),
            new Lesson("Main Menu", "Choose your dominant hand for placement and previews. Either hand can use the menu and move existing measurements.", "hand"),
            new Lesson("Measure", "Open Measure to start a path.", "tool:0"),
            new Lesson("Measure", "Place two nodes on a wall or floor to measure the distance. Finish the path when you reach the last point.", "finish"),
            new Lesson("Measure", "Select a finished node to edit it or branch from it. For an area, place three corners on one plane and return to the first.", "startpath"),
            new Lesson("Quick edits", "Choose units and try aligning measurements. Toggle Snap on to place points on a small invisible grid. Turn it off to position points smoothly. You can also toggle between meters and feet/inches.", "units"),
            new Lesson("Fit Check", "Open Fit Check to preview furniture in your room.", "tool:1"),
            new Lesson("Fit Check", "Set the box dimensions, then aim at a clear floor spot to preview and place it.", "edit:width"),
            new Lesson("Fit Check", "Select a placed box to resize, move or rotate it.", "rotate:1"),
            new Lesson("Hang", "Open Hang to plan a row of pictures.", "tool:2"),
            new Lesson("Hang", "Set frame size, count, gap and hanger inset. Aim at the wall to preview the row and place its nail marks.", "edit:framewidth"),
            new Lesson("Hang", "Select the row to change its layout or move it. Nail marks follow the frames.", "edit:gap"),
            new Lesson("Level", "Open Level to check alignment against gravity.", "tool:3"),
            new Lesson("Level", "Place a grid on a wall or floor. Compare an edge with the grid or add another node to read the angle.", "finish"),
            new Lesson("Level", "Align your pointing finger or controller with an edge to check its tilt. A horizontal edge reads 0°."),
            new Lesson("Save and load rooms", "Save your measurements in the current room or restore them after the room is recognized. Saving again replaces the previous save.", "save"),
            new Lesson("Hide menu", "Hide the menu to capture an unobstructed view of your measurements.", "hidemenu"),
            new Lesson("Settings", "Open Settings using the gear at the upper left.", "settings"),
            new Lesson("Settings", "Enable Wristwatch Gesture to anchor the menu panel to your off-hand as if it is being projected from a watch. You may also choose one of three color presets and adjust your pointer reach.", "wrist"),
            new Lesson("Let’s get measuring!", "Tutorial complete. If you would like to run the tutorial again with a different control scheme, you may access it again from the Controls menu.")
        };
        static readonly string[] Modes = {
            "Use a controller ray and trigger, or point and pinch when hands are active.",
            "Point with your hand ray and pinch to select.",
            "Look at the target and pinch. Head aim takes over when eye tracking is unavailable.",
            "Face the target and pinch to select.",
            "Look steadily at the target for 1.3 seconds. Look away before selecting it again."
        };
        int lesson = -1;
        bool tutorialWristOverride;
        bool WristDisabled => (lesson >= 0 && !tutorialWristOverride) || app.Preferences.wristGestureDisabled;
        Vector2 cardPosition, destination;
        RectTransform card;
        struct Leader { public RectTransform target, line, dot; }
        Leader[] leaders;
        string bodySource;
        
        Text lessonBody;
        float lessonStart;
        public void StartTutorial()
        {
            tutorialWristOverride = false;
            ResetWristPose();
            cardPosition = new Vector2(574, 0);
            ShowLesson(0);
        }
        public bool TutorialCommand(string command)
        {
            if (command == "tutorial") { StartTutorial(); return true; }
            if (lesson < 0) return false;
            if (command == "wrist" && !tutorialWristOverride)
            {
                tutorialWristOverride = true;
                app.Preferences.wristGestureDisabled = true;
                return false;
            }
            if (command == "tutorial-close") { ShowLesson(Lessons.Length - 1); return true; }
            if (command == "tutorial-back") { if (app.Selection != null) app.ClearSelection(false); ShowLesson(Mathf.Max(0, lesson - 1)); return true; }
            if (command == "tutorial-next" || (IsPrompt(lesson) && command == Lessons[lesson].target))
            {
                ShowLesson(lesson + 1);
                return true;
            }
            return false;
        }
        static bool IsPrompt(int n) => n == 1 || n == 5 || n == 9 || n == 12 || n == 15 || n == 20;
        void ShowLesson(int next)
        {
            int prior = lesson;
            lesson = next < Lessons.Length ? next : -1;
            controls = lesson == 2; settings = lesson == 21; minimized = about = false; editing = null;
            lessonStart = Time.unscaledTime;
            if (lesson < 0) ResetWristPose();
            if (lesson >= 0 && (lesson == 5 || lesson == 9 || lesson == 12 || lesson == 15 ||
                lesson == 7 || lesson == 11 || lesson == 14 || lesson == 17) &&
                (prior < 0 || Lessons[prior].title != Lessons[lesson].title)) app.ClearAll(true);
            int tool = lesson >= 6 && lesson <= 8 ? 0 : lesson == 10 || lesson == 11 ? 1 :
                lesson == 13 || lesson == 14 ? 2 : lesson == 16 || lesson == 17 ? 3 : -1;
            if (tool >= 0 && ((int)app.Tool != tool || IsPrompt(prior))) app.Dispatch("tool:" + tool);
            Rebuild();
        }
        string Body()
        {
            bool desktop = app.InputSource == "Desktop";
            bool dwell = app.DwellInput, hands = app.HandsInput && !dwell;
            string press = desktop ? "Left click" : dwell ? "Dwell for 1.3 s" : hands ? "Pinch" : "Trigger";
            string aim = desktop ? "Move the mouse" : app.InputSource.Contains("eye gaze") || app.InputSource.StartsWith("Eye") ? "Look" :
                app.InputSource.Contains("head gaze") || app.InputSource.StartsWith("Head") ? "Aim with your head" : hands ? "Point your hand" : "Point the controller";
            string hold = desktop ? "Hold left click" : hands ? "Hold the pinch" : "Hold trigger";
            string drag = desktop ? "Hold right click" : hands ? "Hold a pinch" : "Hold grip";
            string item = lesson == 7 ? "a node" : "the item";
            string move = dwell ? "Dwell on " + item + " to pick it up, then on a surface to drop it." : drag + " on " + item + ", move it, then release.";
            string dim = dwell ? "Dwell on a value to open the keypad." : hold + " on a value and drag sideways for fine adjustments.";
            string action = lesson switch {
                0 => "select Next to begin.", 1 => "open Controls.", 2 => "choose a scheme, then select Next.",
                3 => "select Minimize or expand the compact bar.", 4 => "toggle Left hand / Right hand.",
                5 => "select Measure.", 6 => "place each point, then select Finish path or either of the last two nodes.",
                7 => "select a node, then Start new path to branch. To close an area, select the first node again.",
                8 => "select a quick edit below.", 9 => "select Fit Check.",
                10 => "select +/− or a value to change size. Select the floor to place.",
                11 => "select the box. Select Rotate for a 15° turn.", 12 => "select Hang.",
                13 => "select +/− or a value to adjust the layout. Select the wall to place.",
                14 => "select the frames, then a value or +/− to edit.", 15 => "select Level.",
                16 => "place the grid origin, then each angle node. Select Finish path to stop.",
                17 => "place the grid origin.", 18 => "select Save room or Load room. Confirm Load if prompted.",
                19 => "select Hide menu.", 20 => "select the gear.", 21 => "select the Wristwatch Gesture toggle, color arrows or Reach +/−.",
                _ => "select Finish and return to your tools."
            };
            string text = Lessons[lesson].body.Replace("{mode}", Modes[(int)app.Preferences.inputMode]) +
                "\n\n• " + aim + " to aim.\n• " + press + " to " + action;
            if (lesson == 3 && !dwell) text += "\n• " + drag + " on the handle, move, then release.";
            if (lesson == 6 && !dwell) text += "\n• " + press + " twice quickly at the last point to finish.";
            if (lesson == 7 || lesson == 11 || lesson == 14) text += "\n• " + move;
            if (lesson == 10 || lesson == 11 || lesson == 13 || lesson == 14) text += "\n• " + dim;
            if (lesson == 10 && app.InputSource.EndsWith("controller")) text += "\n• Push the dominant thumbstick left or right to rotate the preview before placing it.";
            if (lesson == 11 && !dwell && !desktop)
                text += hands ? "\n• Twist your wrist while holding the box, or turn it with both hands." :
                    "\n• Push the thumbstick left or right to rotate continuously.";
            if (lesson == 8 && !dwell) {
                text += "\n• " + hold + " on Undo to clear the workspace.";
                if (!hands) text += desktop ? "\n• Z undoes. B toggles snapping." : "\n• A/X undoes. B/Y toggles snapping.";
            }
            if (lesson == 17 && !dwell && !desktop) text += hands ? "\n• Tilt your pointing finger and watch the live angle." : "\n• Tilt the controller and watch the live angle.";
            if (lesson == 17 && dwell) text = "The grid shows the angle between placed nodes. Finger or controller tilt needs a tracked hand or controller.\n\n• Dwell on Next for 1.3 seconds to continue.";
            if (lesson == 19) text += dwell ? "\n• Wait eight seconds for the menu to return." : "\n• Release, then " + press.ToLowerInvariant() + " again to restore the menu.";
            return text;
        }
        RectTransform PointerPart(Vector2 size, bool circle)
        {
            bool highContrast = ToolkitVisuals.ColorOption == 2;
            var part = Image(canvas.transform, size, Vector2.zero, highContrast ? Color.white : ToolkitVisuals.Lavender);
            if (circle)
            {
                if (!pill) pill = RoundedSprite(31);
                part.sprite = pill;
                part.type = UnityEngine.UI.Image.Type.Simple;
            }
            var outline = part.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = highContrast ? new Vector2(2, 2) : Vector2.one;
            return part.rectTransform;
        }
        void BuildTutorial()
        {
            if (lesson < 0) return;
            var page = Lessons[lesson];
            string target = page.target == "input:" ? page.target + (int)app.Preferences.inputMode : page.target;
            var buttons = canvas.GetComponentsInChildren<ToolkitPaletteAction>();
            string[] targets = lesson == 8 ? new[] { "units", "undo", "snap" } : new[] { target };
            leaders = targets.Select(action => buttons.FirstOrDefault(button => button.Action == action)).Where(button => button != null).Select(button => new Leader {
                target = (RectTransform)button.transform,
                line = PointerPart(new Vector2(1, 4), false),
                dot = PointerPart(new Vector2(14, 14), true)
            }).ToArray();
            var anchor = leaders.FirstOrDefault().target;
            float side = lesson == 8 || (anchor && anchor.anchoredPosition.x < -50) ? -1 : 1;
            destination = new Vector2(615 * side, lesson == 8 ? 90 : anchor ? Mathf.Clamp(anchor.anchoredPosition.y,-235,235) : 0);
            card = Image(canvas.transform, new Vector2(548, 510), cardPosition, ToolkitVisuals.Panel).rectTransform;
            AddHitTarget(card.GetComponent<Image>(), "block", card.sizeDelta, 14);
            ToolkitVisuals.Text(card,new Vector2(440,48),new Vector2(-23,222),page.title,27,ToolkitVisuals.Mint);
            Button(card,new Vector2(238,222),new Vector2(48,48),"×","tutorial-close");
            bool animated = lesson == 0 || lesson == 6 || lesson == 7 || lesson == 10 || lesson == 11 || lesson == 13 || lesson == 14 || lesson == 16 || lesson == 17;
            lessonBody = ToolkitVisuals.Text(card,new Vector2(502,animated ? 230 : 350),new Vector2(0,animated ? 71 : 0),Body(),22,Color.white);
            lessonBody.alignment = TextAnchor.MiddleLeft;
            lessonBody.verticalOverflow = VerticalWrapMode.Truncate;
            lessonBody.resizeTextForBestFit = true;
            lessonBody.resizeTextMinSize = 17;
            lessonBody.resizeTextMaxSize = 22;
            bodySource = app.InputSource;
            if (animated) TutorialDiagram.Create(card, lesson, lessonStart, app.Preferences.imperial);
            if (lesson > 0) Button(card,new Vector2(-112,-217),new Vector2(196,52),"Previous","tutorial-back");
            Button(card,new Vector2(112,-217),new Vector2(196,52),lesson == Lessons.Length-1 ? "Finish" : "Next","tutorial-next",ToolkitVisuals.Mint);
        }
        void LateUpdate()
        {
            if (lesson < 0 || !card) return;
            if ((lesson == 10 && app.Selection?.kind == ToolkitItemKind.Furniture) ||
                (lesson == 13 && app.Selection?.kind == ToolkitItemKind.Frames)) { ShowLesson(lesson+1); return; }
            if (bodySource != app.InputSource) { bodySource = app.InputSource; lessonBody.text = Body(); }
            cardPosition = Vector2.Lerp(cardPosition,destination,1-Mathf.Exp(-16*Time.unscaledDeltaTime));
            card.anchoredPosition = cardPosition;
            float side = Mathf.Sign(destination.x);
            for (int i = 0; i < leaders.Length; i++)
            {
                var leader = leaders[i];
                Vector2 start = cardPosition - new Vector2(side*card.sizeDelta.x/2,(i-(leaders.Length-1)*.5f)*36);
                Vector2 end = leader.target.anchoredPosition + new Vector2(side*(leader.target.sizeDelta.x/2-8),0);
                Vector2 delta = end-start;
                leader.line.anchoredPosition = (start+end)/2;
                leader.line.sizeDelta = new Vector2(delta.magnitude,4);
                leader.line.localRotation = Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
                leader.dot.anchoredPosition = end;
            }
        }
    }
}

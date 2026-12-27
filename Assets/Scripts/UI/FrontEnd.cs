using UnityEngine;
using UnityEngine.SceneManagement;

namespace Slipstream
{
    /// <summary>Two-player race menu. All controls use the same keyboard and mouse selection.</summary>
    public sealed class FrontEnd : MonoBehaviour
    {
        enum Page { Home, Tracks, Guide, Quit }
        Page page;
        int selection;
        bool loading;
        Vector2 lastPointer;
        Texture2D art, footerFade;
        readonly float[] emphasis = new float[3];
        float startedAt, pageOpenedAt;
        Font display;
        GUIStyle type;
        readonly GUIContent content = new GUIContent();

        static readonly Color Ink = new Color32(2, 11, 21, 255);
        static readonly Color White = new Color32(248, 252, 255, 255);
        static readonly Color Aqua = new Color32(43, 250, 224, 255);
        static readonly Color Crimson = new Color32(255, 69, 96, 255);
        static readonly Color Mist = new Color32(199, 216, 230, 255);
        static readonly Color Line = new Color32(158, 200, 222, 76);
        static readonly Color Panel = new Color32(9, 23, 38, 228);
        static readonly Color Shade = new Color32(2, 8, 18, 233);

        void Awake()
        {
            Time.timeScale = 1f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            art = Resources.Load<Texture2D>("KeyArt");
            // Impallari Type, SIL OFL. Source: github.com/google/fonts/tree/main/ofl/racingsansone
            display = Resources.Load<Font>("RacingSansOne-Regular");
            // A single filtered strip keeps the key hints legible over road reflections.
            footerFade = new Texture2D(1, 64, TextureFormat.RGBA32, false)
                { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            for (int y = 0; y < footerFade.height; y++)
                footerFade.SetPixel(0, y, new Color(0, 0, 0, Mathf.SmoothStep(.88f, 0, y / 63f)));
            footerFade.Apply(false, true);
            startedAt = pageOpenedAt = Time.unscaledTime;
        }

        void OnDestroy()
        {
            if (footerFade) Destroy(footerFade);
        }

        void Update()
        {
            if (loading) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (page == Page.Home) Open(Page.Quit);
                else Back();
                return;
            }
            int count = page == Page.Guide ? 1 : page == Page.Quit ? 2 : 3;
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                selection = (selection + 1) % count;
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                selection = (selection + count - 1) % count;
            for (int i = 0; i < emphasis.Length; i++)
                emphasis[i] = Mathf.MoveTowards(emphasis[i], i == selection ? 1 : 0, 8f * Time.unscaledDeltaTime);
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
                || Input.GetKeyDown(KeyCode.Space)) Choose();
        }

        void Open(Page target, int focus = 0)
        {
            page = target;
            selection = focus;
            pageOpenedAt = Time.unscaledTime;
            System.Array.Clear(emphasis, 0, emphasis.Length);
        }

        void Back() => Open(Page.Home, page == Page.Guide ? 1 : page == Page.Quit ? 2 : 0);

        void Choose()
        {
            switch (page)
            {
                case Page.Home:
                    Open(selection == 0 ? Page.Tracks : selection == 1 ? Page.Guide : Page.Quit);
                    break;
                case Page.Tracks:
                    if (selection == 2) { Back(); break; }
                    loading = true;
                    SceneManager.LoadSceneAsync(selection + 1);
                    break;
                case Page.Guide:
                    Back();
                    break;
                case Page.Quit:
                    if (selection == 0) { Back(); break; }
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                    break;
            }
        }

        // Fit a 900-unit-high layout, including a safe area for narrower windows.
        float left, width, height;
        bool pointerMoved, clicked;

        void OnGUI()
        {
            var e = Event.current;
            if (e.type != EventType.Repaint && e.type != EventType.MouseDown) return;
            if (type == null)
                type = new GUIStyle(GUI.skin.label) {
                    padding = new RectOffset(), margin = new RectOffset(),
                    alignment = TextAnchor.MiddleLeft, wordWrap = false,
                    clipping = TextClipping.Overflow, richText = false
                };
            var previous = GUI.matrix;
            var previousColor = GUI.color;
            GUI.color = Color.white;
            if (art) GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), art, ScaleMode.ScaleAndCrop);
            else Fill(0, 0, Screen.width, Screen.height, Ink);
            float scale = Mathf.Max(.01f, Mathf.Min(Screen.width / 1340f, Screen.height / 900f));
            width = Screen.width / scale;
            height = Screen.height / scale;
            GUI.matrix = Matrix4x4.TRS(new Vector3(0, (height - 900f) * scale / 2, 0),
                Quaternion.identity, new Vector3(scale, scale, 1));
            left = Mathf.Clamp(width / 16, 78, 140);
            pointerMoved = (lastPointer - e.mousePosition).sqrMagnitude > .1f;
            lastPointer = e.mousePosition;
            clicked = false;

            if (page == Page.Guide || loading)
                Fill(0, (900 - height) / 2, width, height, Shade);
            else if (width < 1500 || height > 900)
                Fill(0, (900 - height) / 2, width, height, new Color(0, .03f, .12f, .31f));

            if (loading)
                Text(left, 393, "LOADING TRACK...", 60, Aqua, true);
            else
            {
                if (page != Page.Guide)
                {
                    GUI.DrawTexture(new Rect(0, 670, width, 230 + (height - 900) * .5f), footerFade);
                    Footer();
                }
                switch (page)
                {
                    case Page.Home: Home(); break;
                    case Page.Tracks: Tracks(); break;
                    case Page.Guide: Guide(); break;
                    case Page.Quit: Quit(); break;
                }
            }
            float fade = Mathf.SmoothStep(.82f, 0, (Time.unscaledTime - startedAt) / .36f);
            if (fade > 0) Fill(0, (900 - height) * .5f, width, height, new Color(0, 0, 0, fade));
            GUI.matrix = previous;
            GUI.color = previousColor;
            if (clicked) Choose();
        }

        void Footer()
        {
            Hint(left, 104, "UP / DOWN", "Navigate");
            Hint(left + 223, 76, "ENTER", "Select");
            if (page != Page.Home) Hint(left + 404, 56, "ESC", "Back");
        }

        void Hint(float x, float w, string key, string label)
        {
            Fill(x, 807, w, 34, Line);
            Fill(x + 1, 808, w - 2, 32, Panel);
            Text(x + 11, 813, key, 16, White);
            Text(x + w + 12, 811, label, 19, Mist);
        }

        void Home()
        {
            Badge(154, "2 PLAYERS    /    LOCAL SPLIT-SCREEN");
            float size = Mathf.Min(111, width * .066f);
            Text(left - 7, 229, "SLIPSTREAM", size, Ink, true);
            Text(left - 5, 222, "SLIP", size, White, true);
            Text(left - 5 + 2 * Mathf.Round(size), 222, "STREAM", size, Aqua, true);
            Button(0, 391, "PLAY");
            Button(1, 482, "HOW TO PLAY");
            Button(2, 573, "QUIT");
        }

        void Tracks()
        {
            Badge(92, "2 PLAYERS    /    ONE LAP");
            Text(left - 4, 141, "SELECT TRACK", 73, White, true);
            Track(0, 283, "AZURE SHIFT", "600 m      /      4 jumps      /      5 gates", Aqua);
            Track(1, 455, "EMBER STATION", "600 m      /      4 jumps      /      3 gates", Crimson);
            Button(2, 650, "BACK");
        }

        void Quit()
        {
            Badge(192, "SLIPSTREAM");
            Text(left - 4, 256, "QUIT GAME?", 76, White, true);
            Button(0, 431, "CANCEL");
            Button(1, 522, "QUIT");
        }

        void Guide()
        {
            left = (width - 1160) / 2;
            Badge(49, "SLIPSTREAM    /    LOCAL SPLIT-SCREEN");
            Text(left - 3, 91, "HOW TO PLAY", 65, White, true);
            Text(left, 197, "Pass every checkpoint in order. The first driver across the finish line wins the one-lap race.", 23, White);
            Text(left, 236, "Fall off the track and you will respawn at your last checkpoint. Use Reset to return there at any time.", 21, Mist);

            float pads = left + 681;
            Text(left, 323, "CONTROLS", 29, White, true);
            Text(left + 235, 329, "PLAYER 1", 18, Aqua);
            Text(left + 410, 329, "PLAYER 2", 18, Crimson);
            Binding(384, "Accelerate", "W", "Up arrow");
            Binding(439, "Brake / Reverse", "S", "Down arrow");
            Binding(494, "Steer", "A / D", "Left / Right arrows");
            Binding(549, "Drift while steering", "Left Shift", "Right Shift");
            Binding(604, "Reset", "R", "Backspace");
            Binding(659, "Pause / Resume", "Esc", "Esc");

            Text(pads, 323, "TRACK TILES", 29, White, true);
            Text(pads, 384, "Drive over a tile to activate it automatically.", 20, Mist);
            Tile(pads, 437, "BOOST", "Gain a burst of speed.", new Color32(65, 224, 255, 255));
            Tile(pads, 499, "JUMP", "Launch across a gap.", new Color32(255, 188, 49, 255));
            Tile(pads, 561, "SHIELD", "Block the next slow tile for 5 s.", new Color32(98, 248, 141, 255));
            Tile(pads, 623, "SLOW", "Lose speed temporarily.", new Color32(255, 97, 103, 255));
            Button(0, 761, "BACK");
            Text(left + 391, 788, "Press Esc to return to the main menu.", 18, Mist);
        }

        void Binding(float y, string action, string first, string second)
        {
            Fill(left, y - 12, 607, 1, Line);
            Text(left, y, action, 20, Mist);
            Text(left + 235, y, first, 20, White);
            Text(left + 410, y, second, 20, White);
        }

        void Tile(float x, float y, string title, string effect, Color accent)
        {
            Stripe(x + 3, y + 3, 11, 24, accent);
            Text(x + 30, y, title, 22, accent, true);
            Text(x + 145, y + 1, effect, 20, White);
        }

        void Badge(float y, string label)
        {
            Stripe(left + 2, y, 10, 26, Aqua);
            Stripe(left + 17, y, 10, 26, White);
            Stripe(left + 32, y, 10, 26, Crimson);
            Text(left + 63, y, label, 18, White);
        }

        bool Focus(int index, float y, float w, float h)
        {
            var e = Event.current;
            if (new Rect(left, y, w, h).Contains(e.mousePosition))
            {
                if (e.type == EventType.MouseDown && e.button == 0)
                {
                    selection = index;
                    clicked = true;
                    e.Use();
                }
                else if (pointerMoved) selection = index;
            }
            return selection == index;
        }

        // Move the artwork only. The mouse target stays put during every transition.
        float Slide(int index)
        {
            float t = (Time.unscaledTime - pageOpenedAt - .035f * index) / .23f;
            return Mathf.SmoothStep(-22, 0, t);
        }

        void Button(int index, float y, string label)
        {
            bool active = Focus(index, y, 370, 76);
            Color accent = page == Page.Quit && index == 1 ? Crimson : Aqua;
            float x = left + Slide(index);
            float w = Mathf.SmoothStep(331, 365, emphasis[index]);
            Stripe(x, y, w, 76, active ? accent : Panel);
            Stripe(x, y, 4, 76, active ? White : Line);
            Text(x + 30, y + 13, label, 34, active ? Ink : White, true);
            if (active)
            {
                float mark = x + w - 53 + 3 * Mathf.Sin(Time.unscaledTime * 4);
                Text(mark, y + 12, ">>", 32, Ink, true);
            }
        }

        void Track(int index, float y, string name, string stats, Color accent)
        {
            bool active = Focus(index, y, 548, 151);
            float x = left + Slide(index) + Mathf.SmoothStep(0, 12, emphasis[index]);
            Stripe(x, y, 531, 151, active ? accent : Panel);
            Stripe(x, y, 6, 151, active ? White : accent);
            Text(x + 40, y + 17, index == 0 ? "CITY SECTOR  01" : "CITY SECTOR  02", 17, active ? Ink : accent);
            Text(x + 34, y + 40, name, 43, active ? Ink : White, true);
            Text(x + 30, y + 106, stats, 20, active ? Ink : Mist);
            if (active) Text(x + 465, y + 49, ">>", 36, Ink, true);
        }

        void Text(float x, float y, string value, float size, Color color, bool headline = false)
        {
            type.font = headline && display ? display : GUI.skin.font;
            type.fontStyle = headline && !display ? FontStyle.BoldAndItalic : FontStyle.Normal;
            type.fontSize = Mathf.RoundToInt(size);
            type.normal.textColor = color;
            content.text = value;
            GUI.Label(new Rect(x, y, 1250, size * 1.4f), content, type);
        }

        static void Stripe(float x, float y, float w, float h, Color color)
        {
            var previous = GUI.matrix;
            var tilt = Matrix4x4.identity;
            tilt.m01 = -.22f;
            tilt.m03 = .22f * (y + h * .5f);
            GUI.matrix = previous * tilt;
            Fill(x, y, w, h, color);
            GUI.matrix = previous;
        }

        static void Fill(float x, float y, float w, float h, Color color)
        {
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}

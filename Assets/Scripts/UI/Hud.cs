using System.Collections.Generic;
using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Immediate-mode HUD: compass, vitals, hotbar, prompts, journal, crafting, pause and
    /// the ending. Drawn in code so the project needs no canvas, font or sprite assets.
    /// </summary>
    public class Hud : MonoBehaviour
    {
        enum Page
        {
            None,
            Journal,
            Craft,
            Pause
        }

        static readonly Color PanelBg = new Color(0.035f, 0.045f, 0.045f, 0.74f);
        static readonly Color PanelEdge = new Color(0.72f, 0.76f, 0.66f, 0.20f);
        static readonly Color Ink = new Color(0.88f, 0.89f, 0.85f, 1f);
        static readonly Color InkDim = new Color(0.60f, 0.63f, 0.58f, 1f);
        static readonly Color Moss = new Color(0.63f, 0.79f, 0.46f, 1f);
        static readonly Color Warn = new Color(0.88f, 0.62f, 0.31f, 1f);
        static readonly Color Danger = new Color(0.82f, 0.33f, 0.28f, 1f);

        Texture2D white;
        GUIStyle style;
        GUIStyle buttonStyle;
        Page page = Page.None;

        readonly List<string> notes = new List<string>();
        readonly List<float> noteAges = new List<float>();
        float scale = 1f;
        float vowAge = -1f;

        public bool AnyOverlay { get { return page != Page.None; } }

        public void Setup()
        {
            white = ProcTexture.White();

        }

        public void Notify(string message)
        {
            notes.Add(message);
            noteAges.Add(0f);
            if (notes.Count > 6)
            {
                notes.RemoveAt(0);
                noteAges.RemoveAt(0);
            }
        }

        void Update()
        {
            for (int i = noteAges.Count - 1; i >= 0; i--)
            {
                noteAges[i] += Time.unscaledDeltaTime;
                if (noteAges[i] > 6f)
                {
                    noteAges.RemoveAt(i);
                    notes.RemoveAt(i);
                }
            }

            if (Game.Quests != null && Game.Quests.VowComplete && vowAge < 0f) vowAge = 0f;
            if (vowAge >= 0f) vowAge += Time.unscaledDeltaTime;

            if (Input.GetKeyDown(KeyCode.Tab))
                page = page == Page.Journal ? Page.None : Page.Journal;
            if (Input.GetKeyDown(KeyCode.C) && !Input.GetKey(KeyCode.LeftControl))
                page = page == Page.Craft ? Page.None : Page.Craft;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (page != Page.None) page = Page.None;
                else if (Game.Quests == null || !Game.Quests.VowComplete) page = Page.Pause;
            }

            if (Game.Vitals != null && Game.Vitals.Dead && page != Page.None) page = Page.None;

            bool lockCursor = page == Page.None && Game.Vitals != null && !Game.Vitals.Dead;
            Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !lockCursor;
            Game.Paused = page == Page.Pause;
            Time.timeScale = Game.Paused ? 0f : 1f;
        }

        void OnGUI()
        {
            if (white == null) return;
            scale = Screen.height / 1080f;
            if (scale < 0.6f) scale = 0.6f;

            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label);
                style.richText = false;
                style.wordWrap = false;
                style.clipping = TextClipping.Overflow;
            }

            if (buttonStyle == null)
            {
                buttonStyle = new GUIStyle(GUI.skin.button);
                buttonStyle.fontSize = Mathf.RoundToInt(S(14f));
                buttonStyle.alignment = TextAnchor.MiddleCenter;
            }

            DrawCrosshair();
            DrawCompass();
            DrawClock();
            DrawVitals();
            DrawHotbar();
            DrawItemNote();
            DrawPrompt();
            DrawNotes();

            if (Game.Vitals != null && Game.Vitals.Dead) DrawDeath();
            else if (Game.Quests != null && Game.Quests.VowComplete && vowAge < 16f) DrawVowKept();

            if (page == Page.Journal) DrawJournal();
            if (page == Page.Craft) DrawCraft();
            if (page == Page.Pause) DrawPause();
        }

        float S(float v)
        {
            return v * scale;
        }

        Rect R(float x, float y, float w, float h)
        {
            return new Rect(S(x), S(y), S(w), S(h));
        }

        void Panel(Rect r, Color c)
        {
            Color old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, white);
            GUI.color = old;
        }

        void Frame(Rect r, Color c)
        {
            Panel(new Rect(r.x, r.y, r.width, 1f), c);
            Panel(new Rect(r.x, r.yMax - 1f, r.width, 1f), c);
            Panel(new Rect(r.x, r.y, 1f, r.height), c);
            Panel(new Rect(r.xMax - 1f, r.y, 1f, r.height), c);
        }

        void Text(Rect r, string s, int size, Color c, TextAnchor anchor)
        {
            style.fontSize = Mathf.RoundToInt(S(size));
            style.normal.textColor = c;
            style.alignment = anchor;
            GUI.Label(r, s, style);
        }

        void Bar(Rect r, float value01, Color c, string label, string valueText)
        {
            Panel(r, new Color(0f, 0f, 0f, 0.45f));
            Panel(new Rect(r.x, r.y, r.width * Mathf.Clamp01(value01), r.height), c);
            Frame(r, PanelEdge);
            Text(new Rect(r.x + S(6), r.y - S(2), r.width, r.height), label, 11, InkDim, TextAnchor.MiddleLeft);
            Text(new Rect(r.x, r.y - S(2), r.width - S(6), r.height), valueText, 11, Ink, TextAnchor.MiddleRight);
        }

        void DrawCrosshair()
        {
            float cx = Screen.width * 0.5f;
            float cy = Screen.height * 0.5f;
            bool active = Game.Interactor != null && Game.Interactor.Target != null;
            Color c = active ? Moss : new Color(1f, 1f, 1f, 0.55f);
            Panel(new Rect(cx - S(1.5f), cy - S(1.5f), S(3f), S(3f)), c);
            float gap = active ? S(9f) : S(7f);
            Panel(new Rect(cx - gap, cy - S(0.5f), S(5f), S(1f)), c);
            Panel(new Rect(cx + gap - S(5f), cy - S(0.5f), S(5f), S(1f)), c);
            Panel(new Rect(cx - S(0.5f), cy - gap, S(1f), S(5f)), c);
            Panel(new Rect(cx - S(0.5f), cy + gap - S(5f), S(1f), S(5f)), c);
        }

        void DrawCompass()
        {
            if (Game.Player == null) return;
            float w = 520f;
            float x = Screen.width * 0.5f - S(w) * 0.5f;
            Rect strip = new Rect(x, S(16f), S(w), S(30f));
            Panel(strip, PanelBg);
            Frame(strip, PanelEdge);

            float heading = Mathf.Repeat(Game.Player.Yaw, 360f);
            float halfFov = 62f;

            for (int a = 0; a < 360; a += 15)
            {
                float delta = Mathf.DeltaAngle(heading, a);
                if (Mathf.Abs(delta) > halfFov) continue;
                float px = strip.x + strip.width * (0.5f + delta / (halfFov * 2f));
                bool cardinal = a % 90 == 0;
                float h = cardinal ? S(10f) : S(5f);
                Panel(new Rect(px, strip.y + S(6f), S(1f), h), cardinal ? Ink : InkDim);

                if (cardinal)
                {
                    string label = a == 0 ? "N" : a == 90 ? "E" : a == 180 ? "S" : "W";
                    Text(new Rect(px - S(20f), strip.y + S(14f), S(40f), S(14f)), label, 11,
                        a == 0 ? Moss : Ink, TextAnchor.MiddleCenter);
                }
            }

            if (Game.World != null)
            {
                MarkSite(strip, heading, halfFov, Game.World.Field.Camp, "C", Warn);
                MarkSite(strip, heading, halfFov, Game.World.SignalPos, "F", new Color(0.95f, 0.72f, 0.35f));
                MarkSite(strip, heading, halfFov, Game.World.CrossingPos, "X", new Color(0.62f, 0.75f, 0.85f));
                MarkSite(strip, heading, halfFov, Game.World.CairnPos, "K", new Color(0.80f, 0.80f, 0.62f));
            }

            Panel(new Rect(strip.center.x - S(0.5f), strip.yMax - S(4f), S(1f), S(4f)), Moss);
        }

        void MarkSite(Rect strip, float heading, float halfFov, Vector3 site, string label, Color c)
        {
            if (Game.Player == null) return;
            Vector3 d = site - Game.Player.transform.position;
            if (new Vector2(d.x, d.z).magnitude < 3f) return;

            float bearing = Mathf.Repeat(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 360f);
            float delta = Mathf.DeltaAngle(heading, bearing);
            if (Mathf.Abs(delta) > halfFov) return;

            float px = strip.x + strip.width * (0.5f + delta / (halfFov * 2f));
            Panel(new Rect(px - S(1f), strip.y + S(2f), S(2f), S(26f)), new Color(c.r, c.g, c.b, 0.55f));
            Text(new Rect(px - S(10f), strip.yMax - S(15f), S(20f), S(13f)), label, 10, c, TextAnchor.MiddleCenter);
        }

        void DrawClock()
        {
            if (Game.Sky == null) return;
            Rect box = R(24f, 18f, 250f, 76f);
            Panel(box, PanelBg);
            Frame(box, PanelEdge);

            Text(new Rect(box.x + S(12f), box.y + S(8f), S(120f), S(22f)), Game.Sky.ClockText, 20, Ink, TextAnchor.MiddleLeft);
            Text(new Rect(box.x + S(80f), box.y + S(10f), S(150f), S(18f)), "Day " + Game.Sky.Day, 12, InkDim, TextAnchor.MiddleLeft);
            Text(new Rect(box.x + S(12f), box.y + S(30f), S(150f), S(18f)), Game.Sky.WeatherText, 12, Ink, TextAnchor.MiddleLeft);

            string temp = Mathf.RoundToInt(Game.Sky.Temperature) + " C";
            Color tempCol = Game.Sky.Temperature < 4f ? Danger : (Game.Sky.Temperature < 10f ? Warn : Ink);
            Text(new Rect(box.x + S(12f), box.y + S(48f), S(120f), S(18f)), temp, 12, tempCol, TextAnchor.MiddleLeft);

            if (Game.Vitals != null && Game.Vitals.Wetness > 0.15f)
                Text(new Rect(box.x + S(90f), box.y + S(48f), S(150f), S(18f)),
                    "wet " + Mathf.RoundToInt(Game.Vitals.Wetness * 100f) + "%", 12,
                    new Color(0.55f, 0.72f, 0.85f), TextAnchor.MiddleLeft);

            if (Game.Vitals != null && Game.Vitals.Sick)
                Text(new Rect(box.x + S(170f), box.y + S(30f), S(70f), S(18f)), "FEVER", 12, Danger, TextAnchor.MiddleLeft);

            // wind needle: points at where the wind comes from
            Vector2 pivot = new Vector2(box.xMax - S(34f), box.y + S(30f));
            Panel(new Rect(pivot.x - S(16f), pivot.y - S(16f), S(32f), S(32f)), new Color(0f, 0f, 0f, 0.28f));
            Matrix4x4 old = GUI.matrix;
            GUIUtility.RotateAroundPivot(Game.Sky.WindDirection, pivot);
            Panel(new Rect(pivot.x - S(1f), pivot.y - S(14f), S(2f), S(14f)), Ink);
            Panel(new Rect(pivot.x - S(3f), pivot.y - S(15f), S(6f), S(4f)), Warn);
            GUI.matrix = old;

            Text(new Rect(box.xMax - S(70f), box.y + S(50f), S(64f), S(16f)),
                WindName(Game.Sky.WindDirection) + " " + Mathf.RoundToInt(Game.Sky.Wind * 40f) + " km/h",
                10, InkDim, TextAnchor.MiddleCenter);
        }

        void DrawVitals()
        {
            if (Game.Vitals == null) return;
            PlayerVitals v = Game.Vitals;

            float x = 24f;
            float y = Screen.height / scale - 176f;
            float w = 205f;

            Bar(R(x, y, w, 12f), v.Health / 100f, new Color(0.78f, 0.30f, 0.28f), "HEALTH", Mathf.RoundToInt(v.Health).ToString());
            Bar(R(x, y + 22f, w, 12f), v.Stamina / 100f, new Color(0.80f, 0.70f, 0.30f), "STAMINA", Mathf.RoundToInt(v.Stamina).ToString());
            Bar(R(x, y + 44f, w, 12f), v.Energy01, new Color(0.72f, 0.55f, 0.32f), "ENERGY", Mathf.RoundToInt(v.Energy) + " kcal");
            Bar(R(x, y + 66f, w, 12f), v.Water01, new Color(0.36f, 0.58f, 0.74f), "WATER", v.Water.ToString("0.0") + " L");

            float core01 = Mathf.InverseLerp(34f, 40f, v.CoreTemp);
            Color coreCol = v.CoreTemp < 35f ? new Color(0.45f, 0.68f, 0.90f)
                          : (v.CoreTemp > 38.2f ? Danger : new Color(0.86f, 0.52f, 0.36f));
            Bar(R(x, y + 88f, w, 12f), core01, coreCol, "CORE", v.CoreTemp.ToString("0.0") + " C");

            Bar(R(x, y + 110f, w, 12f), v.Fatigue / 100f, new Color(0.55f, 0.52f, 0.68f), "FATIGUE", Mathf.RoundToInt(v.Fatigue).ToString());

            string cond = v.Condition;
            if (!string.IsNullOrEmpty(cond))
                Text(R(x, y - 44f, 340f, 18f), cond, 12, Danger, TextAnchor.MiddleLeft);

            if (v.Sheltered)
                Text(R(x, y - 66f, 340f, 18f), "SHELTERED", 12, new Color(0.55f, 0.80f, 0.62f), TextAnchor.MiddleLeft);

            if (Game.Inv != null)
                Text(R(x, y - 22f, 420f, 18f),
                    "Load " + Game.Inv.Weight.ToString("0.0") + " / " + Game.Inv.MaxWeight.ToString("0") + " kg"
                    + "   -   " + Mathf.RoundToInt(v.MetabolicRate) + " kcal/h",
                    11, Game.Inv.Load > 0.85f ? Warn : InkDim, TextAnchor.MiddleLeft);
        }

        static string WindName(float degrees)
        {
            string[] names = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
            int idx = Mathf.RoundToInt(Mathf.Repeat(degrees, 360f) / 45f) % 8;
            return names[idx];
        }

        void DrawHotbar()
        {
            if (Game.Inv == null) return;
            float slot = 62f;
            float total = slot * 9f;
            float x = Screen.width * 0.5f - S(total) * 0.5f;
            float y = Screen.height - S(96f);

            for (int i = 0; i < 9; i++)
            {
                Rect r = new Rect(x + S(slot * i), y, S(slot - 6f), S(slot - 6f));
                bool selected = i == Game.Inv.Selected;
                Panel(r, selected ? new Color(0.10f, 0.14f, 0.09f, 0.82f) : PanelBg);
                Frame(r, selected ? Moss : PanelEdge);

                if (i < Game.Inv.Slots.Count)
                {
                    Slot s = Game.Inv.Slots[i];
                    ItemDef def = Items.Get(s.Id);
                    if (def != null)
                    {
                        Panel(new Rect(r.x + S(8f), r.y + S(8f), S(12f), S(12f)), def.Tint);
                        Text(new Rect(r.x + S(2f), r.y + S(16f), r.width - S(6f), S(18f)),
                            ShortName(def.Name), 11, Ink, TextAnchor.MiddleCenter);
                        Text(new Rect(r.x + S(2f), r.yMax - S(20f), r.width - S(6f), S(16f)),
                            s.Count > 1 ? "x" + s.Count : string.Empty, 11, InkDim, TextAnchor.MiddleCenter);

                        if (s.Spoiled)
                        {
                            Panel(new Rect(r.xMax - S(12f), r.y + S(4f), S(8f), S(8f)), Danger);
                            Text(new Rect(r.x + S(2f), r.yMax - S(36f), r.width - S(6f), S(14f)),
                                "spoiled", 9, Danger, TextAnchor.MiddleCenter);
                        }
                    }
                }

                Text(new Rect(r.x + S(4f), r.y + S(1f), S(16f), S(14f)), (i + 1).ToString(), 10,
                    new Color(1f, 1f, 1f, 0.35f), TextAnchor.MiddleLeft);
            }

            ItemDef sel = Game.Inv.SelectedDef;
            if (sel != null)
            {
                Text(new Rect(Screen.width * 0.5f - S(400f), y - S(26f), S(800f), S(20f)),
                    sel.Name + "  -  " + sel.Note, 12, InkDim, TextAnchor.MiddleCenter);
            }
        }

        static string ShortName(string name)
        {
            if (name.Length <= 11) return name;
            int cut = name.LastIndexOf(' ');
            if (cut > 4) return name.Substring(0, cut);
            return name.Substring(0, 11);
        }

        void DrawItemNote()
        {
            if (Game.Inv == null) return;
            ItemDef def = Game.Inv.SelectedDef;
            if (def == null) return;

            Slot slot = Game.Inv.SelectedSlot;
            string line = def.Name + "  -  " + def.Note;
            if (slot != null && slot.Spoiled) line = def.Name + "  -  SPOILED. Do not eat this.";
            Text(new Rect(S(0f), Screen.height / scale - S(52f), Screen.width / scale, S(18f)),
                line, 11, slot != null && slot.Spoiled ? Danger : InkDim, TextAnchor.MiddleCenter);
        }

        void DrawPrompt()
        {
            if (Game.Interactor == null) return;

            if (Game.Interactor.Fishing)
            {
                float p = 1f - Mathf.Clamp01(Game.Interactor.FishTimer / 2.6f);
                Rect r = R(Screen.width / scale * 0.5f - 110f, Screen.height / scale * 0.5f + 60f, 220f, 10f);
                Panel(r, new Color(0f, 0f, 0f, 0.55f));
                Panel(new Rect(r.x, r.y, r.width * p, r.height), Moss);
                Frame(r, PanelEdge);
                Text(new Rect(r.x - S(40f), r.y - S(22f), r.width + S(80f), S(18f)),
                    "HOLD STILL", 11, InkDim, TextAnchor.MiddleCenter);
                return;
            }

            string prompt = Game.Interactor.Prompt;
            if (string.IsNullOrEmpty(prompt)) return;

            float w = 560f;
            Rect box = R(Screen.width / scale * 0.5f - w * 0.5f, Screen.height / scale - 176f, w, 34f);
            Panel(box, PanelBg);
            Frame(box, PanelEdge);
            Text(new Rect(box.x + S(12f), box.y, S(24f), box.height), "E", 15, Moss, TextAnchor.MiddleCenter);
            Text(new Rect(box.x + S(38f), box.y, box.width - S(50f), box.height), prompt, 13, Ink, TextAnchor.MiddleLeft);
        }

        void DrawNotes()
        {
            float x = Screen.width / scale - 380f;
            float y = 120f;
            for (int i = 0; i < notes.Count; i++)
            {
                float age = noteAges[i];
                float alpha = age > 4.5f ? Mathf.Clamp01((6f - age) / 1.5f) : 1f;
                Rect r = R(x, y + i * 34f, 356f, 28f);
                Panel(r, new Color(PanelBg.r, PanelBg.g, PanelBg.b, PanelBg.a * alpha));
                Frame(r, new Color(PanelEdge.r, PanelEdge.g, PanelEdge.b, PanelEdge.a * alpha));
                Text(new Rect(r.x + S(10f), r.y, r.width - S(20f), r.height),
                    notes[i], 12, new Color(Ink.r, Ink.g, Ink.b, alpha), TextAnchor.MiddleLeft);
            }
        }

        void Overlay(float alpha)
        {
            Panel(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.01f, 0.02f, 0.02f, alpha));
        }

        void DrawJournal()
        {
            Overlay(0.72f);
            Rect box = R(Screen.width / scale * 0.5f - 470f, 90f, 940f, 720f);
            Panel(box, new Color(0.055f, 0.06f, 0.055f, 0.97f));
            Frame(box, PanelEdge);

            Text(new Rect(box.x + S(28f), box.y + S(18f), S(600f), S(34f)), "FIELD JOURNAL", 24, Ink, TextAnchor.MiddleLeft);
            Text(new Rect(box.x + S(28f), box.y + S(52f), S(600f), S(20f)),
                "Day " + Game.Sky.Day + "   " + Game.Sky.ClockText + "   " + Game.Sky.WeatherText, 12, InkDim, TextAnchor.MiddleLeft);

            Panel(new Rect(box.x + S(470f), box.y + S(24f), S(1f), box.height - S(120f)), PanelEdge);

            Text(new Rect(box.x + S(28f), box.y + S(96f), S(400f), S(22f)), "THE VOW", 14, Moss, TextAnchor.MiddleLeft);
            List<string> objectives = Game.Quests.ObjectiveLines();
            for (int i = 0; i < objectives.Count; i++)
                Text(new Rect(box.x + S(28f), box.y + S(126f + i * 26f), S(420f), S(22f)), objectives[i], 13, Ink, TextAnchor.MiddleLeft);

            Text(new Rect(box.x + S(500f), box.y + S(96f), S(400f), S(22f)),
                "SPECIES  " + Game.Quests.SpeciesCount + " / " + Quests.SpeciesTarget, 14, Moss, TextAnchor.MiddleLeft);

            List<string> entries = Game.Quests.JournalEntries();
            if (entries.Count == 0)
                Text(new Rect(box.x + S(500f), box.y + S(126f), S(400f), S(22f)),
                    "Nothing written yet. Look closely at what grows here.", 12, InkDim, TextAnchor.MiddleLeft);

            for (int i = 0; i < entries.Count && i < 12; i++)
                Text(new Rect(box.x + S(500f), box.y + S(126f + i * 34f), S(410f), S(30f)), entries[i], 11, Ink, TextAnchor.MiddleLeft);

            string controls =
                "WASD move   Shift run   Ctrl crouch   E use   Q eat/drink   F torch   R fish   Z sleep\n" +
                "1-9 / wheel hotbar   Q eat or drink   G drop   Tab journal   C crafting   F5 save   F9 load   Esc pause";
            Text(new Rect(box.x + S(28f), box.yMax - S(64f), box.width - S(56f), S(48f)), controls, 12, InkDim, TextAnchor.MiddleLeft);

            Text(new Rect(box.x + S(28f), box.yMax - S(28f), box.width - S(56f), S(20f)),
                "Tab closes the journal", 11, new Color(1f, 1f, 1f, 0.35f), TextAnchor.MiddleLeft);
        }

        void DrawCraft()
        {
            Overlay(0.72f);
            Rect box = R(Screen.width / scale * 0.5f - 330f, 150f, 660f, 560f);
            Panel(box, new Color(0.055f, 0.06f, 0.055f, 0.97f));
            Frame(box, PanelEdge);

            Text(new Rect(box.x + S(24f), box.y + S(16f), S(400f), S(30f)), "CRAFTING", 22, Ink, TextAnchor.MiddleLeft);
            Text(new Rect(box.x + S(24f), box.y + S(46f), S(600f), S(20f)),
                "What you can make from what you carry.", 12, InkDim, TextAnchor.MiddleLeft);

            for (int i = 0; i < Recipes.All.Count; i++)
            {
                Recipe r = Recipes.All[i];
                float y = box.y + S(84f + i * 74f);

                Panel(new Rect(box.x + S(20f), y, box.width - S(40f), S(62f)), new Color(0f, 0f, 0f, 0.28f));
                Text(new Rect(box.x + S(32f), y + S(6f), S(320f), S(22f)),
                    Items.NameOf(r.Result) + (r.Count > 1 ? "  x" + r.Count : string.Empty), 14, Ink, TextAnchor.MiddleLeft);

                string need = string.Empty;
                for (int k = 0; k < r.Need.Length; k++)
                {
                    int have = Game.Inv.Count(r.Need[k]);
                    need += (k > 0 ? "   " : string.Empty) + Items.NameOf(r.Need[k]) + " " + have + "/" + r.Amount[k];
                }
                Text(new Rect(box.x + S(32f), y + S(30f), S(420f), S(20f)), need, 11, InkDim, TextAnchor.MiddleLeft);

                bool can = Inventory.CanCraft(r);
                if (GUI.Button(new Rect(box.x + box.width - S(140f), y + S(14f), S(104f), S(34f)), "Craft", buttonStyle))
                {
                    if (can) Inventory.Craft(r);
                    else if (Game.Director != null) Game.Director.Notify("Missing materials.");
                }
            }

            Text(new Rect(box.x + S(24f), box.yMax - S(32f), box.width - S(48f), S(20f)),
                "C closes  -  fire cooks trout and boils water", 11, new Color(1f, 1f, 1f, 0.35f), TextAnchor.MiddleLeft);
        }

        void DrawPause()
        {
            Overlay(0.78f);
            Rect box = R(Screen.width / scale * 0.5f - 240f, 240f, 480f, 480f);
            Panel(box, new Color(0.055f, 0.06f, 0.055f, 0.97f));
            Frame(box, PanelEdge);

            Text(new Rect(box.x, box.y + S(24f), box.width, S(34f)), Game.Title, 24, Ink, TextAnchor.MiddleCenter);
            Text(new Rect(box.x, box.y + S(58f), box.width, S(22f)), Game.Subtitle, 13, InkDim, TextAnchor.MiddleCenter);

            float bw = 240f;
            float bx = box.x + box.width * 0.5f - S(bw) * 0.5f;
            float by = box.y + S(110f);

            if (GUI.Button(new Rect(bx, by, S(bw), S(40f)), "Resume", buttonStyle)) page = Page.None;
            if (GUI.Button(new Rect(bx, by + S(52f), S(bw), S(40f)), "Save", buttonStyle)) SaveSystem.Save();
            if (GUI.Button(new Rect(bx, by + S(104f), S(bw), S(40f)), "Load", buttonStyle)) SaveSystem.Load();
            if (GUI.Button(new Rect(bx, by + S(156f), S(bw), S(40f)), "Save and quit", buttonStyle))
            {
                SaveSystem.Save();
                Application.Quit();
            }

            float sens = Game.Player != null ? Game.Player.MouseSensitivity : 2f;
            Text(new Rect(bx, by + S(212f), S(110f), S(28f)), "Sensitivity", 12, InkDim, TextAnchor.MiddleLeft);
            if (GUI.Button(new Rect(bx + S(120f), by + S(212f), S(34f), S(26f)), "-", buttonStyle) && Game.Player != null)
                Game.Player.MouseSensitivity = Mathf.Clamp(sens - 0.2f, 0.4f, 6f);
            Text(new Rect(bx + S(160f), by + S(212f), S(50f), S(26f)), sens.ToString("0.0"), 12, Ink, TextAnchor.MiddleCenter);
            if (GUI.Button(new Rect(bx + S(212f), by + S(212f), S(34f), S(26f)), "+", buttonStyle) && Game.Player != null)
                Game.Player.MouseSensitivity = Mathf.Clamp(sens + 0.2f, 0.4f, 6f);

            Text(new Rect(box.x + S(20f), box.yMax - S(64f), box.width - S(40f), S(50f)),
                "W A S D walk   Shift run   Ctrl crouch   E use   Q eat/drink\nG drop   F torch   R fish   Z sleep   Tab journal   C crafting",
                11, InkDim, TextAnchor.MiddleCenter);
        }

        void DrawDeath()
        {
            Overlay(0.80f);
            Text(new Rect(0f, Screen.height * 0.36f, Screen.width, S(48f)), "THE VALLEY KEEPS YOU", 30, Danger, TextAnchor.MiddleCenter);
            Text(new Rect(0f, Screen.height * 0.36f + S(52f), Screen.width, S(28f)),
                "Cause: " + Game.Director.LastCause, 15, Ink, TextAnchor.MiddleCenter);
            Text(new Rect(0f, Screen.height * 0.36f + S(92f), Screen.width, S(28f)),
                "Press R to wake at camp, colder and wiser.", 13, InkDim, TextAnchor.MiddleCenter);
        }

        void DrawVowKept()
        {
            Overlay(0.82f);
            Text(new Rect(0f, Screen.height * 0.30f, Screen.width, S(52f)), "THE VOW IS KEPT", 34, Moss, TextAnchor.MiddleCenter);
            Text(new Rect(0f, Screen.height * 0.30f + S(60f), Screen.width, S(30f)),
                "Fire on the ridge, a dry crossing, five names known, a marker standing.",
                15, Ink, TextAnchor.MiddleCenter);
            Text(new Rect(0f, Screen.height * 0.30f + S(104f), Screen.width, S(30f)),
                "Day " + Game.Sky.Day + "  -  " + Game.Quests.SpeciesCount + " species entered  -  " +
                Game.Inv.Weight.ToString("0.0") + " kg carried", 13, InkDim, TextAnchor.MiddleCenter);
            Text(new Rect(0f, Screen.height * 0.30f + S(150f), Screen.width, S(30f)),
                "Esc to keep walking", 12, new Color(1f, 1f, 1f, 0.45f), TextAnchor.MiddleCenter);
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Sahara
{
    /// Title screen, character choice, saved worlds, settings and the pause menu.
    /// The backdrop is the real base; the six mascots pose in front of it.
    public class MainMenu : MonoBehaviour
    {
        public enum Page { Home, Worlds, NewWorld, Characters, Settings, Controls, Multiplayer, Pause }

        static readonly Color Dark = new(0.20f, 0.165f, 0.18f), DarkHover = new(0.33f, 0.27f, 0.28f), Edge = new(0.11f, 0.09f, 0.10f), Gold = new(1f, 0.74f, 0.14f), GoldHover = new(1f, 0.83f, 0.35f),
            GoldEdge = new(0.80f, 0.47f, 0.05f), Ink = new(0.17f, 0.13f, 0.14f), Off = new(0.30f, 0.27f, 0.28f), OffText = new(0.58f, 0.54f, 0.54f);

        class Button { public RectTransform Area; public Image Face; public Color Normal, Hover; public Action Click; public float Grow; }

        public bool Open { get; private set; }
        public Page Current { get; private set; }
        public int ClosedFrame { get; private set; } = -1;
        public string Typed { get; private set; } = "";

        SaharaGame game;
        Camera cam;
        Canvas canvas;
        RectTransform root, page;
        readonly List<Button> buttons = new();
        readonly Dictionary<string, Sprite> icons = new();
        readonly Mascot[] cast = new Mascot[6];
        readonly Vector3[] places = new Vector3[6];
        // Portraits for the choice at the bottom
        readonly Mascot[] sitters = new Mascot[6];
        readonly Camera[] lenses = new Camera[6];
        readonly List<RenderTexture> pictures = new();
        Transform set, studio, blimp;
        World pending;
        Text nameField;
        Vector3 eye;
        string asking;                  // world whose deletion needs a second click
        int focus = -1, sheet, nextPicture, openedFrame = -1;
        float view = 24;
        Vector2 lastMouse;
        Page before;

        const float Distance = 13;
        static readonly float[] tall = { 1.8f, 1.65f, 2.2f, 1.45f, 1.8f, 2.0f };

        public void Build(SaharaGame g)
        {
            game = g; cam = Camera.main;
            canvas = Hud.Screen(gameObject, 10);
            root = (RectTransform)transform;
            Backdrop();
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            Open = true;
            Show(Net.Farewell != null ? Page.Multiplayer : Page.Home);
        }

        // ---------- the scene behind the buttons ----------

        void Backdrop()
        {
            set = Kit.Group(transform.parent, "Title scene", Vector3.zero);
            var centre = new Vector3(-6.5f, 0, -18.5f);
            float ground = SandField.NaturalHeight(centre.x, centre.z);
            eye = new Vector3(centre.x, ground + 1.75f, centre.z - Distance);
            // Sideways, back, turn
            var spots = new[] { new Vector3(-1.3f, 0, 0), new(-0.05f, 0.2f, 0), new(1.05f, 0, 0), new(2.15f, -0.3f, 0), new(3.4f, 0.4f, 0), new(4.35f, 1.9f, 0) };
            for (int i = 0; i < 6; i++)
            {
                var p = centre + new Vector3(spots[i].x, 0, spots[i].y);
                p.y = SandField.NaturalHeight(p.x, p.z);
                places[i] = p;
                cast[i] = MakeMascot(set, i, p);
            }
            Vector3 At(float x, float z, float up = 0) => new(eye.x + x, SandField.NaturalHeight(eye.x + x, eye.z + z) + up, eye.z + z);
            Kit.Model(set, "Cast/Flag", At(0.75f, 20), new(0, 8, 0), 1.0f);
            Kit.Model(set, "Cast/Watchtower", At(-13.5f, 62), new(0, 24, 0), 1.5f);
            Kit.Model(set, "Cast/Fence", At(3.9f, 9.2f, -0.35f), new(0, 14, 0), 0.8f);
            blimp = Kit.Model(set, "Cast/Blimp", At(0, 70, 14), new(0, 0, 0), 1.5f);
        }

        static Mascot MakeMascot(Transform parent, int i, Vector3 at)
        {
            var m = Kit.Group(parent, Mascots.All[i].Name, at, 180).gameObject.AddComponent<Mascot>();
            m.Build(Mascots.All[i]);
            m.Strike(Mascots.All[i].Pose);
            return m;
        }

        /// Six little stages far above the desert, one camera each.
        void OpenStudio()
        {
            if (studio) return;
            studio = Kit.Group(transform.parent, "Portrait studio", new(0, 600, 0));
            var sun = RenderSettings.sun ? RenderSettings.sun.transform.forward : Vector3.forward;
            sun.y = 0; sun = Quaternion.Euler(0, 25, 0) * sun.normalized;
            for (int i = 0; i < 6; i++)
            {
                var spot = Kit.Group(studio, "Portrait " + i, new(i * 20, 0, 0));
                sitters[i] = MakeMascot(spot, i, Vector3.zero);
                sitters[i].transform.localRotation = Quaternion.LookRotation(-sun) * Quaternion.Euler(0, -12, 0);
                foreach (var t in spot.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = UpgradeMenu.StageLayer;
                var c = lenses[i] = new GameObject("Portrait camera").AddComponent<Camera>();
                c.transform.SetParent(spot, false);
                float top = i == 1 ? 1.62f : i == 2 ? 2.15f : i == 3 ? 1.12f : 1.8f;
                c.transform.localPosition = -sun * 7 + Vector3.up * (top * 0.5f + 0.3f);
                c.transform.LookAt(spot.position + Vector3.up * top * 0.5f);
                c.enabled = false; c.fieldOfView = Mathf.Max(14, top * 9.4f); c.nearClipPlane = 1; c.farClipPlane = 15;
                c.cullingMask = 1 << UpgradeMenu.StageLayer; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.clear; c.allowHDR = false;
                var extra = c.GetUniversalAdditionalCameraData(); extra.renderShadows = false; extra.renderPostProcessing = false;
                var rt = new RenderTexture(330, 300, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                c.targetTexture = rt; pictures.Add(rt);
            }
        }

        void CloseStudio()
        {
            if (!studio) return;
            studio.gameObject.SetActive(false); Destroy(studio.gameObject); studio = null;
            foreach (var c in lenses) if (c) c.targetTexture = null;
            foreach (var r in pictures) r.Release();
            pictures.Clear();
        }

        void OnDestroy()
        {
            foreach (var r in pictures) r.Release();
            if (Keyboard.current != null) Keyboard.current.onTextInput -= Type;
        }

        // ---------- pages ----------

        public void Show(Page p)
        {
            Current = p; focus = -1; buttons.Clear(); asking = null;
            if (page) { page.gameObject.SetActive(false); Destroy(page.gameObject); }
            page = UpgradeMenu.Rect(p.ToString(), root);
            page.anchorMin = page.anchorMax = page.pivot = Vector2.one * 0.5f; page.sizeDelta = new(1920, 1080);
            if (Keyboard.current != null) Keyboard.current.onTextInput -= Type;
            if (p == Page.Characters) OpenStudio(); else CloseStudio();
            switch (p)
            {
                case Page.Home: HomePage(); break;
                case Page.Worlds: WorldsPage(); break;
                case Page.NewWorld: NewWorldPage(); break;
                case Page.Characters: CharactersPage(); break;
                case Page.Settings: SettingsPage(); break;
                case Page.Controls: ControlsPage(); break;
                case Page.Multiplayer: MultiplayerPage(); break;
                case Page.Pause: PausePage(); break;
            }
            PlaceCast();
        }

        void Logo(float x, float y, float w)
        {
            var r = UpgradeMenu.Rect("Logo", page);
            r.anchorMin = r.anchorMax = r.pivot = Vector2.zero; r.anchoredPosition = new(x, y);
            var tex = Resources.Load<Texture2D>("Menu/logo");
            r.sizeDelta = new(w, w * tex.height / tex.width);
            var i = r.gameObject.AddComponent<RawImage>(); i.texture = tex; i.raycastTarget = false;
        }

        void HomePage()
        {
            share = false;
            var worlds = Worlds.List();
            Logo(22, 712, 830);
            Big("Singleplayer", "play", new(70, 575), new(418, 102), () => { if (Worlds.List().Count > 0) Show(Page.Worlds); else Create("Meine Sahara"); }, true);
            Big("Multiplayer", "globe", new(74, 484), new(402, 74), () => Show(Page.Multiplayer));
            Big("Fortsetzen", "again", new(74, 398), new(400, 74), worlds.Count > 0 ? () => { pending = worlds[0]; Play(); } : null);
            Big("Welt erstellen", "plus", new(74, 312), new(398, 74), () => Show(Page.NewWorld));
            Big("Einstellungen", "gear", new(80, 220), new(378, 68), () => Show(Page.Settings));
            Big("Beenden", "exit", new(80, 140), new(372, 68), Quit);
            var hello = Plate(new(1514, 962), new(372, 86), Dark, Edge);
            UpgradeMenu.Icon(hello, Icon("horn"), new(18, 14), 58, Gold);
            UpgradeMenu.Title(hello, "Willkommen bei\nVacuum the Sahara!", 23, Palette.Cream, TextAnchor.MiddleLeft, new(100, 6), new(262, 74));
            UpgradeMenu.Title(page, "v0.1.0", 22, Palette.Cream, TextAnchor.MiddleLeft, new(24, 10), new(200, 34)).gameObject.AddComponent<Outline>().effectColor = new(0, 0, 0, 0.35f);
        }

        void Create(string name) { pending = Worlds.Fresh(name); Show(Page.Characters); }

        void Header(string title, Action back)
        {
            Big("Zurück", "back", new(60, 960), new(250, 70), back);
            var t = UpgradeMenu.Title(page, title, 54, Palette.Cream, TextAnchor.MiddleCenter, new(380, 950), new(1160, 88));
            var o = t.gameObject.AddComponent<Outline>(); o.effectColor = Edge; o.effectDistance = new(4, -4);
        }

        void WorldsPage()
        {
            const int per = 5;
            Header(share ? "WELCHE WELT TEILST DU?" : "DEINE WELTEN", () => Show(share ? Page.Multiplayer : Page.Home));
            var all = Worlds.List();
            sheet = Mathf.Clamp(sheet, 0, Mathf.Max(0, (all.Count - 1) / per));
            for (int i = 0; i < per && sheet * per + i < all.Count; i++)
            {
                var w = all[sheet * per + i];
                float y = 800 - i * 118;
                var row = Add(Plate(new(420, y), new(900, 100), Dark, Edge), Dark, DarkHover, () => { pending = w; Show(Page.Characters); });
                UpgradeMenu.Title(row.Area, w.Name, 34, Palette.Cream, TextAnchor.MiddleLeft, new(30, 44), new(520, 48));
                Hud.Text(row.Area, $"{w.Percent:0.000} % sauber      {new DateTime(w.Played, DateTimeKind.Utc).ToLocalTime():dd.MM.yyyy  HH:mm}", 22, OffText, TextAnchor.MiddleLeft, new(30, 12), new(560, 32));
                UpgradeMenu.Title(row.Area, Upgrades.Short(w.Money), 36, Gold, TextAnchor.MiddleRight, new(580, 20), new(290, 60));
                var bin = Add(Plate(new(1340, y), new(asking == w.Id ? 230 : 100, 100), Dark, Edge), Dark, Palette.Red, null);
                var label = UpgradeMenu.Title(bin.Area, "X", 34, Palette.Cream, TextAnchor.MiddleCenter, new(6, 6), new(88, 88));
                bin.Click = () =>
                {
                    if (asking == w.Id) { Worlds.Delete(w.Id); if (Worlds.List().Count == 0) Show(Page.Home); else Show(Page.Worlds); return; }
                    asking = w.Id;
                    bin.Area.sizeDelta = new(250, 100); ((RectTransform)bin.Area.parent).sizeDelta = new(250, 108);
                    label.rectTransform.sizeDelta = new(238, 88); label.text = "Löschen?"; bin.Normal = Palette.Red;
                };
            }
            if (all.Count > per) Big($"Seite {sheet + 1}/{(all.Count - 1) / per + 1}", "again", new(420, 200), new(300, 74), () => { sheet = (sheet + 1) % ((all.Count - 1) / per + 1); Show(Page.Worlds); });
            Big("Welt erstellen", "plus", new(920, 194), new(400, 86), () => Show(Page.NewWorld), true);
        }

        void NewWorldPage()
        {
            Header("NEUE WELT", () => Show(share ? Page.Multiplayer : Page.Home));
            Typed = "";
            UpgradeMenu.Title(page, "Wie soll deine Wüste heißen?", 34, Palette.Cream, TextAnchor.MiddleCenter, new(560, 700), new(800, 60)).gameObject.AddComponent<Outline>().effectDistance = new(3, -3);
            var box = Plate(new(610, 580), new(700, 100), Palette.Cream, Edge);
            nameField = UpgradeMenu.Title(box, "", 42, Ink, TextAnchor.MiddleCenter, new(20, 8), new(660, 84));
            Big("Weiter", "play", new(760, 440), new(400, 100), () => Create(Typed.Trim() == "" ? "Meine Sahara" : Typed.Trim()), true);
            if (Keyboard.current != null) Keyboard.current.onTextInput += Type;
        }

        public void Type(char c)
        {
            if (Current == Page.Multiplayer) { TypeLine(c); return; }
            if (c == '\b') { if (Typed.Length > 0) Typed = Typed.Substring(0, Typed.Length - 1); }
            else if (!char.IsControl(c) && Typed.Length < 22) Typed += c;
        }

        void CharactersPage()
        {
            Header("WÄHLE DEINEN CHARAKTER", () => Show(Worlds.List().Count > 0 && pending.Saved ? Page.Worlds : Page.Home));
            int chosen = Options.Mascot;
            var who = Mascots.All[chosen];
            var info = Plate(new(1290, 520), new(540, 330), Dark, Edge);
            UpgradeMenu.Title(info, who.Name, 66, Color.Lerp(who.Skin, Color.white, 0.25f), TextAnchor.MiddleLeft, new(34, 222), new(480, 90));
            UpgradeMenu.Title(info, who.Mood, 28, Gold, TextAnchor.MiddleLeft, new(36, 182), new(470, 40));
            Hud.Text(info, who.Text, 30, Palette.Cream, TextAnchor.UpperLeft, new(36, 26), new(470, 146));
            Big("SPIELEN", "play", new(1290, 372), new(540, 124), Play, true);
            var world = Plate(new(90, 760), new(470, 90), Dark, Edge);
            Hud.Text(world, pending.Sand == null ? "Neue Welt" : "Gespeicherte Welt", 20, OffText, TextAnchor.MiddleLeft, new(24, 52), new(420, 28));
            UpgradeMenu.Title(world, pending.Name, 32, Palette.Cream, TextAnchor.MiddleLeft, new(24, 8), new(420, 46));

            const float w = 270, gap = 22;
            for (int i = 0; i < 6; i++)
            {
                int n = i; bool on = i == chosen;
                var c = on ? Gold : Dark;
                var b = Add(Plate(new((1920 - 6 * w - 5 * gap) / 2 + i * (w + gap), 48), new(w, 282), c, on ? GoldEdge : Edge), c, on ? GoldHover : DarkHover, () => Choose(n));
                var window = game.Hud.Box(b.Area, new(12, 62), new(w - 24, 208), Color.Lerp(Mascots.All[i].Skin, new Color(1, 0.86f, 0.66f), 0.72f));
                window.gameObject.AddComponent<Mask>();
                var pic = UpgradeMenu.Rect("Portrait", window); Kit.Stretch(pic);
                var raw = pic.gameObject.AddComponent<RawImage>(); raw.texture = pictures[i]; raw.raycastTarget = false;
                pic.offsetMin = new(8, 0); pic.offsetMax = new(-8, 0);
                UpgradeMenu.Title(b.Area, Mascots.All[i].Name, 30, on ? Ink : Palette.Cream, TextAnchor.MiddleCenter, new(8, 8), new(w - 16, 48));
            }
        }

        public void Choose(int i)
        {
            Options.Mascot = i;
            Show(Page.Characters);
            cast[i].Jump();
        }

        void SettingsPage()
        {
            Header("EINSTELLUNGEN", () => Show(before));
            float y = 800;
            void Row(string label, Func<string> value, Action less, Action more)
            {
                var r = Plate(new(460, y), new(1000, 92), Dark, Edge);
                UpgradeMenu.Title(r, label, 32, Palette.Cream, TextAnchor.MiddleLeft, new(34, 16), new(480, 60));
                var t = UpgradeMenu.Title(r, value(), 32, Gold, TextAnchor.MiddleCenter, new(620, 16), new(260, 60));
                void Arrow(string sign, float x, Action a) =>
                    UpgradeMenu.Title(Add(game.Hud.Box(r, new(x, 14), new(82, 64), Off), Off, GoldEdge, () => { a(); t.text = value(); }).Area, sign, 34, Palette.Cream, TextAnchor.MiddleCenter, new(4, 4), new(74, 58));
                Arrow("<", 530, less); Arrow(">", 896, more);
                y -= 106;
            }
            Row("Maus-Tempo", () => $"{Options.Mouse:0.0}", () => Options.Mouse -= 0.1f, () => Options.Mouse += 0.1f);
            Row("Sichtfeld", () => $"{Options.View:0}°", () => Options.View -= 5, () => Options.View += 5);
            Row("Lautstärke", () => $"{Options.Volume * 100:0} %", () => Options.Volume -= 0.1f, () => Options.Volume += 0.1f);
            Row("Musik", () => $"{Options.Music * 100:0} %", () => Options.Music -= 0.1f, () => Options.Music += 0.1f);
            void Turn() { Options.Behind = !Options.Behind; game.Player.Behind = Options.Behind; }
            Row("Kamera", () => Options.Behind ? "Von hinten" : "Ego", Turn, Turn);
            void Full() { full = !full; UnityEngine.Screen.fullScreen = full; }
            full = UnityEngine.Screen.fullScreen;
            Row("Vollbild", () => full ? "An" : "Aus", Full, Full);
            Big("Tastenbelegung", "keys", new(710, y - 6), new(500, 92), () => Show(Page.Controls), true);
        }
        bool full;

        // ---------- keys ----------

        int waiting = -1;               // the action that gets the next key pressed
        int boundFrame;

        void ControlsPage()
        {
            Header("TASTENBELEGUNG", () => Show(Page.Settings));
            waiting = -1;
            for (int i = 0; i < Keys.All.Length + 3; i++)
            {
                bool left = i % 2 == 0; float x = left ? 170 : 980, y = 822 - i / 2 * 98;
                var r = Plate(new(x, y), new(770, 82), Dark, Edge);
                bool own = i < Keys.All.Length;
                string label = own ? Keys.All[i].label : new[] { "Sand sammeln", "Platz im Inventar", "Menü" }[i - Keys.All.Length];
                UpgradeMenu.Title(r, label, 28, own ? Palette.Cream : OffText, TextAnchor.MiddleLeft, new(28, 12), new(430, 58));
                if (!own) { UpgradeMenu.Title(r, new[] { "LINKE MAUSTASTE", "1 - 5, MAUSRAD", "ESC" }[i - Keys.All.Length], 26, OffText, TextAnchor.MiddleCenter, new(470, 12), new(280, 58)); continue; }
                int n = i;
                var b = Add(game.Hud.Box(r, new(480, 11), new(260, 60), Off), Off, GoldEdge, null);
                var t = UpgradeMenu.Title(b.Area, Keys.Name((Act)i), 30, Gold, TextAnchor.MiddleCenter, new(8, 4), new(244, 52));
                b.Click = () => { if (waiting >= 0) Show(Page.Controls); else { waiting = n; boundFrame = Time.frameCount; t.text = "Taste drücken..."; t.color = Palette.Cream; b.Normal = b.Hover = Palette.Red; } };
            }
            Hud.Text(page, "Klick auf eine Taste und drück dann die neue. Ist sie schon vergeben, tauschen die beiden.", 24, Palette.Cream, TextAnchor.MiddleCenter, new(360, 176), new(1200, 40)).gameObject.AddComponent<Outline>().effectDistance = new(2, -2);
            Big("Standard wiederherstellen", "again", new(690, 80), new(540, 78), () => { Keys.Defaults(); Show(Page.Controls); });
        }

        /// Waits for the new key. True while nothing else may use the keyboard.
        bool Listening(Keyboard k)
        {
            if (Current != Page.Controls || waiting < 0 || k == null) return false;
            if (Time.frameCount == boundFrame) return true;
            foreach (var key in k.allKeys)
            {
                if (key == null || !key.wasPressedThisFrame) continue;
                if (key.keyCode == Key.Escape) { Show(Page.Controls); return true; }
                if (Keys.Bind((Act)waiting, key.keyCode)) { game.Sfx.Ui("buy", 0.5f); Show(Page.Controls); }
                else game.Sfx.Ui("deny");
                return true;
            }
            return false;
        }

        // ---------- multiplayer ----------

        bool share;                     // the next world is opened for friends
        int writing = 1;                // 0 the name, 1 the code
        string code = "";
        readonly Text[] lines = new Text[2];
        bool wasJoining; string shownTrouble;

        void MultiplayerPage()
        {
            var net = game.Net;
            share = false; wasJoining = net.Joining; shownTrouble = net.Trouble;
            Header("MULTIPLAYER", () => { net.Cancel(); Net.Farewell = null; Show(Page.Home); });
            if (Keyboard.current != null) Keyboard.current.onTextInput += Type;
            void Label(string s, float x, float y) { UpgradeMenu.Title(page, s, 30, Palette.Cream, TextAnchor.MiddleLeft, new(x, y), new(780, 46)).gameObject.AddComponent<Outline>().effectDistance = new(3, -3); }
            void Line(int i, Vector2 pos, Vector2 size)
            {
                var b = Add(Plate(pos, size, Palette.Cream, writing == i ? GoldEdge : Edge), Palette.Cream, Color.white, () => { writing = i; Show(Page.Multiplayer); });
                lines[i] = UpgradeMenu.Title(b.Area, "", i == 0 ? 34 : 76, Ink, i == 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter, new(22, 6), size - new Vector2(44, 12));
            }

            var back = new Color(Dark.r, Dark.g, Dark.b, 0.82f);
            Plate(new(110, 330), new(780, 575), back, new(0, 0, 0, 0)); Plate(new(960, 330), new(860, 575), back, new(0, 0, 0, 0));
            // Left: who you are, and your own game
            Label("Dein Name", 150, 842);
            Line(0, new(150, 756), new(700, 84));
            Big("Figur: " + Mascots.All[Options.Mascot].Name, "again", new(150, 650), new(700, 80), () => { Options.Mascot = (Options.Mascot + 1) % Mascots.All.Length; Show(Page.Multiplayer); });
            Label("Eigenes Spiel", 150, 560);
            Big("Spiel hosten", "play", new(150, 440), new(700, 110), net.Joining ? null : () => { share = true; if (Worlds.List().Count > 0) Show(Page.Worlds); else Create("Unsere Sahara"); }, !net.Joining);
            Hud.Text(page, "Deine Freunde helfen in deiner Welt. Du speicherst für alle, das Geld teilt ihr euch.", 24, Palette.Cream, TextAnchor.UpperLeft, new(154, 350), new(690, 76)).gameObject.AddComponent<Outline>().effectDistance = new(2, -2);

            // Right: somebody else's game
            Label("Code von deinem Freund", 1000, 842);
            Line(1, new(1000, 690), new(780, 150));
            Big(net.Joining ? "Abbrechen" : "Beitreten", net.Joining ? "exit" : "globe", new(1000, 560), new(780, 110), () => { if (net.Joining) { net.Cancel(); Show(Page.Multiplayer); } else Join(); }, !net.Joining);
            Hud.Text(page, $"Wer hostet, bekommt einen Code mit {Steam.CodeLength} Zeichen. Er steht auch im Pausenmenü. Den tippst du hier ein, oder du nimmst die Einladung in Steam an.", 24, Palette.Cream, TextAnchor.UpperLeft, new(1004, 400), new(770, 130)).gameObject.AddComponent<Outline>().effectDistance = new(2, -2);

            string news = net.Joining ? "Verbinde mit dem Host. Große Wüsten brauchen einen Moment..." : net.Trouble ?? Net.Farewell;
            if (news != null) Hud.Text(Plate(new(360, 78), new(1200, 82), net.Joining ? Dark : Palette.Red, Edge), news, 28, Palette.Cream, TextAnchor.MiddleCenter, new(20, 8), new(1160, 66));
        }

        void TypeLine(char c)
        {
            if (c == '\r' || c == '\n') { if (writing == 1 && !game.Net.Joining) Join(); return; }
            string s = writing == 0 ? Options.Nick : code;
            if (writing == 1 && c != '\b') { if (s.Length < Steam.CodeLength && c < 128 && char.IsLetterOrDigit(c)) code = s + char.ToUpperInvariant(c); return; }
            if (c == '\b') { if (s.Length > 0) s = s.Substring(0, s.Length - 1); }
            else if (!char.IsControl(c) && c != '<' && c != '>' && s.Length < 16) s += c;
            if (writing == 0) Options.Nick = s; else code = s;
        }

        void Join() { Net.Farewell = null; game.Net.Join(code); Show(Page.Multiplayer); }

        /// The code has arrived, or the game could not be opened.
        public void Refresh() { if (Open && Current == Page.Pause) Show(Page.Pause); }

        void Lobby()
        {
            if (Current != Page.Multiplayer) return;
            if (wasJoining != game.Net.Joining || shownTrouble != game.Net.Trouble) { Show(Page.Multiplayer); return; }
            var k = Keyboard.current;
            if (k != null && k.ctrlKey.isPressed && k.vKey.wasPressedThisFrame) foreach (char c in GUIUtility.systemCopyBuffer ?? "") TypeLine(c);
            if (k != null && k.tabKey.wasPressedThisFrame) { writing = 1 - writing; Show(Page.Multiplayer); return; }
            string blink = Time.time % 1 < 0.5f ? "|" : "";
            lines[0].text = Options.Nick == "" && writing != 0 ? Net.DefaultName : Options.Nick + (writing == 0 ? blink : "");
            lines[1].text = code + (writing == 1 && code.Length < Steam.CodeLength ? blink : "");
        }

        void PausePage()
        {
            var shade = UpgradeMenu.Rect("Shade", page); shade.anchorMin = shade.anchorMax = shade.pivot = Vector2.one * 0.5f; shade.sizeDelta = new(6000, 4000);
            var si = shade.gameObject.AddComponent<Image>(); si.color = new(0.10f, 0.06f, 0.08f, 0.62f); si.raycastTarget = false;
            Logo(610, 700, 700);
            Big("Weiterspielen", "play", new(740, 560), new(440, 102), Resume, true);
            Big("Einstellungen", "gear", new(750, 450), new(420, 78), () => { before = Page.Pause; Show(Page.Settings); });
            Big("Hauptmenü", "exit", new(750, 354), new(420, 78), game.BackToMenu);
            var net = game.Net;
            if (!net.Active) Big("Für Freunde öffnen", "globe", new(750, 258), new(420, 78), () => { if (net.Host()) { Time.timeScale = 1; AudioListener.pause = false; } Show(Page.Pause); });
            else
            {
                var names = new List<string>(); foreach (var f in net.Friends) names.Add(f.Name);
                var box = Plate(new(560, 226), new(800, 104), Dark, Edge);
                UpgradeMenu.Title(box, net.Hosting ? net.Code == null ? "Code wird geholt..." : "Code für Freunde:  " + net.Code : "Du hilfst in " + game.World.Name, 30, Gold, TextAnchor.MiddleCenter, new(20, 50), new(760, 46));
                Hud.Text(box, names.Count == 0 ? "Noch ist niemand da. Das Spiel läuft weiter, auch im Menü." : "Mit dabei: " + string.Join(", ", names), 23, Palette.Cream, TextAnchor.MiddleCenter, new(20, 10), new(760, 38));
                if (net.Code != null)
                {
                    string now = net.Code;
                    Big("Kopieren", "check", new(1380, 226), new(380, 104), () => { GUIUtility.systemCopyBuffer = now; game.Hud.Toast("Code copied!"); });
                    if (Steam.CanInvite) Big("Einladen", "globe", new(160, 226), new(380, 104), Steam.Invite);
                }
            }
            Hud.Text(page, net.Trouble ?? (net.Guest ? "Der Host speichert für alle, auch dein Werkzeug." : "Dein Spielstand wird automatisch gespeichert."), 24, Palette.Cream, TextAnchor.MiddleCenter, new(560, 176), new(800, 40));
        }

        // ---------- actions ----------

        public void Play()
        {
            if (pending.Saved)
            {
                var full = Worlds.Load(pending.Id);
                if (full == null) { Show(Page.Worlds); return; }       // both copies damaged: nothing to play
                pending = full;
            }
            bool open = share;
            Enter(pending);
            if (open && !game.Net.Host()) game.Hud.Toast("Steam is not running, so friends cannot join. You play alone for now.");
        }

        /// From the menu into a world.
        public void Enter(World w)
        {
            if (Keyboard.current != null) Keyboard.current.onTextInput -= Type;
            CloseStudio();
            set.gameObject.SetActive(false); Destroy(set.gameObject);
            game.Begin(w);
            Close();
        }

        public void Prepare(World w) => pending = w;

        public void Pause()
        {
            Open = true; openedFrame = Time.frameCount; before = Page.Pause; canvas.enabled = true;
            if (!game.Net.Active) { Time.timeScale = 0; AudioListener.pause = true; }       // the others play on
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            game.Save();
            Show(Page.Pause);
        }

        public void Resume()
        {
            Time.timeScale = 1; AudioListener.pause = false;
            Close();
        }

        void Close()
        {
            Open = false; ClosedFrame = Time.frameCount; canvas.enabled = false;
            if (!game.Player.TestMode) Cursor.lockState = CursorLockMode.Locked;
        }

        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ---------- every frame ----------

        void PlaceCast()
        {
            if (game.Playing || !set) return;
            bool alone = Current == Page.Characters;
            for (int i = 0; i < 6; i++)
            {
                cast[i].gameObject.SetActive(alone ? i == Options.Mascot : Current == Page.Home);
                cast[i].transform.position = alone ? places[1] : places[i];
            }
        }

        void Update()
        {
            if (!Open) return;
            Buttons();
            Lobby();
            if (!Open || game.Playing || !set) return;
            for (int i = 0; i < 6; i++) if (cast[i].gameObject.activeSelf) cast[i].Animate(Vector3.zero, 0, true, false, Vector3.zero, Tools.All[0], false);
            if (studio)
            {
                foreach (var s in sitters) s.Animate(Vector3.zero, 0, true, false, Vector3.zero, Tools.All[0], false);
                TakePictures(false);
            }
            if (nameField && Current == Page.NewWorld) nameField.text = Typed + (Time.time % 1 < 0.5f ? "|" : " ");
            blimp.position += Vector3.left * Time.deltaTime * 0.35f;
            float t = Time.time;
            bool alone = Current == Page.Characters;
            // The picture shows a bit more than twice the figure, with the feet just above the portraits.
            float high = Mathf.Max(3.5f, tall[Options.Mascot] * 2.15f);
            view = Mathf.Lerp(view, alone ? 2 * Mathf.Atan(high / 2 / Distance) * Mathf.Rad2Deg : 24, Time.deltaTime * 7);
            cam.fieldOfView = view;
            // On the character page the figure stands left of the text and above the portraits.
            var aim = alone ? places[1] + new Vector3(0, high * 0.125f, 0) : new Vector3(eye.x, eye.y + 0.35f, eye.z + Distance);
            var want = Quaternion.LookRotation(aim - eye) * Quaternion.Euler(Mathf.Sin(t * 0.31f) * 0.18f, Mathf.Sin(t * 0.23f) * 0.3f, 0);
            cam.transform.SetPositionAndRotation(eye, Time.frameCount < 5 ? want : Quaternion.Slerp(cam.transform.rotation, want, Time.deltaTime * 7));
        }

        /// One portrait per frame is enough, except when they must all be there at once.
        public void TakePictures(bool all)
        {
            if (!studio) return;
            for (int i = 0; i < 6; i++) if (all || i == nextPicture) lenses[i].Render();
            nextPicture = (nextPicture + 1) % 6;
        }

        void Buttons()
        {
            var m = Mouse.current; var k = Keyboard.current;
            var at = m != null ? m.position.ReadValue() : new Vector2(-1, -1);
            if ((at - lastMouse).sqrMagnitude > 1) focus = -1;
            lastMouse = at;
            Action act = null;
            if (Listening(k)) return;
            if (k != null && buttons.Count > 0)
            {
                if (k.downArrowKey.wasPressedThisFrame) focus = (focus + 1) % buttons.Count;
                if (k.upArrowKey.wasPressedThisFrame) focus = (Mathf.Max(focus, 0) + buttons.Count - 1) % buttons.Count;
            }
            for (int i = 0; i < buttons.Count; i++)
            {
                var b = buttons[i];
                bool over = b.Click != null && (focus == i || (focus < 0 && RectTransformUtility.RectangleContainsScreenPoint(b.Area, at, null)));
                b.Face.color = over ? b.Hover : b.Normal;
                if (over && b.Grow <= 0) game.Sfx.Ui("hover", 0.6f);
                b.Grow = Mathf.MoveTowards(b.Grow, over ? 1 : 0, Time.unscaledDeltaTime * 8);
                b.Area.parent.localScale = Vector3.one * (b.Area.parent.name == "Plate" ? 1 + 0.03f * b.Grow : 1);
                if (!over) continue;
                if (m != null && focus < 0 && m.leftButton.wasPressedThisFrame) act = b.Click;
                if (k != null && focus == i && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame)) act = b.Click;
            }
            if (act == null && k != null && Current == Page.NewWorld && k.enterKey.wasPressedThisFrame) act = () => Create(Typed.Trim() == "" ? "Meine Sahara" : Typed.Trim());
            if (act == null && k != null && k.escapeKey.wasPressedThisFrame && Current != Page.Home && Time.frameCount != openedFrame)
            {
                if (Current == Page.Pause) act = Resume;
                else if (Current == Page.Settings) act = () => Show(before);
                else if (Current == Page.Controls) act = () => Show(Page.Settings);
                else if (Current == Page.Multiplayer) act = () => { game.Net.Cancel(); Net.Farewell = null; Show(Page.Home); };
                else act = () => Show(share ? Page.Multiplayer : Page.Home);
            }
            if (act == null) return;
            game.Sfx.Ui("click");
            act();
        }

        /// The middle of a button on the screen, for the automated test.
        public Vector2 Middle(string label)
        {
            foreach (var b in buttons)
                foreach (var t in b.Area.GetComponentsInChildren<Text>())
                    if (t.text == label) return RectTransformUtility.WorldToScreenPoint(null, b.Area.TransformPoint(b.Area.rect.center));
            return new(-1, -1);
        }

        // ---------- small parts ----------

        /// A rounded plate with a darker edge below; returns the face.
        RectTransform Plate(Vector2 pos, Vector2 size, Color face, Color edge)
        {
            var o = UpgradeMenu.Rect("Plate", page);
            o.anchorMin = o.anchorMax = Vector2.zero; o.pivot = Vector2.one * 0.5f;
            o.sizeDelta = size + new Vector2(0, 8); o.anchoredPosition = pos + size / 2;
            game.Hud.Box(o, new(-3, -5), size + new Vector2(6, 9), edge);
            return game.Hud.Box(o, new(0, 4), size, face);
        }

        Button Add(RectTransform area, Color normal, Color hover, Action click)
        {
            var b = new Button { Area = area, Face = area.GetComponent<Image>(), Normal = normal, Hover = hover, Click = click };
            buttons.Add(b);
            return b;
        }

        void Big(string label, string icon, Vector2 pos, Vector2 size, Action click, bool gold = false)
        {
            if (label == "Einstellungen" && Current == Page.Home) before = Page.Home;
            var c = gold ? Gold : click == null ? Off : Dark;
            var b = Add(Plate(pos, size, c, gold ? GoldEdge : Edge), c, gold ? GoldHover : DarkHover, click);
            var ink = gold ? Ink : click == null ? OffText : Palette.Cream;
            float i = size.y * (gold ? 0.56f : 0.62f);
            UpgradeMenu.Icon(b.Area, Icon(icon), new(size.y * 0.42f, (size.y - i) / 2), i, ink);
            float x = size.y * 0.42f + i + size.y * 0.36f;
            UpgradeMenu.Title(b.Area, label, (int)(size.y * (gold ? 0.40f : 0.43f)), ink, TextAnchor.MiddleLeft, new(x, 4), new(size.x - x - 14, size.y - 8));
        }

        Sprite Icon(string id)
        {
            if (icons.TryGetValue(id, out var s)) return s;
            bool In(float x, float y)
            {
                float r = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x);
                switch (id)
                {
                    case "play": return x > -0.55f && Mathf.Abs(y) < (0.75f - x) * 0.6f;
                    case "globe": return (r < 0.92f && r > 0.76f) || (r < 0.85f && (Mathf.Abs(x) < 0.07f || Mathf.Abs(y) < 0.07f || Mathf.Abs(Mathf.Sqrt(x * x / 0.2f + y * y / 0.72f) - 1) < 0.14f || Mathf.Abs(Mathf.Abs(y) - 0.44f) < 0.06f));
                    case "again": return (r < 0.86f && r > 0.56f && !(a > 0.75f && a < 1.45f)) || (x > -0.02f && x < 0.46f && Mathf.Abs(y - 0.70f) < (0.46f - x) * 0.72f);
                    case "plus": return (Mathf.Abs(x) < 0.2f && Mathf.Abs(y) < 0.8f) || (Mathf.Abs(y) < 0.2f && Mathf.Abs(x) < 0.8f);
                    case "keys": return Mathf.Max(Mathf.Abs(x) - 0.92f, Mathf.Abs(y) - 0.62f) < 0 && !(Mathf.Max(Mathf.Abs(x) - 0.78f, Mathf.Abs(y) - 0.48f) < 0 && !((Mathf.Abs(y - 0.2f) < 0.13f && Mathf.Abs(Mathf.Repeat(x + 0.8f, 0.4f) - 0.2f) < 0.12f) || (Mathf.Abs(y + 0.22f) < 0.12f && Mathf.Abs(x) < 0.5f)));
                    case "gear": return r > 0.32f && r < (Mathf.Cos(a * 8) > 0.05f ? 0.92f : 0.68f);
                    case "back": return (x < 0 && x > -0.8f && Mathf.Abs(y) < (x + 0.8f) * 0.85f) || (x >= -0.02f && x < 0.8f && Mathf.Abs(y) < 0.2f);
                    case "exit":
                        bool frame = Mathf.Max(Mathf.Abs(x + 0.15f) - 0.65f, Mathf.Abs(y) - 0.85f) < 0 && !(Mathf.Max(Mathf.Abs(x + 0.15f) - 0.45f, Mathf.Abs(y) - 0.65f) < 0) && !(x > 0.2f && Mathf.Abs(y) < 0.42f);
                        return frame || (x > -0.2f && x < 0.5f && Mathf.Abs(y) < 0.13f) || (x > 0.42f && x < 0.92f && Mathf.Abs(y) < (0.92f - x) * 0.75f);
                    default:
                        float u = x * 0.94f + y * 0.34f, w = -x * 0.34f + y * 0.94f;
                        return (u > -0.5f && u < 0.55f && Mathf.Abs(w) < 0.16f + (u + 0.5f) * 0.42f) || (u >= 0.6f && u < 0.76f && Mathf.Abs(w) < 0.68f) || (u > -0.75f && u < -0.55f && Mathf.Abs(w) < 0.2f) || (u > -0.35f && u < -0.12f && w < 0 && w > -0.72f);
                }
            }
            return icons[id] = UpgradeMenu.Drawn(96, (x, y) =>
            {
                float sum = 0;
                for (int i = 0; i < 9; i++) if (In(x + (i % 3 - 1) * 0.0069f, y + (i / 3 - 1) * 0.0069f)) sum++;
                return sum / 9;
            });
        }
    }
}

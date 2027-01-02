using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Sahara
{
    /// The upgrade terminal: categories on the left, big cards with turning 3D models on the right.
    /// Clicks are tested by hand, so it needs no event system.
    public class UpgradeMenu : MonoBehaviour
    {
        public const int StageLayer = 31;
        const float W = 1840, H = 1000, SideW = 380, CardsX = 415;

        static readonly Color Back = new(0.075f, 0.035f, 0.13f, 1), Pill = new(0.17f, 0.13f, 0.27f), PillHover = new(0.27f, 0.21f, 0.42f),
            Ink = new(0.12f, 0.08f, 0.18f), Soft = new(0.45f, 0.40f, 0.48f), Bar = new(0.88f, 0.84f, 0.77f), Taupe = new(0.70f, 0.66f, 0.57f), Green = new(0.22f, 0.72f, 0.38f), PayBlue = new(0.24f, 0.26f, 1f);

        class Button { public RectTransform Area; public Image Face; public Color Normal, Hover; public Action Click; public bool Over; }
        class Card { public Item Item; public Button Buy; public Text Label, Title; public Transform Turn; public Camera Cam; public float Yaw, Swing; }

        public bool Open { get; private set; }
        public int Selected { get; private set; }
        public int ClosedFrame { get; private set; } = -1;

        SaharaGame game;
        Hud hud;
        RectTransform screen, content, shelf;
        Text money, hint;
        readonly List<Button> sideButtons = new(), cardButtons = new();
        readonly List<(Button b, Text label, Category c)> tabs = new();
        readonly List<Card> cards = new();
        readonly List<RenderTexture> pictures = new();
        Transform stage;
        Sprite soft, padlock;
        Button close;
        float flash;
        int openedFrame;

        public void Build(SaharaGame g, Hud h)
        {
            game = g; hud = h;
            padlock = Drawn(64, (x, y) =>
            {
                bool body = Mathf.Abs(x) < 0.62f && y < 0.12f && y > -0.85f;
                float r = new Vector2(x, y - 0.18f).magnitude;
                bool bow = y > 0.05f && r < 0.52f && r > 0.30f;
                bool hole = new Vector2(x, y + 0.33f).magnitude < 0.13f || (Mathf.Abs(x) < 0.05f && y < -0.33f && y > -0.6f);
                return (body && !hole) || bow ? 1 : 0;
            });
            soft = Drawn(256, (x, y) =>
            {
                // Glow in the middle with a few lightning-like veins
                float r = new Vector2(x, y).magnitude;
                float vein = 0;
                for (int i = 1; i <= 3; i++)
                {
                    float n = Mathf.PerlinNoise(x * 1.7f * i + 9 * i, y * 1.3f * i + 5) + 0.35f * Mathf.PerlinNoise(x * 6 + i, y * 6);
                    vein += Mathf.Pow(Mathf.Clamp01(1 - Mathf.Abs(n - 0.66f) * 13), 2) * 0.22f;
                }
                return Mathf.Clamp01(Mathf.Pow(Mathf.Clamp01(1 - r * 0.92f), 1.25f) + vein * Mathf.Clamp01(1.35f - r));
            });

            screen = Rect("Upgrade terminal", (RectTransform)transform);
            Kit.Stretch(screen);
            screen.gameObject.AddComponent<Image>().color = Back;
            content = Rect("Content", screen);
            content.anchorMin = content.anchorMax = content.pivot = Vector2.one * 0.5f;
            content.sizeDelta = new(W, H);

            Title(content, "UPGRADE TERMINAL", 58, Palette.Cream, TextAnchor.MiddleLeft, new(8, H - 84), new(900, 80));
            var pay = hud.Box(content, new(W - 560, H - 82), new(460, 76), PayBlue);
            money = Title(pay, "$0", 44, Palette.Cream, TextAnchor.MiddleCenter, new(10, 4), new(440, 66));
            close = Add(sideButtons, hud.Box(content, new(W - 82, H - 82), new(76, 76), Pill), Pill, Palette.Red, Hide);
            Title(close.Area, "X", 40, Palette.Cream, TextAnchor.MiddleCenter, new(2, 2), new(72, 72));

            float yy = H - 152;
            void Header(string s)
            {
                Title(content, s, 24, new(0.80f, 0.75f, 0.88f), TextAnchor.MiddleLeft, new(22, yy), new(300, 34));
                var line = hud.Box(content, new(18, yy - 4), new(SideW - 24, 3), new(0.80f, 0.75f, 0.88f)); line.GetComponent<Image>().sprite = null;
                yy -= 61;
            }
            Header("PERSONAL");
            bool team = false;
            for (int i = 0; i < g.Upgrades.Categories.Count; i++)
            {
                var c = g.Upgrades.Categories[i];
                if (!c.Personal && !team) { team = true; yy -= 4; Header("TEAM"); }
                int index = i;
                var b = Add(sideButtons, hud.Box(content, new(4, yy), new(SideW - 10, 47), Pill), Pill, PillHover, () => { Select(index); game.Sfx.Ui("click", 0.7f); });
                var label = Title(b.Area, c.Name, 27, Palette.Cream, TextAnchor.MiddleLeft, new(24, 1), new(260, 45));
                for (int d = 0; d < c.Rarity; d++) Diamond(b.Area, new(SideW - 42 - d * 23, 23.5f), 14, c.Color);
                if (c.Rarity == 0) Diamond(b.Area, new(SideW - 42, 23.5f), 14, c.Color);
                tabs.Add((b, label, c));
                yy -= 52;
            }
            hint = Hud.Text(content, "", 24, new(0.72f, 0.67f, 0.80f), TextAnchor.MiddleRight, new(CardsX, 4), new(W - CardsX - 8, 34));

            stage = new GameObject("Upgrade stage").transform;
            stage.SetParent(game.transform, false);
            stage.localPosition = new(0, 700, 0);
            screen.gameObject.SetActive(false);
            stage.gameObject.SetActive(false);
        }

        public void Show()
        {
            Open = true; openedFrame = Time.frameCount;
            hint.text = $"Click a card to buy it      ESC or {Keys.Name(Act.Use)} closes the terminal";
            screen.gameObject.SetActive(true); stage.gameObject.SetActive(true);
            screen.SetAsLastSibling();
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            Select(Selected);
            game.Sfx.Ui("open", 0.7f);
        }

        public void Hide()
        {
            Baptize(true);
            game.Sfx.Ui("close", 0.6f);
            Open = false; ClosedFrame = Time.frameCount;
            screen.gameObject.SetActive(false); stage.gameObject.SetActive(false);
            if (!game.Player.TestMode) Cursor.lockState = CursorLockMode.Locked;
        }

        /// Shows a shelf; its cards and 3D models are built fresh.
        public void Select(int index)
        {
            Baptize(true);
            Selected = index;
            if (shelf) { shelf.gameObject.SetActive(false); Destroy(shelf.gameObject); }
            foreach (Transform t in stage) { t.gameObject.SetActive(false); Destroy(t.gameObject); }   // Destroy waits for the end of the frame
            foreach (var r in pictures) r.Release();
            pictures.Clear(); cards.Clear(); cardButtons.Clear();

            shelf = Rect("Shelf", content);
            shelf.anchorMin = shelf.anchorMax = shelf.pivot = Vector2.zero;
            shelf.anchoredPosition = Vector2.zero; shelf.sizeDelta = new(W, H);
            var c = game.Upgrades.Categories[index];
            int n = c.Items.Length;
            float gap = 24, w = (W - CardsX - gap * (n - 1)) / n;
            for (int i = 0; i < n; i++) cards.Add(MakeCard(c, c.Items[i], i, CardsX + i * (w + gap), w));
            Refresh();
        }

        Card MakeCard(Category c, Item item, int slot, float x, float w)
        {
            const float h = 850, y = 48;
            float art = 455;
            var card = new Card { Item = item };
            var paper = hud.Box(shelf, new(x, y), new(w, h), Palette.Cream);
            bool locked = game.Upgrades.Locked(item) != null && !game.Upgrades.Owned(item) && item.Level == 0;

            // Picture: dark rounded window, coloured glow, model on top
            var rim = hud.Box(paper, new(14, h - art - 14), new(w - 28, art), Color.Lerp(c.Color, Color.white, 0.15f));
            var window = hud.Box(rim, new(5, 5), new(w - 38, art - 10), new(0.09f, 0.06f, 0.15f));
            window.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var glow = Rect("Glow", window); Kit.Stretch(glow, -30);
            var gi = glow.gameObject.AddComponent<Image>(); gi.sprite = soft; gi.color = new(c.Color.r, c.Color.g, c.Color.b, 0.75f); gi.raycastTarget = false;
            var pic = Rect("Model", window); Kit.Stretch(pic);
            var raw = pic.gameObject.AddComponent<RawImage>(); raw.raycastTarget = false;
            raw.texture = Pose(card, c, slot, w - 38, art - 10);
            if (locked) raw.color = new(0.16f, 0.13f, 0.22f, 1);

            card.Title = Title(paper, item.Name, 35, Ink, TextAnchor.MiddleLeft, new(22, h - art - 76), new(w - 40, 52));
            if (c.Shelf == Shelf.Helpers && item.Level > 0)
            {
                var b = Add(cardButtons, hud.Box(rim, new(14, 14), new(150, 42), Pill), Pill, PillHover, () => Christen(card));
                Title(b.Area, "RENAME", 21, Palette.Cream, TextAnchor.MiddleCenter, new(6, 3), new(138, 36));
            }
            float ty = h - art - 118;
            if (locked)
            {
                // Like a sealed envelope: you see that there is something, not what it does.
                Icon(paper, padlock, new(24, ty - 4), 34, Soft);
                for (int i = 0; i < 3; i++) hud.Box(paper, new(72, ty + 4 - i * 40), new((w - 110) * (i == 0 ? 1 : i == 1 ? 0.82f : 0.55f), 18), Bar);
            }
            else
            {
                if (item.Prices != null)
                    for (int s = 0; s < item.Prices.Length; s++) Diamond(paper, new(w - 34 - (item.Prices.Length - 1 - s) * 30, h - art - 50 + 72), 20, s < item.Level ? c.Color : Bar);
                var lines = new List<string>(item.Effects);
                if (item.Prices != null) for (int s = 0; s < item.Training.Length; s++) lines.Add($"Level {s + 1}: {item.Training[s]}");
                foreach (var e in lines)
                {
                    Diamond(paper, new(34, ty + 16), 11, c.Color);
                    Hud.Text(paper, Keys.Fill(e), 23, Ink, TextAnchor.MiddleLeft, new(54, ty), new(w - 72, 34));
                    ty -= 37;
                }
                var joke = Hud.Text(paper, item.Joke, 22, Soft, TextAnchor.UpperLeft, new(24, 92), new(w - 44, ty - 92 + 24));
                joke.fontStyle = FontStyle.Italic;
            }

            card.Buy = Add(cardButtons, hud.Box(paper, new(14, 14), new(w - 28, 66), Taupe), Taupe, Taupe, () => Press(card));
            card.Label = Title(card.Buy.Area, "", 29, Palette.Cream, TextAnchor.MiddleCenter, new(8, 4), new(w - 44, 58));
            return card;
        }

        /// Puts the model on its own little stage and returns the picture its camera takes.
        Texture Pose(Card card, Category c, int slot, float w, float h)
        {
            var spot = Kit.Group(stage, "Stage " + slot, new(slot * 30, 0, 0));
            card.Turn = Kit.Group(spot, "Turntable", Vector3.zero);
            var item = card.Item;
            var m = Kit.Model(card.Turn, item.Model, Vector3.zero);
            void Extra(string id, Vector3 p, float s = 1) => Kit.Model(m, "Gear/" + id, p, default, s);
            if (c.Shelf == Shelf.Machines)
                foreach (var (id, p, s) in Machine.All[item.Index].Fittings) Extra(id, p, s);
            else if (c.Shelf == Shelf.Turret) Extra("TurretGun" + (item.Index + 1), Machine.GunAt);
            else if (c.Shelf == Shelf.Helpers) Helpers.Dress(m, item.Index);
            else if (c.Shelf == Shelf.Robots && item.Index == 1) { Extra("Bob", new(0.95f, 0, -0.55f), 0.85f); Extra("Bob", new(-0.95f, 0, -0.55f), 0.85f); }
            else if (item.Model == "Tools/Tool4") Kit.Model(m, "Tools/Bag4", new(0, -0.035f, 0.42f), new(110, 0, 0)).localScale = new(0.8f, 1, 0.8f);

            // Centre it and make everything the same size on the card.
            var rs = m.GetComponentsInChildren<Renderer>();
            var box = rs[0].bounds;
            foreach (var r in rs) box.Encapsulate(r.bounds);
            float reach = Mathf.Max(box.extents.y * 1.15f, new Vector2(box.extents.x, box.extents.z).magnitude * 0.92f);
            float k = (c.Personal ? 1.22f : c.Shelf == Shelf.Machines ? 1.12f : c.Shelf == Shelf.Turret ? 1.35f : 0.98f) / reach;
            m.localScale *= k;
            m.localPosition = -(box.center - spot.position) * k;
            foreach (var t in spot.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = StageLayer;

            var lamp = new GameObject("Rim light").AddComponent<Light>();
            lamp.transform.SetParent(spot, false);
            lamp.type = LightType.Point; lamp.range = 9; lamp.intensity = 14; lamp.color = c.Color; lamp.cullingMask = 1 << StageLayer;

            var cam = card.Cam = new GameObject("Card camera").AddComponent<Camera>();
            cam.transform.SetParent(spot, false);
            // Keep the sun behind the photographer.
            var sun = RenderSettings.sun ? RenderSettings.sun.transform.forward : Vector3.forward;
            sun.y = 0; sun = sun.sqrMagnitude < 0.01f ? Vector3.forward : sun.normalized;
            sun = Quaternion.Euler(0, 25, 0) * sun;
            cam.transform.localPosition = -sun * 5 + Vector3.up * 1.7f;
            cam.transform.LookAt(spot.position);
            // Swing around the best side: long tools almost from the side, everything else three-quarters.
            card.Yaw = Mathf.Atan2(-sun.x, -sun.z) * Mathf.Rad2Deg + (c.Personal ? 62 : c.Shelf is Shelf.Machines or Shelf.Turret ? 42 : 12);
            card.Swing = c.Personal ? 32 : 38;
            lamp.transform.localPosition = sun * 1.8f + Vector3.up * 1.4f;
            cam.enabled = false;
            cam.fieldOfView = w < h ? 27 * Mathf.Min(1.25f, h / w) : 27;
            cam.nearClipPlane = 0.3f; cam.farClipPlane = 20;
            cam.cullingMask = 1 << StageLayer;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.clear;
            cam.allowHDR = false;
            var extra = cam.GetUniversalAdditionalCameraData();
            extra.renderShadows = false; extra.renderPostProcessing = false;
            var rt = new RenderTexture((int)(w * 1.4f), (int)(h * 1.4f), 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            cam.targetTexture = rt;
            pictures.Add(rt);
            return rt;
        }

        void OnDestroy() { if (Keyboard.current != null) Keyboard.current.onTextInput -= Type; }

        // ---------- helpers get the names you like ----------

        Card naming;
        string typed = "";

        void Christen(Card card)
        {
            if (naming == card) { Baptize(true); return; }
            Baptize(true);
            naming = card; typed = "";
            if (Keyboard.current != null) Keyboard.current.onTextInput += Type;
            Say("Type a new name. ENTER keeps it, ESC leaves everything as it was."); game.Sfx.Ui("click");
        }

        /// Public so that the automated test can type, too.
        public void Type(char c)
        {
            if (naming == null) return;
            if (c == '\b') { if (typed.Length > 0) typed = typed.Substring(0, typed.Length - 1); }
            else if (!char.IsControl(c) && typed.Length < Helpers.LongestName) typed += c;
        }

        /// Ends the typing. An empty name changes nothing.
        public void Baptize(bool keep)
        {
            if (naming == null) return;
            int who = naming.Item.Index; naming = null;
            if (Keyboard.current != null) Keyboard.current.onTextInput -= Type;
            string name = Net.Clean(typed, Helpers.LongestName);
            if (!keep || name == "") { Say(""); return; }
            game.Helpers.Name(who, name); game.Net.Rename(who, name);
            game.Sfx.Ui("buy", 0.7f); Say($"From now on: {name}!");
        }
        /// Presses the rename button of a card, like a click would.
        public void PressName(int i) => Christen(cards[i]);

        void Press(Card card)
        {
            Baptize(true);
            var u = game.Upgrades; var p = game.Player; var i = card.Item;
            if (u.Owned(i))
            {
                if (!i.Category.Personal || p.Tier == i.Index) return;
                if (p.Equip(i.Index)) game.Sfx.Ui("click");
                else { Say("Sell your sand first, it does not fit in there."); game.Sfx.Ui("deny"); }
                Refresh();
                return;
            }
            if (game.Net.Guest && u.Locked(i) == null && p.Money >= i.Price)
            {
                if (game.Net.Ask(i)) Say("One moment, asking the boss...");       // the host has the till
                return;
            }
            if (!u.Buy(i)) { flash = 0.5f; game.Sfx.Ui("deny"); if (u.Locked(i) is string why) Say(why + "."); return; }
            Done(i);
        }

        /// The host said no.
        public void Refused(string why) { if (!Open) return; flash = 0.5f; game.Sfx.Ui("deny"); Say(why + "."); }

        /// Something has just been bought on this computer.
        public void Done(Item i)
        {
            game.Sfx.Ui(i.Price >= 100000 || i.Prices != null ? "bigbuy" : "buy", 0.9f);
            if (i.Category.Shelf == Shelf.Machines)
            {
                if (Open) Hide();   // the garage door is worth watching
                game.Hud.Toast($"GARAGE {i.Index + 1} IS OPEN!  {i.Name}: {i.Joke}");
                return;
            }
            Say(i.Prices == null || i.Level == 1 ? $"NEW: {i.Name}!  {i.Joke}" : $"{(i.Category.Shelf == Shelf.Helpers ? game.Helpers.Title(i.Index) : i.Name)} is now level {i.Level}!");
            if (Open) Select(Selected);
        }

        void Say(string s) => hint.text = s;

        void Refresh()
        {
            var u = game.Upgrades; var p = game.Player;
            foreach (var (b, label, c) in tabs)
            {
                bool on = u.Categories[Selected] == c;
                b.Normal = on ? Palette.Yellow : Pill; b.Hover = on ? Palette.Yellow : PillHover;
                bool shut = c.Personal && u.Locked(c.Items[0]) != null;
                label.color = on ? Ink : shut ? new(0.55f, 0.50f, 0.65f) : Palette.Cream;
            }
            foreach (var c in cards)
            {
                var i = c.Item;
                if (i.Category.Shelf == Shelf.Helpers && i.Level > 0) c.Title.text = naming == c ? typed + (Time.unscaledTime % 1 < 0.5f ? "|" : " ") : game.Helpers.Title(i.Index);
                string text; Color face;
                if (u.Owned(i))
                {
                    if (i.Category.Personal) { bool hand = p.Tier == i.Index; text = hand ? "IN YOUR HAND" : "USE THIS"; face = hand ? Green : PayBlue; }
                    else { text = i.Category.Shelf == Shelf.Machines ? $"IN GARAGE {i.Index + 1}" : i.Prices != null ? "FULLY TRAINED" : "OWNED"; face = Green; }
                }
                else if (u.Locked(i) is string why) { text = why; face = Taupe; }
                else { text = (i.Prices == null ? "" : i.Level == 0 ? "HIRE  " : "TRAIN  ") + Upgrades.Short(i.Price); face = p.Money >= i.Price ? Ink : Taupe; }
                c.Label.text = text;
                c.Buy.Normal = face;
                bool can = face == Ink || face == PayBlue;
                c.Buy.Hover = can ? Color.Lerp(face, Color.white, 0.25f) : face;
            }
        }

        void Update()
        {
            if (!Open) return;
            FitScreen();
            Refresh();
            flash = Mathf.Max(0, flash - Time.deltaTime);
            money.text = Upgrades.Short(game.Player.Money);
            money.color = flash > 0 && flash % 0.2f > 0.1f ? Palette.Red : Palette.Cream;

            var m = Mouse.current; var k = Keyboard.current;
            var at = m != null ? m.position.ReadValue() : new Vector2(-1, -1);
            bool click = m != null && m.leftButton.wasPressedThisFrame;
            Action act = null;
            foreach (var list in new[] { sideButtons, cardButtons })
                foreach (var b in list)
                {
                    bool over = RectTransformUtility.RectangleContainsScreenPoint(b.Area, at, null);
                    b.Face.color = over ? b.Hover : b.Normal;
                    if (over && !b.Over) game.Sfx.Ui("hover", 0.6f);
                    b.Over = over;
                    if (over && click) act = b.Click;
                }
            if (naming != null && k != null)
            {
                // All keys belong to the name now
                if (k.escapeKey.wasPressedThisFrame) Baptize(false);
                else if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) Baptize(true);
            }
            else if (k != null && Time.frameCount > openedFrame)
            {
                if (k.escapeKey.wasPressedThisFrame || Keys.Hit(Act.Use)) act = Hide;
                int count = game.Upgrades.Categories.Count;
                if (k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame) act = () => Select((Selected + 1) % count);
                if (k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame) act = () => Select((Selected + count - 1) % count);
                var keys = new[] { k.digit1Key, k.digit2Key, k.digit3Key, k.digit4Key, k.digit5Key };
                for (int i = 0; i < Mathf.Min(5, cards.Count); i++) if (keys[i].wasPressedThisFrame) { var c = cards[i]; act = () => Press(c); }
            }
            act?.Invoke();
            if (Open) TakePictures();
        }

        /// Also called by the automated test, which never waits for a mouse.
        public void TakePictures()
        {
            foreach (var c in cards)
            {
                c.Turn.localRotation = Quaternion.Euler(0, c.Yaw + Mathf.Sin(Time.time * 0.9f) * c.Swing, 0);
                c.Cam.Render();
            }
        }

        /// Presses the buy button of a card, like a click would.
        public void PressCard(int i) => Press(cards[i]);

        public RectTransform BuyButton(int i) => cards[i].Buy.Area;

        void FitScreen()
        {
            var size = ((RectTransform)transform).rect.size;
            content.localScale = Vector3.one * Mathf.Min(1.1f, size.x / (W + 50), size.y / (H + 40));
        }

        // ---------- small parts ----------

        static Button Add(List<Button> to, RectTransform r, Color normal, Color hover, Action click)
        {
            var b = new Button { Area = r, Face = r.GetComponent<Image>(), Normal = normal, Hover = hover, Click = click };
            to.Add(b);
            return b;
        }

        public static RectTransform Rect(string label, RectTransform parent)
        {
            var r = (RectTransform)new GameObject(label, typeof(RectTransform)).transform;
            r.SetParent(parent, false);
            return r;
        }

        public static Text Title(RectTransform parent, string s, int size, Color c, TextAnchor a, Vector2 pos, Vector2 box)
        {
            var t = Hud.Text(parent, s, size, c, a, pos, box);
            t.font = Kit.Title; t.fontStyle = FontStyle.Normal;
            return t;
        }

        static void Diamond(RectTransform parent, Vector2 centre, float size, Color c)
        {
            var r = Rect("Diamond", parent);
            r.anchorMin = r.anchorMax = Vector2.zero; r.pivot = Vector2.one * 0.5f;
            r.anchoredPosition = centre; r.sizeDelta = Vector2.one * size; r.localRotation = Quaternion.Euler(0, 0, 45);
            var i = r.gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = false;
        }

        public static void Icon(RectTransform parent, Sprite s, Vector2 pos, float size, Color c)
        {
            var r = Rect("Icon", parent);
            r.anchorMin = r.anchorMax = r.pivot = Vector2.zero;
            r.anchoredPosition = pos; r.sizeDelta = Vector2.one * size;
            var i = r.gameObject.AddComponent<Image>(); i.sprite = s; i.color = c; i.raycastTarget = false;
        }

        /// White picture whose opacity comes from a function over -1..1.
        public static Sprite Drawn(int size, Func<float, float, float> alpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    px[y * size + x] = new Color(1, 1, 1, alpha((x + 0.5f) / size * 2 - 1, (y + 0.5f) / size * 2 - 1));
            tex.SetPixels(px); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect);
        }
    }
}

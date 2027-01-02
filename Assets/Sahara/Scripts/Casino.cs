using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Sahara
{
    /// Behind the glass doors of the headquarters is something the boss does not talk about.
    /// Nobody tells the player: knock three times. After that the doors know you.
    ///
    /// Wheel and ball depend only on the start time and the result, so later every friend can watch the same spin.
    public class Casino : MonoBehaviour
    {
        public enum Field { Red, Black, Green }
        public static readonly int[] Order = { 0, 32, 15, 19, 4, 21, 2, 25, 17, 34, 6, 27, 13, 36, 11, 30, 8, 23, 10, 5, 24, 16, 33, 1, 20, 14, 31, 9, 22, 18, 29, 7, 28, 12, 35, 3, 26 };
        static readonly HashSet<int> reds = new() { 1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36 };
        public static Field ColorOf(int number) => number == 0 ? Field.Green : reds.Contains(number) ? Field.Red : Field.Black;
        public static int Pays(Field f) => f == Field.Green ? 36 : 2;

        const float Roll = 5.6f, Settle = 6.7f;              // seconds until the ball lies still, and until the result is called
        static readonly Color[] Paint = { new(0.80f, 0.10f, 0.12f), new(0.10f, 0.10f, 0.12f), new(0.06f, 0.55f, 0.25f) };
        static readonly Color Gold = new(1f, 0.78f, 0.25f);

        public bool Playing { get; private set; }
        public bool Spinning { get; private set; }
        public int ClosedFrame { get; private set; } = -1;
        public bool Open { get; private set; }
        public string Prompt { get; private set; }
        public Field Choice { get; private set; } = Field.Red;
        public long Bet { get; private set; }
        /// The number the wheel stopped at last, or -1.
        public int Last => history.Count > 0 ? history[0] : -1;
        public Vector3 TablePoint => table.TransformPoint(new(0.2f, 0, -1.25f));
        public Vector3 DoorPoint => centre + new Vector3(0, 0.05f, -4.6f * size);

        SaharaGame game;
        Vector3 centre; float size, swing, floor;
        Transform doorL, doorR, room, table, wheel, ball, croupier, stack;
        BoxCollider doorWall;
        Light glow;
        int knocks, landed, ticks;
        float lastKnock, wheelAngle, clock, cheer;
        long stake; Field staked;
        string player;                  // a friend has made this bet, we only watch
        readonly List<int> history = new();

        // the panel
        class Button { public RectTransform Area; public Image Face; public Color Normal; public Action Click; public Func<bool> Can; public bool Over; }
        readonly List<Button> buttons = new();
        readonly Image[] rims = new Image[3];
        readonly List<(Image box, Text number)> past = new();
        Canvas canvas;
        Text money, bet, message, spin;
        float opened;

        public void Build(SaharaGame g, Vector3 hq, float scale)
        {
            game = g; centre = hq; size = scale; floor = 0.36f * scale;
            var home = Kit.Group(transform, "Doors", hq); home.localScale = Vector3.one * scale;
            doorL = Kit.Model(home, "Base/HqDoorL", new(-1.36f, 0, -3.68f)); doorR = Kit.Model(home, "Base/HqDoorR", new(1.36f, 0, -3.68f));
            doorL.localScale = doorR.localScale = new(1.018f, 1, 1);      // no gap to peep through
            doorWall = home.gameObject.AddComponent<BoxCollider>(); doorWall.center = new(0, 1.5f, -3.55f); doorWall.size = new(2.9f, 3, 0.35f);

            room = Kit.Model(transform, "Fun/Casino", hq + Vector3.up * floor);
            void Solid(Vector3 c, Vector3 s) { var b = room.gameObject.AddComponent<BoxCollider>(); b.center = c; b.size = s; }
            Solid(new(3.85f, 0.6f, 0.6f), new(1.1f, 1.2f, 3.2f)); Solid(new(-4.35f, 0.9f, -0.05f), new(0.75f, 1.8f, 3.2f));
            foreach (float z in new[] { -0.3f, 0.6f, 1.5f }) Solid(new(2.95f, 0.4f, z), new(0.35f, 0.8f, 0.35f));
            for (int s = -1; s <= 1; s += 2) Solid(new(s * 1.75f, 0.45f, -1.95f), new(0.12f, 0.9f, 1.3f));

            table = Kit.Model(room, "Fun/RouletteTable", new(-0.6f, 0, 0.45f));
            var tb = table.gameObject.AddComponent<BoxCollider>(); tb.center = new(0.1f, 0.5f, 0); tb.size = new(3.4f, 1, 1.4f);
            wheel = Kit.Model(table, "Fun/RouletteWheel", new(-0.95f, 0.885f, 0));
            ball = Kit.Part(table, PrimitiveType.Sphere, new(-0.95f, 0.93f, 0.33f), Vector3.one * 0.042f, Color.white);
            stack = Kit.Group(table, "Chips", Vector3.zero);

            croupier = Kit.Model(room, "Base/Cactus", new(-0.45f, 0, 1.72f), new(0, 180, 0), 0.92f);
            Kit.Model(croupier, "Fun/CactusFace", Vector3.zero);
            Kit.Part(croupier, PrimitiveType.Cube, new(0, 1.28f, 0.24f), new(0.26f, 0.11f, 0.05f), Palette.Red);      // the bow tie makes it official
            Kit.Part(croupier, PrimitiveType.Cylinder, new(0, 2.36f, 0), new(0.52f, 0.02f, 0.52f), Paint[1]);
            Kit.Part(croupier, PrimitiveType.Cylinder, new(0, 2.48f, 0), new(0.32f, 0.12f, 0.32f), Paint[1]);

            Lamp(new(-0.6f, 2.15f, 0.2f), new Color(1, 0.86f, 0.62f), 6.5f, 9); Lamp(new(0, 2.2f, 2.0f), new Color(1, 0.35f, 0.75f), 4.5f, 5);
            Lamp(new(3.1f, 2.3f, 0.4f), new Color(1, 0.75f, 0.45f), 4.5f, 5); glow = Lamp(new(-3.3f, 2, 0), new Color(0.6f, 0.55f, 1), 4.5f, 5);
            room.gameObject.SetActive(false);
            BuildPanel();
        }

        Light Lamp(Vector3 at, Color c, float range, float power)
        {
            var l = new GameObject("Casino light").AddComponent<Light>();
            l.transform.SetParent(room, false); l.transform.localPosition = at; l.type = LightType.Point; l.color = c; l.range = range; l.intensity = power;
            return l;
        }

        public bool Inside(Vector3 p) => Mathf.Abs(p.x - centre.x) < 4.9f && p.z > centre.z - 3.3f && p.z < centre.z + 3.1f && p.y > centre.y - 0.5f && p.y < centre.y + 3.9f;

        // ---------- the secret door ----------

        /// True if this has used up the key press, or has a line for the bottom of the screen.
        public bool Interact(PlayerController p, ref bool use)
        {
            Prompt = null;
            if (p.Ride) return false;
            var pos = p.transform.position; var d = pos - DoorPoint;
            bool atDoor = Mathf.Abs(d.x) < 1.9f && Mathf.Abs(d.z) < 1.5f && !Inside(pos);
            if (!game.World.Casino && !Open)
            {
                if (Time.time - lastKnock > 3.5f) knocks = 0;
                if (!atDoor || !use || Mathf.Abs(Mathf.DeltaAngle(p.CameraYaw, 0)) > 70) return false;
                use = false; lastKnock = Time.time; knocks++;
                game.Sfx.Play("knock", 0.9f, 1 + knocks * 0.04f, 0.01f);
                if (knocks == 2) game.Hud.Toast("(Inside, somebody quickly turns down the music.)");
                if (knocks < 3) return true;
                game.World.Casino = true; game.Net.Knock();
                game.Hud.Toast("\"Psst! Quick, come in. And not a word to the boss.\"");
                Swing(true);
                return true;
            }
            if (Inside(pos) && Flat(pos - TablePoint) < 1.7f)
            {
                Prompt = Spinning ? "No more bets!" : $"{Keys.Tag(Act.Use)}  Play roulette";
                if (use && !Spinning) { Prompt = null; Sit(); }
                return true;
            }
            return false;
        }

        void Swing(bool open)
        {
            if (Open == open) return;
            Open = open; if (open) room.gameObject.SetActive(true);
            game.Sfx.At("door_creak", DoorPoint, 0.8f, open ? 1 : 1.15f, 40);
        }

        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;

        // ---------- the game ----------

        void Sit()
        {
            Playing = true; opened = Time.time;
            Bet = Clamp(Bet > 0 ? Bet : game.Player.Money / 10);
            canvas.enabled = true;
            if (!game.Player.TestMode) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            game.Hud.Visible = false; game.Hud.Prompt = null;
            Say(game.Player.Money > 0 ? "Place your bet!" : "No money, no roulette.");
            game.Sfx.Ui("open", 0.6f);
        }

        public void StandUp()
        {
            if (!Playing) return;
            Playing = false; ClosedFrame = Time.frameCount; canvas.enabled = false;
            if (!game.Player.TestMode) Cursor.lockState = CursorLockMode.Locked;
            game.Hud.Visible = true; game.Sfx.Ui("close", 0.6f);
        }

        long Clamp(long v) => Math.Max(Math.Min(1, game.Player.Money), Math.Min(game.Player.Money, v));
        public void SetBet(long v) { if (Spinning) return; Bet = Clamp(v); game.Sfx.Ui("chip", 0.8f); Stack(Bet, Choice); }
        public void Max() => SetBet(game.Player.Money);
        public void Choose(Field f) { if (Spinning) return; Choice = f; game.Sfx.Ui("chip", 0.8f, 0.9f + 0.1f * (int)f); Stack(Bet, f); }

        /// Starts the wheel. The result is fixed from the first second; everything after is show.
        public bool Spin(int forced = -1)
        {
            Bet = Clamp(Bet);
            if (Spinning || Bet <= 0) { game.Sfx.Ui("deny", 0.6f); Say("You need money to lose money."); return false; }
            landed = forced >= 0 ? Array.IndexOf(Order, forced) : UnityEngine.Random.Range(0, Order.Length);
            stake = Bet; staked = Choice; player = null;
            game.Net.Spin(landed, staked, stake);
            game.Player.AddMoney(-stake); game.World.Mine.Staked += stake;
            // If somebody closes the game now, the result still counts.
            game.World.Owed = ColorOf(Order[landed]) == staked ? stake * Pays(staked) : 0;
            Spinning = true; clock = 0; ticks = 0;
            Stack(stake, staked);
            Say("No more bets...");
            return true;
        }

        /// The same spin on a friend's computer.
        public void Watch(string who, int pocket, Field f, long amount)
        {
            if (Spinning) return;
            player = who; landed = pocket; stake = amount; staked = f;
            Spinning = true; clock = 0; ticks = 0;
            Stack(stake, staked); Say($"{who} bets {Upgrades.Short(stake)} on {f.ToString().ToUpperInvariant()}...");
        }

        /// Where the ball is t seconds after the start, seen from the turning wheel.
        static void BallAt(float t, int pocket, out float angle, out float radius, out float height)
        {
            float k = Mathf.Clamp01(t / Roll), rest = 1 - k;
            angle = pocket * 360f / Order.Length + 360 * 9 * rest * rest;
            float drop = Mathf.InverseLerp(0.68f, 0.97f, k);
            radius = Mathf.Lerp(0.585f, 0.33f, Mathf.SmoothStep(0, 1, drop));
            height = Mathf.Lerp(0.065f, 0.024f, drop) + Mathf.Abs(Mathf.Sin(drop * Mathf.PI * 3)) * 0.06f * (1 - drop);
        }

        void Turn()
        {
            wheelAngle = (wheelAngle + (Spinning ? Mathf.Lerp(95, 34, clock / Settle) : 14) * Time.deltaTime) % 360;
            wheel.localRotation = Quaternion.Euler(0, wheelAngle, 0);
            float t = Spinning ? clock : Roll;
            BallAt(t, landed, out float a, out float r, out float h);
            a = (a + wheelAngle) * Mathf.Deg2Rad;
            ball.localPosition = wheel.localPosition + new Vector3(Mathf.Sin(a) * r, h, Mathf.Cos(a) * r);
            if (!Spinning) return;
            var at = ball.position;
            float speed = 1 - Mathf.Clamp01(clock / Roll);
            if (clock < Roll * 0.72f) game.Sfx.LoopAt("ball_roll", at, 0.7f, 0.7f + speed * 0.8f, 16);
            int step = clock < Roll * 0.7f ? 0 : Mathf.Min(6, 1 + (int)((clock - Roll * 0.7f) / (Roll * 0.27f) * 5.99f));
            if (step > ticks) { ticks = step; game.Sfx.At(step == 6 ? "drop" : "tick", at, 1, 0.9f + step * 0.05f, 16); }
            clock += Time.deltaTime;
            if (clock >= Settle) Finish();
        }

        void Finish()
        {
            Spinning = false;
            int number = Order[landed]; var color = ColorOf(number);
            history.Insert(0, number); if (history.Count > past.Count) history.RemoveAt(past.Count);
            long win = color == staked ? stake * Pays(staked) : 0;
            string name = new[] { "RED", "BLACK", "GREEN" }[(int)color];
            if (player != null)
            {
                if (win > 0) cheer = Time.time + 3;
                game.Sfx.At(win == 0 ? "lose" : staked == Field.Green ? "jackpot" : "win", table.position, 1, 1, 30);
                Say(win > 0 ? $"{number} {name}!  {player} wins {Upgrades.Short(win)}!" : $"{number} {name}.  {player} has lost it all.");
                Stack(win, staked); Bet = Clamp(Bet);
                return;
            }
            game.World.Owed = 0;
            if (win > 0)
            {
                game.Player.AddMoney(win); game.World.Mine.Won += win; cheer = Time.time + 3;
                game.Sfx.At(staked == Field.Green ? "jackpot" : "win", table.position, 1, 1, 30);
                Say(staked == Field.Green ? $"{number} {name}!!!  JACKPOT!  You win {Upgrades.Short(win)}!" : $"{number} {name}!  You win {Upgrades.Short(win)}!");
                Stack(win, staked);
                if (!Playing) game.Hud.Toast($"ROULETTE: {number} {name}!  You win {Upgrades.Short(win)}!");
            }
            else
            {
                game.Sfx.At("lose", table.position, 0.9f, 1, 30);
                Say(game.Player.Money <= 0 ? $"{number} {name}.  All gone! Luckily there is a lot of sand outside." : $"{number} {name}.  The cactus takes it all.");
                Stack(0, staked);
                if (!Playing) game.Hud.Toast($"ROULETTE: {number} {name}. The cactus takes it all.");
            }
            Bet = Clamp(Bet);
            game.Save();
        }

        /// The pile of chips on the field: everybody at the table can see how brave you are.
        void Stack(long amount, Field f)
        {
            foreach (Transform c in stack) Destroy(c.gameObject);
            if (amount <= 0) return;
            int n = Mathf.Clamp(1 + (int)(Math.Log10(amount) * 1.6), 1, 24);
            var rnd = new System.Random(n);
            for (int i = 0; i < n; i++)
                Kit.Model(stack, "Fun/Chip", new Vector3(new[] { -0.05f, 0.62f, 1.29f }[(int)f] + (i / 8 - (n - 1) / 8 * 0.5f) * 0.12f + (float)rnd.NextDouble() * 0.008f, 0.888f + i % 8 * 0.0205f, -0.26f + (float)rnd.NextDouble() * 0.008f), new(0, (float)rnd.NextDouble() * 60, 0), 1.15f);
        }

        // ---------- the panel ----------

        void BuildPanel()
        {
            var own = new GameObject("Casino panel"); own.transform.SetParent(game.transform, false);     // a canvas moves its own object
            canvas = Hud.Screen(own, 4); canvas.enabled = false;
        }

        /// The buttons need the shared rounded picture of the HUD, which is built after the base.
        void FillPanel()
        {
            var root = UpgradeMenu.Rect("Panel", (RectTransform)canvas.transform);
            root.anchorMin = root.anchorMax = root.pivot = new(0.5f, 0); root.sizeDelta = new(1500, 1080); root.anchoredPosition = Vector2.zero;
            var hud = game.Hud;
            Color dark = new(0.13f, 0.05f, 0.09f, 0.94f), soft = new(0.30f, 0.14f, 0.20f);
            var face = hud.Box(root, new(0, 28), new(1500, 262), Gold); hud.Box(face, new(4, 4), new(1492, 254), dark);
            Button Make(string label, Vector2 pos, Vector2 box, Color c, Action click, Func<bool> can, int font = 30, Color? ink = null)
            {
                var r = hud.Box(root, pos, box, c); r.pivot = Vector2.one * 0.5f; r.anchoredPosition = pos + box / 2;
                var b = new Button { Area = r, Face = r.GetComponent<Image>(), Normal = c, Click = click, Can = can };
                UpgradeMenu.Title(r, label, font, ink ?? Palette.Cream, TextAnchor.MiddleCenter, new(6, 4), box - new Vector2(12, 8));
                buttons.Add(b);
                return b;
            }
            bool Free() => !Spinning;
            // Your bet
            UpgradeMenu.Title(root, "YOUR BET", 24, Gold, TextAnchor.MiddleLeft, new(34, 236), new(300, 34));
            var field = hud.Box(root, new(112, 164), new(300, 66), new(0.04f, 0.01f, 0.03f));
            bet = UpgradeMenu.Title(field, "$0", 40, Gold, TextAnchor.MiddleCenter, new(8, 4), new(284, 58));
            Make("-", new(34, 164), new(68, 66), soft, () => SetBet(Bet - Step()), Free, 42); Make("+", new(422, 164), new(68, 66), soft, () => SetBet(Bet + Step()), Free, 42);
            Make("1/10", new(34, 84), new(104, 64), soft, () => SetBet(game.Player.Money / 10), Free); Make("1/2", new(148, 84), new(104, 64), soft, () => SetBet(game.Player.Money / 2), Free);
            Make("MAX", new(262, 84), new(228, 64), Palette.Red, Max, Free, 38);
            money = Hud.Text(root, "", 24, Palette.Cream, TextAnchor.MiddleLeft, new(36, 42), new(460, 34));
            // Colours
            string[] names = { "RED", "BLACK", "GREEN" };
            for (int i = 0; i < 3; i++)
            {
                var f = (Field)i; float x = 540 + i * 206;
                rims[i] = hud.Box(root, new(x - 6, 78), new(204, 158), Gold).GetComponent<Image>();
                Make(names[i], new(x, 84), new(192, 146), Color.Lerp(Paint[i], Color.white, i == 1 ? 0.12f : 0), () => Choose(f), Free, 36);
                UpgradeMenu.Title(root, "x " + Pays(f), 30, Gold, TextAnchor.MiddleCenter, new(x, 92), new(192, 40));
            }
            Make("SPIN", new(1176, 144), new(290, 92), Gold, () => Spin(), Free, 52, new Color(0.17f, 0.06f, 0.08f)); spin = buttons[^1].Area.GetComponentInChildren<Text>();
            Make("LEAVE", new(1176, 76), new(290, 56), soft, StandUp, () => true, 28);
            // What came before
            for (int i = 0; i < 9; i++)
            {
                var b = hud.Box(root, new(548 + i * 66, 38), new(58, 34), dark); past.Add((b.GetComponent<Image>(), UpgradeMenu.Title(b, "", 22, Palette.Cream, TextAnchor.MiddleCenter, new(2, 1), new(54, 32))));
            }
            var says = hud.Box(root, new(300, 304), new(900, 72), dark);
            message = UpgradeMenu.Title(says, "", 36, Palette.Cream, TextAnchor.MiddleCenter, new(14, 4), new(872, 64));
        }

        long Step() { long s = 1; while (s * 20 <= Math.Max(Bet, 1)) s *= 10; return s; }
        void Say(string s) { if (message) message.text = s; }

        void Panel()
        {
            money.text = "You have " + Upgrades.Short(game.Player.Money);
            long shown = Spinning ? stake : Bet;
            bet.text = shown < 1000000 ? "$" + shown.ToString("N0") : Upgrades.Short(shown);
            for (int i = 0; i < 3; i++) rims[i].enabled = (int)(Spinning ? staked : Choice) == i;
            for (int i = 0; i < past.Count; i++)
            {
                bool has = i < history.Count; past[i].box.enabled = has;
                past[i].number.text = has ? history[i].ToString() : "";
                if (has) past[i].box.color = Color.Lerp(Paint[(int)ColorOf(history[i])], Color.white, 0.12f);
            }
            var m = Mouse.current; var k = Keyboard.current;
            var at = m != null ? m.position.ReadValue() : new Vector2(-1, -1);
            Action act = null;
            foreach (var b in buttons)
            {
                bool can = b.Can(), over = RectTransformUtility.RectangleContainsScreenPoint(b.Area, at, null);
                if (over && !b.Over && can) game.Sfx.Ui("hover", 0.7f);
                b.Over = over;
                b.Face.color = !can ? Color.Lerp(b.Normal, new Color(0.13f, 0.05f, 0.09f), 0.6f) : over ? Color.Lerp(b.Normal, Color.white, 0.18f) : b.Normal;
                b.Area.localScale = Vector3.one * (over && can ? 1.03f : 1);
                if (over && can && m != null && m.leftButton.wasPressedThisFrame && Time.time > opened + 0.15f) act = b.Click;
            }
            if (k != null && Time.time > opened + 0.15f && (k.escapeKey.wasPressedThisFrame || Keys.Hit(Act.Use))) act = StandUp;
            act?.Invoke();
        }

        public Vector2 Middle(string label)
        {
            foreach (var b in buttons) if (b.Area.GetComponentInChildren<Text>().text == label) return RectTransformUtility.WorldToScreenPoint(null, b.Area.TransformPoint(b.Area.rect.center));
            return new(-1, -1);
        }

        /// The camera leans over the table; while the ball rolls it moves closer to the wheel.
        public void Film(Camera cam)
        {
            float close = Spinning ? Mathf.SmoothStep(0, 1, Mathf.Min(clock * 0.7f, (Settle + 0.3f - clock) * 2)) : 0;
            var from = table.TransformPoint(Vector3.Lerp(new(0.15f, 2.12f, -1.35f), new(-0.70f, 1.95f, -0.78f), close));
            var at = table.TransformPoint(Vector3.Lerp(new(0.15f, 0.66f, -0.06f), new(-0.92f, 0.72f, -0.10f), close));
            float k = 1 - Mathf.Exp(-7 * Time.deltaTime);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(cam.transform.position, from, k), Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(at - from), k));
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 58, k);
        }

        // ---------- every frame ----------

        void Update()
        {
            if (!game.Playing) return;
            if (buttons.Count == 0) FillPanel();
            var me = game.Player.transform.position;
            float away = Flat(me - DoorPoint); bool inside = Inside(me);
            // Once you are a member, the door opens by itself.
            if (game.World.Casino) { if (away < 3.2f && me.z < DoorPoint.z + 2 && !game.Player.Ride) Swing(true); else if (away > 7 && !inside) Swing(false); }
            swing = Mathf.MoveTowards(swing, Open ? 1 : 0, Time.deltaTime * 0.9f);
            float s = Mathf.SmoothStep(0, 1, swing) * 80;
            doorL.localRotation = Quaternion.Euler(0, -s, 0); doorR.localRotation = Quaternion.Euler(0, s, 0);
            doorWall.enabled = swing < 0.6f;
            if (swing <= 0 && !Open && !inside && !Spinning && room.gameObject.activeSelf) room.gameObject.SetActive(false);

            // Who listens at the door can hear that something is going on in there.
            if (inside) game.Sfx.Tune("music_casino", 0.42f);
            else if (away < 9) game.Sfx.Tune("music_casino", Mathf.Lerp(0.42f, 0.32f, swing) * Mathf.Pow(1 - away / 9, 1.3f) + 0.01f, swing);
            if (room.gameObject.activeSelf)
            {
                float t = Time.time;
                croupier.localPosition = new(-0.45f, Mathf.Abs(Mathf.Sin(t * (t < cheer ? 9 : 2.9f))) * (t < cheer ? 0.10f : 0.025f), 1.72f);
                croupier.localRotation = Quaternion.Euler(0, 180 + Mathf.Sin(t * 0.8f) * 9, Mathf.Sin(t * 1.95f) * 3);
                glow.color = Color.HSVToRGB(t * 0.13f % 1, 0.55f, 1);
                Turn();
            }
            else if (Spinning && (clock += Time.deltaTime) >= Settle) Finish();       // a friend's bet, far away from here
            if (Playing) Panel();
        }
    }
}

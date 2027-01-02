using UnityEngine;
using UnityEngine.UI;

namespace Sahara
{
    public class Hud : MonoBehaviour
    {
        public string Prompt;
        SaharaGame game;
        Canvas canvas;
        Sprite round;
        Text loot, rest;
        Vector3 lastSand;
        bool sandLeft;
        float nextSearch;
        Text crew, money, tool, load, prompt, toast, baseDistance, baseIcon;
        RectTransform fill, baseMarker, toastBox, promptBox, moneyBox;
        Image fillImage;
        readonly RectTransform[] ticks = new RectTransform[36];
        readonly System.Collections.Generic.List<Text> mates = new();
        float toastUntil, pop;
        double shownMoney; long lastMoney;

        public void Build(SaharaGame g, Camera cam)
        {
            game = g;
            round = RoundSprite();
            canvas = Screen(gameObject, 0);

            var root = (RectTransform)transform;
            // Bottom left: bag
            var bag = Panel(root, new(0, 0), new(40, 40), new(430, 130), Palette.Blue);
            tool = Text(bag, "", 30, Palette.Yellow, TextAnchor.MiddleLeft, new(24, 78), new(390, 40));
            var bar = Box(bag, new(24, 46), new(382, 26), Palette.Navy);
            fill = Box(bar, new(3, 3), new(376, 20), Palette.Yellow);
            fillImage = fill.GetComponent<Image>();
            load = Text(bag, "", 24, Palette.Cream, TextAnchor.MiddleLeft, new(24, 8), new(390, 34));
            // Bottom right: money
            moneyBox = Panel(root, new(1, 0), new(-40, 40), new(300, 96), Palette.Yellow);
            money = Text(moneyBox, "$0", 52, Palette.Navy, TextAnchor.MiddleCenter, new(10, 8), new(280, 80));
            crew = Text(root, "", 21, Palette.Cream, TextAnchor.MiddleRight, Vector2.zero, new(460, 28));
            Anchor(crew.rectTransform, new(1, 0), new(-46, 142)); Shadow(crew);
            // Prompts
            promptBox = Panel(root, new(0.5f, 0), new(0, 192), new(860, 66), Palette.Cream);
            prompt = Text(promptBox, "", 30, Palette.Navy, TextAnchor.MiddleCenter, new(10, 4), new(840, 58));
            toastBox = Panel(root, new(0.5f, 1), new(0, -214), new(560, 44), Palette.Red);
            toast = Text(toastBox, "", 20, Palette.Cream, TextAnchor.MiddleCenter, new(14, 6), new(532, 34));
            // Crosshair
            Anchor(Box(root, Vector2.zero, new(10, 10), Palette.Cream), new(0.5f, 0.5f), Vector2.zero);

            BuildCompass(root);
        }

        /// The settings every screen-filling canvas of this game shares.
        public static Canvas Screen(GameObject go, int order)
        {
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order;
            var s = go.AddComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new(1920, 1080); s.matchWidthOrHeight = 0.5f;
            return c;
        }

        void BuildCompass(RectTransform root)
        {
            for (int i = 0; i < ticks.Length; i++)
            {
                bool big = i % 9 == 0;
                ticks[i] = Box(root, Vector2.zero, new(big ? 6 : 3, big ? 26 : 13), Palette.Cream);
                Anchor(ticks[i], new(0.5f, 1), Vector2.zero);
                if (!big) continue;
                var t = Text(ticks[i], new[] { "N", "E", "S", "W" }[i / 9], 24, Palette.Cream, TextAnchor.MiddleCenter, new(-20, -34), new(46, 30));
                Shadow(t);
            }
            baseIcon = Text(root, "BASE", 26, Palette.Yellow, TextAnchor.MiddleCenter, Vector2.zero, new(160, 32));
            baseMarker = baseIcon.rectTransform;
            Anchor(baseMarker, new(0.5f, 1), Vector2.zero);
            Shadow(baseIcon);
            baseDistance = Text(baseMarker, "", 22, Palette.Cream, TextAnchor.MiddleCenter, new(0, -26), new(160, 28));
            Shadow(baseDistance);
            loot = Text(root, "", 24, Palette.Mint, TextAnchor.MiddleCenter, Vector2.zero, new(240, 32));
            Anchor(loot.rectTransform, new(0.5f, 1), Vector2.zero);
            Shadow(loot);
            rest = Text(root, "", 26, Palette.Cream, TextAnchor.MiddleCenter, Vector2.zero, new(300, 32));
            Anchor(rest.rectTransform, new(0.5f, 1), Vector2.zero);
            Shadow(rest);
        }

        public void Toast(string message)
        {
            toast.text = message;
            // Small, and only as wide as it has to be
            float w = Mathf.Clamp(toast.preferredWidth + 44, 180, 860);
            toastBox.sizeDelta = new(w, 44); ((RectTransform)toastBox.GetChild(0)).sizeDelta = new(w - 10, 30); toast.rectTransform.sizeDelta = new(w - 28, 34);
            toastUntil = Time.time + 3.6f;
        }

        public bool Visible { set => canvas.enabled = value; }

        void LateUpdate()
        {
            if (!game.Playing) return;
            var p = game.Player;
            tool.text = p.GearName.ToUpperInvariant();
            load.text = $"{p.Load:N0} / {p.Capacity:N0} L of sand{(p.Lap > 1 ? $"  +{p.Lap:N0} in your bag" : "")}";
            fill.sizeDelta = new Vector2(Mathf.Max(0, 376 * p.Fullness), 20);
            fill.gameObject.SetActive(p.Fullness > 0.03f);
            fillImage.color = p.Fullness > 0.98f && Time.time % 0.4f < 0.2f ? Palette.Red : Palette.Yellow;

            if (p.Money - lastMoney > p.TeamRate * 0.5) pop = 1;      // what trickles in from the crew does not make it jump
            lastMoney = p.Money;
            pop = Mathf.MoveTowards(pop, 0, Time.deltaTime * 5);
            shownMoney += (p.Money - shownMoney) * Mathf.Clamp01(12 * Time.deltaTime);
            if (System.Math.Abs(shownMoney - p.Money) < 0.6) shownMoney = p.Money;
            money.text = shownMoney < 1e10 ? "$" + System.Math.Round(shownMoney).ToString("N0") : Upgrades.Short(shownMoney);
            crew.text = p.TeamRate >= 1 ? $"robots and helpers:  +{Upgrades.Short(System.Math.Round(p.TeamRate))} per second" : "";
            moneyBox.localScale = Vector3.one * (1 + pop * 0.12f);

            promptBox.gameObject.SetActive(!string.IsNullOrEmpty(Prompt));
            prompt.text = Prompt;
            float left = toastUntil - Time.time;
            toastBox.gameObject.SetActive(left > 0);
            toastBox.localScale = Vector3.one * Mathf.Clamp01(Mathf.Min(left * 6, (3.6f - left) * 8));

            float yaw = p.CameraYaw;
            for (int i = 0; i < ticks.Length; i++) Place(ticks[i], i * 10, yaw, -24);
            // With sand on you the compass leads to the conveyor, otherwise to the upgrades.
            var to = (p.Load + p.Lap > 0 ? Basecamp.SellPoint : Basecamp.BuyPoint) - p.transform.position;
            baseIcon.text = p.Load + p.Lap > 0 ? "SELL" : "BASE";
            float dist = new Vector2(to.x, to.z).magnitude;
            Place(baseMarker, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, yaw, -88, true);
            baseDistance.text = $"{dist:0} m";

            // Friends stand above the scale
            int f = 0;
            foreach (var friend in game.Net.Friends)
            {
                if ((friend.transform.position - p.transform.position).sqrMagnitude < 225) continue;      // close enough to see
                if (f == mates.Count)
                {
                    var t = Text((RectTransform)transform, "", 26, Palette.Pink, TextAnchor.MiddleCenter, Vector2.zero, new(260, 30));
                    Anchor(t.rectTransform, new(0.5f, 1), Vector2.zero); Shadow(t); mates.Add(t);
                }
                var there = friend.transform.position - p.transform.position; var label = mates[f++];
                label.text = $"{friend.Name} {new Vector2(there.x, there.z).magnitude:0} m";
                label.color = Color.Lerp(Mascots.All[friend.Mascot].Skin, Color.white, 0.6f);
                Place(label.rectTransform, Mathf.Atan2(there.x, there.z) * Mathf.Rad2Deg, yaw, 4, true);
            }
            for (; f < mates.Count; f++) mates[f].gameObject.SetActive(false);

            // Near the end the compass points to the closest sand that is left.
            if (game.CleanPercent > 90 && !game.World.Done)
            {
                if (Time.time > nextSearch) { nextSearch = Time.time + 0.5f; sandLeft = game.Sand.NearestSand(p.transform.position, out lastSand); }
            }
            else sandLeft = false;
            rest.gameObject.SetActive(sandLeft);
            if (sandLeft)
            {
                var way = lastSand - p.transform.position;
                rest.text = $"SAND LEFT {new Vector2(way.x, way.z).magnitude:0} m";
                Place(rest.rectTransform, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, yaw, -136, true);
            }

            // Something for the museum is close.
            bool nose = game.Finds.Nearest(p.transform.position, out var smell) && new Vector2(smell.x - p.transform.position.x, smell.z - p.transform.position.z).magnitude < 45;
            loot.gameObject.SetActive(nose);
            if (nose)
            {
                smell -= p.transform.position;
                loot.text = $"TREASURE {new Vector2(smell.x, smell.z).magnitude:0} m";
                Place(loot.rectTransform, Mathf.Atan2(smell.x, smell.z) * Mathf.Rad2Deg, yaw, -164, true);
            }
        }

        static void Place(RectTransform r, float bearing, float yaw, float y, bool clamp = false)
        {
            float d = Mathf.DeltaAngle(yaw, bearing);
            if (clamp) d = Mathf.Clamp(d, -52, 52);
            bool show = Mathf.Abs(d) <= 55;
            if (r.gameObject.activeSelf != show) r.gameObject.SetActive(show);
            r.anchoredPosition = new Vector2(d * 7.5f, y);
        }

        // ---------- building blocks ----------

        RectTransform Panel(RectTransform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
        {
            var outer = Box(parent, Vector2.zero, size, Palette.Navy);
            Anchor(outer, anchor, pos);
            var inner = Box(outer, new(5, 9), size - new Vector2(10, 14), color);
            inner.name = "Fill";
            return outer;
        }

        public RectTransform Box(RectTransform parent, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject("Box", typeof(RectTransform), typeof(Image));
            var r = (RectTransform)go.transform;
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = r.pivot = Vector2.zero;
            r.anchoredPosition = pos; r.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = round; img.type = Image.Type.Sliced; img.color = color; img.raycastTarget = false;
            img.pixelsPerUnitMultiplier = Mathf.Max(1, 40 / Mathf.Min(size.x, size.y));
            return r;
        }

        public static Text Text(RectTransform parent, string s, int size, Color c, TextAnchor a, Vector2 pos, Vector2 box)
        {
            var t = Kit.Label(parent, s, size, c, a);
            var r = t.rectTransform;
            r.anchorMin = r.anchorMax = r.pivot = Vector2.zero;
            r.anchoredPosition = pos; r.sizeDelta = box;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.resizeTextMaxSize = size;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            return t;
        }

        static void Anchor(RectTransform r, Vector2 anchor, Vector2 pos)
        {
            r.anchorMin = r.anchorMax = r.pivot = anchor;
            r.anchoredPosition = pos;
        }

        static void Shadow(Text t)
        {
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = Palette.Navy; o.effectDistance = new(2, -2);
        }

        static Sprite RoundSprite()
        {
            const int S = 64, R = 20;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false);
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = Mathf.Max(0, Mathf.Max(R - x - 0.5f, x + 0.5f - (S - R)));
                    float dy = Mathf.Max(0, Mathf.Max(R - y - 0.5f, y + 0.5f - (S - R)));
                    tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(R - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f)));
                }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, S, S), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect, Vector4.one * R);
        }
    }
}

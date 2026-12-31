using UnityEngine;
using UnityEngine.UI;

namespace Sahara
{
    /// The five slots at the bottom: your tool, and what you have picked up.
    public class Hotbar : MonoBehaviour
    {
        class Slot { public RectTransform Root; public Image Edge, Face; public RawImage Picture; public Text Number, Count; public float Lift; public string Shown = ""; }
        static readonly Color Empty = new(0.05f, 0.06f, 0.10f, 0.42f), EmptyEdge = new(1, 1, 1, 0.22f), Full = new(0.10f, 0.12f, 0.20f, 0.72f), Chosen = new(0.17f, 0.45f, 0.98f, 0.96f), ChosenEdge = new(0.72f, 0.86f, 1, 1);
        const float Size = 92, Gap = 12;
        readonly Slot[] slots = new Slot[PlayerController.Slots];
        SaharaGame game;
        Text title;
        float titleUntil;
        int lastSlot = -1; string lastName = "";

        public void Build(SaharaGame g, Hud hud, RectTransform root)
        {
            game = g;
            var bar = UpgradeMenu.Rect("Inventory", root);
            bar.anchorMin = bar.anchorMax = bar.pivot = new(0.5f, 0); bar.anchoredPosition = new(0, 34); bar.sizeDelta = new(slots.Length * (Size + Gap) - Gap, Size);
            for (int i = 0; i < slots.Length; i++)
            {
                var s = slots[i] = new Slot();
                s.Edge = hud.Box(bar, new(i * (Size + Gap), 0), new(Size, Size), EmptyEdge).GetComponent<Image>();
                s.Root = s.Edge.rectTransform; s.Root.pivot = new(0.5f, 0); s.Root.anchoredPosition += new Vector2(Size / 2, 0);
                s.Edge.pixelsPerUnitMultiplier = 0.9f;
                s.Face = hud.Box(s.Root, new(3, 3), new(Size - 6, Size - 6), Empty).GetComponent<Image>(); s.Face.pixelsPerUnitMultiplier = 1;
                var pic = UpgradeMenu.Rect("Picture", s.Root); pic.anchorMin = pic.anchorMax = pic.pivot = Vector2.zero; pic.anchoredPosition = new(10, 8); pic.sizeDelta = Vector2.one * (Size - 20);
                s.Picture = pic.gameObject.AddComponent<RawImage>(); s.Picture.raycastTarget = false; s.Picture.enabled = false;
                s.Number = UpgradeMenu.Title(s.Root, (i + 1).ToString(), 21, Palette.Cream, TextAnchor.UpperLeft, new(10, Size - 34), new(30, 28)); Line(s.Number);
                s.Count = UpgradeMenu.Title(s.Root, "", 23, Palette.Yellow, TextAnchor.LowerRight, new(Size - 58, 4), new(50, 30)); Line(s.Count);
            }
            title = UpgradeMenu.Title(root, "", 25, Palette.Cream, TextAnchor.MiddleCenter, Vector2.zero, new(620, 34)); Line(title);
            var t = title.rectTransform; t.anchorMin = t.anchorMax = t.pivot = new(0.5f, 0); t.anchoredPosition = new(0, 146);
        }

        static void Line(Text t) { var o = t.gameObject.AddComponent<Outline>(); o.effectColor = new(0.03f, 0.04f, 0.10f, 0.9f); o.effectDistance = new(2, -2); }

        void LateUpdate()
        {
            if (!game.Playing) return;
            var p = game.Player;
            for (int i = 0; i < slots.Length; i++)
            {
                var s = slots[i];
                bool on = p.Slot == i, filled = i == 0 || i <= p.Pockets.Count;
                string path = !filled ? "" : i > 0 ? "Fun/Find" + p.Pockets[i - 1].kind : p.Tier == 0 ? "Cast/HandOpenR" : Tools.ModelPath(p.Tier);
                if (s.Shown != path)
                {
                    s.Shown = path; s.Picture.enabled = filled;
                    if (filled) s.Picture.texture = Icons.Of(path, i > 0 ? 155 : p.Tier == 0 ? 200 : 118, i == 0 && p.Tier == 0 ? Mascots.Skin(p.Body.Info) : null);
                    if (i > 0 && filled) s.Lift = 1.6f;
                }
                int count = i > 0 && filled ? p.Pockets[i - 1].count : 0;
                s.Count.text = count > 1 ? "x" + count : "";
                s.Face.color = on ? Chosen : filled ? Full : Empty;
                s.Edge.color = on ? ChosenEdge : i > 0 && filled ? FindInfo.Colors[FindInfo.All[p.Pockets[i - 1].kind].Rarity] : EmptyEdge;
                s.Lift = Mathf.Lerp(s.Lift, on ? 1 : 0, 1 - Mathf.Exp(-14 * Time.unscaledDeltaTime));
                s.Root.anchoredPosition = new(s.Root.anchoredPosition.x, 12 * s.Lift); s.Root.localScale = Vector3.one * (1 + 0.10f * s.Lift);
            }
            string name = p.Slot == 0 ? p.Tool.Name : FindInfo.All[p.Pockets[p.Slot - 1].kind].Name;
            if (p.Slot != lastSlot || name != lastName) { if (lastSlot >= 0) titleUntil = Time.time + 1.8f; lastSlot = p.Slot; lastName = name; title.text = name; }
            float left = titleUntil - Time.time;
            title.color = new(Palette.Cream.r, Palette.Cream.g, Palette.Cream.b, string.IsNullOrEmpty(game.Hud.Prompt) ? Mathf.Clamp01(left * 3) : 0);
        }
    }
}

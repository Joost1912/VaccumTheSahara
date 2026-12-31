using UnityEngine;
using UnityEngine.UI;

namespace Sahara
{
    /// Hold the emote key, move the mouse towards one of the eight, let go.
    public class EmoteWheel : MonoBehaviour
    {
        public static readonly (string name, Color color)[] All =
        {
            ("WAVE", new(1f, 0.79f, 0.10f)), ("DANCE", new(1f, 0.45f, 0.65f)), ("LAUGH", new(0.35f, 0.85f, 0.65f)), ("FLEX", new(0.95f, 0.35f, 0.25f)),
            ("FACEPALM", new(0.62f, 0.64f, 0.72f)), ("NAP", new(0.40f, 0.60f, 1f)), ("SPIN", new(0.70f, 0.42f, 1f)), ("VACUUM SOLO", new(1f, 0.55f, 0.15f))
        };
        const float Radius = 245;
        SaharaGame game;
        Canvas canvas;
        RectTransform root, needle;
        Text title;
        readonly Image[] plates = new Image[All.Length];
        readonly Text[] labels = new Text[All.Length];
        Vector2 pull;
        int chosen = -1;
        float grown;

        public bool Open { get; private set; }
        public int Chosen => chosen;

        public void Build(SaharaGame g, Hud hud)
        {
            game = g;
            canvas = Hud.Screen(gameObject, 3); canvas.enabled = false;
            root = UpgradeMenu.Rect("Wheel", (RectTransform)transform);
            root.anchorMin = root.anchorMax = root.pivot = Vector2.one * 0.5f; root.sizeDelta = Vector2.zero;
            var disc = UpgradeMenu.Rect("Disc", root); disc.sizeDelta = Vector2.one * 760;
            var di = disc.gameObject.AddComponent<Image>(); di.raycastTarget = false; di.color = new(0.05f, 0.05f, 0.12f, 0.62f);
            di.sprite = UpgradeMenu.Drawn(256, (x, y) => { float r = Mathf.Sqrt(x * x + y * y); return Mathf.Clamp01((0.98f - r) * 60) * Mathf.Clamp01((r - 0.26f) * 60); });
            needle = UpgradeMenu.Rect("Needle", root); needle.sizeDelta = Vector2.one * 26;
            needle.gameObject.AddComponent<Image>().sprite = UpgradeMenu.Drawn(32, (x, y) => Mathf.Clamp01((0.9f - Mathf.Sqrt(x * x + y * y)) * 10));
            for (int i = 0; i < All.Length; i++)
            {
                float a = i * Mathf.PI / 4;
                var p = hud.Box(root, Vector2.zero, new(196, 78), All[i].color); p.pivot = Vector2.one * 0.5f; p.anchorMin = p.anchorMax = Vector2.one * 0.5f;
                p.anchoredPosition = new(Mathf.Sin(a) * Radius * 1.12f, Mathf.Cos(a) * Radius);
                plates[i] = p.GetComponent<Image>();
                labels[i] = UpgradeMenu.Title(p, All[i].name, 27, Palette.Navy, TextAnchor.MiddleCenter, new(8, 4), new(180, 70));
            }
            title = UpgradeMenu.Title(root, "", 30, Palette.Cream, TextAnchor.MiddleCenter, Vector2.zero, new(170, 80));
            title.rectTransform.anchorMin = title.rectTransform.anchorMax = title.rectTransform.pivot = Vector2.one * 0.5f; title.rectTransform.anchoredPosition = Vector2.zero;
        }

        /// Called while the player reads the keys. True while the mouse belongs to the wheel.
        public bool Turn(bool held, Vector2 mouse)
        {
            if (held && !Open) { Open = true; pull = Vector2.zero; chosen = -1; grown = 0; canvas.enabled = true; game.Sfx.Ui("open", 0.35f, 1.3f); }
            if (!Open) return false;
            if (!held)
            {
                Shut();
                if (chosen >= 0) game.Player.Emote(chosen);
                return true;
            }
            pull = Vector2.ClampMagnitude(pull + mouse * 1.1f, 130);
            int now = pull.magnitude < 38 ? -1 : Mathf.RoundToInt(Mathf.Atan2(pull.x, pull.y) / (Mathf.PI / 4) + 8) % 8;
            if (now != chosen && now >= 0) game.Sfx.Ui("hover", 0.8f, 0.9f + now * 0.05f);
            chosen = now;
            return true;
        }

        public void Shut() { Open = false; canvas.enabled = false; }

        void LateUpdate()
        {
            if (!Open) return;
            if (game.Busy) { Shut(); return; }
            grown = Mathf.MoveTowards(grown, 1, Time.deltaTime * 8);
            root.localScale = Vector3.one * Mathf.SmoothStep(0.6f, 1, grown);
            needle.anchoredPosition = pull;
            title.text = chosen < 0 ? "EMOTE" : All[chosen].name;
            for (int i = 0; i < plates.Length; i++)
            {
                bool on = i == chosen;
                plates[i].color = on ? All[i].color : Color.Lerp(All[i].color, new Color(0.10f, 0.10f, 0.20f), 0.62f);
                labels[i].color = on ? Palette.Navy : Palette.Cream;
                plates[i].rectTransform.localScale = Vector3.Lerp(plates[i].rectTransform.localScale, Vector3.one * (on ? 1.18f : 1), Time.deltaTime * 16);
            }
        }
    }
}

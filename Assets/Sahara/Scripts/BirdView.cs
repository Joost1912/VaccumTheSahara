using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Sahara
{
    /// One key, and you see your whole desert from above: how far you are, and later what is hidden under the sand.
    /// You cannot fly around; the world goes on below.
    public class BirdView : MonoBehaviour
    {
        const float Rise = 1.5f, View = 9;
        SaharaGame game;
        Camera cam;
        Canvas canvas;
        CanvasGroup fade;
        RectTransform you, home;
        Text percent, title, hint, facts;
        float k, near, far, view, fog;
        Vector3 from; Quaternion turn;
        bool back;
        readonly List<Renderer> hidden = new();

        public bool Running { get; private set; }
        public bool Arrived => Running && k >= 1;
        public int ClosedFrame { get; private set; } = -1;

        public void Build(SaharaGame g, Hud hud)
        {
            game = g; cam = Camera.main;
            canvas = Hud.Screen(gameObject, 2); canvas.enabled = false;
            fade = gameObject.AddComponent<CanvasGroup>();
            var root = (RectTransform)transform;
            Text Line(string s, int size, Color c, Vector2 anchor, Vector2 at, Vector2 box)
            {
                var t = UpgradeMenu.Title(root, s, size, c, TextAnchor.MiddleCenter, Vector2.zero, box);
                var r = t.rectTransform; r.anchorMin = r.anchorMax = r.pivot = anchor; r.anchoredPosition = at;
                var o = t.gameObject.AddComponent<Outline>(); o.effectColor = Palette.Navy; o.effectDistance = new(3, -3);
                return t;
            }
            title = Line("", 40, Palette.Cream, new(0.5f, 1), new(0, -22), new(1400, 56));
            percent = Line("", 76, Palette.Yellow, new(0.5f, 1), new(0, -76), new(1400, 92));
            facts = Line("", 28, Palette.Cream, new(0.5f, 0), new(0, 66), new(1500, 42));
            hint = Line("", 26, Palette.Cream, new(0.5f, 0), new(0, 22), new(900, 40));
            RectTransform Pin(string label, Color c)
            {
                var pin = UpgradeMenu.Rect(label, root); pin.anchorMin = pin.anchorMax = Vector2.zero; pin.pivot = new(0.5f, 0); pin.sizeDelta = new(150, 78);
                var tip = UpgradeMenu.Rect("Tip", pin); tip.anchorMin = tip.anchorMax = new(0.5f, 0); tip.pivot = new(0.5f, 0); tip.sizeDelta = new(34, 30);
                var ti = tip.gameObject.AddComponent<Image>(); ti.sprite = UpgradeMenu.Drawn(64, (x, y) => Mathf.Clamp01(((y + 1) * 0.5f - Mathf.Abs(x)) * 20)); ti.color = c; ti.raycastTarget = false;
                var box = hud.Box(pin, new(20, 26), new(110, 44), c);
                UpgradeMenu.Title(box, label, 26, Palette.Navy, TextAnchor.MiddleCenter, new(4, 2), new(102, 40));
                return pin;
            }
            home = Pin("BASE", Palette.Yellow); you = Pin("YOU", Palette.Mint);
        }

        float Height()
        {
            float t = Mathf.Tan(View / 2 * Mathf.Deg2Rad);
            return Mathf.Max(Terrain.Depth / 2f / t * 1.34f, Terrain.Width / 2f / (t * cam.aspect) * 1.05f);
        }

        public void Begin()
        {
            if (Running || !game.Playing || game.Finale.Running) return;
            Running = true; back = false; k = 0;
            from = cam.transform.position; turn = cam.transform.rotation;
            near = cam.nearClipPlane; far = cam.farClipPlane; view = cam.fieldOfView; fog = RenderSettings.fogDensity;
            game.Hud.Visible = false; game.Wheel.Shut();
            game.Sfx.Play("whoosh", 0.8f);
        }

        public void End()
        {
            if (!Running) return;
            Running = false; ClosedFrame = Time.frameCount; canvas.enabled = false;
            if (game.Sand.Overview) game.Sand.Overview = false;
            Show(true);
            game.Sand.GroundMaterial.SetFloat("_Flat", 0);
            RenderSettings.fogDensity = fog;
            cam.nearClipPlane = near; cam.farClipPlane = far; cam.fieldOfView = view;
            game.Hud.Visible = true;
        }

        /// Rocks and cacti are too small to see from up there, but they would throw long shadows on the picture.
        void Show(bool on)
        {
            if (on) { foreach (var r in hidden) if (r) r.enabled = true; hidden.Clear(); return; }
            foreach (var root in new Component[] { game.Robots, game.Helpers, game.Finds, game.Player, game.Net })
                foreach (var r in root.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; hidden.Add(r); }
        }

        /// Called by the player's camera code, last thing every frame.
        public void Film()
        {
            var keys = Keyboard.current;
            if (keys != null && !game.Main.Open && k > 0.1f && !back && (Keys.Hit(Act.Map) || keys.escapeKey.wasPressedThisFrame || Keys.Hit(Act.Use))) Return();
            k = Mathf.Clamp01(k + (back ? -1.7f : 1) * Mathf.Min(Time.unscaledDeltaTime, 0.05f) / Rise);
            if (back && k <= 0) { End(); return; }

            float s = k * k * (3 - 2 * k), top = Height(), start = Mathf.Max(2, from.y);
            var p = Vector3.Lerp(from, Terrain.Centre + new Vector3(0, 0, Terrain.Depth * 0.02f), Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.1f, 1, k)));
            p.y = start * Mathf.Pow(top / start, s);
            cam.transform.SetPositionAndRotation(p, Quaternion.Slerp(turn, Quaternion.LookRotation(Vector3.down, Vector3.forward), Mathf.SmoothStep(0, 1, k / 0.5f)));
            cam.fieldOfView = 2 * Mathf.Atan(Mathf.Lerp(Mathf.Tan(view / 2 * Mathf.Deg2Rad), Mathf.Tan(View / 2 * Mathf.Deg2Rad), Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.4f, 1, k)))) * Mathf.Rad2Deg;
            cam.nearClipPlane = Mathf.Max(near, Mathf.Min(p.y - 90, 600) * 0.5f); cam.farClipPlane = 9000;
            RenderSettings.fogDensity = fog * Mathf.Pow(1 - Mathf.Clamp01(k * 1.8f), 2);
            game.Sand.GroundMaterial.SetFloat("_Flat", 0.65f * k);
            bool high = k > 0.45f;
            if (high != game.Sand.Overview) { game.Sand.Overview = high; Show(!high); }

            canvas.enabled = k > 0.6f && !game.Main.Open;
            fade.alpha = Mathf.InverseLerp(0.7f, 1, k);
            title.text = (game.World.Name ?? "Sahara").ToUpperInvariant() + " FROM ABOVE";
            double c = game.CleanPercent;
            percent.text = c >= 10 ? $"{c:0.00} % CLEAN" : c >= 0.1 ? $"{c:0.000} % CLEAN" : $"{c:0.00000} % CLEAN";
            facts.text = $"{game.Mountains.Count} of {game.Mountains.Total} mountains flat        {game.Base.Museum.Count} of {FindInfo.All.Length} exhibits        {game.Finds.Remaining} finds still buried";
            hint.text = $"{Keys.Tag(Act.Map)}  Back down";
            Put(you, game.Player.transform.position); Put(home, Vector3.up * 2);
            // Standing at the base? Then one of the two steps aside.
            bool together = new Vector2(game.Player.transform.position.x, game.Player.transform.position.z).magnitude < 75;
            you.localRotation = Quaternion.identity;
            you.pivot = together ? new(0.5f, 1) : new(0.5f, 0);
            you.localScale = new(1, together ? -1 : 1, 1); foreach (RectTransform r in you) if (r.name == "Box") r.localScale = new(1, together ? -1 : 1, 1);
            foreach (RectTransform r in you) if (r.name == "Box") r.anchoredPosition = new(20, together ? 70 : 26);
        }

        public void Return() { if (back) return; back = true; game.Sfx.Play("whoosh_down", 0.7f); }

        void Put(RectTransform pin, Vector3 at)
        {
            var s = cam.WorldToViewportPoint(at); var size = ((RectTransform)transform).rect.size;
            pin.anchoredPosition = new Vector2(s.x * size.x, s.y * size.y + 3);
        }
    }
}

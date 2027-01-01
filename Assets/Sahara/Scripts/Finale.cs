using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Sahara
{
    /// The desert is clean: the camera rises straight up until the whole map is one picture.
    public class Finale : MonoBehaviour
    {
        public bool Running { get; private set; }
        public bool Arrived => Running && time > Rise;
        public const float Part = 0.995f;            // from here on the last scattered crumbs are taken away for free

        const float Rise = 14, View = 7;      // very high with a long lens, so that mountains do not lean outwards
        SaharaGame game;
        Camera cam;
        Canvas canvas;
        Text hint;
        float time, near, far, view, fog;
        Vector3 from;
        bool sung;
        Quaternion turn;
        readonly List<Renderer> hidden = new();
        readonly List<Behaviour> off = new();

        public void Build(SaharaGame g)
        {
            game = g; cam = Camera.main;
            canvas = Hud.Screen(gameObject, 5);
            hint = Hud.Text((RectTransform)transform, "[E]  Back to the desert floor        [ESC]  Menu", 30, Palette.Cream, TextAnchor.MiddleCenter, Vector2.zero, new(1100, 50));
            var r = hint.rectTransform; r.anchorMin = r.anchorMax = r.pivot = new(0.5f, 0); r.anchoredPosition = new(0, 26);
            var o = hint.gameObject.AddComponent<Outline>(); o.effectColor = Palette.Navy; o.effectDistance = new(3, -3);
            canvas.enabled = false;
        }

        /// How high the camera has to be to see the whole map, whatever the shape of the window.
        float Height()
        {
            float t = Mathf.Tan(View / 2 * Mathf.Deg2Rad);
            return Mathf.Max(Terrain.Depth / 2f / t, Terrain.Width / 2f / (t * cam.aspect)) * 1.05f;
        }

        public void Begin()
        {
            if (Running) return;
            Running = true; time = 0; game.Sfx.Play("whoosh", 0.7f, 0.6f, 0); sung = false;
            game.Sand.ClearRest();
            game.Sand.ShowBaseSand(false);
            game.Scenery.Tidy();
            from = cam.transform.position; turn = cam.transform.rotation;
            near = cam.nearClipPlane; far = cam.farClipPlane; view = cam.fieldOfView; fog = RenderSettings.fogDensity;
            game.Hud.Visible = false;
        }

        // Base, machines and player would cover a few pixels, so they step aside once the camera is high up.
        void Hide()
        {
            foreach (var root in new Component[] { game.Base, game.Robots, game.Helpers, game.Player, game.Finds, game.Net })
            {
                foreach (var r in root.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; hidden.Add(r); }
                foreach (var c in root.GetComponentsInChildren<Canvas>()) if (c.enabled) { c.enabled = false; off.Add(c); }
                foreach (var l in root.GetComponentsInChildren<Light>()) if (l.enabled) { l.enabled = false; off.Add(l); }
            }
        }

        public void End()
        {
            if (!Running) return;
            Running = false; canvas.enabled = false;
            foreach (var r in hidden) if (r) r.enabled = true;
            foreach (var b in off) if (b) b.enabled = true;
            hidden.Clear(); off.Clear();
            game.Sand.ShowBaseSand(true);
            game.Sand.GroundMaterial.SetFloat("_Flat", 0);
            RenderSettings.fogDensity = fog;
            cam.nearClipPlane = near; cam.farClipPlane = far; cam.fieldOfView = view;
            game.Hud.Visible = true;
            game.Hud.Toast("BOSS: 100 % clean! Now please do the Gobi.");
        }

        /// Called by the player's camera code, last thing every frame.
        public void Film()
        {
            time += Time.deltaTime;
            float k = Mathf.Clamp01(time / Rise), s = k * k * k * (k * (k * 6 - 15) + 10);
            float top = Height(), start = Mathf.Max(2, from.y);
            var centre = Terrain.Centre;
            var p = Vector3.Lerp(from, centre, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.12f, 0.95f, k)));
            p.y = start * Mathf.Pow(top / start, s);
            cam.transform.SetPositionAndRotation(p, Quaternion.Slerp(turn, Quaternion.LookRotation(Vector3.down, Vector3.forward), Mathf.SmoothStep(0, 1, k / 0.45f)));
            cam.fieldOfView = 2 * Mathf.Atan(Mathf.Lerp(Mathf.Tan(view / 2 * Mathf.Deg2Rad), Mathf.Tan(View / 2 * Mathf.Deg2Rad), Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.45f, 1, k)))) * Mathf.Rad2Deg;
            cam.nearClipPlane = Mathf.Max(near, Mathf.Min(p.y - 60, 300) * 0.5f); cam.farClipPlane = 9000;
            RenderSettings.fogDensity = fog * Mathf.Pow(1 - Mathf.Clamp01(k * 1.6f), 2);
            game.Sand.GroundMaterial.SetFloat("_Flat", Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.35f, 0.9f, k)));
            if (hidden.Count == 0 && p.y > 160) Hide();

            // The whole orchestra, once the picture is there
            if (!sung && time > Rise - 2.6f) { sung = true; game.Sfx.Play("finale", 0.95f, 1, 0); }

            hint.text = $"{Keys.Tag(Act.Use)}  Back to the desert floor        [ESC]  Menu";
            canvas.enabled = Arrived && !game.Main.Open && time > Rise + 2.5f;
            var keys = Keyboard.current;
            if (Arrived && !game.Main.Open && game.Main.ClosedFrame != Time.frameCount && keys != null)
            {
                if (Keys.Hit(Act.Use)) End();
                else if (keys.escapeKey.wasPressedThisFrame) game.Main.Pause();
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Sahara
{
    /// How a tool gets at the sand. Most of them suck. These do not. The numbers go over the net.
    public enum Attack { Suck, Pogo, Hammer, Tuba }

    /// Everything that bangs, rolls and blows: the craters of the pogo stick, the last slam of the hammer and the waves of the tuba.
    /// The one who attacks digs for real (and fills the own bag); everybody else only sees the show, their holes come over the net.
    /// But whoever stands in the way gets thrown through the air.
    public class Attacks : MonoBehaviour
    {
        /// Seconds until the hammer is at full speed, pause after the slam, seconds between two blows into the tuba.
        public const float SwingTime = 1.1f, SwingRest = 0.35f, TubaEvery = 0.7f;
        /// You have to aim, steer and keep the rhythm, so an attack brings more than the same seconds of sucking.
        public const float Bonus = 1.35f;

        class Ring { public Vector3 At; public float Time, Reach, Litres; public int Step; public bool Mine, Shoved; }
        class Gust { public Transform T; public Transform[] Notes; public Vector3 At, Way; public float Time, Litres, Far; public int Step; public bool Mine, Shoved; }

        SaharaGame game;
        readonly List<Ring> rings = new();
        readonly List<Gust> gusts = new();

        public int Busy => rings.Count + gusts.Count;
        public void Build(SaharaGame g) => game = g;

        /// This player attacks. litres: how much it may tear out.
        public void Strike(ToolInfo tool, Vector3 from, Vector3 to, float power, float litres)
        {
            Show(tool, from, to, power, litres, true);
            game.Net.Strike(tool.Attack, from, to, power);
        }

        /// Somebody else attacks.
        public void Watch(Attack kind, Vector3 from, Vector3 to, float power)
        {
            foreach (var t in Tools.All) if (t.Attack == kind && kind != Attack.Suck) { Show(t, from, to, Mathf.Clamp01(power), 0, false); return; }
        }

        void Show(ToolInfo tool, Vector3 from, Vector3 to, float power, float litres, bool mine)
        {
            if (Busy > 40) return;
            switch (tool.Attack)
            {
                case Attack.Pogo:
                    to = Ground(to);
                    float r = tool.Radius * (0.6f + 0.4f * power);
                    if (mine) game.Player.Bite(to, r, litres);
                    // A ring of dust around the hole, so the one who lands can still see something
                    for (int i = 0, n = 14 + (int)(14 * power); i < n; i++) game.Player.Cloud(to + Quaternion.Euler(0, 360f * i / n, 0) * Vector3.forward * (r + 1.2f) + Vector3.up * 0.3f, 1, 0.5f + 0.35f * power, 2 + 2 * power);
                    for (int i = 0; i < 6; i++) game.Player.Burst(to + Quaternion.Euler(0, 60 * i, 0) * Vector3.forward * (r + 0.6f), 1 + (int)(2 * power), 0.35f, 5 + 4 * power);
                    game.Sfx.At("stomp", to, 0.45f + 0.5f * power, 1.3f - 0.4f * power, 80); game.Player.Shake(0.2f + 0.45f * power, to);
                    if (!mine) Throw(to, r * 1.5f, 6 + 4 * power);
                    break;
                case Attack.Hammer:
                    rings.Add(new Ring { At = Ground(to), Reach = tool.Radius * Mathf.Lerp(0.6f, 1.3f, power), Litres = litres, Mine = mine });
                    game.Sfx.At("bonk", to, 0.95f, 1.15f - power * 0.25f, 90); game.Sfx.At("boom", to, 0.3f + 0.45f * power, 1.25f - 0.25f * power, 100);
                    game.Player.Shake(0.35f + 0.45f * power, to); game.Player.Burst(to + Vector3.up * 0.3f, 14, 0.9f, 9);
                    break;
                case Attack.Tuba:
                    var way = to - from; way.y = 0; way = way.sqrMagnitude < 0.01f ? Vector3.forward : way.normalized;
                    var g = new Gust { T = Kit.Model(transform, "Tools/Wave", from), Notes = new Transform[3], At = from, Way = way, Litres = litres, Far = tool.Reach, Mine = mine };
                    for (int i = 0; i < 3; i++) g.Notes[i] = Kit.Model(transform, "Tools/Note", from, default, Random.Range(0.7f, 1.3f));
                    gusts.Add(g); Blow(g);
                    game.Sfx.At("tuba", from, 1, 1, 110); game.Sfx.At("gust", from, 0.7f, 1, 90);
                    break;
            }
        }

        Vector3 Ground(Vector3 p) { p = Terrain.Keep(p, 1); p.y = game.Sand.Height(p.x, p.z); return p; }

        /// Friends who stand too close learn to fly.
        bool Throw(Vector3 at, float reach, float strength)
        {
            var d = game.Player.transform.position - at; if (Mathf.Abs(d.y) > 4) return false;
            d.y = 0; if (d.magnitude > reach) return false;
            game.Player.Shove((d.sqrMagnitude < 0.01f ? Vector3.forward : d.normalized) * strength * 1.6f + Vector3.up * strength);
            return true;
        }

        void Update()
        {
            for (int i = rings.Count - 1; i >= 0; i--) if (!Roll(rings[i])) rings.RemoveAt(i);
            for (int i = gusts.Count - 1; i >= 0; i--)
                if (!Blow(gusts[i])) { Destroy(gusts[i].T.gameObject); foreach (var n in gusts[i].Notes) Destroy(n.gameObject); gusts.RemoveAt(i); }
        }

        // ---------- hammer: a ring that eats its way outwards ----------

        static readonly float[] Rings = { 0.35f, 0.6f, 0.8f, 1 }, Share = { 0.22f, 0.24f, 0.26f, 0.28f };

        bool Roll(Ring w)
        {
            w.Time += Time.deltaTime;
            float k = Mathf.Clamp01(w.Time / 0.4f), r = w.Reach * k;
            int puffs = Mathf.CeilToInt(130 * Time.deltaTime);
            for (int i = 0; i < puffs; i++)
            {
                float a = Random.value * Mathf.PI * 2; var p = w.At + new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * r;
                p.y = game.Sand.Height(p.x, p.z) + 0.2f; game.Player.Cloud(p, 1, 1.1f, 3);
            }
            if (!w.Mine && !w.Shoved) w.Shoved = Throw(w.At, r, 8);
            while (w.Step < Rings.Length && k >= Rings[w.Step])
            {
                if (w.Mine) game.Player.Bite(w.At, w.Reach * Rings[w.Step], w.Litres * Share[w.Step]);
                w.Step++;
            }
            return w.Step < Rings.Length;
        }

        // ---------- tuba: a wave of sand that runs through the desert and leaves a road behind ----------

        const int Bites = 9;

        bool Blow(Gust g)
        {
            g.Time += Time.deltaTime;
            float k = Mathf.Clamp01(g.Time / 0.75f), far = 2.5f + (g.Far - 2.5f) * k, wide = Mathf.Lerp(4.5f, 12, k);
            var at = Ground(g.At + g.Way * far);
            float high = Mathf.Min(1, k * 6) * Mathf.Min(1, (1 - k) * 5) * (5.5f + 2.5f * k);
            g.T.SetPositionAndRotation(at - Vector3.up * 0.25f, Quaternion.LookRotation(g.Way));
            g.T.localScale = new Vector3(wide, Mathf.Max(0.05f, high), 5 + 2 * k);
            var side = Vector3.Cross(Vector3.up, g.Way);
            for (int i = 0; i < g.Notes.Length; i++)
            {
                float t = g.Time * 7 + i * 2.1f;
                g.Notes[i].SetPositionAndRotation(at + side * ((i - 1) * wide * 0.28f + Mathf.Sin(t) * 0.5f) + Vector3.up * (2.6f + 0.25f * high + Mathf.Sin(t * 1.3f) * 0.6f) - g.Way * (i % 2), Quaternion.LookRotation(g.Way) * Quaternion.Euler(0, 0, Mathf.Sin(t) * 25));
            }
            int puffs = k < 0.12f ? 0 : Mathf.CeilToInt(45 * Time.deltaTime);      // not right in front of the eyes
            for (int i = 0; i < puffs; i++) game.Player.Cloud(at + side * Random.Range(-0.5f, 0.5f) * wide - g.Way * Random.Range(0, 1.5f) + Vector3.up * 0.2f, 1, 0.55f + 0.5f * k, 1.6f);
            while (g.Step < Bites && k >= (g.Step + 0.5f) / Bites)
            {
                float s = (g.Step + 0.5f) / Bites;
                if (g.Mine) game.Player.Bite(Ground(g.At + g.Way * (2.5f + (g.Far - 2.5f) * s)), Mathf.Lerp(2.8f, 6.3f, s), g.Litres / Bites, g.Step % 3 == 0);
                g.Step++;
            }
            if (!g.Mine && !g.Shoved)
            {
                var d = game.Player.transform.position - at;
                if (Mathf.Abs(Vector3.Dot(d, g.Way)) < 2.5f && Mathf.Abs(Vector3.Dot(d, side)) < wide * 0.5f && Mathf.Abs(d.y) < 4) { g.Shoved = true; game.Player.Shove(g.Way * 17 + Vector3.up * 9); }
            }
            return k < 1;
        }
    }
}

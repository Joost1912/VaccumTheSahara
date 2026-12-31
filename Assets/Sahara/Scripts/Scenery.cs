using System.Collections.Generic;
using UnityEngine;

namespace Sahara
{
    /// Rocks, cacti and grass. They only stand as long as there is sand under them:
    /// once their ground is clean, rocks burst and pay a little, and cacti pull out their feet and run.
    /// Nothing ever hides the picture.
    public class Scenery : MonoBehaviour
    {
        class Prop { public Transform T; public float X, Z, Reach, Sink; public bool Rock, Cactus; public float Going = -1; public Vector3 Size; public Quaternion Away; public Transform[] Shoes; }
        readonly List<Prop> props = new();
        SaharaGame game;
        int next;
        float nextWord;
        bool firstRock;
        static readonly string[] words = { "FREEEEDOM!", "My feet! I have FEET!", "Do you know how long I had to stand there?!", "Do NOT hug me!", "I am going to the beach. Oh. Wait.", "Tell my mother I am a runner now!" };
        const int Layer = 8;            // has its own, shorter view distance

        public int Count => props.Count;

        public void Build(SaharaGame g)
        {
            game = g;
            // Close to the base: placed by hand
            foreach (var r in new[] { new Vector3(-19, 1.3f, -18.5f), new(-23.5f, 1.9f, -12), new(13.5f, 1.9f, -19.5f), new(25.5f, 1.8f, -9), new(26, 1.4f, 4), new(-26, 2.2f, 9), new(-9, 0.8f, -27), new(24, 2.4f, 19), new(-14, 2, 22), new(33, 2.6f, -24), new(-37, 3, -28), new(6, 1.8f, 27) })
                Rock((int)Mathf.Abs(r.x) % 2 == 0 ? 1 : 2, r.x, r.z, r.y, r.x * 37);
            foreach (var c in new[] { new Vector3(-14.5f, 1.15f, -19.5f), new(-27, 1.5f, 1), new(28, 1.4f, -2), new(18, 1f, 21), new(-22, 1.3f, 20), new(-33, 1.6f, -19), new(37, 1.5f, 12), new(9, 1.2f, -36) })
                Cactus(c.x, c.z, c.y, c.x * 23 % 60);
            var rnd = new System.Random(11);
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            for (int i = 0; i < 26; i++)
            {
                float a = R(0, Mathf.PI * 2), d = R(1.12f, 1.92f);
                Grass(Mathf.Cos(a) * SandField.SlabX * d * 1.1f, Mathf.Sin(a) * SandField.SlabZ * d * 1.3f, R(0.9f, 1.5f), i * 50);
            }

            // Rock formations: one big rock with small ones around it, mostly on the mountains
            Vector2 Spot() => new(R(Terrain.Left + 12, Terrain.Right - 12), R(Terrain.Bottom + 12, Terrain.Top - 12));
            bool AtHome(Vector2 p) => Mathf.Abs(p.x) < 48 && Mathf.Abs(p.y) < 42;
            for (int made = 0, tries = 0; made < 72 && tries < 5000; tries++)
            {
                var p = Spot();
                if (AtHome(p) || (Terrain.Ground(p.x, p.y) < 4 && tries % 4 != 0)) continue;
                made++;
                Rock(1 + made % 2, p.x, p.y, R(3.5f, 9), R(0, 360));
                for (int i = rnd.Next(2, 5); i > 0; i--)
                {
                    float a = R(0, 6.28f), d = R(6, 14);
                    Rock(1 + i % 2, p.x + Mathf.Cos(a) * d, p.y + Mathf.Sin(a) * d, R(1.2f, 3.4f), R(0, 360));
                }
            }
            for (int i = 0; i < 130; i++) { var p = Spot(); if (!AtHome(p) && Terrain.Ground(p.x, p.y) < 6) Cactus(p.x, p.y, R(1, 1.9f), R(0, 360)); }
            for (int i = 0; i < 260; i++) { var p = Spot(); if (!AtHome(p)) Grass(p.x, p.y, R(0.9f, 1.7f), R(0, 360)); }

            // Table mountains all around the map
            for (int i = 0; i < 26; i++)
            {
                float a = i / 26f * Mathf.PI * 2, far = R(55, 190), w = Terrain.Width / 2f + far, d = Terrain.Depth / 2f + far;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float k = Mathf.Min(w / Mathf.Max(0.001f, Mathf.Abs(dir.x)), d / Mathf.Max(0.001f, Mathf.Abs(dir.y)));
                float x = Terrain.Centre.x + dir.x * k, z = Terrain.Centre.z + dir.y * k, wide = R(20, 40);
                var t = Kit.Model(transform, "Base/Mesa", new(x, SandField.NaturalHeight(x, z) - 4, z), new(0, R(0, 360), 0));
                t.localScale = new(wide, R(20, 38), wide);
            }

            var cam = Camera.main;
            var reach = new float[32]; reach[Layer] = 330;
            cam.layerCullDistances = reach;
        }

        void Rock(int kind, float x, float z, float scale, float yaw)
        {
            var t = Plant("Rock" + kind, x, z, scale, scale > 3 ? 0.08f : 0.02f, yaw, scale * 0.75f, true);
            var c = t.gameObject.AddComponent<BoxCollider>(); c.center = new(0, 0.3f, 0); c.size = new(1.7f, 0.9f, 1.4f);
        }

        void Cactus(float x, float z, float scale, float yaw)
        {
            var c = Plant("Cactus", x, z, scale, 0.05f, yaw, 0.4f, false).gameObject.AddComponent<BoxCollider>(); c.center = new(0, 1.2f, 0); c.size = new(0.5f, 2.4f, 0.5f);
        }

        void Grass(float x, float z, float scale, float yaw) => Plant("Grass", x, z, scale, 0.05f, yaw, 0.2f, false);

        Transform Plant(string id, float x, float z, float scale, float sink, float yaw, float reach, bool rock)
        {
            var t = Kit.Model(transform, "Base/" + id, new(x, SandField.NaturalHeight(x, z) - sink * scale, z), new(0, yaw, 0), scale);
            foreach (var c in t.GetComponentsInChildren<Transform>(true)) c.gameObject.layer = Layer;
            props.Add(new Prop { T = t, X = x, Z = z, Reach = reach, Sink = sink * scale, Rock = rock, Cactus = id == "Cactus", Size = t.localScale });
            return t;
        }

        bool Bare(Prop p) => !Mathf.Approximately(p.Reach, 0) && game.Sand.Clear(p.X, p.Z) && game.Sand.Clear(p.X + p.Reach, p.Z) && game.Sand.Clear(p.X - p.Reach, p.Z)
            && game.Sand.Clear(p.X, p.Z + p.Reach) && game.Sand.Clear(p.X, p.Z - p.Reach);

        /// After loading, or for the finale: whatever has lost its sand is simply gone.
        public void Tidy()
        {
            for (int i = props.Count - 1; i >= 0; i--) if (Bare(props[i])) { Destroy(props[i].T.gameObject); props.RemoveAt(i); }
            foreach (var p in props) Settle(p, 1000);
        }

        /// Plants and stones sink along with the sand.
        void Settle(Prop p, float speed)
        {
            var at = p.T.position; float y = game.Sand.Height(p.X, p.Z) - p.Sink;
            if (Mathf.Abs(at.y - y) > 0.01f) p.T.position = new(at.x, Mathf.MoveTowards(at.y, y, speed), at.z);
        }

        void Free(Prop p)
        {
            p.Going = 0;
            foreach (var c in p.T.GetComponentsInChildren<Collider>()) c.enabled = false;
            bool seen = (p.T.position - game.Player.transform.position).sqrMagnitude < 4900;
            if (p.Cactus)
            {
                long tip = (long)game.Worth(6); game.Player.AddMoney(tip);
                if (!seen) { p.Cactus = false; return; }
                Kit.Model(p.T, "Fun/CactusFace", Vector3.zero);
                p.Shoes = new[] { Kit.Model(p.T, "Fun/CactusShoe", new(-0.17f, -0.3f, 0)), Kit.Model(p.T, "Fun/CactusShoe", new(0.17f, -0.3f, 0)) };
                var way = p.T.position - game.Player.transform.position;
                p.Away = Quaternion.Euler(0, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg + Random.Range(-50f, 50f), 0);
                game.Sfx.At("cactus", p.T.position, 0.9f, 1, 70); game.Player.Puff(p.T.position + Vector3.up * 0.3f, 6);
                if (Time.time > nextWord) { nextWord = Time.time + 25; game.Hud.Toast("CACTUS: " + words[Random.Range(0, words.Length)] + $"  (+{Upgrades.Short(tip)})"); }
            }
            else if (!p.Rock && seen) { game.Sfx.At("grass", p.T.position, 0.6f, 1, 30); game.Player.Puff(p.T.position, 2); }
        }

        void Shatter(Prop p)
        {
            long pay = (long)game.Worth(4 + 7 * p.Reach); game.Player.AddMoney(pay);
            if ((p.T.position - game.Player.transform.position).sqrMagnitude > 14400) return;
            game.Player.Burst(p.T.position + Vector3.up * p.Reach * 0.5f, 10 + (int)(p.Reach * 5), Mathf.Max(0.5f, p.Reach * 0.9f), 3 + p.Reach);
            game.Player.Cloud(p.T.position + Vector3.up * p.Reach * 0.5f, 8, p.Reach * 1.4f, 3);
            game.Sfx.At("rock", p.T.position, Mathf.Clamp(0.5f + p.Reach * 0.1f, 0.5f, 1), 1.25f - Mathf.Min(0.5f, p.Reach * 0.08f), 110); game.Sfx.At("cash", p.T.position, 0.5f, 1, 60);
            game.Player.Shake(Mathf.Min(0.7f, p.Reach * 0.12f), p.T.position);
            if (firstRock) return;
            firstRock = true; game.Hud.Toast($"The rock had nothing left to stand on. The pieces are worth {Upgrades.Short(pay)}!");
        }

        /// A free cactus takes a deep breath, runs, stumbles over nothing and is gone. True at the end.
        bool Run(Prop p)
        {
            float before = p.Going; p.Going += Time.deltaTime;
            float t = p.Going, size = p.Size.y;
            var at = p.T.position;
            if (t < 0.9f)
            {
                // Pulls itself out of the ground
                float k = t / 0.9f;
                at.y = game.Sand.Height(at.x, at.z) + (0.32f * k + 0.5f * Mathf.Sin(k * Mathf.PI)) * size;
                p.T.rotation = Quaternion.Slerp(p.T.rotation, p.Away, Time.deltaTime * 8);
            }
            else
            {
                var next = at + p.Away * Vector3.forward * 5;
                if (Mathf.Abs(next.x) < SandField.SlabX + 1 && Mathf.Abs(next.z) < SandField.SlabZ + 1) p.Away *= Quaternion.Euler(0, 400 * Time.deltaTime, 0);     // not through the buildings
                at += p.Away * Vector3.forward * 9 * Time.deltaTime;
                float beat = (t - 0.9f) * 15;
                at.y = game.Sand.Height(at.x, at.z) + (0.32f + Mathf.Abs(Mathf.Sin(beat)) * 0.16f) * size;
                p.T.rotation = p.Away * Quaternion.Euler(10, Mathf.Sin(t * 5) * 14, Mathf.Sin(beat) * 11);
                for (int s = 0; s < 2; s++)
                {
                    float a = beat + s * Mathf.PI;
                    p.Shoes[s].localPosition = new((s * 2 - 1) * 0.17f, -0.3f + Mathf.Max(0, Mathf.Sin(a)) * 0.22f, Mathf.Cos(a) * 0.25f);
                }
                if ((int)(before * 8) != (int)(t * 8)) game.Player.Puff(at, 1);
            }
            p.T.position = at;
            p.T.localScale = p.Size * Mathf.Clamp01((5.2f - t) * 3);
            if (t < 5.2f && Terrain.Inside(at.x, at.z, 3)) return false;
            game.Player.Puff(at + Vector3.up * 0.5f, 8);
            return true;
        }

        void Update()
        {
            if (!game.Playing) return;
            for (int i = 0; i < 40 && props.Count > 0; i++)
            {
                next = (next + 1) % props.Count;
                var p = props[next];
                if (p.Going >= 0) continue;
                Settle(p, 0.6f);
                if (!Bare(p)) continue;
                Free(p);
            }
            for (int i = props.Count - 1; i >= 0; i--)
            {
                var p = props[i];
                if (p.Going < 0) continue;
                if (p.Cactus) { if (Run(p)) { Destroy(p.T.gameObject); props.RemoveAt(i); } continue; }
                p.Going += Time.deltaTime * (p.Rock ? 3.4f : 2.6f);
                p.T.localScale = p.Size * Mathf.Max(0.001f, p.Going < 0.35f ? 1 + p.Going * 0.7f : 1.25f * (1 - (p.Going - 0.35f) / 0.65f));
                if (p.Rock) p.T.position += Random.insideUnitSphere * 0.04f; else p.T.Rotate(0, 500 * Time.deltaTime, 0);
                if (p.Going < 1) continue;
                if (p.Rock) Shatter(p);
                { Destroy(p.T.gameObject); props.RemoveAt(i); }
            }
        }
    }
}

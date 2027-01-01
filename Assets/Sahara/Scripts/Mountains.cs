using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Sahara
{
    /// A mountain without sand has nothing left to hold on to: it sneezes, lets out its air and goes flat.
    /// So nothing sticks out of the picture, and everything stays walkable.
    public class Mountains : MonoBehaviour
    {
        static readonly string[] names =
        {
            "Mount Sneezemore", "Big Lump", "Grandpa's Knee", "The Unmade Bed", "Mount Notagain", "Humpty Dune", "The Wrong Turn", "Mount Everrest", "Bald Bernard", "The Forgotten Laundry",
            "Mount Mondays", "Lumpy Larry", "The Traffic Cone", "Mount Maybe", "Camel's Regret", "The Big Pimple", "Mount Ouch", "Uncle Rocky", "The Snoring Giant", "Mount Crumble",
            "Tiny (he is not)", "The Long Way Up", "Mount Pillow", "Dusty Doris", "The Potato", "Mount Whoops", "Sir Lumpalot", "The Speed Bump", "Mount Nope", "Wobbly Wilma",
            "The Upside-Down Hole", "Mount Pancake", "Old Stubborn", "The Molehill", "Mount Hiccup", "Captain Boulder", "The Last Step", "Mount Meh", "Fat Freddy", "The Doorstop",
            "Mount Tickle", "Gravel Gary", "The Stone Sofa", "Mount Finally"
        };
        const float Sneeze = 1.6f, Fall = 5;
        const float Enough = 0.965f;            // the last crumbs do not matter
        readonly HashSet<int> flat = new();
        SaharaGame game;
        Terrain.Peak[] peaks;
        int next, active = -1, puffs;
        float time, nextLook, nextStep;
        float[] before, after;
        Task<float[]> thinking;
        float x0, z0, x1, z1;

        public int Count => flat.Count;
        public int Total => peaks.Length;
        public bool Falling => active >= 0;
        /// The one that is falling right now, or -1.
        public int Current => active;
        readonly Queue<int> told = new();
        /// For guests: the host has seen a mountain give up.
        public void Queue(int i) { if (i < peaks.Length) told.Enqueue(i); }
        public static string NameOf(int i) => names[i % names.Length];

        public void Build(SaharaGame g) { game = g; peaks = Terrain.Peaks; }

        public List<int> Flat() => new(flat);

        /// Those that were already flat when the game was saved.
        public void Restore(List<int> gone)
        {
            foreach (int i in gone) if (i >= 0 && i < peaks.Length) flat.Add(i);
            if (flat.Count == 0) return;
            before = Terrain.Now; after = Terrain.Without(flat);
            Bounds();
            Terrain.Blend(before, after, 1, x0, z0, x1, z1);
            game.Sand.Reshape(x0, z0, x1, z1);
        }

        /// How much of a mountain is clean, 0..1.
        public float Clean(int i)
        {
            var p = peaks[i]; int all = 0, free = 0;
            for (float z = p.Z - p.R; z <= p.Z + p.R; z += 2)
                for (float x = p.X - p.R; x <= p.X + p.R; x += 2)
                {
                    if ((x - p.X) * (x - p.X) + (z - p.Z) * (z - p.Z) > p.R * p.R * 0.85f || !Terrain.Inside(x, z, 1)) continue;
                    all++; if (game.Sand.Clear(x, z)) free++;
                }
            return all == 0 ? 0 : free / (float)all;
        }

        /// The area where the two grounds differ.
        void Bounds()
        {
            const float f = Terrain.Facet; int w = Mathf.RoundToInt(Terrain.Width / f) + 1;
            x0 = z0 = float.MaxValue; x1 = z1 = float.MinValue;
            for (int i = 0; i < before.Length; i++)
            {
                if (Mathf.Abs(before[i] - after[i]) < 0.001f) continue;
                float x = Terrain.Left + i % w * f, z = Terrain.Bottom + i / w * f;
                x0 = Mathf.Min(x0, x - f); x1 = Mathf.Max(x1, x + f); z0 = Mathf.Min(z0, z - f); z1 = Mathf.Max(z1, z + f);
            }
        }

        void Update()
        {
            if (!game.Playing || game.Finale.Running) return;
            if (active < 0) { LookAround(); return; }
            if (thinking != null)
            {
                if (!thinking.IsCompleted) return;
                after = thinking.Result; thinking = null;
                Bounds();
                time = 0; puffs = 0;
                if (x1 < x0) { flat.Add(active); active = -1; return; }     // swallowed by its neighbour
                var top = Summit();
                game.Sfx.At("sneeze", top, 1, 1, 420);
                game.Hud.Toast($"{NameOf(active).ToUpperInvariant()}: Ah... aah... AAAH...");
                game.Player.Shake(0.5f, top);
                return;
            }
            time += Time.deltaTime;
            var p = peaks[active];
            if (time < Sneeze) return;
            if (puffs == 0) { puffs = 1; game.Sfx.At("deflate", Summit(), 1, 1, 420); game.Player.Shake(1, Summit()); }
            float k = Mathf.Clamp01((time - Sneeze) / Fall);
            if (Time.time > nextStep || k >= 1)
            {
                // A wobble on the way down, like a bouncy castle without its pump
                nextStep = Time.time + 0.04f;
                float s = k >= 1 ? 1 : Mathf.SmoothStep(0, 1, k) + 0.045f * Mathf.Sin(k * 26) * (1 - k) * Mathf.Min(1, k * 8);
                Terrain.Blend(before, after, s, x0, z0, x1, z1);
                game.Sand.Reshape(x0, z0, x1, z1);
                for (int i = 0; i < 2; i++)
                {
                    float a = Random.Range(0, 6.28f), r = p.R * Random.Range(0.2f, 1);
                    var at = new Vector3(p.X + Mathf.Cos(a) * r, 0, p.Z + Mathf.Sin(a) * r); at.y = game.Sand.Height(at.x, at.z);
                    game.Player.Cloud(at, 2, 5, 5);
                }
            }
            if (k < 1) return;
            flat.Add(active);
            long pay = Reward(active);
            game.Reward(pay);
            game.Sfx.At("boom", new Vector3(p.X, game.Sand.Height(p.X, p.Z), p.Z), 0.6f, 0.8f, 320); game.Sfx.Play("cash", 0.8f);
            game.Hud.Toast($"{NameOf(active).ToUpperInvariant()} is flat now!  It says thank you: {Upgrades.Short(pay)}");
            active = -1; before = after = null;
            game.Save();
        }

        Vector3 Summit() { var p = peaks[active]; return new(p.X, game.Sand.Height(p.X, p.Z) + 2, p.Z); }

        /// About a tenth of what its sand was worth.
        public long Reward(int i) => (long)(peaks[i].R * peaks[i].R * Mathf.PI * 100 * game.Player.LitrePrice);

        void LookAround()
        {
            if (game.Net.Guest) { if (told.Count > 0) Begin(told.Dequeue()); return; }
            if (Time.time < nextLook || flat.Count == peaks.Length) return;
            nextLook = Time.time + 0.12f;
            next = (next + 1) % peaks.Length;
            if (flat.Contains(next) || Clean(next) < Enough) return;
            Begin(next);
        }

        /// Also used by the automated test.
        public void Begin(int i)
        {
            if (active >= 0 || flat.Contains(i)) return;
            active = i; game.Net.Peak(i);
            before = Terrain.Now;
            var gone = new HashSet<int>(flat) { i };
            thinking = Task.Run(() => Terrain.Without(gone));
        }
    }
}

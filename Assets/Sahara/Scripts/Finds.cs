using System.Collections.Generic;
using UnityEngine;

namespace Sahara
{
    /// One kind of junk that the desert has swallowed.
    public class FindInfo
    {
        public string Name, Text;
        public int Rarity;                      // 0 common, 1 rare, 2 epic, 3 legendary
        public static readonly string[] Rarities = { "COMMON", "RARE", "EPIC", "LEGENDARY" };
        public static readonly Color[] Colors = { new(0.80f, 0.82f, 0.88f), new(0.35f, 0.65f, 1f), new(0.76f, 0.42f, 1f), new(1f, 0.70f, 0.15f) };
        public static readonly int[] Worth = { 25, 110, 450, 2200 };

        static FindInfo F(int rarity, string name, string text) => new() { Rarity = rarity, Name = name, Text = text };
        public static readonly FindInfo[] All =
        {
            F(0, "Lonely Flip-Flop", "The other one is in Egypt."), F(0, "Sunglasses", "Now with 100% more scratches."), F(0, "The Other Sock", "Finally. It ran away in 2004."),
            F(0, "Rubber Duck", "It has seen things."), F(0, "Tiny Pyramid", "Assembly instructions missing."), F(0, "Message in a Bottle", "\"Too much sand. 1 star.\""),
            F(0, "Brick Phone", "Still 80 percent battery."), F(0, "Sand Cola", "Zero sugar. Zero cola."), F(0, "TV Remote", "It was not in the sofa."),
            F(1, "Garden Gnome", "He is on holiday. Do not tell his garden."), F(1, "Mixtape", "Side A: wind. Side B: more wind."), F(1, "Dusty Trumpet", "Plays only one note. Loudly."),
            F(2, "Cowboy Skull", "Wrong desert, partner."), F(1, "Alarm Clock", "Set to 6 am. For 3000 years."), F(2, "Magic Lamp", "The genie is out for lunch."),
            F(3, "Pharaoh Mask", "Do NOT try it on. Again."), F(2, "Dinosaur Egg", "It moved. It definitely moved."), F(3, "Sultan's Crown", "Slightly too big for everyone."),
            F(1, "Toaster", "The toast is from last century."), F(1, "Snow Globe", "The only snow for 2000 miles."), F(2, "Tiny UFO", "They came. They saw. They got stuck."),
            F(3, "Golden Banana", "For scale."), F(2, "Meteorite", "It hums at night. In B flat."), F(3, "Golden Plunger", "World championship 1987."),
        };
        /// The same colour as text mark-up.
        public string Tint => ColorUtility.ToHtmlStringRGB(Colors[Rarity]);
    }

    /// Junk buried in the sand. Dig it free, walk over it, and it lands in your pockets.
    public class Finds : MonoBehaviour
    {
        class Find { public int Id, Kind; public Transform T, Glow; public bool Seen; public float Asked = -99; }
        readonly List<Find> finds = new();
        SaharaGame game;
        public const int Total = 260;

        public void Build(SaharaGame g)
        {
            game = g;
            var kinds = Kinds();
            var rnd = new System.Random(1987);
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            int made = 0;
            for (int tries = 0; made < Total && tries < 5000; tries++)
            {
                // The first dozen lie close to the base so the first minutes pay off.
                bool near = made < 12;
                float x = near ? R(-28, 28) : R(Terrain.Left + 6, Terrain.Right - 6), z = near ? R(-28, 28) : R(Terrain.Bottom + 6, Terrain.Top - 6);
                if (Mathf.Abs(x) < SandField.SlabX + 2.5f && Mathf.Abs(z) < SandField.SlabZ + 2.5f) continue;
                float ground = SandField.NaturalHeight(x, z);
                float depth = made < 12 ? R(0.15f, 0.4f) : R(0.3f, 1.8f);
                var t = Kit.Group(transform, "Find", new(x, Mathf.Max(Terrain.Ground(x, z) + 0.12f, ground - depth), z), R(0, 360));
                t.gameObject.SetActive(false);              // the model is made when somebody comes near
                finds.Add(new Find { Id = made, Kind = kinds[made], T = t });
                made++;
            }
        }

        /// Which kind lies where: always the same, rare things rarely, and every kind at least three times.
        static List<int> Kinds()
        {
            var rnd = new System.Random(4711);
            var all = new List<int>();
            int[] often = { 0, 11, 6, 3 };
            var common = new List<int>();
            for (int k = 0; k < FindInfo.All.Length; k++)
            {
                if (FindInfo.All[k].Rarity == 0) { common.Add(k); continue; }
                for (int i = 0; i < often[FindInfo.All[k].Rarity]; i++) all.Add(k);
            }
            for (int i = 0; all.Count < Total - 12; i++) all.Add(common[i % common.Count]);
            for (int i = all.Count - 1; i > 0; i--) { int j = rnd.Next(i + 1); (all[i], all[j]) = (all[j], all[i]); }
            all.InsertRange(0, new[] { 3, 0, 9, 1, 7, 5, 2, 18, 4, 6, 8, 3 });
            return all;
        }

        public int Remaining => finds.Count;

        public bool Nearest(Vector3 from, out Vector3 at)
        {
            at = default;
            var f = Closest(from, false);
            if (f != null) at = f.T.position;
            return f != null;
        }

        /// The closest thing that is still under the sand.
        public bool Buried(Vector3 from, out Vector3 at)
        {
            var f = Closest(from, true);
            at = f != null ? f.T.position : default;
            return f != null;
        }

        Find Closest(Vector3 from, bool buried)
        {
            Find found = null;
            float best = float.MaxValue;
            foreach (var f in finds)
            {
                if (buried && f.Seen) continue;
                float d = new Vector2(f.T.position.x - from.x, f.T.position.z - from.z).sqrMagnitude;
                if (d < best) { best = d; found = f; }
            }
            return found;
        }

        /// The raccoon pulls the closest buried thing out of the ground. -1 if there is none left.
        public int Snatch(Vector3 from)
        {
            var f = Closest(from, true);
            if (f == null) return -1;
            Destroy(f.T.gameObject); finds.Remove(f); game.Net.TellFound(f.Id, 255);
            return f.Kind;
        }

        /// Takes a find out of the world because another player has it. False if it was already gone.
        public bool Remove(int id) => Remove(id, out _);
        bool Remove(int id, out int kind)
        {
            int i = finds.FindIndex(f => f.Id == id); kind = -1;
            if (i < 0) return false;
            kind = finds[i].Kind; Destroy(finds[i].T.gameObject); finds.RemoveAt(i);
            return true;
        }

        /// For guests: the host has decided who gets it.
        public void Gone(int id, bool mine)
        {
            if (!Remove(id, out int kind) || !mine || !game.Player.Pocket(kind)) return;
            Announce(kind); game.Player.Puff(game.Player.transform.position, 5);
            game.Net.SendKit();
        }

        /// What is still buried, for the save file.
        public List<int> Left() => finds.ConvertAll(f => f.Id);

        public void Restore(List<int> left)
        {
            for (int i = finds.Count - 1; i >= 0; i--)
            {
                if (left.Contains(finds[i].Id)) { finds[i].Seen = game.Sand.Height(finds[i].T.position.x, finds[i].T.position.z) <= finds[i].T.position.y + 0.12f; continue; }
                Destroy(finds[i].T.gameObject);
                finds.RemoveAt(i);
            }
        }

        void Dress(Find f)
        {
            var info = FindInfo.All[f.Kind];
            Kit.Model(f.T, "Fun/Find" + f.Kind, Vector3.zero, default, 1.25f);
            var ring = Kit.Part(f.T, PrimitiveType.Cylinder, new(0, -0.10f, 0), new(1.1f, 0.012f, 1.1f), info.Rarity == 0 ? Palette.Cream : FindInfo.Colors[info.Rarity]);
            f.Glow = ring; ring.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!game.Playing) return;
            var player = game.Player.transform.position;
            for (int i = finds.Count - 1; i >= 0; i--)
            {
                var f = finds[i];
                var p = f.T.position;
                bool close = new Vector2(p.x - player.x, p.z - player.z).sqrMagnitude < 6400;
                if (f.T.gameObject.activeSelf != close) { if (close && f.T.childCount == 0) Dress(f); f.T.gameObject.SetActive(close); }
                if (!close) continue;
                float ground = game.Sand.Height(p.x, p.z);
                if (!f.Seen)
                {
                    if (ground > p.y + 0.12f) continue;
                    f.Seen = true; game.Sfx.At("sparkle", p, 0.8f, 1 + FindInfo.All[f.Kind].Rarity * 0.12f, 70); game.Player.Puff(p, 4);
                }
                f.Glow.gameObject.SetActive(true);
                f.T.position = new Vector3(p.x, ground + 0.15f, p.z);
                f.T.Rotate(0, 90 * Time.deltaTime, 0);
                if (new Vector2(p.x - player.x, p.z - player.z).sqrMagnitude > (game.Player.Ride ? 9f : 1.7f)) continue;
                if (game.Net.Guest && game.Player.Fits(f.Kind)) { if (Time.time - f.Asked > 2) { f.Asked = Time.time; game.Net.AskFind(f.Id); } continue; }
                if (!game.Player.Pocket(f.Kind)) continue;
                game.Net.TellFound(f.Id, game.Net.Me);
                Announce(f.Kind);
                game.Player.Puff(p, 5);
                Destroy(f.T.gameObject);
                finds.RemoveAt(i);
            }
        }

        public void Announce(int kind)
        {
            var info = FindInfo.All[kind];
            bool known = game.Base.Museum.Has(kind);
            game.Sfx.Play("pickup", 0.8f, 1 + info.Rarity * 0.1f);
            if (info.Rarity >= 2) game.Sfx.Play("museum", 0.5f, 1.2f);
            game.Hud.Toast($"{info.Name.ToUpperInvariant()}!  {info.Text}{(known ? "" : "  NEW for the museum!")}");
        }
    }
}

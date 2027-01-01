using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sahara
{
    /// The little museum next to the garages: one place for every kind of find. You carry them in yourself. Just for the collection: it pays nothing.
    public class Museum : MonoBehaviour
    {
        class Place { public Transform Spot, Arrow; public Text Label; public bool Full; }
        static readonly Vector3 Pos = new(-14.6f, SandField.SlabTop, -9.9f);
        public static Vector3 Door => Pos + new Vector3(0, 0, -5);

        readonly Place[] places = new Place[FindInfo.All.Length];
        SaharaGame game;
        Text counter;
        float raised;
        int risen = -1;

        public int Count { get; private set; }
        public bool Has(int kind) => places[kind].Full;
        public Vector3 PlaceOf(int kind) => places[kind].Spot.position;

        public void Build(SaharaGame g)
        {
            game = g;
            transform.position = Pos;
            var t = Kit.Model(transform, "Fun/Museum", Vector3.zero);
            void Solid(Vector3 c, Vector3 s) { var b = t.gameObject.AddComponent<BoxCollider>(); b.center = c; b.size = s; }
            Solid(new(0, 1.85f, 3.0f), new(8.6f, 3.7f, 0.4f));
            for (int s = -1; s <= 1; s += 2)
            {
                Solid(new(s * 4.15f, 1.85f, 0), new(0.35f, 3.7f, 6.4f)); Solid(new(s * 3.0f, 1.85f, -3.05f), new(2.6f, 3.7f, 0.35f));
                Solid(new(s * 3.76f, 0.5f, -0.35f), new(0.62f, 1, 4.9f));
                foreach (float x in new[] { 1.95f, 4.0f }) Solid(new(s * x, 1.8f, -3.65f), new(0.42f, 3.6f, 0.42f));
            }
            Solid(new(0, 0.9f, 2.65f), new(7.7f, 1.8f, 0.65f)); Solid(new(0, 3.85f, -0.3f), new(9, 0.5f, 7.4f)); Solid(new(0, 0.05f, -0.4f), new(8.9f, 0.1f, 7.2f));

            for (int k = 0; k < places.Length; k++)
            {
                Vector3 at, sign; float yaw;
                if (k < 16) { float x = -3.33f + k % 8 * 0.952f, y = k < 8 ? 1.755f : 0.755f; at = new(x, y, 2.62f); sign = new(x, y - 0.135f, 2.350f); yaw = 0; }
                else
                {
                    int s = k < 20 ? -1 : 1; float z = -2.1f + k % 4 * 1.15f;
                    at = new(s * 3.79f, 0.985f, z); sign = new(s * 3.458f, 0.85f, z); yaw = s * 90;
                }
                var p = places[k] = new Place { Spot = Kit.Group(transform, "Place " + k, at, 180 + yaw) };
                p.Label = Kit.Sign(transform, "?", sign, 0.88f, 0.17f, Palette.Cream, yaw);
                p.Arrow = Kit.Group(p.Spot, "Arrow", new(0, 0.55f, 0));
                Kit.Part(p.Arrow, PrimitiveType.Cube, Vector3.zero, Vector3.one * 0.16f, Palette.Yellow, new(45, 0, 45));
                p.Arrow.gameObject.SetActive(false);
                Write(k);
            }
            counter = Kit.Sign(transform, "", new(0, 3.02f, 2.79f), 6.4f, 0.6f, Palette.Navy);
            for (int s = -1; s <= 1; s += 2)
            {
                var l = new GameObject("Glow").AddComponent<Light>();
                l.transform.SetParent(transform, false); l.transform.localPosition = new(s * 2.2f, 2.9f, 0.2f);
                l.type = LightType.Point; l.color = new(1, 0.93f, 0.82f); l.range = 6.5f; l.intensity = 7;
            }
            Counter();
        }

        void Write(int k)
        {
            var p = places[k]; var info = FindInfo.All[k];
            p.Label.text = p.Full ? info.Name : "? ? ?";
            p.Label.color = p.Full ? Color.Lerp(FindInfo.Colors[info.Rarity], Color.white, 0.25f) : new Color(0.55f, 0.52f, 0.50f);
        }

        void Counter() => counter.text = Count == places.Length ? "COMPLETE!  The desert has nothing left to hide." : $"{Count} of {places.Length} exhibits     there is only one of each";

        void Exhibit(int k)
        {
            if (places[k].Full) return;
            places[k].Full = true; Count++;
            Kit.Model(places[k].Spot, "Fun/Find" + k, Vector3.zero, default, k is 4 or 15 or 12 ? 0.92f : 1.05f).name = "Exhibit";
            Write(k); Counter();
        }

        public void Restore(List<int> kinds) { foreach (int k in kinds) if (k >= 0 && k < places.Length) Exhibit(k); }

        public List<int> Kinds()
        {
            var l = new List<int>();
            for (int k = 0; k < places.Length; k++) if (places[k].Full) l.Add(k);
            return l;
        }

        /// Called while a player walks around on the base. Returns the line at the bottom of the screen, or null.
        public string Interact(PlayerController p, bool use)
        {
            var at = p.transform.position;
            if (!Within(at)) return null;
            string key = Keys.Tag(Act.Use);

            // Something new in the pockets, and we stand in front of its place
            int best = -1; float near = 1.9f;
            for (int k = 0; k < places.Length; k++)
            {
                if (places[k].Full || !p.Carries(k)) continue;
                float d = Flat(places[k].Spot.position - at);
                if (d < near) { near = d; best = k; }
            }
            if (best >= 0)
            {
                if (!use) return $"{key}  Put the {FindInfo.All[best].Name} on display";
                Deliver(p, best);
                return null;
            }
            // Reading the labels
            best = -1; near = 1.7f;
            var eye = Camera.main.transform;       // the long shelf has two rows, so looking up or down matters
            for (int k = 0; k < places.Length; k++)
            {
                var way = places[k].Spot.position - at; way.y = 0;
                float d = way.magnitude * 0.2f + Vector3.Angle(places[k].Spot.position + Vector3.up * 0.15f - eye.position, eye.forward) / 30;
                if (way.magnitude < 1.9f && d < near) { near = d; best = k; }
            }
            foreach (var (kind, _) in p.Pockets) if (!Has(kind) && (best < 0 || !places[best].Full)) return "Follow the yellow arrow to an empty place.";
            if (best < 0) return null;
            if (places[best].Full) return $"{FindInfo.All[best].Name}:  {FindInfo.All[best].Text}";
            // An empty place tells roughly where to look
            if (!game.Finds.Where(best, out var there)) return "Empty. Somebody has it in their pockets!";
            var far = there - Pos; int eighth = Mathf.RoundToInt(Mathf.Atan2(far.x, far.z) * Mathf.Rad2Deg / 45 + 8) % 8;
            return $"Empty. Rumour has it: about {Mathf.Max(10, Mathf.Round(Flat(far) / 10) * 10):0} m {directions[eighth]} of here.";
        }
        static readonly string[] directions = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };

        public void Deliver(PlayerController p, int kind)
        {
            if (Has(kind) || !p.TakeOut(kind)) return;
            if (game.Net.Guest) { game.Net.AskExhibit(kind); return; }
            Accept(kind, game.Net.Me);
        }

        /// The host takes an exhibit from any player.
        public void Accept(int kind, int who)
        {
            if (Has(kind)) return;
            game.Net.TellExhibit(kind, who);
            Show(kind, who);
        }

        /// Everybody watches it rise.
        public void Show(int kind, int who)
        {
            if (kind >= places.Length || Has(kind)) return;
            var p = game.Player;
            Exhibit(kind); risen = kind; raised = 1;
            game.Sfx.Play("museum", 0.9f);
            p.Puff(places[kind].Spot.position, 6); if (who == game.Net.Me) p.Body.Cheer(2);
            if (Count == places.Length)
            {
                game.Sfx.Play("fanfare", 0.9f);
                game.Hud.Toast("THE MUSEUM IS COMPLETE!  The mayor cries.");
            }
            else game.Hud.Toast($"{FindInfo.All[kind].Name} is on display!  {Count} of {places.Length}.");
            game.Save();
        }

        static bool Within(Vector3 p) => Mathf.Abs(p.x - Pos.x) < 4.3f && p.z > Pos.z - 4.4f && p.z < Pos.z + 3.2f && p.y < Pos.y + 3;
        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;

        void Update()
        {
            if (!game.Playing) return;
            bool here = Flat(game.Player.transform.position - Pos) < 14;
            for (int k = 0; k < places.Length; k++)
            {
                var a = places[k].Arrow;
                bool show = here && !places[k].Full && game.Player.Carries(k);
                if (a.gameObject.activeSelf != show) a.gameObject.SetActive(show);
                if (show) { a.localPosition = new(0, 0.42f + 0.08f * Mathf.Sin(Time.time * 5), 0); a.Rotate(0, 120 * Time.deltaTime, 0, Space.World); }
            }
            // The newest exhibit turns once and settles
            if (risen < 0) return;
            raised = Mathf.MoveTowards(raised, 0, Time.deltaTime * 0.6f);
            var e = places[risen].Spot.Find("Exhibit");
            e.localPosition = Vector3.up * raised * raised * 0.6f; e.localRotation = Quaternion.Euler(0, raised * raised * 720, 0);
            if (raised <= 0) risen = -1;
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace Sahara
{
    /// The outpost: garages (west), headquarters (north), sand sales tower with conveyor (east)
    /// and the upgrade kiosk at the desert edge (south). The buildings are models from Resources/Base.
    public class Basecamp : MonoBehaviour
    {
        const float Top = SandField.SlabTop, X = SandField.SlabX, Z = SandField.SlabZ;
        static readonly Vector3 GaragePos = new(-12.6f, Top, 9.5f), HqPos = new(2.4f, Top, 10.2f), TowerPos = new(12.2f, Top, 3.2f), KioskPos = new(7.6f, Top, -9.4f);
        static readonly Vector3 HopperPos = TowerPos + new Vector3(8, 0, 0);
        static readonly Vector3 DumpSpot = HopperPos + new Vector3(-0.2f, 0, -2.7f), CounterSpot = KioskPos + new Vector3(0, 0, -3f);
        /// How close you have to be to sell, on foot and in a vehicle.
        public const float SellWalk = 2.2f, SellRide = 5.5f;
        public static Vector3 SellPoint => DumpSpot;
        public static Vector3 BuyPoint => CounterSpot;

        static readonly Color Yellow = new(0.98f, 0.70f, 0.13f), White = new(0.90f, 0.88f, 0.84f), Dark = new(0.13f, 0.13f, 0.15f), ScreenBlue = new(0.62f, 0.82f, 1f);

        // The belt, as modelled: from above the hopper up into the tank (tower space).
        static readonly Vector3 BeltLow = new(7.55f, 0.75f, 0), BeltHigh = new(2.0f, 4.15f, 0);

        const float HqScale = 1.15f;

        SaharaGame game;
        Transform display, dish, tankSand;
        Renderer beacon;
        readonly Transform[] doors = new Transform[4];
        readonly bool[] open = new bool[4];
        readonly Machine[] machines = new Machine[4];
        public Museum Museum { get; private set; }
        public Casino Casino { get; private set; }
        public Machine Garaged(int i) => machines[i];
        /// The truck has been bought and is standing outside.
        public bool TruckReady => open[Machine.Truck] && !machines[Machine.Truck].InGarage;
        readonly Transform[] lumps = new Transform[14];
        Text nextText, progressText, rateText;
        double sold;
        float belt, beltTravel, sellRate;
        int shownTier = -1, frames;
        ReflectionProbe probe;

        float nextPour, nextCash;
        Transform T => transform;

        public void Build(SaharaGame g)
        {
            game = g;
            Ground();
            Garages();
            Headquarters();
            Tower();
            Kiosk();
            Clutter();
            Museum = new GameObject("Museum").AddComponent<Museum>(); Museum.transform.SetParent(T, false); Museum.Build(g);
            Casino = new GameObject("Casino").AddComponent<Casino>(); Casino.transform.SetParent(T, false); Casino.Build(g, HqPos, HqScale);

            probe = new GameObject("Reflections").AddComponent<ReflectionProbe>();
            probe.transform.SetParent(T, false);
            probe.transform.localPosition = new(-3, 6, -3);
            probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.ViaScripting;
            probe.size = Vector3.one * 400; probe.resolution = 128; probe.farClipPlane = 1200;
        }

        Transform Model(string id, Vector3 pos, float yaw = 0, float scale = 1) => Kit.Model(T, "Base/" + id, pos, new(0, yaw, 0), scale);

        /// Invisible wall in the model's own space.
        static void Solid(Transform t, Vector3 centre, Vector3 size)
        {
            var c = t.gameObject.AddComponent<BoxCollider>(); c.center = centre; c.size = size;
        }

        void Paint(float x, float z, float w, float d, Color c, float yaw = 0) =>
            Kit.Part(T, PrimitiveType.Cube, new(x, Top + 0.004f, z), new(w, 0.012f, d), c, new(0, yaw, 0));

        // ---------- ground ----------

        void Ground()
        {
            var asphalt = Sahara.Build.Surface(Sahara.Build.Concrete, new Color(0.95f, 0.90f, 0.90f));
            var slab = Sahara.Build.Block(T, new(0, Top / 2, 0), new(X * 2, Top, Z * 2), asphalt, 4f);
            slab.gameObject.layer = 4;   // machines ignore it, see Machine.Hits
            var joint = new Color(0.20f, 0.19f, 0.20f);
            for (float x = -X + 5.5f; x < X; x += 5.5f) Paint(x, 0, 0.04f, Z * 2, joint);
            for (float z = -Z + 6; z < Z; z += 6) Paint(0, z, X * 2, 0.04f, joint);

            // Parking bays in front of the garages
            for (int i = 0; i <= 4; i++) Paint(GaragePos.x - 8 + i * 4, 3.4f, 0.16f, 4.2f, White, 8);
            Paint(GaragePos.x + 0.4f, 0.6f, 16.5f, 0.12f, Yellow);
            // Driveway arrows and edges
            Paint(7.6f, -3.4f, 0.18f, 4, White, 28); Paint(-14.6f, -4.9f, 9.2f, 0.12f, Yellow);
            Paint(X - 0.3f, -7, 0.55f, 14, Yellow); Paint(17, -Z + 0.3f, 9.4f, 0.55f, Yellow);

            Frame(TowerPos + new Vector3(2.9f, 0, -0.2f), 14.4f, 7.6f);
            Frame(KioskPos + new Vector3(0.1f, 0, -0.9f), 10, 6.4f);
            Pad(DumpSpot, "DUMP SAND HERE", 3.4f);
            Pad(CounterSpot, "BUY UPGRADES HERE", 3.8f);
        }

        void Frame(Vector3 c, float w, float d)
        {
            for (int s = -1; s <= 1; s += 2) { Paint(c.x, c.z + s * d / 2, w, 0.16f, Yellow); Paint(c.x + s * w / 2, c.z, 0.16f, d, Yellow); }
        }

        void Pad(Vector3 at, string text, float width)
        {
            var g = Kit.Group(T, "Pad", at);
            Kit.Part(g, PrimitiveType.Cube, new(0, 0.008f, 0), new(width, 0.014f, 1.6f), Yellow);
            Kit.Part(g, PrimitiveType.Cube, new(0, 0.013f, 0), new(width - 0.2f, 0.014f, 1.4f), Dark);
            Kit.Sign(g, text, new(0, 0.026f, 0), width - 0.4f, 0.7f, Yellow).canvas.transform.localRotation = Quaternion.Euler(90, 0, 0);
        }

        // ---------- buildings ----------

        void Garages()
        {
            var t = Model("Garage", GaragePos);
            Solid(t, new(0, 2, 2.8f), new(16.4f, 4, 0.5f));
            for (int i = 0; i <= 4; i++) Solid(t, new(-8 + i * 4, 2, 0), new(i is 0 or 4 ? 0.7f : 0.95f, 4, 6));
            Solid(t, new(0, 3.4f, 0), new(16.6f, 1.2f, 6.2f));
            for (int i = 0; i < 4; i++)
            {
                var info = Machine.All[i];
                float bay = -6 + i * 4;
                var m = new GameObject(info.Name).AddComponent<Machine>();
                m.transform.SetParent(T, false);
                m.Build(game, i, GaragePos + new Vector3(bay, 0.05f, -2.25f + info.Front), 180);
                machines[i] = m;

                // Rolls up around its top edge; the wall behind it goes away with it.
                doors[i] = Kit.Model(t, "Gear/Door", new(bay, 2.80f, -2.38f));
                Solid(doors[i], new(0, -1.4f, 0), new(3.3f, 2.8f, 0.3f));
                Kit.Sign(doors[i], "?", new(0, -0.62f, -0.075f), 1.2f, 1.1f, Yellow);
                Kit.Sign(doors[i], Upgrades.Short(info.Price), new(0, -1.38f, -0.075f), 2.6f, 0.62f, White);
            }
            Glow(GaragePos + new Vector3(-4, 2.5f, -0.5f), new Color(1, 0.93f, 0.8f), 7, 5);
            Glow(GaragePos + new Vector3(4, 2.5f, -0.5f), new Color(1, 0.93f, 0.8f), 7, 5);
        }

        void Headquarters()
        {
            var t = Model("HQ", HqPos, 0, HqScale);
            // Hollow downstairs: walls, floor, a lintel and everything above
            for (int s = -1; s <= 1; s += 2) { Solid(t, new(s * 4.8f, 3.7f, 0), new(1.05f, 7.4f, 7)); Solid(t, new(s * 3.3f, 3.7f, -3.05f), new(3.88f, 7.4f, 0.9f)); }
            Solid(t, new(0, 3.7f, 3.1f), new(10.6f, 7.4f, 0.8f)); Solid(t, new(0, 5.3f, 0), new(10.6f, 4.3f, 7)); Solid(t, new(0, 3.1f, -3.05f), new(3, 0.6f, 0.9f));
            Solid(t, new(0, 0.18f, 0), new(10.6f, 0.36f, 6)); Solid(t, new(0, 0.09f, -3.6f), new(3.4f, 0.18f, 1.4f));
            Solid(t, new(6.8f, 2.4f, 0.7f), new(2.4f, 4.8f, 1.9f));
            dish = Model("Dish", HqPos + new Vector3(-2.6f, 7.7f, 1.0f) * HqScale, 140, 1.4f);
            beacon = Model("Beacon", HqPos + new Vector3(2.7f, 11.1f, -0.9f) * HqScale).GetComponentInChildren<Renderer>();
            beacon.sharedMaterial = new Material(beacon.sharedMaterial);
            Glow(HqPos + new Vector3(0, 2.7f, -4.6f) * HqScale, new Color(1, 0.82f, 0.55f), 6, 7);

            var term = Model("Terminal", HqPos + new Vector3(4.6f, 0, -5.2f), -8, 1.15f);
            Solid(term, new(0, 1.2f, 0), new(1.2f, 2.4f, 1));
            progressText = Kit.Sign(term, "", new(0, 1.72f, -0.41f), 0.76f, 0.8f, ScreenBlue);
        }

        void Tower()
        {
            var t = Model("SellTower", TowerPos);
            Solid(t, new(0, 3, 0), new(5.3f, 6, 4.8f)); Solid(t, new(8, 0.6f, 0), new(2.4f, 1.2f, 2.4f));
            // Low side rails, so nobody walks through the belt
            var ramp = Kit.Group(t, "Ramp", (BeltLow + BeltHigh) / 2);
            ramp.localRotation = Quaternion.LookRotation(BeltHigh - BeltLow);
            beltTravel = (BeltHigh - BeltLow).magnitude;
            var c = ramp.gameObject.AddComponent<BoxCollider>(); c.size = new(1.5f, 0.6f, beltTravel);
            for (int i = 0; i < lumps.Length; i++)
            {
                lumps[i] = Kit.Crew(ramp, "Heap", Vector3.zero);
                lumps[i].localScale = new(0.42f, 0.26f, 0.30f);
                lumps[i].gameObject.SetActive(false);
            }

            tankSand = Kit.Group(t, "Tank sand", new(0, 2.8f, 0));
            var sand = Resources.Load<Material>("Surfaces/Sand");
            Kit.Part(tankSand, PrimitiveType.Cube, new(0, -1.2f, 0), new(4.1f, 2.4f, 3.8f), Palette.Sand).GetComponent<MeshRenderer>().sharedMaterial = sand;
            Sahara.Build.Pile(tankSand, new(0, -0.02f, 0), 1.95f, 1.8f, 0.7f, 5);
            Glow(TowerPos + new Vector3(0, 4.7f, -1.2f), new Color(1, 0.72f, 0.35f), 5, 9);

            rateText = Kit.Sign(t, "", new(0, 1.82f, -2.43f), 2.8f, 0.6f, White);
        }

        void Kiosk()
        {
            var t = Model("Kiosk", KioskPos);
            Solid(t, new(0, 1.9f, -0.1f), new(6, 3.8f, 3.2f)); Solid(t, new(3.75f, 0.7f, -0.1f), new(1, 1.4f, 1.9f));
            nextText = Kit.Sign(t, "", new(0, 0.62f, -1.27f), 3.9f, 0.62f, Dark);
            var pod = Model("Podium", KioskPos + new Vector3(-4.1f, 0, -1.7f));
            Solid(pod, new(0, 0.45f, 0), new(1.6f, 0.9f, 1.6f));
            display = Kit.Group(pod, "Next tool", new(0, 1.55f, 0));
            Glow(KioskPos + new Vector3(0, 2.3f, -2.6f), new Color(0.6f, 0.75f, 1f), 5, 3);
        }

        void Glow(Vector3 at, Color c, float range, float power)
        {
            var l = new GameObject("Glow").AddComponent<Light>();
            l.transform.SetParent(T, false); l.transform.localPosition = at;
            l.type = LightType.Point; l.color = c; l.range = range; l.intensity = power;
        }

        // ---------- surroundings ----------

        void Clutter()
        {
            void Put(string id, float x, float z, float yaw, Vector3 size, float scale = 1, float y = 0)
            {
                var t = Model(id, new(x, Top + y, z), yaw, scale);
                Solid(t, new(0, size.y / 2, 0), size);
            }
            var crate = new Vector3(1, 0.9f, 1); var rack = new Vector3(1.7f, 2.1f, 0.8f); var barrel = new Vector3(0.75f, 1, 0.75f); var low = new Vector3(1.5f, 0.6f, 0.9f);
            Put("CrateLow", -3.0f, 5.6f, 6, low); Put("Crate", -3.1f, 5.6f, 20, crate, 0.7f, 0.6f); Put("Barrel", -1.7f, 5.4f, 0, barrel);
            Put("Rack", 11.4f, 8.9f, 0, rack, 1.05f); Put("Crate", 13.2f, 8.8f, 10, crate); Put("Barrel", 8.6f, 4.6f, 0, barrel, 1.15f);
            Put("Crate", -21.3f, 6.2f, 0, crate, 1.2f); Put("Crate", -21.2f, 6.2f, 18, crate, 0.8f, 1.08f); Put("CrateLow", 15.6f, 8.3f, 4, low); Put("Barrel", 17.2f, 8.4f, 0, barrel); Put("Barrel", 18.1f, 8.7f, 40, barrel);
            foreach (var l in new[] { new Vector3(-20.6f, 0, -1.5f), new(20.7f, 0, 9.2f), new(-20.6f, 0, -13.4f), new(19.8f, 0, -13.2f) })
            {
                var t = Model("Lamp", new(l.x, Top, l.z), l.x < 0 ? -40 : 40);
                Solid(t, new(0, 2.5f, 0), new(0.5f, 5, 0.5f));
            }

            // Sand always wins at the edges
            var rnd = new System.Random(5);
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            for (int i = 0; i < 10; i++) Sahara.Build.Pile(T, new(R(-21, 21), Top - 0.02f, Z - 0.5f), R(1.5f, 3f), R(0.6f, 1.2f), R(0.15f, 0.4f), i + 20);
            for (int i = 0; i < 6; i++) Sahara.Build.Pile(T, new(-X + 0.4f, Top - 0.02f, R(-14, 4)), R(0.6f, 1.1f), R(1.2f, 2.4f), R(0.12f, 0.3f), i + 60);
            for (int i = 0; i < 5; i++) Sahara.Build.Pile(T, new(R(-20, 10), Top - 0.02f, -Z + 0.3f), R(1.2f, 2.6f), R(0.5f, 0.9f), R(0.06f, 0.16f), i + 80);
        }

        // ---------- every frame ----------

        void Update()
        {
            RunBelt();
            RunDoors();
            // Wait until everything has been drawn once; rendering it during Awake gives wrong colours.
            if (++frames == 5) probe.RenderProbe();

            dish.localRotation = Quaternion.Euler(0, 140 + Mathf.Sin(Time.time * 0.15f) * 50, 0);
            beacon.sharedMaterial.SetColor("_EmissionColor", new Color(1, 0.1f, 0.05f) * (Time.time % 1.6f < 0.5f ? 5 : 0.25f));
            progressText.text = $"DESERT\nLEFT\n{100 - game.CleanPercent:0.0000}%";
            rateText.text = belt > 0.8f ? $"+${sellRate:N0}/s" : $"${game.Player.LitrePrice * 100:0} per 100 L";

            var item = game.Upgrades.NextTool();
            bool more = item != null;
            int next = more ? item.Index : Tools.All.Length;
            nextText.text = more ? $"NEXT: {Tools.All[next].Name}  {Upgrades.Short(item.Price)}" : "SOLD OUT (for now)";
            if (shownTier != next)
            {
                shownTier = next;
                Tools.BuildModel(display, more ? next : 0, true);
                display.localScale = Vector3.one * (next >= 6 ? 0.72f : next >= 4 ? 0.8f : 1.35f);
            }
            display.localRotation = Quaternion.Euler(0, Time.time * 45, 0);
        }

        /// A friend is pouring sand onto the belt.
        public void Feed() => belt = Mathf.Max(belt, 0.5f);

        public double Sold { get => sold; set => sold = value; }

        public void OpenGarage(int i, bool atOnce = false, bool look = true)
        {
            open[i] = true;
            if (!atOnce) game.Sfx.Play("bigbuy", 0.8f);
            foreach (var c in doors[i].GetComponents<Collider>()) c.enabled = false;
            if (atOnce) { doors[i].gameObject.SetActive(false); return; }
            if (!look) return;
            var bay = GaragePos + new Vector3(-6 + i * 4, 0, -3);
            game.Player.Look(bay + new Vector3(3.2f, 3.0f, -8.5f), bay + new Vector3(0, 1.3f, 0), 3.4f);
        }

        void RunDoors()
        {
            for (int i = 0; i < doors.Length; i++)
            {
                if (!open[i] || !doors[i].gameObject.activeSelf) continue;
                game.Sfx.LoopAt("door_motor", doors[i].position, 0.8f, 1, 45);
                var s = doors[i].localScale;
                s.y = Mathf.MoveTowards(s.y, 0.03f, Time.deltaTime * 0.5f);
                doors[i].localScale = s;
                if (s.y <= 0.031f) doors[i].gameObject.SetActive(false);
            }
        }

        void RunBelt()
        {
            belt = Mathf.Max(0, belt - Time.deltaTime);
            if (belt > 0) game.Sfx.LoopAt("conveyor", TowerPos + new Vector3(5, 2, 0), 0.6f, 1, 40);
            for (int i = 0; i < lumps.Length; i++)
            {
                float along = (Time.time * 2.4f + i * beltTravel / lumps.Length) % beltTravel;
                lumps[i].localPosition = new(0, 0.05f, along - beltTravel / 2);
                // Lumps only appear at the bottom while sand is coming in, and ride out to the end.
                if (along < 0.25f) lumps[i].gameObject.SetActive(belt > 0);
            }
            // The tank fills, then a customer collects it.
            float full = (float)(sold % 24000 / 24000);
            float y = 3.05f + 1.65f * Mathf.Sqrt(full);
            tankSand.localPosition = new(0, Mathf.MoveTowards(tankSand.localPosition.y, y, Time.deltaTime * 0.8f), 0);
        }

        public void Interact(PlayerController p, bool use)
        {
            string prompt = null;
            var pos = p.transform.position;

            if (Casino.Interact(p, ref use)) { game.Hud.Prompt = Casino.Prompt; return; }
            if (Flat((p.Ride ? p.Ride.transform.position : pos) - DumpSpot) < (p.Ride ? SellRide : SellWalk))       // the middle of the vehicle counts, the truck is long
            {
                if (p.Gunning && p.Lap <= 0) prompt = p.Load > 0 ? p.Ride.Driver >= 0 ? "SELLING SAND..." : $"{Keys.Tag(Act.Jump)}  Back to the wheel to sell" : null;
                else if (p.Load + p.Lap > 0)
                {
                    // Any load is gone in about two seconds.
                    float gone = p.Unload(Mathf.Max(p.Capacity * 0.5f * Time.deltaTime, 0.5f)); sold += gone; game.Net.Sold(gone);
                    p.Pour(HopperPos + Vector3.up * 0.9f, (p.Ride ? 300 : 120) * Time.deltaTime);
                    if (Time.time > nextPour) { nextPour = Time.time + 0.16f; game.Sfx.Play("pour", 0.6f, p.Ride ? 0.8f : 1); }
                    if (Time.time > nextCash) { nextCash = Time.time + 0.55f; game.Sfx.Play("cash", 0.55f); }
                    belt = 1.5f; sellRate = p.Capacity * 0.5f * p.LitrePrice;
                    prompt = "SELLING SAND...";
                }
                else prompt = "Nothing to sell. Go get more desert!";
            }
            else if (Flat(pos - CounterSpot) < 2.4f)
            {
                prompt = p.Ride ? "This is not a drive-through. Get out first." : $"{Keys.Tag(Act.Use)}  Open the upgrade terminal";
                if (use && !p.Ride) { game.Menu.Show(); game.Hud.Prompt = null; return; }
            }
            if (p.Ride)
            {
                // Whoever passes the truck with sand on board fills it up
                var truck = machines[Machine.Truck];
                if (prompt == null && TruckReady && !p.Gunning && p.Ride != truck && !p.Ride.InGarage && p.Load > 1 && truck.Beside(pos))
                {
                    if (!p.Wants || p.Load >= p.Capacity - 0.01f) p.Fill(truck);
                    else prompt = $"Stop digging to load {truck.Info.Name}";
                }
                if (use) p.Leave();
                game.Hud.Prompt = prompt;
                return;
            }

            prompt ??= Museum.Interact(p, use);
            if (prompt == null)
                for (int i = 0; i < machines.Length; i++)
                {
                    var m = machines[i];
                    if (open[i] && m.Near(pos))
                    {
                        if (i == Machine.Truck && m.Behind(pos))
                        {
                            // In front you get in, at the back you load
                            string state = $"{m.Info.Name}: {m.Load:N0} / {m.Capacity:N0} L";
                            prompt = p.Load > 0.5f ? $"{Keys.Tag(Act.Use)}  Load your sand     {state}" : $"{state}     Get in at the front";
                            if (use && p.Load > 0.5f) { p.Fill(m); prompt = null; }
                            break;
                        }
                        if (m.Driver >= 0 && m.Armed && m.Gunner < 0)
                        {
                            prompt = $"{Keys.Tag(Act.Use)}  Climb onto the turret of {m.Info.Name}";
                            if (use) { p.Board(m, true); prompt = null; }
                            break;
                        }
                        if (m.Driver >= 0) { prompt = $"{m.Info.Name} is taken."; break; }
                        prompt = $"{Keys.Tag(Act.Use)}  Get into {m.Info.Name}";
                        if (use) { p.Board(m); prompt = null; }
                        break;
                    }
                    if (Mathf.Abs(pos.x - (GaragePos.x - 6 + i * 4)) > 1.9f || pos.z < 2.5f || pos.z > 13) continue;
                    if (!open[i]) prompt = $"GARAGE {i + 1} IS LOCKED.  Buy it at UPGRADES for {Upgrades.Short(m.Info.Price)}";
                    else if (m.Busy) prompt = $"Somebody is out with {m.Info.Name}.";
                    else if (m.AwayFromHome)
                    {
                        prompt = $"{Keys.Tag(Act.Use)}  Whistle for {m.Info.Name}";
                        if (use) { m.SendHome(); game.Net.SendHome(i, false); p.Teleport(new Vector3(pos.x, Top + 0.05f, 2.8f), 0, 10); game.Sfx.Play("whistle", 0.8f); }
                    }
                }
            game.Hud.Prompt = prompt;
        }

        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;
    }
}

using UnityEngine;

namespace Sahara
{
    public class MachineInfo
    {
        public string Name, Joke, Special, Model;
        public string Path => "Gear/" + Model;
        public int Price;
        public double Need;               // percent of the desert that must be gone first
        public float Speed, Turn, Radius, Rate, Tank;
        public float Grow = 1;            // how much bigger it gets outside; the garages are small
        public float SeatScale = 0.8f, EyeForward = 0.1f, CamHeight, CamDistance, Front;   // Front: metres from the middle to the nose
        public Vector3 Half, Seat, Heap, HeapSize, Mouth;
        /// Everything that moves: a model of its own, where it sits, and how big. Wheels touch the ground, so their height is their radius.
        public (string id, Vector3 at, float size)[] Fittings;

        /// The lines on the card in the shop.
        public string[] Selling(int i) => Rate > 0 ? new[] { Special, $"Collects {Rate:N0} L per second", $"Tank {Tank:N0} L", $"Opens garage {i + 1}" }
            : Tank > 0 ? new[] { Special, $"Holds {Tank:N0} L", "Load it at the back", $"Opens garage {i + 1}" }
            : new[] { Special, $"{Speed * 3.6f:0} km/h, {Speed * 3.6f * Machine.Nitro:0} with {{Sprint}}", "No tank, keep your bag", $"Opens garage {i + 1}" };
    }

    /// What can stand on the roof of the buggy.
    public class GunInfo { public string Name, Joke; public int Price, Sound; public double Need; public float Radius, Rate, Tank, Reach; }

    /// The things that live in the garages. No real physics: they glue themselves to the sand,
    /// because the sand under them is exactly what they are taking away.
    public class Machine : MonoBehaviour
    {
        public static readonly MachineInfo[] All =
        {
            new() { Name = "Sand Flea", Joke = "Zero storage. Zero regrets.", Special = "A to B before you can say B", Model = "Buggy", Price = 15000, Need = 0.03,
                Speed = 24, Turn = 105, CamHeight = 1.8f, CamDistance = 5.8f, Front = 1.75f,
                Half = new(0.95f, 0.5f, 1.6f), Seat = new(0, 0.50f, -0.18f), Mouth = new(0, 0.5f, 1.5f), Heap = new(0, 1.40f, -1.16f), HeapSize = new(0.37f, 0.52f, 0.26f),
                Fittings = new[] { ("WheelB", new Vector3(-0.80f, 0.42f, 1.10f), 1f), ("WheelB", new(0.80f, 0.42f, 1.10f), 1), ("WheelB", new(-0.82f, 0.42f, -1.02f), 1), ("WheelB", new(0.82f, 0.42f, -1.02f), 1) } },
            new() { Name = "The Big Comb", Joke = "Gives the desert a side parting.", Special = "Rollers fold out to 6 metres", Model = "Harvester", Price = 150000, Need = 0.25,
                Speed = 11.5f, Turn = 82, Radius = 2.3f, Rate = 22000, Tank = 350000, CamHeight = 2.9f, CamDistance = 8.5f, Front = 2.1f, EyeForward = 0.02f,
                Half = new(1.30f, 0.5f, 1.9f), Seat = new(0, 1.16f, 0.30f), Heap = new(0, 1.62f, -1.12f), HeapSize = new(0.86f, 0.80f, 0.66f), Mouth = new(0, 0.5f, 1.7f),
                Fittings = new[] { ("WheelL", new Vector3(-1.02f, 0.62f, 0.42f), 1f), ("WheelL", new(1.02f, 0.62f, 0.42f), 1), ("WheelB", new(-0.86f, 0.44f, -1.45f), 1.048f), ("WheelB", new(0.86f, 0.44f, -1.45f), 1.048f), ("Roller", new(0, 0.50f, 1.72f), 1) } },
            new() { Name = "Big Bertha", Joke = "Parks anywhere. Complains never.", Special = "Park it, and everybody fills it up", Model = "Truck", Price = 600000, Need = 0.8,
                Speed = 13, Turn = 62, Tank = 4000000, CamHeight = 2.7f, CamDistance = 8, Front = 2.25f, Grow = 1.5f, EyeForward = 0.02f,
                Half = new(1.12f, 0.5f, 2.2f), Seat = new(0, 0.98f, 1.40f), Heap = new(0, 1.28f, -0.82f), HeapSize = new(0.94f, 1.15f, 1.38f), Mouth = new(0, 1.9f, -0.8f),
                Fittings = new[] { ("WheelT", new Vector3(-0.92f, 0.46f, 1.42f), 1f), ("WheelT", new(0.92f, 0.46f, 1.42f), 1), ("WheelT", new(-0.92f, 0.46f, -0.62f), 1), ("WheelT", new(0.92f, 0.46f, -0.62f), 1), ("WheelT", new(-0.92f, 0.46f, -1.62f), 1), ("WheelT", new(0.92f, 0.46f, -1.62f), 1) } },
            new() { Name = "Cow Abductor 9000", Joke = "The cows would like a word.", Special = "Flies: {Jump} up, {Down} down", Model = "Ufo", Price = 18000000, Need = 8,
                Speed = 20, Radius = 9.5f, Rate = 250000, Tank = 5000000, CamHeight = 2.2f, CamDistance = 9, Front = 1.5f, Grow = 1.8f, SeatScale = 0.5f,
                Half = new(1.2f, 0.95f, 1.2f), Seat = new(0, 1.06f, 0), Heap = new(0, 1.08f, 0), HeapSize = new(0.52f, 0.75f, 0.52f), Mouth = new(0, 0.4f, 0),
                Fittings = new[] { ("UfoLights", Vector3.zero, 1f), ("Fan", new(-0.92f, 0.72f, 0.92f), 1), ("Fan", new(0.92f, 0.72f, 0.92f), 1), ("Fan", new(-0.92f, 0.72f, -0.92f), 1), ("Fan", new(0.92f, 0.72f, -0.92f), 1) } },
        };

        /// Each one needs two people to be worth it: one drives, one sucks. Together they are about as strong as two good tools, but much faster on the road.
        public static readonly GunInfo[] Guns =
        {
            null,
            new() { Name = "Roof Sucker", Joke = "Duct tape is a building material.", Price = 250000, Need = 0.5, Radius = 3.2f, Rate = 24000, Tank = 250000, Reach = 16, Sound = 3 },
            new() { Name = "Double Trouble", Joke = "One for you, one for the neighbours.", Price = 4000000, Need = 3, Radius = 5, Rate = 85000, Tank = 1000000, Reach = 20, Sound = 8 },
            new() { Name = "Dune Gobbler", Joke = "It was a tuba once. It got hungry.", Price = 20000000, Need = 10, Radius = 7.5f, Rate = 190000, Tank = 3500000, Reach = 25, Sound = 12 },
        };
        public static readonly Vector3 TurretAt = new(0, 2.10f, -0.25f), GunAt = new(0, 0.80f, 0.72f);

        public const int Buggy = 0, Comb = 1, Truck = 2, Saucer = 3;
        /// The red nitro bottle of the buggy.
        public const float Nitro = 1.5f;

        public int Index { get; private set; }
        public MachineInfo Info => All[Index];
        public float Load;
        public float Capacity => (Armed ? Gun.Tank : Info.Tank) * game.Upgrades.TankSize;
        /// Who sits inside: the number of the player, or -1.
        public int Driver = -1;
        /// The buggy has its turret.
        public bool Armed => Index == Buggy && game.Upgrades.Turret > 0;
        public GunInfo Gun => Guns[game.Upgrades.Turret];
        /// Who stands at the turret, or -1. Everybody says so themselves; if two do at once, the lower number stays.
        public int Gunner
        {
            get
            {
                if (!Armed) return -1;
                int who = game.Player.Ride == this && game.Player.Gunning ? game.Net.Me : -1;
                foreach (var f in game.Net.Friends) if (f.Now.Gunning && f.Now.Ride == Index && (who < 0 || f.Id < who)) who = f.Id;
                return who;
            }
        }
        public bool Busy => Driver >= 0 || Gunner >= 0;
        bool Remote => Driver >= 0 && Driver != game.Net.Me;
        Vector3 toldAt; float toldYaw, toldTime, toldScale = 1; bool working;
        public bool Flies => Index == Saucer;
        public string Help => Keys.Fill(Info.Special);
        public float Heading => heading;
        public float Speed => velocity.magnitude;
        public bool AwayFromHome => Vector3.Distance(transform.position, home) > 7;
        public bool InGarage => transform.position.z > 3.5f && transform.position.z < 13 && transform.position.x > -21.5f && transform.position.x < -4 && transform.position.y < SandField.SlabTop + 2.5f;
        public float Steering { get; private set; }
        /// Where the driver looks out; duck < 1 pulls the head in.
        public Vector3 Eye(float duck) => model.TransformPoint(Info.Seat + (Flies ? new Vector3(0, 0.55f, 1.25f) : new Vector3(0, 1.30f * Info.SeatScale * duck, Info.EyeForward)));
        /// Where sand lands that somebody throws into the truck.
        public Vector3 Bed => model.TransformPoint(Info.Mouth);
        public Vector3 MouthPoint => transform.TransformPoint(Info.Mouth);

        SaharaGame game;
        class Wheel { public Transform T; public float Radius, Angle, Turn; }      // Turn: how far it steers, in degrees
        Transform model, heap, spin, wingL, wingR, beam;
        BoxCollider box;
        readonly System.Collections.Generic.List<Wheel> wheels = new();
        readonly System.Collections.Generic.List<Transform> fans = new();
        Vector3 home, velocity;
        float heading, homeHeading, altitude, scale = 1, wings, heapShown, nextPuff, spinSpeed, bump, idle;
        bool driven;
        static readonly Collider[] hits = new Collider[16];

        public void Build(SaharaGame g, int index, Vector3 at, float yaw)
        {
            game = g; Index = index; home = at; heading = homeHeading = yaw;
            transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
            model = Kit.Model(transform, Info.Path, Vector3.zero, default);
            box = gameObject.AddComponent<BoxCollider>();
            box.center = new(0, 1, 0); box.size = new(Info.Half.x * 2, 1.9f, Info.Half.z * 2);

            Transform Part(string id, Vector3 p, float s = 1) => Kit.Model(model, "Gear/" + id, p, default, s);
            foreach (var (id, p, size) in Info.Fittings)
            {
                var t = Part(id, p, size);
                if (id.StartsWith("Wheel")) wheels.Add(new() { T = t, Radius = p.y, Turn = index == Comb ? (p.z < 0 ? -24 : 0) : p.z > 0 ? 28 : 0 });
                else if (id == "Fan") fans.Add(t);
                else spin = t;
            }
            if (index == Comb) { wingL = Part("RollerWing", Vector3.zero); wingR = Part("RollerWing", Vector3.zero); }
            if (Flies) { beam = Kit.Model(game.transform, "Gear/Beam", Vector3.zero); beam.gameObject.SetActive(false); }
            if (index == Buggy) { turret = Kit.Group(model, "Turret seat", TurretAt); turret.gameObject.SetActive(false); }
            heap = Kit.Crew(model, "Heap", Info.Heap);
            heap.gameObject.SetActive(false);
            foreach (var t in GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;   // the camera ignores it
        }

        // ---------- the turret ----------

        Transform turret, gun, drum; int mounted; float turretYaw, gunPitch;
        float turretSize = 1;       // folded up in the garage, or it would not fit through the door
        /// Where the sand goes in.
        public Vector3 Muzzle => gun ? gun.TransformPoint(0, 0, 1.3f) : MouthPoint;
        /// Right behind the barrel, over its back.
        public Vector3 GunEye(Quaternion look) => gun.position + look * new Vector3(0, mounted == 3 ? 0.72f : 0.54f, -0.80f) * turretSize;

        void Mount(int level)
        {
            mounted = level;
            foreach (Transform c in turret) Destroy(c.gameObject);
            Kit.Model(turret, "Gear/Turret", Vector3.zero);
            gun = Kit.Model(turret, "Gear/TurretGun" + level, GunAt);
            if (!drum) drum = Kit.Model(model, "Gear/TurretTank", Vector3.zero);
            foreach (var t in GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;
            turret.gameObject.SetActive(true);
        }

        /// The barrel follows whoever stands behind it, on every computer.
        void Turn(float dt)
        {
            if (!Armed) return;
            if (mounted != game.Upgrades.Turret) Mount(game.Upgrades.Turret);
            turretSize = Mathf.MoveTowards(turretSize, InGarage ? 0.52f : 1, dt * 1.5f); turret.localScale = Vector3.one * turretSize;
            int who = Gunner; float yaw = 0, pitch = 0; Friend mate = null;
            foreach (var f in game.Net.Friends) if (f.Id == who) mate = f;
            bool eye = who >= 0 && !mate && !game.Player.Behind;      // in first person the view itself points the barrel, see Point
            if (who >= 0 && !eye)
            {
                var way = (mate ? mate.Now.Aim : game.Player.Aim) - gun.position;
                Angles(way, out yaw, out pitch);
            }
            if (!eye)
            {
                float k = 1 - Mathf.Exp(-(who >= 0 ? 14 : 2) * dt);
                turretYaw = Mathf.LerpAngle(turretYaw, yaw, k); gunPitch = Mathf.Lerp(gunPitch, pitch, k); Swivel();
            }
            bool sucks = mate ? mate.Now.Working : who >= 0 && game.Player.Working;
            gun.localPosition = GunAt + (sucks ? new Vector3(0, Mathf.Sin(Time.time * 70) * 0.008f, Mathf.Sin(Time.time * 47) * 0.014f) : Vector3.zero);
            if (!mate || !sucks || (transform.position - game.Player.transform.position).sqrMagnitude > 8100) return;
            game.Player.Stream(mate.Now.Aim, Muzzle, 130 * dt, Gun.Radius * 0.5f);
            game.Sfx.LoopAt("motor_beast", transform.position, 0.3f, 1.1f, 45); game.Sfx.LoopAt("suck_sand", transform.position, 0.45f, 0.9f, 45);
        }

        void Angles(Vector3 way, out float yaw, out float pitch)
        {
            way = model.InverseTransformDirection(way.normalized);
            yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg; pitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(way.y, -1, 1)) * Mathf.Rad2Deg, -75, 82);
        }
        void Swivel() { turret.localRotation = Quaternion.Euler(0, turretYaw, 0); gun.localRotation = Quaternion.Euler(gunPitch, 0, 0); }
        /// First person: the barrel sits exactly in front of the eyes.
        public void Point(Vector3 way) { Angles(way, out turretYaw, out gunPitch); Swivel(); }

        /// The gunner stands in the tub and turns with it.
        public void PlaceGunner(Transform gunner, Transform looks)
        {
            if (!Armed || !turret) { PlaceDriver(gunner, looks); return; }
            gunner.SetPositionAndRotation(turret.TransformPoint(0, 0.06f, -0.12f), turret.rotation);
            looks.localScale = Vector3.Lerp(looks.localScale, Vector3.one * 0.78f * turretSize, Time.deltaTime * 8);
        }

        /// Left alone somewhere for this many seconds, a machine goes home by itself. The sand stays in the tank.
        /// Only the truck waits where you have parked it.
        public const float Patience = 300;

        public void Write(Packet p) { p.Write(transform.position); p.Write(velocity); p.Write(heading); p.Write(altitude); p.Write(scale); p.Write(Load); p.Write(working); }

        /// News from whoever drives it, or has just left it.
        public void Receive(int driver, System.IO.BinaryReader r)
        {
            bool fresh = Driver < 0;
            Driver = driver; toldAt = r.Vector(); velocity = Vector3.ClampMagnitude(r.Vector(), 60); toldYaw = r.Number(); altitude = r.Number(); toldScale = Mathf.Clamp(r.Number(), 0.5f, 2); Load = Mathf.Clamp(r.Number(), 0, Capacity); working = r.ReadBoolean();
            toldTime = Time.time; idle = 0;
            if (driver >= 0 && !(fresh && (toldAt - transform.position).sqrMagnitude > 400)) return;
            heading = toldYaw; scale = toldScale; transform.SetPositionAndRotation(toldAt, Quaternion.Euler(0, heading, 0));
        }

        static readonly string[] engines = { "engine_trolley", "engine_harvester", "engine_mole", "engine_ufo" };

        /// Somebody on another computer is driving.
        void Follow(float dt)
        {
            if (Time.time - toldTime < 0.4f) toldAt += velocity * dt;
            float k = 1 - Mathf.Exp(-12 * dt);
            transform.position = Vector3.Lerp(transform.position, toldAt, k); heading = Mathf.LerpAngle(heading, toldYaw, k); scale = Mathf.Lerp(scale, toldScale, k);
            Lean(dt);
            wings = Mathf.MoveTowards(wings, Index == Comb && !InGarage ? 1 : 0, dt * 1.6f);
            spinSpeed = Mathf.Lerp(spinSpeed, working ? 1 : Flies ? 0.25f : 0, dt * 4);
            if (beam) ShowBeam(working);
            game.Sfx.LoopAt(engines[Index], transform.position, 0.3f, 0.8f + Mathf.Min(2, Speed / Info.Speed) * 0.6f, 60);
            if (!working || (transform.position - game.Player.transform.position).sqrMagnitude > 8100) return;
            var at = transform.position + Quaternion.Euler(0, heading, 0) * new Vector3(0, 0, Flies ? 0 : Info.Front + Info.Radius * 0.35f); at.y = game.Sand.Height(at.x, at.z);
            game.Player.Stream(at, MouthPoint, 130 * dt, Info.Radius * 0.55f);
        }

        void ShowBeam(bool on)
        {
            beam.gameObject.SetActive(on);
            var p = transform.position; float ground = game.Sand.Height(p.x, p.z);
            beam.position = new(p.x, ground, p.z);
            float r = Info.Radius * (0.75f + 0.05f * Mathf.Sin(Time.time * 17));
            beam.localScale = new(r, Mathf.Max(0.1f, p.y + 0.45f * scale - ground), r);
        }

        public void GoHome()
        {
            if (Vector3.Distance(game.Player.transform.position, transform.position) < 80) game.Player.Cloud(transform.position + Vector3.up, 12, 2.5f, 3);
            SendHome();
            game.Sfx.At("whistle", home, 0.5f, 1, 60);
            game.Hud.Toast($"{Info.Name.ToUpperInvariant()} got bored and drove back to garage {Index + 1}.");
        }

        public void SendHome()
        {
            velocity = Vector3.zero; heading = homeHeading; altitude = 0; scale = 1; wings = 0; idle = 0;
            transform.SetPositionAndRotation(home, Quaternion.Euler(0, heading, 0));
        }

        /// Close enough to climb in?
        public bool Near(Vector3 p)
        {
            var l = transform.InverseTransformPoint(p);
            float room = Index == Truck ? 2 : 1.3f, back = Index == Truck ? 3.2f : 1.5f;       // nobody should have to squeeze in to load the truck
            return Mathf.Abs(l.x) < Info.Half.x * scale + room && l.z < Info.Half.z * scale + 1.5f && l.z > -Info.Half.z * scale - back && Mathf.Abs(l.y) < 4;
        }

        /// At the loading side of the truck: everything behind the cabin.
        public bool Behind(Vector3 p) => transform.InverseTransformPoint(p).z < 0.45f * scale;

        /// Close enough for another vehicle to hand over its sand.
        public bool Beside(Vector3 p) { var d = p - transform.position; return new Vector2(d.x, d.z).magnitude < 9; }

        /// A free spot beside the machine for the driver, if there is one.
        public bool ExitSpot(out Vector3 spot)
        {
            float side = Info.Half.x * scale + 0.75f, along = Info.Half.z * scale + 0.9f;
            foreach (var o in new[] { new Vector3(-side, 0, 0), new(side, 0, 0), new(0, 0, along), new(0, 0, -along) })
            {
                var p = transform.position + Quaternion.Euler(0, heading, 0) * o;
                p.y = Floor(p.x, p.z) + 0.05f;
                if (!Hits(p + Vector3.up * 0.95f, new(0.42f, 0.45f, 0.42f), Quaternion.identity)) { spot = p; return true; }
            }
            spot = default;
            return false;
        }

        float Floor(float x, float z)
        {
            float y = game.Sand.Height(x, z);
            return Mathf.Abs(x) <= SandField.SlabX && Mathf.Abs(z) <= SandField.SlabZ ? Mathf.Max(y, SandField.SlabTop) : y;
        }

        // Layer 4 is the base slab: machines drive on it, so it is no obstacle.
        bool Hits(Vector3 centre, Vector3 half, Quaternion rot)
        {
            int n = Physics.OverlapBoxNonAlloc(centre, half, hits, rot, ~(1 << 4), QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (!hits[i].transform.IsChildOf(transform) && !(hits[i] is CharacterController)) return true;
            return false;
        }

        /// Bigger outside, small enough for the garage inside.
        void Grow(float dt)
        {
            float grown = Mathf.MoveTowards(scale, InGarage ? 1 : Info.Grow, 0.9f * dt);
            if (grown <= scale || !Blocked(transform.position, heading, grown)) scale = grown;
        }

        bool Blocked(Vector3 p, float yaw, float size) =>
            Hits(p + Vector3.up * (0.65f + Info.Half.y) * size, Info.Half * size, Quaternion.Euler(0, yaw, 0));

        /// One frame of driving. Returns the sand that was picked up.
        public float Drive(Vector2 input, bool boost, bool up, bool down, bool work, float cameraYaw)
        {
            driven = true;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            Steering = Mathf.MoveTowards(Steering, input.x, dt * 5);
            bool full = Load >= Capacity - 0.01f, on = work && !full && Info.Rate > 0;
            float top = Info.Speed * game.Upgrades.DriveSpeed * (on ? 0.7f : 1);
            boost &= Index == Buggy;
            if (boost) top *= Nitro;
            Grow(dt);

            if (Flies)
            {
                var wish = Quaternion.Euler(0, cameraYaw, 0) * Vector3.ClampMagnitude(new Vector3(input.x, 0, input.y), 1) * (InGarage ? 4 : top);
                velocity = Vector3.MoveTowards(velocity, wish, 26 * dt);
                heading = Mathf.LerpAngle(heading, cameraYaw, 4 * dt);
                altitude = Mathf.Clamp(altitude + ((up ? 1 : 0) - (down ? 1 : 0)) * 9 * dt, InGarage ? 0.2f : 4.5f, 18);
            }
            else
            {
                var forward = Quaternion.Euler(0, heading, 0) * Vector3.forward;
                float along = Vector3.Dot(velocity, forward);
                float want = input.y * (input.y < 0 ? top * 0.5f : top) * (InGarage ? 0.5f : 1);
                along = Mathf.MoveTowards(along, want, (Mathf.Abs(want) < Mathf.Abs(along) ? 26 : boost ? 26 : Index == Buggy ? 18 : 12) * dt);
                // Steering needs a bit of speed, and at full speed it gets heavy.
                float grip = Mathf.Clamp01(Mathf.Abs(along) / 3) * Mathf.Lerp(1, 0.55f, (Mathf.Abs(along) - 15) / 30);
                float turned = heading + input.x * Info.Turn * grip * (along < -0.1f ? -1 : 1) * dt;
                if (!Blocked(transform.position, turned, scale) || Blocked(transform.position, heading, scale)) heading = turned;
                velocity = Quaternion.Euler(0, heading, 0) * Vector3.forward * along;
            }
            Travel(dt);

            float got = 0;
            wings = Mathf.MoveTowards(wings, Index == Comb && !InGarage ? 1 : 0, dt * 1.6f);
            if (on)
            {
                float litres = Mathf.Min(Info.Rate * game.Upgrades.Suction * dt, Capacity - Load);
                if (Index == Comb)
                    for (int i = -1; i <= 1; i++) got += Dig(new Vector3(i * 2.1f * wings, 0, 2.3f), litres / 3);
                else got = Dig(new Vector3(0, 0, Flies ? 0 : Info.Front + Info.Radius * 0.35f), litres);
                Load = Mathf.Min(Capacity, Load + got);
            }
            working = on && got > 0;
            spinSpeed = Mathf.Lerp(spinSpeed, on ? 1 : Flies ? 0.25f : 0, dt * 4);
            if (beam) ShowBeam(on);
            if (Time.time > nextPuff && !Flies && Speed > 3)
            {
                nextPuff = Time.time + (boost ? 0.02f : 0.09f);
                game.Player.Puff(transform.TransformPoint(new Vector3(Random.Range(-0.6f, 0.6f), boost ? 0.7f : 0.2f, -Info.Half.z * scale)), 1);
            }
            return got;
        }

        float Dig(Vector3 local, float litres)
        {
            var at = transform.position + Quaternion.Euler(0, heading, 0) * local;
            float got = game.Sand.Dig(at, Info.Radius, litres);
            at.y = game.Sand.Height(at.x, at.z);
            if (got > 0) game.Player.Stream(at, MouthPoint, (Flies ? 260 : 130) * Time.deltaTime, Info.Radius * 0.55f);
            return got;
        }

        void Travel(float dt)
        {
            var from = transform.position;
            bool stuck = Blocked(from, heading, scale);       // already inside something: let it out
            var step = velocity * dt;
            var to = from + step;
            if (!stuck && Blocked(to, heading, scale))
            {
                var alongX = from + new Vector3(step.x, 0, 0); var alongZ = from + new Vector3(0, 0, step.z);
                if (Speed > 5) { bump = 1; game.Sfx.Play("crash", 0.7f); }
                if (!Blocked(alongX, heading, scale)) to = alongX;
                else if (!Blocked(alongZ, heading, scale)) to = alongZ;
                else to = from;
                velocity = Vector3.MoveTowards(velocity, Vector3.zero, 70 * dt);
            }
            to = Terrain.Keep(to, 2);
            float y = Rest(to) + (Flies ? altitude + 0.12f * Mathf.Sin(Time.time * 2) * Mathf.Clamp01(altitude) : 0);
            var raised = new Vector3(to.x, Mathf.MoveTowards(from.y, y, Mathf.Max(20, Speed * 1.4f) * dt)      /* fast enough for the mountains */, to.z);
            if (stuck || !Flies || !Blocked(raised, heading, scale)) to = raised; else altitude = Mathf.Max(0, Mathf.MoveTowards(altitude, from.y - Rest(to), 20 * dt));
            transform.position = to;
            Lean(dt);
        }

        float Rest(Vector3 p)
        {
            if (Flies) return Floor(p.x, p.z);
            var f = Quaternion.Euler(0, heading, 0) * Vector3.forward * Info.Half.z * scale * 0.75f;
            return (Floor(p.x, p.z) + Floor(p.x + f.x, p.z + f.z) + Floor(p.x - f.x, p.z - f.z)) / 3;
        }

        void Lean(float dt)
        {
            var flat = Quaternion.Euler(0, heading, 0);
            Quaternion want;
            if (Flies)
            {
                var l = Quaternion.Inverse(flat) * velocity;
                want = flat * Quaternion.Euler(l.z * 0.9f, 0, -l.x * 0.9f);
            }
            else
            {
                var p = transform.position; var f = flat * Vector3.forward * Info.Half.z * scale * 0.8f; var r = flat * Vector3.right * Info.Half.x * scale * 0.9f;
                float dz = Floor(p.x + f.x, p.z + f.z) - Floor(p.x - f.x, p.z - f.z), dx = Floor(p.x + r.x, p.z + r.z) - Floor(p.x - r.x, p.z - r.z);
                want = flat * Quaternion.Euler(-Mathf.Clamp(Mathf.Atan2(dz, 2 * f.magnitude) * Mathf.Rad2Deg, -32, 32), 0, Mathf.Clamp(Mathf.Atan2(dx, 2 * r.magnitude) * Mathf.Rad2Deg, -25, 25));
            }
            transform.rotation = Quaternion.Slerp(transform.rotation, want, 9 * dt);
        }

        void Update()
        {
            if (game == null) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (Remote) Follow(dt);
            else if (!driven)
            {
                // Nobody inside: roll out, land, or sink along with the sand.
                velocity = Vector3.zero; spinSpeed = Mathf.Lerp(spinSpeed, 0, dt * 2);
                altitude = Mathf.MoveTowards(altitude, 0, 6 * dt);
                if (beam) beam.gameObject.SetActive(false);
                if (Mathf.Abs(transform.position.y - Rest(transform.position)) > 0.03f) Travel(dt);
            }
            idle = driven || Busy || game.Net.Guest || Index == Truck || !AwayFromHome ? 0 : idle + Time.deltaTime;
            driven = false;
            if (idle > Patience && !game.Finale.Running && Vector3.Distance(game.Player.transform.position, home) > 5) { GoHome(); game.Net.SendHome(Index, true); }

            float along = Vector3.Dot(velocity, transform.forward);
            if (!Remote && Driver < 0) Steering = Mathf.MoveTowards(Steering, 0, dt * 3);
            foreach (var w in wheels)
            {
                w.Angle = Mathf.Repeat(w.Angle + along * dt / (w.Radius * scale) * Mathf.Rad2Deg, 360);
                w.T.localRotation = Quaternion.Euler(0, w.Turn * Steering, 0) * Quaternion.Euler(w.Angle, 0, 0);
            }
            if (Index == Buggy) Turn(dt);
            if (Index == Comb)
            {
                spin.Rotate(spinSpeed * 620 * dt, 0, 0, Space.Self);
                for (int s = -1; s <= 1; s += 2)
                {
                    var w = s < 0 ? wingL : wingR;
                    w.gameObject.SetActive(wings > 0.02f);
                    w.localPosition = new(s * Mathf.Lerp(0.5f, 2.35f, wings), 0.50f, 1.72f);
                    w.localScale = new(Mathf.Lerp(0.05f, 1, wings), 1, 1);
                    w.localRotation = spin.localRotation;
                }
            }
            else if (Flies)
            {
                spin.Rotate(0, spinSpeed * 200 * dt, 0, Space.Self);
                float blow = Driver >= 0 ? 1400 : altitude > 0.05f ? 700 : 0;
                for (int i = 0; i < fans.Count; i++) fans[i].Rotate(0, (i % 2 == 0 ? blow : -blow) * dt, 0, Space.Self);
            }
            box.center = new(0, scale, 0); box.size = new(Info.Half.x * 2 * scale, 1.9f * scale, Info.Half.z * 2 * scale);

            bump = Mathf.MoveTowards(bump, 0, dt * 4);
            model.localScale = scale * new Vector3(1 + bump * 0.05f, 1, 1 - bump * 0.08f);
            float shake = Flies ? 0 : (spinSpeed * 0.012f + (Driver >= 0 ? 0.003f : 0)) * Mathf.Sin(Time.time * 55);
            model.localPosition = new(0, shake, 0);

            float f = heapShown = Mathf.Lerp(heapShown, Capacity > 0 ? Load / Capacity : 0, dt * 6);
            heap.gameObject.SetActive(f > 0.01f);
            float k = Mathf.Pow(f, 0.35f);
            heap.localScale = new(Info.HeapSize.x * k, 0.04f + Info.HeapSize.y * f, Info.HeapSize.z * k);
        }

        /// Where the driver stands, and how much smaller he has to be. He ducks inside the garage.
        public void PlaceDriver(Transform driver, Transform looks)
        {
            driver.SetPositionAndRotation(model.TransformPoint(Info.Seat), transform.rotation);
            float s = Info.SeatScale * scale;
            bool duck = InGarage && !Flies;
            looks.localScale = Vector3.Lerp(looks.localScale, new Vector3(s, s * (duck ? 0.55f : 1), s), Time.deltaTime * 8);
        }

        public void CameraRig(out Vector3 pivot, out float distance)
        {
            pivot = transform.position + Vector3.up * Info.CamHeight * scale;
            distance = Info.CamDistance * Mathf.Lerp(1, scale, 0.9f);
        }
    }
}

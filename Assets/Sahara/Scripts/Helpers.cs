using System.Collections.Generic;
using UnityEngine;

namespace Sahara
{
    /// The crew you can hire: expensive and a little strange. Everybody has a job of their own out in the desert and does it
    /// without you. After every shift they put up a parasol and take a nap. Training makes them stronger and the naps shorter.
    public class Helpers : MonoBehaviour
    {
        public const int Granny = 0, Coon = 1, Camel = 2, Boomer = 3;
        // Per level 1-3
        public static readonly float[] Sweep = { 0, 2500, 12000, 50000 }, Broom = { 0, 1.8f, 2.9f, 4.5f }, Haul = { 0, 90000, 300000, 900000 }, Snout = { 0, 3, 4.8f, 7.5f }, Search = { 0, 80, 50, 30 },
            Fuse = { 0, 30, 24, 18 }, Crater = { 0, 5, 9, 15 }, Blast = { 0, 120000, 600000, 2500000 };
        /// Seconds of work, and seconds under the parasol.
        public static readonly float[] Shift = { 0, 90, 105, 120 }, Nap = { 0, 60, 45, 30 };
        public const float FillTime = 9, PourTime = 3;
        public const int BoxSize = 8;
        /// Where the raccoon leaves what he has found.
        public static readonly Vector3 Box = new(-7.6f, SandField.SlabTop, -13.4f);
        // Their corner of the desert: they start here and eat their way outwards.
        static readonly Vector3[] Corner = { new(-34, 0, 2), new(-20, 0, -24), new(33, 0, 4), new(6, 0, -34) };
        static readonly string[] Names = { "Grandma", "Raccoon", "Camel", "BoomCactus" };
        static readonly float[] Sizes = { 1.25f, 1.35f, 1.2f, 1.3f };

        /// The moving parts of a figure.
        public class Figure { public Transform Body, Arm, Head, Tail, Load; public Transform[] Feet; public Vector3[] Hips; }

        class Walker
        {
            public Figure F; public Transform T, Camp; public Vector3 Goal; public float Yaw, Step, Next, Speed, Hop, Load, Swing, ShiftEnds, NapEnds, Look; public int State, Dry; public float Until; public Transform[] Zs;
        }
        readonly Walker[] crew = new Walker[4];
        class Thrown { public Transform T; public Vector3 From, To; public float Time; public int Level, Kind = -1; }
        readonly List<Thrown> thrown = new();
        readonly List<int> stash = new();
        readonly List<Transform> shown = new();
        SaharaGame game;
        Transform prize, box; int prizeKind = -1;

        public void Build(SaharaGame g) => game = g;
        public Transform Of(int i) => crew[i]?.T;
        public bool Napping(int i) => crew[i] != null && crew[i].Camp;
        /// Everything the raccoon has got hold of, for the save file: in the box, on his head and in the air.
        public List<int> Stash
        {
            get
            {
                var all = new List<int>(stash);
                foreach (var t in thrown) if (t.Kind >= 0) all.Add(t.Kind);
                if (prizeKind >= 0) all.Add(prizeKind);
                return all;
            }
        }
        int Level(int i) => game.Upgrades.HelperLevel(i);

        public void Restore(List<int> kinds) { foreach (int k in kinds) if (k >= 0 && k < FindInfo.All.Length) stash.Add(k); Fill(); }

        /// Hangs arms, legs and heads onto a body. Also used for the pictures in the shop.
        public static Figure Dress(Transform body, int i)
        {
            Transform P(string id, float x, float y, float z) => Kit.Model(body, "Fun/" + id, new(x, y, z));
            var f = new Figure { Body = body };
            switch (i)
            {
                case Granny: f.Arm = P("GrandmaVac", 0, 0.90f, 0); f.Feet = new[] { P("GrandmaFoot", -0.13f, 0.30f, 0.03f), P("GrandmaFoot", 0.13f, 0.30f, 0.03f) }; break;
                case Coon: f.Arm = P("RaccoonArm", 0.24f, 0.70f, 0.02f); f.Tail = P("RaccoonTail", 0, 0.30f, -0.22f); f.Feet = new[] { P("RaccoonFoot", -0.14f, 0.21f, 0.02f), P("RaccoonFoot", 0.14f, 0.21f, 0.02f) }; break;
                case Camel:
                    f.Head = P("CamelHead", 0, 1.30f, 0.52f); f.Load = P("CamelSand", 0, 0, 0); f.Feet = new Transform[4];
                    for (int l = 0; l < 4; l++) f.Feet[l] = P("CamelLeg", l % 2 == 0 ? -0.2f : 0.2f, 0.95f, l < 2 ? 0.40f : -0.48f);
                    break;
                default: f.Arm = P("BoomerArm", 0.29f, 0.70f, 0); f.Feet = new[] { P("BoomerFoot", -0.14f, 0.28f, 0.03f), P("BoomerFoot", 0.14f, 0.28f, 0.03f) }; break;
            }
            f.Hips = System.Array.ConvertAll(f.Feet, t => t.localPosition);
            return f;
        }

        void Update()
        {
            if (!game.Playing || game.Finale.Running) return;
            for (int i = 0; i < 4; i++)
            {
                if (Level(i) == 0) continue;
                var w = crew[i] ??= Hire(i);
                float size = 1 + 0.12f * (Level(i) - 1);        // training makes them grow
                w.T.localScale = Vector3.one * Mathf.MoveTowards(w.T.localScale.x, size * Sizes[i], Time.deltaTime);
                if (game.Net.Guest) { Puppet(w, i); continue; }
                if (Resting(w, i)) continue;
                switch (i)
                {
                    case Granny: Clean(w); break;
                    case Coon: Treasure(w); break;
                    case Camel: Carry(w); break;
                    default: Blow(w); break;
                }
                Move(w, i);
            }
            if (!box && (Level(Coon) > 0 || stash.Count > 0)) PutBox();
            Fly();
        }

        // ---------- multiplayer: the host thinks for them, guests only see them ----------

        struct Seen4 { public bool Known, Nap; public Vector3 At; public float Yaw, Speed, Look, Swing, Load; public int Prize; }
        readonly Seen4[] told = new Seen4[4];
        public bool Anybody { get { foreach (var w in crew) if (w != null) return true; return false; } }

        public void Write(Packet p)
        {
            for (int i = 0; i < 4; i++)
            {
                var w = crew[i];
                p.Write(w != null);
                if (w == null) continue;
                p.Write(w.T.position); p.Write(w.Yaw); p.Write(w.Speed); p.Write(w.Look); p.Write(w.Swing); p.Write(w.Load); p.Write((bool)w.Camp); p.Write((sbyte)(i == Coon ? prizeKind : -1));
            }
        }

        public void Read(System.IO.BinaryReader r)
        {
            for (int i = 0; i < 4; i++)
                if (r.ReadBoolean()) told[i] = new() { At = r.Vector(), Yaw = r.Number(), Speed = r.Number(), Look = r.Number(), Swing = r.Number(), Load = r.Number(), Nap = r.ReadBoolean(), Prize = r.ReadSByte(), Known = true };
        }

        void Puppet(Walker w, int i)
        {
            var s = told[i];
            if (!s.Known) return;
            var p = w.T.position; var to = new Vector3(s.At.x, p.y, s.At.z);
            w.T.position = Flat(to - p) > 30 ? to : Vector3.Lerp(p, to, 1 - Mathf.Exp(-8 * Time.deltaTime));
            w.Yaw = s.Yaw;
            if (s.Nap || w.Camp)
            {
                if (s.Nap && !w.Camp) { w.ShiftEnds = 0; w.State = 0; }
                if (w.Camp) w.NapEnds = s.Nap ? Time.time + 5 : 0;
                if (Resting(w, i)) return;
            }
            w.Speed = s.Speed; w.Step += s.Speed * Time.deltaTime; w.Look = s.Look;
            if (Mathf.Abs(s.Swing) > 1) { w.Swing = s.Swing; told[i].Swing = 0; }
            if (i == Granny) { w.F.Arm.localPosition = new Vector3(0, 0.90f, Mathf.Sin(Time.time * 7) * 0.09f); w.F.Arm.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 3.3f) * 7, 0); }
            if (i == Camel) ShowLoad(w, s.Load, Haul[Level(Camel)]);
            if (i == Coon && s.Prize != prizeKind)
            {
                if (prize) Destroy(prize.gameObject);
                prizeKind = s.Prize >= 0 && s.Prize < FindInfo.All.Length ? s.Prize : -1;
                prize = prizeKind < 0 ? null : Kit.Model(w.F.Body, "Fun/Find" + prizeKind, new(0, 1.42f, 0));
            }
            Move(w, i);
        }

        static void ShowLoad(Walker w, float load, float room)
        {
            w.F.Load.localScale = Vector3.one; w.F.Load.gameObject.SetActive(load > room * 0.05f);
            w.F.Load.localPosition = Vector3.down * 0.22f * (1 - Mathf.Clamp01(load / room));
        }

        /// Something flies through the air on the host's computer.
        public void Toss(Vector3 from, Vector3 to, int kind, int level)
        {
            if (kind >= FindInfo.All.Length || level >= Crater.Length) return;
            thrown.Add(new Thrown { From = from, To = to, Kind = kind < 0 ? -1 : kind, Level = level, T = Kit.Model(transform, kind < 0 ? "Fun/Dynamite" : "Fun/Find" + kind, from, default, kind < 0 ? 2 + level : 1.2f) });
            if (kind < 0) { game.Sfx.At("boomer", from, 0.8f, 1, 50); game.Sfx.At("fuse", from, 0.5f, 1, 60); }
        }

        /// What lies in the raccoon's box right now.
        public List<int> InBox
        {
            get => stash;
            set { stash.Clear(); foreach (int k in value) if (k >= 0 && k < FindInfo.All.Length) stash.Add(k); Fill(); }
        }

        /// The host gives away what is really still there.
        public List<int> HandOut(List<int> wanted) { var got = new List<int>(); foreach (int k in wanted) if (stash.Remove(k)) got.Add(k); Fill(); return got; }
        public void PutBack(List<int> kinds) { foreach (int k in kinds) if (k >= 0 && k < FindInfo.All.Length) stash.Add(k); Fill(); }

        /// A guest gets finds out of the box. Returns what did not fit after all.
        public List<int> Receive(List<int> kinds)
        {
            var back = new List<int>(); int last = -1, n = 0;
            foreach (int k in kinds) if (k >= 0 && k < FindInfo.All.Length) { if (game.Player.Pocket(k)) { last = k; n++; } else back.Add(k); }
            Taken(n, last);
            return back;
        }

        void Taken(int n, int last)
        {
            if (n == 0) { game.Hud.Toast("Your pockets are full. The museum would like to see that!"); game.Sfx.Ui("deny"); }
            else if (n == 1) game.Finds.Announce(last);
            else { game.Hud.Toast($"{n} finds from Rocco! Off to the museum."); game.Sfx.Play("pickup", 0.8f, 1.1f); }
        }

        Walker Hire(int i)
        {
            var w = new Walker { T = Kit.Group(transform, Names[i], Vector3.zero) };
            w.T.localScale = Vector3.one * 0.2f;
            w.F = Dress(Kit.Model(w.T, "Fun/" + Names[i], Vector3.zero), i);
            // They jump out of a cloud at the edge of the base and march off to work.
            var p = Outside(Corner[i]); p.y = game.Sand.Height(p.x, p.z);
            w.T.position = w.Goal = p;
            game.Player.Cloud(p + Vector3.up, 10, 2, 3);
            w.Next = Time.time + 2; w.ShiftEnds = Time.time + Shift[1] * Random.Range(0.8f, 1.1f);
            return w;
        }

        // ---------- walking ----------

        Vector3 Me => game.Player.transform.position;
        /// Dust and streams are only worth it where somebody can see them.
        bool Seen(Walker w) => Flat(w.T.position - Me) < 90;
        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;
        static bool OnBase(Vector3 p, float margin) => Mathf.Abs(p.x) < SandField.SlabX + margin && Mathf.Abs(p.z) < SandField.SlabZ + margin;

        /// Nobody walks across the base; the way there ends at its edge.
        static Vector3 Outside(Vector3 p, float margin = 1.6f)
        {
            if (!OnBase(p, margin)) return Terrain.Keep(p, 3);
            float dx = SandField.SlabX + margin - Mathf.Abs(p.x), dz = SandField.SlabZ + margin - Mathf.Abs(p.z);
            if (dx < dz) p.x = Mathf.Sign(p.x) * (SandField.SlabX + margin); else p.z = Mathf.Sign(p.z) * (SandField.SlabZ + margin);
            return p;
        }

        /// One step towards the goal. True when there.
        bool Walk(Walker w, Vector3 goal, float speed, float near)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            var p = w.T.position; var way = goal - p; way.y = 0;
            bool there = way.magnitude < near;
            w.Speed = Mathf.MoveTowards(w.Speed, there ? 0 : speed, dt * 18);
            if (!there) w.Yaw = Mathf.MoveTowardsAngle(w.Yaw, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 420 * dt);
            var step = Quaternion.Euler(0, w.Yaw, 0) * Vector3.forward * w.Speed * dt;
            if (OnBase(p + step, 1) && !there)
            {
                // Around the base, not through it: along the edge, over the corner that is closer to the goal
                bool side = Mathf.Abs(p.x) - SandField.SlabX > Mathf.Abs(p.z) - SandField.SlabZ;
                float at = side ? p.z : p.x, to = side ? goal.z : goal.x, half = side ? SandField.SlabZ : SandField.SlabX, across = side ? goal.x * Mathf.Sign(p.x) : goal.z * Mathf.Sign(p.z);
                if (across < (side ? SandField.SlabX : SandField.SlabZ) && Mathf.Abs(to) < half + 1) to = (Mathf.Abs(to + at) < 0.5f ? 1 : Mathf.Sign(to + at)) * (half + 3);
                float go = Mathf.Sign(to - at) * w.Speed * dt;
                step = side ? new(0, 0, go) : new(go, 0, 0);
                w.Yaw = Mathf.MoveTowardsAngle(w.Yaw, Mathf.Atan2(step.x, step.z) * Mathf.Rad2Deg, 420 * dt);
            }
            var gap = p + step - Me; gap.y = 0;
            if (!game.Player.Ride && gap.magnitude < 1.5f && gap.magnitude > 0.01f) step += gap.normalized * 4 * dt;
            w.T.position = Outside(p + step, 0.8f);
            w.Step += w.Speed * dt;
            return there;
        }

        /// Everything that wobbles.
        void Move(Walker w, int i)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f), go = Mathf.Clamp01(w.Speed / 3), beat = w.Step * (i == Camel ? 1.9f : 2.6f);
            var p = w.T.position; p.y = Mathf.Lerp(p.y, game.Sand.Height(p.x, p.z), dt * 14); w.T.position = p;
            w.T.rotation = Quaternion.Slerp(w.T.rotation, Quaternion.Euler(0, w.Yaw, 0), dt * 12);
            w.Hop = Mathf.MoveTowards(w.Hop, 0, dt * 2);
            float bounce = i == Camel ? 0.05f : i == Boomer ? 0.12f : 0.06f, breathe = Mathf.Sin(Time.time * 2.2f + i) * 0.012f * (1 - go);
            w.F.Body.localPosition = Vector3.up * (Mathf.Abs(Mathf.Sin(beat)) * bounce * go + Mathf.Sin(w.Hop * Mathf.PI) * 0.7f);
            w.F.Body.localRotation = Quaternion.Euler(Mathf.Clamp01(w.Speed / 9) * 8, 0, Mathf.Sin(beat) * (i == Camel ? 2.5f : 5) * go);
            w.F.Body.localScale = new Vector3(1 - breathe, 1 + breathe, 1 - breathe);
            for (int f = 0; f < w.F.Feet.Length; f++)
            {
                float a = beat + (f is 0 or 3 ? 0 : Mathf.PI);
                w.F.Feet[f].localRotation = Quaternion.Euler(Mathf.Sin(a) * (i == Camel ? 28 : 42) * go, 0, 0);
                w.F.Feet[f].localPosition = w.F.Hips[f] + Vector3.up * Mathf.Max(0, Mathf.Cos(a)) * 0.05f * go;
            }
            if (w.F.Tail) w.F.Tail.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * (3 + 6 * go)) * 22, 0);
            if (w.F.Head) w.F.Head.localRotation = Quaternion.Slerp(w.F.Head.localRotation, Quaternion.Euler(w.Look + Mathf.Sin(beat) * 4 * go + Mathf.Sin(Time.time * 1.3f) * 2, 0, 0), dt * 5);
            if (i != Granny && w.F.Arm) { w.Swing = Mathf.MoveTowards(w.Swing, 0, dt * 260); w.F.Arm.localRotation = Quaternion.Euler(w.Swing + Mathf.Sin(beat) * 14 * go, 0, 0); }
        }

        void Face(Walker w, Vector3 at) { var d = at - w.T.position; w.Yaw = Mathf.MoveTowardsAngle(w.Yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 300 * Time.deltaTime); }
        /// Nobody watches somebody walk for minutes: the longer the way, the faster.
        float Hurry(Walker w, Vector3 goal, float slow = 3.5f) => Mathf.Clamp(Flat(goal - w.T.position) * 0.6f, slow, 22);

        // ---------- the nap ----------

        bool Resting(Walker w, int i)
        {
            if (!w.Camp)
            {
                // Nobody drops everything in the middle of a job
                if (Time.time < w.ShiftEnds || w.State != 0) return false;
                w.NapEnds = Time.time + Nap[Level(i)]; w.Speed = 0;
                w.Camp = Kit.Group(w.T, "Camp", Vector3.zero);
                bool big = i == Camel;
                Kit.Model(w.Camp, "Fun/Parasol", new(big ? -1.15f : -0.85f, 0, big ? 0.2f : -0.25f), new(4, 0, -5), big ? 1.15f : 0.85f);
                Kit.Model(w.Camp, "Fun/Drink", new(big ? 1.0f : 0.72f, 0, 0.25f));
                if (!big) Kit.Model(w.Camp, "Fun/Lounger", new(0, 0, 0.05f), default, 1.12f);
                w.Zs = new Transform[3]; for (int z = 0; z < 3; z++) w.Zs[z] = Kit.Model(w.Camp, "Fun/SleepZ", Vector3.zero);
                if (Seen(w)) { game.Player.Cloud(w.T.position + Vector3.up * 0.6f, 6, 1.6f, 2); game.Sfx.At(i switch { Granny => "grandma", Coon => "raccoon", Camel => "camel", _ => "pop" }, w.T.position, 0.5f, 0.8f, 30); }
            }
            float left = w.NapEnds - Time.time;
            if (left <= 0)
            {
                Destroy(w.Camp.gameObject); w.Camp = null; w.Hop = 1;
                if (w.F.Arm) w.F.Arm.gameObject.SetActive(true);
                w.ShiftEnds = Time.time + Shift[Level(i)];
                return false;
            }
            var p = w.T.position; p.y = Mathf.Lerp(p.y, game.Sand.Height(p.x, p.z), Time.deltaTime * 14); w.T.position = p;
            w.T.rotation = Quaternion.Slerp(w.T.rotation, Quaternion.Euler(0, w.Yaw, 0), Time.deltaTime * 8);
            float snore = Mathf.Sin(Time.time * 1.8f + i), k = Time.deltaTime * 6;
            Vector3 lie; Quaternion turn; Vector3 dream;
            if (i == Camel)
            {
                lie = new(0, -0.74f, 0); turn = Quaternion.identity; dream = new(0, 1.7f, 1.2f);
                for (int f = 0; f < 4; f++) w.F.Feet[f].localRotation = Quaternion.Slerp(w.F.Feet[f].localRotation, Quaternion.Euler(f < 2 ? -84 : 84, 0, 0), k);
                w.F.Head.localRotation = Quaternion.Slerp(w.F.Head.localRotation, Quaternion.Euler(24 + snore * 3, 0, 0), k);
            }
            else
            {
                lie = new(0, 0.44f, 0.50f); turn = Quaternion.Euler(-58, 0, 0); dream = new(0, 1.35f, -0.55f);
                if (i == Granny) w.F.Arm.gameObject.SetActive(false);           // she lets the vacuum rest, too
                for (int f = 0; f < 2; f++) w.F.Feet[f].localRotation = Quaternion.Slerp(w.F.Feet[f].localRotation, Quaternion.Euler(-18, f == 0 ? -14 : 14, 0), k);
                if (w.F.Tail) w.F.Tail.localRotation = Quaternion.Euler(35, 60, 0);
            }
            w.F.Body.localPosition = Vector3.Lerp(w.F.Body.localPosition, lie, k); w.F.Body.localRotation = Quaternion.Slerp(w.F.Body.localRotation, turn, k);
            w.F.Body.localScale = new Vector3(1 + snore * 0.02f, 1, 1 + snore * 0.035f);
            for (int z = 0; z < 3; z++)
            {
                float t = (Time.time * 0.28f + z / 3f) % 1;
                w.Zs[z].localPosition = dream + new Vector3(0.25f * Mathf.Sin(t * 5 + z), t * 1.5f, 0);
                w.Zs[z].localScale = Vector3.one * 0.75f * Mathf.Sin(t * Mathf.PI);
                w.Zs[z].rotation = Quaternion.Euler(0, game.Player.CameraYaw + 180, 12 * Mathf.Sin(t * 6));
            }
            return true;
        }

        // ---------- what they do ----------

        /// The next sand to work on: around where he stands, and somewhere else if there is nothing left.
        void Search4Sand(Walker w, int i, float spread)
        {
            var from = w.Dry > 1 ? Corner[i] + new Vector3(Random.Range(-60f, 60f), 0, Random.Range(-60f, 60f)) : w.T.position + new Vector3(Random.Range(-spread, spread), 0, Random.Range(-spread, spread));
            if (game.Sand.NearestSand(Terrain.Keep(from, 4), out var dirt)) w.Goal = Outside(dirt, 1.2f);
            w.Dry++;
        }

        /// Grandma cannot stand crumbs. She vacuums her way out from the west side of the base.
        void Clean(Walker w)
        {
            int l = Level(Granny);
            if (Time.time > w.Next)
            {
                Search4Sand(w, Granny, 5); w.Next = Time.time + 7;
                if (Random.value < 0.08f) game.Sfx.At("grandma", w.T.position, 0.5f, 1, 26);
            }
            if (Walk(w, w.Goal, Hurry(w, w.Goal, 2.6f), 0.9f)) w.Next = Mathf.Min(w.Next, Time.time + 0.8f);
            var mouth = w.T.position + w.T.forward * 1.25f;
            float got = OnBase(mouth, 0) ? 0 : game.Sand.Dig(mouth, Broom[l], Sweep[l] * Mathf.Min(Time.deltaTime, 0.05f));
            // To and fro, to and fro
            w.F.Arm.localPosition = new Vector3(0, 0.90f, Mathf.Sin(Time.time * 7) * 0.09f); w.F.Arm.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 3.3f) * 7, 0);
            if (got <= 0) return;
            w.Dry = 0;
            game.Player.Earn(got);
            if (!Seen(w)) return;
            game.Player.Stream(new(mouth.x, game.Sand.Height(mouth.x, mouth.z), mouth.z), w.T.position + Vector3.up * 0.9f, 30 * Time.deltaTime, 0.6f);
            game.Sfx.LoopAt("motor_grandma", w.T.position, 0.18f, 1.25f, 22);
        }

        /// The raccoon wanders from find to find, digs, and carries the loot to his box on the base.
        void Treasure(Walker w)
        {
            switch (w.State)
            {
                case 0:     // sniffs around until the next idea
                    if (Walk(w, w.Goal, 2.6f, 0.8f) && Random.value < Time.deltaTime * 0.8f) w.Goal = Outside(w.T.position + new Vector3(Random.Range(-7f, 7f), 0, Random.Range(-7f, 7f)));
                    if (Time.time < w.Next || stash.Count >= BoxSize || !game.Finds.Buried(w.T.position, out var at)) break;
                    w.State = 1; w.Goal = Outside(at, 1.2f);
                    break;
                case 1:     // on the way to something old
                    if (!Walk(w, w.Goal, Hurry(w, w.Goal, 4.5f), 1.1f)) break;
                    w.State = 2; w.Until = Time.time + 3;
                    game.Sfx.At("raccoon", w.T.position, 0.7f, 1, 35);
                    break;
                case 2:     // shovels
                    Walk(w, w.T.position, 0, 1);
                    if (w.Swing <= 0) { w.Swing = 70; if (Seen(w)) game.Player.Puff(w.T.position + w.T.forward * 0.8f + Vector3.up * 0.2f, 3); }
                    if (Time.time < w.Until) break;
                    prizeKind = game.Finds.Snatch(w.T.position); w.Next = Time.time + Search[Level(Coon)];
                    if (prizeKind < 0) { w.State = 0; break; }
                    prize = Kit.Model(w.F.Body, "Fun/Find" + prizeKind, new(0, 1.42f, 0)); w.Hop = 1; w.State = 3; w.Goal = Outside(Box, 1.2f);
                    game.Sfx.At("sparkle", w.T.position, 0.6f, 1.2f, 40);
                    break;
                default:    // home with it, on the head
                    if (!Walk(w, w.Goal, Hurry(w, w.Goal, 5), 0.9f)) break;
                    Face(w, Box); w.Hop = 1; w.State = 0;
                    thrown.Add(new Thrown { From = prize.position, To = Box + Vector3.up * 0.7f, Kind = prizeKind, T = Kit.Model(transform, "Fun/Find" + prizeKind, prize.position, default, 1.2f) });
                    game.Net.Throw(prize.position, Box + Vector3.up * 0.7f, prizeKind, 0);
                    Destroy(prize.gameObject); prize = null; prizeKind = -1;
                    break;
            }
        }

        void PutBox()
        {
            box = Kit.Model(transform, "Base/CrateLow", Box, new(0, 0, 0), 0.9f);
            var c = box.gameObject.AddComponent<BoxCollider>(); c.center = new(0, 0.35f, 0); c.size = new(1.5f, 0.7f, 0.9f);
            Kit.Sign(box, "ROCCO'S LOOT", new(0, 0.36f, -0.52f), 1.35f, 0.3f, Palette.Cream);
            Fill();
        }

        void Fill()
        {
            foreach (var t in shown) if (t) Destroy(t.gameObject);
            shown.Clear();
            for (int i = 0; box && i < stash.Count; i++) shown.Add(Kit.Model(box, "Fun/Find" + stash[i], new(-0.55f + 0.365f * (i % 4), 0.58f, i < 4 ? -0.17f : 0.2f), new(0, 160 + i * 47, i * 13 % 30 - 15), 0.75f));
        }

        /// The line at the bottom of the screen in front of the box, or null.
        public string Interact(PlayerController p, bool use)
        {
            if (!box || Flat(p.transform.position - Box) > 2.1f) return null;
            if (stash.Count == 0) return "ROCCO'S LOOT: Still empty. He is digging as fast as he can.";
            if (!use) return $"{Keys.Tag(Act.Use)}  Take {(stash.Count == 1 ? "the find" : $"{stash.Count} finds")} out of Rocco's box";
            if (game.Net.Guest)
            {
                // Only what fits: kinds that are already in the pockets, and new ones while there are slots
                var want = new List<int>(); int free = PlayerController.Slots - 1 - p.Pockets.Count;
                foreach (int k in stash) if (p.Carries(k) || want.Contains(k) || free-- > 0) want.Add(k);
                if (want.Count == 0) Taken(0, -1); else game.Net.AskBox(want);
                return null;
            }
            int last = -1, n = 0;
            while (stash.Count > 0 && p.Pocket(stash[0])) { last = stash[0]; stash.RemoveAt(0); n++; }
            Fill(); game.Net.SendStash();
            Taken(n, last);
            return null;
        }

        /// The camel fills its baskets somewhere in the east and trots to the conveyor belt.
        void Carry(Walker w)
        {
            int l = Level(Camel); float room = Haul[l];
            ShowLoad(w, w.Load, room);
            w.Look = 0;
            switch (w.State)
            {
                case 0:     // off to the sand
                    if (Time.time > w.Next) { Search4Sand(w, Camel, 9); w.Next = Time.time + 20; }
                    if (!Walk(w, w.Goal, Hurry(w, w.Goal, 3.5f), 1.4f)) break;
                    w.State = 1; w.Until = Time.time + 3; w.Next = 0;
                    break;
                case 1:     // nose down, and in it goes
                    w.Look = 62;
                    if (Time.time > w.Next) { w.Next = Time.time + 0.7f; if (game.Sand.NearestSand(w.T.position + w.T.forward, out var more)) w.Goal = Outside(more, 1.2f); }
                    Walk(w, w.Goal, 5, 1.8f);
                    var mouth = w.T.position + w.T.forward * 1.9f;
                    float got = OnBase(mouth, 0) ? 0 : game.Sand.Dig(mouth, Snout[l], Mathf.Min(room - w.Load, room / FillTime * Mathf.Min(Time.deltaTime, 0.05f)));
                    if (got > 0)
                    {
                        w.Load += got; w.Until = Time.time + 0.8f; w.Dry = 0;
                        if (Seen(w)) { game.Player.Stream(new(mouth.x, game.Sand.Height(mouth.x, mouth.z), mouth.z), w.T.position + Vector3.up * 1.9f, 50 * Time.deltaTime, 0.7f); game.Sfx.LoopAt("suck_sand", w.T.position, 0.22f, 0.8f, 24); }
                    }
                    if (w.Load >= room - 1) { w.State = 2; w.Goal = Outside(Basecamp.SellPoint, 1.4f); if (Seen(w)) game.Sfx.At("camel", w.T.position, 0.5f, 1, 35); }
                    else if (Time.time > w.Until) { w.State = 0; w.Next = 0; }     // nothing left here
                    break;
                case 2:     // a full camel has right of way
                    if (Random.value < Time.deltaTime * 0.7f && Seen(w)) game.Sfx.At("camelbell", w.T.position, 0.4f, 1, 30);
                    if (!Walk(w, w.Goal, Hurry(w, w.Goal, 5), 1.3f)) break;
                    w.State = 3;
                    break;
                default:    // everything onto the belt
                    Walk(w, w.T.position, 0, 1); Face(w, Basecamp.SellPoint);
                    float pour = Mathf.Min(w.Load, room / PourTime * Mathf.Min(Time.deltaTime, 0.05f));
                    w.Load -= pour; game.Player.Earn(pour);
                    if (Seen(w)) { game.Player.Stream(w.T.position + Vector3.up * 1.9f, Basecamp.SellPoint + Vector3.up * 0.8f, 60 * Time.deltaTime, 0.3f); game.Sfx.LoopAt("conveyor", w.T.position, 0.4f, 1.1f, 30); }
                    if (w.Load > 1) break;
                    w.Load = 0; w.State = 0; w.Next = 0; w.Hop = 0.6f;
                    if (Seen(w)) game.Sfx.At("cash", w.T.position, 0.4f, 1, 35);
                    break;
            }
        }

        /// The cactus with the helmet has a quarry in the south. He loves his job a little too much.
        void Blow(Walker w)
        {
            int l = Level(Boomer);
            if (w.State == 0)
            {
                if (Walk(w, w.Goal, Hurry(w, w.Goal, 3), 1) && Random.value < Time.deltaTime * 0.7f) w.Goal = Outside(w.T.position + new Vector3(Random.Range(-6f, 6f), 0, Random.Range(-6f, 6f)));
                if (Time.time < w.Next) return;
                // The thickest sand around, but never next to your shoes
                Search4Sand(w, Boomer, 14); var middle = w.Goal; float best = 0;
                for (int i = 0; i < 24; i++)
                {
                    var c = middle + Quaternion.Euler(0, Random.Range(0, 360f), 0) * Vector3.forward * Random.Range(0f, 16f);
                    if (!Terrain.Inside(c.x, c.z, 6) || OnBase(c, Crater[l] + 2) || Flat(c - Me) < Crater[l] + 13) continue;
                    float deep = game.Sand.Height(c.x, c.z) - Terrain.Ground(c.x, c.z);
                    if (deep > best) { best = deep; w.Goal = c; }
                }
                if (best < 0.1f) { w.Next = Time.time + 3; return; }
                w.Dry = 0; w.State = 1;
                return;
            }
            if (w.State == 1)
            {
                // Close enough to throw, far enough to laugh
                if (!Walk(w, w.Goal, Hurry(w, w.Goal, 4), 9 + Crater[l])) return;
                w.State = 2; w.Until = Time.time + 0.7f; w.Swing = -200;
                return;
            }
            Face(w, w.Goal); Walk(w, w.T.position, 0, 1);
            if (Time.time < w.Until || w.State == 3) { if (w.State == 3 && Time.time > w.Until) { w.State = 0; w.Goal = w.T.position; } return; }
            var hand = w.T.position + Vector3.up * 2; var to = w.Goal; to.y = game.Sand.Height(to.x, to.z);
            thrown.Add(new Thrown { From = hand, To = to, Level = l, T = Kit.Model(transform, "Fun/Dynamite", hand, default, 2 + l) });
            game.Net.Throw(hand, to, -1, l);
            game.Sfx.At("boomer", w.T.position, 0.8f, 1, 50); game.Sfx.At("fuse", w.T.position, 0.5f, 1, 60);
            w.Hop = 1; w.State = 3; w.Until = Time.time + 2.6f; w.Next = Time.time + Fuse[l];
        }

        void Fly()
        {
            for (int i = thrown.Count - 1; i >= 0; i--)
            {
                var s = thrown[i];
                s.Time += Time.deltaTime / (s.Kind >= 0 ? 0.8f : 1.7f);
                float k = Mathf.Clamp01(s.Time);
                s.T.position = Vector3.Lerp(s.From, s.To, k) + Vector3.up * ((s.Kind >= 0 ? 6 : 36) * k * (1 - k));
                s.T.Rotate(500 * Time.deltaTime, 160 * Time.deltaTime, 0);
                if (k < 1) continue;
                Destroy(s.T.gameObject); thrown.RemoveAt(i);
                if (s.Kind < 0) { Explode(s.To, Crater[s.Level], Blast[s.Level]); continue; }
                if (!game.Net.Guest) { stash.Add(s.Kind); Fill(); game.Net.SendStash(); }
                game.Sfx.At("drop", s.To, 0.6f, 1, 30);
                if (stash.Count == BoxSize) game.Hud.Toast("ROCCO: The box is full! Come and get your junk.");
                else if (!game.Base.Museum.Has(s.Kind) && !game.Player.Carries(s.Kind) && stash.FindAll(x => x == s.Kind).Count == 1) game.Hud.Toast("ROCCO: Something NEW for the museum is in my box!");
            }
        }

        void Explode(Vector3 at, float radius, float litres)
        {
            float got = 0;
            for (int i = 0; i < 3 && !game.Net.Guest; i++) got += game.Sand.Dig(at, radius * (1 - 0.2f * i), litres / 3);
            var p = game.Player;
            p.Earn(got);
            if (Flat(at - Me) < 200) { p.Cloud(at + Vector3.up, 26, radius * 0.9f, radius * 2.6f); p.Burst(at + Vector3.up * 0.5f, 14, 1.2f, 9); }
            game.Sfx.At("boom", at, 0.9f, 1.15f - radius * 0.04f, 110);
            p.Shake(0.6f, at);
        }
    }
}

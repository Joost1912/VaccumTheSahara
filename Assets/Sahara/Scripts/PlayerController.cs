using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sahara
{
    public class PlayerController : MonoBehaviour
    {
        public int Tier { get; private set; }
        public Machine Ride { get; private set; }
        /// Sitting in something that carries sand. In the buggy you keep your own bag on your lap.
        bool Hauls => Ride && Ride.Capacity > 0;
        /// At the turret of the buggy. Somebody else drives, or nobody does.
        public bool Gunning { get; private set; }
        public bool Drives(Machine m) => Ride == m && !Gunning;
        /// What is in the own bag while sitting in a buggy that has a tank. The conveyor takes that, too.
        public float Lap => Hauls && Ride.Index == Machine.Buggy ? load : 0;
        public float Load => Hauls ? Ride.Load : load;
        public long Money { get; private set; }

        // The inventory: slot 0 is the tool, the others hold finds, stacked by kind.
        public const int Slots = 5;
        public int Slot { get; private set; }
        readonly List<(int kind, int count)> pockets = new();
        public IReadOnlyList<(int kind, int count)> Pockets => pockets;
        /// The find in the hand, or -1 while the tool is out.
        public int Holding => Slot > 0 && Slot <= pockets.Count ? pockets[Slot - 1].kind : -1;
        public bool Emoting => body && body.Emoting;
        public ToolInfo Tool => Tools.All[Tier];
        public float Capacity => Hauls ? Ride.Capacity : Tool.Bag * game.Upgrades.BagSize;
        public float Fullness => Load / Capacity;
        public string GearName => Gunning ? Ride.Gun.Name : Ride ? Ride.Info.Name : Tool.Name;
        public bool Owns(int tier) => owned[tier];
        public float CameraYaw => yaw;

        SaharaGame game;
        readonly bool[] owned = new bool[Tools.All.Length];
        float load, lastLook, sceneUntil;
        Vector3 sceneFrom, sceneAt;
        CharacterController cc;
        Mascot body;
        Arms arms;
        Transform bodyNozzle, armNozzle;
        float eyeY, rideYaw, duck = 1, shake, orbit, walked, nextSqueeze;
        bool behind;
        /// The sand flies to where the tool really is, or to where it seems to be in first person.
        Vector3 Nozzle => behind || Ride ? bodyNozzle.position : arms.Real(armNozzle.position);
        public Mascot Body => body;
        public bool Behind { get => behind; set { behind = value; if (body) { body.ShadowOnly(!behind); arms.Show(!behind); } if (behind) pitch = Mathf.Clamp(pitch, -25, 65); } }
        Camera cam;
        ParticleSystem grains, puffs, chunks;
        Vector3 planar;
        float fall, yaw, pitch = 16, nextScoop, emitDebt, moneyFraction, nextFullHint, pourUntil, nextDribble;
        bool grounded, working;
        Vector3 aim;
        public Vector3 Aim => aim;
        public bool Working => working;

        // Lets an automated test drive the player without a keyboard.
        public bool TestMode, TestUnlocked;      // TestUnlocked: read real keys although the test cannot catch the cursor
        public Vector2 TestMove;
        public bool TestWork, TestBoost, TestUp;
        public void TestFill(float part) => SetLoad(part * Capacity);
        void SetLoad(float litres) { if (Hauls) Ride.Load = litres; else load = litres; }

        public void Init(SaharaGame g, Camera c)
        {
            game = g; cam = c;
            owned[0] = true;
            cam.nearClipPlane = 0.04f;
            cam.cullingMask &= ~(1 << UpgradeMenu.StageLayer);
            cc = gameObject.AddComponent<CharacterController>();
            cc.height = 1.6f; cc.radius = 0.42f; cc.center = new(0, 0.82f, 0); cc.stepOffset = 0.45f; cc.slopeLimit = 60;
            grains = MakeParticles("Sand grains", Palette.Sand, 1500, 0);
            chunks = MakeParticles("Chunks", new Color(0.56f, 0.35f, 0.26f), 300, 1.6f);
            puffs = MakeParticles("Dust puffs", new Color(1f, 0.86f, 0.62f), 500, -0.05f);
        }

        /// Slips into one of the six characters.
        public void Dress(int mascot)
        {
            if (body) { body.gameObject.SetActive(false); Destroy(body.gameObject); Destroy(arms.gameObject); }
            var who = Mascots.All[mascot];
            body = Kit.Group(transform, who.Name, Vector3.zero).gameObject.AddComponent<Mascot>();
            body.Build(who);
            arms = Kit.Group(cam.transform, "Arms", Vector3.zero).gameObject.AddComponent<Arms>();
            arms.Build(cam, who);
            if (Ride) Hold(0); else HoldSlot();
            Behind = Options.Behind;
            cam.fieldOfView = Options.View;
        }

        void Hold(int tier) { charge = whirl = 0; Hopping = false; bodyNozzle = body.Hold(tier); armNozzle = arms.Hold(tier); }
        /// Hands show what the chosen slot holds.
        void HoldSlot() { if (body && !Ride) Hold(Holding >= 0 ? Tools.FindBase + Holding : Tier); }
        /// What the hands are busy with, for the animations.
        ToolInfo InHand => Holding >= 0 ? Tools.Treasure : Tool;

        public void Select(int slot)
        {
            if (slot < 0 || slot >= Slots || slot > pockets.Count || slot == Slot) return;
            Slot = slot; HoldSlot(); Bump(-3); game.Sfx.Play("click", 0.35f, 0.9f + slot * 0.08f);
        }

        public bool Carries(int kind) => CountOf(kind) > 0;
        public int CountOf(int kind) { foreach (var p in pockets) if (p.kind == kind) return p.count; return 0; }

        /// Puts a find into the inventory. False if there is no room.
        public bool Pocket(int kind)
        {
            int i = pockets.FindIndex(p => p.kind == kind);
            if (i >= 0) return false;       // there is only one of each
            if (pockets.Count >= Slots - 1)
            {
                if (Time.time > nextPocketHint) { nextPocketHint = Time.time + 6; game.Hud.Toast("POCKETS FULL!  Bring your finds to the MUSEUM at the base."); game.Sfx.Play("deny", 0.6f); }
                return false;
            }
            pockets.Add((kind, 1));
            return true;
        }
        float nextPocketHint;

        public bool TakeOut(int kind)
        {
            int i = pockets.FindIndex(p => p.kind == kind);
            if (i < 0) return false;
            if (pockets[i].count > 1) { pockets[i] = (kind, pockets[i].count - 1); return true; }
            pockets.RemoveAt(i);
            if (Slot == i + 1) Slot = 0; else if (Slot > i + 1) Slot--;
            HoldSlot();
            return true;
        }

        /// Is there room for one more of this kind?
        public bool Fits(int kind) => !Carries(kind) && pockets.Count < Slots - 1;

        /// What the others need to know to draw this player.
        public Look Describe() => new()
        {
            At = transform.position, Velocity = Ride ? Vector3.zero : planar + Vector3.up * (grounded ? 0 : fall), Aim = aim, Yaw = transform.eulerAngles.y, Fullness = load / (Tool.Bag * game.Upgrades.BagSize),
            Hand = Holding >= 0 ? Tools.FindBase + Holding : Tier, Ride = Ride ? Ride.Index : -1, Grounded = grounded, Working = working && (!Ride || Gunning), Gunning = Gunning, Pouring = Time.time < pourUntil, Emoting = Emoting
        };

        public void Shake(float power, Vector3 from) => shake = Mathf.Max(shake, power * Mathf.Clamp01(1.2f - Vector3.Distance(from, transform.position) / 90));
        void Bump(float k) { body.Bump(k); arms.Kick(-k * 0.12f); }

        public void Store(World w)
        {
            w.Money = Money; w.Tier = Tier; w.Load = load; w.Tools.Clear();
            for (int i = 1; i < owned.Length; i++) if (owned[i]) w.Tools.Add(i);
            w.Pockets.Clear();
            foreach (var (kind, count) in pockets) for (int i = 0; i < count; i++) w.Pockets.Add(kind);
        }

        public void Restore(World w)
        {
            Money = w.Money;
            foreach (int i in w.Tools) if (i > 0 && i < owned.Length) owned[i] = true;
            Tier = w.Tier > 0 && w.Tier < owned.Length && owned[w.Tier] ? w.Tier : 0;
            load = Mathf.Clamp(w.Load, 0, Capacity);
            foreach (int k in w.Pockets) if (k >= 0 && k < FindInfo.All.Length) Pocket(k);
        }

        void Update()
        {
            if (!game.Playing) return;
            CountTeam();
            if (pourInto && Time.time < pourUntil) Stream(Ride ? Ride.transform.position + Vector3.up * 1.5f : Nozzle, pourInto.Bed, 200 * Time.deltaTime, 0.15f);
            ReadInput(out var move, out var sprint, out var jump, out var work, out var use, out var up, out var down);
            if (Ride)
            {
                if (jump && Ride.Armed) SwapSeat();
                if (Gunning) Shoot(work); else Driving(move, sprint, up, down, work);
                if (Ride) game.Base.Interact(this, use);
                return;
            }
            Emotes(move, jump, work);
            Move(move, sprint, jump, work);
            Work(work);
            game.Base.Interact(this, use);
            Footsteps();
            body.Animate(planar + Vector3.up * fall, Holding >= 0 ? 0 : Fullness, grounded, working, aim, InHand, Time.time < pourUntil);
            arms.Animate(grounded ? planar.magnitude : 0, Holding >= 0 ? 0 : Fullness, grounded, working, InHand, Time.time < pourUntil, yaw, pitch);
            Dribble();
        }

        void ReadInput(out Vector2 move, out bool sprint, out bool jump, out bool work, out bool use, out bool up, out bool down)
        {
            move = default; sprint = jump = work = use = up = down = false;
            if (game.Busy) return;          // the key that closes a menu must not open it again
            if (TestMode) { move = TestMove; work = TestWork; sprint = TestBoost; up = TestUp; return; }
            var k = Keyboard.current; var m = Mouse.current;
            if (k == null || m == null) return;

            if (k.escapeKey.wasPressedThisFrame) { game.Main.Pause(); return; }
            if (Keys.Hit(Act.View) && !Emoting) Options.Behind = Behind = !Behind;
            if (Keys.Hit(Act.Map)) { game.Bird.Begin(); return; }
            bool locked = Cursor.lockState == CursorLockMode.Locked || TestUnlocked;
            if (!locked && m.leftButton.wasPressedThisFrame) { Cursor.lockState = CursorLockMode.Locked; return; }
            if (!locked) return;

            var look = m.delta.ReadValue() * 0.09f * Options.Mouse;
            if (!Ride && game.Wheel.Turn(Keys.Held(Act.Emote), m.delta.ReadValue())) look = Vector2.zero;
            for (int i = 0; i < Slots; i++) if (k[Key.Digit1 + i].wasPressedThisFrame) Select(i);
            float roll = m.scroll.ReadValue().y;
            if (Mathf.Abs(roll) > 0.01f) Select((Slot + (roll > 0 ? pockets.Count : 1)) % (pockets.Count + 1));
            if (look.sqrMagnitude > 0.01f) lastLook = Time.time;
            if (Emoting) orbit += look.x; else yaw += look.x;
            pitch = Mathf.Clamp(pitch - look.y, behind ? -25 : -80, behind ? 65 : 82);
            if (Keys.Held(Act.Forward)) move.y++;
            if (Keys.Held(Act.Back)) move.y--;
            if (Keys.Held(Act.Right)) move.x++;
            if (Keys.Held(Act.Left)) move.x--;
            sprint = Keys.Held(Act.Sprint);
            jump = Keys.Hit(Act.Jump);
            up = Keys.Held(Act.Jump); down = Keys.Held(Act.Down);
            work = m.leftButton.isPressed;
            use = Keys.Hit(Act.Use);
        }

        /// Starts one of the emotes from the wheel; walking, jumping or working ends it.
        public void Emote(int which)
        {
            if (Ride || !grounded) return;
            body.Emote(which); orbit = 0; game.Net.Emote(which);
            body.ShadowOnly(false);
            if (Mascot.EmoteSound(which) is string s) game.Sfx.Play(s, 0.9f, body.Info.Dozy ? 0.8f : 1, 0.08f);
        }

        void Emotes(Vector2 move, bool jump, bool work)
        {
            if (Emoting && (move.sqrMagnitude > 0.1f || jump || work)) body.StopEmote();
            if (Emoting) game.Sfx.Loop(body.EmoteLoop ?? "wind", body.EmoteLoop == null ? 0 : 0.8f);
            else if (wasEmoting) body.ShadowOnly(!behind);
            wasEmoting = Emoting;
        }
        bool wasEmoting;

        /// Sand crunches, asphalt taps and the free picture sounds like tiles.
        void Footsteps()
        {
            if (!grounded) { walked = 1; return; }
            walked += planar.magnitude * Time.deltaTime;
            if (walked < (planar.magnitude > 7 ? 2.6f : 2.0f)) return;
            walked = 0;
            var p = transform.position;
            bool floor = cc.isGrounded || p.y > game.Sand.Height(p.x, p.z) + 0.08f;
            game.Sfx.Play(floor ? "step_hard" : game.Sand.Clear(p.x, p.z) ? "step_tile" : "step_sand", floor ? 0.34f : 0.42f, 1, 0.1f);
        }

        // ---------- pogo stick ----------

        /// In the air with the pogo stick.
        public bool Hopping { get; private set; }
        /// How fast the hammer whirls around you, 0-1.
        public float Spin => charge;
        bool diving; int chain; float hopStart, lastHop;

        void Boing()
        {
            if (Time.time - lastHop > 0.6f) chain = 0;
            fall = (7 + 1.35f * chain) * (0.5f + 0.5f * game.Upgrades.Jump); chain = Mathf.Min(chain + 1, 5);
            grounded = diving = false; Hopping = true; hopStart = Time.time;
            arms.Kick(-0.8f); body.Bump(-3); game.Sfx.Play("boing", 0.6f, 0.85f + 0.09f * chain);
        }

        void Crater(Vector3 at, float speed)
        {
            Hopping = false; lastHop = Time.time;
            if (AtBelt || load >= Capacity - 0.01f) return;
            float power = Mathf.Clamp01((speed - 6) / 18);
            arms.Kick(1); body.Bump(6);
            game.Attacks.Strike(Tool, at, at, power, Tool.Rate * Mathf.Clamp(Time.time - hopStart, 0.3f, 2) * Attacks.Bonus * (1.1f + 0.8f * power));
        }

        /// Somebody else's wave or hammer got you.
        public void Shove(Vector3 push)
        {
            if (Ride || game.Busy || Emoting) return;
            planar = new Vector3(push.x, 0, push.z); fall = push.y; grounded = Hopping = false; game.Sfx.Play("bounce", 0.7f); body.Bump(-4);
        }

        void Move(Vector2 input, bool sprint, bool jump, bool work)
        {
            bool pogo = Tool.Attack == Attack.Pogo && Holding < 0 && !game.Busy;
            if (!pogo) Hopping = false;
            var dir = Quaternion.Euler(0, yaw, 0) * Vector3.ClampMagnitude(new Vector3(input.x, 0, input.y), 1);
            float speed = (sprint ? 8.5f : 5.2f) * game.Upgrades.WalkSpeed * Mathf.Lerp(1, 0.72f, Fullness) * (Hopping ? 1.6f : 1 + 0.5f * charge);
            planar = Vector3.MoveTowards(planar, dir * speed, 40 * Time.deltaTime);

            bool wasGrounded = grounded;
            if (pogo && grounded && work && !AtBelt && load < Capacity - 0.01f) { Boing(); wasGrounded = false; }
            else if (grounded && jump) { fall = 6.5f * game.Upgrades.Jump; grounded = wasGrounded = false; Bump(-3); game.Sfx.Play("jump", 0.45f); }
            else if (grounded) fall = -2;
            else
            {
                if (Hopping && !work && !diving && Time.time - hopStart > 0.15f) { diving = true; fall = Mathf.Min(fall, -15); game.Sfx.Play("swing", 0.7f, 0.8f); }
                fall -= (diving && Hopping ? 40 : 18) * Time.deltaTime;
            }

            float landing = fall;
            cc.Move((planar + Vector3.up * fall) * Time.deltaTime);

            // The sand has no collider: the height grid is the ground.
            var p = transform.position;
            p = Terrain.Keep(p, 0.6f);
            float ground = game.Sand.Height(p.x, p.z);
            bool onSand = p.y <= ground + 0.02f || (wasGrounded && fall <= 0 && !cc.isGrounded && p.y - ground < 0.45f);
            if (onSand)
            {
                // Ease up steep pit walls instead of popping.
                p.y = p.y < ground ? Mathf.Max(Mathf.MoveTowards(p.y, ground, 9 * Time.deltaTime), ground - 0.4f) : ground;
            }
            grounded = fall <= 0 && (onSand || cc.isGrounded);
            if (grounded && !wasGrounded && Hopping) Crater(p, -landing);
            else if (grounded && !wasGrounded && landing < -3)
            {
                Bump(Mathf.Min(5, -landing * 0.5f)); game.Sfx.Play("land", Mathf.Clamp01(-landing / 14));
                Puff(p, 6);
            }
            if ((p - transform.position).sqrMagnitude > 1e-8f)
            {
                cc.enabled = false; transform.position = p; cc.enabled = true;
            }

            if (!behind) { transform.rotation = Quaternion.Euler(0, yaw, 0); return; }
            var face = working ? aim - transform.position : planar;
            face.y = 0;
            if (face.sqrMagnitude > 0.1f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(face), 12 * Time.deltaTime);
        }

        void Work(bool held)
        {
            FindAim();
            if (Holding >= 0)
            {
                // A find cannot dig. But it can be squeezed.
                working = false;
                if (held && Time.time > nextSqueeze) { nextSqueeze = Time.time + 0.45f; arms.Kick(0.7f); body.Scoop(); body.Cheer(0.6f); game.Sfx.Play(Squeezed(Holding), 0.7f, 1, 0.12f); }
                return;
            }
            bool full = Load >= Capacity - 0.01f;
            if (Tool.Attack != Attack.Hammer) charge = 0;
            if (held && !full && AtBelt) { held = false; NoDigging(); }
            working = held && !full;
            float got = 0;
            bool strikes = Tool.Attack != Attack.Suck;

            if (held && full && Time.time > nextFullHint)
            {
                nextFullHint = Time.time + 2.5f;
                game.Hud.Toast(Tier < FullHints.Length ? FullHints[Tier] : $"{Tool.Name.ToUpperInvariant()} IS FULL! Off to the conveyor.");
                Bump(3);
                game.Sfx.Play("full", 0.6f);
            }

            if (strikes) { Strike(); return; }
            if (working && Tool.Motor)
                got = game.Sand.Dig(aim, Tool.Radius, Mathf.Min(Tool.Rate * Time.deltaTime, Capacity - Load));
            else if (working && Time.time >= nextScoop)
            {
                float interval = Tier == 0 ? 0.55f : 0.45f;
                nextScoop = Time.time + interval;
                got = game.Sand.Dig(aim, Tool.Radius, Mathf.Min(Tool.Rate * interval, Capacity - Load));
                if (got > 0) { Bump(0.8f); body.Scoop(); arms.Scoop(); game.Sfx.Play("scoop", 0.75f, 1, 0.12f); if (behind) Puff(aim, 2); }
            }

            load = Mathf.Min(Capacity, load + got); Count(got);
            if (got > 0) Stream(aim, Nozzle, Tool.Motor ? 160 * Time.deltaTime : 14);
            if (working && Tool.Motor) game.Sfx.Motor(Tier, Fullness);
        }

        float charge, whirl, nextBite; int bites;

        /// The tools that do not suck. The pogo stick does everything while moving, see Crater.
        void Strike()
        {
            bool ready = Time.time >= nextScoop;
            if (Tool.Attack == Attack.Hammer) { Whirl(working && ready); return; }
            if (Tool.Attack != Attack.Tuba || !working || !ready) return;
            nextScoop = Time.time + Attacks.TubaEvery;
            var way = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
            game.Attacks.Strike(Tool, transform.position, transform.position + way * Tool.Reach, 1, Tool.Rate * Attacks.TubaEvery * Attacks.Bonus);
            arms.Kick(1); body.Bump(4); Shake(0.3f, transform.position);
            // It kicks. Blown at the ground it throws you into the sky.
            if (pitch > 50) { fall = 11 * (0.5f + 0.5f * game.Upgrades.Jump); grounded = false; planar += way * 3; Cloud(transform.position, 14, 1.6f, 6); }
            else planar -= way * 4;
        }

        /// Hold: round and round, faster and faster, eating everything in reach. Let go: the big slam.
        void Whirl(bool on)
        {
            if (on)
            {
                charge = Mathf.Min(1, charge + Time.deltaTime / Attacks.SwingTime);
                float was = whirl; whirl += Time.deltaTime * 360 * (0.7f + 1.5f * charge);
                if (Mathf.Floor(whirl / 360) > Mathf.Floor(was / 360)) game.Sfx.Play("swing", 0.35f + 0.35f * charge, 0.75f + 0.6f * charge);
                if (Time.time >= nextBite)
                {
                    nextBite = Time.time + 0.1f;
                    float r = Tool.Radius * (0.4f + 0.35f * charge);
                    var at = transform.position + Quaternion.Euler(0, yaw + whirl, 0) * Vector3.forward * r * 0.8f; at.y = game.Sand.Height(at.x, at.z);
                    Bite(at, r * 0.75f, Tool.Rate * 0.1f * Attacks.Bonus * (0.3f + 0.7f * charge), false);
                    if (++bites % 5 == 0) Bite(transform.position, 1.6f, Tool.Rate * 0.1f, false);      // no heap left under your own feet
                    Cloud(at + Vector3.up * 0.3f, 2, 0.9f + 0.5f * charge, 4);
                }
                game.Sfx.Loop("suck_sand", 0.4f * charge, 0.8f);
            }
            else if (charge > 0)
            {
                if (charge > 0.25f && !game.Busy && !AtBelt && load < Capacity - 0.01f)
                {
                    nextScoop = Time.time + Attacks.SwingRest;
                    var at = transform.position + Quaternion.Euler(0, yaw, 0) * Vector3.forward * 2.5f;
                    game.Attacks.Strike(Tool, Nozzle, at, charge, Tool.Rate * 0.9f * charge * Attacks.Bonus);
                    arms.Slam(); body.Slam();
                }
                charge = whirl = 0;
            }
            arms.Charge = body.Charge = charge; arms.Whirl = body.Whirl = whirl;
        }

        /// A hole somewhere else, made by one of this player's attacks. What comes out flies into the bag.
        public void Bite(Vector3 at, float radius, float litres, bool loud = true)
        {
            float room = Tool.Bag * game.Upgrades.BagSize - load;
            if (room < 0.01f) return;
            float got = game.Sand.Dig(at, radius, Mathf.Min(litres, room));
            if (got <= 0) return;
            load += got; Count(got); Stream(at, Nozzle, loud ? 45 : 12, radius * 0.5f); if (loud) game.Sfx.Play("scoop", 0.5f, 0.8f, 0.1f);
        }

        /// Around the conveyor you can sell, but not dig: otherwise nobody would ever leave it again.
        bool AtBelt { get { var d = (Ride ? Ride.transform : transform).position - Basecamp.SellPoint; return new Vector2(d.x, d.z).magnitude < (Ride ? Basecamp.SellRide + 2.5f : Basecamp.SellWalk + 2 + Tool.Reach * 0.35f); } }
        void NoDigging()
        {
            if (Time.time < nextFullHint) return;
            nextFullHint = Time.time + 4; game.Hud.Toast("No digging at the conveyor. Go a few steps further."); game.Sfx.Play("deny", 0.5f);
        }

        static string Squeezed(int kind) => kind switch { 3 => "squeak", 11 => "bounce", 13 => "camelbell", 14 => "sparkle", 7 or 5 or 19 => "chip", 6 or 8 or 10 or 20 => "radio", 16 => "knock", 12 => "emote_laugh", 9 => "grandma", _ => "squeak" };

        float SackFill => Tier == 5 ? Fullness : 0;

        static readonly string[] FullHints =
        {
            "HANDS FULL! Carry it to the conveyor. Don't sneeze.",
            "BUCKET FULL! Off to the conveyor with it.",
            "DUSTPAN FULL! Balance it back to the conveyor.",
            "TANK FULL! Empty it at the conveyor.",
            "BAG FULL! Grandma would have changed it by now.",
            "SACK FULL! Waddle back to the conveyor and dump it.",
        };

        /// Bare hands leak a little while you run. Looks only, you lose nothing.
        void Dribble()
        {
            if (Tier != 0 || Load < 4 || planar.sqrMagnitude < 4 || Time.time < nextDribble) return;
            nextDribble = Time.time + 0.09f;
            grains.Emit(new ParticleSystem.EmitParams
            {
                position = Nozzle + Random.insideUnitSphere * 0.12f, velocity = planar * 0.6f + Vector3.down * 1.6f,
                startLifetime = 0.45f, startSize = Random.Range(0.03f, 0.06f)
            }, 1);
        }

        /// Pours what you carry towards a point.
        public void Pour(Vector3 to, float amount)
        {
            pourUntil = Time.time + 0.15f; pourInto = null;
            Stream(Ride ? Ride.transform.position + Vector3.up * 1.5f : Nozzle, to, amount, Ride ? 0.5f : 0.12f);
        }

        void FindAim()
        {
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            game.Sand.Raycast(ray, 40, out var hit);
            float reach = Tool.Reach > 0 ? Tool.Reach : 2.2f + Tool.Radius;
            var flat = hit - transform.position; flat.y = 0;
            if (flat.magnitude < Tool.Near) flat = Quaternion.Euler(0, yaw, 0) * Vector3.forward * Tool.Near;
            flat = Vector3.ClampMagnitude(flat, reach);
            var p = transform.position + flat;
            aim = new Vector3(p.x, game.Sand.Height(p.x, p.z), p.z);
        }

        // ---------- machines ----------

        void Driving(Vector2 move, bool boost, bool up, bool down, bool work)
        {
            Wants = work;
            bool digs = Ride.Info.Rate > 0;
            if (work && digs && AtBelt && Load < Capacity - 0.01f) { work = false; NoDigging(); }
            if (work && digs && Load >= Capacity - 0.01f && Time.time > nextFullHint)
            {
                nextFullHint = Time.time + 2.5f;
                game.Hud.Toast(game.Base.TruckReady ? $"TANK FULL! Off to {Machine.All[Machine.Truck].Name} or to the conveyor." : "TANK FULL! Park it on the yellow pad by the conveyor.");
                game.Sfx.Play("full", 0.6f);
            }
            float got = Ride.Drive(move, boost, up, down, work, yaw); Count(got);
            // In first person the view turns together with the machine.
            if (!behind && !Ride.Flies) yaw += Mathf.DeltaAngle(rideYaw, Ride.Heading);
            rideYaw = Ride.Heading;
            // The camera swings in behind the machine when the mouse rests.
            if (!Ride.Flies && !TestMode && Time.time - lastLook > 0.9f && Ride.Speed > 1.5f) yaw = Mathf.LerpAngle(yaw, Ride.Heading, 2.2f * Time.deltaTime);
            planar = Vector3.zero; working = got > 0;
            game.Sfx.Engine(Ride.Index, Ride.Speed / Ride.Info.Speed, got > 0, boost && Ride.Index == 0 && Ride.Speed > 4);
        }

        /// For the board on TAB: sand this player has dug up, no matter with what.
        void Count(float litres) => game.World.Mine.Dug += litres;

        // ---------- the turret of the buggy ----------

        float tray, nextTray;       // sucked up, but not reported to whoever owns the tank yet

        /// The gunner digs wherever the barrel points, no matter where the driver goes.
        void Shoot(bool held)
        {
            if (!Ride.Armed || Ride.Gunner != game.Net.Me) { Leave(true); game.Hud.Toast("Too slow! Somebody else is already standing up there."); return; }
            var gun = Ride.Gun;
            game.Sand.Raycast(new Ray(cam.transform.position, cam.transform.forward), 60, out var hit);
            var flat = hit - Ride.transform.position; flat.y = 0;
            if (flat.magnitude < 3.2f + gun.Radius * 0.5f) flat = Quaternion.Euler(0, yaw, 0) * Vector3.forward * (3.2f + gun.Radius * 0.5f);      // not under the own wheels
            flat = Vector3.ClampMagnitude(flat, gun.Reach);
            aim = Ride.transform.position + flat; aim.y = game.Sand.Height(aim.x, aim.z);

            float room = Ride.Capacity - Ride.Load - tray;
            bool full = room < 0.01f;
            if (held && !full && AtBelt) { held = false; NoDigging(); }
            if (held && full && Time.time > nextFullHint) { nextFullHint = Time.time + 2.5f; game.Hud.Toast("TANK FULL! Tell your driver to go to the conveyor."); game.Sfx.Play("full", 0.6f); }
            working = held && !full;
            if (working)
            {
                float got = game.Sand.Dig(aim, gun.Radius, Mathf.Min(gun.Rate * game.Upgrades.Suction * Time.deltaTime, room));
                tray += got; Count(got);
                if (got > 0) Stream(aim, Ride.Muzzle, 320 * Time.deltaTime, gun.Radius * 0.5f);
                game.Sfx.Motor(gun.Sound, Fullness);
            }
            if (Time.time > nextTray) { nextTray = Time.time + 0.1f; EmptyTray(); }
            planar = Vector3.zero;
        }

        void EmptyTray() { if (tray > 0) game.Net.Fill(Ride, tray); tray = 0; }

        /// From the wheel to the turret and back, if nobody sits there.
        public void SwapSeat()
        {
            if (Gunning ? Ride.Driver >= 0 : Ride.Gunner >= 0) { game.Hud.Toast(Gunning ? "Somebody is driving already." : "Somebody is standing up there already."); return; }
            var m = Ride; EmptyTray();
            if (!Gunning) { m.Driver = -1; game.Net.SendMachine(m); }
            Board(m, !Gunning);
        }

        /// The driver holds the button for digging.
        public bool Wants { get; private set; }
        Machine pourInto;

        /// Everything you carry goes into the truck, as far as there is room.
        public void Fill(Machine truck)
        {
            float amount = Mathf.Min(Load, truck.Capacity - truck.Load);
            if (amount < 0.5f)
            {
                if (Time.time > nextFullHint) { nextFullHint = Time.time + 4; game.Hud.Toast($"{truck.Info.Name.ToUpperInvariant()} IS FULL! Somebody has to drive to the conveyor."); game.Sfx.Play("full", 0.6f); }
                return;
            }
            SetLoad(Load - amount);
            game.Net.Fill(truck, amount);
            pourInto = truck; pourUntil = Time.time + 0.9f; Bump(-2); game.Sfx.Play("pour", 0.8f, 0.9f);
            game.Hud.Toast($"{amount:N0} L loaded.  {truck.Info.Name}: {Mathf.Min(1, truck.Load / truck.Capacity) * 100:0} % full");
        }

        public void Board(Machine m, bool gunner = false)
        {
            if (Emoting) { body.StopEmote(); Emotes(default, false, false); }
            Ride = m; Gunning = gunner; working = Wants = false;
            if (!gunner) { m.Driver = game.Net.Me; game.Net.SendMachine(m); }
            cc.enabled = false; grounded = true; fall = 0;
            Hold(0);
            yaw = rideYaw = m.Heading; pitch = behind ? 18 : m.Flies ? 30 : 12; lastLook = Time.time;
            game.Sfx.Play("board", 0.8f);
            if (gunner) game.Hud.Toast(Keys.Fill(m.Driver >= 0 ? $"{m.Gun.Name.ToUpperInvariant()}!  Hold the mouse button and aim at the sand" : $"{m.Gun.Name.ToUpperInvariant()}!  Aim and suck. {{Jump}}: back to the wheel"));
            else game.Hud.Toast($"{m.Info.Name.ToUpperInvariant()}!  {(m.Armed ? Keys.Fill("{Jump}: up to the turret") : m.Help)}");
        }

        /// force: somebody else has the machine, so this player has to get out whether there is room or not.
        public bool Leave(bool force = false)
        {
            if (!Ride.ExitSpot(out var spot))
            {
                if (!force) { game.Hud.Toast("No room to get out here!"); return false; }
                spot = Ride.transform.position + Vector3.up;
            }
            EmptyTray();
            if (!Gunning && Ride.Driver == game.Net.Me) { Ride.Driver = -1; game.Net.SendMachine(Ride); }
            Ride = null; Gunning = working = false; game.Sfx.Play("leave", 0.7f);
            body.transform.localScale = Vector3.one;
            HoldSlot();
            Teleport(spot, yaw, 14);
            return true;
        }

        /// Shows something important for a moment, then goes back to the player.
        public void Look(Vector3 from, Vector3 at, float seconds) { sceneFrom = from; sceneAt = at; sceneUntil = Time.time + seconds; }

        void LateUpdate()
        {
            if (!game.Playing) return;
            if (game.Finale.Running) { arms.Show(false); game.Finale.Film(); return; }
            if (game.Bird.Running) { arms.Show(false); game.Bird.Film(); return; }
            if (game.Base.Casino.Playing) { arms.Show(false); game.Base.Casino.Film(cam); return; }
            Film();
            shake = Mathf.MoveTowards(shake, 0, Time.deltaTime * 0.8f);
            if (shake > 0) cam.transform.position += Random.insideUnitSphere * shake * shake * 0.5f;
        }

        void Film()
        {
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Options.View + (Ride && !behind ? Mathf.Min(10, Ride.Speed * 0.6f) : Ride ? 0 : Hopping ? 9 : 10 * charge), Time.deltaTime * 5);
            if (Ride)
            {
                if (Gunning) Ride.PlaceGunner(transform, body.transform); else Ride.PlaceDriver(transform, body.transform);
                body.Animate(Vector3.zero, 0, true, false, transform.position + transform.forward, Tools.All[0], false);
            }
            bool scene = Time.time < sceneUntil;
            arms.Show(!behind && !scene);
            if (scene)
            {
                cam.transform.SetPositionAndRotation(sceneFrom, Quaternion.LookRotation(sceneAt - sceneFrom));
                return;
            }
            if (Emoting)
            {
                // Everybody wants to see their own dance: the camera swings around to the front.
                arms.Show(false);
                var centre = transform.position + Vector3.up * (body.Info.EyeHeight * 0.62f);
                var way = Quaternion.Euler(Mathf.Clamp(pitch, -5, 50) * 0.4f + 6, yaw + 180 + orbit, 0) * Vector3.back;
                float space = Physics.SphereCast(centre, 0.25f, way, out var block, 3.6f) ? block.distance : 3.6f;
                var stand = centre + way * space; stand.y = Mathf.Max(stand.y, game.Sand.Height(stand.x, stand.z) + 0.3f);
                cam.transform.SetPositionAndRotation(stand, Quaternion.LookRotation(centre - stand));
                return;
            }
            var rot = Quaternion.Euler(pitch, yaw, 0);
            if (!behind) { FirstPerson(rot); return; }
            if (Ride)
            {
                Ride.CameraRig(out var centre, out var far); if (Gunning) centre += Vector3.up * 1.7f;
                var back = rot * new Vector3(0, 0.12f, -1);
                if (Physics.SphereCast(centre, 0.3f, back.normalized, out var wall, far)) far = Mathf.Max(1.5f, wall.distance);
                var at = centre + back.normalized * far;
                at.y = Mathf.Max(at.y, game.Sand.Height(at.x, at.z) + 0.4f);
                cam.transform.SetPositionAndRotation(at + Random.insideUnitSphere * (working ? 0.02f : 0), rot);
                return;
            }
            var pivot = transform.position + Vector3.up * (1.65f + SackFill * 0.2f);
            var offset = rot * new Vector3(Tier == 0 ? 0.95f : 0.8f, 0.35f, -((Tier == 0 ? 3.7f : 4.2f) + SackFill * 1.4f));
            float dist = offset.magnitude;
            if (Physics.SphereCast(pivot, 0.25f, offset / dist, out var hit, dist)) dist = hit.distance;
            var pos = pivot + offset.normalized * dist;
            pos.y = Mathf.Max(pos.y, game.Sand.Height(pos.x, pos.z) + 0.35f);
            float hum = working && Tool.Motor ? Mathf.Min(0.03f, 0.006f * Tier) : 0;
            cam.transform.SetPositionAndRotation(pos + Random.insideUnitSphere * hum, rot);
        }

        void FirstPerson(Quaternion rot)
        {
            if (Ride)
            {
                duck = Mathf.MoveTowards(duck, Ride.InGarage && !Ride.Flies ? 0.6f : 1, Time.deltaTime * 1.5f);
                if (Gunning) { Ride.Point(rot * Vector3.forward); cam.transform.SetPositionAndRotation(Ride.GunEye(rot), rot); arms.Steer(0, working ? 2.5f : 0.5f); eyeY = 0; return; }
                float steer = Mathf.Clamp(Mathf.DeltaAngle(yaw, Ride.Heading) / 40, -1, 1);
                cam.transform.SetPositionAndRotation(Ride.Eye(duck), rot);
                arms.Steer(Ride.Flies ? -steer : Ride.Steering, 1 + Ride.Speed * 0.3f);
                eyeY = 0;
                return;
            }
            // The ground sinks in steps while digging; the eye follows softly.
            float want = transform.position.y + body.Info.EyeHeight;
            eyeY = Mathf.Abs(want - eyeY) > 1.5f ? want : Mathf.Lerp(eyeY, want, 1 - Mathf.Exp(-18 * Time.deltaTime));
            float hum = working && Tool.Motor ? Mathf.Min(0.012f, 0.002f * Tier) : 0;
            var at = new Vector3(transform.position.x, Mathf.Max(eyeY, game.Sand.Height(transform.position.x, transform.position.z) + 0.3f), transform.position.z);
            cam.transform.SetPositionAndRotation(at + Random.insideUnitSphere * hum, rot);
        }

        // ---------- economy ----------

        public float Unload(float litres)
        {
            // The tank belongs to the driver; what the own bag holds goes after that
            float lap = Lap, sold = Gunning ? 0 : Mathf.Min(litres, Load);
            if (sold > 0) SetLoad(Load - sold);
            lap = Mathf.Min(lap, litres - sold); load -= lap; sold += lap;
            game.World.Mine.Earned += Earn(sold);
            return sold;
        }

        /// The camel takes sand off your hands. Returns what it really got.
        public float Take(float litres)
        {
            float got = Mathf.Min(litres, Load);
            SetLoad(Load - got);
            return got;
        }

        public float LitrePrice => 0.1f * game.Upgrades.SandPrice ;

        public long Earn(float litres)
        {
            moneyFraction += litres * LitrePrice;
            int whole = Mathf.FloorToInt(moneyFraction + 0.001f);
            moneyFraction -= whole;
            AddMoney(whole);
            return whole;
        }

        /// What robots and helpers bring in, in dollars per second. Shown above the money, so nobody wonders where it comes from.
        public double TeamRate;
        double teamSum; float teamSince;
        public void EarnTeam(float litres) { Earn(litres); teamSum += litres * LitrePrice; }
        void CountTeam()
        {
            float gone = Time.time - teamSince;
            if (gone < 1 || game.Net.Guest) return;
            // Some bring a little all the time, others a lot now and then: the average of about half a minute
            TeamRate += (teamSum / gone - TeamRate) * (1 - System.Math.Exp(-gone / 30));
            teamSum = 0; teamSince = Time.time;
        }

        public const long MostMoney = 9000000000000000L;
        public void AddMoney(long amount) { Money = System.Math.Min(MostMoney, Money + amount); game.Net.Earned(amount); }
        /// What a guest has earned or spent goes into the same till. Two people can spend the same dollar, but it never goes below zero.
        public void AddShared(long amount) { amount = System.Math.Max(-MostMoney, System.Math.Min(MostMoney, amount)); Money = System.Math.Max(0, System.Math.Min(MostMoney, Money + amount)); }
        /// For guests: the host's till plus whatever is still on its way there.
        public void SetShared(long money) => Money = System.Math.Max(0, System.Math.Min(MostMoney, money));

        /// A tool from the terminal: it goes straight into the hand.
        public void Receive(int tier)
        {
            owned[tier] = true;
            Equip(tier);
        }

        public bool Equip(int tier)
        {
            if (!owned[tier] || load > Tools.All[tier].Bag * game.Upgrades.BagSize) return false;
            Tier = tier; Slot = 0;
            if (Ride) return true;
            Hold(Tier);
            Bump(-5); body.Cheer(1.5f);
            if (Tool.Hint != null) game.Hud.Toast(Tool.Hint);
            return true;
        }

        public void Teleport(Vector3 pos, float newYaw, float newPitch)
        {
            cc.enabled = false; transform.position = pos; cc.enabled = true;
            transform.rotation = Quaternion.Euler(0, newYaw, 0);
            yaw = newYaw; pitch = newPitch;
        }

        // ---------- particles ----------

        public void Stream(Vector3 from, Vector3 to, float amount, float spread = -1)
        {
            emitDebt += amount;
            while (emitDebt >= 1)
            {
                emitDebt--;
                var start = from + Random.insideUnitSphere * (spread < 0 ? Tool.Radius * 0.5f : spread) + Vector3.up * 0.1f;
                float life = Random.Range(0.18f, 0.4f);
                grains.Emit(new ParticleSystem.EmitParams
                {
                    position = start, velocity = (to - start) / life, startLifetime = life,
                    startSize = Random.Range(0.05f, 0.13f), rotation3D = Random.insideUnitSphere * 180
                }, 1);
            }
        }

        public void Puff(Vector3 at, int count)
        {
            for (int i = 0; i < count; i++)
                puffs.Emit(new ParticleSystem.EmitParams
                {
                    position = at + Random.insideUnitSphere * 0.3f, velocity = Random.insideUnitSphere * 1.2f + Vector3.up,
                    startLifetime = Random.Range(0.4f, 0.8f), startSize = Random.Range(0.2f, 0.45f)
                }, 1);
        }

        /// A big round cloud, for explosions and sinking mountains.
        public void Cloud(Vector3 at, int count, float size, float power)
        {
            for (int i = 0; i < count; i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.8f;
                puffs.Emit(new ParticleSystem.EmitParams
                {
                    position = at + d * size * 0.4f, velocity = d * power * Random.Range(0.4f, 1), startLifetime = Random.Range(0.7f, 1.6f), startSize = size * Random.Range(0.25f, 0.6f)
                }, 1);
            }
        }

        /// Pieces of rock that fly apart and fall down.
        public void Burst(Vector3 at, int count, float size, float power)
        {
            for (int i = 0; i < count; i++)
                chunks.Emit(new ParticleSystem.EmitParams
                {
                    position = at + Random.insideUnitSphere * size * 0.7f, velocity = (Random.insideUnitSphere + Vector3.up * 0.9f) * power,
                    startLifetime = Random.Range(0.7f, 1.5f), startSize = size * Random.Range(0.12f, 0.45f), rotation3D = Random.insideUnitSphere * 180
                }, 1);
        }

        ParticleSystem MakeParticles(string label, Color color, int max, float gravity)
        {
            var go = new GameObject(label);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = max; main.gravityModifier = gravity; main.playOnAwake = false;
            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;
            var size = ps.sizeOverLifetime; size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, 1, 1, 0));
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Mesh;
            r.mesh = Kit.MeshOf(PrimitiveType.Sphere);
            r.sharedMaterial = Kit.Mat(color, 0.05f);
            return ps;
        }
    }
}

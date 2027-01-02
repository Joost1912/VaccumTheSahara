using UnityEngine;
using UnityEngine.UI;

namespace Sahara
{
    /// What a player looks like to the others, many times a second.
    public struct Look
    {
        public Vector3 At, Velocity, Aim;
        public float Yaw, Fullness;
        public int Hand, Ride;          // Hand: tool or Tools.FindBase + find; Ride: number of the machine or -1
        public bool Grounded, Working, Pouring, Emoting, Gunning;      // Gunning: at the turret of the buggy, not at the wheel

        public void Write(Packet p)
        {
            p.Write(At); p.Write(Velocity); p.Write(Aim); p.Write(Yaw); p.Write((byte)(Mathf.Clamp01(Fullness) * 255)); p.Write((byte)Hand); p.Write((sbyte)Ride);
            p.Write((byte)((Grounded ? 1 : 0) | (Working ? 2 : 0) | (Pouring ? 4 : 0) | (Emoting ? 8 : 0) | (Gunning ? 16 : 0)));
        }

        public static Look Read(System.IO.BinaryReader r)
        {
            var l = new Look { At = r.Vector(), Velocity = Vector3.ClampMagnitude(r.Vector(), 60), Aim = r.Vector(), Yaw = r.Number(), Fullness = r.ReadByte() / 255f, Hand = r.ReadByte(), Ride = r.ReadSByte() };
            int f = r.ReadByte();
            l.Grounded = (f & 1) != 0; l.Working = (f & 2) != 0; l.Pouring = (f & 4) != 0; l.Emoting = (f & 8) != 0; l.Gunning = (f & 16) != 0;
            bool tool = l.Hand < Tools.All.Length, find = l.Hand >= Tools.FindBase && l.Hand < Tools.FindBase + FindInfo.All.Length;
            if (!tool && !find) l.Hand = 0;
            if (l.Ride < -1 || l.Ride >= Machine.All.Length) l.Ride = -1;
            if (l.Ride != Machine.Buggy) l.Gunning = false;
            return l;
        }
    }

    /// Another player in the same desert.
    public class Friend : MonoBehaviour
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int Mascot { get; private set; }
        public Look Now;
        public Mascot Body { get; private set; }
        SaharaGame game;
        Transform nozzle;
        Text sign;
        int hand = -1;
        float nextScoop, emoteStart, nextStep, heard;
        bool first = true, riding;

        public void Build(SaharaGame g, int id, string name, int mascot)
        {
            game = g; Id = id; Name = name; Mascot = mascot;
            Now.Ride = -1; Now.Grounded = true;
            Body = Kit.Group(transform, Mascots.All[mascot].Name, Vector3.zero).gameObject.AddComponent<Mascot>();
            Body.Build(Mascots.All[mascot]);
            sign = Kit.Sign(transform, name, new(0, 2.6f, 0), 3, 0.42f, Color.Lerp(Mascots.All[mascot].Skin, Color.white, 0.65f));
            sign.gameObject.AddComponent<Outline>().effectColor = new(0, 0, 0, 0.8f);
            gameObject.SetActive(false);        // until we know where
        }

        public void Receive(Look l)
        {
            Now = l; heard = Time.time;
            if (first || (l.At - transform.position).sqrMagnitude > 400) { transform.SetPositionAndRotation(l.At, Quaternion.Euler(0, l.Yaw, 0)); first = false; gameObject.SetActive(true); }
            if (!l.Emoting && Body.Emoting && Time.time > emoteStart + 0.5f) Body.StopEmote();
        }

        public void Emote(int which)
        {
            Body.Emote(which); emoteStart = Time.time;
            if (global::Sahara.Mascot.EmoteSound(which) is string s) game.Sfx.At(s, transform.position, 0.9f, Body.Info.Dozy ? 0.8f : 1, 45);
        }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            var cam = Camera.main.transform;
            bool near = (cam.position - transform.position).sqrMagnitude < 8100;
            if (Now.Ride >= 0)
            {
                riding = true; Carry(0);
                var m = game.Base.Garaged(Now.Ride);
                if (Now.Gunning) m.PlaceGunner(transform, Body.transform); else m.PlaceDriver(transform, Body.transform);
                Body.Animate(Vector3.zero, 0, true, false, transform.position + transform.forward, Tools.All[0], false);
            }
            else
            {
                if (riding) { riding = false; Body.transform.localScale = Vector3.one; transform.position = Now.At; }
                Carry(Now.Hand);
                // Carries on in the same direction until the next message arrives
                if (Time.time - heard < 0.4f) Now.At += Now.Velocity * dt;
                if (Now.Grounded) Now.At.y = Mathf.Max(Now.At.y, game.Sand.Height(Now.At.x, Now.At.z));
                transform.position = Vector3.Lerp(transform.position, Now.At, 1 - Mathf.Exp(-14 * dt));
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, Now.Yaw, 0), 1 - Mathf.Exp(-14 * dt));
                Work(near, dt);
            }
            if (Body.Emoting && Body.EmoteLoop is string tune) game.Sfx.LoopAt(tune, transform.position, 0.8f, 1, 30);
            var t = sign.canvas.transform;
            t.position = transform.position + Vector3.up * (riding ? 2.2f : Body.Info.EyeHeight + 1.05f);
            t.rotation = Quaternion.LookRotation(t.position - cam.position);
            // Readable from far away, too
            t.localScale = Vector3.one * 0.01f * Mathf.Clamp((t.position - cam.position).magnitude / 9, 0.8f, 7);
            sign.enabled = !game.Finale.Running && !game.Bird.Running;
        }

        void Carry(int what) { if (what == hand) return; hand = what; if (Body.Emoting) Body.StopEmote(); nozzle = Body.Hold(what); }

        void Work(bool near, float dt)
        {
            var tool = hand >= Tools.FindBase ? Tools.Treasure : Tools.All[hand];
            bool works = Now.Working && hand < Tools.FindBase;
            Body.Charge = works && tool.Attack == Attack.Hammer ? Mathf.Min(1, Body.Charge + dt / Attacks.SwingTime) : 0; Body.Whirl += dt * 360 * (0.7f + 1.5f * Body.Charge);
            Body.Animate(Now.Velocity, hand >= Tools.FindBase ? 0 : Now.Fullness, Now.Grounded, works, Now.Aim, tool, Now.Pouring);
            if (!near) return;
            if (tool.Attack != Attack.Suck)
            {
                if (Body.Charge > 0 && Time.time > nextScoop)
                {
                    nextScoop = Time.time + 0.1f; var at = transform.position + Body.transform.forward * tool.Radius * (0.3f + 0.3f * Body.Charge); at.y = game.Sand.Height(at.x, at.z) + 0.3f;
                    game.Player.Cloud(at, 2, 1.2f, 4); game.Sfx.LoopAt("suck_sand", transform.position, 0.6f, 0.8f, 40);
                }
            }
            else if (works && tool.Motor)
            {
                game.Player.Stream(Now.Aim, nozzle.position, 120 * dt, tool.Radius * 0.5f);
                game.Sfx.LoopAt("motor_small", transform.position, 0.25f, 0.9f + Now.Fullness * 0.45f, 30); game.Sfx.LoopAt("suck_sand", transform.position, 0.4f, 1, 30);
            }
            else if (works && Time.time > nextScoop)
            {
                nextScoop = Time.time + 0.5f; Body.Scoop(); Body.Bump(0.8f);
                game.Player.Stream(Now.Aim, nozzle.position, 14, tool.Radius * 0.5f); game.Sfx.At("scoop", transform.position, 0.6f, 1, 25);
            }
            if (Now.Pouring)
            {
                var truck = game.Base.Garaged(Machine.Truck); bool sells = (transform.position - Basecamp.SellPoint).sqrMagnitude < 64;
                if (sells) game.Base.Feed();
                if (sells || truck.Near(transform.position)) game.Player.Stream(nozzle.position, sells ? Basecamp.SellPoint + Vector3.up * 0.9f : truck.Bed, 100 * dt, 0.12f);
            }
            if (Now.Grounded && Now.Velocity.sqrMagnitude > 4 && Time.time > nextStep) { nextStep = Time.time + 0.34f; game.Sfx.At("step_sand", transform.position, 0.35f, 1, 18); }
        }
    }
}

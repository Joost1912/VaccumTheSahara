using System.Collections.Generic;
using UnityEngine;

namespace Sahara
{
    /// Bob and his cousins: robot vacuums that wander over the dunes and earn money on their own.
    public class Robots : MonoBehaviour
    {
        class Bob { public Transform T; public Vector3 Goal; public float Yaw, Rethink; public Quaternion Turn = Quaternion.identity; }
        readonly List<Bob> bobs = new();
        public const float Plain = 400, Nuclear = 3200;     // litres per second
        SaharaGame game;
        bool nuclear;

        public int Count => bobs.Count;
        public void Build(SaharaGame g) => game = g;

        void Update()
        {
            var u = game.Upgrades;
            if (bobs.Count < u.Robots || nuclear != u.NuclearRobots) Rebuild(u);
            foreach (var b in bobs) if (game.Net.Guest) Follow(b); else Work(b);
            if (bobs.Count > 0 && game.Playing) game.Sfx.LoopAt("motor_small", bobs[0].T.position, 0.12f, 1.3f, 16);
        }

        /// The host's robots, seen from a guest.
        void Follow(Bob b)
        {
            if (b.Goal == Vector3.zero) return;
            float k = 1 - Mathf.Exp(-9 * Time.deltaTime);
            b.T.SetPositionAndRotation(Vector3.Lerp(b.T.position, b.Goal, k), Quaternion.Slerp(b.T.rotation, b.Turn, k));
        }

        public void Write(Packet p)
        {
            p.Write((byte)bobs.Count);
            foreach (var b in bobs) { p.Write(b.T.position); p.Write(b.T.eulerAngles); }
        }

        public void Read(System.IO.BinaryReader r)
        {
            int n = r.ReadByte();
            for (int i = 0; i < n; i++) { var at = r.Vector(); var turn = Quaternion.Euler(r.Vector()); if (i < bobs.Count) { bobs[i].Goal = at; bobs[i].Turn = turn; } }
        }

        void Rebuild(Upgrades u)
        {
            nuclear = u.NuclearRobots;
            for (int i = 0; i < u.Robots; i++)
            {
                bool old = i < bobs.Count;
                var at = old ? bobs[i].T.position : new Vector3(-10 + i * 4, 0, -SandField.SlabZ - 3);
                if (old) Destroy(bobs[i].T.gameObject); else bobs.Add(new Bob());
                bobs[i].T = Kit.Model(transform, nuclear ? "Gear/NuclearBob" : "Gear/Bob", at, default, nuclear ? 1.9f : 1.5f);
                bobs[i].Goal = at + Vector3.back * 6; bobs[i].Rethink = Time.time + 8;
            }
        }

        void Work(Bob b)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            var p = b.T.position;
            var way = b.Goal - p; way.y = 0;
            if (way.magnitude < 1 || Time.time > b.Rethink)
            {
                // A new spot somewhere in the sand, not on the base.
                for (int i = 0; i < 20; i++)
                {
                    var goal = p + Quaternion.Euler(0, Random.Range(0f, 360f), 0) * Vector3.forward * Random.Range(6f, 16f);
                    if (!Terrain.Inside(goal.x, goal.z, 4) || OnBase(goal, 3)) continue;
                    b.Goal = goal; break;
                }
                b.Rethink = Time.time + 12;
                return;
            }
            b.Yaw = Mathf.MoveTowardsAngle(b.Yaw, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 160 * dt);
            var next = p + Quaternion.Euler(0, b.Yaw, 0) * Vector3.forward * 2.2f * dt;
            var gap = next - game.Player.transform.position; gap.y = 0;
            if (gap.magnitude < 2.4f) next += gap.normalized * 5 * dt;      // polite robots walk around you
            if (OnBase(next, 1.2f)) { b.Rethink = 0; b.Yaw += 180 * dt; next = p + new Vector3(p.x, 0, p.z).normalized * dt; }
            next.y = Mathf.Lerp(p.y, game.Sand.Height(next.x, next.z), dt * 12);
            b.T.position = next;

            float ahead = game.Sand.Height(next.x + Mathf.Sin(b.Yaw * Mathf.Deg2Rad) * 0.6f, next.z + Mathf.Cos(b.Yaw * Mathf.Deg2Rad) * 0.6f);
            var tilt = Quaternion.Euler(-Mathf.Clamp(Mathf.Atan2(ahead - next.y, 0.6f) * Mathf.Rad2Deg, -40, 40), b.Yaw + Mathf.Sin(Time.time * 9 + b.Rethink) * 4, 0);
            b.T.rotation = Quaternion.Slerp(b.T.rotation, tilt, dt * 8);

            game.Player.EarnTeam(game.Sand.Dig(next, nuclear ? 2.2f : 1.4f, (nuclear ? Nuclear : Plain) * dt));
        }

        static bool OnBase(Vector3 p, float margin) => Mathf.Abs(p.x) < SandField.SlabX + margin && Mathf.Abs(p.z) < SandField.SlabZ + margin;
    }
}

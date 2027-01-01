using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;

namespace Sahara
{
    public enum Pose { None, Cannon, Crossed, Blaster, ThumbUp, Hips }

    /// One playable character. Everything that makes the six different is in this table.
    public class MascotInfo
    {
        public string Id, Name, Mood, Text;      // Mood and Text are shown in the menu
        public Color Skin;
        public string Body, Head, Face;          // models in Resources/Cast; Face picks the two mouths
        public string Shades;
        public Pose Pose;
        public float Neck, EyeHeight, Lid = -78, LidRoll, HandSize = 0.9f, Arm = 0.085f;
        public Vector2 Shoulder, Rest, Hip;      // sideways, up
        public Vector3 Pack;                     // height, distance behind, size
        public float StalkX, StalkY, StalkLean;  // 0 = no eye stalks
        public bool LongStalks, OneEye, NoLegs, Angry, Dozy;
        public float Front;                      // belly radius
    }

    public static class Mascots
    {
        static readonly Color Green = new(0.52f, 0.78f, 0.10f), Purple = new(0.50f, 0.25f, 0.76f), Orange = new(1f, 0.62f, 0.05f), Blue = new(0.13f, 0.52f, 0.88f);

        static MascotInfo GreenOne(string id, string name) => new()
        {
            Id = id, Name = name, Skin = Green, Body = "BodyGreen", Head = "HeadGreen", Face = name, Neck = 0.93f, EyeHeight = 1.6f,
            Shoulder = new(0.23f, 0.80f), Rest = new(0.42f, 0.50f), Hip = new(0.13f, 0.38f), Pack = new(0.68f, 0.20f, 0.95f),
            StalkX = 0.11f, StalkY = 0.39f, StalkLean = 17, Front = 0.27f
        };

        public static readonly MascotInfo[] All = Make();

        static MascotInfo[] Make()
        {
            var blinky = GreenOne("blinky", "Blinky");
            blinky.Mood = "Classic"; blinky.Pose = Pose.Cannon; blinky.Text = "Immer gut drauf und sieht jedes Sandkorn. Doppelt.";
            var sandy = GreenOne("sandy", "Sandy");
            sandy.Mood = "Cool"; sandy.Pose = Pose.Hips; sandy.Body = "BodyGreenCool"; sandy.Shades = "ShadesSandy"; sandy.Text = "Vier Augen, null Stress. Die Wüste kommt schon von allein.";
            var rage = GreenOne("rage", "Rage");
            rage.Mood = "Angry"; rage.Pose = Pose.Cannon; rage.Body = "BodyGreenRage"; rage.Lid = -20; rage.LidRoll = 22; rage.Angry = true; rage.Text = "Hat Sand im Schuh. Seit 2009. Jetzt reicht es.";
            return new[]
            {
                blinky,
                new() { Id = "chonko", Name = "Chonko", Mood = "Happy", Text = "Ein Auge, viel Bauch, noch mehr Selbstvertrauen.", Skin = Purple, Body = "BodyChonko", Head = "HeadChonko", Face = "Chonko", Pose = Pose.Crossed,
                    Neck = 0.84f, EyeHeight = 1.45f, Lid = -22, HandSize = 1, Arm = 0.115f, Shoulder = new(0.40f, 0.70f), Rest = new(0.66f, 0.43f), Hip = new(0.24f, 0.26f), Pack = new(0.62f, 0.36f, 1.05f), OneEye = true, Front = 0.44f },
                new() { Id = "sleepy", Name = "Sleepy", Mood = "Sleepy", Text = "Putzt im Halbschlaf. Merkt trotzdem keiner einen Unterschied.", Skin = Orange, Body = "BodySleepy", Head = "HeadSleepy", Face = "Sleepy", Pose = Pose.Blaster,
                    Neck = 0.93f, EyeHeight = 1.85f, Lid = -4, HandSize = 0.8f, Arm = 0.075f, Shoulder = new(0.20f, 0.80f), Rest = new(0.36f, 0.52f), Pack = new(0.70f, 0.16f, 0.8f), StalkX = 0.08f, StalkY = 0.65f, StalkLean = 15, LongStalks = true, NoLegs = true, Dozy = true, Front = 0.22f },
                new() { Id = "bubbles", Name = "Bubbles", Mood = "Excited", Text = "Klein, blau und viel zu cool für diese Hitze.", Skin = Blue, Body = "BodyBubbles", Head = "HeadBubbles", Face = "Bubbles", Shades = "ShadesBubbles", Pose = Pose.ThumbUp,
                    Neck = 0.53f, EyeHeight = 1.15f, HandSize = 0.95f, Arm = 0.10f, Shoulder = new(0.40f, 0.42f), Rest = new(0.62f, 0.27f), Hip = new(0.20f, 0.17f), Pack = new(0.36f, 0.33f, 0.9f), Front = 0.42f },
                sandy, rage,
            };
        }

        public static int Find(string id) => Mathf.Max(0, System.Array.FindIndex(All, m => m.Id == id));

        /// Gives every "skin" part of a model this character's colour.
        public static void Dye(Transform t, Material skin)
        {
            foreach (var r in t.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mats = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++) if (mats[i] && mats[i].name == "skin") { mats[i] = skin; changed = true; }
                if (changed) r.sharedMaterials = mats;
            }
        }

        public static Material Skin(MascotInfo m) => Kit.Mat(m.Skin, 0.42f);
        public static Material Suit => Kit.Mat(new Color(0.93f, 0.85f, 0.73f), 0.18f);
        public static Material Cuff => Kit.Mat(new Color(0.95f, 0.42f, 0.09f), 0.35f);
        public static Material Rubber => Kit.Mat(new Color(0.12f, 0.11f, 0.12f), 0.45f);
        public static Material RubberLight => Kit.Mat(new Color(0.24f, 0.23f, 0.25f), 0.45f);
    }

    /// The whole figure: puts the parts together, moves them and pulls faces.
    public class Mascot : MonoBehaviour
    {
        public MascotInfo Info { get; private set; }
        public Transform ToolHand { get; private set; }
        public Pose Posing;
        Transform trunk, head, pack, antenna, handL, handR, footL, footR, cup, cupSand, prop, sign;
        readonly GameObject[] open = new GameObject[2], fist = new GameObject[2];
        GameObject thumb, mouthShut, mouthOpen;
        Hose armL, armR, legL, legR, pipe;
        ToolFill filling;
        class Eye { public Transform Stalk, Lid, Pupil; public float Size, Lean, Side; }
        readonly System.Collections.Generic.List<Eye> eyes = new();
        int tier;
        bool shadowOnly;
        float scoop, carry, inHands, fill, squash, squashVel, step, hop, happyUntil, blink = 1, nextBlink, lid, hipY;
        Vector2 sway, swayVel, look;
        Vector3 lastVel;

        static Transform Part(Transform parent, string id, Vector3 p, Vector3 e = default, float s = 1) => Kit.Model(parent, "Cast/" + id, p, e, s);

        public void Build(MascotInfo info)
        {
            Info = info;
            hipY = info.NoLegs ? 0 : info.Hip.y;
            trunk = Kit.Group(transform, "Trunk", new(0, hipY, 0));
            Part(trunk, info.Body, new(0, -hipY, 0));
            pack = Part(trunk, "Pack", new(0, info.Pack.x - hipY, -info.Pack.y), default, info.Pack.z);
            head = Kit.Group(trunk, "Head", new(0, info.Neck - hipY, 0));
            Part(head, info.Head, Vector3.zero);
            mouthShut = Part(head, $"Mouth_{info.Face}_0", Vector3.zero).gameObject;
            mouthOpen = Part(head, $"Mouth_{info.Face}_1", Vector3.zero).gameObject;
            if (info.Shades != null) Part(head, info.Shades, Vector3.zero);
            if (info.OneEye)
            {
                eyes.Add(MakeEye(Kit.Group(head, "Eye", new(0, 0.37f, 0.255f)), Vector3.zero, 0.165f, 0));
                antenna = Part(head, "Antenna", new(-0.02f, 0.62f, 0));
            }
            else if (info.StalkLean > 0)
                for (int s = -1; s <= 1; s += 2)
                {
                    var stalk = Part(head, info.LongStalks ? "StalkS" : "StalkG", new(s * info.StalkX, info.StalkY, 0));
                    eyes.Add(MakeEye(stalk, new(0, info.LongStalks ? 0.389f : 0.323f, 0.02f), info.LongStalks ? 0.13f : 0.135f, s));
                }

            handL = Hand(0); handR = Hand(1);
            cup = Kit.Group(transform, "Cupped hands", new(0, info.Shoulder.y - 0.1f, info.Front + 0.3f));
            cupSand = Kit.Crew(cup, "Heap", Vector3.zero);
            ToolHand = Kit.Group(handR, "Tool hand", Vector3.zero);
            armL = Hose.Make(transform, "Left arm", info.Arm, info.Arm * 0.72f, 12, Mascots.Suit, info.Face == "Bubbles" ? Mascots.Skin(info) : info.OneEye ? Mascots.Skin(info) : Mascots.Cuff);
            armR = Hose.Make(transform, "Right arm", info.Arm, info.Arm * 0.72f, 12, Mascots.Suit, info.Face == "Bubbles" ? Mascots.Skin(info) : info.OneEye ? Mascots.Skin(info) : Mascots.Cuff);
            pipe = Hose.Make(transform, "Pipe", 0.05f, 0.05f, Mascots.Rubber, Mascots.RubberLight);
            pipe.gameObject.SetActive(false);
            if (!info.NoLegs)
            {
                footL = Part(transform, "Shoe", Vector3.zero); footR = Part(transform, "Shoe", Vector3.zero);
                float thick = info.OneEye ? 0.13f : 0.105f;
                legL = Hose.Make(transform, "Left leg", thick, thick * 0.88f, Mascots.Suit); legR = Hose.Make(transform, "Right leg", thick, thick * 0.88f, Mascots.Suit);
            }
            if (info.Angry) sign = Part(head, "Anger", new(0.56f, 0.92f, 0.05f), default, 0.85f);
            Mascots.Dye(transform, Mascots.Skin(info));
        }

        Eye MakeEye(Transform stalk, Vector3 at, float size, float side)
        {
            var ball = Kit.Group(stalk, "Eyeball", at);
            Part(ball, "Eye", Vector3.zero, default, size);
            return new Eye
            {
                Stalk = stalk, Size = size, Side = side, Lean = -side * Info.StalkLean,
                Lid = Part(ball, "EyeLid", Vector3.zero, default, size), Pupil = Part(ball, "Pupil", Vector3.zero, default, size * 0.88f)
            };
        }

        Transform Hand(int side)
        {
            var h = Kit.Group(transform, side == 0 ? "Left hand" : "Right hand", new((side * 2 - 1) * Info.Rest.x, Info.Rest.y, 0.1f));
            string s = side == 0 ? "L" : "R";
            open[side] = Part(h, "HandOpen" + s, Vector3.zero, default, Info.HandSize).gameObject;
            fist[side] = Part(h, "HandFist" + s, Vector3.zero, default, Info.HandSize).gameObject;
            if (side == 0) { thumb = Part(h, "HandThumbL", Vector3.zero, default, Info.HandSize).gameObject; thumb.SetActive(false); }
            fist[side].SetActive(false);
            return h;
        }

        void Fists(bool left, bool right)
        {
            if (Posing != Pose.ThumbUp) thumb.SetActive(false);
            fist[0].SetActive(left); open[0].SetActive(!left && !thumb.activeSelf);
            fist[1].SetActive(right); open[1].SetActive(!right);
        }

        /// In first person the player only throws a shadow.
        public void ShadowOnly(bool on)
        {
            shadowOnly = on;
            foreach (var r in GetComponentsInChildren<MeshRenderer>(true)) r.shadowCastingMode = on ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
        }

        /// Puts a tool in the hand; returns the point the sand flies to.
        /// The hammer: how fast the whole figure whirls around (0-1) and where it is right now, in degrees. Slam: down it comes.
        public float Charge, Whirl; float slam; bool whirled;
        public void Slam() { slam = 1; Bump(2); }

        public Transform Hold(int newTier)
        {
            tier = newTier; Charge = Whirl = slam = 0;
            var mouth = Tools.BuildModel(ToolHand, tier);
            filling = mouth.parent.GetComponent<ToolFill>();
            Fists(false, tier > 0);
            pipe.gameObject.SetActive(tier == 5);
            ShadowOnly(shadowOnly);
            return tier == 0 ? cup : mouth;
        }

        /// Something for the hands in the menu.
        public void Strike(Pose pose)
        {
            Posing = pose;
            cupSand.gameObject.SetActive(false);
            if (pose is Pose.Cannon or Pose.Blaster) prop = Part(transform, pose.ToString(), Vector3.zero, default, pose == Pose.Cannon ? 1.15f : 1);
            Fists(pose != Pose.Crossed && pose != Pose.Hips && pose != Pose.ThumbUp, pose != Pose.Crossed && pose != Pose.Hips);
            if (pose == Pose.ThumbUp) { thumb.SetActive(true); open[0].SetActive(false); }
            pipe.gameObject.SetActive(pose == Pose.Cannon);
        }

        // ---------- emotes ----------

        int emote = -1, armed;
        float emoteTime;
        Transform guitar;
        Text dreams;
        static readonly float[] lasts = { 3, 1e9f, 3, 3.6f, 2.8f, 1e9f, 1.6f, 1e9f };
        public bool Emoting => emote >= 0;
        /// The sound that goes on for as long as the emote does.
        public string EmoteLoop => emote switch { 1 => "emote_dance", 5 => "emote_sleep", 7 => "emote_guitar", _ => null };
        public static string EmoteSound(int i) => i switch { 0 => "emote_wave", 2 => "emote_laugh", 3 => "emote_flex", 4 => "emote_facepalm", 6 => "emote_spin", _ => null };

        public void Emote(int which)
        {
            StopEmote();
            emote = which; emoteTime = 0; armed = tier;
            ToolHand.gameObject.SetActive(false); cupSand.gameObject.SetActive(false); pipe.gameObject.SetActive(false);
            Fists(which is 3 or 7, which is 3 or 7);
            if (which == 7) { guitar = Part(transform, "Cannon", Vector3.zero, default, 1.15f); pipe.gameObject.SetActive(true); }
            if (which == 5) { dreams = Kit.Sign(transform, "Z z z", new(0, 1.2f, 0), 1, 0.4f, Color.white); }
        }

        public void StopEmote()
        {
            if (emote < 0) return;
            emote = -1;
            if (guitar) Destroy(guitar.gameObject);
            if (dreams) Destroy(dreams.canvas.gameObject);
            guitar = null; dreams = null;
            head.localPosition = new(0, Info.Neck - hipY, 0);
            ToolHand.gameObject.SetActive(true);
            Fists(false, armed > 0); pipe.gameObject.SetActive(armed == 5);
        }

        /// Overrides what Animate has just done with the body. All sizes follow the figure, so all six can do it.
        void Perform(float t, float dt)
        {
            emoteTime += dt; float e = emoteTime, soft = Mathf.Clamp01(e * 5);
            if (e > lasts[emote]) { StopEmote(); return; }
            float sx = Info.Shoulder.x, sy = Info.Shoulder.y, front = Info.Front, top = Info.Neck;
            Vector3 l = new(-Info.Rest.x, Info.Rest.y, 0.1f), r = new(Info.Rest.x, Info.Rest.y, 0.1f), hip = new(0, hipY, 0);
            Quaternion lr = Quaternion.Euler(75, 0, 0), rr = lr, body = Quaternion.identity, nod = Quaternion.identity;
            float lift = 0, stepL = 0, stepR = 0, forward = 0;
            switch (emote)
            {
                case 0:     // wave, with the whole arm
                    r = new(sx + 0.30f + Mathf.Sin(t * 11) * 0.14f, top + 0.22f, 0.12f); rr = Quaternion.Euler(-80, 0, -Mathf.Sin(t * 11) * 28);
                    body = Quaternion.Euler(0, 0, 5 + Mathf.Sin(t * 5.5f) * 3); nod = Quaternion.Euler(0, 0, -8); Cheer(0.2f);
                    break;
                case 1:     // dance: hips left, arms right, on the beat (120 bpm)
                    float b = e * Mathf.PI * 2, two = Mathf.Sin(b), half = Mathf.Sin(b * 0.5f);
                    lift = Mathf.Abs(two) * 0.09f; hip.x = half * 0.13f;
                    body = Quaternion.Euler(0, half * 32, -half * 13); nod = Quaternion.Euler(two * 10, 0, half * 16);
                    bool up = (int)(e / 2) % 2 == 0;
                    r = new(sx + 0.16f, up ? sy + 0.35f + two * 0.22f : sy - 0.12f + half * 0.2f, 0.28f); l = new(-sx - 0.16f, up ? sy + 0.35f - two * 0.22f : sy - 0.12f - half * 0.2f, 0.28f);
                    rr = Quaternion.Euler(-60, 0, two * 30); lr = Quaternion.Euler(-60, 0, two * 30);
                    stepL = Mathf.Max(0, half) * 0.15f; stepR = Mathf.Max(0, -half) * 0.15f; Cheer(0.2f);
                    break;
                case 2:     // laughs so hard that the belly hurts
                    float ha = Mathf.Abs(Mathf.Sin(e * 21)) * Mathf.Clamp01((2.6f - e) * 2);
                    body = Quaternion.Euler(14 + ha * 9 + Mathf.Sin(e * 3) * 10, 0, 0); nod = Quaternion.Euler(-18 - ha * 10, 0, 0); lift = ha * 0.03f;
                    r = new(front * 0.5f, sy - 0.24f + ha * 0.03f, front + 0.16f); rr = Quaternion.Euler(0, -78, -80); l = new(-front * 0.5f, sy - 0.30f + ha * 0.03f, front + 0.14f); lr = Quaternion.Euler(0, 78, 80); Cheer(0.2f);
                    break;
                case 3:     // two mighty noodle arms
                    float pump = Mathf.Max(0, Mathf.Sin(e * 5)) * 0.08f; bool side = e > 1.8f;
                    r = new(sx + 0.34f - pump, sy + 0.32f + pump, 0.04f); rr = Quaternion.Euler(-85, 0, 40);
                    l = side ? new(-front * 0.2f, sy - 0.22f, front + 0.18f) : new(-sx - 0.34f + pump, sy + 0.32f + pump, 0.04f); lr = side ? Quaternion.Euler(0, 70, 80) : Quaternion.Euler(-85, 0, -40);
                    body = Quaternion.Euler(-6, side ? 26 : 0, 0); nod = Quaternion.Euler(0, side ? 24 : Mathf.Sin(e * 2.5f) * 28, 0);
                    break;
                case 4:     // oh no
                    float hit = Mathf.Clamp01(e * 7), shake = Mathf.Sin(e * 6) * 11 * Mathf.Clamp01(e - 0.5f);
                    r = Vector3.Lerp(new(sx + 0.3f, sy + 0.2f, 0.5f), new(0.05f, top + 0.30f, front + 0.12f), hit); rr = Quaternion.Euler(-70, 200, 20);
                    nod = Quaternion.Euler(20 * hit, shake, 0); body = Quaternion.Euler(9 * hit, 0, 0);
                    break;
                case 5:     // a nap, right here
                    float down = Mathf.SmoothStep(0, 1, e * 1.6f), breath = Mathf.Sin(e * Mathf.PI * 2 / 3);
                    hip.y = Mathf.Lerp(hipY, 0.24f, down); body = Quaternion.Euler(-68 * down, 0, 0); forward = 0.42f * down;
                    nod = Quaternion.Euler(12 * down, 14 * down, 8); lift = 0.02f * breath * down;
                    l = new(-sx - 0.14f, 0.16f, -0.32f * down); r = Vector3.Lerp(r, new(0.03f, 0.50f + breath * 0.03f, -0.02f), down); rr = Quaternion.Euler(0, -78, -80); blink = 0.5f; nextBlink = t + 1;
                    dreams.canvas.transform.localPosition = new(0.35f + Mathf.Sin(e) * 0.08f, 1.05f + e * 0.35f % 0.8f, -0.4f);
                    dreams.color = new(1, 1, 1, down * (1 - e * 0.35f % 0.8f / 0.8f));
                    if (Camera.main) dreams.canvas.transform.rotation = Quaternion.LookRotation(dreams.canvas.transform.position - Camera.main.transform.position);
                    break;
                case 6:     // helicopter
                    float q = Mathf.Clamp01(e / 1.45f); q = q * q * (3 - 2 * q);
                    body = Quaternion.Euler(0, q * 1440, 0); lift = Mathf.Sin(q * Mathf.PI) * 0.35f; stepL = stepR = lift;
                    var arms = Quaternion.Euler(0, q * 1440, 0); r = arms * new Vector3(sx + 0.5f, sy, 0); l = arms * new Vector3(-sx - 0.5f, sy, 0); r.y += lift; l.y += lift; rr = arms * Quaternion.Euler(0, 90, 0); lr = arms * Quaternion.Euler(0, -90, 0); Cheer(0.2f);
                    break;
                case 7:     // the vacuum is a guitar now
                    float strum = Mathf.Sin(e * 18), rock = Mathf.Sin(e * 9);
                    body = Quaternion.Euler(-9 + rock * 4, 14, 0); nod = Quaternion.Euler(Mathf.Abs(Mathf.Sin(e * 9)) * 24 - 6, 0, 0); lift = Mathf.Max(0, Mathf.Sin(e * 4.5f)) * 0.04f; stepR = Mathf.Max(0, Mathf.Sin(e * 9)) * 0.08f;
                    var hold = Quaternion.Euler(-24 + rock * 5, -68, 0); var at = new Vector3(0.05f, sy - 0.30f + lift, front + 0.20f);
                    guitar.localPosition = at; guitar.localRotation = hold;
                    l = at + hold * new Vector3(0, 0.03f, 0.40f + Mathf.Sin(e * 5) * 0.06f); lr = hold * Quaternion.Euler(0, 0, 80);
                    r = at + hold * new Vector3(0, 0.02f + strum * 0.08f, -0.12f) + Vector3.forward * 0.12f; rr = hold * Quaternion.Euler(0, 0, -80);
                    pipe.Bend(at + hold * new Vector3(0, 0, -0.32f), hold * new Vector3(0, -0.25f, -0.45f), transform.InverseTransformPoint(pack.TransformPoint(new Vector3(0.2f, -0.15f, -0.15f))), new Vector3(0.45f, -0.45f, 0));
                    Cheer(0.2f);
                    break;
            }
            trunk.localPosition = Vector3.Lerp(trunk.localPosition, hip + Vector3.up * lift, soft);
            trunk.localRotation = Quaternion.Slerp(trunk.localRotation, body, soft);
            head.localRotation = nod;
            handL.localPosition = Vector3.Lerp(handL.localPosition, l, emote is 1 or 6 or 7 ? soft : dt * 14); handR.localPosition = Vector3.Lerp(handR.localPosition, r, emote is 0 or 1 or 6 or 7 ? soft : dt * 14);
            handL.localRotation = lr; handR.localRotation = rr;
            if (!footL) return;
            for (int s = -1; s <= 1; s += 2)
            {
                var foot = s < 0 ? footL : footR;
                foot.localPosition = new(s * Info.Hip.x * 1.08f, (s < 0 ? stepL : stepR) + (forward > 0 ? 0.10f : 0), 0.02f + forward);
                foot.localRotation = Quaternion.Euler(forward > 0 ? -70 * forward / 0.42f : 0, s * 13 + (emote == 6 ? body.eulerAngles.y : 0), 0);
                Leg(s < 0 ? legL : legR, foot, s);
            }
        }

        public void Scoop() => scoop = 1;
        public void Bump(float strength) => squashVel -= strength;
        /// Laughs, or in Rage's case shouts, for a moment.
        public void Cheer(float seconds) => happyUntil = Time.time + seconds;
        public void Jump() { hop = 1; Bump(4); Cheer(1.4f); }

        /// velocity is in world space, fullness is 0..1.
        public void Animate(Vector3 velocity, float fullness, bool grounded, bool working, Vector3 aimPoint, ToolInfo tool, bool pouring)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.033f), t = Time.time;
            fill = Mathf.Lerp(fill, tier == 5 ? fullness : 0, dt * 6);
            inHands = Mathf.Lerp(inHands, tier == 0 ? fullness : 0, dt * 10);
            if (filling) filling.Show(fullness, dt);
            scoop = Mathf.Max(0, scoop - dt / 0.42f); slam = Mathf.Max(0, slam - dt / 0.5f);
            float dip = Mathf.Sin(scoop * Mathf.PI);
            bool cupped = tier == 0 && Posing == Pose.None && (working || pouring || fullness > 0.01f || scoop > 0);
            carry = Mathf.MoveTowards(carry, cupped ? 1 : 0, dt * 5);
            hop = Mathf.MoveTowards(hop, 0, dt * 1.6f);
            if (Charge > 0 || whirled) { whirled = Charge > 0; transform.localRotation = Quaternion.Euler(0, whirled ? Whirl : 0, 0); if (whirled) Cheer(0.3f); }
            if (pouring) Cheer(0.3f);

            squashVel += (-squash * 180 - squashVel * 9) * dt;
            squash = Mathf.Clamp(squash + squashVel * dt, -0.3f, 0.3f);

            float speed = new Vector2(velocity.x, velocity.z).magnitude;
            step += speed * dt * (Info.Shoulder.y < 0.5f ? 4.6f : 3.4f);         // short legs run faster
            float walk = Mathf.Clamp01(speed / 3), jump = Mathf.Sin(hop * Mathf.PI) * 0.35f;
            float bob = Mathf.Abs(Mathf.Sin(step)) * (Info.NoLegs ? 0.16f : 0.08f) * walk + jump;
            float breath = Mathf.Sin(t * (Info.Dozy ? 1.3f : 2.2f)) * 0.012f * (1 - walk), rock = Mathf.Sin(step);

            float wide = 1 - squash * 0.5f - breath * 0.6f;
            trunk.localScale = new Vector3(wide, 1 + squash + breath, wide);
            trunk.localPosition = new Vector3(0, hipY + bob, 0);
            trunk.localRotation = Quaternion.Euler(walk * 7 + dip * 14 + (Info.Dozy ? Mathf.Sin(t * 0.8f) * 2 : 0), 0, rock * (Info.OneEye || Info.NoLegs ? 9 : 6) * walk);
            head.localRotation = Quaternion.Euler(working ? 6 : 0, Mathf.Sin(t * 0.7f) * 5 * (1 - walk), -rock * 5 * walk + (Info.Dozy ? Mathf.Sin(t * 0.6f) * 4 : 0));
            pack.localScale = Vector3.one * Info.Pack.z * (1 + fill * 0.7f);
            if (antenna) antenna.localRotation = Quaternion.Euler(-sway.y * 200, 0, 5 * Mathf.Sin(t * 3) - sway.x * 200);
            if (sign) sign.localScale = Vector3.one * 0.85f * (1 + 0.12f * Mathf.Sin(t * 9));

            if (footL)
            {
                Step(footL, -Info.Hip.x, step, grounded ? 0.2f * walk : 0.08f, walk, grounded, jump);
                Step(footR, Info.Hip.x, step + Mathf.PI, grounded ? 0.2f * walk : 0.08f, walk, grounded, jump);
                Leg(legL, footL, -1); Leg(legR, footR, 1);
            }
            if (emote >= 0) Perform(t, dt);
            if (emote >= 0) { }
            else if (Posing != Pose.None) Hold(t, dt, bob, breath);
            else
            {
                Hands(dt, t, walk, bob, dip, grounded, working, pouring, aimPoint, tool);
                CupHands(dt, dip, bob, walk, pouring);
                if (tier == 5) pipe.Bend(transform.InverseTransformPoint(ToolHand.TransformPoint(new Vector3(0, -0.2f, -0.2f))), new Vector3(0.25f, 0, -0.4f), transform.InverseTransformPoint(pack.TransformPoint(new Vector3(0.15f, 0.1f, -0.2f))), new Vector3(0.35f, 0.1f, -0.2f));
            }
            Arm(armL, handL, -1); Arm(armR, handR, 1);
            Face(velocity, dt, t, grounded, working);
        }

        void Hands(float dt, float t, float walk, float bob, float dip, bool grounded, bool working, bool pouring, Vector3 aimPoint, ToolInfo tool)
        {
            var restL = new Vector3(-Info.Rest.x, Info.Rest.y + (grounded ? 0 : 0.45f) + bob, 0.1f - Mathf.Cos(step) * 0.22f * walk);
            var restR = new Vector3(Info.Rest.x, Info.Rest.y + bob + (tier > 0 ? 0.22f + tool.Lift * 0.6f : 0), tier > 0 ? 0.24f : 0.1f + Mathf.Cos(step) * 0.22f * walk);
            if (working && tool.Motor) restR += new Vector3(-0.06f, Mathf.Sin(t * 22) * 0.03f, 0.22f + Mathf.Sin(t * 13) * 0.06f);
            else if (tier > 0) restR += new Vector3(-0.1f, tier == 1 ? 0.12f : -0.25f, 0.45f) * dip;
            if (pouring && tier > 0) restR += new Vector3(-0.05f, 0.35f, 0.3f);
            handL.localPosition = Vector3.Lerp(handL.localPosition, restL, dt * 16);
            handR.localPosition = Vector3.Lerp(handR.localPosition, restR, dt * 16);
            handL.localRotation = Quaternion.Slerp(handL.localRotation, grounded ? Quaternion.Euler(75 - Mathf.Cos(step) * 25 * walk, 0, 0) : Quaternion.Euler(-60 + Mathf.Sin(t * 30) * 20, -40, 0), dt * 14);
            var aim = Quaternion.Euler(tier == 0 ? 75 : tool.Tilt, 0, 0);
            if (pouring && tier > 0) aim = Quaternion.Euler(tier == 1 ? 105 : tier == 2 ? 65 : 35, 0, 0);
            else if (tool.Attack == Attack.Hammer) { float down = Mathf.Clamp01(slam * 2.2f); aim = Quaternion.Euler(Mathf.Lerp(Mathf.Lerp(tool.Tilt, 4, Charge * 4), 55, down), 0, 0); handR.localPosition += new Vector3(-0.1f, 0.15f, 0.35f) * (Charge * dt * 14); }
            else if (tool.Attack == Attack.Pogo) handR.localPosition += new Vector3(-0.12f, 0, 0.12f) * (dt * 14);
            else if (tier is 1 or 2) aim = Quaternion.Euler(tool.Tilt - (tier == 1 ? 55 : -30) * dip, 0, 0);
            else if (tier > 0 && working && (aimPoint - ToolHand.position).sqrMagnitude > 0.5f)
                aim = Quaternion.Inverse(transform.rotation) * Quaternion.LookRotation(aimPoint - ToolHand.position);
            handR.localRotation = Quaternion.Slerp(handR.localRotation, aim, dt * 12);
        }

        /// Both hands form a bowl in front of the belly, dip into the sand and carry the heap.
        void CupHands(float dt, float dip, float bob, float walk, bool pouring)
        {
            var at = new Vector3(0, Info.Shoulder.y - 0.06f + bob, Info.Front + 0.32f) + new Vector3(0, 0.12f - Info.Shoulder.y, 0.25f) * dip;
            if (pouring) at += new Vector3(0, 0.1f, 0.2f);
            cup.localPosition = Vector3.Lerp(cup.localPosition, at, dt * 18);
            cup.localRotation = Quaternion.Slerp(cup.localRotation, Quaternion.Euler(pouring ? 48 : 35 * dip - 10, 0, Mathf.Sin(step) * 5 * walk), dt * 14);
            Bowl(cup, cupSand, handL, handR, carry, inHands);
        }

        /// Shared with the first-person arms.
        public static void Bowl(Transform cup, Transform sand, Transform left, Transform right, float carry, float full)
        {
            float k = Mathf.Pow(full, 0.4f);
            sand.gameObject.SetActive(carry > 0.5f && full > 0.012f);
            sand.localPosition = new Vector3(0, 0.02f, 0.05f);
            sand.localScale = new Vector3(0.21f * k, 0.03f + 0.20f * full, 0.18f * k);
            if (carry <= 0) return;
            float c = Mathf.SmoothStep(0, 1, carry);
            for (int s = -1; s <= 1; s += 2)
            {
                var hand = s < 0 ? left : right;
                hand.localPosition = Vector3.Lerp(hand.localPosition, cup.localPosition + cup.localRotation * new Vector3(s * 0.12f, -0.02f, 0), c);
                hand.localRotation = Quaternion.Slerp(hand.localRotation, cup.localRotation * Quaternion.Euler(-8, -s * 28, s * 26), c);
            }
        }

        /// The poses from the title picture.
        void Hold(float t, float dt, float bob, float breath)
        {
            float y = bob + breath * 1.5f, sx = Info.Shoulder.x, sy = Info.Shoulder.y;
            Vector3 l = new(-Info.Rest.x, Info.Rest.y, 0.1f), r = new(Info.Rest.x, Info.Rest.y, 0.1f);
            Quaternion lr = Quaternion.Euler(75, 0, 0), rr = lr;
            switch (Posing)
            {
                case Pose.Cannon:
                    var turn = Quaternion.Euler(-4 + Mathf.Sin(t * 1.4f) * 3, 48, 0);
                    var grip = new Vector3(-0.02f, sy - 0.20f + y, Info.Front + 0.14f);
                    prop.localPosition = grip; prop.localRotation = turn;
                    r = grip + turn * new Vector3(0.02f, -0.02f, 0.34f); rr = turn * Quaternion.Euler(0, 0, 90);
                    l = grip + turn * new Vector3(0, -0.05f, -0.02f); lr = turn;
                    pipe.Bend(grip + turn * new Vector3(0, 0, -0.32f), turn * new Vector3(0, -0.25f, -0.45f), transform.InverseTransformPoint(pack.TransformPoint(new Vector3(-0.2f, -0.15f, -0.15f))), new Vector3(-0.45f, -0.45f, 0));
                    break;
                case Pose.Blaster:
                    var down = Quaternion.Euler(24 + Mathf.Sin(t * 0.8f) * 4, -38, 0);
                    var at = new Vector3(0.06f, sy - 0.20f + y, Info.Front + 0.16f);
                    prop.localPosition = at; prop.localRotation = down;
                    r = at + down * new Vector3(0, -0.09f, -0.02f); rr = down; l = at + down * new Vector3(0, -0.03f, 0.26f); lr = down * Quaternion.Euler(0, 0, -80);
                    break;
                case Pose.Crossed:
                    r = new(-0.13f, sy - 0.14f + y, Info.Front + 0.13f); rr = Quaternion.Euler(0, -78, -80);
                    l = new(0.13f, sy - 0.06f + y, Info.Front + 0.09f); lr = Quaternion.Euler(0, 78, 80);
                    break;
                case Pose.ThumbUp:
                    l = new(-sx - 0.30f, sy + 0.14f + y + Mathf.Max(0, Mathf.Sin(t * 2.4f)) * 0.05f, 0.20f); lr = Quaternion.Euler(0, 65, 8);
                    r = new(sx + 0.16f, sy - 0.14f + y, 0.20f); rr = Quaternion.Euler(60, -20, 0);
                    break;
                case Pose.Hips:
                    r = new(Info.Front + 0.04f, 0.50f + y, 0.05f); rr = Quaternion.Euler(20, -62, -70);
                    l = new(-Info.Front - 0.04f, 0.50f + y, 0.05f); lr = Quaternion.Euler(20, 62, 70);
                    break;
            }
            handL.localPosition = l; handR.localPosition = r; handL.localRotation = lr; handR.localRotation = rr;
        }

        void Step(Transform foot, float x, float phase, float lift, float walk, bool grounded, float jump)
        {
            float up = Mathf.Max(0, Mathf.Sin(phase));
            foot.localPosition = new Vector3(x * 1.08f, up * lift + jump, 0.02f + Mathf.Cos(phase) * 0.22f * walk);
            foot.localRotation = Quaternion.Euler(grounded ? up * 28 * walk - Mathf.Max(0, Mathf.Cos(phase)) * 14 * walk : 30, Mathf.Sign(x) * 13, 0);
        }

        void Leg(Hose leg, Transform foot, int side)
        {
            var hip = trunk.localPosition + trunk.localRotation * new Vector3(side * Info.Hip.x, 0.05f, 0);
            leg.Bend(hip, Vector3.down * 0.04f, foot.localPosition + foot.localRotation * new Vector3(0, 0.13f, -0.03f), foot.localRotation * Vector3.up * 0.04f);
        }

        void Arm(Hose arm, Transform hand, int side)
        {
            var shoulder = trunk.localPosition + trunk.localRotation * Vector3.Scale(new Vector3(side * Info.Shoulder.x, Info.Shoulder.y - hipY, 0.02f), trunk.localScale);
            var wrist = hand.localPosition + hand.localRotation * new Vector3(0, 0, -0.12f * Info.HandSize);
            float slack = Mathf.Max(0.12f, Vector3.Distance(shoulder, wrist) * 0.5f);
            if (side * wrist.x < Info.Front * 0.7f && wrist.z > Info.Front * 0.5f)
            {
                // Reaching across: go around the front of the belly, not through it.
                arm.Bend(shoulder, new Vector3(side * (0.10f + Info.Front * 0.45f), -0.06f, 0.10f + Info.Front * 0.35f), wrist, hand.localRotation * Vector3.back * 0.12f + new Vector3(side * 0.08f, -0.02f, 0.02f));
                return;
            }
            arm.Bend(shoulder, new Vector3(side * 0.9f, -0.15f, Posing == Pose.Hips ? -0.25f : -0.05f) * slack, wrist, hand.localRotation * Vector3.back * slack * 0.8f);
        }

        void Face(Vector3 velocity, float dt, float t, bool grounded, bool working)
        {
            // Eyes on stalks wobble behind every movement.
            var push = transform.InverseTransformDirection(velocity - lastVel) / Mathf.Max(dt, 0.001f);
            lastVel = velocity;
            swayVel += (new Vector2(-push.x, -push.z) * 0.02f - sway * 130 - swayVel * 6 + new Vector2(0, squashVel * 0.05f)) * dt;
            sway = Vector2.ClampMagnitude(sway + swayVel * dt, 0.12f);

            bool laugh = t < happyUntil || !grounded || (Posing != Pose.None && Info.Face == "Blinky");
            if (mouthOpen.activeSelf != laugh) { mouthOpen.SetActive(laugh); mouthShut.SetActive(!laugh); }

            if (t > nextBlink) { blink = 0; nextBlink = t + Random.Range(1.5f, 5f); }
            blink = Mathf.Min(1, blink + dt * (Info.Dozy ? 1.2f : 6));
            float rest = !grounded ? -85 : working && !Info.Dozy ? Mathf.Max(Info.Lid, -40) : Info.Lid;
            lid = Mathf.Lerp(lid, rest, dt * 12);
            look = Vector2.Lerp(look, new Vector2(Mathf.Sin(t * 0.5f) > 0.6f ? 0.35f : Mathf.Sin(t * 0.37f) < -0.7f ? -0.35f : 0, working ? -0.35f : Info.Dozy ? -0.12f : 0), dt * 9);
            foreach (var e in eyes)
            {
                if (e.Side != 0) e.Stalk.localRotation = Quaternion.Euler(sway.y * 260, 0, e.Lean + sway.x * 260 + Mathf.Sin(t * 1.7f + e.Side) * 2);
                float shut = Mathf.Lerp(lid, 78, Mathf.Sin(blink * Mathf.PI));
                e.Lid.localRotation = Quaternion.Euler(shut, 0, -e.Side * Info.LidRoll);
                var d = new Vector3(look.x - sway.x * 2, look.y, 1).normalized;
                e.Pupil.localPosition = d * e.Size * 0.93f;
                e.Pupil.localRotation = Quaternion.LookRotation(d);
            }
        }
    }
}

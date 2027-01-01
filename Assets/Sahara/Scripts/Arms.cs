using UnityEngine;
using UnityEngine.Rendering;

namespace Sahara
{
    /// What you see of yourself in first person: two hands, sleeves and the tool.
    /// The whole rig is shrunk towards the eye, which looks exactly the same but never pokes into walls.
    public class Arms : MonoBehaviour
    {
        const float Shrink = 0.24f;
        Camera cam;
        Transform rig, handL, handR, tool, cup, cupSand;
        GameObject openL, openR, fistL, fistR;
        Hose armL, armR;
        ToolFill filling;
        MascotInfo info;
        int tier;
        float scoop, carry, inHands, step, kick, draw;
        Vector2 drag;
        float lastYaw, lastPitch;

        public void Build(Camera c, MascotInfo who)
        {
            cam = c; info = who;
            rig = Kit.Group(transform, "Rig", Vector3.zero);
            rig.localScale = Vector3.one * Shrink;
            handL = Kit.Group(rig, "Left hand", new(-0.4f, -0.6f, 0.6f)); handR = Kit.Group(rig, "Right hand", new(0.4f, -0.6f, 0.6f));
            openL = Kit.Model(handL, "Cast/HandOpenL", Vector3.zero).gameObject; openR = Kit.Model(handR, "Cast/HandOpenR", Vector3.zero).gameObject;
            fistL = Kit.Model(handL, "Cast/HandFistL", Vector3.zero).gameObject; fistR = Kit.Model(handR, "Cast/HandFistR", Vector3.zero).gameObject;
            tool = Kit.Group(handR, "Tool hand", Vector3.zero);
            tool.localScale = Vector3.one * 0.85f;
            cup = Kit.Group(rig, "Cupped hands", new(0, -0.5f, 0.7f));
            cupSand = Kit.Crew(cup, "Heap", Vector3.zero);
            var lower = info.OneEye || info.Face == "Bubbles" ? Mascots.Skin(info) : Mascots.Cuff;
            armL = Hose.Make(rig, "Left arm", 0.10f, 0.065f, 11, Mascots.Suit, lower); armR = Hose.Make(rig, "Right arm", 0.10f, 0.065f, 11, Mascots.Suit, lower);
            Mascots.Dye(rig, Mascots.Skin(info));
        }

        public void Show(bool on) { if (rig.gameObject.activeSelf != on) rig.gameObject.SetActive(on); }

        public Transform Hold(int newTier)
        {
            tier = newTier; draw = 1;
            tool.localScale = Vector3.one * (tier == 15 ? 0.62f : tier == 12 ? 0.66f : tier is 13 or 14 ? 0.74f : 0.85f);      // the big ones would cover half the view
            Charge = Whirl = slam = 0;
            var mouth = Tools.BuildModel(tool, tier);
            filling = mouth.parent.GetComponent<ToolFill>();
            Grip(false, tier > 0);
            NoShadows();
            return tier == 0 ? cup : mouth;
        }

        void Grip(bool left, bool right)
        {
            fistL.SetActive(left); openL.SetActive(!left); fistR.SetActive(right); openR.SetActive(!right);
        }

        void NoShadows() { foreach (var r in rig.GetComponentsInChildren<MeshRenderer>(true)) r.shadowCastingMode = ShadowCastingMode.Off; }

        public void Scoop() => scoop = 1;
        /// The hammer: how fast it goes around you (0-1) and where it is right now, in degrees. Slam: down it comes.
        public float Charge, Whirl; float slam;
        public void Slam() => slam = 1;
        public void Kick(float k) => kick = Mathf.Clamp(kick + k, -1, 1);

        /// Where a point of the small rig seems to be in the real world, so sand flies there at its real size.
        public Vector3 Real(Vector3 p) => cam.transform.position + (p - cam.transform.position) / Shrink;

        public void Animate(float speed, float fullness, bool grounded, bool working, ToolInfo info, bool pouring, float yaw, float pitch)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.033f), t = Time.time;
            inHands = Mathf.Lerp(inHands, tier == 0 ? fullness : 0, dt * 10);
            if (filling) filling.Show(fullness, dt);
            scoop = Mathf.Max(0, scoop - dt / 0.42f);
            draw = Mathf.MoveTowards(draw, 0, dt * 3);
            kick = Mathf.Lerp(kick, 0, dt * 9);
            float dip = Mathf.Sin(scoop * Mathf.PI), walk = Mathf.Clamp01(speed / 3);
            step += speed * dt * 1.9f;
            // The hands lag a little behind the view.
            drag = Vector2.Lerp(drag, Vector2.ClampMagnitude(new Vector2(Mathf.DeltaAngle(lastYaw, yaw), pitch - lastPitch), 6) * 0.012f, dt * 10);
            lastYaw = yaw; lastPitch = pitch;
            var move = new Vector3(Mathf.Sin(step) * 0.022f * walk - drag.x, -Mathf.Abs(Mathf.Cos(step)) * 0.026f * walk + drag.y + kick * 0.09f - draw * draw * 0.5f + Mathf.Sin(t * 1.8f) * 0.005f, 0);

            bool cupped = tier == 0 && (working || pouring || fullness > 0.01f || scoop > 0);
            carry = Mathf.MoveTowards(carry, cupped ? 1 : 0, dt * 5);

            var l = new Vector3(-0.44f, tier == 0 ? -0.50f : -0.95f, 0.72f) + move;
            var r = new Vector3(tier == 0 ? 0.44f : 0.45f, tier == 0 ? -0.50f : -0.43f + Mathf.Min(0.1f, info.Lift * 0.3f), tier == 0 ? 0.72f : 0.98f) + move;
            var lr = Quaternion.Euler(-18, 14, 12); var rr = tier == 0 ? Quaternion.Euler(-18, -14, -12) : Quaternion.Euler(info.Tilt + 2, -17, 0);
            if (tier > 0)
            {
                if (working && info.Motor) { r += new Vector3(Mathf.Sin(t * 31) * 0.006f, Mathf.Sin(t * 43) * 0.008f, 0.04f + Mathf.Sin(t * 13) * 0.02f); rr *= Quaternion.Euler(5, -3, 0); }
                r += new Vector3(-0.12f, tier == 1 ? 0.02f : -0.16f, 0.30f) * dip;
                if (tier is 1 or 2) rr = Quaternion.Euler(info.Tilt - (tier == 1 ? 55 : -26) * dip, -17, 0);
                if (tier is 1) r += new Vector3(-0.03f, 0.10f, 0.12f);
                if (tier is 6 or 9 or 11 or 15) r += new Vector3(0.02f, 0.07f, 0.16f);      // the animals want to be seen
                slam = Mathf.Max(0, slam - dt / 0.5f);
                if (info.Attack == Attack.Hammer && slam > 0)
                {
                    float down = Mathf.Clamp01(slam * 2.2f);
                    rr = Quaternion.Euler(Mathf.Lerp(info.Tilt, 48, down), -17, 0); r += new Vector3(-0.16f, -0.02f, 0.28f) * down;
                }
                if (info.Attack == Attack.Pogo) { r = new Vector3(0.22f, -0.25f + kick * -0.16f, 0.95f) + move; rr = Quaternion.Euler(58 - kick * 10, -4, 0); }
                if (info.Attack == Attack.Tuba) { r += new Vector3(-0.10f, 0.05f - kick * 0.05f, 0.10f - kick * 0.25f); rr = Quaternion.Euler(-14 * kick, -11, 0); }
                if (pouring) { r += new Vector3(-0.10f, 0.12f, 0.12f); rr = Quaternion.Euler(tier == 1 ? 95 : tier == 2 ? 55 : 28, -17, 0); }
            }
            handL.localPosition = Vector3.Lerp(handL.localPosition, l, dt * 22); handR.localPosition = Vector3.Lerp(handR.localPosition, r, dt * 22);
            handL.localRotation = Quaternion.Slerp(handL.localRotation, lr, dt * 16); handR.localRotation = Quaternion.Slerp(handR.localRotation, rr, dt * 16);

            var at = new Vector3(0, -0.34f, 0.86f) + move + new Vector3(0, -0.28f, 0.28f) * dip;
            if (pouring) at += new Vector3(0, 0.08f, 0.14f);
            cup.localPosition = Vector3.Lerp(cup.localPosition, at, dt * 20);
            cup.localRotation = Quaternion.Slerp(cup.localRotation, Quaternion.Euler(pouring ? 46 : 32 * dip - 6, 0, Mathf.Sin(step) * 3 * walk), dt * 14);
            Mascot.Bowl(cup, cupSand, handL, handR, carry, inHands);
            if (Charge > 0 && info.Attack == Attack.Hammer)
            {
                // Once around the head, low enough to see where you are running
                float a = Whirl * Mathf.Deg2Rad, k = Mathf.Min(1, Charge * 7);
                handR.localPosition = Vector3.Lerp(handR.localPosition, new Vector3(Mathf.Sin(a) * 0.60f, -0.62f + 0.05f * Mathf.Sin(a * 2), 0.25f + Mathf.Cos(a) * 0.60f), k);
                handR.localRotation = Quaternion.Slerp(handR.localRotation, Quaternion.Euler(6, Whirl, 0), k);
            }
            Sleeves();
        }

        /// Two fists on whatever this thing uses for steering.
        public void Steer(float turn, float shake)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.033f);
            var wobble = Random.insideUnitSphere * 0.004f * shake;
            cupSand.gameObject.SetActive(false);
            if (openL.activeSelf || openR.activeSelf) Grip(true, true);
            handL.localPosition = Vector3.Lerp(handL.localPosition, new Vector3(-0.27f, -0.56f + turn * 0.07f, 0.78f) + wobble, dt * 14);
            handR.localPosition = Vector3.Lerp(handR.localPosition, new Vector3(0.27f, -0.56f - turn * 0.07f, 0.78f) + wobble, dt * 14);
            handL.localRotation = Quaternion.Slerp(handL.localRotation, Quaternion.Euler(-24, 14, 8 - turn * 16), dt * 14);
            handR.localRotation = Quaternion.Slerp(handR.localRotation, Quaternion.Euler(-24, -14, -8 - turn * 16), dt * 14);
            Sleeves();
        }

        void Sleeves()
        {
            for (int s = -1; s <= 1; s += 2)
            {
                var hand = s < 0 ? handL : handR;
                var wrist = hand.localPosition + hand.localRotation * new Vector3(0, 0, -0.13f);
                var elbow = new Vector3(s * 0.62f, -1.15f, 0.10f);
                (s < 0 ? armL : armR).Bend(elbow, new Vector3(0, 0.25f, 0.15f), wrist, hand.localRotation * Vector3.back * 0.12f + new Vector3(s * 0.04f, -0.12f, -0.08f));
            }
        }
    }
}

using UnityEngine;

namespace Sahara
{
    public class ToolInfo
    {
        public string Name, Joke;
        public float Radius, Rate, Bag;   // metres, litres per second, litres
        public int Price;
        public double Need;               // percent of the desert that must be gone first
        public bool Motor;
        public float Lift, Tilt;          // how high and how steep it is carried
        public Attack Attack;             // what it does instead of sucking
        public float Near = 0.9f, Reach;  // from where to where it can hit; 0: right in front of the feet
        public string[] Does;             // what the shop says about it
        public string Hint;               // how to use it
    }

    /// The machine ladder. Add a line here to add a machine.
    public static class Tools
    {
        public static readonly ToolInfo[] All =
        {
            new() { Name = "Bare Hands",           Joke = "Half of it falls out again.",       Radius = 0.8f, Rate = 35, Bag = 60, Price = 0 },
            new() { Name = "Beach Bucket",         Joke = "Stolen from a child.",              Radius = 0.9f, Rate = 95, Bag = 230, Price = 30, Lift = 0.05f },
            new() { Name = "Dustpan Deluxe",       Joke = "Now with a handle!",                Radius = 1.05f, Rate = 200, Bag = 550, Price = 120, Lift = 0.14f },
            new() { Name = "Crumb Sucker 3000",    Joke = "Made for toast. Used on deserts.",  Radius = 1.25f, Rate = 400, Bag = 1300, Price = 500,  Motor = true },
            new() { Name = "Grandma's Vacuum",     Joke = "She wants it back by Sunday.",      Radius = 1.5f, Rate = 780, Bag = 3100, Price = 2500, Motor = true, Tilt = 10 },
            new() { Name = "Backwards Leafblower", Joke = "Warranty void. Dignity too.",       Radius = 1.85f, Rate = 1450, Bag = 7000, Price = 15000, Motor = true, Lift = 0.22f, Tilt = -4 },
            new() { Name = "Rent-an-Elephant",     Joke = "Paid in peanuts.",                  Radius = 2.25f, Rate = 2700, Bag = 15000, Price = 30000, Need = 0.08,   Motor = true, Lift = 0.2f },
            new() { Name = "Pogo of Doom",         Joke = "Knees not included.",               Radius = 2.75f, Rate = 4800, Bag = 31000, Price = 70000, Need = 0.15, Lift = 0.42f, Tilt = 84, Attack = Attack.Pogo, Reach = 1.2f,
                Does = new[] { "Every landing blows a crater", "Each jump goes higher", "Let go in the air: dive bomb!" }, Hint = "HOLD the mouse button to bounce, higher and higher.  LET GO in the air to dive-bomb!" },
            new() { Name = "Tornado in a Can",     Joke = "Do not shake. Too late.",           Radius = 3.3f, Rate = 8300, Bag = 60000, Price = 120000, Need = 0.2,   Motor = true, Lift = 0.22f },
            new() { Name = "Octo-Vac",             Joke = "Eight hoses, one brain cell.",      Radius = 3.95f, Rate = 14000, Bag = 110000, Price = 300000, Need = 0.5,  Motor = true, Lift = 0.2f },
            new() { Name = "Black Hole Jam",       Joke = "Keep the lid on. Seriously.",       Radius = 4.7f, Rate = 23500, Bag = 200000, Price = 300000, Need = 0.6,  Motor = true, Lift = 0.22f },
            new() { Name = "Hungry Shark",         Joke = "Got lost. Very lost. Very hungry.", Radius = 5.6f, Rate = 39000, Bag = 360000, Price = 800000, Need = 1,  Motor = true, Lift = 0.2f },
            new() { Name = "Hammer of Oops",       Joke = "It squeaks. The desert does not.",  Radius = 6.7f, Rate = 64000, Bag = 640000, Price = 4000000, Need = 2.5, Lift = 0.22f, Tilt = -40, Attack = Attack.Hammer, Reach = 3,
                Does = new[] { "Hold: you become a tornado", "Run around, clear everything", "Let go: one last huge BONK" }, Hint = "HOLD the mouse button to spin and run!  LET GO for the big BONK!" },
            new() { Name = "Tuba of Doom",         Joke = "The neighbours have moved away.",   Radius = 8, Rate = 105000, Bag = 1100000, Price = 6000000, Need = 4, Lift = 0.2f, Attack = Attack.Tuba, Near = 6, Reach = 32,
                Does = new[] { "Blows a wave through the desert", "32 m far, 12 m wide", "Look down and blow: take off!" }, Hint = "HOLD the mouse button and blow!  Look down to launch yourself into the sky." },
            new() { Name = "Portal to Mars",       Joke = "Now it is Mars' problem.",          Radius = 9.7f, Rate = 170000, Bag = 1900000, Price = 10000000, Need = 6, Motor = true, Lift = 0.3f },
            new() { Name = "The Holy Vacuum",      Joke = "On the 8th day, he cleaned.",       Radius = 12.5f, Rate = 300000, Bag = 3300000, Price = 25000000, Need = 15, Motor = true, Lift = 0.22f },
        };

        /// Numbers from here on are finds from the inventory instead of tools.
        public const int FindBase = 100;
        public static readonly ToolInfo Treasure = new() { Name = "Find", Joke = "", Radius = 1, Lift = 0.45f };

        public static string ModelPath(int tier) => tier >= FindBase ? "Fun/Find" + (tier - FindBase) : "Tools/Tool" + tier;

        // Where the sand goes in, per tool, seen from the grip.
        static readonly Vector3[] Mouths =
        {
            new(0, -0.05f, 0.25f), new(0, -0.35f, 0.2f), new(0, -0.13f, 0.73f),
            new(0, -0.22f, 0.77f), new(0, -0.47f, 1.33f), new(0, -0.42f, 1.33f),
            new(0, -0.49f, 1.40f), new(-0.17f, 0.05f, 0.95f), new(0, -0.32f, 1.20f), new(0, -0.38f, 1.28f), new(0, -0.34f, 0.85f),
            new(0, -0.40f, 0.66f), new(0, -0.20f, 1.02f), new(0, -0.20f, 0.95f), new(0, -0.30f, 0.66f), new(0, -0.50f, 1.32f),
        };

        /// Puts the tool model in the worker's hand; returns the nozzle.
        /// On display it hangs around its own middle instead of the grip.
        public static Transform BuildModel(Transform hand, int tier, bool display = false)
        {
            for (int i = hand.childCount - 1; i >= 0; i--) Object.Destroy(hand.GetChild(i).gameObject);
            var g = Kit.Group(hand, "Tool", Vector3.zero);
            if (tier >= FindBase)
            {
                Kit.Model(g, ModelPath(tier), new(0, 0.02f, 0.22f), new(0, 160, 0), 0.75f);
                return Kit.Group(g, "Nozzle", new(0, 0.2f, 0.3f));
            }
            var nozzle = Kit.Group(g, "Nozzle", Mouths[tier]);
            if (tier == 0) return nozzle;
            var model = Kit.Model(g, ModelPath(tier), Vector3.zero);
            g.gameObject.AddComponent<ToolFill>().Build(tier, model);
            if (display)
            {
                var mesh = model.GetComponentInChildren<MeshFilter>();
                g.localPosition = -g.InverseTransformPoint(mesh.transform.TransformPoint(mesh.sharedMesh.bounds.center));
            }
            return nozzle;
        }
    }

    /// The sand you can see inside a tool: it rises in the bucket, piles up on the dustpan,
    /// fills the see-through tank and blows up Grandma's bag.
    public class ToolFill : MonoBehaviour
    {
        int tier;
        Transform sand;
        float shown;

        public void Build(int t, Transform model)
        {
            tier = t;
            if (tier == 1) sand = Kit.Crew(transform, "Heap", Vector3.zero);
            else if (tier == 2) sand = Kit.Crew(transform, "Heap", new(0, -0.115f, 0.47f), new(6, 0, 0));
            else if (tier == 3) sand = Kit.Crew(transform, "Fill3", Vector3.zero);
            else if (tier == 4) sand = Kit.Model(transform, "Tools/Bag4", new(0, -0.035f, 0.42f), new(110, 0, 0));
            else if (tier > 5) sand = model;      // the crazy ones simply swell up
            Show(0, 1);
        }

        public void Show(float full, float dt)
        {
            if (!sand) return;
            shown = Mathf.Lerp(shown, full, Mathf.Clamp01(dt * 10));
            float f = shown;
            sand.gameObject.SetActive(tier >= 4 || f > 0.012f);
            if (tier > 5) { float swell = 1 + f * (0.24f + 0.02f * Mathf.Sin(Time.time * 7)); sand.localScale = new(swell, swell, 1 + f * 0.08f); }
            switch (tier)
            {
                case 1:
                    float r = Mathf.Lerp(0.145f, 0.198f, f);
                    sand.localPosition = new(0, Mathf.Lerp(-0.545f, -0.275f, f), 0);
                    sand.localScale = new(r, 0.03f + 0.11f * f, r);
                    break;
                case 2:
                    float k = Mathf.Pow(f, 0.4f);
                    sand.localScale = new(0.28f * k, 0.02f + 0.23f * f, 0.17f * k);
                    break;
                case 3:
                    // Lies at the bottom of a round tank, so its width follows the circle.
                    float w = Mathf.Sqrt(1 - (1 - f) * (1 - f)) * 0.103f, h = f * 0.103f;
                    sand.localPosition = new(0, -0.197f - 0.103f + h, 0.385f);
                    sand.localScale = new(Mathf.Max(0.01f, w), Mathf.Max(0.005f, h), 1);
                    break;
                case 4:
                    float fat = Mathf.Lerp(0.5f, 1.55f, Mathf.Sqrt(f));
                    sand.localScale = new(fat, 1 + f * 0.12f, fat);
                    break;
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Sahara
{
    public enum Shelf { Tools, Machines, Tuning, Sales, Bags, Boots, Robots, Helpers, Turret }

    public class Item
    {
        public string Name, Joke, Model;
        public string[] Effects;
        public long Price;
        public int Index;               // tool tier, machine number or level inside its shelf
        public Category Category;
        // Helpers are hired once and trained twice: a price and a line of text for every level
        public long[] Prices;
        public string[] Training;
        public int Level;
        /// How much of the desert has to be gone before this is for sale, in percent. Money alone does not buy the end of the game.
        public double Need;
        public double[] Needs;          // the same per level
    }

    public class Category
    {
        public string Name;
        public Shelf Shelf;
        public int Rarity;              // 1-5 for personal tools, 0 for team shelves
        public Color Color;
        public Item[] Items;
        public bool Personal => Shelf == Shelf.Tools;
    }

    /// Everything the upgrade terminal sells, and who owns what.
    /// Tools belong to one player; the rest is bought once and helps the whole team.
    public class Upgrades
    {
        public readonly List<Category> Categories = new();

        // What the team shelves currently add up to
        public float SandPrice { get; private set; } = 1;
        public float BagSize { get; private set; } = 1;
        public float WalkSpeed { get; private set; } = 1;
        public float Jump { get; private set; } = 1;
        public float DriveSpeed { get; private set; } = 1;
        public float TankSize { get; private set; } = 1;
        public float Suction { get; private set; } = 1;
        /// The turret on the buggy, 0 = none yet.
        public int Turret { get; private set; }
        public int Robots { get; private set; }
        public bool NuclearRobots { get; private set; }

        // What every shelf adds up to, level by level
        public static readonly float[] Prices = { 1, 1.5f, 3, 8 }, Bags = { 1, 1.25f, 1.75f, 3 }, Walks = { 1, 1.2f, 1.45f, 1.7f };
        public const float FastDrive = 1.35f, BigTank = 2, MoreSuction = 1.5f;

        readonly SaharaGame game;
        readonly HashSet<Item> team = new();

        public Upgrades(SaharaGame g)
        {
            game = g;
            string[] names = { "COMMON", "RARE", "EPIC", "LEGENDARY", "MYTHIC" };
            Color[] colors = { new(0.62f, 0.64f, 0.72f), new(0.25f, 0.55f, 1f), new(0.68f, 0.32f, 1f), new(1f, 0.62f, 0.12f), new(0.20f, 0.88f, 0.92f) };
            for (int r = 0; r < 5; r++)
            {
                var items = new Item[3];
                for (int i = 0; i < 3; i++)
                {
                    int tier = 1 + r * 3 + i;
                    var t = Tools.All[tier];
                    items[i] = new Item
                    {
                        Name = t.Name, Joke = t.Joke, Price = t.Price, Need = t.Need, Index = tier, Model = Tools.ModelPath(tier),
                        Effects = t.Does != null ? new[] { t.Does[0], t.Does[1], t.Does[2], $"Holds {t.Bag:N0} L of sand" } : new[] { $"Collects {t.Rate:N0} L per second", $"Holds {t.Bag:N0} L of sand", $"Reach {t.Radius:0.0} m" }
                    };
                }
                Add(names[r], Shelf.Tools, colors[r], r + 1, items);
            }

            var cars = new Item[Machine.All.Length];
            for (int i = 0; i < cars.Length; i++)
            {
                var m = Machine.All[i];
                cars[i] = new Item { Name = m.Name, Joke = m.Joke, Price = m.Price, Need = m.Need, Model = m.Path, Effects = m.Selling(i) };
            }
            Add("VEHICLES", Shelf.Machines, new(1f, 0.50f, 0.14f), 0, cars);
            Add("TUNING", Shelf.Tuning, new(0.95f, 0.25f, 0.22f), 0,
                New("Red Button", "Nobody knows who installed it.", 30000, 0.08, "Gear/Turbo", "All vehicles drive 35 % faster"),
                New("Bathtub Tank", "Rubber duck not included.", 350000, 0.6, "Gear/BigTank", "All vehicles hold twice as much"),
                New("More Nozzles", "If one is good, three is louder.", 5000000, 4, "Gear/Nozzles", "All vehicles suck 50 % faster"));
            Add("SAND SALES", Shelf.Sales, new(0.25f, 0.82f, 0.45f), 0,
                New("Luxury Label", "Same sand. Nicer jar.", 1500, 0, "Gear/Jar", "Sand sells for 1.5x the price"),
                New("Hourglass Deal", "They ordered a very big one.", 40000, 0.1, "Gear/Hourglass", "Sand sells for 3x the price"),
                New("Moon Sand Scam", "Technically it is on A moon.", 1000000, 2, "Gear/Moon", "Sand sells for 8x the price"));
            Add("BAGS", Shelf.Bags, new(0.95f, 0.42f, 0.66f), 0,
                New("Duct Tape", "Fixes everything except your life.", 900, 0, "Gear/Tape", "All tools hold 25 % more"),
                New("Pocket Backpack", "Pockets on pockets. Zero style.", 90000, 0.15, "Gear/Pockets", "All tools hold 75 % more"),
                New("Bottomless Bag", "Your lunch is in there somewhere.", 2500000, 2.5, "Gear/MagicBag", "All tools hold 3x as much"));
            Add("BOOTS", Shelf.Boots, new(0.98f, 0.80f, 0.16f), 0,
                New("Burning Flip-Flops", "The sand was hot. Now they are too.", 300, 0, "Gear/FlipFlops", "Everybody walks 20 % faster"),
                New("Forty Espressos", "You can hear colours now.", 30000, 0.05, "Gear/Espresso", "Everybody walks 45 % faster"),
                New("Spring Boots", "Ceilings are a problem again.", 600000, 1, "Gear/SpringBoots", "Everybody jumps three times as high", "Everybody walks 70 % faster"));
            Add("ROBOTS", Shelf.Robots, new(0.35f, 0.75f, 1f), 0,
                New("Bob", "He thinks this is a living room.", 6000, 0, "Gear/Bob", "A robot that cleans and sells by itself", "Earns money while you do nothing"),
                New("Bob's Cousins", "They are also called Bob.", 150000, 0.3, "Gear/Bob", "Two more robots join Bob"),
                New("Nuclear Bobs", "Please do not pet the Bobs.", 7000000, 5, "Gear/NuclearBob", "All robots clean 8x as fast", "They glow. That is normal."));
            Item Helper(string name, string joke, string model, string does, string[] training, double[] needs, params long[] prices) => new() { Needs = needs, Need = needs[0], Name = name, Joke = joke, Model = "Fun/" + model, Effects = new[] { does }, Training = training, Prices = prices, Price = prices[0] };
            Add("HELPERS", Shelf.Helpers, new(0.98f, 0.45f, 0.30f), 0,
                Helper("Grandma Gerda", "She did not ask. She just started.", "Grandma", "Vacuums all by herself", new[] { "2,500 L/s", "12,000 L/s", "50,000 L/s" }, new[] { 0.4, 2, 15 }, 200000, 1800000, 18000000),
                Helper("Sand Express", "Next-day delivery. Maybe.", "Camel", "Carries sand to the belt", new[] { "90,000 L a trip", "300,000 L a trip", "900,000 L a trip" }, new[] { 0.8, 5, 15 }, 500000, 6000000, 25000000),
                Helper("Boomer", "Do not hug him.", "BoomCactus", "Runs his own quarry", new[] { "bang every 30 s", "big bang every 24 s", "HUGE every 18 s" }, new[] { 3.0, 10, 20 }, 5000000, 18000000, 25000000));
            var guns = new Item[Machine.Guns.Length - 1];
            for (int i = 0; i < guns.Length; i++)
            {
                var gun = Machine.Guns[i + 1];
                guns[i] = New(gun.Name, gun.Joke, gun.Price, gun.Need, "Gear/Turret", i == 0 ? $"A turret for {Machine.All[0].Name}" : "Fits on the same turret", "One drives, one sucks", $"Sucks {gun.Rate:N0} L per second", $"Tank {gun.Tank:N0} L, reach {gun.Reach:0} m");
            }
            Add("BUGGY TURRET", Shelf.Turret, new(0.62f, 0.85f, 0.20f), 0, guns);
        }

        public int HelperLevel(int i) => Find(Shelf.Helpers).Items[i].Level;

        static Item New(string name, string joke, long price, double need, string model, params string[] effects) =>
            new() { Name = name, Joke = joke, Price = price, Need = need, Model = model, Effects = effects };

        void Add(string name, Shelf shelf, Color color, int rarity, params Item[] items)
        {
            var c = new Category { Name = name, Shelf = shelf, Color = color, Rarity = rarity, Items = items };
            for (int i = 0; i < items.Length; i++)
            {
                items[i].Category = c;
                if (shelf != Shelf.Tools) items[i].Index = i;
            }
            Categories.Add(c);
        }

        public Category Find(Shelf shelf) => Categories.Find(c => c.Shelf == shelf);

        public bool Owned(Item i) => i.Category.Personal ? game.Player.Owns(i.Index) : team.Contains(i);

        /// Why an item cannot be bought yet, or null. Money is not checked here.
        /// Every shelf goes step by step, and the strong things wait until enough of the desert is gone.
        public string Locked(Item i)
        {
            var before = Before(i);
            if (before != null && !Owned(before) && !(i.Category.Personal && OwnsBetter(i.Index))) return $"Get {before.Name} first";
            if (!Free && game.CleanPercent < i.Need) return $"Clean {i.Need:0.##} % first";
            return null;
        }

        /// Test worlds: no waiting for progress.
        public bool Free;

        public Item Before(Item i)
        {
            var c = i.Category;
            if (c.Shelf == Shelf.Helpers) return null;
            int at = System.Array.IndexOf(c.Items, i);
            if (at > 0) return c.Items[at - 1];
            if (c.Shelf == Shelf.Turret) return Find(Shelf.Machines).Items[Machine.Buggy];
            return c.Personal && c.Rarity > 1 ? Categories[c.Rarity - 2].Items[2] : null;
        }

        /// Older worlds may have gaps in the ladder.
        bool OwnsBetter(int tier)
        {
            for (int t = tier + 1; t < Tools.All.Length; t++) if (game.Player.Owns(t)) return true;
            return false;
        }

        /// buyer: the number of the player, for the shared game.
        public bool Buy(Item i, int buyer = 0)
        {
            var p = game.Player;
            if (Owned(i) || Locked(i) != null || p.Money < i.Price) return false;
            p.AddMoney(-i.Price);
            if (i.Category.Personal) { p.Receive(i.Index); return true; }
            Deliver(i, buyer == game.Net.Me);
            game.Net.Bought(i, buyer);
            return true;
        }

        /// A purchase for the whole team, paid by whoever. mine: only the buyer watches the garage open.
        public void Deliver(Item i, bool mine)
        {
            if (Owned(i)) return;
            if (i.Prices != null) Train(i); else Apply(i, false, mine);
        }

        void Train(Item i)
        {
            i.Level++;
            if (i.Level >= i.Prices.Length) team.Add(i); else { i.Price = i.Prices[i.Level]; i.Need = i.Needs[i.Level]; }
        }

        void Apply(Item i, bool restored, bool mine = true)
        {
            team.Add(i);
            int n = i.Index;
            switch (i.Category.Shelf)
            {
                case Shelf.Machines: game.Base.OpenGarage(n, restored, mine); break;
                case Shelf.Tuning: if (n == 0) DriveSpeed = FastDrive; else if (n == 1) TankSize = BigTank; else Suction = MoreSuction; break;
                case Shelf.Sales: SandPrice = Prices[n + 1]; break;
                case Shelf.Bags: BagSize = Bags[n + 1]; break;
                case Shelf.Boots: WalkSpeed = Walks[n + 1]; if (n == 2) Jump = 1.75f; break;
                case Shelf.Robots: Robots = n == 0 ? 1 : 3; NuclearRobots = n == 2; break;
                case Shelf.Turret: Turret = n + 1; break;
            }
        }

        /// Team purchases by name, for the save file.
        public List<string> TeamNames()
        {
            var names = new List<string>();
            foreach (var c in Categories) foreach (var i in c.Items) if (i.Prices != null) { for (int l = 1; l <= i.Level; l++) names.Add($"{i.Name} {l}"); } else if (team.Contains(i)) names.Add(i.Name);
            return names;
        }

        public void Restore(List<string> names)
        {
            foreach (var c in Categories) foreach (var i in c.Items) 
                if (i.Prices != null) { for (int l = 1; l <= i.Prices.Length && names.Contains($"{i.Name} {l}"); l++) Train(i); }
                else if (!c.Personal && names.Contains(i.Name)) Apply(i, true);
        }

        /// The next tool on the ladder that this player does not have.
        public Item NextTool()
        {
            foreach (var c in Categories)
                if (c.Personal)
                    foreach (var i in c.Items) if (!Owned(i) && !OwnsBetter(i.Index)) return i;
            return null;
        }

        public static string Short(double v) =>
            v >= 1e15 ? $"${v / 1e15:0.##}Q" : v >= 1e12 ? $"${v / 1e12:0.##}T" : v >= 1e9 ? $"${v / 1e9:0.##}B" : v >= 1e6 ? $"${v / 1e6:0.##}M" : v >= 1e4 ? $"${v / 1e3:0.#}K" : $"${v:N0}";
    }
}

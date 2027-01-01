using UnityEngine;

namespace Sahara
{
    /// Put this on one object in an otherwise empty scene; it builds the whole game on Play.
    public class SaharaGame : MonoBehaviour
    {
        public SandField Sand { get; private set; }
        public Basecamp Base { get; private set; }
        public PlayerController Player { get; private set; }
        public Hud Hud { get; private set; }
        public Sfx Sfx { get; private set; }
        public Finds Finds { get; private set; }
        public Upgrades Upgrades { get; private set; }
        public UpgradeMenu Menu { get; private set; }
        public Robots Robots { get; private set; }
        public MainMenu Main { get; private set; }
        public Scenery Scenery { get; private set; }
        public Finale Finale { get; private set; }
        public Mountains Mountains { get; private set; }
        public Helpers Helpers { get; private set; }
        public BirdView Bird { get; private set; }
        public EmoteWheel Wheel { get; private set; }
        public Net Net { get; private set; }
        /// Something other than the player has the keys right now, or had them until this very frame.
        public bool Busy => Menu.Open || Main.Open || Finale.Running || Bird.Running || Base.Casino.Playing
            || Menu.ClosedFrame == Time.frameCount || Main.ClosedFrame == Time.frameCount || Bird.ClosedFrame == Time.frameCount || Base.Casino.ClosedFrame == Time.frameCount;
        /// Tips, finds and rewards keep up with the prices, so they are never worthless.
        public double Worth(double dollars) => dollars * Upgrades.SandPrice * (1 + CleanPercent * 0.4);
        /// Set by the finale preview: this session leaves the save file alone.
        public bool Rehearsal;
        System.Threading.Tasks.Task<bool> saving;
        bool saveFailed;
        public bool Playing { get; private set; }
        public World World { get; private set; }
        public double CleanPercent => World != null && World.Done ? 100 : System.Math.Min(99.99999, Sand.RemovedLitres / Sand.TotalLitres * 100);

        static readonly (double litres, string text)[] bossMessages =
        {
            (60, "BOSS: Great start. Only the rest of Africa left."),
            (600, "BOSS: The camels have filed a noise complaint."),
            (3000, "BOSS: You missed a spot. Behind you. And everywhere else."),
            (20000, "BOSS: Beaches worldwide are asking for our price list."),
            (100000, "BOSS: Who painted the floor down there? Do NOT tell the client."),
            (500000, "BOSS: Someone very, very big just asked who is cleaning in here."),
            // Further on in percent of the whole desert, written as negative numbers
            (-1, "BOSS: One percent! At this rate we finish before the sun burns out."),
            (-5, "BOSS: Those coloured tiles again... modern art, probably."),
            (-10, "BOSS: The satellite people called. They want to know what you are drawing."),
            (-25, "BOSS: A quarter is done. I swear the floor just looked at me."),
            (-50, "BOSS: Half the Sahara! The other half is getting nervous."),
            (-75, "BOSS: The astronauts are laughing. They will not say why."),
            (-90, "BOSS: Almost there. The compass now shows you where sand is left."),
        };
        int nextMessage;
        bool floorAnnounced;
        float nextSave;

        void Awake()
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
            Time.timeScale = 1; AudioListener.pause = false; AudioListener.volume = Options.Volume;
            Terrain.Reset();
            Net = Child<Net>("Multiplayer"); Net.Build(this);
            Sand = Child<SandField>("Sand"); Sand.Build(); Sand.Dug = Net.Dug;
            Upgrades = new Upgrades(this);
            Sfx = Child<Sfx>("Sounds"); Sfx.Build(this);
            Base = Child<Basecamp>("Base");
            Player = Child<PlayerController>("Player");
            Player.gameObject.layer = 2;   // the camera must not bump into its own player
            Player.Init(this, Camera.main);
            Player.Teleport(new Vector3(-5, Sand.Height(-5, -21) + 0.1f, -21), 9, 7);   // first look: the whole base from the desert
            Base.Build(this);
            Finds = Child<Finds>("Finds"); Finds.Build(this);
            Robots = Child<Robots>("Robots"); Robots.Build(this);
            Scenery = Child<Scenery>("Scenery"); Scenery.Build(this);
            Mountains = Child<Mountains>("Mountains"); Mountains.Build(this);
            Helpers = Child<Helpers>("Helpers"); Helpers.Build(this);
            Finale = Child<Finale>("Finale"); Finale.Build(this);
            Hud = Child<Hud>("HUD"); Hud.Build(this, Camera.main);
            Menu = Hud.gameObject.AddComponent<UpgradeMenu>(); Menu.Build(this, Hud);
            Hud.gameObject.AddComponent<Hotbar>().Build(this, Hud, (RectTransform)Hud.transform);
            Bird = Child<BirdView>("Bird view"); Bird.Build(this, Hud);
            Wheel = Child<EmoteWheel>("Emotes"); Wheel.Build(this, Hud);
            Hud.Visible = false;
            Main = Child<MainMenu>("Main menu"); Main.Build(this);
        }

        /// Leaves the main menu. The desert is still untouched at this point, so a saved one is laid over it.
        public void Begin(World w)
        {
            World = w; Upgrades.Free = w.Free;
            if (w.Saved)
            {
                Sand.Import(w.Sand); w.Sand = null; Mountains.Restore(w.Flat); Scenery.Tidy();
                Upgrades.Restore(w.Team);
                Player.Restore(w);
                Base.Museum.Restore(w.Museum);
                Helpers.Restore(w.Stash);
                if (w.Team.Remove("Sticky Ball")) Player.AddMoney(15000000);        // no longer for sale: money back
                if (w.Owed > 0) { Player.AddMoney(w.Owed); w.Owed = 0; }
                if (w.Version > 1) Finds.Restore(w.Finds);       // the first version had a smaller desert with other finds
                Base.Sold = w.Sold;
                for (int i = 0; i < Mathf.Min(Machine.All.Length, w.Tanks.Length); i++) Base.Garaged(i).Load = Mathf.Clamp(w.Tanks[i], 0, Base.Garaged(i).Capacity);
                nextMessage = w.Message; floorAnnounced = w.Floor;
            }
            Player.Dress(Options.Mascot);
            Playing = true; Hud.Visible = true;
            nextSave = Time.unscaledTime + 30;
            Hud.Toast(Net.Guest ? "Welcome to the team! Shared money, own tools." : !w.Saved ? "Task: clean up the Sahara. All of it. Good luck!" : "Welcome back! The sand has been waiting.");
        }

        /// The writing goes on in the background; wait = true returns only when the file is complete.
        public void Save(bool wait = false)
        {
            if (Net.Guest) { Net.SendKit(); nextSave = Time.unscaledTime + 30; return; }        // the host has the save file
            if (!Playing || Rehearsal) return;
            if (saving != null && !saving.IsCompleted) { if (!wait) return; saving.Wait(); }
            nextSave = Time.unscaledTime + 30;
            Collect();
            saving = Worlds.Save(World, Sand.Snapshot()); World.Saved = true;
            if (wait) saving.Wait();
        }

        /// Writes the state of the game into World.
        public void Collect()
        {
            World.Percent = CleanPercent; World.Removed = Sand.RemovedLitres; World.Floor = floorAnnounced; World.Sold = Base.Sold; World.Message = nextMessage;
            World.Team = Upgrades.TeamNames(); World.Finds = Finds.Left();
            World.Museum = Base.Museum.Kinds(); World.Flat = Mountains.Flat(); World.Stash = Helpers.Stash;
            if (World.Tanks.Length < Machine.All.Length) World.Tanks = new float[Machine.All.Length];
            for (int i = 0; i < Machine.All.Length; i++) World.Tanks[i] = Base.Garaged(i).Load;
            Player.Store(World);
        }

        public void BackToMenu()
        {
            Save(true); Net.Close();
            Finale.End(); Bird.End();
            Playing = false; Time.timeScale = 1;
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }

        public void StartFinale()
        {
            World.Done = true;
            Bird.End(); Base.Casino.StandUp();
            Finale.Begin();
        }

        /// Rewards from the world itself. In a shared game everybody sees them happen, but only the host puts them into the till.
        public void Reward(long dollars) { if (!Net.Guest) Player.AddMoney(dollars); }

        void OnApplicationQuit() => Save(true);

        T Child<T>(string label) where T : Component
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }

        void Update()
        {
            if (!Playing) return;
            if (Time.unscaledTime > nextSave) Save();
            if (saving != null && saving.IsCompleted && !saving.Result != saveFailed)
            {
                saveFailed = !saveFailed;
                if (saveFailed) Hud.Toast("SAVING FAILED! Is the disk full?");
            }
            if (!Net.Guest && !World.Done && !Finale.Running && Sand.CleanPixels >= Sand.TotalPixels * Finale.Part)
            {
                Net.Finale();
                StartFinale();
                Save();
                return;
            }
            if (Finale.Running) return;
            if (Sand.FloorFound && !floorAnnounced)
            {
                floorAnnounced = true;
                Sfx.Play("radio", 0.6f);
                Hud.Toast("BOSS: Is that... PAINT down there?! Keep going.");
                return;
            }
            if (nextMessage < bossMessages.Length && (bossMessages[nextMessage].litres > 0 ? Sand.RemovedLitres >= bossMessages[nextMessage].litres : CleanPercent >= -bossMessages[nextMessage].litres))
            {
                Sfx.Play("radio", 0.6f);
                Hud.Toast(bossMessages[nextMessage++].text);
            }
        }
    }
}

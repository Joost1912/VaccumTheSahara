using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace Sahara
{
    /// Everything about one saved desert except the sand itself.
    [Serializable]
    public class World
    {
        public int Version = 1;
        public string Id, Name;
        public long Played;                     // UTC ticks of the last save
        public double Percent, Removed, Sold;
        public bool Floor;
        public long Money;
        public int Tier, Message;
        public float Load;
        public List<int> Tools = new(), Finds = new();
        public List<string> Team = new();
        public float[] Tanks = new float[Machine.All.Length];
        public List<int> Pockets = new(), Museum = new(), Flat = new(), Stash = new();     // finds carried, on display, mountains that went flat; Stash is only in old files (the raccoon's box)
        public List<string> HelperNames = new();        // what the players call their helpers; empty = the name they came with
        public bool Free;                       // a test world: the shop sells everything without progress
        public bool Casino;                     // somebody has found the secret door
        public long Owed;                       // the wheel was still turning when the game was saved
        public bool Done;                       // the finale has been seen
        public List<Guest> Guests = new();      // what friends left here the last time they helped
        public Tally Mine = new();              // what the owner of this world has done
        [NonSerialized] public short[] Sand;    // only right after Worlds.Load
        [NonSerialized] public bool Saved;      // exists as a file
    }

    /// A friend who has played in this world: the tools and pockets are theirs, the money belongs to everybody.
    [Serializable]
    public class Guest
    {
        public string Key, Name;
        public int Tier;
        public float Load;
        public List<int> Tools = new(), Pockets = new();
        public Tally Tally = new();
    }

    /// What one player has done in this world, for the board on TAB. Older worlds start counting at zero.
    [Serializable]
    public class Tally
    {
        public double Dug;                      // litres of sand
        public long Earned;                     // dollars for sand, brought to the conveyor in person
        public long Staked, Won;                // roulette
        public long Luck => Won - Staked;
        public bool Empty => Dug < 1 && Earned == 0 && Staked == 0;

        public void Write(Packet p) { p.Write(Dug); p.Write(Earned); p.Write(Staked); p.Write(Won); }
        /// Comes from another computer, so nothing is taken for granted.
        public static Tally Read(BinaryReader r)
        {
            double dug = r.ReadDouble(); long Sum() => Math.Max(0, Math.Min(PlayerController.MostMoney, r.ReadInt64()));
            if (double.IsNaN(dug) || double.IsInfinity(dug)) throw new InvalidDataException("Strange number");
            return new Tally { Dug = Math.Max(0, Math.Min(1e13, dug)), Earned = Sum(), Staked = Sum(), Won = Sum() };
        }
    }

    /// The save files: one per world, plus the previous version as a safety net.
    public static class Worlds
    {
        public static string Folder => Path.Combine(Application.persistentDataPath, "Worlds");
        static string FileOf(string id) => Path.Combine(Folder, id + ".world");

        /// Newest first. Looks only at the labels; Load checks the sand.
        public static List<World> List()
        {
            var all = new List<World>();
            if (!Directory.Exists(Folder)) return all;
            var ids = new HashSet<string>();
            foreach (var f in Directory.GetFiles(Folder, "*.world*"))
            {
                string id = Path.GetFileName(f).Split('.')[0];
                if (ids.Add(id) && Load(id, false) is World w) all.Add(w);
            }
            all.Sort((a, b) => b.Played.CompareTo(a.Played));
            return all;
        }

        public static World Load(string id, bool unpack = true)
        {
            lock (writing)
                foreach (var path in new[] { FileOf(id), FileOf(id) + ".bak" })
                {
                    if (!File.Exists(path)) continue;
                    try
                    {
                        using var r = new BinaryReader(File.OpenRead(path));
                        var w = JsonUtility.FromJson<World>(r.ReadString());
                        w.Id = id;
                        int size = r.ReadInt32();
                        if (size < 20 || size > r.BaseStream.Length - r.BaseStream.Position) throw new EndOfStreamException("File is cut off");
                        w.Saved = true;
                        if (unpack) w.Sand = SandField.Unpack(r.ReadBytes(size));           // throws if the file is damaged
                        return w;
                    }
                    catch (Exception e) { Debug.LogWarning($"Save file {path} cannot be read: {e.Message}"); }
                }
            return null;
        }

        public static World Fresh(string name) => new() { Id = Guid.NewGuid().ToString("N").Substring(0, 12), Name = name };

        static readonly object writing = new();

        /// Packs and writes on another thread, because the desert is big. The result is false if it failed.
        public static Task<bool> Save(World w, short[] sand)
        {
            w.Played = DateTime.UtcNow.Ticks; w.Version = 2;
            string label = JsonUtility.ToJson(w), folder = Folder, path = FileOf(w.Id), temp = path + ".tmp";
            return Task.Run(() =>
            {
                lock (writing)
                    try
                    {
                        var packed = SandField.Pack(sand);
                        Directory.CreateDirectory(folder);
                        using (var o = new BinaryWriter(File.Create(temp))) { o.Write(label); o.Write(packed.Length); o.Write(packed); }
                        if (File.Exists(path)) File.Replace(temp, path, path + ".bak"); else File.Move(temp, path);
                        return true;
                    }
                    catch (Exception e) { Debug.LogWarning("Saving failed: " + e.Message); return false; }
            });
        }

        public static void Delete(string id)
        {
            foreach (var end in new[] { "", ".bak", ".tmp" }) if (File.Exists(FileOf(id) + end)) File.Delete(FileOf(id) + end);
        }
    }

    /// The player's own choices, remembered between sessions.
    public static class Options
    {
        static float Get(string k, float d) => PlayerPrefs.GetFloat("sahara." + k, d);
        static void Set(string k, float v) { PlayerPrefs.SetFloat("sahara." + k, v); PlayerPrefs.Save(); }

        public static float Mouse { get => Get("mouse", 1); set => Set("mouse", Mathf.Clamp(value, 0.2f, 3)); }
        public static float View { get => Get("view", 70); set => Set("view", Mathf.Clamp(value, 55, 95)); }
        public static float Volume { get => Get("volume", 0.8f); set { Set("volume", Mathf.Clamp01(value)); AudioListener.volume = Volume; } }
        public static float Music { get => Get("music", 0.6f); set => Set("music", Mathf.Clamp01(value)); }
        public static bool Behind { get => Get("behind", 0) > 0.5f; set => Set("behind", value ? 1 : 0); }
        /// The name friends see. Empty: the name of the character.
        public static string Nick { get => PlayerPrefs.GetString("sahara.nick", ""); set { PlayerPrefs.SetString("sahara.nick", value); PlayerPrefs.Save(); } }
        /// A random number by which a host recognises this player again.
        public static string Key
        {
            get
            {
                string k = PlayerPrefs.GetString("sahara.key", "");
                if (k == "") { PlayerPrefs.SetString("sahara.key", k = Guid.NewGuid().ToString("N")); PlayerPrefs.Save(); }
                return k;
            }
        }
        public static int Mascot
        {
            get => Mascots.Find(PlayerPrefs.GetString("sahara.mascot", "blinky"));
            set { PlayerPrefs.SetString("sahara.mascot", Mascots.All[value].Id); PlayerPrefs.Save(); }
        }
    }
}

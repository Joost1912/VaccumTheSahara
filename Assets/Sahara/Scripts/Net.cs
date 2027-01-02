using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using UnityEngine;

namespace Sahara
{
    /// Cleaning the Sahara together. One player hosts: their computer owns the world, the money and the save file, and runs robots and helpers.
    /// Everybody digs on their own computer at once and tells the others what they did. Because the order can differ, the host sends the
    /// true sand of every 8 m block once it has been quiet for a second.
    [DefaultExecutionOrder(-50)]
    public class Net : MonoBehaviour
    {
        public const int Protocol = 5, MostPlayers = 8;
        enum Mode { Off, Joining, Guest, Host }

        /// A guest as the host sees them.
        class Peer
        {
            public Link Link; public int Id; public string Name = ""; public Guest Bag; public Friend Friend; public float Since;
            public long Earned; public double Sold;
            public Task<byte[]> Packing; public bool Ready; public readonly List<byte[]> Held = new();      // what happens while the world is still on its way
            public void Send(byte[] b) { if (Ready) Link.Send(b); else Held.Add(b); }
        }

        SaharaGame game;
        Mode mode;
        bool told;                      // the host has seen the code
        readonly List<Peer> peers = new();
        readonly Dictionary<int, Friend> friends = new();
        readonly List<(float x, float z, float r, float litres)> digs = new();
        float since;                    // when joining began
        Link line;                      // a guest's connection to the host
        long earned; double sold;       // what this guest has brought in since joining
        bool greeted;
        float nextMove, nextDigs, nextBlocks, nextStats, nextCrew, nextKit, nextPing, nextBoard, asked = -99;

        public bool Active => mode is Mode.Guest or Mode.Host;
        public bool Hosting => mode == Mode.Host;
        public bool Guest => mode == Mode.Guest;
        public bool Joining => mode == Mode.Joining;
        /// The number of this player. The host is 0.
        public int Me { get; private set; }
        /// What friends type in. Null while Steam is still thinking.
        public string Code => Hosting ? Steam.Code : null;
        /// For the menu: what went wrong, in German.
        public string Trouble { get; private set; }
        /// Why the last game ended; survives the way back to the menu.
        public static string Farewell;
        public ICollection<Friend> Friends => friends.Values;

        public void Build(SaharaGame g) { game = g; Steam.Up(); }

        /// The name friends see if nobody types one.
        public static string DefaultName { get { string s = Clean(Steam.Name, 16); return s != "" ? s : Mascots.All[Options.Mascot].Name; } }

        /// Names come from other computers: no control characters, no mark-up.
        public static string Clean(string s, int most)
        {
            var b = new System.Text.StringBuilder();
            foreach (char c in s ?? "") if (!char.IsControl(c) && c != '<' && c != '>' && b.Length < most) b.Append(c);
            return b.ToString().Trim();
        }

        string NameOf(int id) => id == Me ? MyName : friends.TryGetValue(id, out var f) ? f.Name : "Somebody";
        // Chosen when the game is opened or joined; they stay the same until the end
        string MyName = ""; int myMascot;
        void Introduce() { myMascot = Options.Mascot; MyName = Clean(Options.Nick, 16); if (MyName == "") MyName = DefaultName; }

        // ---------- opening and joining ----------

        /// Opens the running game for friends.
        public bool Host()
        {
            if (mode != Mode.Off) return Hosting;
            Trouble = null;
            if (!Steam.Up()) { Trouble = NoSteam; return false; }
            if (!Steam.Open()) { Trouble = "Das Spiel konnte nicht geöffnet werden."; return false; }
            told = false;
            mode = Mode.Host; Me = 0; Introduce();
            Application.runInBackground = true;
            game.Sand.Track = game.Sand.TrackAll = true;
            return true;
        }

        const string NoSteam = "Steam läuft nicht. Starte Steam, melde dich an und versuch es nochmal.";

        public void Join(string code)
        {
            code = Steam.Tidy(code);
            if (mode == Mode.Off && code.Length != Steam.CodeLength) { Trouble = $"Der Code hat {Steam.CodeLength} Zeichen."; return; }
            if (Begin()) Steam.Seek(code);
        }

        bool Begin()
        {
            if (mode != Mode.Off) return false;
            Trouble = null;
            if (!Steam.Up()) { Trouble = NoSteam; return false; }
            mode = Mode.Joining; greeted = false; since = Time.unscaledTime; Introduce();
            Application.runInBackground = true;
            return true;
        }

        /// Somebody has accepted an invitation in Steam.
        void Follow()
        {
            if (!Steam.Invitation.IsValid() || Joining) return;
            if (game.Playing) { game.BackToMenu(); return; }        // saves first; the menu comes back here
            if (!game.Main.Open) return;
            var to = Steam.Invitation; Steam.Invitation = default; Farewell = null;
            if (Begin()) Steam.Seek(to);
            game.Main.Show(MainMenu.Page.Multiplayer);
        }

        public void Cancel() { if (Joining) Stop(null); }

        void Stop(string why)
        {
            Steam.Found?.Close(); Steam.Hangup();
            line?.Close(); line = null; mode = Mode.Off; Trouble = why;
        }

        /// The connection is gone in the middle of the game.
        void Lost(string why)
        {
            if (mode == Mode.Joining) { Stop(why); return; }
            Farewell = why; Close();
            game.BackToMenu();
        }

        /// Ends the shared game on this computer.
        public void Close()
        {
            if (Guest) { SendKit(); FlushDigs(); SendEarned(); }
            line?.Close(600); line = null;
            foreach (var p in peers) p.Link.Close(200);
            peers.Clear(); if (Hosting) Steam.Shut();
            mode = Mode.Off;
        }

        // Steam ends right after this, and what a guest carries has to be with the host before
        void OnApplicationQuit() => OnDestroy();
        void OnDestroy() { if (Joining) Stop(null); Close(); }

        // ---------- every frame ----------

        void Update()
        {
            Follow();
            switch (mode)
            {
                case Mode.Off: return;
                case Mode.Joining: Dialing(); break;
                case Mode.Host: Serve(); break;
            }
            if (line != null) Listen();
            if (!Active || !game.Playing) return;
            float now = Time.unscaledTime;
            if (now > nextDigs) { nextDigs = now + 0.05f; FlushDigs(); }
            if (now > nextPing) { nextPing = now + 2; Tell(Packet.Of(Msg.Ping)); }
            if (now > nextMove)
            {
                nextMove = now + 0.055f;
                var p = Packet.Of(Msg.Move); p.Write((byte)Me); game.Player.Describe().Write(p); Tell(p);
                if (game.Player.Ride && game.Player.Ride.Driver == Me) SendMachine(game.Player.Ride);
                if (Guest) SendEarned();
            }
            if (Guest) { if (now > nextKit) { nextKit = now + 1; SendKit(); } return; }
            if (peers.Count == 0) { game.Sand.Touched.Clear(); return; }
            if (now > nextStats) { nextStats = now + 0.25f; SendStats(); }
            if (now > nextBoard) { nextBoard = now + 1; SendBoard(); }
            if (now > nextBlocks) { nextBlocks = now + 0.1f; SendBlocks(); }
            if (now > nextCrew && (game.Robots.Count > 0 || game.Helpers.Anybody)) { nextCrew = now + 0.1f; var p = Packet.Of(Msg.Crew); game.Robots.Write(p); game.Helpers.Write(p); Tell(p); }
        }

        void Dialing()
        {
            if (line == null)
            {
                if (Steam.Trouble != null) { Stop(Steam.Trouble); return; }
                var l = Steam.Found;
                if (l != null && l.Connected) { line = l; Steam.Hangup(); }
                else if ((l != null && l.Dead) || Time.unscaledTime - since > 30) { Stop("Der Host antwortet nicht. Versucht es nochmal, oder macht das Spiel neu auf."); return; }
                else return;
            }
            if (Time.unscaledTime > nextPing && greeted) { nextPing = Time.unscaledTime + 2; line.Send(Packet.Of(Msg.Ping).Done()); }      // a big desert takes a while to arrive
            if (!greeted)
            {
                greeted = true;
                var p = Packet.Of(Msg.Hello); p.Write(Protocol); p.Write(Options.Key); p.Write(MyName); p.Write((byte)myMascot); line.Send(p.Done());
            }
        }

        /// To everybody: the host to all guests, a guest to the host who passes it on.
        void Tell(Packet p, Peer except = null)
        {
            var b = p.Done();
            if (Guest) { line?.Send(b); return; }
            foreach (var x in peers) if (x != except && x.Id > 0) x.Send(b);
        }

        void Pass(byte[] b, Peer from) { foreach (var x in peers) if (x != from && x.Id > 0) x.Send(b); }

        // ---------- the host ----------

        void Serve()
        {
            if (!told && Steam.Code != null) { told = true; game.Hud.Toast($"Your desert is open! Code for friends: {Steam.Code}"); game.Main.Refresh(); }
            if (!told && Steam.NoCode) { told = true; game.Hud.Toast("Steam has no code for you right now. Try again in the ESC menu."); Trouble = "Steam gibt gerade keinen Code heraus. Versuch es gleich nochmal."; Close(); game.Main.Refresh(); return; }
            while (Steam.Arrivals.Count > 0) peers.Add(new Peer { Link = Steam.Arrivals.Dequeue(), Since = Time.unscaledTime });
            for (int i = peers.Count - 1; i >= 0; i--)
            {
                var p = peers[i]; bool gone = false;
                if (p.Packing != null && p.Packing.IsCompleted)
                {
                    if (p.Packing.Status == TaskStatus.RanToCompletion) { p.Link.Send(p.Packing.Result); foreach (var b in p.Held) p.Link.Send(b); p.Held.Clear(); p.Ready = true; }
                    else gone = true;
                    p.Packing = null;
                }
                try { for (int n = 0; n < 2000 && !gone && p.Link.Inbox.TryDequeue(out var b); n++) gone = !FromGuest(p, b); }
                catch (Exception e) { Debug.LogWarning($"{p.Name} sent something strange: {e}"); gone = true; }
                if (gone || p.Link.Dead || p.Link.Silence > 40 || p.Link.Backlog > 128 << 20 || (p.Id == 0 && Time.unscaledTime - p.Since > 10)) Drop(p);
            }
        }

        void Drop(Peer p)
        {
            if (!peers.Remove(p)) return;
            p.Link.Close();
            if (p.Id == 0) return;
            for (int i = 0; i < Machine.All.Length; i++) { var m = game.Base.Garaged(i); if (m.Driver != p.Id) continue; m.Driver = -1; SendMachine(m); }
            // There is only one of each find: what the guest still had in the pockets stays here, in the museum
            foreach (int k in p.Bag.Pockets) if (k >= 0 && k < FindInfo.All.Length) game.Base.Museum.Accept(k, p.Id);
            p.Bag.Pockets = new();
            var q = Packet.Of(Msg.Left); q.Write((byte)p.Id); Tell(q);
            Gone(p.Id);
        }

        bool FromGuest(Peer p, byte[] b)
        {
            using var r = new BinaryReader(new MemoryStream(b));
            var type = (Msg)r.ReadByte();
            if (p.Id == 0) return type == Msg.Hello && Welcome(p, r);
            switch (type)
            {
                case Msg.Move: b[1] = (byte)p.Id; r.ReadByte(); p.Friend.Receive(Look.Read(r)); Pass(b, p); break;
                case Msg.Emote: { b[1] = (byte)p.Id; r.ReadByte(); int e = r.ReadByte(); if (e < EmoteWheel.All.Length) { p.Friend.Emote(e); Pass(b, p); } break; }
                case Msg.Digs: Replay(r); Pass(b, p); break;
                case Msg.Strike: b[1] = (byte)p.Id; Strike(r); Pass(b, p); break;
                case Msg.Money:
                    long e2 = r.ReadInt64(); double s = r.ReadDouble();
                    if (double.IsNaN(s) || double.IsInfinity(s)) return false;
                    game.Player.AddShared(e2 - p.Earned); p.Earned = e2; game.Base.Sold += Math.Max(0, s - p.Sold); p.Sold = s;
                    break;
                case Msg.Kit: p.Bag.Tier = r.ReadByte(); p.Bag.Load = r.Number(); p.Bag.Tools = r.Numbers(); p.Bag.Pockets = r.Numbers(); p.Bag.Tally = Tally.Read(r); break;
                case Msg.Ask: Sell(p, r.ReadByte(), r.ReadByte(), r.ReadByte()); break;
                case Msg.Found: { int id = r.ReadInt16(); if (game.Finds.Remove(id)) TellFound(id, p.Id); break; }
                case Msg.Exhibit: { int k = r.ReadByte(); if (k < FindInfo.All.Length) game.Base.Museum.Accept(k, p.Id); break; }
                case Msg.Machine:
                    {
                        int n = r.ReadByte(); if (n >= Machine.All.Length) return false;
                        var m = game.Base.Garaged(n); int driver = r.ReadSByte();
                        if (m.Driver >= 0 && m.Driver != p.Id) { if (driver >= 0) { var q = Packet.Of(Msg.Eject); q.Write((byte)n); p.Send(q.Done()); SendMachine(m, p); } break; }
                        driver = driver < 0 ? -1 : p.Id; b[2] = (byte)(sbyte)driver;
                        m.Receive(driver, r); Pass(b, p); break;
                    }
                case Msg.Home: { int n = r.ReadByte(); if (n >= Machine.All.Length) return false; var m = game.Base.Garaged(n); if (!m.Busy) { m.SendHome(); SendHome(n, false); } break; }
                case Msg.Fill: { int n = r.ReadByte(); if (n >= Machine.All.Length) return false; Fill(game.Base.Garaged(n), Mathf.Max(0, r.Number())); break; }
                case Msg.Name: { int n = r.ReadByte(); game.Helpers.Name(n, r.ReadString()); Pass(b, p); break; }
                case Msg.Knock: game.World.Casino = true; Pass(b, p); break;
                case Msg.Spin: b[1] = (byte)p.Id; Watch(r); Pass(b, p); break;
                case Msg.Ping: break;
                default: return false;
            }
            return true;
        }

        bool Welcome(Peer p, BinaryReader r)
        {
            bool No(string why) { var q = Packet.Of(Msg.Refused); q.Write(why); p.Link.Send(q.Done()); p.Link.Close(); p.Since = -99; return true; }
            if (p.Since < 0) return true;       // already refused, the answer is still on its way
            if (r.ReadInt32() != Protocol) return No("Ihr habt verschiedene Versionen vom Spiel. Holt euch beide die neueste.");
            string key = Clean(r.ReadString(), 40), name = Clean(r.ReadString(), 16); int mascot = r.ReadByte() % Mascots.All.Length;
            int id = 1; while (peers.Exists(x => x.Id == id)) id++;
            if (id >= MostPlayers) return No("Das Spiel ist voll.");
            if (name == "") name = Mascots.All[mascot].Name;
            // The same computer twice: the second one has a bag of its own
            string plain = key; for (int i = 2; peers.Exists(x => x.Id > 0 && x.Bag.Key == key); i++) key = plain + "#" + i;
            FlushDigs();
            game.Collect();
            p.Bag = game.World.Guests.Find(g => g.Key == key);
            if (p.Bag == null) game.World.Guests.Add(p.Bag = new Guest { Key = key });
            p.Bag.Name = p.Name = name; p.Id = id;

            // Their copy of the world has their own tools and pockets in it
            var w = JsonUtility.FromJson<World>(JsonUtility.ToJson(game.World));
            w.Id = ""; w.Version = 2; w.Guests.Clear(); w.Owed = 0; w.Tier = p.Bag.Tier; w.Load = p.Bag.Load; w.Tools = p.Bag.Tools; w.Pockets = p.Bag.Pockets; w.Mine = p.Bag.Tally ??= new();
            string label = JsonUtility.ToJson(w); var sand = game.Sand.Snapshot();
            p.Packing = Task.Run(() =>
            {
                var packed = SandField.Pack(sand); var q = Packet.Of(Msg.Welcome);
                q.Write((byte)id); q.Write(label); q.Write(packed.Length); q.Write(packed);
                return q.Done();
            });
            byte[] Card(int who, string n, int m, bool news) { var q = Packet.Of(Msg.Joined); q.Write((byte)who); q.Write(n); q.Write((byte)m); q.Write(news); return q.Done(); }
            p.Held.Add(Card(0, MyName, myMascot, false));
            foreach (var x in peers) if (x != p && x.Id > 0) { p.Held.Add(Card(x.Id, x.Name, x.Friend.Mascot, false)); x.Send(Card(id, name, mascot, true)); }
            for (int i = 0; i < Machine.All.Length; i++) p.Held.Add(State(game.Base.Garaged(i)));
            if (game.Mountains.Current >= 0) { var q = Packet.Of(Msg.Peak); q.Write((byte)game.Mountains.Current); p.Held.Add(q.Done()); }
            p.Friend = Meet(id, name, mascot, true);
            return true;
        }

        void Sell(Peer p, int shelf, int item, int level)
        {
            var u = game.Upgrades;
            if (shelf >= u.Categories.Count || item >= u.Categories[shelf].Items.Length) return;
            var i = u.Categories[shelf].Items[item];
            void No(string why) { var q = Packet.Of(Msg.Denied); q.Write(why); p.Send(q.Done()); }
            if (game.Player.Money < i.Price) { No("Somebody was faster. Not enough money left"); return; }
            if (i.Category.Personal)
            {
                if (p.Bag.Tools.Contains(i.Index)) return;
                if (!u.Free && game.CleanPercent < i.Need) { No($"Clean {i.Need:0.##} % first"); return; }
                game.Player.AddMoney(-i.Price); p.Bag.Tools.Add(i.Index);
                var q = Packet.Of(Msg.Grant); q.Write((byte)shelf); q.Write((byte)item); p.Send(q.Done());
            }
            else
            {
                if (u.Locked(i) is string why) { No(why); return; }
                if (i.Level != level || !u.Buy(i, p.Id)) { No("Somebody was faster"); return; }
                Toast($"{p.Name.ToUpperInvariant()} bought {i.Name}!");
            }
            SendStats();
        }

        void SendStats()
        {
            foreach (var p in peers)
            {
                if (p.Id == 0) continue;
                var q = Packet.Of(Msg.Stats); q.Write(game.Player.Money); q.Write(p.Earned); q.Write(game.Sand.RemovedLitres); q.Write(game.Base.Sold); q.Write(game.Player.TeamRate); p.Send(q.Done());
            }
        }

        // ---------- who has done what ----------

        /// One line of the board on TAB. Id -1: played here once, but is not here now.
        public readonly struct Score
        {
            public readonly int Id; public readonly string Name; public readonly Tally Tally;
            public Score(int id, string name, Tally tally) { Id = id; Name = name; Tally = tally; }
        }
        readonly List<Score> board = new();      // a guest's copy of what the host has counted

        public List<Score> Scores()
        {
            if (Guest) return board;
            board.Clear();
            if (!Active) Introduce();
            board.Add(new(0, MyName, game.World.Mine));
            foreach (var g in game.World.Guests)
            {
                var p = peers.Find(x => x.Id > 0 && x.Bag == g);
                if (p != null || (g.Tally != null && !g.Tally.Empty)) board.Add(new(p?.Id ?? -1, p?.Name ?? g.Name, g.Tally ??= new()));
            }
            return board;
        }

        void SendBoard()
        {
            var all = Scores(); all.Sort((a, b) => (b.Id >= 0).CompareTo(a.Id >= 0));
            var p = Packet.Of(Msg.Board); int n = Mathf.Min(all.Count, 24); p.Write((byte)n);
            for (int i = 0; i < n; i++) { p.Write((sbyte)all[i].Id); p.Write(all[i].Name ?? ""); all[i].Tally.Write(p); }
            Tell(p);
        }

        readonly List<int> quiet = new();
        void SendBlocks()
        {
            quiet.Clear();
            foreach (var (block, when) in game.Sand.Touched) if (Time.unscaledTime - when > 1) { quiet.Add(block); if (quiet.Count >= 64) break; }
            if (quiet.Count == 0) return;
            var p = Packet.Of(Msg.Block); p.Write((byte)quiet.Count);
            using var raw = new MemoryStream(); using var w = new BinaryWriter(raw);
            foreach (int b in quiet) { game.Sand.Touched.Remove(b); w.Write((ushort)b); game.Sand.WriteBlock(b, w); }
            w.Flush();
            using var packed = new MemoryStream();
            using (var zip = new DeflateStream(packed, System.IO.Compression.CompressionLevel.Fastest, true)) zip.Write(raw.GetBuffer(), 0, (int)raw.Length);
            p.Write(packed.ToArray()); Tell(p);
        }

        // ---------- a guest ----------

        void Listen()
        {
            try { for (int n = 0; n < 4000 && line != null && line.Inbox.TryDequeue(out var b); n++) FromHost(b); }
            catch (Exception e) { Debug.LogWarning("From the host: " + e); Lost("Die Verbindung zum Host ist durcheinandergeraten."); return; }
            if (line != null && line.Dead && line.Inbox.IsEmpty) Lost(Guest ? "Der Host ist weg. Seine Wüste hat er gespeichert." : "Die Verbindung wurde abgebrochen.");
            else if (line != null && line.Silence > 40) Lost("Der Host antwortet nicht mehr.");
        }

        void FromHost(byte[] b)
        {
            using var r = new BinaryReader(new MemoryStream(b));
            var type = (Msg)r.ReadByte();
            if (Joining)
            {
                if (type == Msg.Refused) Stop(Clean(r.ReadString(), 120));
                else if (type == Msg.Welcome) Enter(r);
                return;
            }
            switch (type)
            {
                case Msg.Joined: { int id = r.ReadByte(); string name = Clean(r.ReadString(), 16); int mascot = r.ReadByte() % Mascots.All.Length; Meet(id, name, mascot, r.ReadBoolean()); break; }
                case Msg.Left: Gone(r.ReadByte()); break;
                case Msg.Move: { if (friends.TryGetValue(r.ReadByte(), out var f)) f.Receive(Look.Read(r)); break; }
                case Msg.Emote: { if (friends.TryGetValue(r.ReadByte(), out var f)) { int e = r.ReadByte(); if (e < EmoteWheel.All.Length) f.Emote(e); } break; }
                case Msg.Digs: Replay(r); break;
                case Msg.Strike: Strike(r); break;
                case Msg.Block:
                    {
                        int n = r.ReadByte();
                        using var open = new BinaryReader(new DeflateStream(r.BaseStream, CompressionMode.Decompress));
                        for (int i = 0; i < n; i++) game.Sand.ReadBlock(open.ReadUInt16(), open);
                        break;
                    }
                case Msg.Stats:
                    {
                        long money = r.ReadInt64(), mine = r.ReadInt64(); game.Player.SetShared(money + earned - mine);
                        game.Sand.SetRemoved(r.ReadDouble()); game.Base.Sold = r.ReadDouble(); game.Player.TeamRate = r.ReadDouble(); break;
                    }
                case Msg.Bought: { var i = ItemAt(r); int who = r.ReadByte(); game.Upgrades.Deliver(i, who == Me); if (who == Me) { asked = -99; game.Menu.Done(i); } else Toast($"{NameOf(who).ToUpperInvariant()} bought {i.Name}!"); break; }
                case Msg.Grant: { var i = ItemAt(r); game.Player.Receive(i.Index); game.Menu.Done(i); asked = -99; SendKit(); break; }
                case Msg.Denied: asked = -99; game.Menu.Refused(Clean(r.ReadString(), 80)); break;
                case Msg.Found: { int id = r.ReadInt16(); game.Finds.Gone(id, r.ReadByte() == Me); break; }
                case Msg.Exhibit: { int k = r.ReadByte(); game.Base.Museum.Show(k, r.ReadByte()); break; }
                case Msg.Peak: game.Mountains.Queue(r.ReadByte()); break;
                case Msg.Machine: { var m = game.Base.Garaged(r.ReadByte()); int driver = r.ReadSByte(); if (driver != Me) { if (game.Player.Drives(m) && driver >= 0) Throw(m, driver); if (!game.Player.Drives(m)) m.Receive(driver, r); } break; }
                case Msg.Home: { var m = game.Base.Garaged(r.ReadByte()); if (r.ReadBoolean()) m.GoHome(); else m.SendHome(); break; }
                case Msg.Eject: { var m = game.Base.Garaged(r.ReadByte()); if (game.Player.Drives(m)) Throw(m, 0); break; }
                case Msg.Crew: game.Robots.Read(r); game.Helpers.Read(r); break;
                case Msg.Throw: game.Helpers.Toss(r.Vector(), r.Vector(), r.ReadByte()); break;
                case Msg.Fill: Fill(game.Base.Garaged(r.ReadByte()), Mathf.Max(0, r.Number())); break;
                case Msg.Name: { int n = r.ReadByte(); game.Helpers.Name(n, r.ReadString()); break; }
                case Msg.Knock: game.World.Casino = true; break;
                case Msg.Spin: Watch(r); break;
                case Msg.Finale: game.StartFinale(); break;
                case Msg.Board:
                    board.Clear();
                    for (int n = r.ReadByte(); n > 0; n--) { int id = r.ReadSByte(); string name = Clean(r.ReadString(), 16); var t = Tally.Read(r); board.Add(new(id, name, id == Me ? game.World.Mine : t)); }
                    break;
            }
        }

        Item ItemAt(BinaryReader r) { int c = r.ReadByte(); return game.Upgrades.Categories[c].Items[r.ReadByte()]; }

        void Throw(Machine m, int driver) { m.Driver = driver; game.Player.Leave(true); game.Hud.Toast("Too slow! Somebody else is already sitting in there."); }

        void Enter(BinaryReader r)
        {
            Me = r.ReadByte();
            var w = JsonUtility.FromJson<World>(r.ReadString());
            int n = r.ReadInt32(); w.Sand = SandField.Unpack(r.ReadBytes(n)); w.Saved = true;
            mode = Mode.Guest; earned = 0; sold = 0;
            game.Sand.Track = true;
            game.Rehearsal = true;          // never write the host's world to this disk, not even after the connection is gone
            game.Main.Enter(w);
        }

        void SendEarned()
        {
            if (!Guest || (earned == sentEarned && sold == sentSold)) return;
            sentEarned = earned; sentSold = sold;
            var p = Packet.Of(Msg.Money); p.Write(earned); p.Write(sold); Tell(p);
        }
        long sentEarned; double sentSold;

        public void SendKit()
        {
            if (!Guest || !game.Playing) return;
            var w = new World(); game.Player.Store(w);
            var p = Packet.Of(Msg.Kit); p.Write((byte)w.Tier); p.Write(w.Load); p.Write(w.Tools); p.Write(w.Pockets); game.World.Mine.Write(p); Tell(p);
        }

        // ---------- both ----------

        Friend Meet(int id, string name, int mascot, bool news)
        {
            Gone(id, false);
            var f = new GameObject("Friend " + id).AddComponent<Friend>(); f.transform.SetParent(transform, false);
            f.Build(game, id, name, mascot); friends[id] = f;
            if (news) { Toast($"{name.ToUpperInvariant()} is here to help!"); game.Sfx.Play("whistle", 0.5f); }
            return f;
        }

        void Gone(int id, bool news = true)
        {
            if (!friends.Remove(id, out var f)) return;
            if (news) Toast($"{f.Name.ToUpperInvariant()} has left the desert.");
            f.gameObject.SetActive(false); Destroy(f.gameObject);
        }

        void Toast(string s) => game.Hud.Toast(s);

        void Replay(BinaryReader r)
        {
            for (int n = r.ReadUInt16(); n > 0; n--)
            {
                float x = r.Number(), z = r.Number(), radius = r.Number(), litres = r.Number();
                if (radius <= 0 || radius > 20) throw new InvalidDataException("Strange hole");
                game.Sand.Replay(new(x, 0, z), radius, litres);
            }
        }

        /// The show of somebody else's attack. The holes come separately, as digs.
        void Strike(BinaryReader r)
        {
            int who = r.ReadByte(); var kind = (Attack)r.ReadByte(); Vector3 from = r.Vector(), to = r.Vector(); float power = r.Number();
            if (friends.TryGetValue(who, out var f) && f.isActiveAndEnabled) f.Body.Slam();
            game.Attacks.Watch(kind, from, to, power);
        }

        void Watch(BinaryReader r)
        {
            int who = r.ReadByte(), pocket = r.ReadByte(), field = r.ReadByte(); long stake = r.ReadInt64();
            if (pocket < Casino.Order.Length && field < 3 && stake > 0) game.Base.Casino.Watch(NameOf(who), pocket, (Casino.Field)field, stake);
        }

        // ---------- what the game reports ----------

        /// This computer has dug. Digs at nearly the same place are put together.
        public void Dug(Vector3 at, float radius, float litres)
        {
            if (!Active || (Hosting && peers.Count == 0)) return;
            for (int i = digs.Count - 1; i >= 0 && i >= digs.Count - 8; i--)
            {
                var d = digs[i]; float dx = d.x - at.x, dz = d.z - at.z;
                if (d.r != radius || dx * dx + dz * dz > radius * radius * 0.01f) continue;
                d.litres += litres; digs[i] = d; return;
            }
            digs.Add((at.x, at.z, radius, litres));
            if (digs.Count >= 1000) FlushDigs();
        }

        void FlushDigs()
        {
            if (digs.Count == 0) return;
            var p = Packet.Of(Msg.Digs); p.Write((ushort)digs.Count);
            foreach (var d in digs) { p.Write(d.x); p.Write(d.z); p.Write(d.r); p.Write(d.litres); }
            digs.Clear(); Tell(p);
        }

        public void Earned(long amount) { if (Guest) earned += amount; }
        public void Sold(float litres) { if (Guest) sold += litres; }
        public void Strike(Attack kind, Vector3 from, Vector3 to, float power) { if (!Active) return; var p = Packet.Of(Msg.Strike); p.Write((byte)Me); p.Write((byte)kind); p.Write(from); p.Write(to); p.Write(power); Tell(p); }
        public void Emote(int which) { if (!Active) return; var p = Packet.Of(Msg.Emote); p.Write((byte)Me); p.Write((byte)which); Tell(p); }

        /// A guest wants to buy something. False while the last answer is still missing.
        public bool Ask(Item i)
        {
            if (Time.unscaledTime - asked < 3) return false;
            asked = Time.unscaledTime;
            var p = Packet.Of(Msg.Ask); WriteItem(p, i); p.Write((byte)i.Level); SendEarned(); Tell(p);
            return true;
        }
        void WriteItem(Packet p, Item i) { p.Write((byte)game.Upgrades.Categories.IndexOf(i.Category)); p.Write((byte)Array.IndexOf(i.Category.Items, i)); }
        public void Bought(Item i, int buyer) { if (!Hosting) return; var p = Packet.Of(Msg.Bought); WriteItem(p, i); p.Write((byte)buyer); Tell(p); }

        public void AskFind(int id) { var p = Packet.Of(Msg.Found); p.Write((short)id); Tell(p); }
        public void TellFound(int id, int who) { if (!Hosting) return; var p = Packet.Of(Msg.Found); p.Write((short)id); p.Write((byte)who); Tell(p); }
        public void AskExhibit(int kind) { var p = Packet.Of(Msg.Exhibit); p.Write((byte)kind); Tell(p); SendKit(); }
        public void TellExhibit(int kind, int who) { if (!Hosting) return; var p = Packet.Of(Msg.Exhibit); p.Write((byte)kind); p.Write((byte)who); Tell(p); }
        public void Peak(int i) { if (!Hosting) return; var p = Packet.Of(Msg.Peak); p.Write((byte)i); Tell(p); }

        byte[] State(Machine m) { var p = Packet.Of(Msg.Machine); p.Write((byte)m.Index); p.Write((sbyte)m.Driver); m.Write(p); return p.Done(); }
        public void SendMachine(Machine m) { if (!Active) return; var b = State(m); if (Guest) line?.Send(b); else Pass(b, null); }
        void SendMachine(Machine m, Peer to) => to.Send(State(m));
        public void SendHome(int i, bool bored) { if (!Active) return; var p = Packet.Of(Msg.Home); p.Write((byte)i); p.Write(bored); Tell(p); }

        public void Throw(Vector3 from, Vector3 to, int level) { if (!Hosting) return; var p = Packet.Of(Msg.Throw); p.Write(from); p.Write(to); p.Write((byte)level); Tell(p); }
        /// Somebody has given one of the helpers a new name.
        public void Rename(int i, string name) { if (!Active) return; var p = Packet.Of(Msg.Name); p.Write((byte)i); p.Write(Clean(name, Helpers.LongestName)); Tell(p); }

        /// Sand for the truck. Its load belongs to whoever drives it, and to the host while nobody does.
        public void Fill(Machine m, float litres)
        {
            if (m.Driver == Me || (!Guest && m.Driver < 0)) { m.Load = Mathf.Min(m.Capacity, m.Load + litres); SendMachine(m); return; }
            var p = Packet.Of(Msg.Fill); p.Write((byte)m.Index); p.Write(litres);
            if (Guest) { m.Load = Mathf.Min(m.Capacity, m.Load + litres); line?.Send(p.Done()); }
            else peers.Find(x => x.Id == m.Driver)?.Send(p.Done());
        }

        public void Knock() { if (Active) Tell(Packet.Of(Msg.Knock)); }
        public void Spin(int pocket, Casino.Field f, long stake) { if (!Active) return; var p = Packet.Of(Msg.Spin); p.Write((byte)Me); p.Write((byte)pocket); p.Write((byte)f); p.Write(stake); Tell(p); }
        public void Finale() { if (Hosting) Tell(Packet.Of(Msg.Finale)); }
    }
}

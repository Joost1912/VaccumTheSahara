using System;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;

namespace Sahara
{
    /// Everything that talks to Steam: the code of a game, invitations, and the connections between players. Steam finds the way through
    /// routers by itself, or passes the data on, so nobody needs an address. A game with a code is a Steam lobby that carries the code.
    [DefaultExecutionOrder(-100)]
    public class Steam : MonoBehaviour
    {
        /// 480 is Valve's test app "Spacewar". Put the number of our own app here once there is one.
        public const uint App = 480;
        public const int CodeLength = 6;
        const string Letters = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";       // without 0 O 1 I L, they look alike
        const int TestPort = 47777;
        /// Only for the test: everybody sits on one computer with one Steam account, and that cannot call itself.
        public static bool Loopback;

        static Steam me;
        static bool over;
        static readonly Dictionary<uint, Link> wires = new();
        readonly List<Link> all = new();

        public static bool Ready => me != null && !over;
        public static string Name => Ready ? SteamFriends.GetPersonaName() : "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { me = null; over = false; wires.Clear(); Arrivals.Clear(); Code = Trouble = null; Found = null; Invitation = default; door = default; lobby = target = default; }

        /// Starts Steam if it is there. Can be called again and again, in case somebody starts it later.
        public static bool Up()
        {
            if (Ready) return true;
            if (over || Application.isBatchMode && !Loopback) return false;      // without a window only for the test
            try
            {
                if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SteamAppId")))      // not started by Steam
                { Environment.SetEnvironmentVariable("SteamAppId", App.ToString()); Environment.SetEnvironmentVariable("SteamGameId", App.ToString()); }
                if (SteamAPI.InitEx(out string why) != ESteamAPIInitResult.k_ESteamAPIInitResult_OK) { Debug.Log("No Steam: " + why); return false; }
            }
            catch (Exception e) when (e is DllNotFoundException or BadImageFormatException or InvalidOperationException) { Debug.Log("No Steam: " + e.Message); return false; }
            var o = new GameObject("Steam"); DontDestroyOnLoad(o); me = o.AddComponent<Steam>();
            me.Listen();
            return true;
        }

        Callback<SteamNetConnectionStatusChangedCallback_t> onWire;
        Callback<GameLobbyJoinRequested_t> onInvite;
        Callback<LobbyDataUpdate_t> onData;
        Callback<SteamServersConnected_t> onOnline;
        CallResult<LobbyCreated_t> onCreated;
        CallResult<LobbyMatchList_t> onList;

        void Listen()
        {
            onWire = Callback<SteamNetConnectionStatusChangedCallback_t>.Create(Changed);
            onInvite = Callback<GameLobbyJoinRequested_t>.Create(r => Invitation = r.m_steamIDLobby);
            onData = Callback<LobbyDataUpdate_t>.Create(r => { if (target.IsValid() && r.m_ulSteamIDLobby == target.m_SteamID) { target = default; if (r.m_bSuccess != 0) Call(new CSteamID(r.m_ulSteamIDLobby)); else Trouble = Gone; } });
            // After a break in the line the lobby is lost. The same code comes back with a new one.
            onOnline = Callback<SteamServersConnected_t>.Create(_ => { if (door != HSteamListenSocket.Invalid) Register(); });
            onCreated = CallResult<LobbyCreated_t>.Create(Created);
            onList = CallResult<LobbyMatchList_t>.Create(Listed);
            SteamNetworkingUtils.InitRelayNetworkAccess();
            Application.quitting += Down;
            // Steam starts the game like this when somebody accepts an invitation
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "+connect_lobby");
            if (i >= 0 && i + 1 < a.Length && ulong.TryParse(a[i + 1], out ulong id)) Invitation = new CSteamID(id);
        }

        static void Down()
        {
            if (!Ready) return;
            Shut(); Hangup();
            Application.quitting -= Down; over = true;
            SteamAPI.Shutdown();
        }

        void Update()
        {
            if (!Ready) return;
            SteamAPI.RunCallbacks();
            all.Clear(); all.AddRange(wires.Values);
            foreach (var l in all) l.Receive();
        }

        void LateUpdate()
        {
            if (!Ready) return;
            all.Clear(); all.AddRange(wires.Values);
            foreach (var l in all) l.Flush();
        }

        public static void Forget(HSteamNetConnection c) => wires.Remove(c.m_HSteamNetConnection);

        static SteamNetworkingConfigValue_t[] Settings()
        {
            static SteamNetworkingConfigValue_t Set(ESteamNetworkingConfigValue what, int to) => new()
            { m_eValue = what, m_eDataType = ESteamNetworkingConfigDataType.k_ESteamNetworkingConfig_Int32, m_val = new() { m_int32 = to } };
            var l = new List<SteamNetworkingConfigValue_t>
            {
                // While a guest builds the desert nobody reads for a few seconds
                Set(ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_RecvBufferSize, 8 << 20),
                Set(ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_RecvBufferMessages, 20000),
            };
            if (Loopback) l.Add(Set(ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_IP_AllowWithoutAuth, 1));
            return l.ToArray();
        }

        static SteamNetworkingIPAddr Here() { var a = new SteamNetworkingIPAddr(); a.Clear(); a.SetIPv4(0x7f000001, TestPort); return a; }

        void Changed(SteamNetConnectionStatusChangedCallback_t s)
        {
            var c = s.m_hConn; wires.TryGetValue(c.m_HSteamNetConnection, out var link);
            bool guest = s.m_info.m_hListenSocket != HSteamListenSocket.Invalid;
            switch (s.m_info.m_eState)
            {
                case ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_Connecting:
                    if (!guest || link != null) break;
                    if (s.m_info.m_hListenSocket != door || wires.Count >= Net.MostPlayers * 2 || SteamNetworkingSockets.AcceptConnection(c) != EResult.k_EResultOK) { SteamNetworkingSockets.CloseConnection(c, 0, "", false); break; }
                    wires[c.m_HSteamNetConnection] = new Link(c, 1 << 18);
                    break;
                case ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_Connected:
                    if (link == null || link.Connected) break;
                    link.Open(); if (guest) Arrivals.Enqueue(link);
                    break;
                case ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_ClosedByPeer:
                case ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_ProblemDetectedLocally:
                    if (link != null) link.End(); else SteamNetworkingSockets.CloseConnection(c, 0, "", false);
                    break;
            }
        }

        // ---------- an own game ----------

        static HSteamListenSocket door;
        static CSteamID lobby;
        static string wanted;

        /// What friends type in. Null while Steam is still thinking.
        public static string Code { get; private set; }
        /// Steam could not hand out a code.
        public static bool NoCode { get; private set; }
        public static readonly Queue<Link> Arrivals = new();

        public static bool Open()
        {
            if (!Up()) return false;
            Shut();
            var set = Settings(); var here = Here();
            door = Loopback ? SteamNetworkingSockets.CreateListenSocketIP(ref here, set.Length, set) : SteamNetworkingSockets.CreateListenSocketP2P(0, set.Length, set);
            if (door == HSteamListenSocket.Invalid) return false;
            var b = new char[CodeLength]; for (int i = 0; i < b.Length; i++) b[i] = Letters[UnityEngine.Random.Range(0, Letters.Length)];
            wanted = new string(b);
            Register();
            return true;
        }

        static void Register()
        {
            if (lobby.IsValid()) SteamMatchmaking.LeaveLobby(lobby);
            lobby = default; NoCode = false;
            me.onCreated.Set(SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, Net.MostPlayers));
        }

        void Created(LobbyCreated_t r, bool failed)
        {
            bool good = !failed && r.m_eResult == EResult.k_EResultOK; var id = new CSteamID(r.m_ulSteamIDLobby);
            if (door == HSteamListenSocket.Invalid) { if (good) SteamMatchmaking.LeaveLobby(id); return; }      // closed again in the meantime
            if (!good) { Debug.LogWarning("No lobby: " + r.m_eResult); NoCode = true; return; }
            lobby = id;
            SteamMatchmaking.SetLobbyData(id, "sahara", Net.Protocol.ToString());
            SteamMatchmaking.SetLobbyData(id, "host", SteamUser.GetSteamID().m_SteamID.ToString());
            SteamMatchmaking.SetLobbyData(id, "code", wanted);
            Code = wanted;
        }

        public static void Shut()
        {
            Code = null; NoCode = false; Arrivals.Clear();
            if (!Ready) return;
            me.onCreated.Cancel();
            if (lobby.IsValid()) SteamMatchmaking.LeaveLobby(lobby); lobby = default;
            if (door != HSteamListenSocket.Invalid) SteamNetworkingSockets.CloseListenSocket(door); door = HSteamListenSocket.Invalid;
        }

        /// Steam's own window over the game. It only exists if the game was started from Steam.
        public static bool CanInvite => Ready && lobby.IsValid() && SteamUtils.IsOverlayEnabled();
        public static void Invite() { if (CanInvite) SteamFriends.ActivateGameOverlayInviteDialog(lobby); }

        // ---------- somebody else's game ----------

        const string Gone = "Dieses Spiel gibt es nicht mehr.";
        static CSteamID target;
        /// An accepted invitation that nobody has followed yet.
        public static CSteamID Invitation;
        /// The way to the host, once the game is found.
        public static Link Found { get; private set; }
        public static string Trouble { get; private set; }

        public static string Tidy(string code) => (code ?? "").Trim().ToUpperInvariant();

        public static void Seek(string code)
        {
            Hangup();
            SteamMatchmaking.AddRequestLobbyListStringFilter("code", Tidy(code), ELobbyComparison.k_ELobbyComparisonEqual);
            SteamMatchmaking.AddRequestLobbyListStringFilter("sahara", "", ELobbyComparison.k_ELobbyComparisonNotEqual);
            SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterWorldwide);
            SteamMatchmaking.AddRequestLobbyListResultCountFilter(1);
            me.onList.Set(SteamMatchmaking.RequestLobbyList());
        }

        public static void Seek(CSteamID invited)
        {
            Hangup();
            target = invited;
            if (!SteamMatchmaking.RequestLobbyData(invited)) { target = default; Trouble = Gone; }
        }

        void Listed(LobbyMatchList_t r, bool failed)
        {
            if (failed) Trouble = "Steam antwortet gerade nicht. Versuch es gleich nochmal.";
            else if (r.m_nLobbiesMatching == 0) Trouble = "Diesen Code gibt es nicht. Ist das Spiel noch offen?";
            else Call(SteamMatchmaking.GetLobbyByIndex(0));
        }

        static void Call(CSteamID id)
        {
            string version = SteamMatchmaking.GetLobbyData(id, "sahara");
            if (version == "" || !ulong.TryParse(SteamMatchmaking.GetLobbyData(id, "host"), out ulong host)) { Trouble = Gone; return; }
            if (version != Net.Protocol.ToString()) { Trouble = "Ihr habt verschiedene Versionen vom Spiel. Holt euch beide die neueste."; return; }
            var who = new SteamNetworkingIdentity(); who.SetSteamID(new CSteamID(host)); var set = Settings(); var here = Here();
            if (!Loopback && host == SteamUser.GetSteamID().m_SteamID) { Trouble = "Das ist dein eigenes Spiel. Deine Freunde brauchen einen eigenen Steam-Account."; return; }
            var c = Loopback ? SteamNetworkingSockets.ConnectByIPAddress(ref here, set.Length, set) : SteamNetworkingSockets.ConnectP2P(ref who, 0, set.Length, set);
            if (c == HSteamNetConnection.Invalid) { Trouble = "Steam findet keinen Weg zum Host."; return; }
            wires[c.m_HSteamNetConnection] = Found = new Link(c, 96 << 20);
        }

        /// Stops looking. A connection that has been handed over stays.
        public static void Hangup()
        {
            Trouble = null; target = default; Found = null;
            if (Ready) me.onList.Cancel();
        }
    }
}

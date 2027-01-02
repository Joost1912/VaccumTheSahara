using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Steamworks;
using UnityEngine;

namespace Sahara
{
    /// What the computers tell each other. The order is part of the protocol: after a change raise Net.Protocol.
    public enum Msg : byte
    {
        Hello, Refused, Welcome, Joined, Left, Ping, Kit, Move, Emote, Digs, Block, Stats, Money, Ask, Bought, Grant, Denied, Found, Exhibit, Peak,
        Machine, Home, Eject, Crew, Throw, Fill, Name, Knock, Spin, Finale, Strike, Board
    }

    /// One message on its way out.
    public class Packet : BinaryWriter
    {
        readonly MemoryStream bytes;
        Packet(MemoryStream m) : base(m) => bytes = m;
        public static Packet Of(Msg type) { var p = new Packet(new MemoryStream(64)); p.Write((byte)type); return p; }
        public void Write(Vector3 v) { Write(v.x); Write(v.y); Write(v.z); }
        public void Write(List<int> l) { Write((byte)Math.Min(255, l.Count)); for (int i = 0; i < l.Count && i < 255; i++) Write((short)l[i]); }
        public byte[] Done() { Flush(); return bytes.ToArray(); }
    }

    public static class PacketReading
    {
        /// Other computers can send anything. Numbers that are none end the connection.
        public static float Number(this BinaryReader r)
        {
            float f = r.ReadSingle();
            if (float.IsNaN(f) || Mathf.Abs(f) > 1e7f) throw new InvalidDataException("Strange number");
            return f;
        }
        public static Vector3 Vector(this BinaryReader r) => new(r.Number(), r.Number(), r.Number());
        public static List<int> Numbers(this BinaryReader r) { var l = new List<int>(); for (int n = r.ReadByte(); n > 0; n--) l.Add(r.ReadInt16()); return l; }
    }

    /// One connection through Steam. Steam takes at most 512 KB at a time, so big messages travel in pieces: the first byte of a piece
    /// says whether more follow. Steam calls Receive and Flush every frame.
    public class Link
    {
        const int Piece = 32 * 1024;
        static readonly IntPtr buffer = Marshal.AllocHGlobal(Piece + 1);
        static readonly IntPtr[] got = new IntPtr[64];
        readonly HSteamNetConnection wire;
        readonly int limit;
        readonly Queue<byte[]> outbox = new();
        readonly MemoryStream part = new();
        int sent;                       // of the first message in the outbox
        float heard;

        public readonly ConcurrentQueue<byte[]> Inbox = new();
        public bool Connected { get; private set; }
        public bool Dead { get; private set; }
        /// Bytes that are still waiting to go out.
        public long Backlog { get; private set; }
        public float Silence => Time.realtimeSinceStartup - heard;

        /// limit: the longest message this side accepts.
        public Link(HSteamNetConnection wire, int limit) { this.wire = wire; this.limit = limit; heard = Time.realtimeSinceStartup; }

        public void Open() { Connected = true; heard = Time.realtimeSinceStartup; }

        /// The other side is gone. What has already arrived can still be read.
        public void End() { if (Dead) return; Receive(); Hang(false); }

        public void Receive()
        {
            while (!Dead && Inbox.Count < 50000)
            {
                int n = SteamNetworkingSockets.ReceiveMessagesOnConnection(wire, got, got.Length);
                if (n <= 0) return;
                bool fine = true;
                for (int i = 0; i < n; i++)
                {
                    if (fine)
                    {
                        var m = SteamNetworkingMessage_t.FromIntPtr(got[i]);
                        var b = new byte[m.m_cbSize]; if (b.Length > 0) Marshal.Copy(m.m_pData, b, 0, b.Length);
                        fine = Take(b);
                    }
                    SteamNetworkingMessage_t.Release(got[i]);
                }
                if (!fine) { Debug.LogWarning("A message was too long or empty"); Hang(false); return; }
                heard = Time.realtimeSinceStartup;
            }
        }

        bool Take(byte[] b)
        {
            if (b.Length < 2 || part.Length + b.Length > limit) return false;
            part.Write(b, 1, b.Length - 1);
            if (b[0] == 0) { Inbox.Enqueue(part.ToArray()); part.SetLength(0); }
            return true;
        }

        public void Send(byte[] b) { if (Dead) return; outbox.Enqueue(b); Backlog += b.Length; }

        public void Flush()
        {
            while (!Dead && Connected && outbox.Count > 0)
            {
                var b = outbox.Peek(); int n = Math.Min(Piece, b.Length - sent); bool last = sent + n == b.Length;
                Marshal.WriteByte(buffer, last ? (byte)0 : (byte)1); Marshal.Copy(b, sent, buffer + 1, n);
                var r = SteamNetworkingSockets.SendMessageToConnection(wire, buffer, (uint)n + 1, Constants.k_nSteamNetworkingSend_Reliable, out _);
                if (r == EResult.k_EResultLimitExceeded) return;        // Steam is still busy with the last pieces
                if (r != EResult.k_EResultOK) { Hang(false); return; }
                sent += n; Backlog -= n;
                if (last) { outbox.Dequeue(); sent = 0; }
            }
        }

        /// Everything that has been sent still goes out first, for at most this many milliseconds.
        public void Close(int wait = 0)
        {
            if (Dead) return;
            if (Steam.Ready)
            {
                Flush();
                for (int t = 0; t < wait && Connected && !Dead && (outbox.Count > 0 || Waiting()); t += 10) { Thread.Sleep(10); Flush(); }
            }
            Hang(true);
        }

        bool Waiting()
        {
            var s = new SteamNetConnectionRealTimeStatus_t(); var lane = new SteamNetConnectionRealTimeLaneStatus_t();
            return SteamNetworkingSockets.GetConnectionRealTimeStatus(wire, ref s, 0, ref lane) == EResult.k_EResultOK && s.m_cbPendingReliable + s.m_cbSentUnackedReliable > 0;
        }

        void Hang(bool linger)
        {
            if (Dead) return;
            Dead = true; outbox.Clear(); Backlog = 0;
            if (Steam.Ready) SteamNetworkingSockets.CloseConnection(wire, 0, "", linger);
            Steam.Forget(wire);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using UnityEngine;

namespace Sahara
{
    /// The diggable desert: a grid of sand depths lying on the painted ground (see Terrain).
    /// Every change goes through Dig(), so multiplayer replicates that call, and now and then a whole block to correct small differences.
    public class SandField : MonoBehaviour
    {
        public const float Cell = 0.25f;
        const int PerMetre = 4, NX = Terrain.Width * PerMetre, NZ = Terrain.Depth * PerMetre, Row = NX + 1, Points = Row * (NZ + 1);
        const float Empty = -0.08f;          // cleared points sink below the ground
        const float MaxStep = 0.24f;         // steeper than this per cell and the sand slides
        public const float SlabX = 22f, SlabZ = 15f, SlabTop = 1.3f;
        // The base stands here; its sand cannot be dug.
        const int LockX0 = (int)((-SlabX - 1 - Terrain.Left) * PerMetre), LockX1 = (int)((SlabX + 1 - Terrain.Left) * PerMetre);
        const int LockZ0 = (int)((-SlabZ - 1 - Terrain.Bottom) * PerMetre), LockZ1 = (int)((SlabZ + 1 - Terrain.Bottom) * PerMetre);

        // The untouched desert is always the same, so it is worked out once and survives "back to the main menu".
        static float[] rock, natural;
        float[] ground;                                                  // follows the mountains when they go flat
        readonly Dictionary<(int, int), Mesh> painted = new();
        static double naturalLitres;

        float[] sand;                                                    // metres of sand on the ground; Empty once cleared, for good
        readonly byte[] left = new byte[Terrain.Width * Terrain.Depth];  // points still covered, per picture pixel
        const int BlockSize = 16, BX = Terrain.Width / BlockSize, BZ = Terrain.Depth / BlockSize;
        readonly int[] blocks = new int[BX * BZ];                        // covered pixels, per 16 m block
        Texture2D colorMap;
        const int TexX = Terrain.Width * 2, TexZ = Terrain.Depth * 2;
        byte[] shade;
        bool texDirty;
        float nextTexUpload;

        public double TotalLitres { get; private set; }
        public double RemovedLitres { get; private set; }
        public bool FloorFound { get; private set; }
        public int TotalPixels { get; private set; }
        public int CleanPixels { get; private set; }
        public Material GroundMaterial { get; private set; }

        static int Id(int x, int z) => z * Row + x;
        static bool Locked(int x, int z) => x > LockX0 && x < LockX1 && z > LockZ0 && z < LockZ1;
        static int PixelOf(int x, int z) => Mathf.Min(z / PerMetre, Terrain.Depth - 1) * Terrain.Width + Mathf.Min(x / PerMetre, Terrain.Width - 1);
        static int BlockOf(int pixel) => pixel / Terrain.Width / BlockSize * BX + pixel % Terrain.Width / BlockSize;

        /// Surface of the untouched desert.
        public static float NaturalHeight(float x, float z) => Terrain.Ground(x, z) + Terrain.NaturalDepth(x, z);

        static void MakeDesert()
        {
            if (natural != null) return;
            _ = Terrain.Corner(0, 0);
            var g = new float[Points]; var d = new float[Points]; var sums = new double[NZ + 1];
            Parallel.For(0, NZ + 1, z =>
            {
                double sum = 0;
                for (int x = 0; x <= NX; x++)
                {
                    float wx = x * Cell + Terrain.Left, wz = z * Cell + Terrain.Bottom;
                    int i = Id(x, z);
                    g[i] = Terrain.Ground(Mathf.Clamp(wx, Terrain.Left + 0.001f, Terrain.Right - 0.001f), Mathf.Clamp(wz, Terrain.Bottom + 0.001f, Terrain.Top - 0.001f));
                    d[i] = Mathf.Max(0.2f, Terrain.NaturalDepth(wx, wz));
                    if (!Locked(x, z)) sum += d[i];
                }
                sums[z] = sum;
            });
            naturalLitres = 0;
            foreach (var s in sums) naturalLitres += s * Cell * Cell * 1000;
            rock = g; natural = d;
        }

        public void Build(bool visible = true)
        {
            MakeDesert();
            sand = (float[])natural.Clone(); ground = (float[])rock.Clone();
            TotalLitres = naturalLitres;
            for (int z = 0; z <= NZ; z++) for (int x = 0; x <= NX; x++) if (!Locked(x, z)) left[PixelOf(x, z)]++;
            for (int p = 0; p < left.Length; p++) if (left[p] > 0) { TotalPixels++; blocks[BlockOf(p)]++; }
            shade = new byte[TexX * TexZ];
            if (!visible) return;

            colorMap = new Texture2D(TexX, TexZ, TextureFormat.R8, false, true) { wrapMode = TextureWrapMode.Clamp };
            colorMap.SetPixelData(shade, 0);
            colorMap.Apply(false);

            // Texture normals, grain and colour live in the Sahara/Sand shader.
            surface = new Material(Resources.Load<Material>("Surfaces/Sand"));
            surface.SetTexture("_RippleN", RippleNormals());
            surface.SetTexture("_Dug", colorMap);
            surface.SetVector("_Field", new Vector4(Terrain.Left, Terrain.Bottom, Terrain.Width, Terrain.Depth));
            surface.SetFloat("_Thick", 1);

            MakeObject("Far desert", Terrain.FarDesert(), surface);
            MakeObject("Desert rim", Terrain.Rim(), surface);
            BuildPicture();
            tileTriangles = TileTriangles();
        }

        /// The giant picture. It lies under the sand from the first second: one pixel per square metre.
        void BuildPicture()
        {
            var picture = new Texture2D(2, 2, TextureFormat.RGB24, true, false);
            picture.LoadImage(Resources.Load<TextAsset>("Picture/ground").bytes, false);
            if (picture.width != Terrain.Width || picture.height != Terrain.Depth) Debug.LogError($"The picture must be exactly {Terrain.Width} x {Terrain.Depth} pixels");
            picture.wrapMode = TextureWrapMode.Clamp; picture.filterMode = FilterMode.Trilinear; picture.anisoLevel = 8;
            GroundMaterial = new Material(Resources.Load<Shader>("Shaders/Picture"));
            GroundMaterial.SetTexture("_Picture", picture);
            GroundMaterial.SetTexture("_Grain", surface.GetTexture("_Grain"));
            GroundMaterial.SetVector("_Field", new Vector4(Terrain.Left, Terrain.Bottom, Terrain.Width, Terrain.Depth));
            for (int z = 0; z < Terrain.Depth / 64; z++) for (int x = 0; x < Terrain.Width / 64; x++) MakeObject("Picture " + x + "/" + z, painted[(x, z)] = Terrain.GroundTile(x, z, 16), GroundMaterial);
        }

        // ---------- queries ----------

        public float Height(float x, float z)
        {
            if (!Terrain.Inside(x, z)) return NaturalHeight(x, z);
            float gx = (x - Terrain.Left) / Cell, gz = (z - Terrain.Bottom) / Cell;
            int ix = Mathf.Min((int)gx, NX - 1), iz = Mathf.Min((int)gz, NZ - 1);
            float fx = gx - ix, fz = gz - iz;
            return Mathf.Lerp(Mathf.Lerp(Surface(Id(ix, iz)), Surface(Id(ix + 1, iz)), fx),
                              Mathf.Lerp(Surface(Id(ix, iz + 1)), Surface(Id(ix + 1, iz + 1)), fx), fz);
        }

        float Surface(int i) => ground[i] + Mathf.Max(0, sand[i]);

        /// Is the picture pixel at this spot completely free?
        public bool Clear(float x, float z) => Terrain.Inside(x, z) && left[(int)(z - Terrain.Bottom) * Terrain.Width + (int)(x - Terrain.Left)] == 0;

        public bool Raycast(Ray ray, float max, out Vector3 hit)
        {
            float prev = 0;
            for (float d = 0; d <= max; d += 0.25f)
            {
                var p = ray.GetPoint(d);
                if (p.y <= Height(p.x, p.z))
                {
                    float lo = prev, hi = d;
                    for (int i = 0; i < 6; i++)
                    {
                        float mid = (lo + hi) / 2;
                        var m = ray.GetPoint(mid);
                        if (m.y <= Height(m.x, m.z)) hi = mid; else lo = mid;
                    }
                    hit = ray.GetPoint(hi);
                    return true;
                }
                prev = d;
            }
            hit = ray.GetPoint(max);
            return false;
        }

        /// The closest square metre that still has sand on it.
        /// The hard ground inside this area has moved: sand and painted floor follow it.
        public void Reshape(float x0, float z0, float x1, float z1)
        {
            int ax = GridX(x0), bx = GridX(x1), az = GridZ(z0), bz = GridZ(z1);
            Parallel.For(az, bz + 1, z =>
            {
                float wz = Mathf.Clamp(z * Cell + Terrain.Bottom, Terrain.Bottom + 0.001f, Terrain.Top - 0.001f);
                for (int x = ax; x <= bx; x++) ground[Id(x, z)] = Terrain.Ground(Mathf.Clamp(x * Cell + Terrain.Left, Terrain.Left + 0.001f, Terrain.Right - 0.001f), wz);
            });
            TouchTiles(ax, az, bx, bz);
            foreach (var ((tx, tz), mesh) in painted)
            {
                float l = Terrain.Left + tx * 64, b = Terrain.Bottom + tz * 64;
                if (l <= x1 && l + 64 >= x0 && b <= z1 && b + 64 >= z0) Terrain.FillTile(mesh, tx, tz, 16);
            }
        }

        public bool NearestSand(Vector3 from, out Vector3 at)
        {
            at = default;
            float best = float.MaxValue;
            float px = from.x - Terrain.Left, pz = from.z - Terrain.Bottom;
            for (int ring = 0; ring < Mathf.Max(BX, BZ); ring++)
            {
                if ((ring - 1) * BlockSize > Mathf.Sqrt(best)) break;
                int cx = Mathf.Clamp((int)(px / BlockSize), 0, BX - 1), cz = Mathf.Clamp((int)(pz / BlockSize), 0, BZ - 1);
                for (int bz = Mathf.Max(0, cz - ring); bz <= Mathf.Min(BZ - 1, cz + ring); bz++)
                    for (int bx = Mathf.Max(0, cx - ring); bx <= Mathf.Min(BX - 1, cx + ring); bx++)
                    {
                        if (Mathf.Max(Mathf.Abs(bx - cx), Mathf.Abs(bz - cz)) != ring || blocks[bz * BX + bx] == 0) continue;
                        for (int z = bz * BlockSize; z < (bz + 1) * BlockSize; z++)
                            for (int x = bx * BlockSize; x < (bx + 1) * BlockSize; x++)
                            {
                                if (left[z * Terrain.Width + x] == 0) continue;
                                float dx = x + 0.5f - px, dz = z + 0.5f - pz, d = dx * dx + dz * dz;
                                if (d < best) { best = d; at = new Vector3(x + 0.5f + Terrain.Left, 0, z + 0.5f + Terrain.Bottom); }
                            }
                    }
            }
            return best < float.MaxValue;
        }

        // ---------- saving ----------

        /// Every point as millimetres below the untouched desert. Fast; the slow packing can happen on another thread.
        public short[] Snapshot()
        {
            var raw = new short[Points];
            Parallel.For(0, NZ + 1, z =>
            {
                for (int i = z * Row; i < (z + 1) * Row; i++)
                    raw[i] = Packed(i);
            });
            return raw;
        }

        short Packed(int i) => sand[i] <= Empty ? short.MaxValue : (short)Mathf.Clamp(Mathf.RoundToInt((natural[i] - sand[i]) * 1000), -32000, 32000);

        public static byte[] Pack(short[] raw)
        {
            var bytes = new byte[raw.Length * 2];
            Buffer.BlockCopy(raw, 0, bytes, 0, bytes.Length);
            using var packed = new MemoryStream();
            using (var zip = new GZipStream(packed, System.IO.Compression.CompressionLevel.Fastest)) zip.Write(bytes, 0, bytes.Length);
            return packed.ToArray();
        }

        const int OldN = 512, OldPoints = (OldN + 1) * (OldN + 1);      // the first version of the game: 128 x 128 m around the base

        public static short[] Unpack(byte[] data)
        {
            using var zip = new GZipStream(new MemoryStream(data), CompressionMode.Decompress);
            using var bytes = new MemoryStream();
            zip.CopyTo(bytes);
            if (bytes.Length != Points * 2 && bytes.Length != OldPoints * 2) throw new InvalidDataException("Sand has the wrong size");
            var raw = new short[bytes.Length / 2];
            Buffer.BlockCopy(bytes.GetBuffer(), 0, raw, 0, (int)bytes.Length);
            return raw;
        }

        /// raw comes from Unpack; only for an untouched desert.
        public void Import(short[] raw)
        {
            bool old = raw.Length == OldPoints;
            int w = old ? OldN + 1 : Row, x0 = old ? (int)((-64 - Terrain.Left) * PerMetre) : 0, z0 = old ? (int)((-64 - Terrain.Bottom) * PerMetre) : 0;
            double removed = 0;
            for (int k = 0; k < raw.Length; k++)
            {
                short d = raw[k];
                if (d == 0) continue;
                int x = x0 + k % w, z = z0 + k / w, i = Id(x, z);
                if (Locked(x, z)) continue;
                float rest = d == short.MaxValue ? Empty : natural[i] - d / 1000f;
                if (rest < 0.005f) { removed += natural[i]; Uncover(x, z); }
                else { removed += natural[i] - rest; sand[i] = rest; }
            }
            RemovedLitres = removed * Cell * Cell * 1000;
            MarkDirty(0, 0, NX, NZ);
        }

        // ---------- digging ----------

        /// Removes up to `litres` of sand around a point and returns how much really came out.
        public float Dig(Vector3 centre, float radius, float litres)
        {
            float got = Take(centre, radius, litres, Track);
            if (got > 0) Dug?.Invoke(centre, radius, litres);
            return got;
        }

        /// The same hole, dug by somebody on another computer.
        public void Replay(Vector3 centre, float radius, float litres) => Take(centre, radius, litres, TrackAll);

        // ---------- multiplayer ----------

        /// Called after every hole that was dug on this computer.
        public Action<Vector3, float, float> Dug;
        /// Track: remember where this computer has dug. TrackAll: the others' holes, too (the host).
        public bool Track, TrackAll;
        /// Blocks of 8 x 8 m and when they were last dug.
        public readonly Dictionary<int, float> Touched = new();
        const int NetCells = 32, NetX = NX / NetCells, NetZ = NZ / NetCells;

        void Touch(int x0, int z0, int x1, int z1)
        {
            for (int z = z0 / NetCells; z <= Mathf.Min(NetZ - 1, z1 / NetCells); z++)
                for (int x = x0 / NetCells; x <= Mathf.Min(NetX - 1, x1 / NetCells); x++) Touched[z * NetX + x] = Time.unscaledTime;
        }

        /// The last block of a row also has the points on the far edge.
        static void BlockRange(int block, out int x0, out int z0, out int x1, out int z1)
        {
            int bx = block % NetX, bz = block / NetX;
            x0 = bx * NetCells; z0 = bz * NetCells; x1 = bx == NetX - 1 ? NX : x0 + NetCells - 1; z1 = bz == NetZ - 1 ? NZ : z0 + NetCells - 1;
        }

        public void WriteBlock(int block, BinaryWriter w)
        {
            BlockRange(block, out int x0, out int z0, out int x1, out int z1);
            for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) w.Write(Packed(Id(x, z)));
        }

        /// Takes over the host's sand. Where this computer has dug within the last second the host does not know everything yet and will write again.
        public void ReadBlock(int block, BinaryReader r)
        {
            if (block >= NetX * NetZ) throw new InvalidDataException("No such block");
            bool mine = Touched.TryGetValue(block, out float when) && Time.unscaledTime - when < 1;
            if (!mine) Touched.Remove(block);
            BlockRange(block, out int x0, out int z0, out int x1, out int z1);
            bool changed = false;
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    short d = r.ReadInt16(); int i = Id(x, z);
                    if (mine || Locked(x, z) || d == Packed(i)) continue;
                    changed = true;
                    float rest = d == short.MaxValue ? Empty : natural[i] - d / 1000f;
                    if (rest < 0.001f) { Uncover(x, z); continue; }
                    if (sand[i] <= Empty) { int p = PixelOf(x, z); if (left[p]++ == 0) { CleanPixels--; blocks[BlockOf(p)]++; } }
                    sand[i] = rest;
                }
            if (changed) MarkDirty(x0, z0, x1, z1);
        }

        public void SetRemoved(double litres) => RemovedLitres = litres;

        float Take(Vector3 centre, float radius, float litres, bool track)
        {
            if (litres <= 0) return 0;
            int x0 = GridX(centre.x - radius), x1 = GridX(centre.x + radius + Cell), z0 = GridZ(centre.z - radius), z1 = GridZ(centre.z + radius + Cell);
            float want = litres / 1000f / (Cell * Cell);        // in metres of depth, summed over the points

            // Pit walls slide first. What lands on cleared ground goes straight into the tool: free pixels stay free.
            const int pad = 8;
            int sx0 = Mathf.Max(0, x0 - pad), sz0 = Mathf.Max(0, z0 - pad), sx1 = Mathf.Min(NX, x1 + pad), sz1 = Mathf.Min(NZ, z1 + pad);
            float got = 0; spill = want * 0.5f;
            float spillStart = spill;
            for (int pass = 0; pass < 3; pass++) Slide(sx0, sz0, sx1, sz1);
            got += spillStart - spill;

            float weights = 0;
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                    if (sand[Id(x, z)] > Empty && !Locked(x, z)) weights += Weight(x, z, centre, radius);
            if (weights > 0.001f)
            {
                float depth = (want - got) / weights;
                for (int z = z0; z <= z1; z++)
                    for (int x = x0; x <= x1; x++)
                    {
                        int i = Id(x, z);
                        if (sand[i] <= Empty || Locked(x, z)) continue;
                        float k = Weight(x, z, centre, radius);
                        if (k <= 0) continue;
                        float take = Mathf.Min(depth * k, sand[i]);
                        sand[i] -= take; got += take;
                        if (sand[i] < 0.03f) { got += sand[i]; Uncover(x, z); FloorFound = true; }
                    }
                got += Sweep(x0, z0, x1, z1);
            }
            if (got <= 0) return 0;
            MarkDirty(sx0, sz0, sx1, sz1);
            if (track) Touch(sx0, sz0, sx1, sz1);

            float result = got * Cell * Cell * 1000f;
            RemovedLitres += result;
            return result;
        }

        /// Takes the last crumbs of a nearly free pixel along, so that pixels appear whole.
        float Sweep(int x0, int z0, int x1, int z1)
        {
            float got = 0;
            for (int pz = z0 / PerMetre; pz <= Mathf.Min(Terrain.Depth - 1, z1 / PerMetre); pz++)
                for (int px = x0 / PerMetre; px <= Mathf.Min(Terrain.Width - 1, x1 / PerMetre); px++)
                {
                    int rest = left[pz * Terrain.Width + px];
                    if (rest == 0 || rest > 6) continue;
                    float most = 0;
                    for (int z = pz * PerMetre; z < (pz + 1) * PerMetre; z++) for (int x = px * PerMetre; x < (px + 1) * PerMetre; x++) if (!Locked(x, z)) most = Mathf.Max(most, sand[Id(x, z)]);
                    if (most > 0.2f) continue;
                    int ex = px == Terrain.Width - 1 ? 1 : 0, ez = pz == Terrain.Depth - 1 ? 1 : 0;
                    for (int z = pz * PerMetre; z < (pz + 1) * PerMetre + ez; z++) for (int x = px * PerMetre; x < (px + 1) * PerMetre + ex; x++)
                        if (sand[Id(x, z)] > Empty && !Locked(x, z)) { got += sand[Id(x, z)]; Uncover(x, z); }
                }
            return got;
        }

        /// This point is free now, and stays free.
        void Uncover(int x, int z)
        {
            int i = Id(x, z);
            if (sand[i] <= Empty) return;
            sand[i] = Empty;
            int p = PixelOf(x, z);
            if (--left[p] == 0) { CleanPixels++; blocks[BlockOf(p)]--; }
        }

        /// The very last crumbs, for the finale.
        public void ClearRest()
        {
            for (int z = 0; z <= NZ; z++) for (int x = 0; x <= NX; x++) if (sand[Id(x, z)] > Empty && !Locked(x, z)) Uncover(x, z);
            RemovedLitres = TotalLitres; FloorFound = true;
            MarkDirty(0, 0, NX, NZ);
        }

        /// The sand the base stands on. Only the finale takes it away for a moment.
        public void ShowBaseSand(bool on)
        {
            for (int z = LockZ0 + 1; z < LockZ1; z++) for (int x = LockX0 + 1; x < LockX1; x++) sand[Id(x, z)] = on ? natural[Id(x, z)] : Empty;
            MarkDirty(LockX0, LockZ0, LockX1, LockZ1);
        }

        static int GridX(float x) => Mathf.Clamp((int)((x - Terrain.Left) / Cell), 0, NX);
        static int GridZ(float z) => Mathf.Clamp((int)((z - Terrain.Bottom) / Cell), 0, NZ);

        static float Weight(int x, int z, Vector3 c, float r)
        {
            float dx = x * Cell + Terrain.Left - c.x, dz = z * Cell + Terrain.Bottom - c.z;
            return Mathf.Max(0, 1 - (dx * dx + dz * dz) / (r * r));
        }

        float spill;        // how much may still slide onto cleared ground during this Dig

        void Slide(int x0, int z0, int x1, int z1)
        {
            for (int z = z0; z < z1; z++)
                for (int x = x0; x < x1; x++)
                {
                    int i = Id(x, z);
                    Settle(i, i + 1, x, z, x + 1, z);
                    Settle(i, i + Row, x, z, x, z + 1);
                }
        }

        void Settle(int a, int b, int ax, int az, int bx, int bz)
        {
            float d = Surface(a) - Surface(b);
            if (Mathf.Abs(d) <= MaxStep || Locked(ax, az) || Locked(bx, bz)) return;
            if (d < 0) { (a, b) = (b, a); (ax, bx) = (bx, ax); (az, bz) = (bz, az); d = -d; }
            if (sand[a] <= Empty) return;
            float move = Mathf.Min((d - MaxStep) * 0.35f, sand[a]);
            if (sand[b] <= Empty)
            {
                move = Mathf.Min(move, spill);
                if (move <= 0) return;
                spill -= move;
            }
            else sand[b] += move;
            sand[a] -= move;
            if (sand[a] < 0.005f) { spill -= sand[a]; Uncover(ax, az); }
        }

        void TouchTiles(int x0, int z0, int x1, int z1)
        {
            foreach (var t in tiles.Values)
                if (!t.Dirty)
                {
                    int s = 1 << t.Level, size = TileCells << t.Level;
                    t.Dirty = x1 + s >= t.X && x0 - s <= t.X + size && z1 + s >= t.Z && z0 - s <= t.Z + size;
                }
        }

        void MarkDirty(int x0, int z0, int x1, int z1)
        {
            TouchTiles(x0, z0, x1, z1);
            for (int pz = z0 / 2; pz <= Mathf.Min(TexZ - 1, z1 / 2); pz++)
                for (int px = x0 / 2; px <= Mathf.Min(TexX - 1, x1 / 2); px++)
                {
                    int i = Id(px * 2 + 1, pz * 2 + 1);
                    shade[pz * TexX + px] = (byte)(Mathf.Sqrt(Mathf.Clamp01((natural[i] - sand[i]) / 0.5f)) * 255);
                }
            texDirty = true;
        }

        // ---------- drawing ----------

        /// The sand is drawn in square tiles: 8 m with every point close to the camera, up to 64 m with every eighth point far away.
        class Tile { public int X, Z, Level; public Mesh Mesh; public GameObject Object; public MeshRenderer Renderer; public bool Dirty, Used; }
        const int TileCells = 32, Levels = 4, Side = TileCells + 1, Skirt = Side * Side;
        readonly Dictionary<int, Tile> tiles = new();
        readonly Stack<Tile> spare = new();
        readonly List<int> unused = new();
        readonly Vector3[] v = new Vector3[Side * Side + 4 * Side], n = new Vector3[Side * Side + 4 * Side];
        readonly Vector2[] thick = new Vector2[Side * Side + 4 * Side];
        int[] tileTriangles;
        Material surface;
        Vector3 seenFrom = Vector3.one * 1e6f;
        Camera eye;
        bool overview;
        /// From high above every tile has the same, fairly fine detail, chosen once.
        public bool Overview { get => overview; set { overview = value; seenFrom = Vector3.one * 1e6f; if (overview) ChooseTiles(Vector3.zero); } }

        void LateUpdate()
        {
            if (!surface) return;
            if (!eye) eye = Camera.main;
            if (!overview && eye && (eye.transform.position - seenFrom).sqrMagnitude > 2.25f) ChooseTiles(eye.transform.position);
            foreach (var t in tiles.Values) if (t.Dirty) Fill(t);
            if (texDirty && Time.unscaledTime >= nextTexUpload)
            {
                texDirty = false;
                nextTexUpload = Time.unscaledTime + 0.05f;
                colorMap.SetPixelData(shade, 0);
                colorMap.Apply(false);
            }
        }

        void ChooseTiles(Vector3 from)
        {
            seenFrom = from;
            foreach (var t in tiles.Values) t.Used = false;
            int root = TileCells << (Levels - 1);
            for (int z = 0; z < NZ; z += root) for (int x = 0; x < NX; x += root) Choose(x, z, Levels - 1, from);
            unused.Clear();
            foreach (var (key, t) in tiles) if (!t.Used) unused.Add(key);
            foreach (int key in unused) { var t = tiles[key]; t.Object.SetActive(false); tiles.Remove(key); spare.Push(t); }
        }

        void Choose(int x, int z, int level, Vector3 from)
        {
            int size = TileCells << level;
            float x0 = x * Cell + Terrain.Left, z0 = z * Cell + Terrain.Bottom, m = size * Cell;
            float dx = Mathf.Max(0, Mathf.Max(x0 - from.x, from.x - x0 - m)), dz = Mathf.Max(0, Mathf.Max(z0 - from.z, from.z - z0 - m));
            float dy = Mathf.Max(0, from.y - 30);
            if (overview ? level > 2 : level > 0 && dx * dx + dz * dz + dy * dy < 6 * m * m)
            {
                int half = size / 2;
                Choose(x, z, level - 1, from); Choose(x + half, z, level - 1, from); Choose(x, z + half, level - 1, from); Choose(x + half, z + half, level - 1, from);
                return;
            }
            int key = (z / TileCells * (NX / TileCells) + x / TileCells) * Levels + level;
            if (!tiles.TryGetValue(key, out var t))
            {
                t = spare.Count > 0 ? spare.Pop() : NewTile();
                t.X = x; t.Z = z; t.Level = level; t.Dirty = true;
                t.Object.SetActive(true);
                tiles[key] = t;
            }
            t.Used = true;
        }

        Tile NewTile()
        {
            var t = new Tile { Mesh = new Mesh { name = "Sand" } };
            t.Mesh.MarkDynamic();
            t.Object = MakeObject("Sand tile", t.Mesh, surface);
            t.Renderer = t.Object.GetComponent<MeshRenderer>();
            return t;
        }

        void Fill(Tile t)
        {
            t.Dirty = false;
            int s = 1 << t.Level, k = 0;
            bool any = false;
            for (int z = 0; z < Side; z++)
                for (int x = 0; x < Side; x++, k++)
                {
                    int gx = t.X + x * s, gz = t.Z + z * s, i = Id(gx, gz);
                    any |= sand[i] > Empty;
                    v[k] = new Vector3(gx * Cell + Terrain.Left, ground[i] + sand[i], gz * Cell + Terrain.Bottom);
                    thick[k].x = sand[i];
                    int l = Id(Mathf.Max(0, gx - s), gz), r = Id(Mathf.Min(NX, gx + s), gz), d = Id(gx, Mathf.Max(0, gz - s)), u = Id(gx, Mathf.Min(NZ, gz + s));
                    n[k] = new Vector3(ground[l] + sand[l] - ground[r] - sand[r], 2 * Cell * s, ground[d] + sand[d] - ground[u] - sand[u]).normalized;
                }
            // Coarse tiles skip points: make sure nothing small is overlooked before hiding a tile.
            if (!any && s > 1)
                for (int z = t.Z; z <= t.Z + TileCells * s && !any; z++) for (int x = t.X; x <= t.X + TileCells * s; x++) if (sand[Id(x, z)] > Empty) { any = true; break; }
            t.Renderer.enabled = any;
            if (!any) return;
            // A little curtain around the tile hides the seams between coarse and fine neighbours.
            for (int e = 0; e < 4; e++)
                for (int j = 0; j < Side; j++, k++)
                {
                    int from = EdgePoint(e, j);
                    v[k] = v[from] + Vector3.down * (0.25f * s); n[k] = n[from]; thick[k] = thick[from];
                }
            t.Mesh.SetVertices(v); t.Mesh.SetNormals(n); t.Mesh.SetUVs(0, thick);
            if (t.Mesh.GetIndexCount(0) == 0) t.Mesh.SetTriangles(tileTriangles, 0);
            t.Mesh.RecalculateBounds();
        }

        static int EdgePoint(int e, int j) => e switch { 0 => j, 1 => (Side - 1) * Side + j, 2 => j * Side, _ => j * Side + Side - 1 };

        static int[] TileTriangles()
        {
            var t = new List<int>(Terrain.Grid(TileCells));
            for (int e = 0; e < 4; e++)
                for (int j = 0; j < TileCells; j++)
                {
                    int a = EdgePoint(e, j), b = EdgePoint(e, j + 1), c = Skirt + e * Side + j, d = c + 1;
                    if (e is 0 or 3) t.AddRange(new[] { a, b, c, b, d, c }); else t.AddRange(new[] { a, c, b, b, c, d });
                }
            return t.ToArray();
        }

        GameObject MakeObject(string name, Mesh mesh, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        void OnDestroy()
        {
            foreach (var f in GetComponentsInChildren<MeshFilter>(true)) if (f.sharedMesh) { if (Application.isPlaying) Destroy(f.sharedMesh); else DestroyImmediate(f.sharedMesh); }
        }

        /// Tileable wind ripples.
        static Texture2D RippleNormals()
        {
            const int S = 256;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 8 };
            float Tau = Mathf.PI * 2;
            float H(int x, int y)
            {
                float u = (x & (S - 1)) / (float)S, w = (y & (S - 1)) / (float)S;
                float bend = Mathf.Sin(u * Tau) * 0.10f + Mathf.Sin(u * Tau * 3 + w * Tau) * 0.035f + Mathf.Sin(w * Tau * 2) * 0.03f;
                return Mathf.Sin((w + bend) * Tau * 8);
            }
            var px = new Color[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    var nrm = new Vector3(H(x - 1, y) - H(x + 1, y), H(x, y - 1) - H(x, y + 1), 1.6f).normalized;
                    px[y * S + x] = new Color(nrm.x * 0.5f + 0.5f, nrm.y * 0.5f + 0.5f, nrm.z * 0.5f + 0.5f, 1);
                }
            tex.SetPixels(px); tex.Apply();
            return tex;
        }
    }
}

using System.Threading.Tasks;
using UnityEngine;

namespace Sahara
{
    /// Where the desert is, what the hard ground under it looks like, and how much sand lies on top at the start.
    /// One square metre of map is one pixel of the giant picture. Seen from straight above, hills do not move a pixel,
    /// because every pixel belongs to its x/z square and not to the slope.
    public static class Terrain
    {
        public const int Width = 1024, Depth = 576;                 // metres = pixels of the picture
        public const float Left = -605, Bottom = -386;              // the base (0, 0) stands in a gap between the figures
        public const float Right = Left + Width, Top = Bottom + Depth;
        public static Vector3 Centre => new((Left + Right) / 2, 0, (Bottom + Top) / 2);

        /// Metres of dune on top of the thin base layer, and how much of it the flat plains and the dune seas have.
        /// These three set the play time: with 690 million litres one player needs about four and a half hours.
        public const float DuneHeight = 2.9f, FlatDunes = 0.15f, HighDunes = 1.42f;

        public const int Facet = 4; const int GX = Width / Facet, GZ = Depth / Facet;  // the ground is made of 4 m facets
        static float[] ground, untouched;       // now, and before any mountain went flat

        public static bool Inside(float x, float z, float margin = 0) =>
            x > Left + margin && x < Right - margin && z > Bottom + margin && z < Top - margin;

        public static Vector3 Keep(Vector3 p, float margin)
        {
            p.x = Mathf.Clamp(p.x, Left + margin, Right - margin); p.z = Mathf.Clamp(p.z, Bottom + margin, Top - margin);
            return p;
        }

        /// Metres to the border: positive inside, negative outside.
        static float Edge(float x, float z)
        {
            float ix = Mathf.Min(x - Left, Right - x), iz = Mathf.Min(z - Bottom, Top - z);
            return ix < 0 || iz < 0 ? -Mathf.Sqrt(Mathf.Min(0, ix) * Mathf.Min(0, ix) + Mathf.Min(0, iz) * Mathf.Min(0, iz)) : Mathf.Min(ix, iz);
        }

        static float Smooth(float a, float b, float x) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, x));
        static float Noise(float x, float z, float f, float o) => Mathf.PerlinNoise(x * f + o, z * f + o);

        // ---------- hard ground ----------

        /// Height of the painted ground. Exactly the triangles that are drawn, so thin sand never sinks into it.
        public static float Ground(float x, float z)
        {
            if (!Inside(x, z)) return 0;
            float gx = (x - Left) / Facet, gz = (z - Bottom) / Facet;
            int ix = Mathf.Min((int)gx, GX - 1), iz = Mathf.Min((int)gz, GZ - 1);
            float fx = gx - ix, fz = gz - iz;
            float a = Corner(ix, iz), b = Corner(ix + 1, iz), c = Corner(ix, iz + 1), d = Corner(ix + 1, iz + 1);
            return fx + fz <= 1 ? a + (b - a) * fx + (c - a) * fz : d + (c - d) * (1 - fx) + (b - d) * (1 - fz);
        }

        public static float Corner(int ix, int iz) => (ground ??= untouched ??= MakeGround(null))[iz * (GX + 1) + ix];

        public struct Peak { public float X, Z, R, H, Turn; public bool Table; }
        static Peak[] peaks;
        public static Peak[] Peaks { get { _ = Corner(0, 0); return peaks; } }

        /// All mountains stand again. Must be called before a new desert is built.
        public static void Reset() => ground = untouched;

        /// The ground without some of its mountains. Safe on another thread.
        public static float[] Without(System.Collections.Generic.HashSet<int> gone) => MakeGround(gone);

        /// Moves the corners inside an area from one ground to another; k = 1 is the second one.
        public static void Blend(float[] a, float[] b, float k, float x0, float z0, float x1, float z1)
        {
            if (ground == untouched) ground = (float[])untouched.Clone();
            for (int iz = Mathf.Clamp((int)((z0 - Bottom) / Facet), 0, GZ); iz <= Mathf.Clamp((int)((z1 - Bottom) / Facet) + 1, 0, GZ); iz++)
                for (int ix = Mathf.Clamp((int)((x0 - Left) / Facet), 0, GX); ix <= Mathf.Clamp((int)((x1 - Left) / Facet) + 1, 0, GX); ix++)
                {
                    int i = iz * (GX + 1) + ix;
                    ground[i] = Mathf.LerpUnclamped(a[i], b[i], k);
                }
        }
        public static float[] Now => (float[])ground.Clone();

        static Peak[] MakePeaks()
        {
            var peaks = new System.Collections.Generic.List<Peak>();
            var rnd = new System.Random(2009);
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            // Mountains first, then rock tables, then small bumps
            foreach (var (count, r0, r1, h0, h1, table) in new[] { (9, 66f, 92f, 25f, 37f, false), (9, 40f, 58f, 11f, 17f, true), (26, 20f, 40f, 5f, 12f, false) })
                for (int made = 0, tries = 0; made < count && tries < 4000; tries++)
                {
                    var p = new Peak { X = R(Left + 60, Right - 60), Z = R(Bottom + 60, Top - 60), R = R(r0, r1), H = R(h0, h1), Turn = R(0, 6), Table = table };
                    if (new Vector2(p.X, p.Z).magnitude < p.R + 70) continue;
                    bool free = true;
                    foreach (var o in peaks) if (new Vector2(o.X - p.X, o.Z - p.Z).magnitude < (o.R + p.R) * 0.72f) { free = false; break; }
                    if (!free) continue;
                    peaks.Add(p); made++;
                }
            return peaks.ToArray();
        }

        static float[] MakeGround(System.Collections.Generic.HashSet<int> gone)
        {
            peaks ??= MakePeaks();

            const int w = GX + 1;
            var g = new float[w * (GZ + 1)];
            for (int iz = 0; iz <= GZ; iz++)
                for (int ix = 0; ix <= GX; ix++)
                {
                    float x = Left + ix * Facet, z = Bottom + iz * Facet;
                    float y = Mathf.Max(0, Noise(x, z, 0.0085f, 700) - 0.45f) * 20                 // gentle hills
                            - Mathf.Max(0, Noise(x, z, 0.0105f, 1400) - 0.60f) * 18;               // hollows and valleys
                    for (int n = 0; n < peaks.Length; n++)
                    {
                        if (gone != null && gone.Contains(n)) continue;
                        var p = peaks[n];
                        float dx = x - p.X, dz = z - p.Z, a = Mathf.Atan2(dz, dx) + p.Turn;
                        float reach = p.R * (1 + 0.16f * Mathf.Sin(a * 3) + 0.09f * Mathf.Sin(a * 7 + 1));
                        float t = 1 - Mathf.Sqrt(dx * dx + dz * dz) / reach;
                        if (t <= 0) continue;
                        float up = p.Table ? Smooth(0, 0.26f, t) * 0.62f + Smooth(0.42f, 0.62f, t) * 0.38f
                                           : Mathf.Pow(t, 1.15f) * (0.86f + 0.14f * Mathf.Sin(a * 5 + t * 6));
                        y = Mathf.Max(y, y * 0.4f + p.H * up);
                    }
                    if (y > 1.5f) y += (Noise(x, z, 0.11f, 300) - 0.5f) * 1.6f;                      // rough facets
                    float home = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z) * 1.25f);
                    g[iz * w + ix] = y * Smooth(50, 105, home) * Smooth(2, 42, Edge(x, z));
                }

            // Nothing steeper than 60 %: everything can be driven on and cleaned, and thin sand stays where it is.
            const float step = 0.6f * Facet;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int iz = 0; iz <= GZ; iz++) for (int ix = 0; ix <= GX; ix++)
                {
                    int i = iz * w + ix;
                    if (ix > 0) g[i] = Mathf.Min(g[i], g[i - 1] + step);
                    if (iz > 0) g[i] = Mathf.Min(g[i], g[i - w] + step);
                }
                for (int iz = GZ; iz >= 0; iz--) for (int ix = GX; ix >= 0; ix--)
                {
                    int i = iz * w + ix;
                    if (ix < GX) g[i] = Mathf.Min(g[i], g[i + 1] + step);
                    if (iz < GZ) g[i] = Mathf.Min(g[i], g[i + w] + step);
                }
            }
            return g;
        }

        // ---------- sand ----------

        /// Metres of sand on the untouched desert.
        public static float NaturalDepth(float x, float z)
        {
            // Bend the noise so the dunes curve, then make one flank long and soft and the other short and steep.
            float wx = x + (Mathf.PerlinNoise(x * 0.012f + 1300, z * 0.012f + 1300) - 0.5f) * 38;
            float wz = z + (Mathf.PerlinNoise(x * 0.015f + 1700, z * 0.015f + 1700) - 0.5f) * 26;
            float a = Mathf.PerlinNoise(wx * 0.017f + 1050, wz * 0.034f + 1020) * 1.25f - 0.125f;
            float up = (a - 0.12f) / 0.44f, down = (0.80f - a) / 0.24f, soft = Mathf.Max(0, 0.3f - Mathf.Abs(up - down));
            float ridge = Mathf.Clamp01(Mathf.Min(up, down) - soft * soft / 1.2f);        // a rounded crest
            ridge = Mathf.Pow(ridge, 1.35f);
            float edge = Edge(x, z), home = Mathf.Sqrt(x * x + z * z);

            // Around the base as before; further out dune seas alternate with flat plains, and rock carries little sand.
            float dune = DuneHeight * Mathf.Lerp(1, Mathf.Lerp(FlatDunes, HighDunes, Smooth(0.33f, 0.66f, Noise(x, z, 0.0065f, 2100))), Smooth(60, 140, home));
            dune *= Mathf.Lerp(1, 0.22f, Smooth(2.5f, 7, Ground(x, z)));
            dune += 24 * Smooth(15, 330, -edge);                       // the desert outside grows into a wall of dunes
            float y = 0.3f + ridge * dune + Mathf.PerlinNoise(x * 0.09f + 1000, z * 0.09f + 1000) * 0.45f
                + Mathf.PerlinNoise(x * 0.31f + 1000, z * 0.31f + 1000) * 0.12f;
            y = Mathf.Lerp(0.55f, y, Smooth(0, 14, Mathf.Abs(edge)));
            float slab = Mathf.Max(Mathf.Abs(x) - SandField.SlabX, Mathf.Abs(z) - SandField.SlabZ);
            return Mathf.Lerp(SandField.SlabTop - 0.1f, y, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.5f, 13, slab)));
        }

        // ---------- meshes that never change ----------

        /// The painted ground, in tiles so that only the visible ones are drawn.
        public static Mesh GroundTile(int tx, int tz, int facets)
        {
            var m = new Mesh { name = "Painted ground" };
            FillTile(m, tx, tz, facets);
            m.triangles = Grid(facets);
            return m;
        }

        public static void FillTile(Mesh m, int tx, int tz, int facets)
        {
            int w = facets + 1;
            var v = new Vector3[w * w]; var n = new Vector3[w * w];
            for (int z = 0; z < w; z++) for (int x = 0; x < w; x++)
            {
                int ix = tx * facets + x, iz = tz * facets + z;
                v[z * w + x] = new Vector3(Left + ix * Facet, Corner(ix, iz), Bottom + iz * Facet);
                n[z * w + x] = new Vector3(Corner(Mathf.Max(0, ix - 1), iz) - Corner(Mathf.Min(GX, ix + 1), iz), 2 * Facet, Corner(ix, Mathf.Max(0, iz - 1)) - Corner(ix, Mathf.Min(GZ, iz + 1))).normalized;
            }
            m.vertices = v; m.normals = n;
            m.RecalculateBounds();
        }

        public static int[] Grid(int cells)
        {
            var t = new int[cells * cells * 6];
            int k = 0, w = cells + 1;
            for (int z = 0; z < cells; z++)
                for (int x = 0; x < cells; x++)
                {
                    int i = z * w + x;
                    t[k++] = i; t[k++] = i + w; t[k++] = i + 1;
                    t[k++] = i + 1; t[k++] = i + w; t[k++] = i + w + 1;
                }
            return t;
        }

        /// Everything beyond the border, with a hole for the map.
        public static Mesh FarDesert()
        {
            const int step = 8, reach = 1000, cx = (Width + 2 * reach) / step, cz = (Depth + 2 * reach) / step, w = cx + 1;
            var v = new Vector3[w * (cz + 1)]; var uv = new Vector2[v.Length];
            _ = Corner(0, 0);
            Parallel.For(0, cz + 1, z =>
            {
                for (int x = 0; x <= cx; x++)
                {
                    float px = Left - reach + x * step, pz = Bottom - reach + z * step, d = NaturalDepth(px, pz);
                    v[z * w + x] = new Vector3(px, d, pz); uv[z * w + x] = new Vector2(d, 0);
                }
            });
            var t = new System.Collections.Generic.List<int>(cx * cz * 6);
            for (int z = 0; z < cz; z++) for (int x = 0; x < cx; x++)
            {
                if (Inside(Left - reach + (x + 0.5f) * step, Bottom - reach + (z + 0.5f) * step)) continue;
                int i = z * w + x;
                t.Add(i); t.Add(i + w); t.Add(i + 1); t.Add(i + 1); t.Add(i + w); t.Add(i + w + 1);
            }
            var m = new Mesh { name = "Far desert", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, vertices = v, uv = uv };
            m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        /// The cut edge of the outside desert: what you see at the border once the sand in front of it is gone.
        public static Mesh Rim()
        {
            var v = new System.Collections.Generic.List<Vector3>(); var uv = new System.Collections.Generic.List<Vector2>(); var t = new System.Collections.Generic.List<int>();
            void Side(Vector2 a, Vector2 b)
            {
                int n = Mathf.RoundToInt((b - a).magnitude);
                for (int i = 0; i <= n; i++)
                {
                    var p = Vector2.Lerp(a, b, i / (float)n);
                    float d = NaturalDepth(p.x, p.y);
                    v.Add(new(p.x, d, p.y)); v.Add(new(p.x, -0.5f, p.y)); uv.Add(new(d, 0)); uv.Add(Vector2.zero);
                    if (i == 0) continue;
                    int k = v.Count - 4;
                    t.AddRange(new[] { k, k + 2, k + 1, k + 1, k + 2, k + 3, k, k + 1, k + 2, k + 1, k + 3, k + 2 });
                }
            }
            Side(new(Left, Bottom), new(Left, Top)); Side(new(Left, Top), new(Right, Top)); Side(new(Right, Top), new(Right, Bottom)); Side(new(Right, Bottom), new(Left, Bottom));
            var m = new Mesh { name = "Desert rim" };
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            var normals = new Vector3[v.Count]; for (int i = 0; i < normals.Length; i++) normals[i] = (Centre - v[i]).normalized + Vector3.up * 0.6f;
            m.normals = normals; m.RecalculateBounds();
            return m;
        }
    }
}

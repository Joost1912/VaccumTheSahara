using System.Collections.Generic;
using UnityEngine;

namespace Sahara
{
    /// Textured building parts and downloaded props.
    public static class Build
    {
        public const string Container = "container_side", Iron = "corrugated_iron_02", Concrete = "concrete_floor_worn_001", SandTex = "dense_sand";
        static readonly Dictionary<(string, Color), Material> surfaces = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCaches() => surfaces.Clear();

        public static Material Surface(string id, Color tint)
        {
            if (surfaces.TryGetValue((id, tint), out var m) && m) return m;
            m = new Material(Resources.Load<Material>("Surfaces/" + id));
            m.SetColor("_BaseColor", tint);
            return surfaces[(id, tint)] = m;
        }

        /// A box whose texture keeps its real-world size. tile = metres per texture repeat.
        public static Transform Block(Transform parent, Vector3 centre, Vector3 size, Material mat, float tile = 2, bool solid = true, Vector3 euler = default)
        {
            var go = Make(parent, "Block", centre, euler, BoxMesh(size, tile), mat);
            if (solid) go.AddComponent<BoxCollider>().size = size;
            return go.transform;
        }

        static GameObject Make(Transform parent, string name, Vector3 pos, Vector3 euler, Mesh mesh, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        static Mesh BoxMesh(Vector3 s, float tile)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            void Face(Vector3 n, Vector3 right, Vector3 up)
            {
                Vector3 c = Vector3.Scale(n, s) / 2, r = Vector3.Scale(right, s) / 2, u = Vector3.Scale(up, s) / 2;
                int i = v.Count;
                v.Add(c - r - u); v.Add(c - r + u); v.Add(c + r + u); v.Add(c + r - u);
                float w = r.magnitude * 2 / tile, h = u.magnitude * 2 / tile;
                uv.Add(new(0, 0)); uv.Add(new(0, h)); uv.Add(new(w, h)); uv.Add(new(w, 0));
                t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
            }
            Face(Vector3.back, Vector3.right, Vector3.up); Face(Vector3.forward, Vector3.left, Vector3.up);
            Face(Vector3.left, Vector3.back, Vector3.up); Face(Vector3.right, Vector3.forward, Vector3.up);
            Face(Vector3.up, Vector3.right, Vector3.forward); Face(Vector3.down, Vector3.right, Vector3.back);
            return Finish(v, uv, t);
        }

        /// Hollow square funnel, visible from both sides.
        public static Transform Hopper(Transform parent, Vector3 pos, float top, float bottom, float height, Material mat, float tile)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            for (int side = 0; side < 4; side++)
            {
                var q = Quaternion.Euler(0, side * 90, 0);
                for (int inner = 0; inner < 2; inner++)
                {
                    float inset = inner * 0.05f;
                    int i = v.Count;
                    v.Add(q * new Vector3(-bottom / 2 + inset, 0, -bottom / 2 + inset)); v.Add(q * new Vector3(-top / 2 + inset, height, -top / 2 + inset));
                    v.Add(q * new Vector3(top / 2 - inset, height, -top / 2 + inset)); v.Add(q * new Vector3(bottom / 2 - inset, 0, -bottom / 2 + inset));
                    float slant = height * 1.2f / tile;
                    uv.Add(new((top - bottom) / 2 / tile, 0)); uv.Add(new(0, slant)); uv.Add(new(top / tile, slant)); uv.Add(new((top + bottom) / 2 / tile, 0));
                    t.AddRange(inner == 0 ? new[] { i, i + 1, i + 2, i, i + 2, i + 3 } : new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
                }
            }
            return Make(parent, "Hopper", pos, default, Finish(v, uv, t), mat).transform;
        }

        /// Smooth pile of sand with a soft edge; radius and height in metres.
        public static Transform Pile(Transform parent, Vector3 pos, float rx, float rz, float height, int seed = 0)
        {
            const int rings = 10, seg = 36;
            var v = new List<Vector3> { new(0, height, 0) }; var uv = new List<Vector2> { Vector2.zero }; var t = new List<int>();
            for (int r = 1; r <= rings; r++)
                for (int a = 0; a < seg; a++)
                {
                    float f = r / (float)rings, ang = a * Mathf.PI * 2 / seg;
                    float wob = 0.82f + 0.36f * Mathf.PerlinNoise(Mathf.Cos(ang) * 1.3f + 50 + seed * 7, Mathf.Sin(ang) * 1.3f + 50);
                    float x = Mathf.Cos(ang) * rx * f * wob, z = Mathf.Sin(ang) * rz * f * wob;
                    float y = height * (0.5f + 0.5f * Mathf.Cos(f * Mathf.PI)) - (r == rings ? 0.03f : 0);
                    v.Add(new(x, y, z)); uv.Add(new Vector2(x, z) / 1.8f);
                    int i = 1 + (r - 1) * seg + a, n = 1 + (r - 1) * seg + (a + 1) % seg;
                    if (r == 1) t.AddRange(new[] { 0, n, i });
                    else t.AddRange(new[] { i - seg, n - seg, i, n - seg, n, i });
                }
            var m = Make(parent, "Sand pile", pos, default, Finish(v, uv, t), Resources.Load<Material>("Surfaces/Sand"));
            return m.transform;
        }

        static Mesh Finish(List<Vector3> v, List<Vector2> uv, List<int> t)
        {
            var m = new Mesh();
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds();
            return m;
        }

        public static Transform Prop(Transform parent, string id, Vector3 pos, float yaw = 0, float scale = 1, bool solid = true, Vector3 tilt = default)
        {
            var prefab = Resources.Load<GameObject>("Props/" + id);
            if (!prefab) { Debug.LogWarning("Missing prop " + id); return Kit.Group(parent, id, pos, yaw); }
            var t = Object.Instantiate(prefab, parent, false).transform;
            t.name = id;
            t.localPosition = Vector3.zero; t.localRotation = Quaternion.identity; t.localScale = Vector3.one;
            if (solid)
            {
                var b = new Bounds(); bool first = true;
                foreach (var f in t.GetComponentsInChildren<MeshFilter>())
                {
                    var m = t.worldToLocalMatrix * f.transform.localToWorldMatrix; var mb = f.sharedMesh.bounds;
                    for (int i = 0; i < 8; i++)
                    {
                        var p = m.MultiplyPoint3x4(mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)));
                        if (first) { b = new Bounds(p, Vector3.zero); first = false; } else b.Encapsulate(p);
                    }
                }
                var c = t.gameObject.AddComponent<BoxCollider>(); c.center = b.center; c.size = b.size;
            }
            t.localPosition = pos;
            t.localRotation = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(tilt);
            t.localScale = Vector3.one * scale;
            return t;
        }

        /// Sagging cable between two points.
        public static void Cable(Transform parent, Vector3 a, Vector3 b, float sag, float width = 0.04f)
        {
            const int seg = 10;
            var prev = a;
            for (int i = 1; i <= seg; i++)
            {
                float f = i / (float)seg;
                var p = Vector3.Lerp(a, b, f) + Vector3.down * (4 * sag * f * (1 - f));
                var part = Kit.Part(parent, PrimitiveType.Cylinder, (prev + p) / 2, new(width, (p - prev).magnitude / 2 + 0.01f, width), new Color(0.05f, 0.05f, 0.06f));
                part.localRotation = Quaternion.FromToRotation(Vector3.up, p - prev);
                prev = p;
            }
        }
    }
}

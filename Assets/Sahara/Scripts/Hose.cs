using UnityEngine;

namespace Sahara
{
    /// A bendy cartoon limb: a tube that is re-bent every frame between two points.
    public class Hose : MonoBehaviour
    {
        const int Rings = 22, Sides = 14;
        readonly Vector3[] verts = new Vector3[Rings * Sides], normals = new Vector3[Rings * Sides];
        Mesh mesh;
        float startRadius, endRadius;

        /// With a second material the limb gets stripes.
        public static Hose Make(Transform parent, string name, float startRadius, float endRadius, params Material[] mats) => Make(parent, name, startRadius, endRadius, 0, mats);

        /// split > 0: the first material up to that ring, the second one from there on (sleeve and bare arm).
        public static Hose Make(Transform parent, string name, float startRadius, float endRadius, int split, params Material[] mats)
        {
            var h = Kit.Group(parent, name, Vector3.zero).gameObject.AddComponent<Hose>();
            h.startRadius = startRadius; h.endRadius = endRadius;
            h.gameObject.AddComponent<MeshRenderer>().sharedMaterials = mats;
            h.mesh = new Mesh { name = name };
            h.mesh.MarkDynamic();
            h.gameObject.AddComponent<MeshFilter>().sharedMesh = h.mesh;

            var uv = new Vector2[Rings * Sides];
            for (int i = 0; i < uv.Length; i++) uv[i] = new Vector2(i % Sides * 2f / Sides, i / Sides * 0.12f);
            h.mesh.vertices = h.verts; h.mesh.uv = uv;
            h.mesh.subMeshCount = mats.Length;
            for (int s = 0; s < mats.Length; s++)
            {
                var tris = new System.Collections.Generic.List<int>();
                for (int r = split > 0 ? s * split : s; r < (split > 0 && s == 0 ? split : Rings - 1); r += split > 0 ? 1 : mats.Length)
                    for (int k = 0; k < Sides; k++)
                    {
                        int a = r * Sides + k, b = r * Sides + (k + 1) % Sides, c = a + Sides, d = b + Sides;
                        tris.AddRange(new[] { a, b, c, b, d, c });
                    }
                h.mesh.SetTriangles(tris, s);
            }
            return h;
        }

        /// Everything in the parent's space. The two bend vectors pull the curve at its start and end.
        public void Bend(Vector3 from, Vector3 fromPull, Vector3 to, Vector3 toPull)
        {
            Vector3 p1 = from + fromPull, p2 = to + toPull, side = Vector3.zero;
            for (int r = 0; r < Rings; r++)
            {
                float t = r / (Rings - 1f), u = 1 - t;
                var p = u * u * u * from + 3 * u * u * t * p1 + 3 * u * t * t * p2 + t * t * t * to;
                var d = (3 * u * u * (p1 - from) + 6 * u * t * (p2 - p1) + 3 * t * t * (to - p2)).normalized;
                if (r == 0) side = Vector3.Cross(d, Mathf.Abs(d.y) > 0.9f ? Vector3.forward : Vector3.up);
                side = Vector3.ProjectOnPlane(side, d).normalized;
                var up = Vector3.Cross(d, side);
                // Slight wrinkles make it read as cloth.
                float radius = Mathf.Lerp(startRadius, endRadius, t) * (1 + 0.035f * Mathf.Sin(r * 2.4f));
                for (int k = 0; k < Sides; k++)
                {
                    float a = k * Mathf.PI * 2 / Sides;
                    var n = side * Mathf.Cos(a) + up * Mathf.Sin(a);
                    normals[r * Sides + k] = n;
                    verts[r * Sides + k] = p + n * radius;
                }
            }
            mesh.vertices = verts;
            mesh.normals = normals;
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
        }

        void OnDestroy() => Destroy(mesh);
    }
}

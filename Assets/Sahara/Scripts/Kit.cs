using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sahara
{
    /// Small helpers for building chunky shapes, materials and signs from code.
    public static class Kit
    {
        static readonly Dictionary<PrimitiveType, Mesh> meshes = new();
        static readonly Dictionary<Color, Material> materials = new();
        static Font font, title;
        /// The chunky lettering from the signs (Paytone One, OFL).
        public static Font Title => title ? title : title = Resources.Load<Font>("Fonts/PaytoneOne");

        public static Font Font => font ? font : font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCaches() { meshes.Clear(); materials.Clear(); font = title = null; }

        public static Mesh MeshOf(PrimitiveType type)
        {
            if (meshes.TryGetValue(type, out var m) && m) return m;
            var go = GameObject.CreatePrimitive(type);
            m = go.GetComponent<MeshFilter>().sharedMesh;
            go.SetActive(false);
            Object.Destroy(go);
            return meshes[type] = m;
        }

        public static Material Mat(Color c, float smooth = 0.25f)
        {
            var key = new Color(c.r, c.g, c.b, smooth);
            if (materials.TryGetValue(key, out var m) && m) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", smooth);
            return materials[key] = m;
        }

        public static Transform Group(Transform parent, string name, Vector3 pos, float yaw = 0)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localRotation = Quaternion.Euler(0, yaw, 0);
            return t;
        }

        public static Transform Part(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Color color,
            Vector3 euler = default, bool solid = false, float smooth = 0.25f)
        {
            var go = new GameObject(type.ToString());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localEulerAngles = euler;
            go.AddComponent<MeshFilter>().sharedMesh = MeshOf(type);
            go.AddComponent<MeshRenderer>().sharedMaterial = Mat(color, smooth);
            if (solid)
            {
                if (type == PrimitiveType.Cube) go.AddComponent<BoxCollider>();
                else { var c = go.AddComponent<MeshCollider>(); c.convex = true; }
            }
            return go.transform;
        }

        /// A modelled part of the cleaner or a tool, from Resources/Crew.
        public static Transform Crew(Transform parent, string name, Vector3 pos, Vector3 euler = default) => Model(parent, "Crew/" + name, pos, euler);

        public static Transform Model(Transform parent, string path, Vector3 pos, Vector3 euler = default, float scale = 1)
        {
            var t = Object.Instantiate(Resources.Load<GameObject>(path), parent, false).transform;
            string name = path.Substring(path.IndexOf('/') + 1);
            t.localScale = Vector3.one * scale;
            t.name = name;
            t.localPosition = pos;
            t.localEulerAngles = euler;
            return t;
        }

        /// World-space sign. Readable when looking along its local +Z.
        public static Text Sign(Transform parent, string text, Vector3 pos, float width, float height, Color color, float yaw = 0)
        {
            var go = new GameObject("Sign", typeof(Canvas));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            const float px = 100f;
            rt.sizeDelta = new Vector2(width * px, height * px);
            rt.localScale = Vector3.one / px;
            rt.localPosition = pos;
            rt.localRotation = Quaternion.Euler(0, yaw, 0);
            var t = Label(rt, text, 100, color, TextAnchor.MiddleCenter);
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 8;
            t.resizeTextMaxSize = 200;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            Stretch(t.rectTransform);
            return t;
        }

        public static Text Label(Transform parent, string text, int size, Color color, TextAnchor anchor)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = Font;
            t.fontStyle = FontStyle.Bold;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.text = text;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        public static void Stretch(RectTransform r, float pad = 0)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.one * pad; r.offsetMax = -Vector2.one * pad;
        }
    }

    public static class Palette
    {
        public static readonly Color Sand = new(0.93f, 0.62f, 0.27f);
        public static readonly Color DeepSand = new(0.62f, 0.30f, 0.12f);
        public static readonly Color Blue = new(0.16f, 0.32f, 0.85f);
        public static readonly Color Navy = new(0.08f, 0.09f, 0.22f);
        public static readonly Color Yellow = new(1f, 0.79f, 0.10f);
        public static readonly Color Cream = new(1f, 0.95f, 0.84f);
        public static readonly Color Red = new(0.90f, 0.20f, 0.18f);
        public static readonly Color Mint = new(0.35f, 0.85f, 0.65f);
        public static readonly Color Skin = new(0.98f, 0.70f, 0.52f);
        public static readonly Color Steel = new(0.55f, 0.60f, 0.68f);
        public static readonly Color Pink = new(1f, 0.45f, 0.65f);
    }
}

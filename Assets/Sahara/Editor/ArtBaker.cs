using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sahara.EditorTools
{
    /// Texture settings for everything in Art/, based on file name.
    class ArtImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Sahara/Art/")) return;
            var ti = (TextureImporter)assetImporter;
            string n = Path.GetFileNameWithoutExtension(assetPath);
            ti.maxTextureSize = 2048;
            ti.anisoLevel = 8;
            if (n == "nor") ti.textureType = TextureImporterType.NormalMap;
            else if (n == "ms" || n == "arm") ti.sRGBTexture = false;
            else if (n == "sky") { ti.mipmapEnabled = false; ti.wrapModeV = TextureWrapMode.Clamp; }
            if (n == "base") ti.alphaIsTransparency = true;
        }

        /// Long loops are packed, short sounds stay ready in memory.
        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Sahara/Resources/Sounds/")) return;
            var ai = (AudioImporter)assetImporter;
            ai.forceToMono = true;
            var s = ai.defaultSampleSettings;
            bool big = assetPath.Contains("music_") || assetPath.Contains("/wind") || assetPath.Contains("/finale");
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = big ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
            s.quality = 0.7f; s.preloadAudioData = true;
            ai.defaultSampleSettings = s;
        }

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/Sahara/Art/")) return;
            var mi = (ModelImporter)assetImporter;
            // The crew model keeps its material names: they are matched with crew.txt.
            mi.materialImportMode = assetPath.Contains("/Crew/") || assetPath.Contains("/Base/") || assetPath.Contains("/Gear/") || assetPath.Contains("/Cast/") || assetPath.Contains("/Fun/") || assetPath.Contains("/Tools/") ? ModelImporterMaterialImportMode.ImportStandard : ModelImporterMaterialImportMode.None;
            mi.importAnimation = false; mi.importCameras = false; mi.importLights = false;
        }
    }

    /// Turns Poly Haven folders (id.fbx, diff, nor, arm, optional alpha) into prefabs in Resources/Props.
    public static class ArtBaker
    {
        const string Root = "Assets/Sahara/", Res = Root + "Resources/";

        [MenuItem("Sahara/Rebuild Art")]
        public static void Bake()
        {
            foreach (var d in new[] { "Props", "Surfaces", "Crew", "Base", "Gear", "Cast", "Fun", "Tools" }) Directory.CreateDirectory(Res + d);
            var fabrics = Directory.GetDirectories(Root + "Art/Crew/Fabrics").Select(f => f.Replace('\\', '/'));
            var folders = Directory.GetDirectories(Root + "Art/Models").Concat(Directory.GetDirectories(Root + "Art/Textures"))
                .Select(f => f.Replace('\\', '/')).ToArray();

            // Pack textures first, import them all in one go.
            foreach (var f in folders.Concat(fabrics))
            {
                if (File.Exists(f + "/arm.jpg")) { Pack(f); AssetDatabase.DeleteAsset(f + "/arm.jpg"); File.Delete(f + "/arm.jpg"); }
                if (Directory.GetFiles(f, "alpha.*").FirstOrDefault(x => !x.EndsWith(".meta")) is string a) Cutout(f, a.Replace('\\', '/'));
                string id = Path.GetFileName(f);
                if ((id == "container_side" || id == "dense_sand" || id == "denim_fabric_03" || id == "cotton_jersey" || id == "floral_jacquard") && File.Exists(f + "/diff.jpg")) Grey(f);
            }
            AssetDatabase.Refresh();

            foreach (var f in folders)
            {
                bool model = f.Contains("/Models/");
                var mat = Material(f, model ? f + "/material.mat" : $"{Res}Surfaces/{Path.GetFileName(f)}.mat");
                if (model) Prefab(f, mat);
            }
            Models("Crew", "crew");
            Models("Base", "base");
            Models("Gear", "gear");
            Models("Cast", "cast");
            Models("Fun", "fun");
            Models("Tools", "tools");
            SandMaterial();
            Quality();
            AssetDatabase.SaveAssets();
        }

        static Texture2D Load(string path)
        {
            var t = new Texture2D(2, 2);
            t.LoadImage(File.ReadAllBytes(path));
            return t;
        }

        static void Pack(string f)
        {
            var t = Load(f + "/arm.jpg");
            var px = t.GetPixels32();
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(px[i].b, px[i].r, 0, (byte)(255 - px[i].g));
            Write(f + "/ms.png", px, t.width, t.height);
        }

        static void Cutout(string f, string alpha)
        {
            var c = Load(f + "/diff.jpg"); var a = Load(alpha);
            var px = c.GetPixels32(); var ap = a.GetPixels32();
            for (int i = 0; i < px.Length; i++) px[i].a = ap[Mathf.Min(i, ap.Length - 1)].r;
            Write(f + "/base.png", px, c.width, c.height);
            Remove(alpha); Remove(f + "/diff.jpg");
        }

        /// Neutral version that can be tinted to any colour.
        static void Grey(string f)
        {
            var t = Load(f + "/diff.jpg");
            var px = t.GetPixels();
            float avg = px.Average(p => p.grayscale), target = f.EndsWith("dense_sand") ? 0.5f : 0.78f;
            for (int i = 0; i < px.Length; i++) { float v = Mathf.Clamp01(px[i].grayscale / avg * target); px[i] = new Color(v, v, v, 1); }
            Write(f + "/grey.png", px.Select(p => (Color32)p).ToArray(), t.width, t.height);
            Remove(f + "/diff.jpg");
        }

        static void Remove(string path) { AssetDatabase.DeleteAsset(path); if (File.Exists(path)) File.Delete(path); }

        static void Write(string path, Color32[] px, int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(px); t.Apply();
            File.WriteAllBytes(path, t.EncodeToPNG());
            Object.DestroyImmediate(t);
        }

        static Texture2D Tex(string path) => AssetDatabase.LoadAssetAtPath<Texture2D>(path);

        static Material Material(string f, string path)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
            var cut = Tex(f + "/base.png");
            m.SetTexture("_BaseMap", cut ? cut : Tex(f + "/diff.jpg") ? Tex(f + "/diff.jpg") : Tex(f + "/grey.png"));
            m.SetTexture("_BumpMap", Tex(f + "/nor.jpg")); m.EnableKeyword("_NORMALMAP");
            m.SetTexture("_MetallicGlossMap", Tex(f + "/ms.png")); m.EnableKeyword("_METALLICSPECGLOSSMAP");
            m.SetTexture("_OcclusionMap", Tex(f + "/ms.png")); m.EnableKeyword("_OCCLUSIONMAP");
            m.SetFloat("_Smoothness", 0.85f);
            if (cut)
            {
                m.SetFloat("_AlphaClip", 1); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cutoff", 0.4f);
                m.SetFloat("_Cull", 0); m.renderQueue = (int)RenderQueue.AlphaTest;
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        /// Prefab with its pivot at the bottom centre, in metres.
        static void Prefab(string f, Material mat)
        {
            string id = Path.GetFileName(f);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{f}/{id}.fbx");
            if (!model) { Debug.LogError("No model in " + f); return; }
            var root = new GameObject(id);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            var rs = inst.GetComponentsInChildren<MeshRenderer>();
            foreach (var r in rs) r.sharedMaterials = Enumerable.Repeat(mat, r.sharedMaterials.Length).ToArray();
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            inst.transform.position -= new Vector3(b.center.x, b.min.y, b.center.z);
            Debug.Log($"PROP {id} size {b.size} parts {rs.Length}: {string.Join(",", rs.Take(6).Select(r => r.name))}");
            PrefabUtility.SaveAsPrefabAsset(root, $"{Res}Props/{id}.prefab");
            Object.DestroyImmediate(root);
        }

        /// Our own Blender models: one prefab per mesh in the fbx, materials from the txt beside it
        /// (name, r, g, b, smoothness, metallic, fabric folder or "-", optional glow).
        static void Models(string set, string file)
        {
            string dir = $"{Root}Art/{set}/";
            Directory.CreateDirectory(dir + "Materials");
            AssetDatabase.Refresh();
            var mats = new System.Collections.Generic.Dictionary<string, Material>();
            foreach (var line in File.ReadAllLines($"{dir}{file}.txt"))
            {
                var w = line.Split(' ');
                if (w.Length < 7) continue;
                float F(int i) => float.Parse(w[i], System.Globalization.CultureInfo.InvariantCulture);
                Material m;
                string path = $"{dir}Materials/{w[0]}.mat";
                if (w[6] != "-")
                {
                    m = Material($"{dir}Fabrics/{w[6]}", path);
                    bool grey = Tex($"{dir}Fabrics/{w[6]}/grey.png");
                    // Grey fabrics sit at 78 % brightness, so lift the tint to land on the colour we asked for.
                    m.SetColor("_BaseColor", grey ? new Color(F(1), F(2), F(3)) * 1.2f : Color.white);
                    m.SetTextureScale("_BaseMap", Vector2.one * (w[6] == "floral_jacquard" ? 0.8f : 0.6f));
                    m.SetFloat("_BumpScale", 1.4f);
                }
                else
                {
                    m = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
                    m.SetColor("_BaseColor", new Color(F(1), F(2), F(3)));
                    m.SetFloat("_Smoothness", F(4));
                    m.SetFloat("_Metallic", F(5));
                    if (w.Length > 7 && F(7) > 0)
                    {
                        m.EnableKeyword("_EMISSION");
                        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                        m.SetColor("_EmissionColor", new Color(F(1), F(2), F(3)).linear * F(7));
                    }
                    if (w[0].StartsWith("glass")) SeeThrough(m, 0.22f);
                    if (w[0] == "beam") SeeThrough(m, 0.16f);
                }
                EditorUtility.SetDirty(m);
                mats[w[0]] = m;
            }

            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{dir}{file}.fbx");
            foreach (var part in model.GetComponentsInChildren<MeshRenderer>())
            {
                var root = new GameObject(part.name);
                var copy = Object.Instantiate(part.gameObject, root.transform);
                copy.name = "Mesh";
                copy.transform.SetPositionAndRotation(part.transform.position, part.transform.rotation);
                copy.transform.localScale = part.transform.lossyScale;
                var r = copy.GetComponent<MeshRenderer>();
                r.sharedMaterials = part.sharedMaterials.Select(m =>
                {
                    if (m && mats.TryGetValue(m.name, out var own)) return own;
                    Debug.LogError($"Model part {part.name} has an unknown material {(m ? m.name : "none")}");
                    return mats["white"];
                }).ToArray();
                Debug.Log($"MODEL {part.name} center {r.bounds.center} size {r.bounds.size}");
                PrefabUtility.SaveAsPrefabAsset(root, $"{Res}{set}/{part.name}.prefab");
                Object.DestroyImmediate(root);
            }
        }

        static void SeeThrough(Material m, float alpha)
        {
            var c = m.GetColor("_BaseColor"); c.a = alpha; m.SetColor("_BaseColor", c);
            m.SetFloat("_Surface", 1); m.SetFloat("_ZWrite", 0);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetShaderPassEnabled("ShadowCaster", false);
            m.renderQueue = (int)RenderQueue.Transparent;
        }

        static void SandMaterial()
        {
            const string path = Res + "Surfaces/Sand.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(Shader.Find("Sahara/Sand")); AssetDatabase.CreateAsset(m, path); }
            const string t = Root + "Art/Textures/";
            m.SetTexture("_Grain", Tex(t + "dense_sand/grey.png"));
            m.SetTexture("_GrainN", Tex(t + "dense_sand/nor.jpg"));
            m.SetTexture("_MidN", Tex(t + "sand_03/nor.jpg"));
            EditorUtility.SetDirty(m);
        }

        static void Quality()
        {
            var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
            if (!rp) return;
            rp.shadowDistance = 90;
            rp.mainLightShadowmapResolution = 4096;
            EditorUtility.SetDirty(rp);
        }
    }
}

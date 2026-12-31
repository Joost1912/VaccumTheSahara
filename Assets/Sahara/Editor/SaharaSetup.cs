using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Sahara.EditorTools
{
    /// Creates Assets/Sahara/Sahara.unity once and opens it if you are still in the template scene.
    public static class SaharaSetup
    {
        public const string ScenePath = "Assets/Sahara/Sahara.unity";
        const string SkyPath = "Assets/Sahara/SaharaSky.mat", VolumePath = "Assets/Sahara/SaharaLook.asset";

        [InitializeOnLoadMethod]
        static void AutoSetup()
        {
            if (!Application.isBatchMode) EditorApplication.delayCall += ListScene;
            if (Application.isBatchMode || SessionState.GetBool("SaharaSceneShown", false)) return;
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                // Only once per editor session, and only after the reload that scheduled it survived.
                SessionState.SetBool("SaharaSceneShown", true);
                var active = SceneManager.GetActiveScene();
                bool untouched = !active.isDirty && (active.path == "" || active.path.EndsWith("SampleScene.unity"));
                if (untouched && File.Exists(ScenePath)) EditorSceneManager.OpenScene(ScenePath);
                else if (untouched) CreateScene();
                else if (!File.Exists(ScenePath)) Debug.Log("Vacuum the Sahara: use the menu 'Sahara > Create Scene' to create the game scene.");
            };
        }

        /// "Back to the main menu" and builds only work with scenes on this list.
        static void ListScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(ScenePath)) return;
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (list.Exists(x => x.path == ScenePath && x.enabled)) return;
            list.RemoveAll(x => x.path == ScenePath);
            list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        /// Finds the brightest spot of the sky picture, so shadows match the visible sun.
        static Vector3 SunDirection(string path)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.isReadable = true; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.SaveAndReimport();
            var t = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            var px = t.GetPixels();
            int best = 0; float max = 0;
            for (int i = px.Length / 2; i < px.Length; i++) { float l = px[i].grayscale; if (l > max) { max = l; best = i; } }
            float lon = (0.5f - (best % t.width + 0.5f) / t.width) * 2 * Mathf.PI;
            float lat = (1 - (best / t.width + 0.5f) / t.height) * Mathf.PI;
            ti.isReadable = false; ti.textureCompression = TextureImporterCompression.CompressedHQ; ti.SaveAndReimport();
            var dir = new Vector3(Mathf.Cos(lon) * Mathf.Sin(lat), Mathf.Cos(lat), Mathf.Sin(lon) * Mathf.Sin(lat));
            Debug.Log("Sun direction " + dir);
            return dir;
        }

        /// Shows the ending without cleaning for hours. The world on disk stays as it is.
        [MenuItem("Sahara/Preview Finale (while playing)")]
        static void PreviewFinale()
        {
            var g = Object.FindFirstObjectByType<SaharaGame>();
            g.Save(true); g.Rehearsal = true; g.World.Done = true;
            g.Finale.Begin();
        }

        [MenuItem("Sahara/Preview Finale (while playing)", true)]
        static bool CanPreviewFinale() => Application.isPlaying && Object.FindFirstObjectByType<SaharaGame>() is { Playing: true, Finale: { Running: false } };

        /// For trying things out: this world gets a lot of money and a shop without percent limits.
        [MenuItem("Sahara/Test Mode: Money and Open Shop (while playing)")]
        static void TestMode()
        {
            var g = Object.FindFirstObjectByType<SaharaGame>();
            g.World.Free = g.Upgrades.Free = true; g.Player.AddMoney(10000000000);
        }

        [MenuItem("Sahara/Test Mode: Money and Open Shop (while playing)", true)]
        static bool CanTestMode() => Application.isPlaying && Object.FindFirstObjectByType<SaharaGame>() is { Playing: true };

        [MenuItem("Sahara/Create Scene")]
        static void CreateFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath)) EditorSceneManager.OpenScene(ScenePath);
            else CreateScene();
        }

        public static void CreateScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            var hdr = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Sahara/Art/Sky/sky.hdr");
            const float skyTurn = 0;
            sun.transform.rotation = Quaternion.LookRotation(-SunDirection("Assets/Sahara/Art/Sky/sky.hdr"));
            sun.color = new Color(1f, 0.90f, 0.74f);
            sun.intensity = 2.3f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.85f;

            var sky = new Material(Shader.Find("Skybox/Panoramic"));
            sky.SetTexture("_MainTex", hdr);
            sky.SetFloat("_Mapping", 1);
            sky.DisableKeyword("_MAPPING_6_FRAMES_LAYOUT");
            sky.SetFloat("_Rotation", skyTurn);
            sky.SetColor("_Tint", new Color(0.55f, 0.51f, 0.47f));
            sky.SetFloat("_Exposure", 1.1f);
            AssetDatabase.CreateAsset(sky, SkyPath);

            RenderSettings.skybox = sky;
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.66f, 0.82f);
            RenderSettings.ambientEquatorColor = new Color(0.72f, 0.55f, 0.42f);
            RenderSettings.ambientGroundColor = new Color(0.45f, 0.28f, 0.16f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.86f, 0.78f, 0.69f);
            RenderSettings.fogDensity = 0.0022f;

            var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            cam.gameObject.AddComponent<AudioListener>();
            cam.fieldOfView = 65; cam.nearClipPlane = 0.1f; cam.farClipPlane = 1500;
            cam.transform.position = new Vector3(0, 5, -14);
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, VolumePath);
            var tone = profile.Add<Tonemapping>(); tone.mode.Override(TonemappingMode.Neutral);
            var bloom = profile.Add<Bloom>(); bloom.intensity.Override(0.35f); bloom.threshold.Override(1.05f);
            var color = profile.Add<ColorAdjustments>(); color.saturation.Override(6); color.contrast.Override(8);
            var vig = profile.Add<Vignette>(); vig.intensity.Override(0.2f);
            foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);
            var volume = new GameObject("Look").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;

            new GameObject("Vacuum the Sahara").AddComponent<SaharaGame>();
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("Vacuum the Sahara: scene ready, press Play.");
        }
    }
}

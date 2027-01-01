using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sahara
{
    /// Little photographs of 3D models for the inventory. Each is taken once and kept.
    public static class Icons
    {
        static readonly Dictionary<string, RenderTexture> taken = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => taken.Clear();

        public static Texture Of(string path, float yaw = 145, Material skin = null)
        {
            string key = path + (skin ? skin.color.ToString() : "");
            if (taken.TryGetValue(key, out var rt) && rt && rt.IsCreated()) return rt;
            var stage = Kit.Group(null, "Photo", new(300, 820, 0));
            var m = Kit.Model(stage, path, Vector3.zero);
            if (skin) Mascots.Dye(m, skin);
            if (path == "Tools/Tool4") Kit.Model(m, "Tools/Bag4", new(0, -0.035f, 0.42f), new(110, 0, 0)).localScale = new(0.8f, 1, 0.8f);

            var sun = RenderSettings.sun ? RenderSettings.sun.transform.forward : Vector3.forward;
            sun.y = 0; sun = Quaternion.Euler(0, 25, 0) * (sun.sqrMagnitude < 0.01f ? Vector3.forward : sun.normalized);
            m.localRotation = Quaternion.LookRotation(sun) * Quaternion.Euler(0, yaw, 0);
            var rs = m.GetComponentsInChildren<Renderer>();
            var box = rs[0].bounds;
            foreach (var r in rs) box.Encapsulate(r.bounds);
            float size = Mathf.Max(box.extents.y, new Vector2(box.extents.x, box.extents.z).magnitude * 0.85f);
            foreach (var t in stage.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = UpgradeMenu.StageLayer;

            var cam = new GameObject("Photographer").AddComponent<Camera>();
            cam.transform.SetParent(stage, false);
            cam.transform.position = box.center - sun * 6 + Vector3.up * 2.2f; cam.transform.LookAt(box.center);
            cam.enabled = false; cam.orthographic = true; cam.orthographicSize = size * 1.12f; cam.nearClipPlane = 0.5f; cam.farClipPlane = 14;
            cam.cullingMask = 1 << UpgradeMenu.StageLayer; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.clear; cam.allowHDR = false;
            var extra = cam.GetUniversalAdditionalCameraData(); extra.renderShadows = false; extra.renderPostProcessing = false;
            rt = new RenderTexture(160, 160, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = key };
            cam.targetTexture = rt; cam.Render(); cam.targetTexture = null;
            stage.gameObject.SetActive(false); Object.Destroy(stage.gameObject);
            return taken[key] = rt;
        }
    }
}

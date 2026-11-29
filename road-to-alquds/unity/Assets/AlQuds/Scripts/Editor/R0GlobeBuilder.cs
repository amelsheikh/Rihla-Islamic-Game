using System.IO;
using CesiumForUnity;
using Rihla;
using Rihla.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AlQuds.EditorTools
{
    /// <summary>
    /// Road to AlQuds &gt; Build R0 Globe: builds Assets/Scenes/R0_Globe.unity, the opening globe, with the shared
    /// core's content library and bilingual interface. The tileset's source and token are set at run time from the
    /// git-ignored StreamingAssets file, so the scene holds no key.
    /// </summary>
    public static class R0GlobeBuilder
    {
        public const string ConfigPath = "Assets/AlQuds/Resources/" + CoreConfig.ResourceName + ".asset";
        const string Materials = "Assets/AlQuds/Materials/";
        public static string ScenePath => CoreConfig.Scenes + "R0_Globe.unity";

        [MenuItem("Road to AlQuds/Build R0 Globe")]
        public static void Build()
        {
            EnsureConfig();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.6f; sun.shadows = LightShadows.None;
            sun.color = new Color(1f, 0.97f, 0.92f);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.37f, 0.42f);
            RenderSettings.fog = false;

            // The georeference at the Earth's centre: the whole globe is in view, so no local origin is needed.
            var geoGo = new GameObject("CesiumGeoreference (Earth centre)");
            var geo = geoGo.AddComponent<CesiumGeoreference>();
            geo.originPlacement = CesiumGeoreferenceOriginPlacement.TrueOrigin;

            var tilesGo = new GameObject("Google Photorealistic 3D Tiles");
            tilesGo.transform.SetParent(geoGo.transform, false);
            var tiles = tilesGo.AddComponent<Cesium3DTileset>();
            tiles.tilesetSource = CesiumDataSource.FromUrl;
            tiles.url = "";                   // set at run time from the git-ignored token file
            tiles.showCreditsOnScreen = true;  // Google and Cesium ion require their credits on screen
            tiles.maximumScreenSpaceError = 16f;
            tiles.updateInEditor = false;

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 100000f; cam.farClipPlane = 60000000f; cam.fieldOfView = 34f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.012f, 0.016f, 0.035f);
            camGo.AddComponent<AudioListener>();
            var view = camGo.AddComponent<GlobeView>();
            view.georeference = geo; view.tileset = tiles; view.sun = sun;
            view.pinMaterial = Unlit("Pin", new Color(0.96f, 0.93f, 0.87f));
            view.alqudsMaterial = Unlit("Pin AlQuds", new Color(0.98f, 0.78f, 0.28f));

            RihlaUIBuilder.AddContent();
            RihlaUIBuilder.AddUI();
            AddGameContent();

            Directory.CreateDirectory(CoreConfig.Scenes);
            EditorSceneManager.SaveScene(scene, ScenePath);
            UpdateBuildSettings();
            Debug.Log("[AlQuds] R0 Globe built: " + ScenePath);
        }

        [MenuItem("Road to AlQuds/Build for Windows")]
        public static void Windows() => RihlaBuild.BuildWindows(new[] { ScenePath, R1HomeBuilder.ScenePath }, "../Builds/Windows/RoadToAlQuds.exe");

        /// <summary>The globe first, then the home: the scenes that exist.</summary>
        public static void UpdateBuildSettings() =>
            EditorBuildSettings.scenes = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(
                System.Linq.Enumerable.Where(new[] { ScenePath, R1HomeBuilder.ScenePath }, File.Exists), p => new EditorBuildSettingsScene(p, true)));

        /// <summary>This game's own content (home.json, nanabook.json, letters.json) beside the core's.</summary>
        public static GameContent AddGameContent()
        {
            var c = new GameObject("Game content").AddComponent<GameContent>();
            string dir = CoreConfig.Content;
            c.home = AssetDatabase.LoadAssetAtPath<TextAsset>(dir + "home.json");
            c.nanabook = AssetDatabase.LoadAssetAtPath<TextAsset>(dir + "nanabook.json");
            c.letters = AssetDatabase.LoadAssetAtPath<TextAsset>(dir + "letters.json");
            return c;
        }

        /// <summary>The shared core's settings for this game (its folders, save key, and Rihla's menus off).</summary>
        public static void EnsureConfig()
        {
            if (AssetDatabase.LoadAssetAtPath<CoreConfig>(ConfigPath)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
            var c = ScriptableObject.CreateInstance<CoreConfig>();
            c.gameName = "AlQuds";
            c.gameRoot = "Assets/AlQuds/";
            c.saveKey = "roadtoalquds.save.v1";
            c.showJourneyInMenu = false;
            c.rihlaBuilderMenus = false;
            AssetDatabase.CreateAsset(c, ConfigPath);
            AssetDatabase.SaveAssets();
            Debug.LogWarning("[AlQuds] created " + ConfigPath + "; if this build used Rihla's folders, run the menu again.");
        }

        static Material Unlit(string name, Color color)
        {
            Directory.CreateDirectory(Materials);
            string path = Materials + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssets();
            return m;
        }
    }
}

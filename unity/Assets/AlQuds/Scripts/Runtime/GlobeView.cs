using System;
using System.Collections.Generic;
using System.IO;
using CesiumForUnity;
using Newtonsoft.Json.Linq;
using Rihla;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace AlQuds
{
    /// <summary>
    /// R0, the opening: the whole Earth on Google's photorealistic 3D tiles (through Cesium ion), slowly turning, with
    /// the title in both languages, small pins for the home cities of content/places.json named in the current
    /// language, AlQuds marked in gold, and "Begin the journey". Choosing a city is M1a; for now the button only says
    /// so. The Cesium ion token is read at run time from the git-ignored StreamingAssets file named in CoreConfig.
    /// "-shot file.png" (with "-shotat seconds") saves a screenshot of the build, for the progress report.
    /// </summary>
    public class GlobeView : MonoBehaviour
    {
        public CesiumGeoreference georeference;
        public Cesium3DTileset tileset;
        public Light sun;
        public Material pinMaterial, alqudsMaterial;
        [Tooltip("Seconds for one full turn of the globe.")] public float secondsPerTurn = 360f;
        [Tooltip("The camera's distance from the Earth's centre, in Earth radii.")] public float distanceRadii = 5.2f;
        [Tooltip("The latitude the camera looks down from.")] public float viewLatitude = 22f;
        [Tooltip("The longitude the camera starts above: AlQuds (35 E) starts just west of the centre and turns towards it.")] public float startLongitude = 52f;
        [Tooltip("Degrees the camera looks above the Earth's centre, leaving the top of the screen for the title.")] public float lookAbove = 3.5f;
        [Tooltip("Pin size as a share of the distance to the camera.")] public float pinSize = 0.0075f;

        /// <summary>Google Photorealistic 3D Tiles as served by Cesium ion (as in Rihla's flyover).</summary>
        public const long IonGoogleTilesAsset = 2275207;
        const double EarthRadius = 6378137.0;

        class Pin { public string id; public JToken name; public double3 ecef; public Transform t; public Label label; public bool alquds; }
        readonly List<Pin> pins = new List<Pin>();
        VisualElement layer, titleBox, pinLabels; Label title, titleOther, subtitle, message; Button begin;
        double longitude; float titleHidden, shotAt = 25f; string shotPath;
        Camera cam;

        void Awake()
        {
            cam = GetComponent<Camera>();
            longitude = startLongitude;
            string ion = ReadSecret(CoreConfig.Current.cesiumIonTokenFile), key = ReadSecret(CoreConfig.Current.googleMapsKeyFile);
            if (ion.Length > 0)
            {
                tileset.ionAccessToken = ion;
                tileset.ionAssetID = IonGoogleTilesAsset;
                tileset.tilesetSource = CesiumDataSource.FromCesiumIon;
            }
            else if (key.Length > 0)
            {
                tileset.tilesetSource = CesiumDataSource.FromUrl;
                tileset.url = "https://tile.googleapis.com/v1/3dtiles/root.json?key=" + key;
            }
            else Debug.LogWarning($"[AlQuds] No map key: put a Cesium ion token in StreamingAssets/{CoreConfig.Current.cesiumIonTokenFile}");

            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-shot") shotPath = args[i + 1];
                if (args[i] == "-shotat") float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out shotAt);
            }
        }

        static string ReadSecret(string file)
        {
            if (string.IsNullOrEmpty(file)) return "";
            string path = Path.Combine(Application.streamingAssetsPath, file);
            return File.Exists(path) ? File.ReadAllText(path).Trim() : "";
        }

        void Start()
        {
            var ui = RihlaUI.Instance;
            if (ui) { ui.SetHudVisible(false); BuildUi(ui); }
            BuildPins();
            Lang.Changed += Relabel;
            Relabel();
            Place();
        }

        void OnDestroy() => Lang.Changed -= Relabel;

        // ------------------------------------------------------------------ the interface

        void BuildUi(RihlaUI ui)
        {
            Color gold = new Color(0.91f, 0.78f, 0.42f), ink = new Color(0.96f, 0.93f, 0.87f), soft = new Color(0.85f, 0.82f, 0.75f);
            layer = new VisualElement { pickingMode = PickingMode.Ignore };
            layer.style.position = Position.Absolute; layer.style.left = layer.style.right = layer.style.top = layer.style.bottom = 0;

            pinLabels = new VisualElement { pickingMode = PickingMode.Ignore };
            pinLabels.style.position = Position.Absolute; pinLabels.style.left = pinLabels.style.right = pinLabels.style.top = pinLabels.style.bottom = 0;
            layer.Add(pinLabels);

            // The title in the current language, the other language under it, then the subtitle.
            titleBox = new VisualElement { pickingMode = PickingMode.Ignore };
            titleBox.style.position = Position.Absolute; titleBox.style.top = 18;
            titleBox.style.left = new Length(50, LengthUnit.Percent); titleBox.style.translate = new Translate(new Length(-50, LengthUnit.Percent), 0);
            titleBox.style.alignItems = Align.Center;
            title = Centered(ui.Text("", 56, true, gold)); titleOther = Centered(ui.Text("", 26, false, ink)); subtitle = Centered(ui.Text("", 22, false, soft));
            title.style.unityTextOutlineColor = new Color(0f, 0f, 0f, 0.6f); title.style.unityTextOutlineWidth = 0.6f;
            titleOther.style.marginTop = -10; subtitle.style.marginTop = -4;
            titleBox.Add(title); titleBox.Add(titleOther); titleBox.Add(subtitle);
            layer.Add(titleBox);

            // "Begin the journey", above Google's and Cesium's credits.
            begin = new Button(Begin);
            begin.style.position = Position.Absolute; begin.style.bottom = 64;
            begin.style.left = new Length(50, LengthUnit.Percent); begin.style.translate = new Translate(new Length(-50, LengthUnit.Percent), 0);
            begin.style.unityFontDefinition = FontDefinition.FromFont(ui.bold ? ui.bold : ui.regular);
            begin.style.unityTextGenerator = TextGeneratorType.Advanced;
            begin.style.fontSize = 26; begin.style.color = new Color(0.17f, 0.13f, 0.09f);
            begin.style.backgroundColor = gold;
            begin.style.paddingLeft = begin.style.paddingRight = 34; begin.style.paddingTop = begin.style.paddingBottom = 10;
            begin.style.borderTopLeftRadius = begin.style.borderTopRightRadius = begin.style.borderBottomLeftRadius = begin.style.borderBottomRightRadius = 24;
            begin.style.borderTopWidth = begin.style.borderBottomWidth = begin.style.borderLeftWidth = begin.style.borderRightWidth = 2;
            begin.style.borderTopColor = begin.style.borderBottomColor = begin.style.borderLeftColor = begin.style.borderRightColor = new Color(1f, 0.95f, 0.8f);
            layer.Add(begin);

            // A small line under the button saying what the pins are.
            message = Centered(ui.Text("", 16, false, soft));
            message.style.position = Position.Absolute; message.style.bottom = 40;
            message.style.left = new Length(50, LengthUnit.Percent); message.style.translate = new Translate(new Length(-50, LengthUnit.Percent), 0);
            layer.Add(message);

            ui.AddLayer(layer);
        }

        static Label Centered(Label l) { l.AddToClassList("center"); l.style.unityTextAlign = TextAnchor.MiddleCenter; return l; }

        void Begin()
        {
            // Choosing a home city is the next step (M1a). For now: a banner, with the title out of its way.
            var ui = RihlaUI.Instance; if (!ui) return;
            ui.Banner(Lang.T("globe.coming"), Lang.T("globe.comingSub"), 4f);
            titleHidden = 4f;
        }

        void Relabel()
        {
            var lib = ContentLibrary.Instance;
            if (title != null && lib)
            {
                string other = Lang.Arabic ? "en" : "ar";
                title.text = Lang.T("title");
                titleOther.text = lib.T("title", other);
                subtitle.text = Lang.T("subtitle");
                begin.text = Lang.T("start");
                message.text = Lang.T("globe.homes");
            }
            foreach (var p in pins) if (p.label != null) p.label.text = Lang.Pick(p.name);
        }

        // ------------------------------------------------------------------ pins

        void BuildPins()
        {
            var places = ContentLibrary.Instance ? ContentLibrary.Instance.Places : null;
            if (places == null) { Debug.LogWarning("[AlQuds] places.json is missing"); return; }
            foreach (var c in places["homeCities"] ?? new JArray()) AddPin(c, false);
            foreach (var c in places["journey"] ?? new JArray()) if ((string)c["id"] == "alquds") AddPin(c, true);
            Debug.Log($"[AlQuds] globe: {pins.Count} pins ({pins.Count - 1} home cities and AlQuds)");
        }

        void AddPin(JToken c, bool alquds)
        {
            var p = new Pin { id = (string)c["id"], name = c["name"], alquds = alquds };
            p.ecef = CesiumWgs84Ellipsoid.LongitudeLatitudeHeightToEarthCenteredEarthFixed(new double3((double)c["lon"], (double)c["lat"], 30000.0));
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Pin: " + p.id;
            Destroy(go.GetComponent<Collider>());
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = alquds ? alqudsMaterial : pinMaterial;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            go.transform.SetParent(transform.parent, false);
            p.t = go.transform;
            if (pinLabels != null)
            {
                var ui = RihlaUI.Instance;
                p.label = ui.Text("", alquds ? 20 : 15, alquds, alquds ? new Color(0.98f, 0.86f, 0.5f) : new Color(0.96f, 0.93f, 0.87f));
                p.label.AddToClassList("center");
                p.label.style.position = Position.Absolute; p.label.style.whiteSpace = WhiteSpace.NoWrap;
                p.label.style.backgroundColor = new Color(0.05f, 0.04f, 0.03f, 0.6f);
                p.label.style.paddingLeft = p.label.style.paddingRight = 6; p.label.style.paddingTop = p.label.style.paddingBottom = 1;
                p.label.style.borderTopLeftRadius = p.label.style.borderTopRightRadius = p.label.style.borderBottomLeftRadius = p.label.style.borderBottomRightRadius = 5;
                pinLabels.Add(p.label);
            }
            pins.Add(p);
        }

        // ------------------------------------------------------------------ per frame

        Vector3 ToUnity(double3 ecef) => (Vector3)(float3)math.mul(georeference.ecefToLocalMatrix, new double4(ecef, 1.0)).xyz;
        Vector3 DirToUnity(double3 dir) => ((Vector3)(float3)math.mul(georeference.ecefToLocalMatrix, new double4(dir, 0.0)).xyz).normalized;

        void Update()
        {
            longitude -= 360.0 / secondsPerTurn * Time.deltaTime;
            Place();
            if (titleBox != null)
            {
                if (titleHidden > 0f) titleHidden -= Time.deltaTime;
                float target = titleHidden > 0f ? 0f : 1f;
                titleBox.style.opacity = Mathf.MoveTowards(titleBox.resolvedStyle.opacity, target, Time.deltaTime * 3f);
            }
            if (shotPath != null && Time.timeSinceLevelLoad > shotAt)
            {
                ScreenCapture.CaptureScreenshot(shotPath);
                Debug.Log($"[AlQuds] screenshot ({Lang.Current}): {shotPath}");
                shotPath = null;
            }
        }

        static bool Under(VisualElement e, Vector2 at) => e.resolvedStyle.opacity > 0.5f && e.worldBound.Contains(at);

        /// <summary>The camera circles the polar axis at a fixed latitude, so the Earth seems to turn under it.</summary>
        void Place()
        {
            double h = (distanceRadii - 1.0) * EarthRadius;
            double3 camEcef = CesiumWgs84Ellipsoid.LongitudeLatitudeHeightToEarthCenteredEarthFixed(new double3(longitude, viewLatitude, h));
            Vector3 centre = ToUnity(double3.zero), north = DirToUnity(new double3(0, 0, 1));
            transform.position = ToUnity(camEcef);
            transform.LookAt(centre, north);
            transform.Rotate(-lookAbove, 0f, 0f, Space.Self);
            if (sun) sun.transform.rotation = Quaternion.LookRotation(centre - transform.position + transform.right * (float)EarthRadius * 1.2f + north * (float)EarthRadius * 0.8f, north);

            Vector3 toCam = transform.position - centre;
            float pulse = 1f + 0.18f * Mathf.Sin(Time.time * 2.4f);
            IPanel panel = layer?.panel;
            foreach (var p in pins)
            {
                Vector3 pos = ToUnity(p.ecef);
                p.t.position = pos;
                float d = Vector3.Distance(pos, transform.position);
                p.t.localScale = Vector3.one * d * pinSize * (p.alquds ? 1.7f * pulse : 1f);
                // A pin shows only on the side of the Earth facing the camera.
                bool visible = Vector3.Dot(pos - centre, toCam) > (float)(EarthRadius * EarthRadius) * 1.02f;
                p.t.gameObject.SetActive(visible);
                if (p.label == null || panel == null) continue;
                Vector3 sp = cam.WorldToScreenPoint(pos);
                Vector2 at = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(sp.x, Screen.height - sp.y));
                // Names are not drawn under the title or the button.
                bool show = visible && sp.z > 0 && !begin.worldBound.Contains(at + new Vector2(0f, 16f)) && !Under(titleBox, at) && !Under(message, at + new Vector2(0f, 12f));
                p.label.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
                if (!show) continue;
                p.label.style.left = at.x - p.label.resolvedStyle.width * 0.5f;
                p.label.style.top = at.y + (p.alquds ? 14f : 9f);
            }
        }
    }
}

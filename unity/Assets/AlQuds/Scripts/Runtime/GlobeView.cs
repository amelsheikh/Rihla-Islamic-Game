using System;
using System.Collections.Generic;
using System.IO;
using CesiumForUnity;
using Newtonsoft.Json.Linq;
using Rihla;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AlQuds
{
    /// <summary>
    /// R0, the opening: the whole Earth on Google's photorealistic 3D tiles (through Cesium ion), slowly turning, with
    /// the title in both languages, pins for the home cities of content/places.json and AlQuds in gold.
    /// M1a: "Begin the journey" asks, in this order, boy or girl (first, so all later Arabic can follow it), a name,
    /// the home city (click a pin or choose from the list; the globe turns to face it), the story (family from
    /// Palestine or friend of AlQuds) and who is playing (child or explorer), saves the profile and goes home (R1_Home).
    /// City names are placed so they never overlap: a name that would cover another is moved below, above or beside its
    /// pin, or left out (it shows when the pointer is over the pin, or when the city is chosen).
    /// "-shot file.png" (with "-shotat seconds") saves a screenshot; "-autoplay" answers every question by itself.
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
        public string homeScene = "R1_Home";

        /// <summary>Google Photorealistic 3D Tiles as served by Cesium ion (as in Rihla's flyover).</summary>
        public const long IonGoogleTilesAsset = 2275207;
        const double EarthRadius = 6378137.0;

        class Pin { public string id; public JToken name; public double3 ecef; public double lon, lat; public Transform t; public Label label; public bool alquds; public Vector2 screen; public bool onScreen; }
        readonly List<Pin> pins = new List<Pin>();
        VisualElement layer, titleBox, pinLabels, panel; Label title, titleOther, subtitle, message; Button begin;
        double longitude; float latitude, titleHidden, shotAt = 25f; string shotPath;
        Camera cam; RihlaUI ui; MaterialPropertyBlock mpb;

        enum Step { Title, Gender, Name, City, Story, Layer, Leaving }
        Step step = Step.Title;
        Pin hovered, chosen;
        double? targetLon; float targetLat;
        TextField nameField;
        float autoTimer;

        void Awake()
        {
            cam = GetComponent<Camera>();
            longitude = startLongitude; latitude = viewLatitude;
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
            ui = RihlaUI.Instance;
            mpb = new MaterialPropertyBlock();
            _ = Profile.Current; // reads the profile and applies boy or girl to the core's Arabic
            if (ui) { ui.SetHudVisible(false); BuildUi(); }
            BuildPins();
            Lang.Changed += Relabel;
            Relabel();
            Place();
        }

        void OnDestroy() => Lang.Changed -= Relabel;

        // ------------------------------------------------------------------ the title

        void BuildUi()
        {
            layer = UiKit.Layer();
            pinLabels = UiKit.Layer();
            layer.Add(pinLabels);

            // The title in the current language, the other language under it, then the subtitle.
            titleBox = new VisualElement { pickingMode = PickingMode.Ignore };
            titleBox.style.position = Position.Absolute; titleBox.style.top = 18;
            titleBox.style.left = new Length(50, LengthUnit.Percent); titleBox.style.translate = new Translate(new Length(-50, LengthUnit.Percent), 0);
            titleBox.style.alignItems = Align.Center;
            title = UiKit.Centered(ui.Text("", 56, true, UiKit.Gold)); titleOther = UiKit.Centered(ui.Text("", 26, false, UiKit.Ink)); subtitle = UiKit.Centered(ui.Text("", 22, false, UiKit.Soft));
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
            begin.style.fontSize = 26; begin.style.color = UiKit.Dark;
            begin.style.backgroundColor = UiKit.Gold;
            UiKit.Pad(begin, 10, 34); UiKit.Round(begin, 24); UiKit.Border(begin, 2, new Color(1f, 0.95f, 0.8f));
            layer.Add(begin);

            message = UiKit.Centered(ui.Text("", 16, false, UiKit.Soft));
            message.style.position = Position.Absolute; message.style.bottom = 40;
            message.style.left = new Length(50, LengthUnit.Percent); message.style.translate = new Translate(new Length(-50, LengthUnit.Percent), 0);
            layer.Add(message);

            // The questions of M1a: one card at a time, beside the globe (on the left in Arabic).
            panel = new VisualElement(); panel.style.position = Position.Absolute; panel.style.top = 70; panel.style.bottom = 40;
            panel.style.justifyContent = Justify.Center; panel.style.display = DisplayStyle.None;
            layer.Add(panel);

            ui.AddLayer(layer);
        }

        void Begin()
        {
            if (step != Step.Title) return;
            Debug.Log("[AlQuds] begin the journey");
            Go(Step.Gender);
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
            if (step != Step.Title && step != Step.Leaving) Go(step); // rebuild the open card in the new language
        }

        // ------------------------------------------------------------------ M1a: the questions

        void Go(Step s)
        {
            string typed = nameField?.value;
            step = s;
            if (panel == null) return;
            bool asking = s != Step.Title;
            titleBox.style.display = begin.style.display = message.style.display = asking ? DisplayStyle.None : DisplayStyle.Flex;
            panel.style.display = asking && s != Step.Leaving ? DisplayStyle.Flex : DisplayStyle.None;
            panel.style.left = Lang.Arabic ? 30 : StyleKeyword.Auto; panel.style.right = Lang.Arabic ? StyleKeyword.Auto : 30;
            panel.Clear(); nameField = null;
            var p = Profile.Current;
            var card = UiKit.Card(380); panel.Add(card);
            void Heading(string key) { var h = ui.Text(Lang.T(key), 26, true, UiKit.Gold); h.style.marginBottom = 8; card.Add(h); }
            void Back(Step to) { var b = UiKit.Button(ui, Lang.T("back"), () => Go(to), false, null, 16); b.style.marginTop = 12; card.Add(b); }

            switch (s)
            {
                case Step.Gender:
                    Heading("who.prompt");
                    card.Add(Choice("who.boy", null, p.gender == "boy" && p.chosen, () => { p.gender = "boy"; p.Save(); Next(Step.Name); }));
                    card.Add(Choice("who.girl", null, p.gender == "girl" && p.chosen, () => { p.gender = "girl"; p.Save(); Next(Step.Name); }));
                    Back(Step.Title);
                    break;
                case Step.Name:
                    Heading("name.prompt");
                    nameField = new TextField { value = typed ?? (string.IsNullOrEmpty(p.name) ? p.DisplayName : p.name), maxLength = 20 };
                    nameField.style.fontSize = 24; nameField.style.marginTop = 6; nameField.style.marginBottom = 6;
                    nameField.style.unityFontDefinition = FontDefinition.FromFont(ui.regular);
                    nameField.Q(TextField.textInputUssName).style.unityTextGenerator = TextGeneratorType.Advanced;
                    nameField.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) SaveName(); });
                    card.Add(nameField);
                    card.Add(ui.Text(Lang.T("name.hint"), 15, false, UiKit.Soft));
                    card.Add(UiKit.Button(ui, Lang.T("next"), SaveName, true));
                    Back(Step.Gender);
                    nameField.schedule.Execute(() => nameField.Focus());
                    break;
                case Step.City:
                    Heading("globe.prompt");
                    card.Add(ui.Text(Lang.T("globe.click"), 16, false, UiKit.Soft));
                    card.Add(ui.Text(Lang.T("globe.list"), 16, false, UiKit.Soft));
                    var list = new ScrollView(ScrollViewMode.Vertical); list.style.maxHeight = 300; list.style.marginTop = 4;
                    foreach (var pin in pins)
                    {
                        if (pin.alquds) continue;
                        var pp = pin;
                        var b = UiKit.Button(ui, Lang.Pick(pin.name), () => Choose(pp), false, null, 18);
                        b.style.marginTop = b.style.marginBottom = 2; UiKit.Pad(b, 4, 12);
                        UiKit.SetSelected(b, chosen == pin);
                        list.Add(b);
                    }
                    card.Add(list);
                    var ok = UiKit.Button(ui, Lang.T("globe.choose"), () => { if (chosen != null) { p.city = chosen.id; p.Save(); Next(Step.Story); } }, true);
                    ok.SetEnabled(chosen != null);
                    card.Add(ok);
                    Back(Step.Name);
                    break;
                case Step.Story:
                    Heading("story.prompt");
                    card.Add(Choice("story.family", "story.familyHelp", p.story == "family", () => { p.story = "family"; p.Save(); Next(Step.Layer); }));
                    card.Add(Choice("story.friend", "story.friendHelp", p.story == "friend", () => { p.story = "friend"; p.Save(); Next(Step.Layer); }));
                    Back(Step.City);
                    break;
                case Step.Layer:
                    Heading("layer.prompt");
                    card.Add(Choice("layer.child", "layer.childHelp", p.chosen && p.layer == "child", () => { p.layer = "child"; Finish(); }));
                    card.Add(Choice("layer.adult", "layer.adultHelp", p.chosen && p.layer == "adult", () => { p.layer = "adult"; Finish(); }));
                    Back(Step.Story);
                    break;
            }
            foreach (var l in card.Query<Label>().ToList())
                if (!l.ClassListContains("center")) l.style.unityTextAlign = Lang.Arabic ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
            GameContent.Shot("m1a-" + s.ToString().ToLowerInvariant());
        }

        Button Choice(string key, string helpKey, bool selected, Action pick)
        {
            var b = UiKit.Button(ui, Lang.T(key), pick, false, helpKey != null ? Lang.T(helpKey) : null, 22);
            UiKit.SetSelected(b, selected);
            return b;
        }

        void SaveName()
        {
            var p = Profile.Current;
            string n = (nameField?.value ?? "").Trim();
            p.name = n == Lang.T(p.Girl ? "name.girl" : "name.boy") ? "" : n; // the default name stays a default
            p.Save();
            Debug.Log($"[AlQuds] name: {p.DisplayName}");
            Next(Step.City);
        }

        void Next(Step s) { Debug.Log($"[AlQuds] profile: {JsonUtility.ToJson(Profile.Current)}"); Go(s); }

        void Choose(Pin pin)
        {
            if (pin == null || pin.alquds) return;
            chosen = pin;
            targetLon = pin.lon; targetLat = Mathf.Clamp((float)pin.lat, -35f, 50f);
            Debug.Log($"[AlQuds] city: {pin.id}");
            Go(Step.City);
        }

        void Finish()
        {
            var p = Profile.Current; p.chosen = true; p.Save();
            Debug.Log($"[AlQuds] profile chosen: {JsonUtility.ToJson(p)}");
            step = Step.Leaving; panel.style.display = DisplayStyle.None;
            ui.Banner(Lang.T("go.home"), p.Fill(Lang.T("home.ready")), 3f);
            ui.Fade(1f, 2.2f);
            leaveAt = Time.time + 2.4f;
        }
        float leaveAt = -1f;

        // ------------------------------------------------------------------ pins

        void BuildPins()
        {
            var places = ContentLibrary.Instance ? ContentLibrary.Instance.Places : null;
            if (places == null) { Debug.LogWarning("[AlQuds] places.json is missing"); return; }
            foreach (var c in places["homeCities"] ?? new JArray()) AddPin(c, false);
            foreach (var c in places["journey"] ?? new JArray()) if ((string)c["id"] == "alquds") AddPin(c, true);
            Debug.Log($"[AlQuds] globe: {pins.Count} pins ({pins.Count - 1} home cities and AlQuds)");
            var p = Profile.Current;
            if (!string.IsNullOrEmpty(p.city)) chosen = pins.Find(x => x.id == p.city);
        }

        void AddPin(JToken c, bool alquds)
        {
            var p = new Pin { id = (string)c["id"], name = c["name"], alquds = alquds, lon = (double)c["lon"], lat = (double)c["lat"] };
            p.ecef = CesiumWgs84Ellipsoid.LongitudeLatitudeHeightToEarthCenteredEarthFixed(new double3(p.lon, p.lat, 30000.0));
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
                p.label = ui.Text("", alquds ? 20 : 15, alquds, alquds ? new Color(0.98f, 0.86f, 0.5f) : UiKit.Ink);
                p.label.AddToClassList("center");
                p.label.style.position = Position.Absolute; p.label.style.whiteSpace = WhiteSpace.NoWrap;
                p.label.style.backgroundColor = new Color(0.05f, 0.04f, 0.03f, 0.6f);
                UiKit.Pad(p.label, 1, 6); UiKit.Round(p.label, 5);
                pinLabels.Add(p.label);
            }
            pins.Add(p);
        }

        // ------------------------------------------------------------------ per frame

        Vector3 ToUnity(double3 ecef) => (Vector3)(float3)math.mul(georeference.ecefToLocalMatrix, new double4(ecef, 1.0)).xyz;
        Vector3 DirToUnity(double3 dir) => ((Vector3)(float3)math.mul(georeference.ecefToLocalMatrix, new double4(dir, 0.0)).xyz).normalized;

        void Update()
        {
            if (targetLon.HasValue)
            {
                // Turn the short way round to face the chosen city.
                double d = ((targetLon.Value - longitude) % 360.0 + 540.0) % 360.0 - 180.0;
                longitude += d * Math.Min(1.0, Time.deltaTime * 2.2);
                latitude = Mathf.Lerp(latitude, targetLat, Time.deltaTime * 2.2f);
            }
            else if (step == Step.Title) longitude -= 360.0 / secondsPerTurn * Time.deltaTime;
            Place();
            Pointer();
            if (titleBox != null)
            {
                if (titleHidden > 0f) titleHidden -= Time.deltaTime;
                float target = titleHidden > 0f ? 0f : 1f;
                titleBox.style.opacity = Mathf.MoveTowards(titleBox.resolvedStyle.opacity, target, Time.deltaTime * 3f);
            }
            if (step == Step.Leaving && leaveAt > 0f && Time.time > leaveAt) { leaveAt = -1f; SceneManager.LoadScene(homeScene); }
            if (shotPath != null && Time.timeSinceLevelLoad > shotAt)
            {
                ScreenCapture.CaptureScreenshot(shotPath);
                Debug.Log($"[AlQuds] screenshot ({Lang.Current}): {shotPath}");
                shotPath = null;
            }
            if (GameContent.Auto) AutoPlay();
        }

        /// <summary>-autoplay: answers each question after a pause, as a test (London, a family story, child mode).</summary>
        void AutoPlay()
        {
            if (step == Step.Leaving || ui == null || ui.ModalOpen) return;
            autoTimer += Time.deltaTime;
            if (autoTimer < (step == Step.Title ? 8f : 3.5f)) return;
            autoTimer = 0f;
            var p = Profile.Current;
            switch (step)
            {
                case Step.Title: Begin(); break;
                case Step.Gender: Next(Step.Name); break;
                case Step.Name: SaveName(); break;
                case Step.City:
                    if (chosen == null) Choose(pins.Find(x => x.id == "london") ?? pins[0]);
                    else { p.city = chosen.id; p.Save(); Next(Step.Story); }
                    break;
                case Step.Story: p.story = "family"; p.Save(); Next(Step.Layer); break;
                case Step.Layer: Finish(); break;
            }
        }

        /// <summary>The pointer over a pin shows its name; a click on it (while choosing the city) chooses it.</summary>
        void Pointer()
        {
            hovered = null;
            var mouse = Mouse.current; if (mouse == null || layer?.panel == null) return;
            Vector2 m = mouse.position.ReadValue();
            Vector2 at = RuntimePanelUtils.ScreenToPanel(layer.panel, new Vector2(m.x, Screen.height - m.y));
            float best = 16f;
            foreach (var p in pins)
            {
                if (!p.onScreen) continue;
                float d = Vector2.Distance(p.screen, at);
                if (d < best) { best = d; hovered = p; }
            }
            if (hovered != null && step == Step.City && mouse.leftButton.wasPressedThisFrame && !hovered.alquds) Choose(hovered);
        }

        /// <summary>The camera circles the polar axis at a fixed latitude, so the Earth seems to turn under it.</summary>
        void Place()
        {
            double h = (distanceRadii - 1.0) * EarthRadius;
            double3 camEcef = CesiumWgs84Ellipsoid.LongitudeLatitudeHeightToEarthCenteredEarthFixed(new double3(longitude, latitude, h));
            Vector3 centre = ToUnity(double3.zero), north = DirToUnity(new double3(0, 0, 1));
            transform.position = ToUnity(camEcef);
            transform.LookAt(centre, north);
            transform.Rotate(-lookAbove, 0f, 0f, Space.Self);
            if (sun) sun.transform.rotation = Quaternion.LookRotation(centre - transform.position + transform.right * (float)EarthRadius * 1.2f + north * (float)EarthRadius * 0.8f, north);

            Vector3 toCam = transform.position - centre;
            float pulse = 1f + 0.18f * Mathf.Sin(Time.time * 2.4f);
            IPanel panelRoot = layer?.panel;
            var taken = new List<Rect>();
            if (panelRoot != null)
            {
                if (titleBox.resolvedStyle.display == DisplayStyle.Flex && titleBox.resolvedStyle.opacity > 0.5f) taken.Add(titleBox.worldBound);
                if (begin.resolvedStyle.display == DisplayStyle.Flex) { taken.Add(begin.worldBound); taken.Add(message.worldBound); }
                if (panel.resolvedStyle.display == DisplayStyle.Flex) taken.Add(panel.worldBound);
            }
            // Screen positions first; then names, most important first: chosen, pointed at, AlQuds, the rest.
            foreach (var p in pins)
            {
                Vector3 pos = ToUnity(p.ecef);
                p.t.position = pos;
                float d = Vector3.Distance(pos, transform.position);
                bool big = p == chosen || p == hovered;
                p.t.localScale = Vector3.one * d * pinSize * (p.alquds ? 1.7f * pulse : big ? 1.6f : 1f);
                bool visible = Vector3.Dot(pos - centre, toCam) > (float)(EarthRadius * EarthRadius) * 1.02f;
                p.t.gameObject.SetActive(visible);
                if (!p.alquds)
                {
                    var r = p.t.GetComponent<MeshRenderer>();
                    mpb.SetColor("_BaseColor", p == chosen ? new Color(1f, 0.62f, 0.2f) : p == hovered ? new Color(1f, 0.95f, 0.7f) : new Color(0.96f, 0.93f, 0.87f));
                    r.SetPropertyBlock(mpb);
                }
                p.onScreen = false;
                if (panelRoot == null) continue;
                Vector3 sp = cam.WorldToScreenPoint(pos);
                p.onScreen = visible && sp.z > 0;
                p.screen = RuntimePanelUtils.ScreenToPanel(panelRoot, new Vector2(sp.x, Screen.height - sp.y));
            }
            if (panelRoot == null) return;
            var order = new List<Pin>(pins);
            int Rank(Pin p) => p == chosen ? 0 : p == hovered ? 1 : p.alquds ? 2 : 3;
            order.Sort((a, b) => Rank(a).CompareTo(Rank(b)));
            foreach (var p in order)
            {
                if (p.label == null) continue;
                bool show = p.onScreen;
                if (show)
                {
                    float w = p.label.resolvedStyle.width, hgt = p.label.resolvedStyle.height;
                    if (float.IsNaN(w) || w < 1f) { w = 80f; hgt = 24f; }
                    float gap = p.alquds ? 14f : 9f;
                    // Below the pin, above it, then to the right and to the left.
                    var tries = new[]
                    {
                        new Vector2(-w / 2f, gap), new Vector2(-w / 2f, -gap - hgt),
                        new Vector2(gap, -hgt / 2f), new Vector2(-gap - w, -hgt / 2f),
                    };
                    show = false;
                    foreach (var o in tries)
                    {
                        var r = new Rect(p.screen + o, new Vector2(w, hgt));
                        bool clear = true;
                        foreach (var t in taken) if (t.Overlaps(r)) { clear = false; break; }
                        if (!clear) continue;
                        taken.Add(r); show = true;
                        p.label.style.left = r.x; p.label.style.top = r.y;
                        break;
                    }
                }
                p.label.style.visibility = show ? Visibility.Visible : Visibility.Hidden;
                p.label.style.color = p == chosen ? new Color(1f, 0.75f, 0.35f) : p.alquds ? new Color(0.98f, 0.86f, 0.5f) : UiKit.Ink;
            }
        }
    }
}

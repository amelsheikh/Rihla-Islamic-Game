using System.IO;
using Rihla;
using Rihla.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using K = Rihla.EditorTools.RihlaHomeBuilder;

namespace AlQuds.EditorTools
{
    /// <summary>
    /// Road to AlQuds &gt; Build R1 Home: the player's home (M1b), built with the core's room kit. A modest, cosy, everyday
    /// living room that could be in any city: a sofa where Nana sits, a low table with the envelope, a rug, a shelf with
    /// books and Nana's photo of the Dome, a window onto the afternoon, a desk to write back to Layla. Meshes and
    /// textures go to Assets/AlQuds/Built/Home (not in git; rebuild from the menu).
    /// </summary>
    public static class R1HomeBuilder
    {
        public static string ScenePath => CoreConfig.Scenes + "R1_Home.unity";
        const float W = 3.2f, D = 2.8f, H = 2.7f; // half width (x), half depth (z), wall height

        [MenuItem("Road to AlQuds/Build R1 Home")]
        public static void Build()
        {
            R0GlobeBuilder.EnsureConfig();
            Directory.CreateDirectory(CoreConfig.Built + "Home/");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var room = new GameObject("Room").transform;

            // The shell: warm painted walls, a wooden floor, a white ceiling.
            var paint = K.Mat("home paint", new Color(0.9f, 0.84f, 0.74f), 0.08f);
            var ceiling = K.Mat("home ceiling", new Color(0.95f, 0.94f, 0.9f), 0.05f);
            var floorWood = K.Mat("home floor", new Color(0.52f, 0.36f, 0.22f), 0.35f);
            floorWood.SetTexture("_BaseMap", FloorTexture()); floorWood.mainTextureScale = new Vector2(1f, 1f);
            Vector3 c = new Vector3(0f, 1.3f, 0f);
            K.Quad(room, "Floor", floorWood, new Vector3(-W, 0, -D), new Vector3(W, 0, -D), new Vector3(W, 0, D), new Vector3(-W, 0, D), true, Vector3.up * 5f);
            K.Quad(room, "Ceiling", ceiling, new Vector3(-W, H, -D), new Vector3(W, H, -D), new Vector3(W, H, D), new Vector3(-W, H, D), false, c);
            K.Quad(room, "Back wall", paint, new Vector3(-W, 0, D), new Vector3(W, 0, D), new Vector3(W, H, D), new Vector3(-W, H, D), true, c);
            K.Quad(room, "Front wall", paint, new Vector3(W, 0, -D), new Vector3(-W, 0, -D), new Vector3(-W, H, -D), new Vector3(W, H, -D), true, c);
            K.Quad(room, "Left wall", paint, new Vector3(-W, 0, -D), new Vector3(-W, 0, D), new Vector3(-W, H, D), new Vector3(-W, H, -D), true, c);
            K.Quad(room, "Right wall", paint, new Vector3(W, 0, D), new Vector3(W, 0, -D), new Vector3(W, H, -D), new Vector3(W, H, D), true, c);
            var skirting = K.Mat("skirting", new Color(0.94f, 0.92f, 0.86f), 0.3f);
            K.Box(room, "Skirting back", skirting, new Vector3(0, 0.05f, D - 0.01f), new Vector3(2 * W, 0.1f, 0.02f));
            K.Box(room, "Skirting left", skirting, new Vector3(-W + 0.01f, 0.05f, 0), new Vector3(0.02f, 0.1f, 2 * D));
            K.Box(room, "Skirting right", skirting, new Vector3(W - 0.01f, 0.05f, 0), new Vector3(0.02f, 0.1f, 2 * D));

            // The window in the back wall: an afternoon sky with trees and roofs, white frame, light curtains.
            var sky = K.Mat("afternoon view", Color.black, 0f, null, 1f, Color.white * 1.25f); sky.SetTexture("_BaseMap", ViewTexture());
            var winC = new Vector3(-1.75f, 1.5f, D - 0.015f);
            K.Quad(room, "Window view", sky, winC + new Vector3(0.7f, -0.65f, 0), winC + new Vector3(-0.7f, -0.65f, 0), winC + new Vector3(-0.7f, 0.65f, 0), winC + new Vector3(0.7f, 0.65f, 0), false, c)
                .GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            var white = K.Mat("window frame", new Color(0.95f, 0.95f, 0.93f), 0.4f);
            K.Box(room, "Frame top", white, winC + new Vector3(0, 0.68f, -0.03f), new Vector3(1.5f, 0.07f, 0.07f));
            K.Box(room, "Frame bottom (sill)", white, winC + new Vector3(0, -0.69f, -0.08f), new Vector3(1.6f, 0.06f, 0.2f));
            K.Box(room, "Frame left", white, winC + new Vector3(-0.72f, 0, -0.03f), new Vector3(0.07f, 1.4f, 0.07f));
            K.Box(room, "Frame right", white, winC + new Vector3(0.72f, 0, -0.03f), new Vector3(0.07f, 1.4f, 0.07f));
            K.Box(room, "Frame middle", white, winC + new Vector3(0, 0, -0.03f), new Vector3(0.05f, 1.35f, 0.05f));
            var curtain = K.Mat("curtain", new Color(0.86f, 0.8f, 0.66f), 0.05f);
            K.Box(room, "Curtain left", curtain, winC + new Vector3(-0.95f, -0.05f, -0.12f), new Vector3(0.34f, 1.6f, 0.04f));
            K.Box(room, "Curtain right", curtain, winC + new Vector3(0.95f, -0.05f, -0.12f), new Vector3(0.34f, 1.6f, 0.04f));
            K.Box(room, "Plant pot", K.Mat("terracotta", new Color(0.66f, 0.33f, 0.2f), 0.2f), winC + new Vector3(0.45f, -0.6f, -0.1f), new Vector3(0.16f, 0.14f, 0.16f));
            var leafGreen = K.Mat("plant leaves", new Color(0.24f, 0.45f, 0.22f), 0.3f);
            for (int i = 0; i < 6; i++)
                K.Prim(PrimitiveType.Sphere, room, "Plant leaf", leafGreen, winC + new Vector3(0.45f + Mathf.Sin(i * 1.7f) * 0.07f, -0.45f + i * 0.04f, -0.1f + Mathf.Cos(i * 1.7f) * 0.06f), new Vector3(0.12f, 0.05f, 0.08f))
                    .localRotation = Quaternion.Euler(0, i * 60f, 20f);

            // The sofa along the back wall, where Nana sits.
            var sofaCloth = K.Mat("sofa", new Color(0.32f, 0.42f, 0.46f), 0.1f);
            var cushion = K.Mat("sofa cushion", Color.white, 0.1f); cushion.SetTexture("_BaseMap", K.ClothTexture());
            var sofa = new GameObject("Sofa").transform; sofa.SetParent(room); sofa.position = new Vector3(0.9f, 0f, D - 0.5f);
            K.Box(sofa, "Seat", sofaCloth, new Vector3(0, 0.3f, 0), new Vector3(2.1f, 0.3f, 0.8f));
            K.Box(sofa, "Back", sofaCloth, new Vector3(0, 0.68f, 0.32f), new Vector3(2.1f, 0.55f, 0.18f));
            K.Box(sofa, "Arm left", sofaCloth, new Vector3(-1.1f, 0.5f, 0), new Vector3(0.18f, 0.42f, 0.8f));
            K.Box(sofa, "Arm right", sofaCloth, new Vector3(1.1f, 0.5f, 0), new Vector3(0.18f, 0.42f, 0.8f));
            K.Box(sofa, "Cushion", cushion, new Vector3(-0.7f, 0.66f, 0.2f), new Vector3(0.42f, 0.36f, 0.12f)).localRotation = Quaternion.Euler(-12f, 8f, 0);
            K.Box(sofa, "Cushion", cushion, new Vector3(0.75f, 0.66f, 0.2f), new Vector3(0.42f, 0.36f, 0.12f)).localRotation = Quaternion.Euler(-12f, -8f, 0);

            // The rug and the low table, with the envelope from the pen-pal programme.
            var rug = K.Mat("home rug", Color.white, 0.05f); rug.SetTexture("_BaseMap", K.RugTexture());
            K.Quad(room, "Rug", rug, new Vector3(-0.9f, 0.012f, -0.9f), new Vector3(2.0f, 0.012f, -0.9f), new Vector3(2.0f, 0.012f, 1.8f), new Vector3(-0.9f, 0.012f, 1.8f), false, Vector3.up * 5f);
            var wood = K.Mat("home wood", new Color(0.42f, 0.27f, 0.16f), 0.4f);
            var table = new GameObject("Low table").transform; table.SetParent(room); table.position = new Vector3(0.6f, 0f, 0.85f);
            K.Box(table, "Top", wood, new Vector3(0, 0.42f, 0), new Vector3(1.1f, 0.05f, 0.6f));
            foreach (var x in new[] { -0.5f, 0.5f }) foreach (var z in new[] { -0.25f, 0.25f })
                K.Box(table, "Leg", wood, new Vector3(x, 0.2f, z), new Vector3(0.05f, 0.4f, 0.05f));
            var paper = K.Mat("envelope", new Color(0.96f, 0.94f, 0.88f), 0.2f);
            var envelope = Thing(table, "Envelope", new Vector3(-0.15f, 0.452f, 0f), new Vector3(0.26f, 0.008f, 0.14f));
            K.Box(envelope, "Paper", paper, Vector3.zero, Vector3.one).localRotation = Quaternion.identity;
            K.Box(envelope, "Stamp", K.Mat("stamp", new Color(0.2f, 0.45f, 0.35f), 0.2f), new Vector3(0.38f, 0.6f, 0.3f), new Vector3(0.14f, 0.4f, 0.24f));
            K.Box(envelope, "Air mail stripe", K.Mat("stripe red", new Color(0.7f, 0.15f, 0.12f), 0.2f), new Vector3(0f, 0.6f, -0.45f), new Vector3(1f, 0.3f, 0.06f));
            envelope.localRotation = Quaternion.Euler(0, 12f, 0);
            var olive = K.Mat("olive wood", new Color(0.66f, 0.5f, 0.3f), 0.45f);
            var key = Thing(table, "Olive-wood key", new Vector3(0.1f, 0.47f, -0.02f), Vector3.one);
            K.Prim(PrimitiveType.Cylinder, key, "Bow", olive, new Vector3(-0.075f, 0, 0), new Vector3(0.06f, 0.008f, 0.06f));
            K.Box(key, "Shaft", olive, new Vector3(0.02f, 0, 0), new Vector3(0.14f, 0.014f, 0.014f));
            K.Box(key, "Tooth", olive, new Vector3(0.07f, 0, -0.016f), new Vector3(0.015f, 0.012f, 0.025f));
            K.Box(key, "Tooth", olive, new Vector3(0.085f, 0, -0.012f), new Vector3(0.012f, 0.012f, 0.018f));
            var holeMat = K.Mat("key hole", new Color(0.3f, 0.2f, 0.12f), 0.2f);
            K.Prim(PrimitiveType.Cylinder, key, "Bow hole", holeMat, new Vector3(-0.075f, 0.0045f, 0), new Vector3(0.025f, 0.001f, 0.025f));
            key.gameObject.SetActive(false);
            var leaf = Thing(table, "Olive leaf", new Vector3(0.28f, 0.452f, 0.05f), Vector3.one);
            K.Prim(PrimitiveType.Sphere, leaf, "Leaf", K.Mat("olive leaf", new Color(0.42f, 0.52f, 0.36f), 0.35f), Vector3.zero, new Vector3(0.11f, 0.004f, 0.028f));
            K.Box(leaf, "Stem", K.Mat("leaf stem", new Color(0.3f, 0.32f, 0.2f), 0.2f), new Vector3(-0.06f, 0, 0), new Vector3(0.02f, 0.003f, 0.003f));
            leaf.gameObject.SetActive(false);

            // Nana's book on the sofa beside her.
            var leather = K.Mat("nana book", new Color(0.36f, 0.16f, 0.1f), 0.35f);
            var book = Thing(sofa, "Nana's book", new Vector3(-0.35f, 0.47f, -0.05f), new Vector3(0.24f, 0.05f, 0.32f));
            K.Box(book, "Cover", leather, Vector3.zero, Vector3.one);
            K.Box(book, "Gold mark", K.Mat("gold mark", new Color(0.8f, 0.62f, 0.25f), 0.7f, null, 1f, null, 0.8f), new Vector3(0, 0.51f, 0), new Vector3(0.5f, 0.05f, 0.4f));

            // The shelf on the left wall: books, a vase, and Nana's photo of the Dome of the Rock.
            var shelf = new GameObject("Shelf").transform; shelf.SetParent(room); shelf.position = new Vector3(-W + 0.18f, 0f, 0.2f);
            K.Box(shelf, "Frame", wood, new Vector3(0, 0.9f, 0), new Vector3(0.34f, 1.8f, 1.3f));
            var bookCols = new[] { new Color(0.45f, 0.12f, 0.1f), new Color(0.12f, 0.25f, 0.18f), new Color(0.6f, 0.5f, 0.25f), new Color(0.15f, 0.2f, 0.36f), new Color(0.7f, 0.66f, 0.58f) };
            var rnd = new System.Random(11);
            for (int row = 0; row < 3; row++)
            {
                float y = 0.12f + row * 0.48f, z = -0.6f;
                while (z < (row == 2 ? -0.05f : 0.58f))
                {
                    float w = 0.03f + (float)rnd.NextDouble() * 0.035f, h = 0.22f + (float)rnd.NextDouble() * 0.12f;
                    K.Box(shelf, "Book", K.Mat("home book " + rnd.Next(5), bookCols[rnd.Next(bookCols.Length)], 0.3f), new Vector3(0.18f, y + h / 2f, z + w / 2f), new Vector3(0.24f, h, w));
                    z += w + 0.004f;
                }
            }
            var picture = K.Mat("nana photo", Color.white, 0.2f); picture.SetTexture("_BaseMap", K.SkyTexture());
            var photo = Thing(shelf, "Nana's photo of the Dome", new Vector3(0.18f, 1.24f, 0.32f), Vector3.one);
            photo.localRotation = Quaternion.Euler(0, 90f - 8f, 0);
            K.Box(photo, "Frame", K.Mat("photo frame", new Color(0.72f, 0.56f, 0.28f), 0.6f, null, 1f, null, 0.6f), Vector3.zero, new Vector3(0.3f, 0.38f, 0.03f));
            K.Box(photo, "Photo", picture, new Vector3(0, 0, 0.017f), new Vector3(0.26f, 0.34f, 0.003f)).GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            K.Box(photo, "Stand", wood, new Vector3(0, -0.12f, -0.06f), new Vector3(0.04f, 0.18f, 0.1f)).localRotation = Quaternion.Euler(25f, 0, 0);
            K.Box(shelf, "Top board", wood, new Vector3(0.02f, 1.81f, 0), new Vector3(0.38f, 0.03f, 1.34f));

            // The desk by the right wall, with paper and a pencil, for writing back to Layla.
            var desk = new GameObject("Desk").transform; desk.SetParent(room); desk.position = new Vector3(W - 0.4f, 0f, -0.6f);
            K.Box(desk, "Desk top", wood, new Vector3(0, 0.74f, 0), new Vector3(0.62f, 0.04f, 1.1f));
            foreach (var z in new[] { -0.5f, 0.5f }) K.Box(desk, "Desk side", wood, new Vector3(0, 0.37f, z), new Vector3(0.58f, 0.74f, 0.04f));
            var note = Thing(desk, "Writing paper", new Vector3(-0.05f, 0.765f, 0.05f), new Vector3(0.21f, 0.004f, 0.3f));
            K.Box(note, "Sheet", K.Mat("writing paper", new Color(0.98f, 0.97f, 0.92f), 0.1f), Vector3.zero, Vector3.one);
            K.Box(desk, "Pencil", K.Mat("pencil", new Color(0.9f, 0.7f, 0.15f), 0.3f), new Vector3(-0.05f, 0.77f, 0.26f), new Vector3(0.01f, 0.01f, 0.17f)).localRotation = Quaternion.Euler(0, 30f, 0);
            var lampMat = K.Mat("lamp shade", new Color(1f, 0.9f, 0.7f), 0.2f, null, 1f, new Color(1f, 0.85f, 0.6f) * 1.6f);
            K.Prim(PrimitiveType.Cylinder, desk, "Lamp stand", wood, new Vector3(0.12f, 0.95f, -0.38f), new Vector3(0.03f, 0.2f, 0.03f));
            K.Prim(PrimitiveType.Cylinder, desk, "Lamp shade", lampMat, new Vector3(0.12f, 1.18f, -0.38f), new Vector3(0.22f, 0.08f, 0.22f)).GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            // A frame of calligraphy-like ornament on the back wall (an abstract pattern, no writing).
            var tatreezTex = RihlaWalkBuilder.TatreezTexture();
            var tatreez = K.Mat("home tatreez", Color.white, 0.1f); tatreez.SetTexture("_BaseMap", tatreezTex);
            K.Box(room, "Embroidery frame", K.Mat("photo frame", new Color(0.72f, 0.56f, 0.28f), 0.6f), new Vector3(1.0f, 1.75f, D - 0.03f), new Vector3(0.62f, 0.46f, 0.03f));
            K.Box(room, "Embroidery", tatreez, new Vector3(1.0f, 1.75f, D - 0.05f), new Vector3(0.54f, 0.38f, 0.01f));

            // The satchel Nana sews (shown in the evening, on her lap).
            var satchelObj = new GameObject("Satchel").transform; satchelObj.SetParent(room); satchelObj.position = new Vector3(0.75f, 0.62f, D - 0.95f);
            var bagRed = K.Mat("satchel cloth", new Color(0.55f, 0.1f, 0.1f), 0.12f);
            K.Box(satchelObj, "Bag", bagRed, Vector3.zero, new Vector3(0.36f, 0.28f, 0.08f));
            K.Box(satchelObj, "Flap", tatreez, new Vector3(0, 0.05f, -0.045f), new Vector3(0.34f, 0.2f, 0.01f));
            K.Box(satchelObj, "Strap", K.Mat("strap", new Color(0.35f, 0.08f, 0.08f), 0.1f), new Vector3(0, 0.3f, 0), new Vector3(0.03f, 0.35f, 0.02f));

            // Lights: the afternoon through the window, a warm lamp, soft ambient.
            var sun = new GameObject("Afternoon light").AddComponent<Light>(); sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(28f, 160f, 0f); sun.color = new Color(1f, 0.9f, 0.75f); sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft; sun.shadowStrength = 0.6f;
            var lamp = new GameObject("Room light").AddComponent<Light>(); lamp.transform.SetParent(room); lamp.transform.position = new Vector3(0.4f, 2.3f, 0.6f);
            lamp.type = LightType.Point; lamp.color = new Color(1f, 0.82f, 0.62f); lamp.intensity = 3.2f; lamp.range = 8f; lamp.shadows = LightShadows.None;
            var window = new GameObject("Window light").AddComponent<Light>(); window.transform.SetParent(room); window.transform.position = winC + new Vector3(0, 0, -0.8f);
            window.type = LightType.Point; window.color = new Color(0.8f, 0.88f, 1f); window.intensity = 1.6f; window.range = 4.5f;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.42f, 0.38f, 0.34f);
            RenderSettings.skybox = null; RenderSettings.fog = false;
            K.Look();

            // Nana on the sofa; the player standing by the table (a boy and a girl, one shown, as chosen).
            var nana = K.Person(room, "Nana", FigureBody.Look.WomanElder, new Vector3(0.75f, 0f, D - 0.62f), 180f, 0.45f, 0.95f, 14f, new Color(0.2f, 0.24f, 0.32f));
            var boy = Standing(room, "Player (boy)", FigureBody.Look.Yusuf, new Vector3(-0.35f, 0f, 0.55f), 30f);
            var girl = Standing(room, "Player (girl)", FigureBody.Look.Maryam, new Vector3(-0.35f, 0f, 0.55f), 30f);

            // The interface, content and sound.
            RihlaUIBuilder.AddContent();
            RihlaUIBuilder.AddUI();
            R0GlobeBuilder.AddGameContent();
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>(); cam.nearClipPlane = 0.03f; cam.farClipPlane = 40f; cam.fieldOfView = 50f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            camGo.AddComponent<Soundscape>().evening = false; // birds and a breeze at the window

            // The golden arrow.
            var arrowGo = new GameObject("Golden arrow"); var arrow = arrowGo.AddComponent<GoldArrow>();
            var gold = K.Mat("arrow gold", Color.black, 0f, null, 1f, new Color(1f, 0.78f, 0.3f) * 1.8f);
            var head = K.Box(arrowGo.transform, "Head", gold, new Vector3(0, 0.03f, 0), new Vector3(0.07f, 0.07f, 0.07f)); head.localRotation = Quaternion.Euler(45f, 0, 45f);
            K.Prim(PrimitiveType.Cylinder, arrowGo.transform, "Shaft", gold, new Vector3(0, 0.12f, 0), new Vector3(0.025f, 0.07f, 0.025f));
            foreach (var r in arrowGo.GetComponentsInChildren<MeshRenderer>()) r.shadowCastingMode = ShadowCastingMode.Off;

            var satchel = new GameObject("Satchel menu").AddComponent<Satchel>(); satchel.tatreez = tatreezTex;

            Transform Shot(string name, Vector3 pos, Vector3 look)
            {
                var t = new GameObject("Shot: " + name).transform; t.position = pos; t.rotation = Quaternion.LookRotation(look - pos); return t;
            }
            var dir = new GameObject("Home").AddComponent<HomeDirector>();
            dir.cam = cam; dir.arrow = arrow; dir.satchel = satchel;
            dir.wide = Shot("wide", new Vector3(-1.9f, 1.65f, -2.3f), new Vector3(0.6f, 0.75f, 1.3f));
            dir.table = Shot("table", new Vector3(-0.2f, 1.35f, -0.3f), table.position + new Vector3(0, 0.45f, 0));
            dir.objects = Shot("objects", table.position + new Vector3(0.05f, 0.85f, -0.5f), table.position + new Vector3(0.12f, 0.45f, 0f));
            dir.nanaShot = Shot("nana", new Vector3(0.2f, 1.25f, 0.2f), nana.position + new Vector3(0, 0.95f, 0));
            dir.photoShot = Shot("photo", new Vector3(-1.75f, 1.35f, 0.5f), photo.position);
            dir.bookShot = Shot("book", new Vector3(0.1f, 1.45f, 0.5f), book.position);
            dir.sewing = Shot("sewing", new Vector3(0.55f, 1.25f, 0.95f), satchelObj.position + new Vector3(0, 0.1f, 0));
            dir.deskShot = Shot("desk", new Vector3(W - 1.7f, 1.55f, -1.6f), note.position);
            dir.envelope = envelope; dir.key = key; dir.leaf = leaf; dir.photo = photo; dir.book = book; dir.desk = note; dir.satchelObject = satchelObj;
            dir.boy = boy.gameObject; dir.girl = girl.gameObject;
            camGo.transform.SetPositionAndRotation(dir.wide.position, dir.wide.rotation);

            EditorSceneManager.SaveScene(scene, ScenePath);
            R0GlobeBuilder.UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[AlQuds] R1 Home built: " + ScenePath);
        }

        /// <summary>A thing the player clicks: an empty with a box collider of the given size (children carry the look).</summary>
        static Transform Thing(Transform parent, string name, Vector3 at, Vector3 size)
        {
            var t = new GameObject(name).transform; t.SetParent(parent, false); t.localPosition = at; t.localScale = size;
            var col = t.gameObject.AddComponent<BoxCollider>(); col.size = size == Vector3.one ? new Vector3(0.24f, 0.06f, 0.1f) : Vector3.one * 1.3f;
            return t;
        }

        static Transform Standing(Transform parent, string name, FigureBody.Look look, Vector3 at, float yaw)
        {
            var root = new GameObject(name).transform; root.SetParent(parent);
            root.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            var fig = new GameObject("Figure").transform; fig.SetParent(root, false);
            var f = fig.gameObject.AddComponent<FigureBody>(); f.look = look; f.seed = name.Length; f.hero = true; // the player: always today's clothes
            return root;
        }

        /// <summary>Wide oak boards, slightly varied in colour, with thin dark joints.</summary>
        static Texture2D FloorTexture()
        {
            const int S = 512; var t = new Texture2D(S, S, TextureFormat.RGB24, true);
            var rnd = new System.Random(4);
            float[] tone = new float[8]; for (int i = 0; i < 8; i++) tone[i] = 0.88f + (float)rnd.NextDouble() * 0.2f;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    int board = x / 64; float u = (x % 64) / 64f;
                    int seam = (int)(((board * 0.37f) % 1f) * S);
                    bool joint = u < 0.025f || Mathf.Abs(y - seam) < 2;
                    float grain = Mathf.PerlinNoise(x * 0.05f, y * 0.004f + board * 7f) * 0.25f + 0.85f;
                    var col = new Color(0.55f, 0.38f, 0.23f) * tone[board % 8] * grain;
                    t.SetPixel(x, y, joint ? col * 0.55f : col);
                }
            t.Apply(); return K.Save(t, "home_floor");
        }

        /// <summary>An afternoon view through the window: blue sky, a few clouds, a tree and roofs (an imagined view).</summary>
        static Texture2D ViewTexture()
        {
            const int Wd = 256, Ht = 240; var t = new Texture2D(Wd, Ht, TextureFormat.RGB24, true);
            Color top = new Color(0.45f, 0.65f, 0.92f), low = new Color(0.82f, 0.88f, 0.95f), roof = new Color(0.62f, 0.5f, 0.45f), tree = new Color(0.25f, 0.42f, 0.22f);
            var rnd = new System.Random(8);
            for (int y = 0; y < Ht; y++)
                for (int x = 0; x < Wd; x++)
                {
                    float v = y / (float)Ht; Color c = Color.Lerp(low, top, v);
                    float cloud = Mathf.PerlinNoise(x * 0.03f, y * 0.06f) * Mathf.SmoothStep(0.45f, 0.9f, v);
                    c = Color.Lerp(c, Color.white, Mathf.Clamp01((cloud - 0.3f) * 2.2f));
                    float roofLine = 70f + 18f * Mathf.Floor(Mathf.PerlinNoise(x * 0.02f, 3f) * 3f);
                    if (y < roofLine) c = roof * (0.85f + 0.15f * ((x / 24) % 2));
                    float dx = x - 70f, dy = y - 120f;
                    if (dx * dx / 2200f + dy * dy / 1400f < 1f + Mathf.PerlinNoise(x * 0.12f, y * 0.12f) * 0.4f && y > 70) c = tree * (0.8f + Mathf.PerlinNoise(x * 0.2f, y * 0.2f) * 0.4f);
                    if (Mathf.Abs(dx) < 4 && y < 95 && y > 50) c = new Color(0.3f, 0.22f, 0.15f);
                    t.SetPixel(x, y, c);
                }
            t.Apply(); return K.Save(t, "afternoon_view", false);
        }
    }
}

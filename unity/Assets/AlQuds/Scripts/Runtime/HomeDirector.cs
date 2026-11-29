using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Rihla;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AlQuds
{
    /// <summary>
    /// R1_Home, the prologue at home (M1b-M1d). The player comes home from weekend school with an envelope from the
    /// pen-pal programme; Nana greets them; the letter from Layla (content/letters.json) opens as a handwritten page;
    /// the olive-wood key and the olive leaf can be looked at; Nana sees the key and shows her photo of the Dome; she
    /// reads her book of AlQuds (the core's StoryBook with content/nanabook.json); that evening she sews a tatreez
    /// satchel, which becomes the player's bag (S); the first journal page; then the goal "Write back to Layla" and the
    /// ending card. Every word comes from content/ (home.json, nanabook.json, letters.json, i18n).
    /// The goal box at the top says what to do; a golden arrow floats over the thing to click (or press E).
    /// </summary>
    public class HomeDirector : MonoBehaviour
    {
        public Camera cam;
        public Transform wide, table, objects, nanaShot, photoShot, bookShot, sewing, deskShot;
        public Transform envelope, key, leaf, photo, book, satchelObject, desk;
        public GameObject boy, girl;
        public GoldArrow arrow;
        public Satchel satchel;
        public string globeScene = "R0_Globe";

        RihlaUI ui; StoryBook storyBook; Transform waitingFor; bool clicked;
        VisualElement objectsCard;

        void Start()
        {
            ui = RihlaUI.Instance;
            var p = Profile.Current;
            if (boy) boy.SetActive(!p.Girl);
            if (girl) girl.SetActive(p.Girl);
            if (satchelObject) satchelObject.gameObject.SetActive(false);
            if (ui)
            {
                ui.SetHudVisible(false);
                ui.AddMenuItem(() => GameContent.H("ending.again"), () => SceneManager.LoadScene(globeScene));
                ui.OnJournal = ShowJournal;
            }
            if (satchel) { satchel.showLetter = () => ShowLetter(null); satchel.showKey = () => ShowObject("key", null); satchel.showLeaf = () => ShowObject("leaf", null); }
            cam.transform.SetPositionAndRotation(wide.position, wide.rotation);
            StartCoroutine(Story());
        }

        void Update()
        {
            storyBook?.Tick();
            var kb = Keyboard.current; var mouse = Mouse.current;
            if (waitingFor && ui && !ui.ModalOpen)
            {
                bool press = kb != null && kb.eKey.wasPressedThisFrame;
                if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                {
                    var ray = cam.ScreenPointToRay(mouse.position.ReadValue());
                    if (Physics.Raycast(ray, out var hit, 30f) && (hit.transform == waitingFor || hit.transform.IsChildOf(waitingFor))) press = true;
                }
                if (press) clicked = true;
            }
        }

        // ------------------------------------------------------------------ the story

        IEnumerator Story()
        {
            var p = Profile.Current;
            Debug.Log($"[AlQuds] home: {p.DisplayName}, {p.gender}, {p.city}, {p.story}, {p.layer}");
            if (ui) { ui.Fade(1f, 0f); ui.Fade(0f, 1.6f); }
            yield return Wait(0.6f);
            ui.Banner(p.Fill(Lang.T("home.ready")), GameContent.H("when"), 4f);
            Shot("m1b-arrive");
            yield return Wait(2.5f);
            yield return Lines("lines.arrive");

            // The envelope on the table.
            yield return Click(envelope, "goals.openLetter", table);
            envelope.gameObject.SetActive(false);
            yield return Modal(() => ShowLetter(null));

            // The key and the leaf.
            yield return Move(objects, 1.4f);
            key.gameObject.SetActive(true); leaf.gameObject.SetActive(true);
            yield return Lines("lines.afterLetter");
            yield return LookAtObjects();

            // Nana sees the key, and her photo of the Dome.
            yield return Move(nanaShot, 1.4f);
            yield return Line(GameContent.Instance.Home.SelectToken("lines.seesKey")[0]);
            Shot("m1b-nana");
            yield return Move(photoShot, 1.6f);
            Shot("m1b-photo");
            for (int i = 1; i < 4; i++) yield return Line(GameContent.Instance.Home.SelectToken("lines.seesKey")[i]);

            // M1c: Nana's book.
            yield return Move(bookShot, 1.4f);
            yield return Click(book, "goals.openBook", null);
            ui.SetGoal(null);
            yield return ReadBook();

            // M1d: the satchel.
            yield return Move(nanaShot, 1.2f);
            yield return Lines("lines.afterBook");
            ui.Fade(1f, 1f); yield return Wait(1.1f);
            ui.Banner(GameContent.H("satchel.evening"), "", 3f);
            cam.transform.SetPositionAndRotation(sewing.position, sewing.rotation);
            if (satchelObject) { satchelObject.gameObject.SetActive(true); satchelObject.localScale = Vector3.one * 0.05f; }
            ui.Fade(0f, 1.2f);
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 2.5f)
            {
                if (satchelObject) satchelObject.localScale = Vector3.one * Mathf.SmoothStep(0.05f, 1f, t);
                yield return null;
            }
            if (satchelObject) satchelObject.localScale = Vector3.one;
            Shot("m1d-sewing");
            yield return Lines("lines.satchel");
            satchel.Give();
            ui.Banner(GameContent.H("satchel.made"), GameContent.H("satchel.madeSub"), 4f);
            ui.SetGoal(GameContent.H("goals.openSatchel"));
            Shot("m1d-satchel-button");
            bool closed = false; Action onClosed = () => closed = true; satchel.Closed += onClosed;
            float autoAt = Time.unscaledTime + 3f;
            while (!closed)
            {
                if (GameContent.Auto && !ui.ModalOpen && Time.unscaledTime > autoAt) { satchel.Open(); autoAt = Time.unscaledTime + 4f; }
                if (GameContent.Auto && ui.ModalOpen && Time.unscaledTime > autoAt) ui.CloseModal();
                yield return null;
            }
            satchel.Closed -= onClosed;

            // The first journal page.
            ui.SetGoal(null);
            yield return Modal(ShowJournal);
            ui.SetJournalVisible(true);

            // Write back to Layla, then the ending card.
            yield return Move(deskShot, 1.4f);
            yield return Click(desk, "goals.writeBack", null);
            ui.SetGoal(null);
            ShowEnding();
        }

        // ------------------------------------------------------------------ pages

        void ShowLetter(Action closed)
        {
            var letter = GameContent.Instance.Letters?.SelectToken("letters.first");
            if (letter == null || ui == null) return;
            var p = Profile.Current;
            ui.OpenModal(() =>
            {
                ui.H1(GameContent.H("letterPage.title"));
                ui.P(p.Fill(Lang.Pick(GameContent.Instance.Home.SelectToken("letterPage.to"))), true);
                foreach (var line in letter["lines"]) ui.P(Lang.Pick(line), true);
                ui.P("— " + Lang.Pick(letter["from"]), true);
                Handwritten();
                Shot("m1b-letter");
            }, "close", closed);
        }

        /// <summary>The letter's words a little larger, in a warm brown ink, as if written by hand.</summary>
        void Handwritten()
        {
            var root = ui.GetComponent<UIDocument>().rootVisualElement;
            root.Query<Label>().ForEach(l =>
            {
                if (l.style.unityFontStyleAndWeight == FontStyle.Italic) { l.style.color = new Color(0.25f, 0.16f, 0.4f); l.style.fontSize = 23; }
            });
        }

        void ShowObject(string id, Action closed)
        {
            ui.OpenModal(() =>
            {
                ui.H1(GameContent.H($"objects.{id}.name"));
                ui.P(GameContent.H($"objects.{id}.text"));
                Shot("m1b-" + id);
            }, "close", closed);
        }

        void ShowJournal()
        {
            var j = GameContent.Instance.Home["journal"];
            var lib = ContentLibrary.Instance;
            ui.OpenModal(() =>
            {
                ui.H1(GameContent.H("journal.title"));
                ui.P(GameContent.H("journal.intro"));
                var facts = new List<string>();
                foreach (var f in j["facts"]) facts.Add(Lang.Pick(f));
                ui.Facts(facts);
                if (lib?.ReligiousTexts?["texts"]?[(string)j["verse"]] is JObject v)
                {
                    string source = Lang.Pick(v["surah"] ?? v["collection"]);
                    ui.Verse((string)v["ar"], Lang.Digits(source + Lang.Sep + (string)v["reference"]), Lang.Arabic ? "" : Lang.T("meaning") + ": " + (string)v["en"]);
                }
                Shot("m1d-journal");
            }, "close", null);
        }

        void ShowEnding()
        {
            Debug.Log("[AlQuds] the end of the prologue");
            ui.OpenModal(() =>
            {
                ui.H1(GameContent.H("ending.title"));
                ui.P(GameContent.H("ending.text"));
                ui.H2(GameContent.H("ending.next"));
                ui.Choice(GameContent.H("ending.again"), () => { ui.CloseModal(); SceneManager.LoadScene(globeScene); });
                Shot("m1d-ending");
            }, "close", null);
        }

        // ------------------------------------------------------------------ the key and the leaf

        IEnumerator LookAtObjects()
        {
            ui.SetGoal(GameContent.H("goals.lookObjects"));
            bool sawKey = false, sawLeaf = false, done = false;
            objectsCard = UiKit.Card(360);
            objectsCard.style.position = Position.Absolute; objectsCard.style.bottom = 30;
            objectsCard.style.left = new Length(50, LengthUnit.Percent); objectsCard.style.translate = new Translate(new Length(-50, LengthUnit.Percent), 0);
            Button showNana = null;
            void Build()
            {
                objectsCard.Clear();
                objectsCard.Add(UiKit.Centered(ui.Text(Lang.T("objects.title"), 22, true, UiKit.Gold)));
                objectsCard.Add(UiKit.Button(ui, GameContent.H("objects.key.name"), () => { sawKey = true; ShowObject("key", Build); }, false, null, 19));
                objectsCard.Add(UiKit.Button(ui, GameContent.H("objects.leaf.name"), () => { sawLeaf = true; ShowObject("leaf", Build); }, false, null, 19));
                showNana = UiKit.Button(ui, Lang.T("objects.done"), () => done = true, true, null, 20);
                showNana.SetEnabled(sawKey || sawLeaf);
                objectsCard.Add(showNana);
            }
            Build();
            Lang.Changed += Build;
            var layer = UiKit.Layer(); layer.Add(objectsCard); ui.AddLayer(layer);
            arrow.target = key;
            float autoAt = Time.unscaledTime + 3f; int autoStep = 0;
            while (!done)
            {
                var kb = Keyboard.current;
                if (kb != null && !ui.ModalOpen && kb.eKey.wasPressedThisFrame && (sawKey || sawLeaf)) done = true;
                arrow.target = sawKey ? (sawLeaf ? null : leaf) : key;
                // The key and the leaf turn slowly, so they can be seen from every side.
                key.Rotate(0f, 25f * Time.unscaledDeltaTime, 0f, Space.World); leaf.Rotate(0f, -18f * Time.unscaledDeltaTime, 0f, Space.World);
                if (GameContent.Auto && Time.unscaledTime > autoAt)
                {
                    autoAt = Time.unscaledTime + 3.5f;
                    if (ui.ModalOpen) ui.CloseModal();
                    else if (autoStep == 0) { autoStep++; sawKey = true; ShowObject("key", Build); }
                    else if (autoStep == 1) { autoStep++; sawLeaf = true; ShowObject("leaf", Build); }
                    else done = true;
                }
                yield return null;
            }
            Lang.Changed -= Build;
            layer.RemoveFromHierarchy();
            arrow.target = null; ui.SetGoal(null);
        }

        // ------------------------------------------------------------------ Nana's book

        IEnumerator ReadBook()
        {
            var bookData = PrepareBook();
            bool closed = false;
            storyBook = new StoryBook(ui, bookData, () => closed = true);
            int last = -1; float autoAt = Time.unscaledTime + 3f;
            while (!closed)
            {
                if (storyBook.Page != last)
                {
                    last = storyBook.Page;
                    string id = (string)bookData["pages"][last]["id"];
                    Debug.Log($"[AlQuds] book page {last + 1}: {id}");
                    GameContent.Shot("m1c-book-" + id, 0.9f);
                }
                var kb = Keyboard.current;
                if (kb != null && kb.escapeKey.wasPressedThisFrame) storyBook.Close();
                if (GameContent.Auto && Time.unscaledTime > autoAt) { autoAt = Time.unscaledTime + 3f; storyBook.Turn(+1); }
                yield return null;
            }
            storyBook = null;
        }

        /// <summary>
        /// Nana's book for the core's StoryBook: each page's words, with the adult line in explorer mode, and the verses
        /// and narrations it names (from religious_texts.json, with their references) under them, in each language.
        /// </summary>
        JObject PrepareBook()
        {
            var book = (JObject)GameContent.Instance.Book.DeepClone();
            bool adult = Profile.Current.Adult;
            var texts = ContentLibrary.Instance?.ReligiousTexts?["texts"];
            foreach (JObject page in book["pages"])
            {
                var t = (JObject)page["text"];
                string en = (string)t["en"], ar = (string)t["ar"], arF = (string)t["ar_f"] ?? ar;
                if (adult && page["adult"] is JObject a)
                {
                    en += "\n\n" + (string)a["en"]; ar += "\n\n" + (string)a["ar"]; arF += "\n\n" + ((string)a["ar_f"] ?? (string)a["ar"]);
                }
                if (page["verses"] is JArray vs)
                    foreach (var id in vs)
                        if (texts?[(string)id] is JObject v)
                        {
                            var src = v["surah"] ?? v["collection"];
                            // A verse: "Surah Al-Isra 17:1". A narration's reference already names its collection
                            // ("Sahih al-Bukhari 40"), so in Arabic only its number follows the collection's Arabic name.
                            bool hadith = (string)v["kind"] == "hadith";
                            string number = System.Text.RegularExpressions.Regex.Match((string)v["reference"], @"[0-9][0-9:;, ]*$").Value.Trim();
                            string refEn = hadith ? (string)v["reference"] : (string)src["en"] + " " + (string)v["reference"];
                            string refAr = (string)src["ar"] + " " + ArabicDigits(hadith ? number : (string)v["reference"]);
                            en += "\n\n" + (string)v["ar"] + "\n(" + refEn + ")  " + (string)v["en"];
                            string arPart = "\n\n" + (string)v["ar"] + "\n(" + refAr + ")";
                            ar += arPart; arF += arPart;
                        }
                page["text"] = new JObject { ["en"] = en, ["ar"] = ar, ["ar_f"] = arF };
            }
            return book;
        }

        static string ArabicDigits(string s)
        {
            var c = s.ToCharArray();
            for (int i = 0; i < c.Length; i++) if (c[i] >= '0' && c[i] <= '9') c[i] = (char)('٠' + (c[i] - '0'));
            return new string(c);
        }

        // ------------------------------------------------------------------ helpers

        void Shot(string step) => GameContent.Shot(step);

        IEnumerator Wait(float s) { float end = Time.unscaledTime + s; while (Time.unscaledTime < end) yield return null; }

        IEnumerator Move(Transform to, float seconds)
        {
            Vector3 p0 = cam.transform.position; Quaternion r0 = cam.transform.rotation;
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / seconds)
            {
                float k = Mathf.SmoothStep(0f, 1f, t);
                cam.transform.SetPositionAndRotation(Vector3.Lerp(p0, to.position, k), Quaternion.Slerp(r0, to.rotation, k));
                yield return null;
            }
            cam.transform.SetPositionAndRotation(to.position, to.rotation);
        }

        IEnumerator Lines(string path)
        {
            foreach (var l in GameContent.Instance.Home.SelectToken(path)) yield return Line(l);
        }

        /// <summary>One spoken line at the bottom of the screen; Space, Enter or a click goes on (or it goes on by itself).</summary>
        IEnumerator Line(JToken l)
        {
            var p = Profile.Current;
            string who = (string)l["who"] == "me" ? p.DisplayName : Lang.Pick(GameContent.Instance.Home.SelectToken("people." + (string)l["who"]));
            string text = p.Fill(Lang.Pick(l));
            float seconds = Mathf.Clamp(2.5f + text.Length * 0.05f, 3f, 9f);
            ui.Say(who, text, seconds + 1f);
            yield return Wait(0.4f);
            float end = Time.unscaledTime + seconds;
            if (GameContent.Auto) end = Time.unscaledTime + 2.5f;
            while (Time.unscaledTime < end)
            {
                var kb = Keyboard.current; var mouse = Mouse.current;
                if (!ui.ModalOpen && ((kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) || (mouse != null && mouse.leftButton.wasPressedThisFrame))) break;
                yield return null;
            }
            ui.HideSubtitle();
        }

        /// <summary>The goal box and the golden arrow over a thing; waits for a click on it or E.</summary>
        IEnumerator Click(Transform thing, string goal, Transform shot)
        {
            if (shot) yield return Move(shot, 1.4f);
            ui.SetGoal(GameContent.H(goal), GameContent.H("hints.click"));
            arrow.target = thing; waitingFor = thing; clicked = false;
            Shot("m1-goal-" + goal.Replace("goals.", "").ToLowerInvariant());
            float autoAt = Time.unscaledTime + 3f;
            while (!clicked) { if (GameContent.Auto && Time.unscaledTime > autoAt) clicked = true; yield return null; }
            waitingFor = null; arrow.target = null; ui.SetGoal(null);
        }

        IEnumerator Modal(Action open)
        {
            open();
            float autoAt = Time.unscaledTime + 4f;
            while (ui.ModalOpen) { if (GameContent.Auto && Time.unscaledTime > autoAt) ui.CloseModal(); yield return null; }
        }
    }
}

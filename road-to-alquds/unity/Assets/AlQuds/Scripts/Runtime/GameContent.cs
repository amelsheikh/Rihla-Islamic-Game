using System;
using System.IO;
using Newtonsoft.Json.Linq;
using Rihla;
using UnityEngine;

namespace AlQuds
{
    /// <summary>
    /// This game's own content files beside the core's ContentLibrary: content/home.json, nanabook.json and
    /// letters.json (copied into the project by npm run unity:export). Also the screenshots for the progress report:
    /// "-shotdir folder" saves a picture at each step of the story, named by step, language and boy or girl.
    /// </summary>
    public class GameContent : MonoBehaviour
    {
        public TextAsset home, nanabook, letters;
        public JObject Home { get; private set; }
        public JObject Book { get; private set; }
        public JObject Letters { get; private set; }
        public static GameContent Instance { get; private set; }

        void Awake()
        {
            Instance = this;
            Home = home ? JObject.Parse(home.text) : null;
            Book = nanabook ? JObject.Parse(nanabook.text) : null;
            Letters = letters ? JObject.Parse(letters.text) : null;
        }

        /// <summary>A text from home.json by path (for example "goals.openLetter"), in the current language.</summary>
        public static string H(string path) => Profile.Current.Fill(Lang.Pick(Instance?.Home?.SelectToken(path)));

        // ------------------------------------------------------------------ screenshots for the report

        static string shotDir; static bool checkedArgs;

        /// <summary>True when the build was started with -autoplay (the story plays itself, for tests).</summary>
        public static bool Auto => Array.IndexOf(Environment.GetCommandLineArgs(), "-autoplay") >= 0;

        static readonly System.Collections.Generic.HashSet<string> taken = new System.Collections.Generic.HashSet<string>();

        /// <summary>Saves a screenshot of this step once per run, after <paramref name="delay"/> seconds (unscaled).</summary>
        public static void Shot(string step, float delay = 0f)
        {
            if (!checkedArgs)
            {
                checkedArgs = true; var a = Environment.GetCommandLineArgs();
                for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-shotdir") shotDir = a[i + 1];
            }
            if (string.IsNullOrEmpty(shotDir)) return;
            if (!taken.Add(step)) return;
            string file = Path.Combine(shotDir, $"{step}-{(Lang.Arabic ? "ar" : "en")}{(Profile.Current.Girl ? "-girl" : "")}.png");
            if (Instance) Instance.StartCoroutine(Later(file, delay)); else ScreenCapture.CaptureScreenshot(file);
        }

        // A few frames later, so a page that was just built has been laid out and drawn.
        static System.Collections.IEnumerator Later(string file, float delay)
        {
            float end = Time.unscaledTime + delay; while (Time.unscaledTime < end) yield return null;
            for (int i = 0; i < 4; i++) yield return null;
            ScreenCapture.CaptureScreenshot(file);
            Debug.Log("[AlQuds] screenshot: " + file);
        }
    }
}

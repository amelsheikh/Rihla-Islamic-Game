using System;
using Rihla;
using UnityEngine;

namespace AlQuds
{
    /// <summary>
    /// Who is playing (M1a): boy or girl, a name, the home city, the story (family from Palestine or friend of AlQuds)
    /// and the layer (child: family mode, adult: explorer mode). Saved beside the core's save, in this game's own
    /// PlayerPrefs. Choosing a girl also sets the core's save to its feminine hero, so every Arabic string with an
    /// "ar_f" or ".f" form speaks to her (Lang.Feminine).
    /// </summary>
    [Serializable]
    public class Profile
    {
        public string gender = "boy";   // "boy" or "girl"
        public string name = "";        // empty: the default name for a boy or a girl
        public string city = "";        // an id from places.json homeCities
        public string story = "";       // "family" or "friend"
        public string layer = "child";  // "child" or "adult"
        public bool chosen;             // all five answered

        const string Key = "roadtoalquds.profile.v1";
        static Profile current;
        public static Profile Current => current ??= Load();

        public bool Girl => gender == "girl";
        public bool Adult => layer == "adult";
        public string DisplayName => string.IsNullOrEmpty(name) ? Lang.T(Girl ? "name.girl" : "name.boy") : name;

        static Profile Load()
        {
            var p = new Profile();
            try
            {
                string json = PlayerPrefs.GetString(Key, "");
                if (json.Length > 0) p = JsonUtility.FromJson<Profile>(json) ?? new Profile();
            }
            catch (Exception e) { Debug.LogWarning("[AlQuds] profile could not be read, starting fresh: " + e.Message); }
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-newgame") >= 0) p = new Profile();
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-girl") >= 0) p.gender = "girl";
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-adult") >= 0) p.layer = "adult";
            current = p;
            p.ApplyToCore();
            return p;
        }

        public void Save()
        {
            ApplyToCore();
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }

        /// <summary>The core's Arabic follows the core save's hero ("maryam" is feminine).</summary>
        public void ApplyToCore()
        {
            var s = SaveData.Current; string hero = Girl ? "maryam" : "yusuf";
            if (s.hero != hero || !s.heroChosen) { s.hero = hero; s.heroChosen = true; SaveData.Save(); }
        }

        /// <summary>Puts the player's name and city into a line ({name}, {city}).</summary>
        public string Fill(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            s = s.Replace("{name}", DisplayName);
            if (s.Contains("{city}")) s = s.Replace("{city}", CityName());
            return s;
        }

        public string CityName()
        {
            var lib = ContentLibrary.Instance;
            if (lib?.Places?["homeCities"] is Newtonsoft.Json.Linq.JArray a)
                foreach (var c in a) if ((string)c["id"] == city) return Lang.Pick(c["name"]);
            return city;
        }

        public static void Reset() { current = new Profile(); current.Save(); }
    }
}

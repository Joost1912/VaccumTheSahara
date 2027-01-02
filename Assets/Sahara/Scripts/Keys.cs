using UnityEngine;
using UnityEngine.InputSystem;

namespace Sahara
{
    public enum Act { Forward, Back, Left, Right, Sprint, Jump, Down, Use, View, Emote, Map, Score }

    /// Which key does what. The player can change all of them in the settings.
    public static class Keys
    {
        public static readonly (Act act, string label, Key key)[] All =
        {
            (Act.Forward, "Vorwärts", Key.W), (Act.Back, "Rückwärts", Key.S), (Act.Left, "Links", Key.A), (Act.Right, "Rechts", Key.D),
            (Act.Sprint, "Rennen / Turbo", Key.LeftShift), (Act.Jump, "Springen / Steigen", Key.Space), (Act.Down, "Sinken (UFO)", Key.C),
            (Act.Use, "Benutzen", Key.E), (Act.View, "Kamera wechseln", Key.V), (Act.Emote, "Emotes (halten)", Key.B), (Act.Map, "Wüste von oben", Key.P),
            (Act.Score, "Statistik (halten)", Key.Tab),
        };
        static Key[] bound;
        static string Save(Act a) => "sahara.key." + a;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => bound = null;

        static Key[] Bound
        {
            get
            {
                if (bound != null) return bound;
                bound = new Key[All.Length];
                foreach (var (act, _, key) in All)
                {
                    var k = (Key)PlayerPrefs.GetInt(Save(act), (int)key);
                    bound[(int)act] = Allowed(k) ? k : key;
                }
                return bound;
            }
        }

        /// Escape always opens the menu and the numbers always choose the slot.
        public static bool Allowed(Key k) => k > Key.None && k <= Key.F12 && k != Key.Escape && !(k >= Key.Digit1 && k <= Key.Digit5);

        public static Key Of(Act a) => Bound[(int)a];

        /// A key that is already in use swaps places.
        public static bool Bind(Act a, Key k)
        {
            if (!Allowed(k)) return false;
            for (int i = 0; i < Bound.Length; i++) if (i != (int)a && Bound[i] == k) Store((Act)i, Of(a));
            Store(a, k);
            return true;
        }

        static void Store(Act a, Key k) { Bound[(int)a] = k; PlayerPrefs.SetInt(Save(a), (int)k); PlayerPrefs.Save(); }

        public static void Defaults() { foreach (var (act, _, key) in All) Store(act, key); }

        public static bool Held(Act a) => Keyboard.current != null && Keyboard.current[Of(a)].isPressed;
        public static bool Hit(Act a) => Keyboard.current != null && Keyboard.current[Of(a)].wasPressedThisFrame;

        public static string Name(Act a)
        {
            var k = Of(a);
            if (k == Key.Space) return "SPACE";
            if (k == Key.LeftShift) return "SHIFT";
            string shown = Keyboard.current?[k].displayName;
            return (string.IsNullOrEmpty(shown) ? k.ToString() : shown).ToUpperInvariant();
        }

        /// Puts the player's keys into a text with {Jump}, {Sprint} ...
        public static string Fill(string text)
        {
            foreach (var (act, _, _) in All) text = text.Replace("{" + act + "}", Name(act));
            return text;
        }

        /// For prompts: "[E]" or whatever the player has chosen.
        public static string Tag(Act a) => $"[{Name(a)}]";
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Sahara
{
    /// Everything you hear. The sounds are our own (see Art/Fun/Source~/sounds.py) and lie in Resources/Sounds.
    /// A name like "step_sand" picks one of step_sand1, step_sand2 ... at random.
    public class Sfx : MonoBehaviour
    {
        class Looped { public AudioSource Source; public float Want, Pitch = 1, Pan; }
        readonly Dictionary<string, AudioClip[]> clips = new();
        readonly Dictionary<string, Looped> loops = new();
        readonly Dictionary<string, float> resting = new();
        readonly AudioSource[] voices = new AudioSource[20];
        AudioSource buttons, music;
        AudioLowPassFilter muffle;
        SaharaGame game;
        Transform ear;
        int next;
        float musicPause = 50, song;
        string tune;
        float tuneVolume, tuneClear = 1;

        public int Missing { get; private set; }

        public void Build(SaharaGame g)
        {
            game = g; ear = Camera.main.transform;
            for (int i = 0; i < voices.Length; i++) voices[i] = Source("Voice " + i);
            buttons = Source("Buttons"); buttons.ignoreListenerPause = true;      // buttons still click while the game is paused
            music = Source("Music"); music.loop = true; music.volume = 0;
            muffle = music.gameObject.AddComponent<AudioLowPassFilter>(); muffle.cutoffFrequency = 22000;
        }

        AudioSource Source(string label)
        {
            var s = new GameObject(label).AddComponent<AudioSource>();
            s.transform.SetParent(transform, false);
            s.playOnAwake = false; s.spatialBlend = 0; s.dopplerLevel = 0;
            return s;
        }

        AudioClip[] Clips(string name)
        {
            if (clips.TryGetValue(name, out var found)) return found;
            var list = new List<AudioClip>();
            if (Resources.Load<AudioClip>("Sounds/" + name) is AudioClip one) list.Add(one);
            else for (int i = 1; Resources.Load<AudioClip>("Sounds/" + name + i) is AudioClip c; i++) list.Add(c);
            if (list.Count == 0) { Missing++; Debug.LogWarning("Missing sound " + name); }
            return clips[name] = list.ToArray();
        }

        void Fire(AudioSource s, string name, float volume, float pitch, float pan)
        {
            var c = Clips(name);
            if (c.Length == 0 || volume < 0.004f) return;
            s.Stop(); s.clip = c[Random.Range(0, c.Length)];
            s.volume = volume; s.pitch = pitch; s.panStereo = pan; s.Play();
        }

        AudioSource Free()
        {
            for (int i = 0; i < voices.Length; i++) { next = (next + 1) % voices.Length; if (!voices[next].isPlaying) return voices[next]; }
            return voices[next = (next + 1) % voices.Length];
        }

        /// A click in a menu.
        public void Ui(string name, float volume = 0.8f, float pitch = 1) => buttons.PlayOneShot(Pick(name), volume);
        AudioClip Pick(string name) { var c = Clips(name); return c.Length == 0 ? null : c[Random.Range(0, c.Length)]; }

        public void Play(string name, float volume = 1, float pitch = 1, float vary = 0.05f) => Fire(Free(), name, volume, pitch * Random.Range(1 - vary, 1 + vary), 0);

        /// Somewhere in the world: quieter with distance, left or right of you.
        public void At(string name, Vector3 where, float volume = 1, float pitch = 1, float reach = 60)
        {
            Place(where, reach, out float near, out float pan);
            Fire(Free(), name, volume * near, pitch * Random.Range(0.94f, 1.06f), pan);
        }

        /// Not more often than every few seconds.
        public void Seldom(string name, float every, float volume = 1, float pitch = 1)
        {
            if (resting.TryGetValue(name, out float until) && Time.time < until) return;
            resting[name] = Time.time + every;
            Play(name, volume, pitch);
        }

        void Place(Vector3 where, float reach, out float near, out float pan)
        {
            var d = where - ear.position;
            near = Mathf.Clamp01(1 - d.magnitude / reach); near *= near;
            pan = Mathf.Clamp(Vector3.Dot(ear.right, d.normalized), -1, 1) * 0.65f * Mathf.Clamp01(d.magnitude / 4);
        }

        /// Call every frame while it should sound; it fades out by itself afterwards.
        public void Loop(string name, float volume, float pitch = 1, float pan = 0)
        {
            if (!loops.TryGetValue(name, out var l))
            {
                if (Pick(name) is not AudioClip c) return;
                l = loops[name] = new Looped { Source = Source("Loop " + name) };
                l.Source.clip = c; l.Source.loop = true; l.Source.volume = 0;
            }
            l.Want = Mathf.Max(l.Want, volume); l.Pitch = pitch; l.Pan = pan;
        }

        public void LoopAt(string name, Vector3 where, float volume, float pitch = 1, float reach = 40)
        {
            Place(where, reach, out float near, out float pan);
            if (near > 0) Loop(name, volume * near, pitch, pan);
        }

        /// A tune for this frame. clear = 0: heard through a closed door.
        public void Tune(string name, float volume, float clear = 1) { if (volume <= tuneVolume) return; tune = name; tuneVolume = volume; tuneClear = clear; }

        // ---------- tools and vehicles ----------

        static readonly string[] motors = { "small", "grandma", "blower", "beast", "beast", "blower", "beast", "magic", "beast", "magic", "magic", "magic", "magic" };
        static readonly float[] pitches = { 1, 1, 1, 0.8f, 1.15f, 1.35f, 1.3f, 0.7f, 0.65f, 1.3f, 1.1f, 0.85f, 1.6f };

        /// The pitch climbs as the bag fills, so you can hear when it is time to go home.
        public void Motor(int tier, float fullness)
        {
            int i = Mathf.Clamp(tier - 3, 0, motors.Length - 1);
            Loop("motor_" + motors[i], 0.30f, pitches[i] * (0.9f + fullness * 0.45f));
            Loop("suck_sand", 0.55f, 1.05f - fullness * 0.15f);
        }

        /// Machine 0-3 with somebody inside.
        public void Engine(int kind, float speed, bool working, bool boost)
        {
            string id = new[] { "engine_trolley", "engine_harvester", "engine_mole", "engine_ufo" }[kind];
            float s = Mathf.Min(2, speed);
            Loop(id, kind == 3 ? 0.30f : 0.17f + 0.05f * s, kind == 3 ? 0.85f + s * 0.3f : 0.8f + s * 0.8f);
            if (boost) Loop("jet", 0.24f, 0.9f + s * 0.15f);
            if (!working) return;
            if (kind == 3) Loop("beam", 0.32f);
            Loop("suck_sand", 0.65f, kind == 1 ? 0.75f : 0.9f);
        }

        void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime;
            foreach (var l in loops.Values)
            {
                var s = l.Source;
                s.volume = Mathf.MoveTowards(s.volume, l.Want, dt * (l.Want > s.volume ? 2.4f : 1.8f));
                s.pitch = Mathf.Lerp(s.pitch, l.Pitch, 1 - Mathf.Exp(-6 * dt)); s.panStereo = Mathf.Lerp(s.panStereo, l.Pan, 6 * dt);
                if (s.volume > 0.002f && !s.isPlaying && !AudioListener.pause) s.Play(); else if (s.volume <= 0.002f && s.isPlaying) s.Stop();
                l.Want = 0;
            }
            Surroundings();
            Songs(dt);
        }

        void Surroundings()
        {
            var p = ear.position;
            float high = Mathf.Clamp01((p.y - 3) / 60), home = Mathf.Clamp01(1 - new Vector2(p.x, p.z).magnitude / 50);
            bool inside = game.Base && game.Base.Casino && game.Base.Casino.Inside(p);
            Loop("wind", (game.Bird && game.Bird.Running ? 0.6f : 0.22f + 0.3f * high) * (inside ? 0.1f : 1), 0.95f + high * 0.2f);
            if (home > 0 && !inside) Loop("crickets", 0.16f * home);
        }

        /// The desert song plays in the menu, and now and then while you work.
        void Songs(float dt)
        {
            if (tuneVolume <= 0)
            {
                if (!game.Playing) Tune("music_desert", 0.55f);
                else if ((musicPause -= dt) < 0)
                {
                    Tune("music_desert", 0.30f);
                    if ((song += dt) > 91) { song = 0; musicPause = Random.Range(120, 220); }
                }
            }
            if (tuneVolume > 0 && Pick(tune) is AudioClip c && music.clip != c)
            {
                if (music.volume > 0.01f) tuneVolume = 0;          // first let the old one fade out
                else { music.Stop(); music.clip = c; music.Play(); }
            }
            music.volume = Mathf.MoveTowards(music.volume, tuneVolume * Options.Music, dt * 0.6f);
            muffle.cutoffFrequency = Mathf.Lerp(muffle.cutoffFrequency, Mathf.Lerp(420, 20000, tuneClear), 1 - Mathf.Exp(-5 * dt));
            tuneVolume = 0; tuneClear = 1;
        }
    }
}

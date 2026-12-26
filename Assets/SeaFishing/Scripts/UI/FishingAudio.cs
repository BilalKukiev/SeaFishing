using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    public enum FishingCue { Cast, Splash, Landing, Tap, Purchase, Coins, Net }

    public sealed class FishingAudio : MonoBehaviour
    {
        [SerializeField, Range(0, 1)] private float volume = .65f;
        [SerializeField] private bool muted;
        [SerializeField] private AudioClip cast, splash, landing, tap, purchase, coins, net;
        [SerializeField] private Image[] volumeBars;
        [SerializeField] private AudioClip soundtrack;
        [SerializeField] private AudioClip secondSoundtrack;
        [SerializeField, Range(3, 5)] private float crossfadeSeconds = 4;
        [SerializeField, Range(0, 1)] private float musicVolume = .36f;
        [SerializeField, Range(0, 1)] private float ambienceVolume = .07f;
        private AudioSource music, incoming, water;
        private bool started, mixing, advanced;
        private float gain, overlap;
        private float nextRipple;
        private const string MusicKey = "SeaFishing.MusicPercent";
        private const string WaterKey = "SeaFishing.WaterPercent";
        private const string Preference = "SeaFishing.SoundPercent";
        private readonly System.Random variation = new System.Random();
        private AudioSource[] voices;
        private float[] nextPlay;
        private int percent, score, sea;
        private Text label;

        internal void Bind(Transform canvas, Button settings, SeaMenu menu)
        {
            var clips = new[] { cast, splash, landing, tap, purchase, coins, net };
            voices = new AudioSource[clips.Length];
            nextPlay = new float[clips.Length];
            for (int i = 0; i < clips.Length; i++)
                voices[i] = Source(clips[i]);
            label = settings.GetComponentInChildren<Text>(true);
            label.resizeTextForBestFit = true;
            percent = Read(Preference, 100);
            score = Read(MusicKey, percent);
            sea = Read(WaterKey, percent);
            music = Source(soundtrack);
            if (soundtrack == null)
                Debug.LogError("Не назначен музыкальный трек Fishing Audio.", this);
            else if (secondSoundtrack != null && secondSoundtrack != soundtrack &&
                     Mathf.Min(soundtrack.length, secondSoundtrack.length) > crossfadeSeconds * 2)
                incoming = Source(secondSoundtrack);
            else
                music.loop = true;
#if !UNITY_WEBGL || UNITY_EDITOR
            StartMusic();
#endif
            water = Source(splash);
            nextRipple = Time.unscaledTime + 4;
            menu.Channel("Музыка", 100, score, value => Save(value, percent, sea));
            menu.Channel("Эффекты", 0, percent, value => Save(score, value, sea));
            menu.Channel("Вода", -100, sea, value => Save(score, percent, value));
            settings.onClick.AddListener(menu.OpenSound);
            Apply();
            foreach (var button in canvas.GetComponentsInChildren<Button>(true))
                button.onClick.AddListener(() => Play(FishingCue.Tap));
        }

        private AudioSource Source(AudioClip clip)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.clip = clip;
            source.volume = 0;
            return source;
        }

        private static int Read(string key, int fallback) =>
            Mathf.Clamp(PlayerPrefs.GetInt(key, fallback), 0, 100);

        private void Save(int musicLevel, int effectLevel, int waterLevel)
        {
            PlayerPrefs.SetInt(MusicKey, score = musicLevel);
            PlayerPrefs.SetInt(Preference, percent = effectLevel);
            PlayerPrefs.SetInt(WaterKey, sea = waterLevel);
            PlayerPrefs.Save();
            Apply();
        }

        private void StartMusic()
        {
            if (started || music.clip == null) return;
            started = true;
            music.Play();
        }

        private void UpdateMusic()
        {
            float target = muted ? 0 : musicVolume * score / 100f;
            gain = Mathf.MoveTowards(gain, target, Time.unscaledDeltaTime * .22f);
            if (incoming == null)
            {
                music.volume = gain;
                return;
            }

            // Use playback time so a suspended browser audio context also freezes the fade.
            if (!mixing)
            {
                music.volume = gain;
                if (music.time > 0) advanced = true;
                if (!advanced) return;
                float remaining = music.clip.length - music.time;
                if (music.isPlaying && remaining > crossfadeSeconds) return;
                overlap = Mathf.Max(.01f, remaining);
                incoming.volume = 0;
                incoming.Play();
                mixing = true;
            }

            if (!incoming.isPlaying && music.isPlaying) return;
            float fraction = music.isPlaying ? Mathf.Clamp01(incoming.time / overlap) : 1;
            float angle = fraction * Mathf.PI * .5f;
            music.volume = gain * Mathf.Cos(angle);
            incoming.volume = gain * Mathf.Sin(angle);
            if (fraction < 1) return;

            music.Stop();
            music.volume = 0;
            (music, incoming) = (incoming, music);
            advanced = false;
            mixing = false;
        }

        private void Update()
        {
            if (music == null) return;
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!started)
            {
                var mouse = UnityEngine.InputSystem.Mouse.current;
                var touch = UnityEngine.InputSystem.Touchscreen.current;
                var keys = UnityEngine.InputSystem.Keyboard.current;
                if ((mouse != null && mouse.leftButton.wasPressedThisFrame) ||
                    (touch != null && touch.primaryTouch.press.wasPressedThisFrame) ||
                    (keys != null && keys.anyKey.wasPressedThisFrame))
                    StartMusic();
            }
#endif
            if (started) UpdateMusic();
            water.volume = muted ? 0 : ambienceVolume * sea / 100f;
            if (Time.unscaledTime < nextRipple || water.volume <= 0 || splash == null) return;
            nextRipple = Time.unscaledTime + variation.Next(6, 14);
            water.pitch = .38f + .2f * (float)variation.NextDouble();
            water.Play();
        }

        private void Apply()
        {
            int level = muted ? 0 : Mathf.Max(percent, Mathf.Max(score, sea));
            label.text = level == 0 ? "Без звука" : "Звук";
            for (int i = 0; i < volumeBars.Length; i++)
                volumeBars[i].color = level > i * 25
                    ? new Color32(255, 197, 87, 255)
                    : new Color32(157, 187, 193, 140);
            foreach (var voice in voices)
                voice.volume = muted ? 0 : volume * percent / 100f;
        }

        public void Play(FishingCue cue)
        {
            int i = (int)cue;
            var voice = voices[i];
            if (muted || percent == 0 || voice.clip == null || Time.unscaledTime < nextPlay[i])
                return;
            nextPlay[i] = Time.unscaledTime + (cue == FishingCue.Tap ? .065f : .12f);
            voice.volume = volume * percent / 100f;
            voice.pitch = .98f + (float)variation.NextDouble() * .04f;
            if (cue == FishingCue.Splash)
                voice.PlayDelayed(.14f);
            else
                voice.Play();
        }
    }
}

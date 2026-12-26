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
        [SerializeField, Range(0, 1)] private float musicVolume = .36f;
        [SerializeField, Range(0, 1)] private float ambienceVolume = .07f;
        private AudioSource music, water;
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
            music.loop = true;
            if (soundtrack != null) music.Play();
            else Debug.LogError("Не назначен музыкальный трек Fishing Audio.", this);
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

        private void Update()
        {
            if (music == null) return;
            float target = muted ? 0 : musicVolume * score / 100f;
            music.volume = Mathf.MoveTowards(music.volume, target, Time.unscaledDeltaTime * .22f);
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

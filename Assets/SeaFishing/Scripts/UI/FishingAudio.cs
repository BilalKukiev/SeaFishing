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
        private const string Preference = "SeaFishing.SoundPercent";
        private readonly System.Random variation = new System.Random();
        private AudioSource[] voices;
        private float[] nextPlay;
        private int percent;
        private Text label;

        public void Bind(Transform canvas, Button settings)
        {
            var clips = new[] { cast, splash, landing, tap, purchase, coins, net };
            voices = new AudioSource[clips.Length];
            nextPlay = new float[clips.Length];
            for (int i = 0; i < clips.Length; i++)
            {
                var voice = gameObject.AddComponent<AudioSource>();
                voice.playOnAwake = false;
                voice.spatialBlend = 0;
                voice.clip = clips[i];
                voices[i] = voice;
            }
            label = settings.GetComponentInChildren<Text>(true);
            label.resizeTextForBestFit = true;
            percent = Mathf.Clamp(PlayerPrefs.GetInt(Preference, 100) / 25, 0, 4) * 25;
            Apply();
            settings.onClick.AddListener(() =>
            {
                percent = percent == 0 ? 100 : percent - 25;
                PlayerPrefs.SetInt(Preference, percent);
                PlayerPrefs.Save();
                Apply();
            });
            foreach (var button in canvas.GetComponentsInChildren<Button>(true))
                button.onClick.AddListener(() => Play(FishingCue.Tap));
        }

        private void Apply()
        {
            label.text = percent == 0 || muted ? "Звук\nвыкл." : $"Звук\n{percent}%";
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

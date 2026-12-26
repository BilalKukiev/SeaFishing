using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    [System.Serializable]
    internal sealed class SeaMotion
    {
        [SerializeField, Range(0, 3)] private float waveSpeed = 1;
        [SerializeField, Range(0, 10)] private float boatAmplitude = 4;
        [SerializeField, Range(0, 2)] private float cloudSpeed = .6f;
        [SerializeField, Range(0, 1)] private float underwaterIntensity = .38f;
        [SerializeField, Range(.05f, .35f)] private float uiDuration = .14f;
        [SerializeField] private RectTransform boat, fisherman, front;
        private readonly Image[] air = new Image[8];
        private readonly Image[] ripples = new Image[5];
        private readonly Image[] reflections = new Image[8];
        private RectTransform cloud, haze;
        private Vector2 rearOrigin, frontOrigin, anglerOrigin;
        private float wave, wind, reward;
        private int lastBalance = -1;
        private Transform coin;

        private static Image Detail(RectTransform parent, string key, int index, float width, float alpha)
        {
            var image = FishStyle.Band(parent, key + index, new Vector2(.5f, .5f),
                new Vector2(width, width), Vector2.zero);
            image.sprite = SpriteAssets.Load("Sprites/UI/" + key);
            image.rectTransform.sizeDelta = new Vector2(width, width * image.sprite.rect.height / image.sprite.rect.width);
            image.color = new Color(1, 1, 1, alpha);
            image.preserveAspect = true;
            image.rectTransform.SetSiblingIndex(1);
            return image;
        }

        internal void Bind(RectTransform sky, RectTransform surface, RectTransform water)
        {
            cloud = Detail(sky, "Drift", 0, 242, .36f).rectTransform;
            haze = Detail(surface, "Drift", 0, 118, .32f).rectTransform;
            for (int i = 0; i < ripples.Length; i++)
                ripples[i] = Detail(surface, "Glint", i, 62 + i * 8, .28f);
            for (int i = 0; i < reflections.Length; i++)
                reflections[i] = Detail(sky, "Glint", i, 120 - i * 9, .52f);
            for (int i = 0; i < air.Length; i++)
                air[i] = Detail(water, "Air", i, 9 + i % 4 * 3, 0);
            rearOrigin = boat.anchoredPosition;
            frontOrigin = front.anchoredPosition;
            anglerOrigin = fisherman.anchoredPosition;
            foreach (var button in sky.root.GetComponentsInChildren<Button>(true))
            {
                var colors = button.colors;
                colors.fadeDuration = uiDuration;
                colors.normalColor = new Color(.88f, .9f, .92f);
                colors.highlightedColor = Color.white;
                colors.pressedColor = new Color(.72f, .78f, .82f);
                button.colors = colors;
            }
        }

        internal void Balance(Text label, int amount)
        {
            coin = label.rectTransform.Find("Coin");
            if (lastBalance >= 0 && amount > lastBalance) reward = 1;
            lastBalance = amount;
        }

        internal void Tick(bool title, bool diving)
        {
            float dt = Time.unscaledDeltaTime;
            wave += dt * waveSpeed;
            wind += dt * cloudSpeed;
            if (reward > 0 && coin != null)
            {
                reward = Mathf.MoveTowards(reward, 0, dt / (2 * uiDuration));
                float scale = 1 + .22f * Mathf.Sin(3.141593f * reward);
                coin.localScale = new Vector3(scale, scale, 1);
            }
            if (title)
            {
                cloud.anchoredPosition = new Vector2(-590 + 187 * Mathf.Sin(wind * .09f), 273);
                Waves(reflections, 550, -107, 35);
            }
            else if (diving)
            {
                for (int i = 0; i < air.Length; i++)
                {
                    float t = Mathf.Repeat(Time.unscaledTime * (.045f + .005f * i) + i * .37f, 1);
                    air[i].rectTransform.anchoredPosition =
                        new Vector2(-225 + i * 64 + 13 * Mathf.Sin(12 * t), -488 + 840 * t);
                    air[i].color = new Color(1, 1, 1, underwaterIntensity * Mathf.Sin(t * 3.141593f));
                }
            }
            else
            {
                haze.anchoredPosition = new Vector2(-106 + 83 * Mathf.Sin(wind * .12f), 345);
                Waves(ripples, 0, 31, 48);
                Vector2 bob = new Vector2(0, boatAmplitude * Mathf.Sin(wave * 1.45f));
                boat.anchoredPosition = rearOrigin + bob;
                front.anchoredPosition = frontOrigin + bob;
                fisherman.anchoredPosition = anglerOrigin + bob;
            }
        }

        private void Waves(Image[] strips, float x, float y, float spacing)
        {
            for (int i = 0; i < strips.Length; i++)
            {
                float phase = wave * 1.45f + i * 1.7f;
                float offset = strips == ripples ? (i % 2 == 0 ? -151 : 151) : 0;
                strips[i].rectTransform.anchoredPosition = new Vector2(
                    x + offset + 22 * Mathf.Sin(phase * .6f), y - spacing * i + 3 * Mathf.Sin(phase));
            }
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    public sealed class CatchRowView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Text speciesName, quantity, unitPrice, subtotal;

        public void Bind(FishSpecies species, Sprite sprite)
        {
            var style = FishStyle.Of(species);
            speciesName.text = $"{species.displayName}\n{style.title}";
            FishStyle.Band((RectTransform)transform, "RarityBase", new Vector2(0,.5f),
                new Vector2(14,80), new Vector2(13,0)).color = new Color32(14, 52, 72, 255);
            FishStyle.Band((RectTransform)transform, "Rarity", new Vector2(0,.5f),
                new Vector2(10,76), new Vector2(13,0)).color = style.color;
            CoinBalance.Set(unitPrice, $"{species.massGrams / 1000.0:0.##} кг   {species.price}");
            var panel = GetComponent<Image>();
            panel.sprite = SpriteAssets.Load("Sprites/UI/LagoonPanel");
            panel.type = Image.Type.Sliced;
            panel.color = Color.white;
            CenterIcon(icon);
            icon.sprite = sprite;
        }

        internal static void CenterIcon(Image icon)
        {
            var rect = icon.rectTransform;
            Vector2 center = Vector2.one * .5f;
            rect.anchoredPosition += Vector2.Scale(center - rect.pivot, rect.rect.size);
            rect.pivot = center;
            icon.useSpriteMesh = false;
            icon.preserveAspect = true;
        }

        public void Display(int count, int price, float top)
        {
            gameObject.SetActive(count > 0);
            var rect = (RectTransform)transform;
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, top);
            quantity.text = $"×{count}";
            CoinBalance.Set(subtotal, (count * price).ToString());
        }
    }
}

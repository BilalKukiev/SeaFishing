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
            (string rarity, string color) = species.rarity switch
            {
                "legendary" => ("Легендарная", "914400"),
                "epic" => ("Эпическая", "70258F"),
                "rare" => ("Редкая", "114BA2"),
                "uncommon" => ("Необычная", "00624A"),
                _ => ("Обычная", "27465A")
            };
            speciesName.supportRichText = true;
            speciesName.text = $"{species.displayName}\n<color=#{color}>{rarity}</color>";
            unitPrice.text = $"{species.price} монет / шт.\n{species.massGrams / 1000.0:0.##} кг / шт.";
            var panel = GetComponent<Image>();
            panel.sprite = Resources.Load<Sprite>("Sprites/UI/LagoonPanel");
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
            subtotal.text = $"{count * price} монет";
        }
    }
}

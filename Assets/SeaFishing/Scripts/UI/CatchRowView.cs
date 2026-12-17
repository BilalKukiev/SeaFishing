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
            string rarity = species.rarity switch
            {
                "epic" => "Эпическая",
                "rare" => "Редкая",
                "uncommon" => "Необычная",
                _ => "Обычная"
            };
            speciesName.text = $"{species.displayName}\n{rarity}";
            unitPrice.text = $"{species.price} монет / шт.\n{species.massGrams / 1000.0:0.##} кг / шт.";
            icon.sprite = sprite;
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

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
            speciesName.text = species.displayName;
            unitPrice.text = $"{species.price} монет / шт.";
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

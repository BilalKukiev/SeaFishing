using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SeaFishing
{
    public sealed class OfferHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
    {
        private Text caption;
        private string message;
        private bool hasPrice;
        internal System.Action OnShortage;

        internal void Set(string text, bool currency)
        {
            message = text;
            hasPrice = currency;
            if (string.IsNullOrEmpty(message)) Hide();
            if (caption != null && caption.transform.parent.gameObject.activeSelf)
                CoinBalance.Set(caption, message, hasPrice);
        }

        public void OnPointerEnter(PointerEventData data)
        {
            if (string.IsNullOrEmpty(message)) return;
            if (caption == null)
            {
                var rect = (RectTransform)transform;
                var panel = FishStyle.Band(rect, "Hint", new Vector2(0,.5f),
                    new Vector2(590, 116), new Vector2(-375, 0));
                panel.sprite = SpriteAssets.Load("Sprites/UI/DeckCard");
                panel.type = Image.Type.Sliced;
                caption = new GameObject("Details", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
                caption.rectTransform.SetParent(panel.transform, false);
                caption.rectTransform.sizeDelta = new Vector2(560, 104);
                caption.font = GetComponentInChildren<Text>().font;
                caption.fontSize = 24;
                caption.color = Color.white;
                caption.alignment = TextAnchor.MiddleCenter;
                caption.raycastTarget = false;
            }
            caption.transform.parent.gameObject.SetActive(true);
            CoinBalance.Set(caption, message, hasPrice);
        }

        public void OnPointerDown(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left && !GetComponent<Button>().interactable)
                OnShortage?.Invoke();
        }
        public void OnPointerExit(PointerEventData data) => Hide();
        private void OnDisable() => Hide();
        private void Hide()
        {
            if (caption != null) caption.transform.parent.gameObject.SetActive(false);
        }
    }
}

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SeaFishing
{
    internal sealed class SeaMenu
    {
        private readonly Font font;
        private readonly GameObject title;
        private readonly CanvasGroup play;
        private readonly Text message;
        internal bool Visible => title.activeSelf;

        internal SeaMenu(RectTransform pause, Button resume, Font font, UnityAction home, UnityAction quit)
        {
            this.font = font;
            play = pause.parent.gameObject.AddComponent<CanvasGroup>();
            var panel = resume.transform.parent;
            ActionButton(panel, "Home", "В главное меню", -72, false, home);
            ActionButton(panel, "Exit", "Выйти из игры", -172, false, quit);

            var background = Art(pause.parent.parent, "Title", "Dusk", 1920, 1080, 0);
            background.raycastTarget = true;
            title = background.gameObject;
            var card = Art(background.transform, "Panel", "Inlet", 768, 500, 0);
            Art(card.transform, "Frame", "TideFrame", 768, 500, 0);
            Label(card.transform, "Морская рыбалка", 66, 146, Color.white);
            Art(card.transform, "Wave", "Ripple", 192, 24, 68);
            ActionButton(card.transform, "Start", "Начать игру", -22, true, () => Show(false));
            ActionButton(card.transform, "Exit", "Выйти из игры", -130, false, quit);
            message = Label(background.transform, "", 30, -318, Color.white);
            Show(true);
        }

        internal void Show(bool visible, string notice = "")
        {
            play.interactable = !visible;
            play.blocksRaycasts = !visible;
            title.SetActive(visible);
            message.text = notice;
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
        }

        private static GameObject Element(Transform parent, string name, float width, float height, float y)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)obj.transform;
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(0, y);
            return obj;
        }

        private static Image Art(Transform parent, string name, string asset, int width, int height, int y)
        {
            var image = Element(parent, name, width, height, y).AddComponent<Image>();
            image.sprite = Resources.Load<Sprite>("Sprites/UI/" + asset);
            if (asset == "Inlet" || asset == "TideFrame")
                image.type = Image.Type.Sliced;
            image.raycastTarget = false;
            return image;
        }

        private Text Label(Transform parent, string text, int size, int y, Color color)
        {
            var label = Element(parent, "Label", ((RectTransform)parent).sizeDelta.x, 92, y).AddComponent<Text>();
            label.text = text;
            label.font = font;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            return label;
        }

        private void ActionButton(Transform parent, string name, string text, int y, bool primary, UnityAction click)
        {
            var face = Art(parent, name, primary ? "SunButton" : "SeaButton", 432, 84, y);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.onClick.AddListener(click);
            Label(face.transform, text, 33, 0, primary ? (Color)new Color32(8, 35, 56, 255) : Color.white);
        }
    }
}

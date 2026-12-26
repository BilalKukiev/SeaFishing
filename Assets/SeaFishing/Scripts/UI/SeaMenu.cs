using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SeaFishing
{
    internal sealed class SeaMenu
    {
        private static readonly Color Cream = new Color32(244, 237, 223, 255);
        private readonly Font font;
        private readonly GameObject title, sound;
        private readonly Transform mixer;
        private readonly CanvasGroup play;
        private readonly Text message;
        internal bool Visible => title.activeSelf;
        internal bool Adjusting => sound.activeSelf;
        internal RectTransform Sky => (RectTransform)title.transform;

        internal SeaMenu(RectTransform pause, Button resume, Font font, UnityAction openCollection,
            UnityAction home, UnityAction quit)
        {
            this.font = font;
            play = pause.parent.gameObject.AddComponent<CanvasGroup>();
            var panel = resume.transform.parent;
            ActionButton(panel, "OpenCollection", "Коллекция рыб", 136, openCollection);
            ActionButton(panel, "Home", "В главное меню", -72, home);
            ActionButton(panel, "Exit", "Выйти из игры", -172, quit);

            var root = pause.parent.parent;
            var background = Art(root, "Title", "Twilight", 1920, 1080, 0);
            background.raycastTarget = true;
            title = background.gameObject;
            var card = Art(Sky, "Panel", "Inlet", 780, 600, 0);
            Art(card.transform, "Frame", "TideFrame", 780, 600, 0);
            StyleTitle(Label(card.transform, "Морская рыбалка", 66, 191), true);
            var wave = Art(card.transform, "Wave", "Glint", 180, 24, 115);
            wave.color = new Color32(137, 237, 220, 255);
            ActionButton(card.transform, "Start", "Начать игру", 35, () => Show(false));
            ActionButton(card.transform, "Settings", "Настройки", -66, OpenSound);
            ActionButton(card.transform, "Exit", "Выйти из игры", -167, quit);
            message = Label(Sky, "", 30, -365);

            var shade = Element(root, "Sound", 1920, 1080, 0).AddComponent<Image>();
            shade.color = new Color(0, .06f, .12f, .74f);
            sound = shade.gameObject;
            mixer = Art(shade.transform, "Mixer", "Inlet", 810, 650, 0).transform;
            Art(mixer, "Frame", "TideFrame", 810, 650, 0);
            Label(mixer, "Настройки звука", 44, 223);
            ActionButton(mixer, "Back", "Готово", -222, CloseSound);
            CloseSound();
            Show(true);
        }

        internal void Channel(string name, int y, int value, System.Action<int> change)
        {
            var caption = Label(mixer, "", 32, y);
            void Adjust(int delta)
            {
                value = Mathf.Clamp(value + delta, 0, 100);
                caption.text = name + (value == 0 ? "   выкл." : $"   {value}%");
                if (delta != 0) change(value);
            }
            Adjust(0);
            ActionButton(mixer, name + "Down", "−", y, () => Adjust(-25), -300, 88);
            ActionButton(mixer, name + "Up", "+", y, () => Adjust(25), 300, 88);
        }

        internal void OpenSound()
        {
            sound.transform.SetAsLastSibling();
            sound.SetActive(true);
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
        }

        internal void CloseSound()
        {
            sound.SetActive(false);
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
        }

        internal static void StyleTitle(Text text, bool large)
        {
            text.font = Resources.Load<Font>("Fonts/Lora-Bold");
            text.text = "Морская рыбалка";
            text.color = large ? Cream : (Color)new Color32(20, 48, 62, 255);
            text.resizeTextForBestFit = true;
            text.resizeTextMaxSize = large ? 66 : 36;
            text.resizeTextMinSize = large ? 48 : 26;
            text.fontSize = text.resizeTextMaxSize;
            var shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectDistance = large ? new Vector2(2, -4) : new Vector2(1, -2);
            shadow.effectColor = large ? new Color(0, .06f, .15f, .75f) : new Color(1, 1, 1, .7f);
        }

        internal void Show(bool visible, string notice = "")
        {
            play.interactable = !visible;
            play.blocksRaycasts = !visible;
            play.alpha = visible ? 0 : 1;
            title.SetActive(visible);
            message.text = notice;
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
        }

        private static GameObject Element(Transform parent, string name, float width, float height, int y)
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
            image.sprite = SpriteAssets.Load("Sprites/UI/" + asset);
            if (asset == "Inlet" || asset == "TideFrame" || asset == "NavigationButton" || asset == "ButtonFace") image.type = Image.Type.Sliced;
            else image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        private Text Label(Transform parent, string text, int size, int y)
        {
            var box = (RectTransform)parent;
            var label = Element(parent, "Label", box.sizeDelta.x - 12, Mathf.Min(108, box.sizeDelta.y), y).AddComponent<Text>();
            label.text = text;
            label.font = font;
            label.fontSize = size;
            label.color = Cream;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            return label;
        }

        private void ActionButton(Transform parent, string name, string text, int y, UnityAction click, int x = 0, int width = 432)
        {
            bool primary = name == "Start" || name == "Back";
            var face = Art(parent, name, primary ? "ButtonFace" : "NavigationButton", width, 84, y);
            face.rectTransform.anchoredPosition = new Vector2(x, y);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.onClick.AddListener(click);
            var caption = Label(face.transform, text, 33, 3);
            if (primary) caption.color = new Color32(8, 35, 56, 255);
        }
    }
}

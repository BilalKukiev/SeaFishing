using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SeaFishing
{
    public sealed class FishingGame : MonoBehaviour
    {

        private readonly List<Image> fishImages = new();
        [SerializeField] private List<Button> tabs = new();
        [SerializeField] private List<GameObject> pages = new();
        [SerializeField] private UpgradeOfferView[] upgradeOffers = System.Array.Empty<UpgradeOfferView>();
        private FishingRules rules;
        private FishingSession session;
        private SaveService saves;
        [SerializeField] private HarborView harbor;
        [SerializeField] private QuestView questView;
        [SerializeField] private FishingAudio sounds;
        private bool suspended;
        private readonly CatchLedger ledger = new();
        private readonly Dictionary<FishSpecies, Sprite> sprites = new();
        private readonly Dictionary<FishSpecies, CatchRowView> rows = new();
        [SerializeField] private ScrollRect catchScroll;
        [SerializeField] private CatchRowView rowTemplate;
        [SerializeField] private Image fishPrefab;
        [SerializeField] private Button settingsButton, menuButton, resumeButton, dismissMenuButton;

        [SerializeField] private RectTransform lane, surface, water, fishingLine, hook, powerMarker;
        [SerializeField] private RectTransform toast;
        [SerializeField] private Button castButton, sellButton;
        [SerializeField] private Text balance, caught, status, total, empty, toastText;
        [SerializeField] private GameObject power, catchIndicator, fishingInput;
        [SerializeField] private RectTransform menu;
        private float toastUntil;
        private float? pointerX;
        private int pointerId = int.MinValue;

        private void Awake()
        {
            if (lane == null)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("SeaFishingCanvas");
                enabled = false;
                return;
            }
            try
            {
                rules = FishingRulesLoader.Load();
            }
            catch (System.ArgumentException error)
            {
                Debug.LogError($"Ошибка правил рыбалки: {error.Message}", this);
                enabled = false;
                return;
            }
            session = new FishingSession(rules);
            saves = new SaveService(Application.persistentDataPath, rules, session.Upgrades, ledger);
            string notice = saves.Load();
            session.CastFinished += FinishCast;
            foreach (FishSpecies species in rules.species)
            {
                Sprite sprite = Resources.Load<Sprite>(species.spritePath);
                sprites.Add(species, sprite);
                var view = rows.Count == 0 ? rowTemplate : Instantiate(rowTemplate, rowTemplate.transform.parent);
                view.Bind(species, sprite);
                rows.Add(species, view);
            }
            balanceView = new CoinBalance(balance, 46);
            titleScreen = new SeaMenu(menu, resumeButton, balance.font, ReturnHome, ExitGame);
            sounds.Bind(lane.root, settingsButton);
            questView.Bind(saves.Quests, rules.species, quest =>
            {
                bool paid = saves.Claim(quest.id);
                if (paid) sounds.Play(FishingCue.Coins);
                RefreshLedger();
                ShowToast(paid ? $"+{quest.reward} монет за квест" : "Не удалось сохранить награду");
            });
            harbor.Bind(saves.Net, ledger, sprites, (message, cue) =>
            {
                RefreshLedger();
                if (cue.HasValue) sounds.Play(cue.Value);
                ShowToast(saves.Save() ? message : "Изменения не сохранены");
            });
            for (int index = 0; index < tabs.Count; index++)
            {
                int tab = index;
                tabs[index].onClick.AddListener(() =>
                {
                    if (tab < pages.Count)
                        Select(tab);
                    else if (session.Phase == CastPhase.Ready)
                        harbor.Open(tab == 4);
                    else
                        ShowToast("Сначала заверши заброс");
                });
            }
            castButton.onClick.AddListener(PressCast);
            sellButton.onClick.AddListener(Sell);
            foreach (var offer in upgradeOffers)
                offer.Bind(BuyUpgrade);
            menuButton.onClick.AddListener(() => SetMenuVisible(true));
            resumeButton.onClick.AddListener(() => SetMenuVisible(false));
            dismissMenuButton.onClick.AddListener(() => SetMenuVisible(false));
            var input = fishingInput.GetComponent<FishingPointer>();
            input.Pressed = data =>
            {
                if (session.Phase == CastPhase.Aim)
                    PressCast();
                else if (session.Phase == CastPhase.Rise && pointerId == int.MinValue)
                {
                    pointerId = data.pointerId;
                    TrackPointer(data.position);
                }
            };
            input.Dragged = data =>
            {
                if (session.Phase == CastPhase.Rise && (pointerId == int.MinValue || pointerId == data.pointerId))
                {
                    pointerId = data.pointerId;
                    TrackPointer(data.position);
                }
            };
            input.Released = data =>
            {
                if (pointerId == data.pointerId)
                {
                    pointerId = int.MinValue;
                    pointerX = null;
                }
            };
            SetMenuVisible(false);
            Select(0);
            if (notice != null)
                ShowToast(notice);
            RefreshLedger();
            SyncFishing();
        }


        private SeaMenu titleScreen;
        private CoinBalance balanceView;

        private void ReturnHome()
        {
            SetMenuVisible(false);
            titleScreen.Show(true, saves.Save() ? "" : "Не удалось сохранить прогресс");
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void SeaFishingExit();
#endif

        private void ExitGame()
        {
            SetMenuVisible(false);
            if (!saves.Save())
            {
                titleScreen.Show(true, "Не удалось сохранить прогресс. Повторите попытку.");
                return;
            }
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
            Screen.fullScreen = false;
            titleScreen.Show(true);
            SeaFishingExit();
#else
            Application.Quit();
#endif
        }

        private void OnApplicationPause(bool paused)
        {
            suspended = paused;
            if (paused)
                SaveTimer();
        }

        private void OnApplicationQuit() => SaveTimer();

        private void SaveTimer()
        {
            if (saves != null && saves.Net.Open && !saves.Save())
                ShowToast("Таймер сети не сохранён");
        }

        private void Update()
        {
            if (suspended || titleScreen.Visible)
                return;
            if (saves.Net.Tick(Time.deltaTime, UnityEngine.Random.Range))
            {
                harbor.Refresh();
                questView.Refresh();
                if (!saves.Save())
                    ShowToast("Улов сети не сохранён");
            }
            harbor.RefreshTimer();
            if (toast.gameObject.activeSelf && Time.unscaledTime >= toastUntil)
                toast.gameObject.SetActive(false);
            if (harbor.Visible)
            {
                if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                    harbor.Close();
                return;
            }
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                SetMenuVisible(!menu.gameObject.activeSelf);
            if (menu.gameObject.activeSelf)
                return;

            var mouse = Mouse.current;
            if (session.Phase == CastPhase.Rise && pointerId == int.MinValue && mouse != null)
            {
                Vector2 position = mouse.position.ReadValue();
                if (RectTransformUtility.RectangleContainsScreenPoint(lane, position))
                    TrackPointer(position);
            }
            session.Step(Mathf.Min(Time.deltaTime, .05f), pointerX);
            SyncFishing();
        }


        private void SetMenuVisible(bool visible)
        {
            pointerId = int.MinValue;
            pointerX = null;
            menu.gameObject.SetActive(visible);
        }

        private void Select(int index)
        {
            for (int tab = 0; tab < tabs.Count; tab++)
                SetButtonPalette(tabs[tab], tab == index ? new Color32(113, 246, 214, 255) : Color.white);
            for (int page = 0; page < pages.Count; page++)
                pages[page].SetActive(page == index);
        }

        private void PressCast()
        {
            if (session.Phase != CastPhase.Ready && session.Phase != CastPhase.Aim)
                return;

            session.Press();
            if (session.Phase == CastPhase.Sink)
            {
                sounds.Play(FishingCue.Cast);
                sounds.Play(FishingCue.Splash);
                for (int i = 0; i < session.Shoal.Count; i++)
                {
                    if (i == fishImages.Count)
                        fishImages.Add(Instantiate(fishPrefab, water));
                    var fish = session.Shoal[i];
                    var image = fishImages[i];
                    image.name = fish.Species.displayName;
                    image.sprite = sprites[fish.Species];
                    image.preserveAspect = true;
                    image.rectTransform.sizeDelta = new Vector2(fish.Species.width,
                        fish.Species.width * image.sprite.rect.height / image.sprite.rect.width);
                }
                for (int i = session.Shoal.Count; i < fishImages.Count; i++)
                    fishImages[i].gameObject.SetActive(false);
                hook.SetAsLastSibling();
                pointerX = null;
            }
            SyncFishing();
            RefreshUpgrades();
        }

        private void TrackPointer(Vector2 screen)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(lane, screen, null, out Vector2 local))
                pointerX = local.x;
        }

        private void SyncFishing()
        {
            bool underwater = session.Phase == CastPhase.Sink || session.Phase == CastPhase.Rise;
            bool aiming = session.Phase == CastPhase.Aim;
            surface.gameObject.SetActive(!underwater);
            water.gameObject.SetActive(underwater);
            power.SetActive(aiming);
            fishingInput.SetActive(aiming || underwater);
            castButton.interactable = session.Phase == CastPhase.Ready;
            powerMarker.anchoredPosition = new Vector2(21 + 414 * session.Power, -66);
            if (!underwater)
                return;

            float viewOffset = Mathf.Max(0, session.Depth - 555);
            float hookY = 148 + session.Depth - viewOffset;
            fishingLine.anchoredPosition = new Vector2(session.HookX, 0);
            fishingLine.sizeDelta = new Vector2(3, hookY);
            hook.anchoredPosition = new Vector2(session.HookX - 13, -hookY);
            for (int i = 0; i < session.Shoal.Count; i++)
            {
                var fish = session.Shoal[i];
                var image = fishImages[i];
                float y = 148 + fish.Depth - viewOffset;
                bool visible = !fish.Caught && y >= -fish.Species.width && y <= water.rect.height + fish.Species.width;
                if (visible != image.gameObject.activeSelf)
                    image.gameObject.SetActive(visible);
                if (!visible)
                    continue;
                image.rectTransform.localScale = new Vector3(fish.Speed > 0 ? -1 : 1, 1, 1);
                image.rectTransform.anchoredPosition = new Vector2(fish.X, -y);
            }
            caught.text = $"Поймано за заброс: {session.Caught}/{session.Capacity}";
            status.text = session.Phase == CastPhase.Sink ? "Крючок погружается" : "Веди крючок влево и вправо";
        }

        private void FinishCast(int amount)
        {
            pointerId = int.MinValue;
            pointerX = null;
            foreach (var fish in session.Shoal)
                if (fish.Caught)
                {
                    ledger.Store(fish.Species);
                    saves.Quests.RecordFish(fish.Species);
                }
            if (amount > 0) sounds.Play(FishingCue.Landing);
            saves.Quests.RecordCast(amount);
            RefreshLedger();
            if (amount > 0 && !saves.Save())
                ShowToast("Улов не сохранён");
            status.text = amount == 0 ? "Заход завершён без улова" : $"Поймано за заброс: {amount}";
        }

        private void Sell()
        {
            int proceeds = ledger.Sell();
            if (proceeds > 0) sounds.Play(FishingCue.Coins);
            saves.Quests.RecordSale(proceeds);
            RefreshLedger();
            ShowToast(saves.Save() ? $"+{proceeds} монет за улов" : "Продажа не сохранена");
        }

        private void BuyUpgrade(UpgradeKind kind)
        {
            if (!session.Upgrades.TryPurchase(kind, session.Phase, ledger))
                return;

            RefreshLedger();
            sounds.Play(FishingCue.Purchase);
            ShowToast(saves.Save() ? "Улучшение куплено" : "Покупка не сохранена");
        }

        private void RefreshUpgrades()
        {
            foreach (var offer in upgradeOffers)
                offer.Refresh(session.Upgrades, session.Phase, ledger.Balance);
        }

        private void RefreshLedger()
        {
            empty.text = "Улов пока пуст. Забрось удочку, чтобы поймать первую рыбу.";
            int value = ledger.Value;
            const float rowHeight = 109;
            int visible = 0;
            long grams = 0;
            foreach (var species in rules.species)
            {
                int count = ledger.Count(species);
                rows[species].Display(count, species.price, -visible * rowHeight);
                grams += (long)count * species.massGrams;
                if (count > 0)
                    visible++;
            }
            catchScroll.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, visible * rowHeight);
            if (visible == 0)
            {
                catchScroll.StopMovement();
                catchScroll.content.anchoredPosition = Vector2.zero;
            }
            harbor.Refresh();
            questView.Refresh();
            balanceView.Display(ledger.Balance.ToString());
            RefreshUpgrades();
            total.text = $"{ledger.Quantity} шт.    {grams / 1000.0:0.##} кг    {value} монет";
            empty.gameObject.SetActive(value == 0);
            sellButton.interactable = value > 0;
            catchIndicator.SetActive(value > 0);
            if (session.Phase == CastPhase.Ready)
            {
                caught.text = $"Улов: {ledger.Quantity}";
                status.text = string.Empty;
            }
        }

        private void ShowToast(string message)
        {
            toastText.text = message;
            toast.gameObject.SetActive(true);
            toastUntil = Time.unscaledTime + 1.8f;
        }

        private static void SetButtonPalette(Button button, Color color)
        {
            var colors = button.colors;
            colors.normalColor = color;
            colors.highlightedColor = new Color(color.r * 1.16f, color.g * 1.16f, color.b * 1.16f, 1);
            colors.pressedColor = Color.Lerp(color, Color.black, .2f);
            colors.selectedColor = color;
            colors.disabledColor = new Color32(139, 182, 182, 255);
            button.targetGraphic.color = Color.white;
            button.colors = colors;
        }

    }
}

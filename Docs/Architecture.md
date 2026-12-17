# Архитектура

Исходный аудит сделан по коммиту `499fb517f0639e9a0a6d27fdaeaf289951b60cc0`. Описание включает последующее подключение улучшений к основной Canvas-сцене.

## Сцены

| Путь от корня | Состояние |
|---|---|
| `Assets/SeaFishing/Scenes/SeaFishingCanvas.unity` | Первая включённая сцена в `ProjectSettings/EditorBuildSettings.asset`. Содержит экранный Canvas, EventSystem, графику поверхности и воды, зону ловли, меню и вкладки. Canvas рассчитан на 1920 × 1080. |
| `Assets/SeaFishing/Scenes/SeaFishing.unity` | Содержит только объект `Fishing Game` с компонентом `FishingGame` без привязок интерфейса. При пустом `lane` метод `Awake` запрашивает загрузку `SeaFishingCanvas` по имени. Сцена-переходник отсутствует в списке сборки. |
| `Assets/Scenes/SampleScene.unity` | Шаблонная сцена с камерой и Global Light 2D. Вторая включённая сцена сборки. |
| `Assets/Settings/Scenes/URP2DSceneTemplate.unity` | Сцена для шаблона URP 2D с камерой и Global Light 2D. В сборку не включена. |

## Компоненты

Пути в таблице приведены от `Assets/SeaFishing/`.

| Файл | Ответственность |
|---|---|
| `Scripts/Gameplay/FishingRules.cs` | Сериализуемые модели `FishingRules` и `FishSpecies` для общих настроек и характеристик каждого вида. |
| `Scripts/Gameplay/FishingSession.cs` | Состояние одного заброса, выбор видов, перемещение, геометрическая проверка поимки, событие `CastFinished`. Использует `Mathf` и `UnityEngine.Random`; ссылок на объекты сцены нет. |
| `Scripts/Gameplay/FishingGame.cs` | Оркестратор сцены. Загружает конфиг и спрайты, связывает кнопки и указатель, обновляет визуал, переносит результат в садок, отображает продажу и связывает строки магазина с покупкой. |
| `Scripts/Gameplay/FishingUpgrades.cs` | Таблицы уровней, состояние купленных улучшений, допуск к покупке и эффективные характеристики. |
| `Scripts/Economy/CatchLedger.cs` | Учёт количества и стоимости по видам, продажа, баланс и списание монет. |
| `Scripts/UI/UpgradeOfferView.cs` | Сериализованные привязки строки магазина, подписи, состояние кнопки и передача нажатия. |
| `Scripts/UI/FishingPointer.cs` | Передаёт события нажатия, перетаскивания и отпускания от EventSystem в `FishingGame`. |
| `Scripts/UI/CatchRowView.cs` | Привязывает иконку и название вида, обновляет количество и стоимость. |
| `Editor/BuildFishingScene.cs` | Команда `Tools → Sea Fishing → Build or Open Scene` открывает сохранённую сцену и переставляет её на первое место в списке сборки. |
| `Editor/FishingArtImporter.cs` | Импортирует текстуры проекта как одиночные спрайты, задаёт фильтрацию Point, отключает mipmaps и компрессию, задаёт рамки выбранных UI-спрайтов. |
| `Editor/RefreshCatchLabels.cs` | При открытии сцены обновляет старую подпись, начинающуюся с «Садок», и помечает сцену изменённой при совпадении условия. |

`Assets/Welcome/Welcome2DScript.cs` относится к приветственному экрану шаблона Unity и открывает страницу материалов по 2D.

## Поток данных

1. `FishingGame.Awake` читает `Resources/Data/FishingRules.json` через `Resources.Load<TextAsset>("Data/FishingRules")` и `JsonUtility.FromJson<FishingRules>`. Отсюда создаётся `FishingSession`. Спрайты загружаются по каждому `spritePath`. Для первого вида используется `rowTemplate` из сцены, для остальных создаются копии той же строки.
2. Кнопки и `FishingPointer` передают команды в `FishingGame`. `Update` передаёт в `FishingSession.Step` время кадра с ограничением 0,05 с и координату указателя. `SyncFishing` отображает состояние сессии.
3. `PressCast` создаёт экземпляры `Prefabs/SwimmingFish.prefab` под объектом воды и подставляет спрайт вида. Префаб содержит uGUI Image размером 82 × 39, сохраняет пропорции спрайта и пропускает попадания указателя к другим UI-элементам.
4. `CastFinished` вызывает `FishingGame.FinishCast`. Пойманные рыбы передаются в `CatchLedger.Store`, затем `RefreshLedger` обновляет строки, баланс и кнопку продажи.

5. `FishingGame` привязывает `upgradeOffers` из вкладки «Улучшения». `FishingUpgrades.TryPurchase` проверяет фазу, наличие следующего уровня и монет, затем списывает цену через `CatchLedger.TrySpend`. `FishingSession` читает обновлённые характеристики. `RefreshUpgrades` обновляет карточки после смены доступности и баланса.

## Графика и зависимости

В `Resources/Sprites/Environment` лежат `Boat`, `Fisherman`, `Sunset`, `DeepWater`. В `Sprites/Fish` лежат восемь отдельных спрайтов рыб. В `Sprites/UI` используются `ButtonFace`, `NavigationButton`, `MenuFrame`, `PanelFill`. Все шестнадцать ресурсов — PNG. Разметку, кнопки и привязки хранит Canvas-сцена. Скрипты обновляют состояния, положение крючка и визуал рыб.

`Packages/manifest.json` задаёт URP 17.6.0, Input System 1.20.0, uGUI 2.6.0 и Test Framework 1.8.0. Там же перечислены инструменты 2D, импортеры Aseprite и PSD, Tilemap, Timeline, Visual Scripting и редакторские пакеты. Транзитивные версии фиксирует `packages-lock.json`. `ProjectSettings/ProjectSettings.asset` использует `activeInputHandler: 1`, название продукта `Sea_fishing` и базовое разрешение 1920 × 1080. Профили URP и файл действий ввода находятся в `Assets/Settings`.

[Повторный аудит и план расширения](Progression.md) по состоянию на 3c409fd.

## Изменения после аудита

FishingRulesLoader загружает JSON и проверяет наличие спрайтов через Resources.Load. FishingRulesValidator проверяет таблицы до создания сессии. При ошибке данных FishingGame отключается с сообщением в Console. SpeciesPicker выбирает вид по целочисленным весам и проверяет покрытие при покупке лески. FishingGame задаёт ширину изображения по виду с сохранением пропорций. Область поимки не зависит от размера спрайта.

## Садок и профиль

В SeaFishingCanvas компонент ScrollRect с RectMask2D ограничивает список четырьмя видимыми строками. CatchContent меняет высоту по числу видов в садке. Продажа и итог находятся вне прокрутки.

Scripts/Persistence/SaveService записывает sea-fishing-v1.json в Application.persistentDataPath после результативного заброса, продажи и покупки. В Windows по умолчанию это LocalLow производителя и продукта. SaveData содержит версию, тики UTC, баланс, три уровня и пары id/количество. Стоимость пересчитывается по действующим ценам. Незавершённый заброс не сохраняется.

Запись идёт во временный файл с последующей заменой и копией .bak предыдущей операции. При повреждении загружается копия и исходник переносится в .invalid с отметкой времени. Возможна потеря последней операции. Если оба файла нечитаемы или обнаружена будущая версия, запись блокируется до перезапуска. Скопируйте файлы перед восстановлением. При сбое записи прогресс остаётся в памяти до следующего успешного сохранения.

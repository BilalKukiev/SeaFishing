# Sea Fishing — изменения

Unity 6000.6.4f1. Основная сцена: Assets/SeaFishing/Scenes/SeaFishingCanvas.unity. В Unity Hub откройте папку с Assets, Packages и ProjectSettings.

## Архитектура

FishingSession отвечает за фазы заброса, глубину, движение и поимку. FishingGame связывает результат захода с экраном и балансом. CatchLedger считает количество по видам и стоимость продажи. CatchRowView показывает одну строку улова. Используется сохранённая сцена Canvas и один префаб плавающей рыбы для всех видов. Чтобы добавить вид, положите его спрайт в Resources и добавьте запись в массив species файла FishingRules.json. Глубина измеряется в игровых единицах от поверхности.

## Проверка

Проверены синтаксис C#, уникальность и сохранение GUID, внутренние ссылки основной сцены, путь и GUID первой сцены, конфигурация видов и наличие PNG. Unity Editor в среде отсутствует, компиляция сборок Unity, визуальная проверка и Play Mode требуют локального запуска.

Контрольный проход: слабый заброс — только сардина; средний или сильный заброс — скумбрия в нижней части зоны. На подъёме подведите крючок к рыбе. Две сардины и одна скумбрия должны дать 145 монет. После продажи садок пуст, кнопка недоступна. Откройте меню во время заброса, закройте его и проверьте продолжение с прежней позиции.

## Перемещения (вместе с исходным .meta)

- Assets/SeaFishing/SeaFishingCanvas.unity → Assets/SeaFishing/Scenes/SeaFishingCanvas.unity
- Assets/SeaFishing/SeaFishing.unity → Assets/SeaFishing/Scenes/SeaFishing.unity
- Assets/SeaFishing/Resources/FishingRules.json → Assets/SeaFishing/Resources/Data/FishingRules.json
- Assets/SeaFishing/Scripts/FishingGame.cs → Assets/SeaFishing/Scripts/Gameplay/FishingGame.cs
- Assets/SeaFishing/Scripts/FishingPointer.cs → Assets/SeaFishing/Scripts/UI/FishingPointer.cs
- Assets/SeaFishing/Scripts/FishingSession.cs → Assets/SeaFishing/Scripts/Gameplay/FishingSession.cs
- Assets/SeaFishing/Resources/Sprites/Boat.png → Assets/SeaFishing/Resources/Sprites/Environment/Boat.png
- Assets/SeaFishing/Resources/Sprites/Sunset.png → Assets/SeaFishing/Resources/Sprites/Environment/Sunset.png
- Assets/SeaFishing/Resources/Sprites/MenuFrame.png → Assets/SeaFishing/Resources/Sprites/UI/MenuFrame.png
- Assets/SeaFishing/Resources/Sprites/DeepWater.png → Assets/SeaFishing/Resources/Sprites/Environment/DeepWater.png
- Assets/SeaFishing/Resources/Sprites/Sardine.png → Assets/SeaFishing/Resources/Sprites/Fish/Sardine.png
- Assets/SeaFishing/Resources/Sprites/Fisherman.png → Assets/SeaFishing/Resources/Sprites/Environment/Fisherman.png
- Assets/SeaFishing/Resources/Sprites/ButtonFace.png → Assets/SeaFishing/Resources/Sprites/UI/ButtonFace.png
- Assets/SeaFishing/Resources/Sprites/PanelFill.png → Assets/SeaFishing/Resources/Sprites/UI/PanelFill.png

## Новые файлы и папки (с .meta)

- Assets/SeaFishing/Prefabs
- Assets/SeaFishing/Prefabs/SwimmingFish.prefab
- Assets/SeaFishing/Resources/Data
- Assets/SeaFishing/Resources/Sprites/Environment
- Assets/SeaFishing/Resources/Sprites/Fish
- Assets/SeaFishing/Resources/Sprites/Fish/Mackerel.png
- Assets/SeaFishing/Resources/Sprites/UI
- Assets/SeaFishing/Resources/Sprites/UI/NavigationButton.png
- Assets/SeaFishing/Scenes
- Assets/SeaFishing/Scripts/Economy
- Assets/SeaFishing/Scripts/Economy/CatchLedger.cs
- Assets/SeaFishing/Scripts/Gameplay
- Assets/SeaFishing/Scripts/Gameplay/FishingRules.cs
- Assets/SeaFishing/Scripts/UI
- Assets/SeaFishing/Scripts/UI/CatchRowView.cs

## Изменённое содержимое

- Assets/SeaFishing/Scenes/SeaFishingCanvas.unity
- Assets/SeaFishing/Resources/Data/FishingRules.json
- Assets/SeaFishing/Editor/FishingArtImporter.cs
- Assets/SeaFishing/Editor/BuildFishingScene.cs
- Assets/SeaFishing/Scripts/Gameplay/FishingGame.cs
- Assets/SeaFishing/Scripts/Gameplay/FishingSession.cs
- ProjectSettings/EditorBuildSettings.asset

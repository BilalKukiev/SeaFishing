# История изменений Sea Fishing

## Игровые системы
- Добавлены семь звуковых эффектов и настройка громкости.
- Снасти расширены до 20 уровней. Число позиций увеличено до 30, распределение учитывает предпочтительные глубины.

- Реализованы восемь видов рыб, продажа, улучшения и локальное сохранение профиля.
- Добавлены сеть, развитие хижины, задания и разовые награды.
- [Архитектура](Docs/Architecture.md) и [сценарии проверки](Docs/Testing.md).

## Начальная реорганизация проекта

### Перемещения (вместе с исходным .meta)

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

### Новые файлы и папки (с .meta)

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

### Изменённое содержимое

- Assets/SeaFishing/Scenes/SeaFishingCanvas.unity
- Assets/SeaFishing/Resources/Data/FishingRules.json
- Assets/SeaFishing/Editor/FishingArtImporter.cs
- Assets/SeaFishing/Editor/BuildFishingScene.cs
- Assets/SeaFishing/Scripts/Gameplay/FishingGame.cs
- Assets/SeaFishing/Scripts/Gameplay/FishingSession.cs
- ProjectSettings/EditorBuildSettings.asset

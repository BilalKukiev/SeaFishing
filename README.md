# Sea Fishing

2D-игра о морской рыбалке, которую разрабатывает команда студентов УрФУ. Игрок выбирает силу заброса, ведёт крючок на подъёме, складывает рыбу в садок и продаёт улов за монеты. Сейчас доступны сардина и скумбрия. За монеты можно улучшать длину лески, вместимость за заброс и контроль крючка.

## Запуск на Windows

1. Клонируйте репозиторий GitHub или обновите существующую рабочую копию. Папка проекта владельца — `C:\Projects\SeaFishing\SeaFishing`.
2. Установите **Unity 6000.6.4f1** через Unity Hub. Добавьте в Hub папку, содержащую `Assets`, `Packages` и `ProjectSettings`.
3. Дождитесь импорта ресурсов и разрешения пакетов. Проверьте Console и откройте `Assets/SeaFishing/Scenes/SeaFishingCanvas.unity` в окне Project.
4. Нажмите Play. «Забросить» включает шкалу силы, нажатие по зоне ловли фиксирует силу, движение указателем управляет крючком при подъёме. Во вкладке «Улов» доступна продажа. После заброса откройте «Улучшения», чтобы потратить заработанные монеты.
5. Для тестовой сборки проверьте список сцен в Build Profiles. Основная сцена должна идти первой. Подробности в [сценариях проверки](Docs/Testing.md).

## Технологии и структура

Игровая логика написана на C#. Интерфейс собран на uGUI, ввод работает через Input System, проект настроен на URP 2D. Версии зависимостей зафиксированы в `Packages/manifest.json` и `Packages/packages-lock.json`.

| Папка | Содержимое |
|---|---|
| `Assets/SeaFishing/Scenes` | Игровая Canvas-сцена и сцена-переходник |
| `Assets/SeaFishing/Scripts` | Игровая логика, экономика и UI |
| `Assets/SeaFishing/Prefabs` | Общий префаб рыбы |
| `Assets/SeaFishing/Resources` | Правила рыбалки и спрайты |
| `Assets/SeaFishing/Editor` | Инструменты редактора и настройки импорта |
| `Assets/Scenes`, `Assets/Settings`, `Assets/Welcome` | Пример сцены, настройки URP и ввода, материалы шаблона |
| `ProjectSettings`, `Packages` | Версия Unity, сборка, настройки проекта и зависимости |

- [Архитектура](Docs/Architecture.md)
- [Игровые механики](Docs/GameDesign.md)
- [Экономика и баланс](Docs/Economy.md)
- [Состояние проекта и планы](Docs/Roadmap.md)
- [Проверки](Docs/Testing.md)
- [Руководство разработчика](Docs/DeveloperGuide.md)
- [Инструкции для Codex](AGENTS.md)
- [История структурных изменений](CHANGES_RU.md)

[План развития и порядок проверки](Docs/Roadmap.md) · [Предлагаемый баланс](Docs/BalancePlan.md) · [Git на Windows](Docs/GitWindows.md)

Проверка настроек рыб в Unity доступна через **Sea Fishing → Validate Fishing Rules**. См. [порядок проверки](Docs/Testing.md) и [обновление через PowerShell](Docs/GitWindows.md).

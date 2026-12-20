# Git и PowerShell в Windows

## Проверка рабочей копии

В корне проекта должны находиться Assets, Packages и ProjectSettings. Перед переключением веток рекомендуется закрыть Unity. В адресной строке Проводника в корне проекта можно ввести `powershell`.

```powershell
git status -sb
git remote -v
git ls-remote origin HEAD
git fetch origin --prune
git branch -avv
```

Команды показывают локальные изменения, адрес сервера, доступность репозитория и состояние веток. При ошибках доступа проверяются адрес origin и авторизация GitHub.

## Сохранение локальных изменений

Для временного хранения незавершённых правок, включая новые неигнорируемые файлы, используются следующие команды.

```powershell
git branch --show-current
git stash push -u -m "Локальные изменения перед обновлением"
git stash list
git status -sb
```

Для восстановления следует вернуться в исходную ветку, сверить номер записи и выполнить `git stash apply 'stash@{0}'`. Копия останется в списке до явного удаления.

## Проверка Pull Request

В переменную подставляется имя ветки из GitHub. Переключение выполняется с чистым рабочим деревом.

```powershell
$Branch = Read-Host 'Ветка Pull Request'
git switch $Branch
git pull --ff-only origin $Branch
git diff --stat origin/main...HEAD
git diff --check origin/main...HEAD
```

Перед слиянием проверяются Files changed, отсутствие временных файлов, наличие .meta и [результаты тестирования](Testing.md). После Merge pull request и Confirm merge локальная основная ветка обновляется без дополнительного коммита слияния.

```powershell
git switch main
git pull --ff-only origin main
git log -1 --oneline
```

При расхождении истории команда `git log --oneline --left-right HEAD...origin/main` показывает локальные и удалённые коммиты.

## Подготовка изменений и откат

Новая ветка создаётся командой `git switch -c feature/example`. После добавления выбранных путей через `git add` проверяются `git diff --cached` и `git diff --cached --check`. После коммита ветка публикуется через `git push -u origin HEAD` и проходит проверку в Pull Request.

Для сравнения с предыдущей версией используется отдельная папка, например `git worktree add --detach ../SeaFishing-review HEAD~1`. Для отмены слитого изменения применяется Revert с проверкой нового Pull Request. Файлы профиля Unity хранятся вне репозитория и копируются отдельно.

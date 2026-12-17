# Работа с каждой веткой в Windows

Закройте Unity. Через Пуск откройте PowerShell. Выполните по очереди.

```powershell
Set-Location 'C:\Projects\SeaFishing\SeaFishing'
git status -sb
git remote -v
git ls-remote origin HEAD
git fetch origin --prune
git branch -avv
```

Первая команда открывает папку, затем видны ветка и правки, адрес origin, доступность сервера, свежие ссылки и отслеживаемые ветки. Ожидается BilalKukiev/SeaFishing. При ошибке проверьте адрес и доступ в браузере, при наличии GitHub CLI выполните `gh auth status`. Не публикуйте токены.

При наличии правок запишите имя ветки и сохраните работу до переключения.

```powershell
git stash push -u -m "Перед обновлением SeaFishing"
git stash list
git status -sb
```

Ключ -u включает новые неигнорируемые файлы. Продолжайте с чистым деревом. Для просмотра PR с правилами рыб до слияния выполните после fetch следующие команды. Для следующих этапов подставляйте ветку соответствующего PR.

```powershell
git switch feature/deep-fishing
git pull --ff-only origin feature/deep-fishing
git diff --stat 84e19ec...HEAD
git diff --check 84e19ec...HEAD
```

В GitHub → Pull requests откройте PR с базой main. Проверьте Files changed, результаты проверок и отсутствие лишних файлов. Сначала слейте проверенный PR №3 обычным merge. В следующем PR проверьте также PNG, Canvas, сохранения и покупки. Для игровых этапов сначала выполните [Testing](Testing.md). После согласования выберите Merge pull request → Confirm merge. Слияние документации само по себе не разрешает реализацию спорных механик.

```powershell
git switch main
git pull --ff-only origin main
git log -1 --oneline
```

Так изменения попадут на компьютер без создания случайного merge-коммита. При расхождении остановитесь и изучите `git log --oneline --left-right HEAD...origin/main`. Для возврата своих правок переключитесь на исходную ветку и только если создавали stash, проверьте его номер и выполните `git stash apply 'stash@{0}'`. Копия останется в списке. При конфликтах сначала разрешите их и проверьте diff.

Для следующей самостоятельной работы от обновлённой main создайте ветку, добавьте только проверенные пути вместе с .meta и откройте PR через Compare & pull request. Пример для изменения документации:

```powershell
git switch -c docs/balance-review
git add Docs/BalancePlan.md
git diff --cached --check
git diff --cached
git commit -m "Уточнить баланс после тестов"
git push -u origin docs/balance-review
```

В Unity Hub откройте исходную папку в 6000.6.4f1, дождитесь импорта, проверьте Console, откройте Assets/SeaFishing/Scenes/SeaFishingCanvas.unity и нажмите Play. Проверьте размеры рыб и команду проверки правил. Для сравнения с исходной версией используйте отдельную папку из корня проекта:

```powershell
git worktree add --detach ..\SeaFishing-before-depth 84e19ec
```

Для отмены уже слитого PR на GitHub используйте Revert и проверьте новый PR перед слиянием. Локальные сохранения игры предварительно скопируйте отдельно.

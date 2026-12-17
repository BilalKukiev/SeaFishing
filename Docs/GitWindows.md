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

Ключ -u включает новые неигнорируемые файлы. Продолжайте с чистым деревом. Для просмотра PR с сетью и хижиной до слияния выполните после fetch следующие команды. Для следующих этапов подставляйте ветку соответствующего PR.

```powershell
git switch feature/net-cabin
git pull --ff-only origin feature/net-cabin
git diff --stat 52061e6...HEAD
git diff --check 52061e6...HEAD
```

В GitHub → Pull requests откройте PR с базой main. Проверьте Files changed, результаты проверок и отсутствие лишних файлов. PR №3 и №4 уже объединены с main. Проверьте PNG, Canvas, перенос профиля и покупки. Для игровых этапов сначала выполните [Testing](Testing.md). После согласования выберите Merge pull request → Confirm merge. Слияние документации само по себе не разрешает реализацию спорных механик.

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

В Unity Hub откройте исходную папку в 6000.6.4f1, дождитесь импорта, проверьте Console, откройте Assets/SeaFishing/Scenes/SeaFishingCanvas.unity и нажмите Play. Запустите Validate Fishing Rules и Check Progress в меню Sea Fishing. Проверьте хижину, таймер и сбор. Для сравнения с исходной версией используйте отдельную папку из корня проекта:

```powershell
git worktree add --detach ..\SeaFishing-before-net 52061e6
```

Для отмены уже слитого PR на GitHub используйте Revert и проверьте новый PR перед слиянием. Локальные сохранения игры предварительно скопируйте отдельно.

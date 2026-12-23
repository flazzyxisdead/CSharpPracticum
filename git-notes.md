# Git notes

## Task 15 — Basic git
### Commands
```bash
git checkout -b feature/git-basics
git commit -m "docs: update readme in feature branch"
git checkout level-1
git commit -m "docs: update readme in level-1"
git merge feature/git-basics
# Ручное разрешение конфликта в README.md
git add README.md
git commit -m "merge: resolve conflict in README.md from feature/git-basics"
```

### Output (git log --graph --oneline --all)
```text
*   a99334e merge: resolve conflict in README.md from feature/git-basics
|\  
| * 5154f82 docs: update readme in feature branch
* | 1dbb45b docs: update readme in level-1
|/  
* 0fd2521 docs: init readme
* b11ee6b feat: task 15 - git basics task class
* b6933bd feat: task 14 - age calculator
* 8427ce1 feat: task 13 - word frequency
* e92793c feat: task 12 - palindrome
* fcdf4b4 feat: task 11 - matrix diagonal
* 483f5dc feat: task 10 - bubble and insertion sort
* 2814ccf feat: task 09 - array stats
* 88e5d41 feat: task 08 - fizzbuzz
* 777a227 feat: task 07 - string reverse
* 7d9134d feat: task 06 - digit sum
* ec7a6d4 feat: task 05 - multiplication table
* 8a71766 feat: task 04 - even check
* 8c5b2b3 feat: task 03 - calculator
* 6186c59 feat: task 03 - calculator
* 7f15a69 feat: task 02 - primitive types
* 11c7676 feat: task 01 - hello world
* cecc385 chore: setup project structure and menu
* ce95716 ???????????????? ?????????? ??????????????.
* f7efe8c ???????????????? .gitattributes ?? .gitignore.
```

### What I learned
научился создавать отдельные ветки под задачи, объединять изменения через merge, находить и вручную убирать маркеры конфликтов (<<<<<<<, =======, >>>>>>>), а также смотреть граф коммитов

## Task 35 — Stash, Cherry-Pick, Revert
### Commands
```bash
git stash
git checkout main && git checkout level-2
git stash pop
git cherry-pick b4d6224
git revert HEAD --no-edit
```

### Output (git log --graph --oneline -n 15)
```text
* 482adc5 Revert "chore: temp commit 2"
* 08f2ffb chore: temp commit 2
* ad6c8f1 feat: task 35 - git stash cherry-pick revert task class
* 0c23094 feat: task 34 - custom exception bank account
* 9849142 feat: task 33 - custom attribute and reflection
* 775eb1a feat: task 32 - regex validation and search
* b231355 feat: task 31 - json and xml serialization
* 0c47a83 feat: task 30 - file io read write stats
* 395d574 feat: task 29 - delegates and events temperature sensor
* be71247 feat: task 28 - linq queries collection
* 9f7849c feat: task 27 - singleton logger pattern
* da729a5 feat: task 26 - struct vs class demo
* 0ff9725 feat: task 25 - shapes interface and sorting
* df8ce0d feat: task 23 - nullable types and operators
* b768413 feat: task 22 - params variable arguments
```

### What I learned
научился временно прятать незакоммиченные правки через git stash, точечно забирать нужный коммит из другой ветки через cherry-pick и безопасно отменять коммиты через git revert без переписывания истории


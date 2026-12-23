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

## Task 35 — Branches, PR & Rebase
### Commands
```bash
git add .gitignore .editorconfig
git commit -m "chore: add gitignore and editorconfig"
git checkout -b feature/rebase-demo
git rebase -i HEAD~3
```

### Output (git log --oneline -n 5 after rebase)
```text
5dc83f6 chore: rebase step 1
c335898 chore: add gitignore and editorconfig
3a6c2e0 fix: task 34 - implement LINQ group words by first letter per spec
8407455 fix: task 33 - implement Employee LINQ queries per spec
0dd56f5 fix: task 32 - implement Temperature validation properties per spec
```

### What I learned
научился настраивать .editorconfig и .gitignore, а также объединять несколько мелких коммитов в один через интерактивный rebase (squash) для сохранения чистой истории


## Task 46 — git stash
### Commands
```bash
git stash
git stash list
git checkout main && git checkout level-3
git stash pop
git stash list
```

### Output (git stash list before & after)
```text
# До pop:
stash@{0}: WIP on level-3: 4253035 feat: task 50 - git bisect task class and menu registration

# После pop:
(пусто)
```

### What I learned
научился временно сохранять незакоммиченные правки в стек stash при переключении веток и возвращать их обратно через stash pop

## Task 47 — git rebase -i
### Commands
```bash
git checkout -b feature/squash-demo
git rebase -i HEAD~4
git log --oneline -n 3
```

### Output (git log --oneline before & after squash)
```text
# До rebase:
330818d (HEAD -> feature/squash-demo) chore: sq 4
57b2c52 chore: sq 3
bcbbfd8 chore: sq 1
4253035 (level-3) feat: task 50 - git bisect task class and menu registration

# После rebase (squash):
fed7f2f (HEAD -> feature/squash-demo) chore: sq 1
4253035 (level-3) feat: task 50 - git bisect task class and menu registration
```

### What I learned
научился объединять серию из 4 промежуточных коммитов в один чистый коммит с помощью интерактивного rebase (squash)

## Task 48 — tags
### Commands
```bash
git tag -a v1.0.0 -m "Release v1.0.0"
git push origin v1.0.0
git tag
git show v1.0.0
```

### Output (git show v1.0.0)
```text
tag v1.0.0
Tagger: flazzyxisdead <flazzyxisdead@gmail.com>
Release v1.0.0
```

### What I learned
научился ставить аннотированные релизные теги на стабильные коммиты в main и отправлять их на GitHub

## Task 49 — reflog
### Commands
```bash
git commit -m "chore: temp commit for reflog"
git reset --hard HEAD~1
git reflog -n 5
git reset --hard 2baa9f6
git log --oneline -n 3
```

### Output (git reflog & git log --oneline)
```text
4253035 (HEAD -> level-3) HEAD@{0}: reset: moving to HEAD~1
2baa9f6 HEAD@{1}: commit: chore: temp commit for reflog
4253035 (HEAD -> level-3) HEAD@{2}: checkout: moving from feature/squash-demo to level-3

# После восстановления (git reset --hard 2baa9f6):
2baa9f6 (HEAD -> level-3) chore: temp commit for reflog
4253035 feat: task 50 - git bisect task class and menu registration
a6924fd feat: task 49 - git reflog task class
```

### What I learned
научился находить потерянные после жёсткого сброса (reset --hard) коммиты через журнал ссылок git reflog и полностью восстанавливать их

## Task 50 — bisect
### Commands
```bash
git bisect start
git bisect bad
git bisect good f7efe8c
git bisect reset
```

### Output (git bisect)
```text
8345cea2cd7d81164ccd53d8fa79abfab585e715 is the first 'bad' commit
commit 8345cea2cd7d81164ccd53d8fa79abfab585e715 (level-3)
Author: flazzyxisdead <flazzyxisdead@gmail.com>
Date:   Wed Dec 23 20:14:02 2026 +0300

    chore: cleanup reflog test file
```

### What I learned
научился использовать бинарный поиск по истории коммитов (git bisect) для быстрого нахождения проблемного коммита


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

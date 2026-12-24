# SQL notes
> Учебная БД: PracticeDB. Скрипт создания — `init.sql`.
> Все запросы выполнялись в SSMS.

## Task 01 — Создание базы и таблиц
### Запрос
```sql
SELECT * FROM Departments;
SELECT * FROM Employees;
SELECT * FROM Projects;
SELECT * FROM EmployeeProjects;
```
### Результат
Все 4 таблицы созданы через `init.sql` с первичными и внешними ключами (включая self-FK `ManagerId -> EmployeeId`) и успешно возвращают строки при выборке.
### Вывод
Освоил создание базы данных, таблиц с типами `INT`, `NVARCHAR`, `DECIMAL`, `DATE` и настройку связей `PRIMARY KEY` / `FOREIGN KEY`.

## Task 02 — INSERT: заполнение данными
### Запрос
```sql
SELECT COUNT(*) AS DepartmentsCount FROM Departments;
SELECT COUNT(*) AS EmployeesCount FROM Employees;
SELECT COUNT(*) AS ProjectsCount FROM Projects;
SELECT COUNT(*) AS EmployeeProjectsCount FROM EmployeeProjects;
```
### Результат
- `Departments`: 4 строки
- `Employees`: 10 строк
- `Projects`: 5 строк
- `EmployeeProjects`: 14 строк
### Вывод
Проверил пакетную вставку данных через `INSERT INTO ... VALUES (...)` и целостность внешних ключей.

## Task 03 — SELECT + WHERE: базовые выборки
### Запрос
```sql
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary > 50000;
SELECT EmployeeId, EmployeeName, HireDate FROM Employees WHERE YEAR(HireDate) = 2023;
SELECT EmployeeId, EmployeeName FROM Employees WHERE EmployeeName LIKE N'А%';
SELECT EmployeeId, EmployeeName, DepartmentId FROM Employees WHERE DepartmentId = 2;
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary BETWEEN 40000 AND 60000;
```
### Результат
- Зарплата > 50000: 7 сотрудников
- Наняты в 2023 году: 2 сотрудника (Иван Петров, Елена Волкова)
- Имя на «А»: 2 сотрудника (Анна Иванова, Алексей Лебедев)
- Отдел 2: 3 сотрудника
- Зарплата 40000–60000: 5 сотрудников
### Вывод
Отработал фильтрацию строк с помощью операторов `>`, `YEAR()`, `LIKE` (с префиксом `N` для кириллицы) и `BETWEEN`.

## Task 04 — ORDER BY + TOP: сортировка и лимит
### Запрос
```sql
SELECT TOP 3 EmployeeId, EmployeeName, Salary FROM Employees ORDER BY Salary DESC;
SELECT TOP 5 EmployeeId, EmployeeName, HireDate FROM Employees ORDER BY HireDate ASC;
SELECT EmployeeId, EmployeeName, DepartmentId, Salary FROM Employees ORDER BY DepartmentId ASC, Salary DESC;
```
### Результат
- Топ-3 по зарплате: Алексей Лебедев (90000), Пётр Сидоров (72000), Анна Иванова (65000).
- Топ-5 давних сотрудников: Алексей Лебедев (2018-05-25), Пётр Сидоров (2019-07-01), Анна Иванова (2020-03-15), Ольга Смирнова (2020-09-05), Мария Кузнецова (2021-11-20).
- Многоуровневая сортировка по отделам и убыванию зарплаты выполнена корректно.
### Вывод
Научился комбинировать `TOP` и многоуровневую сортировку `ORDER BY ASC/DESC`.

## Task 05 — Агрегация: COUNT, SUM, AVG, MIN, MAX
### Запрос
```sql
SELECT
    COUNT(*) AS TotalEmployees,
    SUM(Salary) AS TotalSalary,
    ROUND(AVG(Salary), 2) AS AverageSalary,
    MIN(Salary) AS MinSalary,
    MAX(Salary) AS MaxSalary,
    COUNT(CASE WHEN Salary > 50000 THEN 1 END) AS HighPaidCount
FROM Employees;
```
### Результат
- `TotalEmployees`: 10
- `TotalSalary`: 589000.00
- `AverageSalary`: 58900.00
- `MinSalary`: 43000.00
- `MaxSalary`: 90000.00
- `HighPaidCount`: 7
### Вывод
Освоил базовые агрегатные функции, округление через `ROUND` и условный подсчёт внутри `COUNT(CASE WHEN ...)`.


## Task 06 — GROUP BY: статистика по отделам
### Запрос
```sql
SELECT 
    DepartmentId,
    COUNT(*) AS EmployeeCount,
    ROUND(AVG(Salary), 2) AS AverageSalary,
    SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY AverageSalary DESC;
```
### Результат
- Отдел 4: 1 чел., средняя 90000.00, сумма 90000.00
- Отдел 1: 4 чел., средняя 60000.00, сумма 240000.00
- Отдел 2: 3 чел., средняя 57000.00, сумма 171000.00
- Отдел 3: 2 чел., средняя 44000.00, сумма 88000.00
### Вывод
Научился группировать данные с помощью `GROUP BY` и сортировать по вычисленным агрегатным столбцам.

## Task 07 — GROUP BY + HAVING: фильтрация групп
### Запрос
```sql
SELECT DepartmentId, COUNT(*) AS EmployeeCount FROM Employees GROUP BY DepartmentId HAVING COUNT(*) > 2;
SELECT DepartmentId, ROUND(AVG(Salary), 2) AS AverageSalary FROM Employees GROUP BY DepartmentId HAVING AVG(Salary) > 55000;
SELECT DepartmentId, SUM(Salary) AS TotalSalary FROM Employees GROUP BY DepartmentId HAVING SUM(Salary) > 150000;
```
### Результат
- Больше 2 сотрудников: отделы 1 (4 чел.) и 2 (3 чел.).
- Средняя зарплата > 55000: отделы 4 (90000), 1 (60000), 2 (57000).
- Суммарная зарплата > 150000: отделы 1 (240000) и 2 (171000).
### Вывод
Разобрался в разнице между `WHERE` (фильтрует строки до группировки) и `HAVING` (фильтрует уже сгруппированные данные).

## Task 08 — INNER JOIN: сотрудники и отделы
### Запрос
```sql
SELECT 
    e.EmployeeName,
    d.DepartmentName,
    e.Salary
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
ORDER BY d.DepartmentName ASC, e.Salary DESC;
```
### Результат
Возвращено 10 строк с именами сотрудников, названиями их отделов и зарплатами, отсортированных по отделу и убыванию зарплаты.
### Вывод
Освоил соединение двух таблиц по внешнему ключу через `INNER JOIN ... ON`.

## Task 09 — LEFT JOIN: сотрудники без проектов
### Запрос
```sql
SELECT 
    e.EmployeeId,
    e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
WHERE ep.EmployeeId IS NULL;
```
### Результат
Возвращена 1 строка: `EmployeeId = 9`, `EmployeeName = Наталья Соколова` (единственный сотрудник без назначенных проектов).
### Вывод
Научился находить отсутствующие связи между таблицами с помощью `LEFT JOIN` и проверки `IS NULL`.

## Task 10 — Множественный JOIN: сотрудники, отделы, проекты
### Запрос
```sql
SELECT 
    e.EmployeeName,
    d.DepartmentName,
    p.ProjectName,
    ep.Hours
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects p ON ep.ProjectId = p.ProjectId
ORDER BY d.DepartmentName ASC, e.EmployeeName ASC, p.ProjectName ASC;
```
### Результат
Возвращено 14 строк со всеми назначениями: для каждого виден сотрудник, его отдел, название проекта и затраченные часы.
### Вывод
Отработал последовательное соединение 4 таблиц через связующую таблицу многие-ко-многим (`EmployeeProjects`).


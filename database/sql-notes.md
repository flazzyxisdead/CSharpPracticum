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

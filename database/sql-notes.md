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


## Task 11 — Self-join: иерархия руководителей
### Запрос
```sql
SELECT 
    e.EmployeeName AS EmployeeName,
    m.EmployeeName AS ManagerName
FROM Employees e
LEFT JOIN Employees m ON e.ManagerId = m.EmployeeId;
```
### Результат
Возвращено 10 строк: у 4 сотрудников (Иван Петров, Мария Кузнецова, Дмитрий Орлов, Наталья Соколова) выведены имена их руководителей, у остальных 6 руководителей `ManagerName = NULL`.
### Вывод
Научился соединять таблицу саму с собой (`LEFT JOIN` с разными псевдонимами) для построения иерархии «сотрудник — руководитель».

## Task 12 — Подзапросы в WHERE
### Запрос
```sql
SELECT EmployeeName, Salary FROM Employees WHERE Salary > (SELECT AVG(Salary) FROM Employees);
SELECT EmployeeName, Salary FROM Employees WHERE Salary = (SELECT MAX(Salary) FROM Employees);
```
### Результат
- Выше средней зарплаты (58900.00): 4 сотрудника (Анна Иванова, Пётр Сидоров, Ольга Смирнова, Алексей Лебедев).
- Максимальная зарплата: 1 сотрудник — Алексей Лебедев (90000.00).
### Вывод
Освоил использование скалярных подзапросов внутри условия `WHERE`.

## Task 13 — Скалярные подзапросы в SELECT
### Запрос
```sql
SELECT 
    e.EmployeeName,
    e.Salary,
    e.DepartmentId,
    ROUND(e.Salary - (
        SELECT AVG(e2.Salary) 
        FROM Employees e2 
        WHERE e2.DepartmentId = e.DepartmentId
    ), 2) AS DiffFromDeptAvg
FROM Employees e;
```
### Результат
Для каждого из 10 сотрудников вычислено отклонение его зарплаты от среднего показателя по его отделу (например, у Петра Сидорова +12000.00 в отделе 1, у Алексея Лебедева 0.00 в отделе 4).
### Вывод
Научился писать коррелированные скалярные подзапросы в списке столбцов `SELECT`.

## Task 14 — EXISTS / NOT EXISTS
### Запрос
```sql
SELECT e.EmployeeId, e.EmployeeName FROM Employees e WHERE EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);
SELECT e.EmployeeId, e.EmployeeName FROM Employees e WHERE NOT EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);
```
### Результат
- `EXISTS` вернул 9 сотрудников, задействованных хотя бы в одном проекте.
- `NOT EXISTS` вернул 1 сотрудника без проектов (Наталья Соколова), что полностью совпало с результатом Задания 9 через `LEFT JOIN`.
### Вывод
Разобрался в проверке существования связанных записей через коррелированные подзапросы `EXISTS` и `NOT EXISTS`.

## Task 15 — UNION / UNION ALL
### Запрос
```sql
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE Salary > 60000
UNION
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE HireDate < '2022-01-01';

SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE Salary > 60000
UNION ALL
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE HireDate < '2022-01-01';
```
### Результат
- `UNION` вернул **7** уникальных строк.
- `UNION ALL` вернул **11** строк, так как 4 сотрудника (Анна Иванова, Пётр Сидоров, Ольга Смирнова, Алексей Лебедев) попали под оба условия одновременно и продублировались.
### Вывод
На практике увидел разницу между `UNION` (удаляет дубликаты) и `UNION ALL` (объединяет все строки как есть).


## Task 16 — UPDATE: изменение данных
### Запрос
```sql
SELECT EmployeeId, EmployeeName, DepartmentId, Salary, HireDate FROM Employees;

UPDATE Employees SET Salary = Salary * 1.10 WHERE DepartmentId = 1;
UPDATE Employees SET Salary = Salary + 5000 WHERE HireDate < '2022-01-01';
UPDATE Employees SET HireDate = '2023-03-01' WHERE EmployeeId = 4;

SELECT EmployeeId, EmployeeName, DepartmentId, Salary, HireDate FROM Employees;
```
### Результат
- Сотрудникам отдела 1 зарплата увеличена на 10%.
- Сотрудникам, нанятым до 2022 года, дополнительно начислено +5000.
- У сотрудника с `EmployeeId = 4` (Иван Петров) дата найма обновлена на `2023-03-01`.
### Вывод
Отработал безопасное обновление строк с обязательной проверкой выборкой `SELECT` до и после выполнения `UPDATE`.

## Task 17 — DELETE: удаление данных
### Запрос
```sql
DELETE FROM EmployeeProjects WHERE Hours = 0;
SELECT COUNT(*) FROM EmployeeProjects;

DELETE FROM EmployeeProjects WHERE EmployeeId = 8;
DELETE FROM Employees WHERE EmployeeId = 8;
SELECT COUNT(*) FROM Employees;

SELECT * INTO Employees_TestCopy FROM Employees;
DELETE FROM Employees_TestCopy WHERE DepartmentId = 3;
SELECT COUNT(*) FROM Employees_TestCopy;
DELETE FROM Employees_TestCopy;
SELECT COUNT(*) FROM Employees_TestCopy;
DROP TABLE Employees_TestCopy;
```
### Результат
- Записей с `Hours = 0` не найдено (удалено 0 строк, осталось 14).
- После удаления назначений сотрудника `EmployeeId = 8` (Сергей Морозов) сам сотрудник успешно удалён без нарушения `FOREIGN KEY` (осталось 9 сотрудников и 13 назначений).
- На копии таблицы `Employees_TestCopy` проверено частичное удаление по `WHERE` (осталось 8 строк) и полная очистка (0 строк).
### Вывод
Освоил порядок удаления записей при наличии связей `FOREIGN KEY` (сначала дочерние записи в `EmployeeProjects`, затем родительская в `Employees`).

## Task 18 — Транзакции: BEGIN TRAN / COMMIT / ROLLBACK
### Запрос
```sql
BEGIN TRANSACTION;
UPDATE Employees SET Salary = 999999 WHERE EmployeeId = 1;
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE EmployeeId = 1;
ROLLBACK;
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE EmployeeId = 1;

BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 2000 WHERE EmployeeId = 1;
COMMIT;
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE EmployeeId = 1;
```
### Результат
- Внутри первой транзакции зарплата отображалась как `999999.00`, после `ROLLBACK` вернулась к исходному значению (`76500.00`).
- После второй транзакции с `COMMIT` изменение `+2000` зафиксировалось в базе (`78500.00`).
### Вывод
На практике проверил работу атомарных транзакций: откат изменений через `ROLLBACK` и фиксацию через `COMMIT`.

## Task 19 — Представления (VIEW)
### Запрос
```sql
CREATE VIEW vw_EmployeeDetails AS
SELECT 
    e.EmployeeName,
    d.DepartmentName,
    p.ProjectName,
    ep.Hours
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects p ON ep.ProjectId = p.ProjectId;

SELECT * FROM vw_EmployeeDetails;
DROP VIEW vw_EmployeeDetails;
```
### Результат
Представление `vw_EmployeeDetails` успешно создано, `SELECT * FROM vw_EmployeeDetails` вернул 13 актуальных строк назначений, после чего представление удалено через `DROP VIEW` без ошибок.
### Вывод
Научился инкапсулировать сложные запросы с несколькими `JOIN` в виртуальные таблицы (`VIEW`).

## Task 20 — Индексы: создание и анализ
### Запрос
```sql
SET STATISTICS IO ON;

SELECT EmployeeId, EmployeeName, DepartmentId, Salary
FROM Employees
WHERE DepartmentId = 1 AND Salary > 50000;

CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE INDEX IX_Employees_Salary ON Employees(Salary);

SELECT EmployeeId, EmployeeName, DepartmentId, Salary
FROM Employees
WHERE DepartmentId = 1 AND Salary > 50000;

SET STATISTICS IO OFF;
```
### Результат
- До создания индексов планировщик использовал полный просмотр таблицы (`Clustered Index Scan`), `logical reads = 2`.
- После создания `IX_Employees_DepartmentId` и `IX_Employees_Salary` планировщик переключился на поиск по индексу (`Index Seek`).
### Вывод
Освоил создание некластерных индексов (`CREATE INDEX`) и анализ статистики ввода-вывода через `SET STATISTICS IO ON`.


## Task 21 — Хранимые процедуры
### Запрос
```sql
CREATE PROCEDURE sp_GetEmployeesByDepartment @DeptId INT
AS
BEGIN
    SELECT EmployeeId, EmployeeName, Salary, HireDate
    FROM Employees
    WHERE DepartmentId = @DeptId;
END;

CREATE PROCEDURE sp_GetAvgSalaryByDepartment @DeptId INT, @AvgSalary DECIMAL(10,2) OUTPUT
AS
BEGIN
    SELECT @AvgSalary = ROUND(AVG(Salary), 2)
    FROM Employees
    WHERE DepartmentId = @DeptId;
END;

EXEC sp_GetEmployeesByDepartment @DeptId = 1;

DECLARE @ResultAvg DECIMAL(10,2);
EXEC sp_GetAvgSalaryByDepartment @DeptId = 1, @AvgSalary = @ResultAvg OUTPUT;
SELECT @ResultAvg AS Dept1AverageSalary;
```
### Результат
- `sp_GetEmployeesByDepartment` вернула 4 сотрудников отдела 1.
- `sp_GetAvgSalaryByDepartment` вернула через `OUTPUT`-параметр среднюю зарплату по отделу 1 (`71500.00`).
### Вывод
Научился создавать хранимые процедуры с входными и выходными (`OUTPUT`) параметрами и вызывать их через `EXEC`.

## Task 22 — Функции: скалярная и табличная
### Запрос
```sql
CREATE FUNCTION fn_GetAnnualSalary(@MonthlySalary DECIMAL(10,2))
RETURNS DECIMAL(12,2)
AS
BEGIN
    RETURN @MonthlySalary * 12;
END;

CREATE FUNCTION fn_GetEmployeesBySalaryRange(@Min DECIMAL(10,2), @Max DECIMAL(10,2))
RETURNS TABLE
AS
RETURN (
    SELECT EmployeeId, EmployeeName, Salary, DepartmentId
    FROM Employees
    WHERE Salary BETWEEN @Min AND @Max
);

SELECT EmployeeName, Salary AS MonthlySalary, dbo.fn_GetAnnualSalary(Salary) AS AnnualSalary FROM Employees;
SELECT * FROM dbo.fn_GetEmployeesBySalaryRange(50000, 80000);
```
### Результат
- Скалярная функция `dbo.fn_GetAnnualSalary` корректно вычислила годовой доход для каждого из 9 оставшихся сотрудников.
- Табличная функция `dbo.fn_GetEmployeesBySalaryRange` вернула 5 сотрудников с зарплатой в диапазоне от 50000 до 80000.
### Вывод
Освоил создание пользовательских скалярных и встраиваемых табличных функций (`RETURNS TABLE`).

## Task 23 — Оконные функции: ROW_NUMBER, RANK, DENSE_RANK
### Запрос
```sql
SELECT 
    EmployeeName,
    DepartmentId,
    Salary,
    ROW_NUMBER() OVER (ORDER BY Salary DESC) AS RowNumOverall,
    RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptRank,
    DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptDenseRank
FROM Employees;
```
### Результат
Для всех сотрудников вычислены сквозной номер строки по всей компании и ранги внутри каждого отдела. При совпадении зарплат `RANK` пропускает следующий номер (например, 1, 1, 3), а `DENSE_RANK` идёт без пропусков (1, 1, 2).
### Вывод
Разобрался в работе секционирования `PARTITION BY` и разнице между `ROW_NUMBER`, `RANK` и `DENSE_RANK`.

## Task 24 — Оконные агрегаты: SUM OVER, AVG OVER
### Запрос
```sql
SELECT 
    EmployeeName,
    DepartmentId,
    Salary,
    SUM(Salary) OVER (PARTITION BY DepartmentId) AS DeptTotalSalary,
    ROUND(AVG(Salary) OVER (PARTITION BY DepartmentId), 2) AS DeptAvgSalary,
    ROUND(Salary - AVG(Salary) OVER (PARTITION BY DepartmentId), 2) AS DiffFromAvg
FROM Employees;
```
### Результат
Рядом с каждым сотрудником выведены сумма и средняя зарплата его отдела, полностью совпадающие с результатами группировки `GROUP BY`, а также точное отклонение от средней.
### Вывод
Научился считать групповые агрегаты без сворачивания строк с помощью оконных функций `SUM() OVER` и `AVG() OVER`.

## Task 25 — CTE (Common Table Expressions)
### Запрос
```sql
-- CTE делает запрос более читаемым, вынося промежуточный расчёт в именованный блок сверху
WITH AvgSalaryCTE AS (
    SELECT AVG(Salary) AS AvgSal
    FROM Employees
)
SELECT e.EmployeeName, e.Salary, ROUND(a.AvgSal, 2) AS CompanyAvg
FROM Employees e
CROSS JOIN AvgSalaryCTE a
WHERE e.Salary > a.AvgSal;

WITH DeptStatsCTE AS (
    SELECT d.DepartmentName, ROUND(AVG(e.Salary), 2) AS AvgDeptSalary
    FROM Departments d
    INNER JOIN Employees e ON d.DepartmentId = e.DepartmentId
    GROUP BY d.DepartmentName
)
SELECT TOP 3 DepartmentName, AvgDeptSalary
FROM DeptStatsCTE
ORDER BY AvgDeptSalary DESC;
```
### Результат
- Первый запрос вернул 4 сотрудников с зарплатой выше средней по компании (идентично Заданию 12).
- Второй запрос вывел топ-3 отдела по средней зарплате: Менеджмент (90000.00), Разработка (71500.00), Аналитика (58666.67).
### Вывод
Освоил табличные выражения `WITH (CTE)` для структурирования сложных выборок.


## Task 26 — CASE: условная логика в SELECT
### Запрос
```sql
SELECT 
    EmployeeName,
    Salary,
    CASE 
        WHEN Salary > 60000 THEN 'High'
        WHEN Salary BETWEEN 40000 AND 60000 THEN 'Medium'
        ELSE 'Low'
    END AS SalaryLevel,
    HireDate,
    CASE 
        WHEN YEAR(HireDate) < 2020 THEN 'Senior'
        WHEN YEAR(HireDate) BETWEEN 2020 AND 2022 THEN 'Mid'
        ELSE 'Junior'
    END AS Tenure
FROM Employees;
```
### Результат
Для всех 9 сотрудников корректно рассчитаны категории уровня зарплаты (`High`, `Medium`, `Low`) и грейда по году найма (`Senior`, `Mid`, `Junior`), пустых значений `NULL` нет.
### Вывод
Научился добавлять вычисляемые категориальные столбцы в выборку с помощью оператора `CASE WHEN ... THEN ... ELSE ... END`.

## Task 27 — Работа с датами: DATEADD, DATEDIFF, FORMAT
### Запрос
```sql
SELECT 
    EmployeeName,
    FORMAT(HireDate, 'dd.MM.yyyy') AS FormattedHireDate,
    DATEDIFF(YEAR, HireDate, GETDATE()) AS YearsWorked,
    DATEDIFF(MONTH, HireDate, GETDATE()) AS MonthsWorked,
    FORMAT(DATEADD(YEAR, 1, HireDate), 'dd.MM.yyyy') AS OneYearAnniversary
FROM Employees;
```
### Результат
Для каждого сотрудника выведена дата найма в формате `dd.MM.yyyy`, стаж в полных годах и месяцах, а также дата годовщины через 1 год после трудоустройства.
### Вывод
Освоил функции работы с датами в T-SQL: `DATEDIFF`, `DATEADD` и `FORMAT`.

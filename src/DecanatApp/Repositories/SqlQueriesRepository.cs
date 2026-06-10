using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DecanatApp.Repositories
{
    public class SqlQueriesRepository : BaseRepository
    {
        #region SELECT

        // Полная запись SELECT со всеми предложениями
        public DataTable GetFullSelectQuery(decimal minAvg, string groupFilter)
        {
            string query = @"
            SELECT
                СТ.Фамилия,
                СТ.Имя,
                СТ.Отчество,
                СТ.Группа,
                COUNT(Р.Оценка) AS Количество_оценок,
                AVG(CAST(Р.Оценка AS decimal)) AS Средний_балл,
                MAX(CAST(Р.Оценка AS decimal)) AS Максимальная_оценка,
                MIN(CAST(Р.Оценка AS decimal)) AS Минимальная_оценка
            FROM 
                [Студент] СТ
            INNER JOIN 
                [Результат сессии] Р ON СТ.ID = Р.ID_Студента
            WHERE 
                ISNUMERIC(Р.Оценка) = 1
                AND (@GroupFilter = '' OR СТ.Группа LIKE @GroupFilter + '%')
            GROUP BY 
                СТ.Фамилия,
                СТ.Имя,
                СТ.Отчество,
                СТ.Группа
            HAVING 
                AVG(CAST(Р.Оценка AS decimal)) >= @MinAvg
            ORDER BY 
                Средний_балл DESC, 
                СТ.Фамилия ASC";

            return ExecuteDataTable(
                query,
                new SqlParameter("@MinAvg", minAvg),
                new SqlParameter("@GroupFilter", groupFilter ?? "")
            );
        }

        // SELECT * FROM Студент
        public DataTable GetAllStudents()
        {
            string query = @"
            SELECT ID,
                   Фамилия,
                   Имя,
                   Отчество,
                   Группа,
                   Паспорт,
                   Зачетка
            FROM [Студент]
            ORDER BY Фамилия, Имя";

            return ExecuteDataTable(query);
        }

        // SELECT ... WHERE Фамилия LIKE '...%'
        public DataTable GetStudentsByLastName(string lastName)
        {
            string query = @"
            SELECT ID,
                   Фамилия,
                   Имя,
                   Отчество,
                   Группа
            FROM [Студент]
            WHERE Фамилия LIKE @LastName + '%'
            ORDER BY Фамилия";

            return ExecuteDataTable(
                query,
                new SqlParameter("@LastName", lastName)
            );
        }

        // SELECT с JOIN (связь студентов со специальностями)
        public DataTable GetStudentsWithSpecialty()
        {
            string query = @"
            SELECT DISTINCT
                СТ.Фамилия,
                СТ.Имя,
                СТ.Отчество,
                СТ.Группа,
                СП.Название AS Специальность,
                СП.Код
            FROM [Студент] СТ

            LEFT JOIN [Результат сессии] РС
                ON СТ.ID = РС.ID_Студента

            LEFT JOIN [Ведомость] В
                ON РС.ID_Ведомости = В.ID

            LEFT JOIN [Учебный план] УП
                ON В.ID_Плана = УП.ID

            LEFT JOIN [Специальность] СП
                ON УП.ID_Специальности = СП.ID

            ORDER BY СТ.Фамилия";

            return ExecuteDataTable(query);
        }

        #endregion

        #region AGGREGATE

        // Агрегатные функции: COUNT, AVG, MAX, MIN
        public DataTable GetStatistics()
        {
            string query = @"
            SELECT
                COUNT(*) AS Всего,
                AVG(CAST(Оценка AS decimal)) AS Средний_балл,
                MAX(CAST(Оценка AS decimal)) AS Максимум,
                MIN(CAST(Оценка AS decimal)) AS Минимум
            FROM [Результат сессии]
            WHERE ISNUMERIC(Оценка)=1";

            return ExecuteDataTable(query);
        }

        // GROUP BY без условия
        public DataTable GetGroupsCount()
        {
            string query = @"
            SELECT
                Группа,
                COUNT(*) AS Количество
            FROM [Студент]
            GROUP BY Группа";

            return ExecuteDataTable(query);
        }

        // GROUP BY с HAVING
        public DataTable GetGroupsHaving()
        {
            string query = @"
            SELECT
                Группа,
                COUNT(*) AS Количество
            FROM [Студент]
            GROUP BY Группа
            HAVING COUNT(*) > 2";

            return ExecuteDataTable(query);
        }

        // Группировка с HAVING и параметром
        public DataTable GetStudentsAverage(decimal avg)
        {
            string query = @"
            SELECT
                СТ.ID,
                СТ.Фамилия,
                AVG(CAST(Р.Оценка AS decimal)) AS Средний_балл
            FROM [Студент] СТ
            JOIN [Результат сессии] Р
            ON СТ.ID = Р.ID_Студента
            WHERE ISNUMERIC(Р.Оценка)=1
            GROUP BY СТ.ID, СТ.Фамилия
            HAVING AVG(CAST(Р.Оценка AS decimal)) > @Avg";

            return ExecuteDataTable(
                query,
                new SqlParameter("@Avg", avg)
            );
        }

        #endregion

        #region SUBQUERY

        // Некоррелированный подзапрос
        public DataTable GetExcellentStudents()
        {
            string query = @"
            SELECT *
            FROM [Студент]
            WHERE ID IN
            (
                SELECT DISTINCT ID_Студента
                FROM [Результат сессии]
                WHERE Оценка = '5'
            )";

            return ExecuteDataTable(query);
        }

        // Коррелированный подзапрос
        public DataTable GetStudentsWithAverage()
        {
            string query = @"
            SELECT
                СТ.Фамилия,
                СТ.Имя,
                СТ.Отчество,
                СТ.Группа,
                ISNULL
                (
                    (
                        SELECT AVG(CAST(Оценка AS decimal))
                        FROM [Результат сессии]
                        WHERE ID_Студента = СТ.ID
                        AND ISNUMERIC(Оценка) = 1
                    ),
                    0
                ) AS Средний_балл
            FROM [Студент] СТ
            ORDER BY СТ.Фамилия";

            return ExecuteDataTable(query);
        }

        #endregion
    }
}   
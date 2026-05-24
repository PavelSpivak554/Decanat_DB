using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DecanatApp.Repositories
{
    public class SqlQueriesRepository : BaseRepository
    {
        #region SELECT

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

        public DataTable GetStudentsWithSpecialty()
        {
            string query = @"
            SELECT
                СТ.Фамилия,
                СТ.Имя,
                СТ.Отчество,
                СТ.Группа,
                СП.Название AS Специальность,
                СП.Код
            FROM [Студент] СТ
            LEFT JOIN [Учебный план] УП
            ON СТ.Группа=УП.Название
            LEFT JOIN [Специальность] СП
            ON УП.ID_Специальности=СП.ID";

            return ExecuteDataTable(query);
        }

        #endregion

        #region AGGREGATE

        public DataTable GetStatistics()
        {
            string query = @"
            SELECT
                COUNT(*) Всего,
                AVG(CAST(Оценка AS decimal)) Средний_балл,
                MAX(CAST(Оценка AS decimal)) Максимум,
                MIN(CAST(Оценка AS decimal)) Минимум
            FROM [Результат сессии]
            WHERE ISNUMERIC(Оценка)=1";

            return ExecuteDataTable(query);
        }

        public DataTable GetGroupsCount()
        {
            string query = @"
            SELECT
                Группа,
                COUNT(*) Количество
            FROM [Студент]
            GROUP BY Группа";

            return ExecuteDataTable(query);
        }

        public DataTable GetGroupsHaving()
        {
            string query = @"
            SELECT
                Группа,
                COUNT(*) Количество
            FROM [Студент]
            GROUP BY Группа
            HAVING COUNT(*)>2";

            return ExecuteDataTable(query);
        }

        public DataTable GetStudentsAverage(decimal avg)
        {
            string query = @"
            SELECT
                СТ.ID,
                СТ.Фамилия,
                AVG(CAST(Р.Оценка AS decimal)) Средний_балл
            FROM [Студент] СТ
            JOIN [Результат сессии] Р
            ON СТ.ID=Р.ID_Студента
            WHERE ISNUMERIC(Р.Оценка)=1
            GROUP BY СТ.ID,СТ.Фамилия
            HAVING AVG(CAST(Р.Оценка AS decimal))>@Avg";

            return ExecuteDataTable(
                query,
                new SqlParameter("@Avg", avg)
            );
        }

        #endregion

        #region SUBQUERY

        public DataTable GetExcellentStudents()
        {
            string query = @"
            SELECT *
            FROM [Студент]
            WHERE ID IN
            (
                SELECT ID_Студента
                FROM [Результат сессии]
                WHERE Оценка='5'
            )";

            return ExecuteDataTable(query);
        }

        public DataTable GetStudentsWithAverage()
        {
            string query = @"
            SELECT
                СТ.Фамилия,
                СТ.Группа,

                ISNULL
                (
                (
                    SELECT AVG(CAST(Оценка AS decimal))
                    FROM [Результат сессии]
                    WHERE ID_Студента=СТ.ID
                    AND ISNUMERIC(Оценка)=1
                ),
                0
                ) Средний_балл

            FROM [Студент] СТ";

            return ExecuteDataTable(query);
        }

        #endregion
    }
}
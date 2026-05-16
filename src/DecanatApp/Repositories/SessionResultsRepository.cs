using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Результат сессии" в базе данных.
/// Предоставляет методы для выполнения операций над результатами сессии (CRUD).
/// </summary>
public class SessionResultsRepository : BaseRepository
{
    public SessionResultsRepository() { }

    /// <summary>
    /// Добавляет новый результат сессии в таблицу <c>Результат сессии</c>.
    /// </summary>
    public int CreateSessionResult(string grade, int statusId, int statementId, int studentId)
    {
        string query = @"INSERT INTO [Результат сессии] 
                   (Оценка, ID_Статуса, ID_Ведомости, ID_Студента)
                   VALUES 
                   (@Оценка, @ID_Статуса, @ID_Ведомости, @ID_Студента);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Оценка", string.IsNullOrEmpty(grade) ? (object)DBNull.Value : grade),
            new SqlParameter("@ID_Статуса", statusId),
            new SqlParameter("@ID_Ведомости", statementId),
            new SqlParameter("@ID_Студента", studentId)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает все результаты сессии из таблицы <c>Результат сессии</c>.
    /// </summary>
    public DataTable ReadAllSessionResults()
    {
        string query = @"SELECT рс.*, 
                         с.Фамилия + ' ' + с.Имя + ' ' + с.Отчество AS ФИО_Студента,
                         с.Зачетка,
                         п.Название AS Предмет,
                         в.Дата AS Дата_Ведомости,
                         ст.Название AS Статус
                         FROM [Результат сессии] рс
                         JOIN [Студент] с ON рс.ID_Студента = с.ID
                         JOIN [Ведомость] в ON рс.ID_Ведомости = в.ID
                         JOIN [Предмет] п ON в.ID_Предмета = п.ID
                         JOIN [Статус сессии] ст ON рс.ID_Статуса = ст.ID
                         ORDER BY в.Дата DESC, с.Фамилия";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные результата сессии по идентификатору.
    /// </summary>
    public int UpdateSessionResult(int id, string grade, int statusId, int statementId, int studentId)
    {
        string query = @"UPDATE [Результат сессии] SET 
                   Оценка = @Оценка,
                   ID_Статуса = @ID_Статуса,
                   ID_Ведомости = @ID_Ведомости,
                   ID_Студента = @ID_Студента
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Оценка", string.IsNullOrEmpty(grade) ? (object)DBNull.Value : grade),
            new SqlParameter("@ID_Статуса", statusId),
            new SqlParameter("@ID_Ведомости", statementId),
            new SqlParameter("@ID_Студента", studentId),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }

    /// <summary>
    /// Удаляет результат сессии по идентификатору.
    /// </summary>
    public int DeleteSessionResult(int id)
    {
        string query = "DELETE FROM [Результат сессии] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }

    /// <summary>
    /// Получает всех студентов для заполнения ComboBox.
    /// </summary>
    public DataTable GetAllStudents()
    {
        string query = @"SELECT ID, Фамилия, Имя, Отчество, 
                         Фамилия + ' ' + Имя + ' ' + Отчество + ' (' + Зачетка + ')' AS ФИО_С_Зачеткой,
                         Группа, Зачетка
                         FROM [Студент] 
                         ORDER BY Фамилия, Имя, Отчество";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Получает все ведомости для заполнения ComboBox.
    /// </summary>
    public DataTable GetAllStatements()
    {
        string query = @"SELECT в.ID, 
                         п.Название AS Предмет,
                         в.Дата,
                         'Предмет: ' + п.Название + ' (Дата: ' + CONVERT(nvarchar, в.Дата, 104) + ')' AS Отображение
                         FROM [Ведомость] в
                         JOIN [Предмет] п ON в.ID_Предмета = п.ID
                         ORDER BY в.Дата DESC";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Получает все статусы сессии для заполнения ComboBox.
    /// </summary>
    public DataTable GetAllStatuses()
    {
        string query = "SELECT ID, Название FROM [Статус сессии] ORDER BY ID";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Получает допустимые оценки для проверки.
    /// </summary>
    public string[] GetValidGrades()
    {
        return new string[] { "2", "3", "4", "5", "Зачет", "Незачет" };
    }

    /// <summary>
    /// Получает результаты сессии для указанного студента с полной информацией о ведомости, предмете, преподавателе и учебном плане.
    /// </summary>
    /// <param name="studentId">ID студента</param>
    /// <returns>DataTable с результатами, отсортированный по дате ведомости</returns>
    public DataTable GetSessionResultsByStudent(int studentId)
    {
        string query = @"SELECT 
                        рс.ID,
                        рс.Оценка,
                        рс.ID_Статуса,
                        рс.ID_Ведомости,
                        рс.ID_Студента,
                        ст.Название AS Статус,
                        п.Название AS Предмет,
                        в.Дата AS Дата_Ведомости,
                        CONCAT(сотр.Фамилия, ' ', сотр.Имя, ' ', сотр.Отчество) AS Сотрудник,
                        уп.Название AS Учебный_план
                     FROM [Результат сессии] рс
                     JOIN [Статус сессии] ст ON рс.ID_Статуса = ст.ID
                     JOIN [Ведомость] в ON рс.ID_Ведомости = в.ID
                     JOIN [Предмет] п ON в.ID_Предмета = п.ID
                     JOIN [Сотрудник] сотр ON в.ID_Сотрудника = сотр.ID
                     JOIN [Учебный план] уп ON в.ID_Плана = уп.ID
                     WHERE рс.ID_Студента = @StudentId
                     ORDER BY в.Дата DESC";

        SqlParameter parameter = new SqlParameter("@StudentId", studentId);
        return ExecuteDataTable(query, new[] { parameter });
    }
}
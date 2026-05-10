using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Ведомость" в базе данных.
/// Предоставляет методы для выполнения операций над ведомостями (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class StatementsRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="StatementsRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public StatementsRepository() { }

    /// <summary>
    /// Добавляет новую ведомость в таблицу <c>Ведомость</c>.
    /// </summary>
    /// <param name="date">Дата ведомости.</param>
    /// <param name="subjectId">Идентификатор предмета.</param>
    /// <param name="employeeId">Идентификатор сотрудника.</param>
    /// <param name="planId">Идентификатор учебного плана.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int CreateStatement(DateTime date, int subjectId, int employeeId, int planId)
    {
        string query = @"INSERT INTO [Ведомость] 
                   (Дата, ID_Предмета, ID_Сотрудника, ID_Плана)
                   VALUES 
                   (@Дата, @ID_Предмета, @ID_Сотрудника, @ID_Плана);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Дата", date),
            new SqlParameter("@ID_Предмета", subjectId),
            new SqlParameter("@ID_Сотрудника", employeeId),
            new SqlParameter("@ID_Плана", planId)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает все ведомости из таблицы <c>Ведомость</c> с информацией о связанных сущностях, отсортированных по дате.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные о ведомостях.
    /// </returns>
    public DataTable ReadAllStatements()
    {
        string query = @"SELECT 
                   В.[ID],
                   В.[Дата],
                   В.[ID_Предмета],
                   П.[Название] AS [Предмет],
                   П.[Код] AS [Код_предмета],
                   В.[ID_Сотрудника],
                   С.[Фамилия] + ' ' + С.[Имя] + ' ' + С.[Отчество] AS [Сотрудник],
                   В.[ID_Плана],
                   У.[Название] AS [Учебный_план],
                   СП.[Название] AS [Специальность]
                   FROM [Ведомость] В
                   LEFT JOIN [Предмет] П ON В.[ID_Предмета] = П.[ID]
                   LEFT JOIN [Сотрудник] С ON В.[ID_Сотрудника] = С.[ID]
                   LEFT JOIN [Учебный план] У ON В.[ID_Плана] = У.[ID]
                   LEFT JOIN [Специальность] СП ON У.[ID_Специальности] = СП.[ID]
                   ORDER BY В.[Дата] DESC";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные ведомости по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор ведомости.</param>
    /// <param name="date">Дата ведомости.</param>
    /// <param name="subjectId">Идентификатор предмета.</param>
    /// <param name="employeeId">Идентификатор сотрудника.</param>
    /// <param name="planId">Идентификатор учебного плана.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int UpdateStatement(int id, DateTime date, int subjectId, int employeeId, int planId)
    {
        string query = @"UPDATE [Ведомость] SET 
                   Дата = @Дата,
                   ID_Предмета = @ID_Предмета,
                   ID_Сотрудника = @ID_Сотрудника,
                   ID_Плана = @ID_Плана
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Дата", date),
            new SqlParameter("@ID_Предмета", subjectId),
            new SqlParameter("@ID_Сотрудника", employeeId),
            new SqlParameter("@ID_Плана", planId),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }

    /// <summary>
    /// Удаляет ведомость по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор ведомости, которую нужно удалить.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int DeleteStatement(int id)
    {
        string query = "DELETE FROM [Ведомость] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }

    /// <summary>
    /// Получает все предметы для заполнения ComboBox.
    /// </summary>
    /// <returns>DataTable с предметами.</returns>
    public DataTable GetAllSubjects()
    {
        string query = "SELECT ID, Код, Название FROM [Предмет] ORDER BY Название";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Получает всех сотрудников для заполнения ComboBox.
    /// </summary>
    /// <returns>DataTable с сотрудниками.</returns>
    public DataTable GetAllEmployees()
    {
        string query = @"SELECT ID, Фамилия, Имя, Отчество, 
                         Фамилия + ' ' + Имя + ' ' + Отчество AS ФИО 
                         FROM [Сотрудник] ORDER BY Фамилия";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Получает все учебные планы для заполнения ComboBox.
    /// </summary>
    /// <returns>DataTable с учебными планами.</returns>
    public DataTable GetAllStudyPlans()
    {
        string query = @"SELECT У.[ID], У.[Название], У.[Курс], СП.[Название] AS [Специальность]
                         FROM [Учебный план] У
                         LEFT JOIN [Специальность] СП ON У.[ID_Специальности] = СП.[ID]
                         ORDER BY СП.[Название], У.[Курс]";
        return ExecuteDataTable(query);
    }
}
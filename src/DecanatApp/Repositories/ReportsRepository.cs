using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Отчет" в базе данных.
/// Предоставляет методы для выполнения операций над отчетами (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class ReportsRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ReportsRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public ReportsRepository() { }

    /// <summary>
    /// Добавляет новый отчет в таблицу <c>Отчет</c>.
    /// </summary>
    /// <param name="name">Название отчета.</param>
    /// <param name="date">Дата отчета.</param>
    /// <param name="employeeId">Идентификатор сотрудника.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int CreateReport(string name, DateTime date, int? employeeId)
    {
        string query = @"INSERT INTO [Отчет] 
                   (Название, Дата, ID_Сотрудника)
                   VALUES 
                   (@Название, @Дата, @ID_Сотрудника);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Название", name),
            new SqlParameter("@Дата", date),
            new SqlParameter("@ID_Сотрудника", (object)employeeId ?? DBNull.Value)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает все отчеты из таблицы <c>Отчет</c>, отсортированных по названию.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные об отчетах.
    /// </returns>
    public DataTable ReadAllReports()
    {
        string query = "SELECT * FROM [Отчет] ORDER BY Название";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные отчета по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор отчета.</param>
    /// <param name="name">Название отчета.</param>
    /// <param name="date">Дата отчета.</param>
    /// <param name="employeeId">Идентификатор сотрудника.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int UpdateReport(int id, string name, DateTime date, int? employeeId)
    {
        string query = @"UPDATE [Отчет] SET 
                   Название = @Название,
                   Дата = @Дата,
                   ID_Сотрудника = @ID_Сотрудника
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Название", name),
            new SqlParameter("@Дата", date),
            new SqlParameter("@ID_Сотрудника", (object)employeeId ?? DBNull.Value),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }

    /// <summary>
    /// Удаляет отчет по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор отчета, который нужно удалить.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int DeleteReport(int id)
    {
        string query = "DELETE FROM [Отчет] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }

}
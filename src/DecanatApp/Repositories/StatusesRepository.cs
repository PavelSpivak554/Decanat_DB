using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Статус сессии" в базе данных.
/// Предоставляет методы только для чтения, так как статусы фиксированные.
/// </summary>
public class StatusesRepository : BaseRepository
{
    public StatusesRepository() { }

    /// <summary>
    /// Получает все статусы сессии из таблицы <c>Статус сессии</c>.
    /// </summary>
    public DataTable ReadAllStatuses()
    {
        string query = "SELECT * FROM [Статус сессии] ORDER BY ID";
        return ExecuteDataTable(query);
    }
}
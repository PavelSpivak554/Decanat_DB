using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Должность" в базе данных.
/// Предоставляет методы для выполнения операций над должностями (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class PositionsRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PositionsRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public PositionsRepository() { }

    /// <summary>
    /// Добавляет новую должность в таблицу <c>Должность</c>.
    /// </summary>
    /// <param name="name">Название должности.</param>
    /// <param name="salary">Заработная плата.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int CreatePosition(string name, decimal salary)
    {
        string query = @"INSERT INTO [Должность] 
                   (Название, Заработная_плата)
                   VALUES 
                   (@Название, @Заработная_плата);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Название", name),
            new SqlParameter("@Заработная_плата", salary)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает все должности из таблицы <c>Должность</c>, отсортированных по названию.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные о должностях.
    /// </returns>
    public DataTable ReadAllPositions()
    {
        string query = "SELECT * FROM [Должность] ORDER BY Название";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные должности по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор должности.</param>
    /// <param name="name">Название должности.</param>
    /// <param name="salary">Заработная плата.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int UpdatePosition(int id, string name, decimal salary)
    {
        string query = @"UPDATE [Должность] SET 
                   Название = @Название,
                   Заработная_плата = @Заработная_плата
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Название", name),
            new SqlParameter("@Заработная_плата", salary),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }

    /// <summary>
    /// Удаляет должность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор должности, которую нужно удалить.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int DeletePosition(int id)
    {
        string query = "DELETE FROM [Должность] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }

}
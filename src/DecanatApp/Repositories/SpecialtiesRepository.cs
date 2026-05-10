using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Специальность" в базе данных.
/// Предоставляет методы для выполнения операций над специальностями (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class SpecialtiesRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="SpecialtiesRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public SpecialtiesRepository() { }

    /// <summary>
    /// Добавляет новую специальность в таблицу <c>Специальность</c>.
    /// </summary>
    /// <param name="code">Код специальности.</param>
    /// <param name="name">Название специальности.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int CreateSpecialty(string code, string name)
    {
        string query = @"INSERT INTO [Специальность] 
                   (Код, Название)
                   VALUES 
                   (@Код, @Название);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Код", code),
            new SqlParameter("@Название", name)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает все специальности из таблицы <c>Специальность</c>, отсортированных по названию.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные о специальностях.
    /// </returns>
    public DataTable ReadAllSpecialties()
    {
        string query = "SELECT * FROM [Специальность] ORDER BY Название";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные специальности по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор специальности.</param>
    /// <param name="code">Код специальности.</param>
    /// <param name="name">Название специальности.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int UpdateSpecialty(int id, string code, string name)
    {
        string query = @"UPDATE [Специальность] SET 
                   Код = @Код,
                   Название = @Название
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Код", code),
            new SqlParameter("@Название", name),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }

    /// <summary>
    /// Удаляет специальность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор специальности, которую нужно удалить.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int DeleteSpecialty(int id)
    {
        string query = "DELETE FROM [Специальность] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }
}
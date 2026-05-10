// ScholarshipTypesRepository.cs
using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Тип стипендии" в базе данных.
/// Предоставляет методы для выполнения операций над типами стипендии (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class ScholarshipTypesRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ScholarshipTypesRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public ScholarshipTypesRepository() { }

    /// <summary>
    /// Добавляет новый тип стипендии в таблицу <c>Тип стипендии</c>.
    /// </summary>
    /// <param name="name">Наименование типа стипендии.</param>
    /// <param name="amount">Размер стипендии.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int CreateScholarshipType(string name, decimal? amount)
    {
        string query = @"INSERT INTO [Тип стипендии] 
                   (Наименование, Размер)
                   VALUES 
                   (@Наименование, @Размер);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Наименование", name),
            new SqlParameter("@Размер", (object)amount ?? DBNull.Value)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает все типы стипендии из таблицы <c>Тип стипендии</c>, отсортированных по наименованию.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные о типах стипендии.
    /// </returns>
    public DataTable ReadAllScholarshipTypes()
    {
        string query = "SELECT * FROM [Тип стипендии] ORDER BY Наименование";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные типа стипендии по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор типа стипендии.</param>
    /// <param name="name">Наименование типа стипендии.</param>
    /// <param name="amount">Размер стипендии.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int UpdateScholarshipType(int id, string name, decimal? amount)
    {
        string query = @"UPDATE [Тип стипендии] SET 
                   Наименование = @Наименование,
                   Размер = @Размер
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Наименование", name),
            new SqlParameter("@Размер", (object)amount ?? DBNull.Value),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }

    /// <summary>
    /// Удаляет тип стипендии по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор типа стипендии, который нужно удалить.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int DeleteScholarshipType(int id)
    {
        string query = "DELETE FROM [Тип стипендии] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }
}
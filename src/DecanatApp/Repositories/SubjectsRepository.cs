using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Предмет" в базе данных.
/// Предоставляет методы для выполнения операций над предметами (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class SubjectsRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="SubjectsRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public SubjectsRepository() { }

    /// <summary>
    /// Добавляет новый предмет в таблицу <c>Предмет</c>.
    /// </summary>
    /// <param name="code">Код предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int CreateSubject(string code, string name)
    {
        string query = @"INSERT INTO [Предмет] 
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
    /// Получает все предметы из таблицы <c>Предмет</c>, отсортированных по названию.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные о предметах.
    /// </returns>
    public DataTable ReadAllSubjects()
    {
        string query = "SELECT * FROM [Предмет] ORDER BY Название";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные предмета по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор предмета.</param>
    /// <param name="code">Код предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int UpdateSubject(int id, string code, string name)
    {
        string query = @"UPDATE [Предмет] SET 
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
    /// Удаляет предмет по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор предмета, который нужно удалить.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int DeleteSubject(int id)
    {
        string query = "DELETE FROM [Предмет] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }
}
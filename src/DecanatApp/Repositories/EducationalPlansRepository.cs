using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Учебный план" в базе данных.
/// Предоставляет методы для выполнения операций над учебными планами (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class EducationalPlansRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="EducationalPlansRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public EducationalPlansRepository() { }

    /// <summary>
    /// Добавляет новый учебный план в таблицу <c>Учебный план</c>.
    /// </summary>
    /// <param name="specialtyId">Идентификатор специальности.</param>
    /// <param name="course">Курс (от 1 до 6).</param>
    /// <param name="name">Название учебного плана.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int CreateEducationalPlan(int specialtyId, int course, string name)
    {
        string query = @"INSERT INTO [Учебный план] 
                   (ID_Специальности, Курс, Название)
                   VALUES 
                   (@ID_Специальности, @Курс, @Название);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@ID_Специальности", specialtyId),
            new SqlParameter("@Курс", course),
            new SqlParameter("@Название", name)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает все учебные планы из таблицы <c>Учебный план</c> с информацией о специальности.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные об учебных планах.
    /// </returns>
    public DataTable ReadAllEducationalPlans()
    {
        string query = @"SELECT 
                   [Учебный план].ID,
                   [Учебный план].Название,
                   [Учебный план].Курс,
                   [Учебный план].ID_Специальности,
                   [Специальность].Код AS Код_специальности,
                   [Специальность].Название AS Название_специальности
                   FROM [Учебный план]
                   LEFT JOIN [Специальность] ON [Учебный план].ID_Специальности = [Специальность].ID
                   ORDER BY [Учебный план].Название";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные учебного плана по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор учебного плана.</param>
    /// <param name="specialtyId">Идентификатор специальности.</param>
    /// <param name="course">Курс (от 1 до 6).</param>
    /// <param name="name">Название учебного плана.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int UpdateEducationalPlan(int id, int specialtyId, int course, string name)
    {
        string query = @"UPDATE [Учебный план] SET 
                   ID_Специальности = @ID_Специальности,
                   Курс = @Курс,
                   Название = @Название
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@ID_Специальности", specialtyId),
            new SqlParameter("@Курс", course),
            new SqlParameter("@Название", name),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }

    /// <summary>
    /// Удаляет учебный план по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор учебного плана, который нужно удалить.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int DeleteEducationalPlan(int id)
    {
        string query = "DELETE FROM [Учебный план] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }
}
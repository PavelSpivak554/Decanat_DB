using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Стипендия" в базе данных.
/// Предоставляет методы для выполнения операций над стипендиями (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class ScholarshipsRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ScholarshipsRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public ScholarshipsRepository() { }

    /// <summary>
    /// Добавляет новую стипендию в таблицу <c>Стипендия</c>.
    /// </summary>
    /// <param name="date">Дата стипендии.</param>
    /// <param name="typeId">Идентификатор типа стипендии.</param>
    /// <param name="studentId">Идентификатор студента.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int CreateScholarship(DateTime? date, int typeId, int studentId)
    {
        string query = @"INSERT INTO [Стипендия] 
                   (Дата, ID_Типа, ID_Студента)
                   VALUES 
                   (@Дата, @ID_Типа, @ID_Студента);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Дата", (object)date ?? DBNull.Value),
            new SqlParameter("@ID_Типа", typeId),
            new SqlParameter("@ID_Студента", studentId)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает все стипендии из таблицы <c>Стипендия</c> с информацией о типе и студенте.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные о стипендиях.
    /// </returns>
    public DataTable ReadAllScholarships()
    {
        string query = @"SELECT 
                   s.ID,
                   s.Дата,
                   s.ID_Типа,
                   t.Наименование AS Тип_стипендии,
                   t.Размер,
                   s.ID_Студента,
                   st.Фамилия + ' ' + st.Имя + ' ' + st.Отчество AS Студент,
                   st.Группа
                   FROM [Стипендия] s
                   LEFT JOIN [Тип стипендии] t ON s.ID_Типа = t.ID
                   LEFT JOIN [Студент] st ON s.ID_Студента = st.ID
                   ORDER BY s.Дата DESC";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные стипендии по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор стипендии.</param>
    /// <param name="date">Дата стипендии.</param>
    /// <param name="typeId">Идентификатор типа стипендии.</param>
    /// <param name="studentId">Идентификатор студента.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int UpdateScholarship(int id, DateTime? date, int typeId, int studentId)
    {
        string query = @"UPDATE [Стипендия] SET 
                   Дата = @Дата,
                   ID_Типа = @ID_Типа,
                   ID_Студента = @ID_Студента
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Дата", (object)date ?? DBNull.Value),
            new SqlParameter("@ID_Типа", typeId),
            new SqlParameter("@ID_Студента", studentId),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }

    /// <summary>
    /// Удаляет стипендию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор стипендии, который нужно удалить.</param>
    /// <returns>Количество затронутых строк.</returns>
    public int DeleteScholarship(int id)
    {
        string query = "DELETE FROM [Стипендия] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }

}
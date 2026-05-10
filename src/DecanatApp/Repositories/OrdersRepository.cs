using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Приказ" в базе данных.
/// Предоставляет методы для выполнения операций над приказами (CRUD).
/// </summary>
public class OrdersRepository : BaseRepository
{
    public OrdersRepository() { }

    /// <summary>
    /// Добавляет новый приказ в таблицу <c>Приказ</c>.
    /// </summary>
    public int CreateOrder(int studentId, string name, DateTime date)
    {
        string query = @"INSERT INTO [Приказ] 
                   (ID_Студента, Название, Дата)
                   VALUES 
                   (@ID_Студента, @Название, @Дата);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@ID_Студента", studentId),
            new SqlParameter("@Название", name),
            new SqlParameter("@Дата", date)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает все приказы из таблицы <c>Приказ</c>.
    /// </summary>
    public DataTable ReadAllOrders()
    {
        string query = @"SELECT o.*, 
                         s.Фамилия + ' ' + s.Имя + ' ' + s.Отчество AS ФИО_Студента
                         FROM [Приказ] o
                         JOIN [Студент] s ON o.ID_Студента = s.ID
                         ORDER BY o.Дата DESC";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные приказа по идентификатору.
    /// </summary>
    public int UpdateOrder(int id, int studentId, string name, DateTime date)
    {
        string query = @"UPDATE [Приказ] SET 
                   ID_Студента = @ID_Студента,
                   Название = @Название,
                   Дата = @Дата
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@ID_Студента", studentId),
            new SqlParameter("@Название", name),
            new SqlParameter("@Дата", date),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }

    /// <summary>
    /// Удаляет приказ по идентификатору.
    /// </summary>
    public int DeleteOrder(int id)
    {
        string query = "DELETE FROM [Приказ] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }

    /// <summary>
    /// Получает всех студентов для заполнения ComboBox.
    /// </summary>
    /// <returns>DataTable со студентами.</returns>
    public DataTable GetAllStudents()
    {
        string query = @"SELECT ID, Фамилия, Имя, Отчество, 
                         Фамилия + ' ' + Имя + ' ' + Отчество AS ФИО,
                         Группа
                         FROM [Студент] 
                         ORDER BY Фамилия, Имя, Отчество";
        return ExecuteDataTable(query);
    }
}
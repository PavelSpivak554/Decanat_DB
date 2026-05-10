using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;

namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Сотрудник" в базе данных.
/// Предоставляет методы для выполнения операций над сотрудниками (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class EmployeesRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="EmployeesRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public EmployeesRepository() { }

    /// <summary>
    /// Добавляет нового сотрудника в таблицу <c>Сотрудник</c>.
    /// </summary>
    /// <param name="lastName">Фамилия</param>
    /// <param name="firstName"></param>
    /// <param name="middleName"></param>
    /// <param name="passport"></param>
    /// <param name="post"></param>
    /// <returns>Идентификатор созданной записи.</returns>
    public int CreateNewEmployee(string lastName, string firstName, string middleName, string passport, int postID)
    {
        string query = @"INSERT INTO [Сотрудник] 
                   (Фамилия, Имя, Отчество, ID_Должности, Паспорт)
                   VALUES 
                   (@Фамилия, @Имя, @Отчество, @ID_Должности, @Паспорт);
                   SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Фамилия", lastName),
            new SqlParameter("@Имя", firstName),
            new SqlParameter("@Отчество", middleName),
            new SqlParameter("@ID_Должности", postID),
            new SqlParameter("@Паспорт", passport)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает всех сотрудникоы из таблицы <c>Сотрудник</c>, отсортированных по фамилии и имени.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные о сотрудниках.
    /// </returns>
    public DataTable ReadAllEmployees()
    {
        string query = "SELECT * FROM [Сотрудник] ORDER BY Фамилия, Имя";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные сотрудника по идентификатору.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="lastName"></param>
    /// <param name="firstName"></param>
    /// <param name="middleName"></param>
    /// <param name="passport"></param>
    /// <param name="postID"></param>
    /// <returns></returns>
    public int UpdateEmployee(int id, string lastName, string firstName, string middleName, string passport, int postID)
    {
        string query = @"UPDATE [Сотрудник] SET 
                   Фамилия = @Фамилия,
                   Имя = @Имя,
                   Отчество = @Отчество,
                   ID_Должности = @ID_Должности,
                   Паспорт = @Паспорт
                   WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Фамилия", lastName),
            new SqlParameter("@Имя", firstName),
            new SqlParameter("@Отчество", middleName),
            new SqlParameter("@ID_Должности", postID),
            new SqlParameter("@Паспорт", passport),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);
    }


    /// <summary>
    /// Удаляет сотрудника по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сотрудника, которого нужно удалить.</param>
    public int DeleteEmployee(int id)
    {
        string query = "DELETE FROM [Сотрудник] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }
}

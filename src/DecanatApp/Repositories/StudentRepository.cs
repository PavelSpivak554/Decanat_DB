using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;
using System.Windows.Media.Animation;
namespace DecanatApp.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью "Студент" в базе данных.
/// Предоставляет методы для выполнения операций над студентами (CRUD).
/// </summary>
/// <remarks>
/// Наследует базовый класс <see cref="BaseRepository"/>, который содержит 
/// методы для выполнения SQL-запросов и работы с подключением к БД.
/// </remarks>
public class StudentRepository : BaseRepository
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="StudentRepository"/>.
    /// </summary>
    /// <remarks>
    /// Конструктор не принимает параметров и использует строку подключения,
    /// определенную в базовом классе <see cref="BaseRepository"/>.
    /// При создании экземпляра автоматически вызывается конструктор базового класса,
    /// который настраивает подключение к базе данных "Decanat_DB".
    /// </remarks>
    public StudentRepository() { }

    /// <summary>
    /// Добавляет нового студента в таблицу <c>Студент</c>.
    /// </summary>
    /// <param name="lastName">Фамилия студента.</param>
    /// <param name="firstName">Имя студента.</param>
    /// <param name="middleName">Отчество студента.</param>
    /// <param name="address">Адрес проживания студента.</param>
    /// <param name="registration">Адрес прописки студента.</param>
    /// <param name="passport">Паспортные данные студента.</param>
    /// <param name="recordBook">Номер зачётной книжки студента.</param>
    /// <param name="group">Группа студента.</param>
    /// <returns>
    /// Идентификатор созданной записи.
    /// </returns>
    public int CreateNewStudent(string lastName, string firstName, string middleName,
                             string address, string registration, string passport,
                             string recordBook, string group)
    {
        string query = @"INSERT INTO [Студент] 
                           (Фамилия, Имя, Отчество, [Адрес проживания], 
                            [Адрес прописки], Паспорт, Зачетка, Группа)
                           VALUES 
                           (@Фамилия, @Имя, @Отчество, @АдресПроживания,
                            @АдресПрописки, @Паспорт, @Зачетка, @Группа);
                           SELECT SCOPE_IDENTITY();";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Фамилия", lastName),
            new SqlParameter("@Имя", firstName),
            new SqlParameter("@Отчество", middleName),
            new SqlParameter("@АдресПроживания", address),
            new SqlParameter("@АдресПрописки", registration),
            new SqlParameter("@Паспорт", passport),
            new SqlParameter("@Зачетка", recordBook),
            new SqlParameter("@Группа", group)
        };

        return Convert.ToInt32(ExecuteScalar(query, parameters));
    }

    /// <summary>
    /// Получает всех студентов из таблицы <c>Студент</c>, отсортированных по фамилии и имени.
    /// </summary>
    /// <returns>
    /// Объект <see cref="DataTable"/>, содержащий данные о студентах.
    /// </returns>
    public DataTable ReadAllStudents()
    {
        string query = "SELECT * FROM [Студент] ORDER BY Фамилия, Имя";
        return ExecuteDataTable(query);
    }

    /// <summary>
    /// Обновляет данные студента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор студента.</param>
    /// <param name="lastName">Новая фамилия студента.</param>
    /// <param name="firstName">Новое имя студента.</param>
    /// <param name="middleName">Новое отчество студента.</param>
    /// <param name="address">Новый адрес проживания студента.</param>
    /// <param name="registration">Новый адрес прописки студента.</param>
    /// <param name="passport">Новые паспортные данные студента.</param>
    /// <param name="recordBook">Новый номер зачётной книжки студента.</param>
    /// <param name="group">Новая группа студента.</param>
    public int UpdateStudent(int id, string lastName, string firstName,
                                  string middleName, string address,
                                  string registration, string passport,
                                  string recordBook, string group)
    {
        string query = @"UPDATE [Студент] SET 
                           Фамилия = @Фамилия,
                           Имя = @Имя,
                           Отчество = @Отчество,
                           [Адрес проживания] = @АдресПроживания,
                           [Адрес прописки] = @АдресПрописки,
                           Паспорт = @Паспорт,
                           Зачетка = @Зачетка,
                           Группа = @Группа
                           WHERE ID = @ID";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@Фамилия", lastName),
            new SqlParameter("@Имя", firstName),
            new SqlParameter("@Отчество", middleName),
            new SqlParameter("@АдресПроживания", address),
            new SqlParameter("@АдресПрописки", registration),
            new SqlParameter("@Паспорт", passport),
            new SqlParameter("@Зачетка", recordBook),
            new SqlParameter("@Группа", group),
            new SqlParameter("@ID", id)
        };

        return ExecuteNonQuery(query, parameters);

    }

    /// <summary>
    /// Удаляет студента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор студента, которого нужно удалить.</param>
    public int DeleteStudent(int id)
    {
        string query = "DELETE FROM [Студент] WHERE ID = @ID";
        return ExecuteNonQuery(query, new SqlParameter("@ID", id));
    }
}
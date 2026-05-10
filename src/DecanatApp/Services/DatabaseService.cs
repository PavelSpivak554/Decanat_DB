using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace DecanatApp.Services
{
    /// <summary>
    /// Сервис для работы с базой данных студентов.
    /// Предоставляет методы для получения, добавления, обновления и удаления записей.
    /// </summary>
    public class DatabaseService
    {
        private string connectionString;

        /// <summary>
        /// Инициализирует новый экземпляр <see cref="DatabaseService"/> и задаёт строку подключения к базе данных.
        /// </summary>
        public DatabaseService()
        {
            connectionString = @"Data Source=.\SQLEXPRESS;" +
                               "Initial Catalog=Decanat_DB;" +
                               "Integrated Security=True;" +
                               "TrustServerCertificate=True;";
        }

        /// <summary>
        /// Получает всех студентов из таблицы <c>Студент</c>, отсортированных по фамилии и имени.
        /// </summary>
        /// <returns>
        /// Объект <see cref="DataTable"/>, содержащий данные о студентах.
        /// </returns>
        public DataTable GetStudents()
        {
            string query = "SELECT * FROM [Студент] ORDER BY Фамилия, Имя";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("Студент");
                adapter.Fill(dt);
                return dt;
            }
        }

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
        public int AddStudent(string lastName, string firstName, string middleName,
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

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Фамилия", lastName);
                cmd.Parameters.AddWithValue("@Имя", firstName);
                cmd.Parameters.AddWithValue("@Отчество", middleName);
                cmd.Parameters.AddWithValue("@АдресПроживания", address);
                cmd.Parameters.AddWithValue("@АдресПрописки", registration);
                cmd.Parameters.AddWithValue("@Паспорт", passport);
                cmd.Parameters.AddWithValue("@Зачетка", recordBook);
                cmd.Parameters.AddWithValue("@Группа", group);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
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
        public void UpdateStudent(int id, string lastName, string firstName,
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

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Фамилия", lastName);
                cmd.Parameters.AddWithValue("@Имя", firstName);
                cmd.Parameters.AddWithValue("@Отчество", middleName);
                cmd.Parameters.AddWithValue("@АдресПроживания", address);
                cmd.Parameters.AddWithValue("@АдресПрописки", registration);
                cmd.Parameters.AddWithValue("@Паспорт", passport);
                cmd.Parameters.AddWithValue("@Зачетка", recordBook);
                cmd.Parameters.AddWithValue("@Группа", group);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Удаляет студента по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор студента, которого нужно удалить.</param>
        public void DeleteStudent(int id)
        {
            string query = "DELETE FROM [Студент] WHERE ID = @ID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
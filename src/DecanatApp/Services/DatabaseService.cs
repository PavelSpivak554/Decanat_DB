// Services/DatabaseService.cs
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace DecanatApp.Services
{
    public class DatabaseService
    {
        private string connectionString;

        public DatabaseService()
        {
            connectionString = @"Data Source=.\SQLEXPRESS;" +
                                          "Initial Catalog=Decanat_DB;" +
                                          "Integrated Security=True;" +
                                          "TrustServerCertificate=True;";
        }

        // Получение всех студентов (аналог Fill в DataSet)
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

        // Добавление студента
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

        // Обновление студента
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

        // Удаление студента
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
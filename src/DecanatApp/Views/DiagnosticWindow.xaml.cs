using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace DecanatApp.Views
{
    public partial class DiagnosticWindow : Window
    {
        // Тестируем разные строки подключения
        private string[] connectionStrings = {
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Decanat_DB;Integrated Security=True;",
            @"Data Source=(local)\SQLEXPRESS;Initial Catalog=Decanat_DB;Integrated Security=True;",
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Decanat_DB;Integrated Security=True;",
            @"Data Source=127.0.0.1\SQLEXPRESS;Initial Catalog=Decanat_DB;Integrated Security=True;",
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Decanat_DB;Integrated Security=True;"
        };

        public DiagnosticWindow()
        {
            InitializeComponent();
            LogMessage("=== ДИАГНОСТИКА ПОДКЛЮЧЕНИЯ К БД ===");
            LogMessage($"Время: {DateTime.Now}");
            LogMessage($"Компьютер: {Environment.MachineName}");
            LogMessage($"Пользователь: {Environment.UserName}");
            LogMessage("");
        }

        private void LogMessage(string message)
        {
            txtOutput.Text += message + Environment.NewLine;
            txtOutput.ScrollToEnd();
        }

        // 1. Проверка SQL Server
        private void BtnCheckSqlServer_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("");
            LogMessage("=== ШАГ 1: Проверка SQL Server ===");

            bool anySuccess = false;

            foreach (string connStr in connectionStrings)
            {
                try
                {
                    // Пробуем подключиться к master базе (она всегда есть)
                    string masterConn = connStr.Replace("Initial Catalog=Decanat_DB", "Initial Catalog=master");

                    using (SqlConnection conn = new SqlConnection(masterConn))
                    {
                        conn.Open();
                        LogMessage($"✅ УСПЕХ: {connStr}");
                        LogMessage($"   Версия сервера: {conn.ServerVersion}");
                        LogMessage($"   Статус: {conn.State}");
                        anySuccess = true;
                        break;
                    }
                }
                catch (SqlException ex)
                {
                    LogMessage($"❌ ОШИБКА: {connStr}");
                    LogMessage($"   {ex.Message}");
                }
            }

            if (!anySuccess)
            {
                LogMessage("");
                LogMessage("❌ SQL Server не доступен ни по одному адресу!");
                LogMessage("   Проверьте:");
                LogMessage("   1. Запущена ли служба SQL Server (SQLEXPRESS)");
                LogMessage("   2. Не блокирует ли брандмауэр порт 1433");
                LogMessage("   3. Правильное ли имя экземпляра SQL Server");
            }
        }

        // 2. Проверка существования БД
        private void BtnCheckDatabase_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("");
            LogMessage("=== ШАГ 2: Проверка базы данных ===");

            try
            {
                string masterConn = @"Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;";

                using (SqlConnection conn = new SqlConnection(masterConn))
                {
                    conn.Open();
                    LogMessage("✅ Подключение к master БД успешно");

                    string query = "SELECT name FROM sys.databases WHERE name = 'Decanat_DB'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            LogMessage($"✅ БД 'Decanat_DB' существует");
                        }
                        else
                        {
                            LogMessage("❌ БД 'Decanat_DB' НЕ НАЙДЕНА!");
                            LogMessage("   Список доступных баз данных:");

                            string listQuery = "SELECT name FROM sys.databases";
                            using (SqlCommand listCmd = new SqlCommand(listQuery, conn))
                            using (SqlDataReader reader = listCmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    LogMessage($"   - {reader["name"]}");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage($"❌ Ошибка: {ex.Message}");
            }
        }

        // 3. Проверка таблиц
        private void BtnCheckTables_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("");
            LogMessage("=== ШАГ 3: Проверка таблиц в БД ===");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionStrings[0]))
                {
                    conn.Open();
                    LogMessage("✅ Подключение к БД успешно");

                    string query = @"
                        SELECT 
                            TABLE_NAME as 'Таблица',
                            (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS c 
                             WHERE c.TABLE_NAME = t.TABLE_NAME) as 'Колонок'
                        FROM INFORMATION_SCHEMA.TABLES t
                        WHERE TABLE_TYPE = 'BASE TABLE'
                        ORDER BY TABLE_NAME";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        LogMessage("");
                        LogMessage("Таблицы в базе данных:");
                        LogMessage("------------------------");

                        bool hasTables = false;
                        while (reader.Read())
                        {
                            hasTables = true;
                            LogMessage($"📁 {reader["Таблица"]} ({reader["Колонок"]} колонок)");
                        }

                        if (!hasTables)
                        {
                            LogMessage("❌ В базе данных нет таблиц!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage($"❌ Ошибка: {ex.Message}");
            }
        }

        // 4. Показать данные
        private void BtnShowData_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("");
            LogMessage("=== ШАГ 4: Данные в таблицах ===");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionStrings[0]))
                {
                    conn.Open();

                    // Список таблиц для проверки
                    string[] tables = { "Студент", "Сотрудник", "Должность", "Предмет",
                                      "Специальность", "Учебный план", "Тип стипендии",
                                      "Статус сессии", "Ведомость", "Результат сессии",
                                      "Приказ", "Стипендия", "Отчет" };

                    foreach (string table in tables)
                    {
                        try
                        {
                            string query = $"SELECT COUNT(*) FROM [{table}]";
                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                int count = (int)cmd.ExecuteScalar();

                                if (count > 0)
                                {
                                    LogMessage($"✅ {table}: {count} записей");
                                }
                                else
                                {
                                    LogMessage($"⚠️ {table}: ПУСТО (0 записей)");
                                }
                            }
                        }
                        catch (SqlException)
                        {
                            LogMessage($"❌ {table}: таблица не найдена или ошибка");
                        }
                    }

                    // Показать первые 3 строки из таблицы Студент (если есть)
                    LogMessage("");
                    LogMessage("--- Первые 3 студента ---");
                    string studentQuery = "SELECT TOP 3 * FROM [Студент]";
                    using (SqlCommand cmd = new SqlCommand(studentQuery, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                LogMessage($"  {reader["Фамилия"]} {reader["Имя"]} {reader["Отчество"]} - Группа: {reader["Группа"]}");
                            }
                        }
                        else
                        {
                            LogMessage("  (нет данных)");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage($"❌ Ошибка: {ex.Message}");
            }
        }

        // 5. Полный тест
        private void BtnFullTest_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("");
            LogMessage("=== ЗАПУСК ПОЛНОГО ТЕСТА ===");

            BtnCheckSqlServer_Click(sender, e);
            BtnCheckDatabase_Click(sender, e);
            BtnCheckTables_Click(sender, e);
            BtnShowData_Click(sender, e);

            LogMessage("");
            LogMessage("=== ТЕСТ ЗАВЕРШЕН ===");
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtOutput.Clear();
        }
    }
}
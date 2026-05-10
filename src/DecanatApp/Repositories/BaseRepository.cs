using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DecanatApp.Repositories;

/// <summary>
/// Базовый класс для работы с БД
/// Предоставляет методы для 
/// </summary>
public abstract class BaseRepository
{
    /// <summary>
    /// Поле хранящее строку для соединения с базой данных
    /// </summary>
    private string _connectionString;

    /// <summary>
    /// Конструктор абстрактного класса <see cref="BaseRepository"/>, задаёт строку подключения к базе данных.
    /// </summary>
    protected BaseRepository()
    {
        _connectionString = @"Data Source=.\SQLEXPRESS;" +
                           "Initial Catalog=Decanat_DB;" +
                           "Integrated Security=True;" +
                           "TrustServerCertificate=True;";
    }

    /// <summary>
    /// Метод для подключения к базе данных
    /// </summary>
    /// <returns>Подключение к БД</returns>
    protected SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }

    /// <summary>
    /// Выполняет SQL-команду, которая не возвращает результат (INSERT, UPDATE, DELETE...).
    /// </summary>
    /// <param name="query">SQL-запрос или хранимая процедура для выполнения.</param>
    /// <param name="parameters">Массив параметров SQL-запроса. Может быть null или пустым.</param>
    /// <returns>Количество строк, затронутых выполненной командой.</returns>
    protected int ExecuteNonQuery(string query, params SqlParameter[] parameters)
    {
        using var connection = CreateConnection();
        using var command = new SqlCommand(query, connection);

        if (parameters?.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }
        connection.Open();
        return command.ExecuteNonQuery();
    }

    /// <summary>
    /// Выполняет запрос и возвращает первый столбец первой строки в результирующем наборе.
    /// </summary>
    /// <param name="query">SQL-запрос или хранимая процедура для выполнения.</param>
    /// <param name="parameters">Массив параметров SQL-запроса. Может быть null или пустым.</param>
    /// <returns>
    /// Первый столбец первой строки результирующего набора или null, если результирующий набор пуст.
    /// </returns>
    protected object? ExecuteScalar(string query, params SqlParameter[] parameters)
    {
        using var connection = CreateConnection();
        using var command = new SqlCommand(query, connection);

        if (parameters?.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        connection.Open();
        return command.ExecuteScalar();
    }

    /// <summary>
    /// Выполняет запрос и заполняет DataTable данными из базы данных
    /// </summary>
    /// <param name="query">SQL-запрос или хранимая процедура для выполнения.</param>
    /// <param name="parameters">Массив параметров SQL-запроса. Может быть null или пустым.</param>
    /// <returns>Заполненный данными из соответствующей таблицы DataTable</returns>
    protected DataTable ExecuteDataTable(string query, params SqlParameter[] parameters)
    {
        using var connection = CreateConnection();
        using var command = new SqlCommand(query, connection);

        if (parameters?.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        using var adapter = new SqlDataAdapter(command);
        DataTable dt = new DataTable();
        adapter.Fill(dt);
        return dt;
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Dapper;
using Form_filler.Models;

namespace Form_filler
{
    public class DatabaseManager
    {
        // Вказуємо шлях до файлу (якщо він лежить поруч із .exe)
        private readonly string _connectionString = "Data Source=Form_filler.db;";

        public async Task<List<Person>> GetAllPersonsAsync()
        {
            // Змінили MySqlConnection на SqliteConnection
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = "SELECT * FROM Persons";
                var people = await connection.QueryAsync<Person>(sql);
                return people.ToList();
            }
        }

        public async Task<List<Template>> GetAllTemplatesAsync()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = "SELECT * FROM Templates";
                var templates = await connection.QueryAsync<Template>(sql);
                return templates.ToList();
            }
        }

        public async Task SaveDocumentRecordAsync(GeneratedDocument doc)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = @"
                    INSERT INTO GeneratedDocuments (PersonID, TemplateID, GeneratedFilePath) 
                    VALUES (@PersonID, @TemplateID, @GeneratedFilePath)";
                await connection.ExecuteAsync(sql, doc);
            }
        }

        public async Task<List<HistoryRecord>> GetHistoryAsync()
        {
            // Створюємо та відкриваємо підключення до бази даних SQLite
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Об'єднуємо три таблиці, щоб отримати красиві дані
                string sql = @"
            SELECT 
                g.DocumentID, 
                p.LastName || ' ' || p.FirstName AS PersonName, 
                t.TemplateName, 
                g.CreationDate, 
                g.GeneratedFilePath AS FilePath
            FROM GeneratedDocuments g
            JOIN Persons p ON g.PersonID = p.PersonID
            JOIN Templates t ON g.TemplateID = t.TemplateID
            ORDER BY g.DocumentID DESC";

                // Виконуємо асинхронний запит за допомогою Dapper та мапимо його на модель HistoryRecord
                var history = await connection.QueryAsync<HistoryRecord>(sql);
                return history.ToList();
            }
        }
    }
}
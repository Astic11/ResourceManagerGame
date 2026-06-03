using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace ResourceManagerGame.Data
{
    public static class DatabaseHelper
    {
        private static string dbFile = "resources.db";
        private static string connectionString = $"Data Source={dbFile};Version=3;";

        static DatabaseHelper()
        {
            if (!File.Exists(dbFile))
                CreateDatabase();
            EnsureColumns();
        }

        public static SQLiteConnection GetConnection() => new SQLiteConnection(connectionString);

        private static void CreateDatabase()
        {
            SQLiteConnection.CreateFile(dbFile);
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    CREATE TABLE Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        PasswordHash TEXT NOT NULL,
                        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                        Resources INTEGER DEFAULT 0,
                        TotalResourcesEarned INTEGER DEFAULT 0,
                        PickaxeLevel INTEGER DEFAULT 1,
                        AutoMinerLevel INTEGER DEFAULT 0
                    );";
                using (var cmd = new SQLiteCommand(sql, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        public static int ExecuteNonQuery(string sql, params (string key, object value)[] parameters)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.key, p.value);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string sql, params (string key, object value)[] parameters)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.key, p.value);
                    return cmd.ExecuteScalar();
                }
            }
        }

        public static SQLiteDataReader ExecuteReader(string sql, params (string key, object value)[] parameters)
        {
            var conn = GetConnection();
            conn.Open();
            var cmd = new SQLiteCommand(sql, conn);
            foreach (var p in parameters)
                cmd.Parameters.AddWithValue(p.key, p.value);
            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }

        public static void EnsureColumns()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var columnsToAdd = new Dictionary<string, string>
        {
            { "CriticalChance", "INTEGER DEFAULT 5" },
            { "IncomeMultiplier", "REAL DEFAULT 1.0" },
            { "Level", "INTEGER DEFAULT 1" },
            { "CurrentExp", "INTEGER DEFAULT 0" },
            { "ExpToNextLevel", "INTEGER DEFAULT 100" },
            { "TotalClicks", "INTEGER DEFAULT 0" },
            { "TotalUpgrades", "INTEGER DEFAULT 0" }
        };
                foreach (var col in columnsToAdd)
                {
                    try
                    {
                        string sql = $"ALTER TABLE Users ADD COLUMN {col.Key} {col.Value}";
                        using (var cmd = new SQLiteCommand(sql, conn)) cmd.ExecuteNonQuery();
                    }
                    catch { /* столбец уже существует */ }
                }
            }
        }


    }
}
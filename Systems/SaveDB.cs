using System;
using System.IO;
using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace AutumnYun.Systems
{
    public static class SaveDB
    {
        private const string DbPath = "save.db";

        public static void Init()
        {
            using var conn = new SqliteConnection($"Data Source={DbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS saves (
                    id INTEGER PRIMARY KEY CHECK (id = 1),
                    data TEXT NOT NULL
                );";
            cmd.ExecuteNonQuery();
        }

        public static void Save(GameState state)
        {
            Init();
            string json = JsonSerializer.Serialize(state);
            using var conn = new SqliteConnection($"Data Source={DbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO saves (id, data) VALUES (1, $data)
                ON CONFLICT(id) DO UPDATE SET data = excluded.data;";
            cmd.Parameters.AddWithValue("$data", json);
            cmd.ExecuteNonQuery();
        }

        public static GameState Load()
        {
            Init();
            using var conn = new SqliteConnection($"Data Source={DbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT data FROM saves WHERE id = 1;";
            var result = cmd.ExecuteScalar();
            if (result is string json && !string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    return JsonSerializer.Deserialize<GameState>(json) ?? new GameState();
                }
                catch
                {
                    return new GameState();
                }
            }
            return new GameState();
        }
    }
}

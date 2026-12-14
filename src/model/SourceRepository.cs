using System;
using System.Collections.Generic;
using Npgsql;
using WeatherApp.model;


namespace WeatherApp.src.model
{
    public class SourceRepository
    {
        private DbConnection db = new DbConnection();

        // 1. Метод по созданию нового источника (с проверкой)
        public void AddSource(Source source)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO sources (name, api_url, id_unit) VALUES (@name, @url, @unitId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", source.Name);
                    cmd.Parameters.AddWithValue("@url", source.ApiUrl); // Проверка уже прошла в свойстве класса
                    cmd.Parameters.AddWithValue("@unitId", source.IdUnit ?? (object)DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 2. Метод по модификации (с проверкой)
        public void UpdateSource(Source source)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE sources SET name = @name, api_url = @url, id_unit = @unitId WHERE id = @id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", source.Id);
                    cmd.Parameters.AddWithValue("@name", source.Name);
                    cmd.Parameters.AddWithValue("@url", source.ApiUrl);
                    cmd.Parameters.AddWithValue("@unitId", source.IdUnit ?? (object)DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 3. Метод получить запись по id
        public Source GetSourceById(int id)
        {
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, name, api_url, id_unit FROM sources WHERE id = @id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Source
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                ApiUrl = reader.IsDBNull(2) ? null : reader.GetString(2),
                                IdUnit = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)
                            };
                        }
                    }
                }
            }
            return null; // Если не нашли
        }

        // 4. Получить все источники
        public List<Source> GetAllSources()
        {
            List<Source> list = new List<Source>();
            using (NpgsqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, name, api_url, id_unit FROM sources;";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Source
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            ApiUrl = reader.IsDBNull(2) ? null : reader.GetString(2),
                            IdUnit = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)
                        });
                    }
                }
            }
            return list;
        }
    }
}
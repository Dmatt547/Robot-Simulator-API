using Npgsql;
using RobotControllerAPI.Models;
using System.Collections.Generic;
using System.Linq;

namespace robot_controller_api.Persistence
{
    public class MapRepository : IMapDataAccess, IRepository
    {
        private const string CONNECTION_STRING = "Host=localhost;Username=postgres;Password=#4Password;Database=sit331";
        private IRepository _repo => this;

        public List<Map> GetMaps()
        {
            string sql = @"
                SELECT id, name, columns, rows, description, createddate, modifieddate, issquare
                FROM public.map";
            return _repo.ExecuteReader<Map>("SELECT * FROM public.map");
        }

        public List<T> ExecuteReader<T>(string sqlCommand, NpgsqlParameter[] dbParams = null) where T : class, new()
        {
            var result = new List<T>();
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(sqlCommand, conn);

            if (dbParams != null)
                cmd.Parameters.AddRange(dbParams.Where(p => p.Value != null).ToArray());

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var obj = new T();
                reader.MapTo(obj);
                result.Add(obj);
            }

            return result;
        }

        public Map AddMap(Map map)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();

            // Automatically set timestamps
            map.CreatedDate = DateTime.UtcNow;
            map.ModifiedDate = DateTime.UtcNow;

            using var cmd = new NpgsqlCommand(@"
                INSERT INTO map (name, rows, columns, description, createddate, modifieddate, issquare) 
                VALUES (@name, @rows, @columns, @description, @createddate, @modifieddate, @issquare) 
                RETURNING id;", conn);

            cmd.Parameters.AddWithValue("@name", map.Name ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@rows", map.Rows);
            cmd.Parameters.AddWithValue("@columns", map.Columns);
            cmd.Parameters.AddWithValue("@description", map.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@createddate", map.CreatedDate);
            cmd.Parameters.AddWithValue("@modifieddate", map.ModifiedDate);
            cmd.Parameters.AddWithValue("@issquare", map.issquare);

            map.Id = (int)cmd.ExecuteScalar();
            return map;
        }


        public Map UpdateMap(int id, Map map)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();

            // Preserve original CreatedDate, but update ModifiedDate
            var existingMap = GetMaps().FirstOrDefault(m => m.Id == id);
            if (existingMap == null) return null;

            map.CreatedDate = existingMap.CreatedDate;  // Preserve original
            map.ModifiedDate = DateTime.UtcNow;         // Update to now

            using var cmd = new NpgsqlCommand(@"
                UPDATE public.map 
                SET columns=@columns, rows=@rows, name=@name, description=@description, 
                    createddate=@createddate, modifieddate=@modifieddate, issquare=@issquare 
                WHERE id=@id;", conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@columns", map.Columns);
            cmd.Parameters.AddWithValue("@rows", map.Rows);
            cmd.Parameters.AddWithValue("@name", (object?)map.Name ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@description", (object?)map.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@createddate", map.CreatedDate);
            cmd.Parameters.AddWithValue("@modifieddate", map.ModifiedDate);
            cmd.Parameters.AddWithValue("@issquare", map.issquare);

            cmd.ExecuteNonQuery();
            return map;
        }


        public bool DeleteMap(int id)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM public.map WHERE id=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            int affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }
    }
}

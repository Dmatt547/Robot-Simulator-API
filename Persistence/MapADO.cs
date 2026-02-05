using Npgsql;
using RobotControllerAPI.Models;
using System.Collections.Generic;

namespace robot_controller_api.Persistence
{
    public class MapADO : IMapDataAccess
    {
        private const string CONNECTION_STRING = "Host=localhost;Username=postgres;Password=#4Password;Database=sit331";

        public List<Map> GetMaps()
        {
            var maps = new List<Map>();
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT * FROM map", conn);
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                var map = new Map
                {
                    Id = (int)dr["id"],
                    Name = dr["name"] as string,
                    Rows = (int)dr["rows"],
                    Columns = (int)dr["columns"],
                };

                maps.Add(map);
            }


            return maps;
        }

        public Map AddMap(Map map)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"INSERT INTO map (name, rows, columns, description, createddate, modifieddate, issquare) 
                VALUES (@name, @rows, @columns, @description, @createddate, @modifieddate, @issquare) RETURNING id;", conn);
            cmd.Parameters.AddWithValue("@name", map.Name ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@rows", map.Rows);
            cmd.Parameters.AddWithValue("@columns", map.Columns);
            cmd.Parameters.AddWithValue("@description", map.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@createddate", map.CreatedDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@modifieddate", map.ModifiedDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@issquare", map.issquare);

            map.Id = (int)cmd.ExecuteScalar();
            return map;
        }

        public Map UpdateMap(int id, Map map)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"UPDATE map SET columns=@columns, rows=@rows, name=@name, description=@description, createddate=@createddate, modifieddate=@modifieddate WHERE id=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@columns", map.Columns);
            cmd.Parameters.AddWithValue("@rows", map.Rows);
            cmd.Parameters.AddWithValue("@name", (object?)map.Name ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@description", (object?)map.Description ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@createddate", map.CreatedDate);
            cmd.Parameters.AddWithValue("@modifieddate", map.ModifiedDate);
            cmd.ExecuteNonQuery();
            return map;
        }

        public bool DeleteMap(int id)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM map WHERE id=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            int affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }
    }
}

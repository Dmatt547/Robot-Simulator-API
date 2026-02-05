using Npgsql;
using RobotControllerAPI.Models;
using System.Collections.Generic;
using System.Linq;

namespace robot_controller_api.Persistence
{
    public class RobotCommandRepository : IRobotCommandDataAccess, IRepository
    {
        private const string CONNECTION_STRING = "Host=localhost;Username=postgres;Password=#4Password;Database=sit331";
        private IRepository _repo => this;

        public List<RobotCommand> GetRobotCommands()
        {
            return _repo.ExecuteReader<RobotCommand>("SELECT * FROM public.robotcommand");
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

        public RobotCommand AddRobotCommand(RobotCommand command)
        {

            command.CreatedDate = DateTime.UtcNow;
            command.ModifiedDate = DateTime.UtcNow;

            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"INSERT INTO public.robotcommand (name, description, ismovecommand, createddate, modifieddate) VALUES (@name, @description, @ismovecommand, @createddate, @modifieddate) RETURNING id;", conn);
            cmd.Parameters.AddWithValue("@name", (object?)command.Name ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@description", (object?)command.Description ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@ismovecommand", command.IsMoveCommand);
            cmd.Parameters.AddWithValue("@createddate", command.CreatedDate);
            cmd.Parameters.AddWithValue("@modifieddate", command.ModifiedDate);
            command.Id = (int)cmd.ExecuteScalar();
            return command;
        }

        public RobotCommand UpdateRobotCommand(int id, RobotCommand command)
        {
            var existingCommand = GetRobotCommands().FirstOrDefault(c => c.Id == id);
            if (existingCommand == null) return null;

            command.CreatedDate = existingCommand.CreatedDate; // Keep original created date
            command.ModifiedDate = DateTime.UtcNow; // Update modified date
            

            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"UPDATE public.robotcommand SET name=@name, description=@description, ismovecommand=@ismovecommand, createddate=@createddate, modifieddate=@modifieddate WHERE id=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", (object?)command.Name ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@description", (object?)command.Description ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@ismovecommand", command.IsMoveCommand);
            cmd.Parameters.AddWithValue("@createddate", command.CreatedDate);
            cmd.Parameters.AddWithValue("@modifieddate", command.ModifiedDate);
            cmd.ExecuteNonQuery();
            return command;
        }

        public bool DeleteRobotCommand(int id)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM public.robotcommand WHERE id=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            int affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }
    }
}

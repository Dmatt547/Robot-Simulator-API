using Npgsql;
using RobotControllerAPI.Models; 
using System;
using System.Collections.Generic;

namespace robot_controller_api.Persistence
{
    public class RobotCommandADO : IRobotCommandDataAccess
    {
        private const string CONNECTION_STRING = "Host=localhost;Username=postgres;Password=#4Password;Database=sit331";

        public List<RobotCommand> GetRobotCommands()
        {
            var robotCommands = new List<RobotCommand>();
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT * FROM robotcommand", conn);
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                var command = new RobotCommand(
                    dr.GetInt32(0),                            
                    dr.GetString(1),                           
                    dr.GetBoolean(3),                          
                    dr.GetDateTime(4),                         
                    dr.GetDateTime(5),                         
                    dr.IsDBNull(2) ? null : dr.GetString(2)    
                );

                robotCommands.Add(command);
            }

            return robotCommands;
        }

        public RobotCommand AddRobotCommand(RobotCommand command)
        {
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"INSERT INTO robotcommand (name, description, ismovecommand, createddate, modifieddate) VALUES (@name, @description, @ismovecommand, @createddate, @modifieddate) RETURNING id;", conn);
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
            using var conn = new NpgsqlConnection(CONNECTION_STRING);
            conn.Open();
            using var cmd = new NpgsqlCommand(@"UPDATE robotcommand SET name=@name, description=@description, ismovecommand=@ismovecommand, createddate=@createddate, modifieddate=@modifieddate WHERE id=@id;", conn);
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
            using var cmd = new NpgsqlCommand("DELETE FROM robotcommand WHERE id=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            int affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }
    }
}

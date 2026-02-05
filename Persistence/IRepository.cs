using Npgsql;
using System.Collections.Generic;

namespace robot_controller_api.Persistence
{
    public interface IRepository
    {
        List<T> ExecuteReader<T>(string sqlCommand, NpgsqlParameter[] dbParams = null) where T : class, new();
    }
}

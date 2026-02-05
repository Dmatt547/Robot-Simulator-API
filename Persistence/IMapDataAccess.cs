using System.Collections.Generic;
using RobotControllerAPI.Models;

namespace robot_controller_api.Persistence
{
    public interface IMapDataAccess
    {
        List<Map> GetMaps(); // Adjust this based on your method names
        Map AddMap(Map map);
        Map UpdateMap(int id, Map map);
        bool DeleteMap(int id);
        // Add any other Map-related methods here
    }
}

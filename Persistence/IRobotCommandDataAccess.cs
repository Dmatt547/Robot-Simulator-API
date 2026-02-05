using System.Collections.Generic;
using RobotControllerAPI.Models;

namespace robot_controller_api.Persistence
{
    public interface IRobotCommandDataAccess
    {
        List<RobotCommand> GetRobotCommands();
        RobotCommand AddRobotCommand(RobotCommand command);
        RobotCommand UpdateRobotCommand(int id, RobotCommand command);
        bool DeleteRobotCommand(int id);
        // Add more method signatures if needed later
    }
}

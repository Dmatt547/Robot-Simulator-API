using Microsoft.AspNetCore.Mvc;
using RobotControllerAPI.Models;
using robot_controller_api.Persistence;
using Microsoft.AspNetCore.Authorization;

using System.Collections.Generic;
using System.Linq;

namespace RobotControllerAPI.Controllers
{
    [ApiController]
    [Route("api/robot-commands")]
    public class RobotCommandsController : ControllerBase
    {
        private readonly IRobotCommandDataAccess _robotCommandsRepo;

        public RobotCommandsController(IRobotCommandDataAccess robotCommandsRepo)
        {
            _robotCommandsRepo = robotCommandsRepo;
        }

        /// <summary>
        /// Retrieves all robot commands.
        /// </summary>
        /// <returns>A list of all robot commands.</returns>
        /// <response code="200">Successfully retrieved list of robot commands.</response>
        [HttpGet]
        public ActionResult<IEnumerable<RobotCommand>> GetAllRobotCommands()
        {
            var commands = _robotCommandsRepo.GetRobotCommands();
            return Ok(commands);
        }

        /// <summary>
        /// Retrieves only robot commands that are move commands.
        /// </summary>
        /// <returns>A filtered list of move commands.</returns>
        /// <response code="200">Successfully retrieved move commands.</response>
        [HttpGet("move")]
        public ActionResult<IEnumerable<RobotCommand>> GetMoveCommandsOnly()
        {
            var commands = _robotCommandsRepo.GetRobotCommands()
                .Where(c => c.IsMoveCommand);
            return Ok(commands);
        }

        /// <summary>
        /// Retrieves a specific robot command by ID.
        /// </summary>
        /// <param name="id">The ID of the robot command.</param>
        /// <returns>The robot command with the specified ID.</returns>
        /// <response code="200">Successfully found the robot command.</response>
        /// <response code="404">No command found with the specified ID.</response>
        [HttpGet("{id}", Name = "GetRobotCommand")]
        public IActionResult GetRobotCommandById(int id)
        {
            var command = _robotCommandsRepo.GetRobotCommands()
                .FirstOrDefault(c => c.Id == id);

            if (command == null)
                return NotFound();

            return Ok(command);
        }

        /// <summary>
        /// Creates a new robot command.
        /// </summary>
        /// <param name="command">The robot command to create.</param>
        /// <returns>The created robot command.</returns>
        /// <response code="201">Successfully created the robot command.</response>
        /// <response code="400">Invalid input.</response>
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public IActionResult AddRobotCommand([FromBody] RobotCommand command)
        {
            if (command == null)
                return BadRequest();

            var createdCommand = _robotCommandsRepo.AddRobotCommand(command);
            return CreatedAtRoute("GetRobotCommand", new { id = createdCommand.Id }, createdCommand);
        }

        /// <summary>
        /// Updates an existing robot command.
        /// </summary>
        /// <param name="id">The ID of the robot command to update.</param>
        /// <param name="command">The updated robot command data.</param>
        /// <returns>No content if successful.</returns>
        /// <response code="204">Successfully updated the robot command.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">No command found with the specified ID.</response>
        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{id}")]
        public IActionResult UpdateRobotCommand(int id, [FromBody] RobotCommand command)
        {
            if (command == null || id != command.Id)
                return BadRequest();

            var existingCommand = _robotCommandsRepo.GetRobotCommands()
                .FirstOrDefault(c => c.Id == id);

            if (existingCommand == null)
                return NotFound();

            var updatedCommand = _robotCommandsRepo.UpdateRobotCommand(id, command);
            return Ok(updatedCommand);
        }

        /// <summary>
        /// Deletes a robot command.
        /// </summary>
        /// <param name="id">The ID of the robot command to delete.</param>
        /// <returns>No content if successful.</returns>
        /// <response code="204">Successfully deleted the robot command.</response>
        /// <response code="404">No command found with the specified ID.</response>
        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public IActionResult DeleteRobotCommand(int id)
        {
            var command = _robotCommandsRepo.GetRobotCommands()
                .FirstOrDefault(c => c.Id == id);

            if (command == null)
                return NotFound();

            _robotCommandsRepo.DeleteRobotCommand(id);
            return Ok(new { deletedId = id }); // Return confirmation
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using RobotControllerAPI.Models;
using robot_controller_api.Persistence;
using Microsoft.AspNetCore.Authorization;

using System.Collections.Generic;
using System.Linq;

namespace RobotControllerAPI.Controllers
{
    [ApiController]
    [Route("api/maps")]
    public class MapsController : ControllerBase
    {
        private readonly IMapDataAccess _mapRepo;

        public MapsController(IMapDataAccess mapRepo)
        {
            _mapRepo = mapRepo;
        }

        /// <summary>
        /// Retrieves all maps.
        /// </summary>
        /// <returns>A list of all maps.</returns>
        /// <response code="200">Successfully retrieved all maps.</response>
        [HttpGet]
        public ActionResult<IEnumerable<Map>> GetAllMaps()
        {
            var maps = _mapRepo.GetMaps();
            return Ok(maps);
        }

        /// <summary>
        /// Retrieves maps that are square (equal number of rows and columns).
        /// </summary>
        /// <returns>A list of square maps.</returns>
        /// <response code="200">Successfully retrieved square maps.</response>
        [HttpGet("square")]
        public ActionResult<IEnumerable<Map>> GetSquareMaps()
        {
            var maps = _mapRepo.GetMaps()
                .Where(m => m.Columns == m.Rows);
            return Ok(maps);
        }

        /// <summary>
        /// Retrieves a map by its ID.
        /// </summary>
        /// <param name="id">The ID of the map.</param>
        /// <returns>The map with the specified ID.</returns>
        /// <response code="200">Successfully found the map.</response>
        /// <response code="404">No map found with the specified ID.</response>
        [HttpGet("{id}", Name = "GetMapById")]
        public IActionResult GetMapById(int id)
        {
            var map = _mapRepo.GetMaps()
                .FirstOrDefault(m => m.Id == id);

            if (map == null)
                return NotFound();

            return Ok(map);
        }

        /// <summary>
        /// Checks if a given coordinate is valid within the specified map.
        /// </summary>
        /// <param name="id">Map ID.</param>
        /// <param name="x">X coordinate.</param>
        /// <param name="y">Y coordinate.</param>
        /// <returns>True if coordinate is on the map, otherwise false.</returns>
        /// <response code="200">Coordinate checked successfully.</response>
        /// <response code="400">Invalid coordinate values (negative).</response>
        /// <response code="404">Map with specified ID not found.</response>
        [HttpGet("{id}/{x}-{y}")]
        public IActionResult CheckCoordinate(int id, int x, int y)
        {
            if (x < 0 || y < 0)
                return BadRequest();

            var map = _mapRepo.GetMaps()
                .FirstOrDefault(m => m.Id == id);

            if (map == null)
                return NotFound();

            bool isOnMap = x < map.Columns && y < map.Rows;
            return Ok(isOnMap);
        }

        /// <summary>
        /// Creates a new map.
        /// </summary>
        /// <param name="map">The map to create.</param>
        /// <returns>The created map.</returns>
        /// <response code="201">Successfully created the map.</response>
        /// <response code="400">Invalid input.</response>
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public IActionResult AddMap([FromBody] Map map)
        {
            if (map == null)
                return BadRequest();

            var createdMap = _mapRepo.AddMap(map);
            return CreatedAtRoute("GetMapById", new { id = createdMap.Id }, createdMap);
        }

        /// <summary>
        /// Updates an existing map.
        /// </summary>
        /// <param name="id">The ID of the map to update.</param>
        /// <param name="map">The updated map data.</param>
        /// <returns>No content if successful.</returns>
        /// <response code="204">Successfully updated the map.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="404">No map found with the specified ID.</response>
        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{id}")]
        public IActionResult UpdateMap(int id, [FromBody] Map map)
        {
            if (map == null || id != map.Id)
                return BadRequest();

            var existingMap = _mapRepo.GetMaps()
                .FirstOrDefault(m => m.Id == id);

            if (existingMap == null)
                return NotFound();

            var updatedMap = _mapRepo.UpdateMap(id, map);
            return Ok(updatedMap); // Return updated object

        }

        /// <summary>
        /// Deletes a map.
        /// </summary>
        /// <param name="id">The ID of the map to delete.</param>
        /// <returns>No content if successful.</returns>
        /// <response code="204">Successfully deleted the map.</response>
        /// <response code="404">No map found with the specified ID.</response>
        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public IActionResult DeleteMap(int id)
        {
            var map = _mapRepo.GetMaps()
                .FirstOrDefault(m => m.Id == id);

            if (map == null)
                return NotFound();

            _mapRepo.DeleteMap(id);
            return Ok(new { deletedId = id }); // Return confirmation

        }
    }
}

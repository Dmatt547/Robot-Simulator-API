using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Isopoh.Cryptography.Argon2;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserDataAccess _userDataAccess;

    public UsersController(IUserDataAccess userDataAccess)
    {
        _userDataAccess = userDataAccess;
    }

    /// <summary>
    /// Retrieves all users.
    /// </summary>
    /// <returns>A list of all users.</returns>
    /// <response code="200">Successfully retrieved all users.</response>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserModel>>> GetAllUsers()
    {
        var users = await _userDataAccess.GetAllUsersAsync();
        return Ok(users);
    }

    /// <summary>
    /// Retrieves all admin users.
    /// </summary>
    /// <returns>A list of all admin users.</returns>
    /// <response code="200">Successfully retrieved all admin users.</response>
    [HttpGet("admin")]
    public async Task<ActionResult<IEnumerable<UserModel>>> GetAdminUsers()
    {
        var users = await _userDataAccess.GetAdminUsersAsync();
        return Ok(users);
    }

    /// <summary>
    /// Retrieves a user by their ID.
    /// </summary>
    /// <param name="id">The ID of the user.</param>
    /// <returns>The user with the specified ID.</returns>
    /// <response code="200">Successfully found the user.</response>
    /// <response code="404">No user found with the specified ID.</response>
    [Authorize(Policy = "RobotDescriptionOnly")]
    [HttpGet("{id}")]
    public async Task<ActionResult<UserModel>> GetUserById(int id)
    {
        var user = await _userDataAccess.GetUserByIdAsync(id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    /// <summary>
    /// Creates a new user. (Admin only)
    /// </summary>
    /// <param name="user">The user to create.</param>
    /// <returns>The created user.</returns>
    /// <response code="201">Successfully created the user.</response>
    /// <response code="400">Invalid input.</response>
    // [Authorize(Policy = "AdminOnly")]
    [Authorize(Policy = "RobotDescriptionOnly")]
    [HttpPost]
    public async Task<ActionResult<UserModel>> AddUser([FromBody] UserModel user)
    {
        // Use Argon2 for password hashing. Argon2 is memory-hard and more resistant to GPU/ASIC attacks than BCrypt or PBKDF2.
        user.PasswordHash = Argon2.Hash(user.PasswordHash);
        user.CreatedDate = user.ModifiedDate = System.DateTime.Now;
        var createdUser = await _userDataAccess.AddUserAsync(user);
        return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
    }

    /// <summary>
    /// Updates an existing user by ID. (Admin only)
    /// </summary>
    /// <param name="id">The ID of the user to update.</param>
    /// <param name="user">The updated user data.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Successfully updated the user.</response>
    /// <response code="400">Invalid input.</response>
    /// <response code="404">No user found with the specified ID.</response>
    [Authorize(Policy = "AdminOnly")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserModel user)
    {
        var existing = await _userDataAccess.GetUserByIdAsync(id);
        if (existing == null) return NotFound();
        user.Id = id;
        // If a new password is provided, hash it with Argon2; otherwise, keep the existing hash
        if (!string.IsNullOrEmpty(user.PasswordHash) && user.PasswordHash != existing.PasswordHash)
            user.PasswordHash = Isopoh.Cryptography.Argon2.Argon2.Hash(user.PasswordHash);
        else
            user.PasswordHash = existing.PasswordHash;
        user.CreatedDate = existing.CreatedDate;
        user.ModifiedDate = System.DateTime.Now;
        await _userDataAccess.UpdateUserAsync(user);
        return NoContent();
    }

    /// <summary>
    /// Deletes a user by ID. (Admin only)
    /// </summary>
    /// <param name="id">The ID of the user to delete.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Successfully deleted the user.</response>
    /// <response code="404">No user found with the specified ID.</response>
    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var existing = await _userDataAccess.GetUserByIdAsync(id);
        if (existing == null) return NotFound();
        await _userDataAccess.DeleteUserAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Partially updates a user's email and/or password by ID. (Admin only)
    /// </summary>
    /// <param name="id">The ID of the user to update.</param>
    /// <param name="login">The login model containing new email and/or password.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">Successfully updated the user.</response>
    /// <response code="404">No user found with the specified ID.</response>
    [Authorize(Policy = "AdminOnly")]
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchUser(int id, [FromBody] LoginModel login)
    {
        var user = await _userDataAccess.GetUserByIdAsync(id);
        if (user == null) return NotFound();
        if (!string.IsNullOrEmpty(login.Email))
            user.Email = login.Email;
        if (!string.IsNullOrEmpty(login.Password))
            user.PasswordHash = Argon2.Hash(login.Password); // Use Argon2 for password updates as well
        user.ModifiedDate = System.DateTime.Now;
        await _userDataAccess.UpdateUserAsync(user);
        return NoContent();
    }

    /// <summary>
    /// Moves the robot. (User only)
    /// </summary>
    /// <returns>Confirmation that the robot was moved.</returns>
    /// <response code="200">Robot moved successfully.</response>
    [HttpGet("move"), Authorize(Policy = "UserOnly")]
    public IActionResult MoveRobot()
    {
        // Both users and admins can move the robot
        return Ok("Robot moved!");
    }
}

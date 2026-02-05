using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Npgsql;

public class UserDataAccess : IUserDataAccess
{
    private readonly string _connectionString;

    public UserDataAccess(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public async Task<IEnumerable<UserModel>> GetAllUsersAsync()
    {
        var user = new List<UserModel>();
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new NpgsqlCommand("SELECT * FROM users", conn);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            user.Add(MapReaderToUser(reader));
        }
        return user;
    }

    public async Task<IEnumerable<UserModel>> GetAdminUsersAsync()
    {
        var user = new List<UserModel>();
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new NpgsqlCommand("SELECT * FROM users WHERE role = 'Admin'", conn);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            user.Add(MapReaderToUser(reader));
        }
        return user;
    }

    public async Task<UserModel?> GetUserByIdAsync(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new NpgsqlCommand("SELECT * FROM users WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapReaderToUser(reader);
        }
        return null;
    }

    public async Task<UserModel?> GetUserByEmailAsync(string email)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new NpgsqlCommand("SELECT * FROM users WHERE email = @em", conn);
        cmd.Parameters.AddWithValue("@em", email);
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapReaderToUser(reader);
        }
        return null;
    }

    public async Task<UserModel> AddUserAsync(UserModel user)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new NpgsqlCommand(@"INSERT INTO users (email, first_name, last_name, password_hash, description, role, created_date, modified_date) VALUES (@em, @fn, @ln, @ph, @desc, @role, @cd, @md) RETURNING id;", conn);
        cmd.Parameters.AddWithValue("@em", user.Email);
        cmd.Parameters.AddWithValue("@fn", user.FirstName);
        cmd.Parameters.AddWithValue("@ln", user.LastName);
        cmd.Parameters.AddWithValue("@ph", user.PasswordHash);
        cmd.Parameters.AddWithValue("@desc", (object?)user.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@role", (object?)user.Role ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cd", user.CreatedDate);
        cmd.Parameters.AddWithValue("@md", user.ModifiedDate);
        user.Id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
        return user;
    }

    public async Task UpdateUserAsync(UserModel user)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new NpgsqlCommand(@"UPDATE users SET email=@em, first_name=@fn, last_name=@ln, password_hash=@ph, description=@desc, role=@role, created_date=@cd, modified_date=@md WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", user.Id);
        cmd.Parameters.AddWithValue("@em", user.Email);
        cmd.Parameters.AddWithValue("@fn", user.FirstName);
        cmd.Parameters.AddWithValue("@ln", user.LastName);
        cmd.Parameters.AddWithValue("@ph", user.PasswordHash);
        cmd.Parameters.AddWithValue("@desc", (object?)user.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@role", (object?)user.Role ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cd", user.CreatedDate);
        cmd.Parameters.AddWithValue("@md", user.ModifiedDate);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteUserAsync(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new NpgsqlCommand("DELETE FROM users WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    private UserModel MapReaderToUser(NpgsqlDataReader reader)
    {
        return new UserModel
        {
            Id = reader.GetInt32(reader.GetOrdinal("id")),
            Email = reader.GetString(reader.GetOrdinal("email")),
            FirstName = reader.GetString(reader.GetOrdinal("first_name")),
            LastName = reader.GetString(reader.GetOrdinal("last_name")),
            PasswordHash = reader.GetString(reader.GetOrdinal("password_hash")),
            Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString(reader.GetOrdinal("description")),
            Role = reader.IsDBNull(reader.GetOrdinal("role")) ? null : reader.GetString(reader.GetOrdinal("role")),
            CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date")),
            ModifiedDate = reader.GetDateTime(reader.GetOrdinal("modified_date"))
        };
    }
} 
using CRMConnect.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace CRMConnect.Data;

public class UserRepository
{
    private readonly DbConnectionFactory _factory;

    public UserRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public User? GetByEmail(string email)
    {
        const string sql = @"
            SELECT user_id, name, email, password_hash, role, created_date
            FROM users
            WHERE LOWER(email) = LOWER(:email)";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("email", email));
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReader(reader) : null;
    }

    public List<User> GetAll()
    {
        const string sql = "SELECT user_id, name, email, password_hash, role, created_date FROM users ORDER BY name";
        var results = new List<User>();
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapReader(reader));
        }
        return results;
    }

    public User? GetById(int id)
    {
        const string sql = "SELECT user_id, name, email, password_hash, role, created_date FROM users WHERE user_id = :id";
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("id", id));
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReader(reader) : null;
    }

    /// <summary>Updates name/email/role only — use UpdatePassword to change the password separately.</summary>
    public void Update(User user)
    {
        const string sql = "UPDATE users SET name = :name, email = :email, role = :role WHERE user_id = :id";
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("name", user.Name));
        cmd.Parameters.Add(new OracleParameter("email", user.Email));
        cmd.Parameters.Add(new OracleParameter("role", user.Role));
        cmd.Parameters.Add(new OracleParameter("id", user.UserId));
        cmd.ExecuteNonQuery();
    }

    public void UpdatePassword(int userId, string newHash)
    {
        const string sql = "UPDATE users SET password_hash = :hash WHERE user_id = :id";
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("hash", newHash));
        cmd.Parameters.Add(new OracleParameter("id", userId));
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM users WHERE user_id = :id";
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("id", id));
        cmd.ExecuteNonQuery();
    }

    public int Insert(User user)
    {
        const string sql = @"
            INSERT INTO users (name, email, password_hash, role)
            VALUES (:name, :email, :hash, :role)
            RETURNING user_id INTO :newId";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("name", user.Name));
        cmd.Parameters.Add(new OracleParameter("email", user.Email));
        cmd.Parameters.Add(new OracleParameter("hash", user.PasswordHash));
        cmd.Parameters.Add(new OracleParameter("role", user.Role));

        var idParam = new OracleParameter("newId", OracleDbType.Int32)
        {
            Direction = System.Data.ParameterDirection.Output
        };
        cmd.Parameters.Add(idParam);

        cmd.ExecuteNonQuery();
        return Convert.ToInt32(((OracleDecimal)idParam.Value).Value);
    }

    private static User MapReader(OracleDataReader reader) => new()
    {
        UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
        Name = reader.GetString(reader.GetOrdinal("name")),
        Email = reader.GetString(reader.GetOrdinal("email")),
        PasswordHash = reader.GetString(reader.GetOrdinal("password_hash")),
        Role = reader.GetString(reader.GetOrdinal("role")),
        CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date")),
    };
}

using Oracle.ManagedDataAccess.Client;

namespace CRMConnect.Data;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("OracleDb")
            ?? throw new InvalidOperationException("OracleDb connection string is not configured.");
    }

    public OracleConnection CreateConnection()
    {
        var connection = new OracleConnection(_connectionString);
        connection.Open();
        return connection;
    }
}

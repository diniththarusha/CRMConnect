using CRMConnect.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace CRMConnect.Data;

public class CommunicationLogRepository
{
    private readonly DbConnectionFactory _factory;

    public CommunicationLogRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public List<CommunicationLog> GetAll()
    {
        const string sql = @"
            SELECT l.log_id, l.customer_id, c.name AS customer_name, l.rep_id, u.name AS rep_name,
                   l.log_type, l.summary, l.log_date
            FROM communication_log l
            JOIN customers c ON c.customer_id = l.customer_id
            JOIN users u ON u.user_id = l.rep_id
            ORDER BY l.log_date DESC";

        var results = new List<CommunicationLog>();
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) results.Add(MapReader(reader));
        return results;
    }

    public List<CommunicationLog> GetByCustomerId(int customerId)
    {
        const string sql = @"
            SELECT l.log_id, l.customer_id, c.name AS customer_name, l.rep_id, u.name AS rep_name,
                   l.log_type, l.summary, l.log_date
            FROM communication_log l
            JOIN customers c ON c.customer_id = l.customer_id
            JOIN users u ON u.user_id = l.rep_id
            WHERE l.customer_id = :customerId
            ORDER BY l.log_date DESC";

        var results = new List<CommunicationLog>();
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("customerId", customerId));
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) results.Add(MapReader(reader));
        return results;
    }

    public int Insert(CommunicationLog log)
    {
        const string sql = @"
            INSERT INTO communication_log (customer_id, rep_id, log_type, summary)
            VALUES (:customerId, :repId, :logType, :summary)
            RETURNING log_id INTO :newId";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("customerId", log.CustomerId));
        cmd.Parameters.Add(new OracleParameter("repId", log.RepId));
        cmd.Parameters.Add(new OracleParameter("logType", log.LogType));
        cmd.Parameters.Add(new OracleParameter("summary", log.Summary));

        var idParam = new OracleParameter("newId", OracleDbType.Int32) { Direction = System.Data.ParameterDirection.Output };
        cmd.Parameters.Add(idParam);

        cmd.ExecuteNonQuery();
        return Convert.ToInt32(((OracleDecimal)idParam.Value).Value);
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM communication_log WHERE log_id = :id";
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("id", id));
        cmd.ExecuteNonQuery();
    }

    private static CommunicationLog MapReader(OracleDataReader reader) => new()
    {
        LogId = reader.GetInt32(reader.GetOrdinal("log_id")),
        CustomerId = reader.GetInt32(reader.GetOrdinal("customer_id")),
        CustomerName = reader.GetString(reader.GetOrdinal("customer_name")),
        RepId = reader.GetInt32(reader.GetOrdinal("rep_id")),
        RepName = reader.GetString(reader.GetOrdinal("rep_name")),
        LogType = reader.GetString(reader.GetOrdinal("log_type")),
        Summary = reader.GetString(reader.GetOrdinal("summary")),
        LogDate = reader.GetDateTime(reader.GetOrdinal("log_date")),
    };
}

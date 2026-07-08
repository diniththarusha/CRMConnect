using CRMConnect.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace CRMConnect.Data;

public class SalesActivityRepository
{
    private readonly DbConnectionFactory _factory;

    public SalesActivityRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public List<SalesActivity> GetAll()
    {
        const string sql = @"
            SELECT a.activity_id, a.customer_id, c.name AS customer_name, a.rep_id, u.name AS rep_name,
                   a.stage, a.activity_value, a.activity_date, a.notes
            FROM sales_activities a
            JOIN customers c ON c.customer_id = a.customer_id
            JOIN users u ON u.user_id = a.rep_id
            ORDER BY a.activity_date DESC";

        var results = new List<SalesActivity>();
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) results.Add(MapReader(reader));
        return results;
    }

    public List<SalesActivity> GetByCustomerId(int customerId)
    {
        const string sql = @"
            SELECT a.activity_id, a.customer_id, c.name AS customer_name, a.rep_id, u.name AS rep_name,
                   a.stage, a.activity_value, a.activity_date, a.notes
            FROM sales_activities a
            JOIN customers c ON c.customer_id = a.customer_id
            JOIN users u ON u.user_id = a.rep_id
            WHERE a.customer_id = :customerId
            ORDER BY a.activity_date DESC";

        var results = new List<SalesActivity>();
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("customerId", customerId));
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) results.Add(MapReader(reader));
        return results;
    }

    public SalesActivity? GetById(int id)
    {
        const string sql = @"
            SELECT a.activity_id, a.customer_id, c.name AS customer_name, a.rep_id, u.name AS rep_name,
                   a.stage, a.activity_value, a.activity_date, a.notes
            FROM sales_activities a
            JOIN customers c ON c.customer_id = a.customer_id
            JOIN users u ON u.user_id = a.rep_id
            WHERE a.activity_id = :id";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("id", id));
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReader(reader) : null;
    }

    public int Insert(SalesActivity activity)
    {
        const string sql = @"
            INSERT INTO sales_activities (customer_id, rep_id, stage, activity_value, notes)
            VALUES (:customerId, :repId, :stage, :value, :notes)
            RETURNING activity_id INTO :newId";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("customerId", activity.CustomerId));
        cmd.Parameters.Add(new OracleParameter("repId", activity.RepId));
        cmd.Parameters.Add(new OracleParameter("stage", activity.Stage));
        cmd.Parameters.Add(new OracleParameter("value", DbValue.Of(activity.ActivityValue)));
        cmd.Parameters.Add(new OracleParameter("notes", DbValue.Of(activity.Notes)));

        var idParam = new OracleParameter("newId", OracleDbType.Int32) { Direction = System.Data.ParameterDirection.Output };
        cmd.Parameters.Add(idParam);

        cmd.ExecuteNonQuery();
        return Convert.ToInt32(((OracleDecimal)idParam.Value).Value);
    }

    public void Update(SalesActivity activity)
    {
        const string sql = @"
            UPDATE sales_activities
            SET customer_id = :customerId, rep_id = :repId, stage = :stage,
                activity_value = :value, notes = :notes
            WHERE activity_id = :id";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("customerId", activity.CustomerId));
        cmd.Parameters.Add(new OracleParameter("repId", activity.RepId));
        cmd.Parameters.Add(new OracleParameter("stage", activity.Stage));
        cmd.Parameters.Add(new OracleParameter("value", DbValue.Of(activity.ActivityValue)));
        cmd.Parameters.Add(new OracleParameter("notes", DbValue.Of(activity.Notes)));
        cmd.Parameters.Add(new OracleParameter("id", activity.ActivityId));
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM sales_activities WHERE activity_id = :id";
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("id", id));
        cmd.ExecuteNonQuery();
    }

    private static SalesActivity MapReader(OracleDataReader reader) => new()
    {
        ActivityId = reader.GetInt32(reader.GetOrdinal("activity_id")),
        CustomerId = reader.GetInt32(reader.GetOrdinal("customer_id")),
        CustomerName = reader.GetString(reader.GetOrdinal("customer_name")),
        RepId = reader.GetInt32(reader.GetOrdinal("rep_id")),
        RepName = reader.GetString(reader.GetOrdinal("rep_name")),
        Stage = reader.GetString(reader.GetOrdinal("stage")),
        ActivityValue = reader.IsDBNull(reader.GetOrdinal("activity_value")) ? null : reader.GetDecimal(reader.GetOrdinal("activity_value")),
        ActivityDate = reader.GetDateTime(reader.GetOrdinal("activity_date")),
        Notes = reader.IsDBNull(reader.GetOrdinal("notes")) ? null : reader.GetString(reader.GetOrdinal("notes")),
    };
}

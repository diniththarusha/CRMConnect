using CRMConnect.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace CRMConnect.Data;

public class TaskRepository
{
    private readonly DbConnectionFactory _factory;

    public TaskRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public List<TaskItem> GetAll()
    {
        const string sql = @"
            SELECT t.task_id, t.title, t.description, t.assigned_to, u.name AS assigned_to_name,
                   t.customer_id, c.name AS customer_name, t.due_date, t.status, t.priority
            FROM tasks t
            JOIN users u ON u.user_id = t.assigned_to
            LEFT JOIN customers c ON c.customer_id = t.customer_id
            ORDER BY t.due_date ASC";

        var results = new List<TaskItem>();
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) results.Add(MapReader(reader));
        return results;
    }

    public TaskItem? GetById(int id)
    {
        const string sql = @"
            SELECT t.task_id, t.title, t.description, t.assigned_to, u.name AS assigned_to_name,
                   t.customer_id, c.name AS customer_name, t.due_date, t.status, t.priority
            FROM tasks t
            JOIN users u ON u.user_id = t.assigned_to
            LEFT JOIN customers c ON c.customer_id = t.customer_id
            WHERE t.task_id = :id";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("id", id));
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReader(reader) : null;
    }

    public int Insert(TaskItem task)
    {
        const string sql = @"
            INSERT INTO tasks (title, description, assigned_to, customer_id, due_date, status, priority)
            VALUES (:title, :description, :assignedTo, :customerId, :dueDate, :status, :priority)
            RETURNING task_id INTO :newId";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("title", task.Title));
        cmd.Parameters.Add(new OracleParameter("description", DbValue.Of(task.Description)));
        cmd.Parameters.Add(new OracleParameter("assignedTo", task.AssignedTo));
        cmd.Parameters.Add(new OracleParameter("customerId", DbValue.Of(task.CustomerId)));
        cmd.Parameters.Add(new OracleParameter("dueDate", task.DueDate));
        cmd.Parameters.Add(new OracleParameter("status", task.Status));
        cmd.Parameters.Add(new OracleParameter("priority", task.Priority));

        var idParam = new OracleParameter("newId", OracleDbType.Int32) { Direction = System.Data.ParameterDirection.Output };
        cmd.Parameters.Add(idParam);

        cmd.ExecuteNonQuery();
        return Convert.ToInt32(((OracleDecimal)idParam.Value).Value);
    }

    public void Update(TaskItem task)
    {
        const string sql = @"
            UPDATE tasks
            SET title = :title, description = :description, assigned_to = :assignedTo,
                customer_id = :customerId, due_date = :dueDate, status = :status, priority = :priority
            WHERE task_id = :id";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("title", task.Title));
        cmd.Parameters.Add(new OracleParameter("description", DbValue.Of(task.Description)));
        cmd.Parameters.Add(new OracleParameter("assignedTo", task.AssignedTo));
        cmd.Parameters.Add(new OracleParameter("customerId", DbValue.Of(task.CustomerId)));
        cmd.Parameters.Add(new OracleParameter("dueDate", task.DueDate));
        cmd.Parameters.Add(new OracleParameter("status", task.Status));
        cmd.Parameters.Add(new OracleParameter("priority", task.Priority));
        cmd.Parameters.Add(new OracleParameter("id", task.TaskId));
        cmd.ExecuteNonQuery();
    }

    public void UpdateStatus(int id, string status)
    {
        const string sql = "UPDATE tasks SET status = :status WHERE task_id = :id";
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("status", status));
        cmd.Parameters.Add(new OracleParameter("id", id));
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM tasks WHERE task_id = :id";
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("id", id));
        cmd.ExecuteNonQuery();
    }

    private static TaskItem MapReader(OracleDataReader reader) => new()
    {
        TaskId = reader.GetInt32(reader.GetOrdinal("task_id")),
        Title = reader.GetString(reader.GetOrdinal("title")),
        Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString(reader.GetOrdinal("description")),
        AssignedTo = reader.GetInt32(reader.GetOrdinal("assigned_to")),
        AssignedToName = reader.GetString(reader.GetOrdinal("assigned_to_name")),
        CustomerId = reader.IsDBNull(reader.GetOrdinal("customer_id")) ? null : reader.GetInt32(reader.GetOrdinal("customer_id")),
        CustomerName = reader.IsDBNull(reader.GetOrdinal("customer_name")) ? null : reader.GetString(reader.GetOrdinal("customer_name")),
        DueDate = reader.GetDateTime(reader.GetOrdinal("due_date")),
        Status = reader.GetString(reader.GetOrdinal("status")),
        Priority = reader.GetString(reader.GetOrdinal("priority")),
    };
}

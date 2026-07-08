using CRMConnect.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace CRMConnect.Data;

public class CustomerRepository
{
    private readonly DbConnectionFactory _factory;

    public CustomerRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public List<Customer> GetAll()
    {
        const string sql = @"
            SELECT c.customer_id, c.name, c.email, c.phone, c.company, c.address,
                   c.assigned_rep_id, u.name AS rep_name, c.created_date
            FROM customers c
            LEFT JOIN users u ON u.user_id = c.assigned_rep_id
            ORDER BY c.name";

        var results = new List<Customer>();
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapReader(reader));
        }
        return results;
    }

    public Customer? GetById(int id)
    {
        const string sql = @"
            SELECT c.customer_id, c.name, c.email, c.phone, c.company, c.address,
                   c.assigned_rep_id, u.name AS rep_name, c.created_date
            FROM customers c
            LEFT JOIN users u ON u.user_id = c.assigned_rep_id
            WHERE c.customer_id = :id";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("id", id));
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReader(reader) : null;
    }

    public int Insert(Customer customer)
    {
        const string sql = @"
            INSERT INTO customers (name, email, phone, company, address, assigned_rep_id)
            VALUES (:name, :email, :phone, :company, :address, :repId)
            RETURNING customer_id INTO :newId";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("name", customer.Name));
        cmd.Parameters.Add(new OracleParameter("email", DbValue.Of(customer.Email)));
        cmd.Parameters.Add(new OracleParameter("phone", DbValue.Of(customer.Phone)));
        cmd.Parameters.Add(new OracleParameter("company", DbValue.Of(customer.Company)));
        cmd.Parameters.Add(new OracleParameter("address", DbValue.Of(customer.Address)));
        cmd.Parameters.Add(new OracleParameter("repId", DbValue.Of(customer.AssignedRepId)));

        var idParam = new OracleParameter("newId", OracleDbType.Int32)
        {
            Direction = System.Data.ParameterDirection.Output
        };
        cmd.Parameters.Add(idParam);

        cmd.ExecuteNonQuery();
        return Convert.ToInt32(((OracleDecimal)idParam.Value).Value);
    }

    public void Update(Customer customer)
    {
        const string sql = @"
            UPDATE customers
            SET name = :name, email = :email, phone = :phone,
                company = :company, address = :address, assigned_rep_id = :repId
            WHERE customer_id = :id";

        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("name", customer.Name));
        cmd.Parameters.Add(new OracleParameter("email", DbValue.Of(customer.Email)));
        cmd.Parameters.Add(new OracleParameter("phone", DbValue.Of(customer.Phone)));
        cmd.Parameters.Add(new OracleParameter("company", DbValue.Of(customer.Company)));
        cmd.Parameters.Add(new OracleParameter("address", DbValue.Of(customer.Address)));
        cmd.Parameters.Add(new OracleParameter("repId", DbValue.Of(customer.AssignedRepId)));
        cmd.Parameters.Add(new OracleParameter("id", customer.CustomerId));
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM customers WHERE customer_id = :id";
        using var conn = _factory.CreateConnection();
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("id", id));
        cmd.ExecuteNonQuery();
    }

    private static Customer MapReader(OracleDataReader reader) => new()
    {
        CustomerId = reader.GetInt32(reader.GetOrdinal("customer_id")),
        Name = reader.GetString(reader.GetOrdinal("name")),
        Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString(reader.GetOrdinal("email")),
        Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? null : reader.GetString(reader.GetOrdinal("phone")),
        Company = reader.IsDBNull(reader.GetOrdinal("company")) ? null : reader.GetString(reader.GetOrdinal("company")),
        Address = reader.IsDBNull(reader.GetOrdinal("address")) ? null : reader.GetString(reader.GetOrdinal("address")),
        AssignedRepId = reader.IsDBNull(reader.GetOrdinal("assigned_rep_id")) ? null : reader.GetInt32(reader.GetOrdinal("assigned_rep_id")),
        AssignedRepName = reader.IsDBNull(reader.GetOrdinal("rep_name")) ? null : reader.GetString(reader.GetOrdinal("rep_name")),
        CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date")),
    };
}

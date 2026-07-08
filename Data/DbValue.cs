namespace CRMConnect.Data;

/// <summary>
/// ODP.NET requires DBNull.Value (not a plain C# null) for nullable parameters,
/// or the OracleDbType can't be inferred correctly. Use this for any nullable field.
/// </summary>
public static class DbValue
{
    public static object Of(object? value) => value ?? (object)DBNull.Value;
}

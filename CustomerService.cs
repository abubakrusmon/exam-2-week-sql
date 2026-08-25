using Npgsql;
using System.Data;

public class CustomerService
{
    private readonly string conn2;

    public CustomerService(string connString)
    {
        conn2 = connString;
    }

    public DataSet GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        using var conn = new NpgsqlConnection(conn2);
        using var cmd = new NpgsqlCommand("SELECT * FROM customers WHERE registration_date BETWEEN @start AND @end ORDER BY registration_date",conn);

        cmd.Parameters.AddWithValue("start", startDate);
        cmd.Parameters.AddWithValue("end", endDate);

        var ds = new DataSet();
        using var adapter = new NpgsqlDataAdapter(cmd);
        adapter.Fill(ds, "customers");
        return ds;
    }
}
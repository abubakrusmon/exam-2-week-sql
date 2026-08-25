using Npgsql;
using System.Data;

public class OrderService
{
    private readonly string conn2;

    public OrderService(string connString)
    {
        conn2 = connString;
    }

    public DataSet GetOrdersByCustomer(int customerId)
    {
        string query = @"
            SELECT o.id, o.order_date, p.name AS product_name, o.quantity, o.total_price, o.status
            FROM orders o
            JOIN products p ON o.product_id = p.id
            WHERE o.customer_id = @customerId
            ORDER BY o.order_date";

        using var conn = new NpgsqlConnection(conn2);
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("customerId", customerId);

        var ds = new DataSet();
        using var adapter = new NpgsqlDataAdapter(cmd);
        adapter.Fill(ds, "orders");
        return ds;
    }

    public DataSet GetNewOrdersSortedByDate()
    {
        using var conn = new NpgsqlConnection(conn2);
        using var cmd = new NpgsqlCommand(
            "SELECT * FROM orders WHERE status = @status ORDER BY order_date", conn);
        cmd.Parameters.AddWithValue("status", "новый");

        var ds = new DataSet();
        using var adapter = new NpgsqlDataAdapter(cmd);
        adapter.Fill(ds, "orders");
        return ds;
    }
}
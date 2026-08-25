using Npgsql;
using System.Data;

public class ProductService
{
    private readonly string conn2;

    public ProductService(string connString)
    {
        conn2 = connString;
    }

    public DataSet GetProductsByCategory(string category)
    {
        using var conn = new NpgsqlConnection(conn2);
        using var cmd = new NpgsqlCommand("SELECT * FROM products WHERE category = @category", conn);
        cmd.Parameters.AddWithValue("category", category);

        var ds = new DataSet();
        using var adapter = new NpgsqlDataAdapter(cmd);
        adapter.Fill(ds, "products");
        return ds;
    }

    public DataSet GetUniqueManufacturers()
    {
        using var conn = new NpgsqlConnection(conn2);
        using var cmd = new NpgsqlCommand("SELECT DISTINCT manufacturer FROM products ORDER BY manufacturer", conn);

        var ds = new DataSet();
        using var adapter = new NpgsqlDataAdapter(cmd);
        adapter.Fill(ds, "manufacturers");
        return ds;
    }
}
using System.Data;

var productService = new ProductService(Database.ConnectionString);
var customerService = new CustomerService(Database.ConnectionString);
var orderService = new OrderService(Database.ConnectionString);

bool running = true;

while (running)
{
    Console.WriteLine(@"
===================================
1. Products by category
2. Unique manufacturers
3. Customers registered between dates
4. Orders by customer
5. New orders sorted by date
0. Exit");
    Console.Write("Choice: ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Category: ");
            string cat = Console.ReadLine() ?? "";
            PrintDataSet(productService.GetProductsByCategory(cat));
            break;

        case "2":
            PrintDataSet(productService.GetUniqueManufacturers());
            break;

        case "3":
            Console.Write("Start date (yyyy-MM-dd): ");
            var start = DateTime.Parse(Console.ReadLine() ?? "");
            Console.Write("End date (yyyy-MM-dd): ");
            var end = DateTime.Parse(Console.ReadLine() ?? "");
            PrintDataSet(customerService.GetCustomersRegisteredBetween(start, end));
            break;

        case "4":
            Console.Write("Customer ID: ");
            int custId = int.Parse(Console.ReadLine() ?? "0");
            PrintDataSet(orderService.GetOrdersByCustomer(custId));
            break;

        case "5":
            PrintDataSet(orderService.GetNewOrdersSortedByDate());
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}

void PrintDataSet(DataSet ds)
{
    if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
    {
        Console.WriteLine("No data.");
        return;
    }

    var table = ds.Tables[0];

    foreach (DataColumn col in table.Columns)
        Console.Write(col.ColumnName + "\t");
    Console.WriteLine();

    foreach (DataRow row in table.Rows)
    {
        foreach (var item in row.ItemArray)
            Console.Write(item + "\t");
        Console.WriteLine();
    }
}
using System.Globalization;
using System.Text;
using OrderReport.DataAccess.Models;

namespace OrderReport.DataAccess.Repositories;

public class CsvOrderRepository
{
    public IReadOnlyList<Order> GetOrders()
    {
        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "orders_log.csv");

        if (!File.Exists(filePath))
        {
            filePath = Path.Combine(AppContext.BaseDirectory, "orders_log.csv");
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        List<Order> orders = [];

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            string[] values = lines[i].Split(',');
            string itemName = string.Join(",", values, 2, values.Length - 4);
            itemName = itemName.Trim().Trim('"').Replace("\"\"", "\"");

            orders.Add(new Order
            {
                ClientId = long.Parse(values[0]),
                OrderId = long.Parse(values[1]),
                ItemName = itemName,
                ItemQuantity = int.Parse(values[values.Length - 2]),
                ItemPrice = float.Parse(values[values.Length - 1], CultureInfo.InvariantCulture)
            });
        }

        return orders;
    }
}

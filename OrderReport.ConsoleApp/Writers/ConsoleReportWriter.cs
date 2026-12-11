using System.Globalization;
using OrderReport.BusinessLogic.Models;

namespace OrderReport.ConsoleApp.Writers;
//
public class ConsoleReportWriter
{
    public void Write(IReadOnlyList<ClientReport> reports)
    {
        Console.WriteLine("client_id | orders_sum | favorite_item_name");

        foreach (ClientReport report in reports)
        {
            string sum = report.OrdersSum.ToString("F2", CultureInfo.InvariantCulture);
            Console.WriteLine($"{report.ClientId} | {sum} | {report.FavoriteItemName}");
        }
    }
}

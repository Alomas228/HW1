using System.Globalization;
using System.Text;
using OrderReport.BusinessLogic.Models;

namespace OrderReport.ConsoleApp.Writers;

public class FileReportWriter
{

    public void Write(IReadOnlyList<ClientReport> reports)
    {
        string directory = Path.Combine(Directory.GetCurrentDirectory(), "reports");
        Directory.CreateDirectory(directory);

        string fileName = $"report_{Guid.NewGuid()}.csv";
        string filePath = Path.Combine(directory, fileName);

        List<string> lines = ["client_id,orders_sum,favorite_item_name"];

        foreach (ClientReport report in reports)
        {
            string sum = report.OrdersSum.ToString("F2", CultureInfo.InvariantCulture);
            string itemName = report.FavoriteItemName.Replace("\"", "\"\"");
            lines.Add($"{report.ClientId},{sum},\"{itemName}\"");
        }

        File.WriteAllLines(filePath, lines, Encoding.UTF8);
    }
}

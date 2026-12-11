using System.Text;
using Microsoft.Extensions.DependencyInjection;
using OrderReport.BusinessLogic.Exceptions;
using OrderReport.BusinessLogic.Services;
using OrderReport.ConsoleApp.Writers;
using OrderReport.DataAccess.Repositories;

Console.OutputEncoding = Encoding.UTF8;

var services = new ServiceCollection();

services.AddTransient<CsvOrderRepository>();
services.AddTransient<ReportService>();
services.AddTransient<ConsoleReportWriter>();
services.AddTransient<FileReportWriter>();

using var serviceProvider = services.BuildServiceProvider();

string mode = "console";
int firstId = 0;

if (args.Length > 0 && (args[0] == "console" || args[0] == "file"))
{
    mode = args[0];
    firstId = 1;
}

if (args.Length == firstId)
{
    Console.WriteLine("Укажите ID клиентов. Пример: console 1010 1020");
    return 1;
}

List<long> clientIds = [];

for (int i = firstId; i < args.Length; i++)
{
    if (!long.TryParse(args[i], out long clientId))
    {
        Console.WriteLine($"Некорректный ID: {args[i]}");
        return 1;
    }

    clientIds.Add(clientId);
}

try
{
    var reportService = serviceProvider.GetRequiredService<ReportService>();
    var reports = reportService.GetReports(clientIds);

    if (mode == "file")
        serviceProvider.GetRequiredService<FileReportWriter>().Write(reports);
    else
        serviceProvider.GetRequiredService<ConsoleReportWriter>().Write(reports);
}
catch (ClientNotFoundException exception)
{
    Console.WriteLine(exception.Message);
    return 1;
}

return 0;

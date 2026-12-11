using OrderReport.BusinessLogic.Exceptions;
using OrderReport.BusinessLogic.Models;
using OrderReport.DataAccess.Models;
using OrderReport.DataAccess.Repositories;

namespace OrderReport.BusinessLogic.Services;

public class ReportService
{
    private readonly CsvOrderRepository _orderRepository;

    public ReportService(CsvOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public IReadOnlyList<ClientReport> GetReports(IEnumerable<long> clientIds)
    {
        var orders = _orderRepository.GetOrders();
        List<ClientReport> reports = [];

        foreach (long clientId in clientIds)
        {
            float sum = 0;
            Dictionary<string, int> itemQuantities = [];

            foreach (Order order in orders)
            {
                if (order.ClientId != clientId)
                    continue;

                sum += order.ItemQuantity * order.ItemPrice;

                if (itemQuantities.ContainsKey(order.ItemName))
                    itemQuantities[order.ItemName] += order.ItemQuantity;
                else
                    itemQuantities.Add(order.ItemName, order.ItemQuantity);
            }

            if (itemQuantities.Count == 0)
                throw new ClientNotFoundException(clientId);

            string favoriteItem = "";
            int maxQuantity = int.MinValue;

            foreach (var item in itemQuantities)
            {
                if (item.Value > maxQuantity)
                {
                    maxQuantity = item.Value;
                    favoriteItem = item.Key;
                }
            }

            reports.Add(new ClientReport
            {
                ClientId = clientId,
                OrdersSum = sum,
                FavoriteItemName = favoriteItem
            });
        }

        return reports;
    }
}

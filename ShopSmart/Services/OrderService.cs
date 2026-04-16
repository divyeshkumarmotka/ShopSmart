using System.Text;
using ShopSmart.Helpers;
using ShopSmart.Interfaces;
using ShopSmart.Models;
using ShopSmart.Models.Exceptions;

namespace ShopSmart.Services
{
    public class OrderService : IOrderable, IExportable
    {
        private readonly List<Order> _orders;
        private readonly DataService _data;
        private int _orderCounter;

        public OrderService(DataService data)
        {
            _data    = data;
            _orders  = new List<Order>();
            _orders.AddRange(Order.GetSeedData());
            _orderCounter = _orders.Count;
        }

        // Persistence
        public async Task LoadAsync()
        {
            var loaded = await _data.LoadAsync<List<Order>>("orders.json");
            if (loaded.Count > 0)
            {
                _orders.Clear();
                _orders.AddRange(loaded);
            }
            _orderCounter = _orders.Count;
        }

        public async Task SaveAsync()
        {
            await _data.SaveAsync("orders.json", _orders);
            await _data.LogActivityAsync("ORDER_SAVE", $"{_orders.Count} orders saved");
        }

        public List<Order> GetAllOrders() => _orders;

        public bool PlaceOrder(Customer customer)
        {
            _orderCounter++;
            string orderId = $"ORD-{_orderCounter:D6}";
            NotificationService.Notify($"Order {orderId} placed for '{customer.Name}'.", NotificationType.Success);
            customer.TotalOrdersPlaced++;
            _ = _data.LogActivityAsync("ORDER_PLACED",
                $"{orderId} | Customer: {customer.Name} | Total: {customer.TotalAmountSpent}");
            _ = SaveAsync();
            return true;
        }

        public string CancelOrder(string orderId)
        {
            var order = FindOrderOrThrow(orderId);
            order.Status = OrderStatus.Cancelled;
            NotificationService.Notify($"Order '{orderId}' has been cancelled.", NotificationType.Warning);
            _ = SaveAsync();
            return $"Order '{orderId}' cancelled successfully.";
        }

        public string GetOrderStatus(string orderId)
            => FindOrderOrThrow(orderId).Status.ToString();

        public List<Order> GetOrderHistory(int customerId)
            => _orders.Where(o => o.CustomerId == customerId).ToList();

        public void DisplayOrderHistory(int customerId)
        {
            var history = GetOrderHistory(customerId);
            if (!history.Any())
            {
                NotificationService.Notify("No orders found for this customer.", NotificationType.Info);
                return;
            }
            Console.WriteLine(new string('-', 70));
            Console.WriteLine($"  Order History for Customer #{customerId}");
            Console.WriteLine(new string('-', 70));
            foreach (var o in history)
                Console.WriteLine($"  {o.OrderId,-15}{o.OrderDate:dd-MMM-yyyy}  Rs{o.OrderAmount:N0,-12}{o.Status}");
            Console.WriteLine(new string('-', 70));
        }

        public void DisplayAllOrders()
        {
            Console.WriteLine(new string('-', 70));
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {"Order ID",-15}{"Cust",-8}{"Date",-14}{"Amount",-14}{"Status"}");
            Console.ResetColor();
            Console.WriteLine(new string('-', 70));
            foreach (var o in _orders.OrderByDescending(o => o.OrderDate))
                Console.WriteLine($"  {o.OrderId,-15}{o.CustomerId,-8}{o.OrderDate:dd-MMM-yy}  Rs{o.OrderAmount:N0,-12}{o.Status}");
            Console.WriteLine(new string('-', 70));
            Console.WriteLine($"  Total: {_orders.Count} orders | Revenue: Rs{_orders.Sum(o => o.OrderAmount):N0}");
        }

        // IExportable
        public void ExportToFile(string path)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                var sb = new StringBuilder();
                sb.AppendLine("OrderId,CustomerId,Date,Amount,Status,Items");
                foreach (var o in _orders)
                    sb.AppendLine($"{o.OrderId},{o.CustomerId},{o.OrderDate:yyyy-MM-dd},{o.OrderAmount},{o.Status},{o.Items.Count}");
                File.WriteAllText(path, sb.ToString(), System.Text.Encoding.UTF8);
                NotificationService.Notify($"Orders exported to {path}", NotificationType.Success);
                _ = _data.LogActivityAsync("ORDER_EXPORT", $"Exported {_orders.Count} orders to {path}");
            }
            catch (Exception ex)
            {
                NotificationService.Notify($"Export failed: {ex.Message}", NotificationType.Error);
            }
        }

        public string GenerateReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("===============================================");
            sb.AppendLine("         DAILY ORDERS REPORT");
            sb.AppendLine($"         Generated: {DateTime.Now:dd-MMM-yyyy HH:mm}");
            sb.AppendLine("===============================================");
            var today = _orders.Where(o => o.OrderDate.Date == DateTime.Today).ToList();
            sb.AppendLine($"  Today's Orders : {today.Count}");
            sb.AppendLine($"  Today's Revenue: Rs{today.Sum(o => o.OrderAmount):N0}");
            sb.AppendLine();
            sb.AppendLine("  Status Breakdown:");
            foreach (var grp in _orders.GroupBy(o => o.Status))
                sb.AppendLine($"    {grp.Key,-15}: {grp.Count()} orders  Rs{grp.Sum(o => o.OrderAmount):N0}");
            sb.AppendLine("===============================================");
            return sb.ToString();
        }

        public string GenerateSummary()
            => $"Orders: {_orders.Count} | Revenue: Rs{_orders.Sum(o => o.OrderAmount):N0} | " +
               $"Pending: {_orders.Count(o => o.Status == OrderStatus.Pending)}";

        public async Task SaveDailyReportAsync()
        {
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "reports");
                Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, $"orders_{DateTime.Today:yyyyMMdd}.txt");
                await File.WriteAllTextAsync(file, GenerateReport());
                await _data.LogActivityAsync("REPORT_SAVE", $"Daily report saved to {file}");
            }
            catch (Exception ex)
            {
                await _data.LogActivityAsync("ERROR", $"Daily report failed: {ex.Message}");
            }
        }

        private Order FindOrderOrThrow(string orderId)
        {
            var order = _orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order is null) throw new ShopSmartException($"Order '{orderId}' not found.");
            return order;
        }
    }
}

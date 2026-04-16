using ShopSmart.Models;

namespace ShopSmart.Services
{
    public class AutoSaveService
    {
        private readonly DataService    _data;
        private readonly ProductCatalog _catalog;
        private readonly OrderService   _orderService;
        private readonly CustomerStore  _customerStore;

        private Thread?             _thread;
        private CancellationTokenSource? _cts;
        private DateTime            _lastSaved = DateTime.MinValue;

        public DateTime LastSaved => _lastSaved;

        public AutoSaveService(DataService data, ProductCatalog catalog,
                               OrderService orderService, CustomerStore customerStore)
        {
            _data          = data;
            _catalog       = catalog;
            _orderService  = orderService;
            _customerStore = customerStore;
        }

        public void Start()
        {
            _cts    = new CancellationTokenSource();
            _thread = new Thread(() => RunLoop(_cts.Token))
            {
                IsBackground = true,
                Name         = "AutoSaveThread"
            };
            _thread.Start();
            Console.WriteLine($"  [{DateTime.Now:HH:mm}] Auto-save started. Interval: 5 minutes.");
        }

        public void Stop()
        {
            _cts?.Cancel();
            _thread?.Join(TimeSpan.FromSeconds(3));
        }

        public async Task SaveAllNowAsync()
        {
            try
            {
                await _data.SaveAsync("products.json",  _catalog.Products);
                await _data.SaveAsync("orders.json",    _orderService.GetAllOrders());
                await _data.SaveAsync("customers.json", _customerStore.GetAll());

                // Create backups
                await _data.BackupAsync("products.json");
                await _data.BackupAsync("orders.json");
                await _data.BackupAsync("customers.json");

                // Prune old backups — keep last 7
                _data.PruneBackups("products");
                _data.PruneBackups("orders");
                _data.PruneBackups("customers");

                _lastSaved = DateTime.Now;
                await _data.LogActivityAsync("AUTO_SAVE", "All data saved successfully");
                Console.WriteLine($"  [{_lastSaved:HH:mm}] Auto-saved: products.json, orders.json, customers.json");
            }
            catch (Exception ex)
            {
                await _data.LogActivityAsync("ERROR", $"Auto-save failed: {ex.Message}");
                Console.WriteLine($"  [AutoSave] Error: {ex.Message}");
            }
        }

        private void RunLoop(CancellationToken ct)
        {
            try
            {
                // wait first interval before first auto-save
                Task.Delay(TimeSpan.FromMinutes(5), ct).Wait(ct);
                while (!ct.IsCancellationRequested)
                {
                    SaveAllNowAsync().GetAwaiter().GetResult();
                    Task.Delay(TimeSpan.FromMinutes(5), ct).Wait(ct);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                _ = _data.LogActivityAsync("ERROR", $"AutoSave thread crashed: {ex.Message}");
            }
        }
    }
}

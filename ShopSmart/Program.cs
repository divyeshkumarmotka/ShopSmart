using ShopSmart.Helpers;
using ShopSmart.Models;
using ShopSmart.Services;

// ── Wiring ─────────────────────────────────────────────────────────────────
ConsoleNotifier.Subscribe();
LogNotifier.Subscribe();

var dataService      = new DataService();
var catalog          = new ProductCatalog();
var productService   = new ProductService(catalog, dataService);
var orderService     = new OrderService(dataService);
var customerStore    = new CustomerStore(dataService);
var cartService      = new CartService(catalog);
var paymentService   = new PaymentService();
var autoSave         = new AutoSaveService(dataService, catalog, orderService, customerStore);
var csvImport        = new CsvImportService(catalog, dataService);

// R1/R2/R3 — HTTP + currency + FakeStore
var exchangeRate     = new ExchangeRateService();
await exchangeRate.InitialiseAsync();
var fakeStoreImport  = new FakeStoreImportService(catalog, dataService, exchangeRate);

// ── Safety-net: save on unexpected process exit ─────────────────────────────
AppDomain.CurrentDomain.ProcessExit += (_, _) =>
{
    autoSave.Stop();
    autoSave.SaveAllNowAsync().GetAwaiter().GetResult();
    dataService.LogActivityAsync("APP_SHUTDOWN", "Safety-net save on process exit").GetAwaiter().GetResult();
};

// ── R7: Startup sequence ────────────────────────────────────────────────────
User currentUser;
try
{
    // Steps 1–4 loaded inside StartupAsync; step 5 (auto-save) started below
    currentUser = await WelcomeService.StartupAsync(dataService, productService, orderService, customerStore);
}
catch (Exception ex)
{
    Console.WriteLine($"  Startup error: {ex.Message}");
    await dataService.LogActivityAsync("ERROR", $"Startup failed: {ex.Message}");
    return;
}

// Step 5: start background auto-save
autoSave.Start();

int currentUserId = currentUser is Customer c   ? c.CustomerId
                  : currentUser is AdminUser a   ? a.AdminId
                  : 1;
UserRole userRole = currentUser is Customer c1  ? c1.Role
                  : currentUser is AdminUser a1  ? a1.Role
                  : UserRole.Customer;

// ── Run main hub ────────────────────────────────────────────────────────────
var hub = new StoreHub(productService, cartService, orderService, paymentService,
                       catalog, dataService, autoSave, customerStore, csvImport,
                       fakeStoreImport, exchangeRate,
                       currentUser, currentUserId, userRole);

try
{
    hub.Run();
}
finally
{
    // ── R7: Clean shutdown ──────────────────────────────────────────────────
    Console.WriteLine("\n  Saving data...");
    autoSave.Stop();
    await autoSave.SaveAllNowAsync();
    await dataService.SaveAsync("settings.json", WelcomeService.Settings);
    await dataService.LogActivityAsync("APP_SHUTDOWN",
        $"Final save complete. Session ended at {DateTime.Now:HH:mm:ss}");
    Console.WriteLine("  Done. Goodbye!");
}

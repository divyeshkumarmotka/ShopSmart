using ShopSmart.Helpers;
using ShopSmart.Models;

namespace ShopSmart.Services
{
    public static class WelcomeService
    {
        public static string    UserName     { get; private set; } = string.Empty;
        public static UserRole  ActiveRole   { get; private set; } = UserRole.Customer;
        public static int       ActiveUserId { get; private set; } = 1;
        public static StoreSettings Settings { get; private set; } = new();

        // R7: Full async startup sequence
        public static async Task<User> StartupAsync(DataService dataService,
                                                     ProductService productService,
                                                     OrderService   orderService,
                                                     CustomerStore  customerStore)
        {
            Console.Clear();
            PrintBanner();

            // Step 1: Settings
            PrintStep(1, "Loading settings...");
            var saved = await dataService.LoadAsync<StoreSettings>("settings.json");
            bool firstRun = string.IsNullOrWhiteSpace(saved.AdminName) || saved.AdminName == "Admin";
            if (firstRun)
            {
                PrintStepResult("first-time setup");
                Settings = RunFirstTimeSetup();
                await dataService.SaveAsync("settings.json", Settings);
            }
            else
            {
                Settings = saved;
                PrintStepResult($"loaded ({Settings.StoreName})");
            }

            // Step 2: Products
            PrintStep(2, "Loading products...");
            await productService.LoadAsync();
            PrintStepResult($"{productService.Count} products");

            // Step 3: Orders
            PrintStep(3, "Loading orders...");
            await orderService.LoadAsync();
            PrintStepResult($"{orderService.GetAllOrders().Count} orders");

            // Step 4: Customers
            PrintStep(4, "Loading customers...");
            await customerStore.LoadAsync();
            PrintStepResult($"{customerStore.GetAll().Count} customers");

            // Step 5: (Auto-save started by caller)
            PrintStep(5, "Starting auto-save service...");
            PrintStepResult("running");

            Console.WriteLine("  " + new string('■', 56));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ShopSmart ready! Welcome back, {Settings.AdminName}.");
            Console.ResetColor();
            Console.WriteLine("  " + new string('■', 56));
            Console.WriteLine();

            await dataService.LogActivityAsync("APP_START", $"ShopSmart started. Admin: {Settings.AdminName}");

            // Now register / login
            Console.WriteLine("  1. Login as Admin");
            Console.WriteLine("  2. Login as Customer / Register");
            Console.Write("\n  Select role: ");
            int choice = int.TryParse(Console.ReadLine(), out int c) ? c : 2;

            User? registeredUser = null;
            if (choice == 1)
            {
                UserName   = RegistrationService.RegisterAdmin();
                ActiveRole = UserRole.Admin;
                registeredUser = User.Users.OfType<AdminUser>().LastOrDefault();
                ActiveUserId = registeredUser is AdminUser a ? a.AdminId : 1;
            }
            else
            {
                (UserName, ActiveUserId) = RegistrationService.RegisterCustomer();
                ActiveRole = UserRole.Customer;
                registeredUser = User.Users.OfType<Customer>().LastOrDefault();
                // Persist the new customer
                if (registeredUser is Customer cust)
                {
                    customerStore.Add(cust);
                    await customerStore.SaveAsync();
                }
            }

            PrintGreeting();
            return registeredUser ?? User.Users.Last();
        }

        private static StoreSettings RunFirstTimeSetup()
        {
            Console.WriteLine("\n  ── First-Time Setup ─────────────────────────");
            Console.Write("  Store Name         : "); string storeName = Console.ReadLine() ?? "ShopSmart";
            Console.Write("  Admin Name         : "); string adminName = Console.ReadLine() ?? "Admin";
            Console.Write("  Admin Email        : "); string adminEmail = Console.ReadLine() ?? string.Empty;
            Console.Write("  Currency (INR/USD/EUR): ");
            string currency = Console.ReadLine()?.ToUpper() ?? "INR";
            while (currency != "INR" && currency != "USD" && currency != "EUR")
            {
                Console.Write("  Invalid. Enter INR, USD or EUR: ");
                currency = Console.ReadLine()?.ToUpper() ?? "INR";
            }
            NotificationService.Notify($"Store '{storeName}' configured with {currency} currency.", NotificationType.Success);
            return new StoreSettings
            {
                StoreName  = storeName,
                AdminName  = adminName,
                AdminEmail = adminEmail,
                Currency   = currency,
                CreatedAt  = DateTime.Now
            };
        }

        private static void PrintBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  " + new string('■', 56));
            Console.WriteLine("  ■      SHOPMART STARTUP SEQUENCE                      ■");
            Console.WriteLine("  " + new string('■', 56));
            Console.ResetColor();
        }

        private static void PrintStep(int num, string msg)
        {
            Console.Write($"  ■ [{num}] {msg,-40}");
        }

        private static void PrintStepResult(string result)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ {result}");
            Console.ResetColor();
        }

        private static void PrintGreeting()
        {
            int    hour = DateTime.Now.Hour;
            string timeGreeting = hour switch
            {
                > 6 and < 12  => "Good Morning",
                >= 12 and < 17 => "Good Afternoon",
                _              => "Good Evening"
            };
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n  {timeGreeting}, {UserName}!");
            Console.WriteLine($"  Date: {DateTime.Now:dd-MMM-yyyy}");
            Console.ResetColor();
        }
    }
}

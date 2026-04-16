using ShopSmart.Helpers;
using ShopSmart.Models;
using ShopSmart.Models.Exceptions;

namespace ShopSmart.Services
{
    public class StoreHub
    {
        private readonly ProductService  _productService;
        private readonly CartService     _cartService;
        private readonly OrderService    _orderService;
        private readonly PaymentService  _paymentService;
        private readonly ProductCatalog  _catalog;
        private readonly DataService     _data;
        private readonly AutoSaveService _autoSave;
        private readonly CustomerStore   _customerStore;
        private readonly CsvImportService _csvImport;
        private readonly FakeStoreImportService _fakeStoreImport;
        private readonly ExchangeRateService    _exchangeRate;

        private readonly User    _currentUser;
        private readonly int     _currentUserId;
        private          UserRole _currentUserRole;

        public StoreHub(ProductService productService, CartService cartService,
                        OrderService orderService, PaymentService paymentService,
                        ProductCatalog catalog, DataService data,
                        AutoSaveService autoSave, CustomerStore customerStore,
                        CsvImportService csvImport,
                        FakeStoreImportService fakeStoreImport, ExchangeRateService exchangeRate,
                        User currentUser, int currentUserId, UserRole currentUserRole)
        {
            _productService  = productService;
            _cartService     = cartService;
            _orderService    = orderService;
            _paymentService  = paymentService;
            _catalog         = catalog;
            _data            = data;
            _autoSave        = autoSave;
            _customerStore   = customerStore;
            _csvImport       = csvImport;
            _fakeStoreImport = fakeStoreImport;
            _exchangeRate    = exchangeRate;
            _currentUser     = currentUser;
            _currentUserId   = currentUserId;
            _currentUserRole = currentUserRole;
        }

        public void Run()
        {
            while (true)
            {
                ShowMainMenu();
                string input = Console.ReadLine() ?? "0";
                if (!int.TryParse(input, out int choice))
                {
                    NotificationService.Notify("Please enter a valid number.", NotificationType.Warning);
                    continue;
                }

                if (choice == 0) break;

                switch (choice)
                {
                    case 1:  HandleBrowse();        break;
                    case 2:  HandleAddToCart();     break;
                    case 3:  HandleViewCart();      break;
                    case 4:  HandleRemoveFromCart(); break;
                    case 5:  HandleUpdateQuantity(); break;
                    case 6:  HandleCheckout();      break;
                    case 7:  HandleSearch();        break;
                    case 8:  if (_currentUserRole == UserRole.Admin) HandleAdminMenu();
                             else NotificationService.Notify("Admin only. Access denied.", NotificationType.Error);
                             break;
                    case 9:  HandleSortProducts();  break;
                    case 10: ShowSessionLog();      break;
                    case 11: HandleViewPastOrders(); break;
                    case 12: HandleSaveNow();       break;
                    case 13: HandleViewActivityLog(); break;
                    case 14: if (_currentUserRole == UserRole.Admin) HandleCsvImport();
                             else NotificationService.Notify("Admin only. Access denied.", NotificationType.Error);
                             break;
                    case 15: if (_currentUserRole == UserRole.Admin) HandleFakeStoreImport();
                             else NotificationService.Notify("Admin only. Access denied.", NotificationType.Error);
                             break;
                    default:
                        NotificationService.Notify("Invalid choice.", NotificationType.Warning);
                        break;
                }
            }
        }

        private void ShowMainMenu()
        {
            string roleTag  = _currentUserRole == UserRole.Admin ? " [ADMIN]" : " [CUSTOMER]";
            string lastSave = _autoSave.LastSaved == DateTime.MinValue
                ? "Never"
                : _autoSave.LastSaved.ToString("HH:mm");

            Console.WriteLine($"\n  {"■".PadRight(54, '■')}");
            Console.WriteLine($"  ■  SHOPMART — MAIN MENU{roleTag,-27}■");
            Console.WriteLine($"  ■  Last saved: {lastSave,-39}■");
            Console.WriteLine($"  {"■".PadRight(54, '■')}");
            Console.WriteLine("  ■  1.  Browse Products                             ■");
            Console.WriteLine("  ■  2.  Add to Cart                                 ■");
            Console.WriteLine("  ■  3.  View Cart                                   ■");
            Console.WriteLine("  ■  4.  Remove from Cart                            ■");
            Console.WriteLine("  ■  5.  Update Quantity                             ■");
            Console.WriteLine("  ■  6.  Checkout                                    ■");
            Console.WriteLine("  ■  7.  Search Products                             ■");
            if (_currentUserRole == UserRole.Admin)
            Console.WriteLine("  ■  8.  Admin Panel (manage products)               ■");
            Console.WriteLine("  ■  9.  Sort Products                               ■");
            Console.WriteLine("  ■  10. View Session Log                            ■");
            Console.WriteLine("  ■  11. View Past Orders                            ■");
            Console.WriteLine("  ■  12. Save Now                                    ■");
            Console.WriteLine("  ■  13. View Activity Log                           ■");
            if (_currentUserRole == UserRole.Admin)
            Console.WriteLine("  ■  14. CSV Bulk Import                             ■");
            if (_currentUserRole == UserRole.Admin)
            Console.WriteLine("  ■  15. Import Products from API                    ■");
            Console.WriteLine("  ■  0.  Exit                                        ■");
            Console.WriteLine($"  {"■".PadRight(54, '■')}");
            Console.Write("\nEnter choice: ");
        }

        private void HandleBrowse()
        {
            Console.Clear();
            Console.WriteLine("\n  1. View All Products");
            Console.WriteLine("  2. Filter by Category");
            Console.WriteLine("  0. Back");
            Console.Write("\nEnter choice: ");

            switch (ReadInt())
            {
                case 1:
                    Console.Clear();
                    _productService.DisplayAllProducts();
                    _productService.DisplayStockHealth();
                    ShowExchangeRateNote();
                    break;
                case 2:
                    Console.Write("Enter category (Electronics/Clothing/Food/Books/Other): ");
                    string cat = Console.ReadLine() ?? "";
                    if (Enum.TryParse<ProductCategory>(cat, true, out var category))
                    {
                        Console.Clear();
                        _productService.DisplayByCategory(category);
                        ShowExchangeRateNote();
                    }
                    else NotificationService.Notify("Unknown category.", NotificationType.Warning);
                    break;
            }
        }

        private void ShowExchangeRateNote()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string offlineTag = _exchangeRate.IsOffline ? " (offline rates)" : "";
            Console.WriteLine($"  💱 Exchange rate info{offlineTag}: prices shown in ₹ (INR)");
            Console.WriteLine($"     Example: {_exchangeRate.FormatWithConversion(79999m, "USD")}");
            Console.ResetColor();
        }

        private void HandleAddToCart()
        {
            Console.Clear();
            Console.Write("Enter Product ID: ");
            int productId = ReadInt();
            Console.Write("Enter Quantity  : ");
            int quantity  = ReadInt();

            if (quantity <= 0)
            {
                NotificationService.Notify("Quantity must be a positive integer.", NotificationType.Warning);
                return;
            }
            try
            {
                _cartService.AddToCart(productId, quantity);
                decimal total = _cartService.CalculateSubtotal();
                NotificationService.Notify($"Cart subtotal: Rs{total:N0}", NotificationType.Info);
            }
            catch (ProductNotFoundException ex) { NotificationService.Notify(ex.Message, NotificationType.Error); }
            catch (OutOfStockException ex)       { NotificationService.Notify(ex.Message, NotificationType.Error); }
        }

        private void HandleViewCart()
        {
            Console.Clear();
            Console.Write("Enter coupon code (or press Enter to skip): ");
            string coupon = Console.ReadLine() ?? "";
            _cartService.DisplayCart(coupon);
        }

        private void HandleRemoveFromCart()
        {
            Console.Clear();
            _cartService.DisplayCart();
            Console.Write("\nEnter item number to remove: ");
            int idx = ReadInt();
            try   { _cartService.RemoveFromCart(idx); }
            catch (ShopSmartException ex) { NotificationService.Notify(ex.Message, NotificationType.Error); }
        }

        private void HandleUpdateQuantity()
        {
            Console.Clear();
            _cartService.DisplayCart();
            Console.Write("\nEnter item number to update: ");
            int idx = ReadInt();
            Console.Write("Enter new quantity: ");
            int qty = ReadInt();
            try
            {
                _cartService.UpdateQuantity(idx, qty);
                NotificationService.Notify($"Cart subtotal: Rs{_cartService.CalculateSubtotal():N0}", NotificationType.Info);
            }
            catch (OutOfStockException ex)  { NotificationService.Notify(ex.Message, NotificationType.Error); }
            catch (ShopSmartException ex)   { NotificationService.Notify(ex.Message, NotificationType.Error); }
        }

        private void HandleCheckout()
        {
            Console.Clear();
            try
            {
                if (_cartService.Count == 0)
                    throw new EmptyCartException(_currentUser.Name);

                Console.Write("Enter coupon code (or Enter to skip): ");
                string  coupon   = Console.ReadLine() ?? "";
                decimal subtotal = _cartService.CalculateSubtotal();
                decimal discount = 0m;

                if (!string.IsNullOrWhiteSpace(coupon))
                {
                    try   { discount = _cartService.ApplyCoupon(coupon, subtotal); }
                    catch (InvalidCouponException ex) { NotificationService.Notify(ex.Message, NotificationType.Warning); }
                }

                _cartService.DisplayCart(coupon);
                CollectDeliveryAddress();

                Console.Write("\nConfirm order? (Y/N): ");
                if ((Console.ReadLine() ?? "").ToLower() != "y") return;

                decimal total = PriceHelper.CalculateTotal(subtotal, discount)
                                + PriceHelper.CalculateDelivery(subtotal);

                bool paid = _paymentService.RunCheckout(total, _currentUserId);
                if (paid)
                {
                    var customer = User.Users.OfType<Customer>()
                                       .FirstOrDefault(c => c == _currentUser);
                    if (customer is not null)
                    {
                        customer.TotalAmountSpent += total;
                        _orderService.PlaceOrder(customer);
                        _ = _customerStore.SaveAsync();
                    }
                    NotificationService.Notify("Order placed successfully!", NotificationType.Success);
                    _ = _orderService.SaveDailyReportAsync();
                }
                else
                {
                    NotificationService.Notify("Payment failed. Order not placed.", NotificationType.Error);
                }
            }
            catch (EmptyCartException ex) { NotificationService.Notify(ex.Message, NotificationType.Warning); }
            catch (ShopSmartException ex) { NotificationService.Notify(ex.Message, NotificationType.Error); }
        }

        private void HandleSearch()
        {
            Console.Clear();
            Console.WriteLine("  1. Search by Name");
            Console.WriteLine("  2. Search by Category");
            Console.WriteLine("  3. Search by Price Range");
            Console.Write("\nEnter choice: ");

            try
            {
                switch (ReadInt())
                {
                    case 1:
                        Console.Write("Enter product name: ");
                        _productService.SearchByName(Console.ReadLine() ?? "");
                        break;
                    case 2:
                        Console.Write("Enter category: ");
                        string cat = Console.ReadLine() ?? "";
                        if (Enum.TryParse<ProductCategory>(cat, true, out var category))
                            _productService.DisplayByCategory(category);
                        else
                            NotificationService.Notify("Unknown category.", NotificationType.Warning);
                        break;
                    case 3:
                        Console.Write("Min price: "); decimal min = ReadDecimal();
                        Console.Write("Max price: "); decimal max = ReadDecimal();
                        _productService.SearchByPriceRange(min, max);
                        break;
                    default:
                        NotificationService.Notify("Invalid search choice.", NotificationType.Warning);
                        break;
                }
            }
            catch (ShopSmartException ex) { NotificationService.Notify(ex.Message, NotificationType.Error); }

            Console.Write("\nAdd a product to cart? (Y/N): ");
            if ((Console.ReadLine() ?? "").ToLower() == "y")
                HandleAddToCart();
        }

        private void HandleAdminMenu()
        {
            Console.Clear();
            Console.WriteLine("  1. View ShopSmart Analytics Dashboard");
            Console.WriteLine("  2. Add Product");
            Console.WriteLine("  3. Update Product");
            Console.WriteLine("  4. Remove Product");
            Console.WriteLine("  5. Export Products Report");
            Console.WriteLine("  6. Export Orders CSV");
            Console.Write("\nEnter choice: ");

            try
            {
                switch (ReadInt())
                {
                    case 1:
                        var a = new AnalyticsDashboard(_catalog.Products, _orderService.GetAllOrders());
                        a.DisplayAnalyticsDashboard();
                        break;
                    case 2:
                        var newProduct = PromptNewProduct();
                        if (newProduct == null)
                        {
                            NotificationService.Notify("Product ID already exists.", NotificationType.Error);
                            break;
                        }
                        _productService.AddProduct(_currentUser, newProduct);
                        break;
                    case 3:
                        Console.Write("Enter Product ID to update: ");
                        int updateId       = ReadInt();
                        var updatedProduct = PromptNewProduct();
                        if (updatedProduct == null) break;
                        updatedProduct.ProductId = updateId;
                        _productService.UpdateProduct(_currentUser, updatedProduct);
                        break;
                    case 4:
                        Console.Write("Enter Product ID to remove: ");
                        int pid = ReadInt();
                        _productService.RemoveProduct(_currentUser, pid);
                        break;
                    case 5:
                        string pPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                           "Data", "reports", $"products_{DateTime.Today:yyyyMMdd}.txt");
                        _productService.ExportToFile(pPath);
                        break;
                    case 6:
                        string oPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                           "Data", "reports", $"orders_{DateTime.Today:yyyyMMdd}.csv");
                        _orderService.ExportToFile(oPath);
                        break;
                }
            }
            catch (UnauthorizedActionException ex) { NotificationService.Notify(ex.Message, NotificationType.Error); }
            catch (ProductNotFoundException ex)    { NotificationService.Notify(ex.Message, NotificationType.Error); }
        }

        private void HandleSortProducts()
        {
            Console.Clear();
            Console.WriteLine("  Sort by:");
            Console.WriteLine("  1. Price (Low to High)");
            Console.WriteLine("  2. Price (High to Low)");
            Console.WriteLine("  3. Name  (A to Z)");
            Console.WriteLine("  4. Rating (Best first)");
            Console.WriteLine("  5. Stock  (Least first)");
            Console.Write("\nEnter choice: ");

            SortField field = ReadInt() switch
            {
                2 => SortField.PriceDesc,
                3 => SortField.NameAsc,
                4 => SortField.RatingDesc,
                5 => SortField.StockAsc,
                _ => SortField.PriceAsc,
            };
            Console.Clear();
            _productService.DisplaySorted(field);
        }

        private void HandleViewPastOrders()
        {
            Console.Clear();
            if (_currentUserRole == UserRole.Admin)
            {
                Console.WriteLine("  1. All Orders");
                Console.WriteLine("  2. By Customer ID");
                Console.Write("\nEnter choice: ");
                if (ReadInt() == 2)
                {
                    Console.Write("Customer ID: ");
                    _orderService.DisplayOrderHistory(ReadInt());
                }
                else
                {
                    _orderService.DisplayAllOrders();
                }
            }
            else
            {
                _orderService.DisplayOrderHistory(_currentUserId);
            }
        }

        private void HandleSaveNow()
        {
            Console.WriteLine("\n  Saving all data...");
            _autoSave.SaveAllNowAsync().GetAwaiter().GetResult();
            NotificationService.Notify("All data saved successfully.", NotificationType.Success);
        }

        private void HandleViewActivityLog()
        {
            Console.Clear();
            Console.WriteLine("  ── Activity Log (last 20 entries) ──────────────────");
            var lines = _data.ReadLastLogLines(20);
            if (lines.Length == 0)
            {
                Console.WriteLine("  (No log entries yet.)");
                return;
            }
            int page = 0;
            const int pageSize = 10;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("  ── Activity Log ─────────────────────────────────────");
                var slice = lines.Skip(page * pageSize).Take(pageSize).ToArray();
                foreach (var l in slice) Console.WriteLine("  " + l);
                Console.WriteLine($"\n  Page {page + 1} | Press N=Next P=Prev Q=Quit");
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.Q) break;
                if (key == ConsoleKey.N && (page + 1) * pageSize < lines.Length) page++;
                if (key == ConsoleKey.P && page > 0) page--;
            }
        }

        private void HandleFakeStoreImport()
        {
            Console.Clear();
            Console.WriteLine("  ── Import Products from FakeStore API ──────────────");
            if (_exchangeRate.IsOffline)
                Console.WriteLine("  ⚠  Exchange rates unavailable — using offline rates for price conversion.\n");

            _fakeStoreImport.ImportAsync().GetAwaiter().GetResult();

            Console.WriteLine("\n  Press any key to return to menu...");
            Console.ReadKey(true);
        }

        private void HandleCsvImport()
        {
            Console.Clear();
            string defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Import", "products_import.csv");
            Console.Write($"  CSV file path (Enter for default: {defaultPath}): ");
            string input = Console.ReadLine() ?? "";
            string path  = string.IsNullOrWhiteSpace(input) ? defaultPath : input;

            Console.WriteLine("  Press Escape at any time to cancel import.\n");

            using var cts = new CancellationTokenSource();

            // Listen for Escape on a background thread
            var keyThread = new Thread(() =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)
                    {
                        cts.Cancel();
                        break;
                    }
                    Thread.Sleep(100);
                }
            }) { IsBackground = true };
            keyThread.Start();

            _csvImport.ImportAsync(path, cts.Token).GetAwaiter().GetResult();
            cts.Cancel(); // stop key listener
        }

        private static void ShowSessionLog()
        {
            Console.Clear();
            Console.WriteLine("  ── Session Log ──────────────────────────");
            var log = LogNotifier.GetLog();
            if (!log.Any())
            {
                Console.WriteLine("  (No log entries yet.)");
                return;
            }
            foreach (var entry in log)
                Console.WriteLine("  " + entry);
            Console.WriteLine("  ─────────────────────────────────────────");
        }

        private static void CollectDeliveryAddress()
        {
            Console.WriteLine("\n  Delivery Address:");
            Console.Write("  Street : "); string street = Console.ReadLine() ?? "";
            Console.Write("  City   : "); string city   = Console.ReadLine() ?? "";
            Console.Write("  State  : "); string state  = Console.ReadLine() ?? "";
            Console.Write("  PIN    : "); int    pin    = ReadInt();
            var address = new DeliveryAddress(street, city, state, pin);
            NotificationService.Notify($"Delivering to: {address}", NotificationType.Info);
        }

        private bool IsProductIdAvailable(int id)
            => _catalog.Products.Any(p => p.ProductId == id);

        private Product? PromptNewProduct()
        {
            Console.Write("Enter product type (physical/digital): ");
            string typeInput = Console.ReadLine() ?? "";
            if (typeInput.Equals("digital", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("Product ID    : "); int dpid = ReadInt();
                if (IsProductIdAvailable(dpid)) return null;
                Console.Write("Product Name  : "); string dpname   = Console.ReadLine() ?? "New Product";
                Console.Write("Price         : "); decimal dprice  = ReadDecimal();
                Console.Write("Stock Qty     : "); int dpstock     = ReadInt();
                Console.Write("Rating (0-5)  : "); double dprating = double.TryParse(Console.ReadLine(), out double dr) ? dr : 4.0;
                Console.Write("File Size (MB): "); double dfsize   = double.TryParse(Console.ReadLine(), out double dfs) ? dfs : 100.0;
                Console.Write("Download URL  : "); string durl     = Console.ReadLine() ?? "http://example.com/download";
                Console.Write("License Key   : "); string dkey     = Console.ReadLine() ?? "XXXX-XXXX-XXXX";
                return new DigitalProduct
                {
                    ProductId = dpid, ProductName = dpname, Price = dprice, StockQty = dpstock,
                    Rating = dprating, Category = ProductCategory.Other, IsAvailable = dpstock > 0,
                    ProductType = ProductType.Digital, DownloadUrl = durl, FileSizeMb = dfsize, LicenseKey = dkey,
                };
            }
            else
            {
                Console.Write("Product ID    : "); int pid       = ReadInt();
                Console.Write("Product Name  : "); string pname  = Console.ReadLine() ?? "New Product";
                Console.Write("Price         : "); decimal price = ReadDecimal();
                Console.Write("Stock Qty     : "); int stock     = ReadInt();
                Console.Write("Rating (0-5)  : "); double rating = double.TryParse(Console.ReadLine(), out double r) ? r : 4.0;
                Console.Write("Weight (kg)   : "); double weight = double.TryParse(Console.ReadLine(), out double w) ? w : 0.5;
                Console.Write("Shipping Cost : "); decimal ship  = ReadDecimal();
                return new PhysicalProduct
                {
                    ProductId = pid, ProductName = pname, Price = price, StockQty = stock,
                    Rating = rating, WeightKg = weight, ShippingCost = ship,
                    Category = ProductCategory.Other, IsAvailable = stock > 0, ProductType = ProductType.Physical
                };
            }
        }

        private static int     ReadInt()     => int.TryParse(Console.ReadLine(), out int v)         ? v  : 0;
        private static decimal ReadDecimal() => decimal.TryParse(Console.ReadLine(), out decimal v) ? v  : 0m;
    }
}

using ShopSmart.Helpers;
using ShopSmart.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopSmart.Models
{
    public class AnalyticsDashboard
    {
        private List<Product> _products;
        private List<Order> _orders;
        private List<CartItem> _cartItems;
        private Dictionary<int, Product> _productDictionary;
        private Dictionary<int, List<Order>> _orderDictionary;
        private HashSet<int> _resentlyViewedOrder;
        private AnalyticsService _analyticsService;

        public AnalyticsDashboard(List<Product> products, List<Order> orders, List<CartItem> cartItems)
        {
            _products = products;
            _orders = orders;
            _cartItems = cartItems;
            _productDictionary = new Dictionary<int, Product>();
            _orderDictionary = new Dictionary<int, List<Order>>();
            _resentlyViewedOrder = new HashSet<int>();
            BuildProductDictionary();
            BuildOrderDictionary();
            _analyticsService = new AnalyticsService(_products, _orders, _productDictionary, _orderDictionary, _resentlyViewedOrder);
        }
        public AnalyticsDashboard(List<Product> products, List<Order> orders)
        {
            _products = products;
            _orders = orders;
            _productDictionary = new Dictionary<int, Product>();
            _orderDictionary = new Dictionary<int, List<Order>>();
            _resentlyViewedOrder = new HashSet<int>();
            BuildProductDictionary();
            BuildOrderDictionary();
            _analyticsService = new AnalyticsService(_products, _orders, _productDictionary, _orderDictionary, _resentlyViewedOrder);
        }

        private void BuildProductDictionary()
        {
            foreach (var item in _products)
            {
                _productDictionary.Add(item.ProductId, item);
            }
        }
        private void BuildOrderDictionary()
        {
            foreach (var item in _orders)
            {
                if (_orderDictionary.Any(x => x.Key == item.CustomerId))
                {
                    continue;
                }
                _orderDictionary.Add(item.CustomerId, _orders.Where(x => x.CustomerId == item.CustomerId).ToList());

            };
        }

        public void DisplayAnalyticsDashboard()
        {
            while (true)
            {
                //Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                string menu = @"
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■                SHOPMART ANALYTICS DASHBOARD              ■
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■                                                          ■
■  1. Product Analytics        5. Customer Analytics       ■
■  2. Sales Analytics          6. Inventory Report         ■
■  3. Category Insights        7. Trend Analysis           ■
■  4. Revenue Report           8. Custom Query             ■
■                                                          ■
■  0. Back to Main Menu                                    ■
■                                                          ■
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■";

                Console.WriteLine(menu);
                Console.ResetColor();
                Console.Write("\nSelect an option: ");

                switch (ReadInt())
                {
                    case 0:
                        return;
                    case 1:
                        Console.WriteLine("Loading Product Analytics...");
                        _analyticsService.ShowProductAnalytics();
                        break;
                    case 2:
                        Console.WriteLine("Loading Sales Analytics...");
                        _analyticsService.ShowSalesAnalytics();
                        break;
                    case 3:
                        Console.WriteLine("Loading Category Insights...");
                        _analyticsService.ShowCategoryInsights();
                        break;
                    case 4:
                        // GenerateRevenueReport();
                        Console.WriteLine("Generating Revenue Report...");
                        break;
                    case 5:
                        Console.WriteLine("Loading Customer Analytics...");
                        _analyticsService.ShowCustomerAnalytics();
                        break;
                    case 6:
                        Console.WriteLine("Opening Inventory Report...");
                        _analyticsService.ShowInventoryMenu();
                        break;
                    case 7:
                        // ShowTrendAnalysis();
                        Console.WriteLine("Analyzing Trends...");
                        break;
                    case 8:
                        Console.WriteLine("Opening Custom Query Builder...");
                        _analyticsService.ShowCustomQueryBuilder();
                        break;
                    default:
                        NotificationService.Notify("Invalid choice. Enter 0–8 ", NotificationType.Warning);
                        break;
                }
            }
        }

        private static int ReadInt() => int.TryParse(Console.ReadLine(), out int v) ? v : 0;
    }
}

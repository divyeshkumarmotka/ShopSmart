using ShopSmart.Helpers;
using ShopSmart.Models;
using ShopSmart.Extension;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace ShopSmart.Services
{
    public class AnalyticsService
    {
        private List<Product> _products;
        private List<Order> _orders;
        private List<CartItem> _cartItems;
        private Dictionary<int, Product> _productDictionary;
        private Dictionary<int, List<Order>> _orderDictionary;
        private HashSet<int> _resentlyViewedOrder;

        private List<Customer> _user = new List<Customer> ()
        {
   
            new Customer("Amit Sharma", "amit@example.com", DateTime.Now.AddDays(-10), true, 1, "9876543210", 3, 109500m),
    
   
            new Customer("Priya Patel", "priya@example.com", DateTime.Now.AddDays(-13), true, 2, "9823456789", 3, 6200m),


            new Customer("Rahul Verma", "rahul@example.com", DateTime.Now.AddDays(-11), true, 3, "9123456712", 3, 65300m),


            new Customer("Sneha Rao", "sneha@example.com", DateTime.Now.AddDays(-12), true, 4, "8877665544", 2, 21000m),


            new Customer("Vikram Singh", "vikram@example.com", DateTime.Now.AddDays(-4), false, 5, "7766554433", 2, 5499m),


            new Customer("Anjali Nair", "anjali@example.com", DateTime.Now.AddDays(-3), true, 6, "9988776655", 2, 26200m),


            new Customer("Sandeep Goel", "sandeep@example.com", DateTime.Now.AddDays(-2), true, 7, "9012345678", 2, 51000m),


            new Customer("Megha Gupta", "megha@example.com", DateTime.Now.AddDays(-2), true, 8, "8123456789", 2, 15700m),


            new Customer("Deepak Jha", "deepak@example.com", DateTime.Now, true, 9, "7234567890", 2, 30100m),


            new Customer("Kavita Reddy", "kavita@example.com", DateTime.Now, true, 10, "6345678901", 2, 29400m)
        };

        public AnalyticsService() { }
        public AnalyticsService(List<Product> products, List<Order> orders, Dictionary<int, Product> productDictionary, Dictionary<int, List<Order>> orderDictionary, HashSet<int> resentlyViewedOrder)
        {
            _products = products;
            _orders = orders;
            _productDictionary = productDictionary;
            _orderDictionary = orderDictionary;
            _resentlyViewedOrder = resentlyViewedOrder;
        }
        public void ShowProductAnalytics()
        {
            var topRated = _products.OrderByDescending(p => p.Rating).Take(5).ToList();
            
            var listOfMostExpensiveProduct = _products
                .GroupBy(item => item.Category)
                .Select(g => new
                {
                    Product = g.OrderByDescending(x=>x.Price).FirstOrDefault(),
                })
                .ToList();
            var ListOfCheapestProduct = _products
                .GroupBy(item => item.Category)
                .Select(g => new
                {
                    Product = g.OrderBy(x => x.Price).FirstOrDefault(),
                })
                .ToList();
            // use Equls Method
            var naverOrderdProducts = _products.Where(p => !_orders.Any(o => o.Items.Any(i => i.ProductId == p.ProductId))).ToList();

            var perfectRatedProducts = _products.Where(p => p.Rating == 5.0).ToList();

            var critical = _products.Where(p => p.StockQty < 5).ToList().Count;
            var low = _products.Where(p => p.StockQty >= 5 && p.StockQty < 20).ToList().Count;
            var healthy = _products.Where(p => p.StockQty >= 20).ToList().Count;


            string view = $@"
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■                     PRODUCT ANALYTICS                    ■
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■

■  Top 5 Rated Products                                    ■
■  1. {topRated[0].ProductName,-15} ★ {topRated[0].Rating:F1} ■ ₹{topRated[0].Price:N0,-8} Stock: {topRated[0].StockQty,-3} ■
■  2. {topRated[1].ProductName,-15} ★ {topRated[1].Rating:F1} ■ ₹{topRated[1].Price:N0,-8} Stock: {topRated[1].StockQty,-3} ■
■  3. {topRated[2].ProductName,-15} ★ {topRated[2].Rating:F1} ■ ₹{topRated[2].Price:N0,-8} Stock: {topRated[2].StockQty,-3} ■
■  4. {topRated[3].ProductName,-15} ★ {topRated[3].Rating:F1} ■ ₹{topRated[3].Price:N0,-8} Stock: {topRated[3].StockQty,-3} ■
■  5. {topRated[4].ProductName,-15} ★ {topRated[4].Rating:F1} ■ ₹{topRated[4].Price:N0,-8} Stock: {topRated[4].StockQty,-3} ■

■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■

■  Price Distribution                                      ■
■  Budget (under 1,000)    : {_products.Where(item => item.Price < 1000).ToList().Count} products              ■
■  Mid (1,000-10,000)     : {_products.Where(item => item.Price >= 1000 && item.Price <= 10000).ToList().Count} products              ■
■  Premium (above 10,000)  : {_products.Where(item => item.Price > 10000).ToList().Count} products              ■

■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■

■ Most expensive per category :

    { listOfMostExpensiveProduct[0].Product.Category}        :     {listOfMostExpensiveProduct[0].Product.Price}     -    {listOfMostExpensiveProduct[0].Product.ProductName } 
    { listOfMostExpensiveProduct[1].Product.Category}        :     {listOfMostExpensiveProduct[1].Product.Price}     -    {listOfMostExpensiveProduct[1].Product.ProductName }
    { listOfMostExpensiveProduct[2].Product.Category}        :     {listOfMostExpensiveProduct[2].Product.Price}     -    {listOfMostExpensiveProduct[2].Product.ProductName }
    { listOfMostExpensiveProduct[3].Product.Category}        :     {listOfMostExpensiveProduct[3].Product.Price}     -    {listOfMostExpensiveProduct[3].Product.ProductName }
    { listOfMostExpensiveProduct[4].Product.Category}        :     {listOfMostExpensiveProduct[4].Product.Price}     -    {listOfMostExpensiveProduct[4].Product.ProductName }

■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■

■ Cheapest per category :

    { ListOfCheapestProduct[0].Product.Category}        :     {ListOfCheapestProduct[0].Product.Price}     -    {ListOfCheapestProduct[0].Product.ProductName }
    { ListOfCheapestProduct[1].Product.Category}        :     {ListOfCheapestProduct[1].Product.Price}     -    {ListOfCheapestProduct[1].Product.ProductName }
    { ListOfCheapestProduct[2].Product.Category}        :     {ListOfCheapestProduct[2].Product.Price}     -    {ListOfCheapestProduct[2].Product.ProductName }
    { ListOfCheapestProduct[3].Product.Category}        :     {ListOfCheapestProduct[3].Product.Price}     -    {ListOfCheapestProduct[3].Product.ProductName }
    { ListOfCheapestProduct[4].Product.Category}        :     {ListOfCheapestProduct[4].Product.Price}     -    {ListOfCheapestProduct[4].Product.ProductName }

■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
";

            Console.WriteLine(view);
            Console.WriteLine("■ Never-ordered products :\n");
            foreach(var product in naverOrderdProducts)
            {
                Console.WriteLine($"    {product.ProductName}\n");
            }
            Console.WriteLine($"\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■\n");

            Console.WriteLine($"\nProducts with perfect rating");
            foreach (var product in perfectRatedProducts)
            {
                Console.WriteLine($"    {product.ProductName} : {product.Rating}\n");
            }
            Console.WriteLine($"\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■\n");
            Console.WriteLine($@"
■  Stock Status  :      

    Critical (under 5)       : {critical} product 
    Low (5–19)               : {low} product        
    Healthy (20+)            : {healthy} product  

■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■

■  Total catalog value : {_products.Sum(p => p.Price * p.StockQty):N0}

■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■

");
        }
        public void ShowSalesAnalytics()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;

            var totalRevenue = _orders.Where(o => o.Status == OrderStatus.Confirmed).Sum(o => o.OrderAmount);
            var avgOrderValue =_orders.Average(o => o.OrderAmount);
            List<int> productIds = new List<int>();
            foreach ( var o in _orders)
            {
                o.Items.ForEach(i => productIds.Add(i.ProductId));
            };

            string salesView = $@"
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■                     SALES ANALYTICS                      ■
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■  Key Financials                                          ■
■  Total Revenue(All Time) : ₹{totalRevenue: N2}              
■  Avg Order Value(AOV)    : ₹{avgOrderValue: N2}";
            //■  Highest Order            : ₹{highestOrder?.OrderAmount:N0}
            //            (Cust ID: {highestOrder?.CustomerId}) 
            //■                                                          ■
            //■  Performance Metrics                                     ■
            //■  Best Selling Product: {bestSelling}                
            //■  Orders Placed Today: {ordersToday}
            //            orders
            //■  Weekly Revenue Trend: {trend}
            //            (vs Last Week)          
            //■  Cancellation Rate        : {cancelRate: F1}%
            //■                                                          ■
            //■  Order Status Breakdown                                  ■
            //■  Pending: {orders.Count(o => o.Status == OrderStatus.Pending),-2} | Shipped: {orders.Count(o => o.Status == OrderStatus.Shipped),-2} | Delivered: {orders.Count(o => o.Status == OrderStatus.Delivered),-2}   ■
            //■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■;

            Console.WriteLine(salesView);

            var mostAppearsProductCount = productIds.GroupBy(i => i).Select(j => new
            {
                ProductId = j.Key,
                Count = j.Count()
            }).Max(k => k.Count);

            var bestSellingProductIds = productIds.GroupBy(i => i).Select(j => new
            {
                ProductId = j.Key,
                Count = j.Count()
            }).Where(k => k.Count == mostAppearsProductCount).ToList();

            bestSellingProductIds.ForEach(p => Console.WriteLine($"\n■ Best Selling Product : { _productDictionary[p.ProductId].ProductName} (ID: {p.ProductId}) - Sold {p.Count} times"));

            Console.WriteLine($"\nRevenue by category :— ");
            var orderItems = _orders.Select(i => i.Items).ToList();
            Dictionary<ProductCategory, Decimal> revenueByCategory = new Dictionary<ProductCategory, Decimal>() { };

            foreach (var i in orderItems)
            {
                foreach(var j in i)
                {
                    if (revenueByCategory.ContainsKey(_productDictionary[j.ProductId].Category))
                    {
                        revenueByCategory[_productDictionary[j.ProductId].Category] += _productDictionary[j.ProductId].Price * j.Quantity;
                    }
                    else
                    {
                        revenueByCategory.Add(_productDictionary[j.ProductId].Category, _productDictionary[j.ProductId].Price * j.Quantity);
                    }
                }
            }
            revenueByCategory.ToList().ForEach(p => Console.WriteLine($"■ Category {p.Key} : Subtotals of all Orders {p.Value:N2} "));

            var highestSingleOrder = _orderDictionary.ToList().SelectMany(x => x.Value).OrderByDescending(o => o.OrderAmount).FirstOrDefault();
            var CustomerName = _user.Where(i => i.CustomerId == highestSingleOrder.CustomerId).Select(j => j.Name).FirstOrDefault();

            Console.WriteLine($"\n■ Highest Single Order : {highestSingleOrder.OrderAmount:N2} (Order ID: {highestSingleOrder.OrderId}, Customer Name: {CustomerName}");

            Console.WriteLine($"\n■ Orders by status : ");
            var orderStatusCount = _orders.GroupBy(i => i.Status).Select(j => new
            {
                Status = j.Key,
                Count = j.Count()
            }).ToList();
            foreach (var orderData in orderStatusCount)
            {
                Console.WriteLine($"    {orderData.Status,-15} Count {orderData.Count,-5}");
            }

            Console.WriteLine($"\n■ Orders placed today —");
            var ordersToday = _orders.Where(o => o.OrderDate.Date == DateTime.Now.Date).ToList();
            foreach (var item in ordersToday)
            {
                Console.WriteLine($"    OrderId {item.OrderId} CustomerId {item.CustomerId} OrderAmout {item.OrderAmount} ");
            };

            // ── Weekly trend using WeeklySales record (last 4 weeks) ──────────
            Console.WriteLine($"\n■ Weekly Revenue Trend (last 4 weeks) —");

            // Step 1: collect raw (WeekStart, Revenue, OrderCount) for 4 weeks
            var rawWeeks = Enumerable.Range(0, 4)
                .Select(weeksAgo =>
                {
                    DateTime weekStart = DateTime.Now.Date.AddDays(-(weeksAgo * 7));
                    DateTime weekEnd   = weekStart.AddDays(7);
                    var weekOrders     = _orders
                        .Where(o => o.OrderDate >= weekStart && o.OrderDate < weekEnd)
                        .ToList();
                    return (WeekStart: weekStart,
                            Revenue:   weekOrders.Sum(o => o.OrderAmount),
                            Count:     weekOrders.Count);
                })
                .OrderBy(w => w.WeekStart)
                .ToList();

            // Step 2: project into WeeklySales records with ChangePercent
            List<WeeklySales> weeklyTrend = rawWeeks
                .Select((w, idx) =>
                {
                    decimal prevRevenue = idx > 0 ? rawWeeks[idx - 1].Revenue : 0m;
                    decimal change      = prevRevenue == 0
                                         ? 0m
                                         : (w.Revenue - prevRevenue) / prevRevenue * 100m;
                    return new WeeklySales(w.WeekStart, w.Revenue, w.Count, change);
                })
                .ToList();

            Console.WriteLine($"  {"Week Starting",-14} {"Revenue",14} {"Orders",8} {"vs Prev Week",14}");
            Console.WriteLine("  " + new string('─', 54));
            foreach (var ws in weeklyTrend)
            {
                string arrow = ws.ChangePercent > 0 ? "▲" : ws.ChangePercent < 0 ? "▼" : "─";
                Console.WriteLine(
                    $"  {ws.WeekStart:dd-MMM-yyyy}     {"₹" + ws.Revenue.ToString("N0"),12} {ws.OrderCount,8}   {arrow} {Math.Abs(ws.ChangePercent),6:F1}%");
            }

            Console.WriteLine($"\n■ Cancellation Rate : {(decimal)_orders.Count(o => o.Status == OrderStatus.Cancelled) / _orders.Count * 100:N2}%");

            Console.ResetColor();
        }

        public void ShowCategoryInsights() 
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;

            decimal totalCatalogValue = _products.Sum(p => p.Price * p.StockQty);

            List<CategorySummary> productCountbyCategory = _products
                .GroupBy(p => p.Category)
                .Select(g => new CategorySummary(
                    Category:     g.Key,
                    ProductCount: g.Count(),
                    Revenue:      g.Sum(p => p.Price * p.StockQty),
                    AvgPrice:     g.Average(p => p.Price),
                    SharePct:     totalCatalogValue == 0 ? 0
                                  : g.Sum(p => p.Price * p.StockQty) / totalCatalogValue * 100
                ))
                .ToList();

            string categoryView = $@"
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■                                CATEGORY BREAKDOWN                          ■
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■ {"Category",-15} ■ {"Products",-15} ■ {"Revenue",-15} ■ {"Avg Price",-15} ■ {"Share %"} ■
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■";
            Console.WriteLine(categoryView);
            productCountbyCategory.ForEach(cs => Console.WriteLine(
                $"■ {cs.Category,-15} ■ {cs.ProductCount,-15} ■ {cs.Revenue,-15:N0} ■ {cs.AvgPrice.ToString("N2"),-15} ■ {cs.SharePct.ToString("N2")}"));

            var highestAvgRatingCategory = _products.GroupBy(i => i.Category)
                .Select(j => new {
                    Category = j.Key,
                    Rating = j.Average(p => p.Rating)
                }).OrderByDescending(k => k.Rating).FirstOrDefault();

            var mostStockedCategory = _products.GroupBy(i => i.Category)
                .Select(j => new
                {
                    Category = j.Key,
                    CategoryWiseStock = j.Sum(p => p.StockQty)
                })
                .OrderByDescending(k => k.CategoryWiseStock).FirstOrDefault();

            Console.WriteLine($"\n■ Category with Highest Average Rating :- {highestAvgRatingCategory.Category,-5} and Rating {highestAvgRatingCategory.Rating,-5}");
            Console.WriteLine($"\n■ Category with most stock :- {mostStockedCategory.Category,-5} and Stock {mostStockedCategory.CategoryWiseStock,-5}");

            Console.ResetColor();
        }

        public void ShowCustomerAnalytics()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;

            List<CustomerSummary> top3Customers = _orders
                .GroupBy(i => i.CustomerId)
                .Select(j =>
                {
                    int     id      = j.Key;
                    int     orders  = j.Count();
                    decimal spent   = j.Sum(o => o.OrderAmount);
                    string  name    = _user.FirstOrDefault(u => u.CustomerId == id)?.Name ?? $"Customer {id}";
                    string  tier    = spent >= 100000m ? "Platinum"
                                    : spent >=  50000m ? "Gold"
                                    : spent >=  20000m ? "Silver"
                                    :                    "Bronze";
                    return new CustomerSummary(id, name, orders, spent, tier);
                })
                .OrderByDescending(cs => cs.TotalSpent)
                .ToList();

            string customerView = $@"
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■                   CUSTOMER ANALYTICS                     ■
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■  Top 3 Spenders                                          ■
■  1. {top3Customers[0].Name,-20} | Orders: {top3Customers[0].TotalOrders,-2} | Spent: ₹{top3Customers[0].TotalSpent,-10:N2} | {top3Customers[0].Tier} ■
■  2. {top3Customers[1].Name,-20} | Orders: {top3Customers[1].TotalOrders,-2} | Spent: ₹{top3Customers[1].TotalSpent,-10:N2} | {top3Customers[1].Tier} ■
■  3. {top3Customers[2].Name,-20} | Orders: {top3Customers[2].TotalOrders,-2} | Spent: ₹{top3Customers[2].TotalSpent,-10:N2} | {top3Customers[2].Tier} ■
";
            Console.WriteLine(customerView);
            Console.WriteLine($"\n■  Loyal Customer :");
            var loyalCustomers = top3Customers.Where(c => c.TotalOrders > 2).ToList();
            foreach(var c in loyalCustomers)
            {
                Console.WriteLine($"\n      {c.Name,-20} | Orders: {c.TotalOrders,-2} | Tier: {c.Tier}");
            }
            Console.WriteLine($"\n■   One-Time Buyers :");
            var oneTimeBuyers = top3Customers.Where(c => c.TotalOrders == 1).ToList();
            foreach (var c in oneTimeBuyers)
            {
                Console.WriteLine($"\n      {c.Name,-20} | Orders: {c.TotalOrders,-2} | Tier: {c.Tier}");
            }
            Console.WriteLine($"\n■  Customer lifetime value :");
            var customerLifetimeValue = _orderDictionary.Select(c => new
            {
                Id = c.Key,
                CustomerLifetimeValue = c.Value.Sum(o => o.OrderAmount)
            }).ToList();
            foreach (var c in customerLifetimeValue)
            {
                Console.WriteLine($"\n      CustomerID: {c.Id,-3} | Lifetime Value: ₹{c.CustomerLifetimeValue:N2}");
            }

            //add payment method in Order model to implement this
            Console.WriteLine($"\n■  Most popular payment method :");

            Console.WriteLine($"\n■  Customers with pending orders :");
            var customerWithPendingStatusOrder = _orderDictionary.Select(c => new
            {
                Id = c.Key,
                Status = c.Value.Where(o => o.Status == OrderStatus.Pending),
            }).ToList();
            foreach(var c in customerWithPendingStatusOrder)
            {
                Console.WriteLine($"\n      CustomerID: {c.Id,-3} | Pending Orders: {c.Status.Count()}");
            }
            
    Console.ResetColor();
        }

        // ── 1. Dead Stock ──────────────────────────────────────────────────────
        private void ShowDeadStock()
        {
            DateTime cutoff = DateTime.Now.AddDays(-30);

            var orderedProductIds = _orders
                .SelectMany(o => o.Items)
                .Select(i => i.ProductId)
                .ToHashSet();

            var deadStock = _products
                .Where(p => p.AddedAt <= cutoff && !orderedProductIds.Contains(p.ProductId))
                .OrderBy(p => p.AddedAt)
                .ToList();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.WriteLine("■                      DEAD STOCK REPORT                   ■");
            Console.WriteLine("■   (Added > 30 days ago  AND  zero orders)                ■");
            Console.WriteLine("■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■\n");

            if (!deadStock.Any())
            {
                Console.WriteLine("  ✓ No dead stock found.\n");
            }
            else
            {
                Console.WriteLine($"  {"ID",-6} {"Name",-30} {"Category",-14} {"Price",10}  {"Stock",7}  {"Added On",-12}");
                Console.WriteLine("  " + new string('─', 82));
                foreach (var p in deadStock)
                {
                    Console.WriteLine($"  {p.ProductId,-6} {p.ProductName,-30} {p.Category,-14} {"₹" + p.Price.ToString("N0"),10}  {p.StockQty,7}  {p.AddedAt:dd-MMM-yyyy}");
                }
                Console.WriteLine("  " + new string('─', 82));
                Console.WriteLine($"\n  Total dead-stock items : {deadStock.Count}");
                Console.WriteLine($"  Locked capital         : ₹{deadStock.Sum(p => p.Price * p.StockQty):N0}");
            }

            Console.WriteLine("\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.ResetColor();
        }

        // ── 2. Stock Value by Category ─────────────────────────────────────────
        private void ShowStockValueByCategory()
        {
            decimal grandTotal = _products.Sum(p => p.Price * p.StockQty);

            List<CategorySummary> summary = _products
                .GroupBy(p => p.Category)
                .Select(g =>
                {
                    decimal rev = g.Sum(p => p.Price * p.StockQty);
                    return new CategorySummary(
                        Category:     g.Key,
                        ProductCount: g.Count(),
                        Revenue:      rev,
                        AvgPrice:     g.Average(p => p.Price),
                        SharePct:     grandTotal == 0 ? 0m : rev / grandTotal * 100m
                    );
                })
                .OrderByDescending(cs => cs.Revenue)
                .ToList();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.WriteLine("■                        STOCK VALUE BY CATEGORY                           ■");
            Console.WriteLine("■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■\n");
            Console.WriteLine($"  {"Category",-14} {"Products",10} {"Avg Price",12} {"Stock Value",14} {"Share %",9}");
            Console.WriteLine("  " + new string('─', 63));

            foreach (var cs in summary)
            {
                Console.WriteLine(
                    $"  {cs.Category,-14} {cs.ProductCount,10} " +
                    $"{"₹" + cs.AvgPrice.ToString("N0"),12} {"₹" + cs.Revenue.ToString("N0"),14} {cs.SharePct,8:F1}%");
            }

            Console.WriteLine("  " + new string('─', 63));
            Console.WriteLine($"  {"GRAND TOTAL",-14} {"",10} {"",12} {"₹" + grandTotal.ToString("N0"),14}");
            Console.WriteLine("\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.ResetColor();
        }

        // ── 3. Fastest Moving Products (last 7 days) ───────────────────────────
        private void ShowFastestMovingProducts()
        {
            DateTime since7Days = DateTime.Now.AddDays(-7);

            // Build last-period order counts (days 14–7 ago) for rank-change calculation
            DateTime since14Days = DateTime.Now.AddDays(-14);
            var prevPeriodCounts = _orders
                .Where(o => o.OrderDate >= since14Days && o.OrderDate < since7Days)
                .SelectMany(o => o.Items)
                .GroupBy(i => i.ProductId)
                .ToDictionary(g => g.Key, g => g.Count());

            // Build current-period ranked list
            var currentRanked = _orders
                .Where(o => o.OrderDate >= since7Days)
                .SelectMany(o => o.Items)
                .GroupBy(i => i.ProductId)
                .OrderByDescending(g => g.Count())
                .Select((g, idx) => (ProductId: g.Key, Rank: idx + 1, Score: (double)g.Count(),
                                     UnitsSold: g.Sum(i => i.Quantity)))
                .ToList();

            // Build previous-period ranking to compute Change
            var prevRanked = prevPeriodCounts
                .OrderByDescending(kv => kv.Value)
                .Select((kv, idx) => (ProductId: kv.Key, PrevRank: idx + 1))
                .ToDictionary(x => x.ProductId, x => x.PrevRank);

            List<ProductRankEntry> fastMovers = currentRanked
                .Select(item =>
                {
                    _productDictionary.TryGetValue(item.ProductId, out var prod);
                    string name = prod?.ProductName ?? $"Product {item.ProductId}";
                    int change  = prevRanked.TryGetValue(item.ProductId, out int pr)
                                  ? pr - item.Rank   // positive = moved up
                                  : 0;               // 0 = new entrant
                    return new ProductRankEntry(item.Rank, item.ProductId, name, item.Score, change);
                })
                .ToList();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.WriteLine("■               FASTEST MOVING PRODUCTS  (Last 7 Days)               ■");
            Console.WriteLine("■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■\n");

            if (!fastMovers.Any())
            {
                Console.WriteLine("  No orders in the last 7 days.\n");
            }
            else
            {
                Console.WriteLine($"  {"Rank",-6} {"Change",-8} {"ID",-6} {"Product Name",-30} {"Category",-14} {"Orders (Score)",14}");
                Console.WriteLine("  " + new string('─', 82));
                foreach (var entry in fastMovers)
                {
                    _productDictionary.TryGetValue(entry.ProductId, out var p);
                    string changeStr = entry.Change > 0 ? $"▲ {entry.Change}"
                                     : entry.Change < 0 ? $"▼ {Math.Abs(entry.Change)}"
                                     : "  NEW";
                    string category = p?.Category.ToString() ?? "—";
                    Console.WriteLine(
                        $"  {entry.Rank,-6} {changeStr,-8} {entry.ProductId,-6} {entry.Name,-30} {category,-14} {entry.Score,14:F0}");
                }
                Console.WriteLine("  " + new string('─', 82));
            }

            Console.WriteLine("\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.ResetColor();
        }

        // ── 4. Slow Moving Products (< 2 orders in last 30 days) ──────────────
        private void ShowSlowMovingProducts()
        {
            DateTime since30Days = DateTime.Now.AddDays(-30);

            var recentOrderCounts = _orders
                .Where(o => o.OrderDate >= since30Days)
                .SelectMany(o => o.Items)
                .GroupBy(i => i.ProductId)
                .ToDictionary(g => g.Key, g => g.Count());

            List<ProductRankEntry> slowMovers = _products
                .Where(p =>
                {
                    recentOrderCounts.TryGetValue(p.ProductId, out int c);
                    return c < 2;
                })
                .OrderBy(p =>
                {
                    recentOrderCounts.TryGetValue(p.ProductId, out int c);
                    return c;
                })
                .ThenByDescending(p => p.StockQty)
                .Select((p, idx) =>
                {
                    recentOrderCounts.TryGetValue(p.ProductId, out int count);
                    return new ProductRankEntry(
                        Rank:      idx + 1,
                        ProductId: p.ProductId,
                        Name:      p.ProductName,
                        Score:     count,          
                        Change:    0               
                    );
                })
                .ToList();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.WriteLine("■         SLOW MOVING PRODUCTS  (< 2 orders in last 30 days)         ■");
            Console.WriteLine("■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■\n");

            if (!slowMovers.Any())
            {
                Console.WriteLine("  ✓ All products have at least 2 orders in the last 30 days.\n");
            }
            else
            {
                Console.WriteLine($"  {"Rank",-6} {"ID",-6} {"Product Name",-30} {"Category",-14} {"Price",10} {"Stock",7} {"Orders (30d)",13}");
                Console.WriteLine("  " + new string('─', 90));
                foreach (var entry in slowMovers)
                {
                    _productDictionary.TryGetValue(entry.ProductId, out var p);
                    string category = p?.Category.ToString() ?? "—";
                    string price    = p != null ? "₹" + p.Price.ToString("N0") : "—";
                    int    stock    = p?.StockQty ?? 0;
                    Console.WriteLine(
                        $"  {entry.Rank,-6} {entry.ProductId,-6} {entry.Name,-30} {category,-14} {price,10} {stock,7} {entry.Score,13:F0}");
                }
                Console.WriteLine("  " + new string('─', 90));
                Console.WriteLine($"\n  Slow-moving product count : {slowMovers.Count}");
            }

            Console.WriteLine("\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.ResetColor();
        }

        private void ExportInventoryReport()
        {
            var sb = new StringBuilder();
            const string border  = "╔══════════════════════════════════════════════════════════════════════════════════╗";
            const string divider = "╠══════════════════════════════════════════════════════════════════════════════════╣";
            const string footer  = "╚══════════════════════════════════════════════════════════════════════════════════╝";
            const string colLine = "├──────────┬──────────────────────────┬──────────────┬───────────┬────────┬──────────────┤";
            const string colEnd  = "└──────────┴──────────────────────────┴──────────────┴───────────┴────────┴──────────────┘";

            sb.AppendLine(border);
            sb.AppendLine($"║{"SHOPSMART — FULL INVENTORY REPORT",52}{"Generated: " + DateTime.Now.ToString("dd-MMM-yyyy HH:mm"),30}║");
            sb.AppendLine(divider);
            sb.AppendLine($"║  Total Products : {_products.Count,-8}  Total Stock Value : ₹{_products.Sum(p => p.Price * p.StockQty):N0,-20}                  ║");
            sb.AppendLine(footer);
            sb.AppendLine();

            sb.AppendLine(colLine);
            sb.AppendLine(
                $"│ {"Prod. ID",-8} │ {"Name",-24} │ {"Category",-12} │ {"Price",9} │ {"Stock",6} │ {"Stock Value",12} │");
            sb.AppendLine(colLine);

            var sorted = _products
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.Price)
                .ToList();

            ProductCategory? lastCategory = null;
            decimal categoryValue = 0m;

            foreach (var p in sorted)
            {
                if (lastCategory.HasValue && p.Category != lastCategory)
                {
                    sb.AppendLine($"│ {"",8} │ {"  Subtotal → " + lastCategory,-24} │ {"",12} │ {"",9} │ {"",6} │ {"₹" + categoryValue.ToString("N0"),12} │");
                    sb.AppendLine(colLine);
                    categoryValue = 0m;
                }

                decimal stockValue = p.Price * p.StockQty;
                categoryValue += stockValue;
                lastCategory   = p.Category;

                sb.AppendLine(
                    $"│ {p.ProductId,-8} │ {p.ProductName,-24} │ {p.Category,-12} │ {"₹" + p.Price.ToString("N0"),9} │ {p.StockQty,6} │ {"₹" + stockValue.ToString("N0"),12} │");
            }

            if (lastCategory.HasValue)
            {
                sb.AppendLine($"│ {"",8} │ {"  Subtotal → " + lastCategory,-24} │ {"",12} │ {"",9} │ {"",6} │ {"₹" + categoryValue.ToString("N0"),12} │");
            }

            sb.AppendLine(colEnd);
            sb.AppendLine();
            sb.AppendLine($"  Grand Total Stock Value : ₹{_products.Sum(p => p.Price * p.StockQty):N0}");
            sb.AppendLine($"  Report generated on    : {DateTime.Now:dddd, dd MMMM yyyy  HH:mm:ss}");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.WriteLine("■              INVENTORY REPORT (StringBuilder Export)      ■");
            Console.WriteLine("■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■\n");
            Console.WriteLine(sb.ToString());
            Console.ResetColor();
        }

        public void ShowInventoryMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- INVENTORY MANAGEMENT DASHBOARD ---");
                Console.WriteLine("1. Reorder Alert (Stock < 10)");
                Console.WriteLine("2. Overstock Alert (Stock > 100 & No Recent Orders)");
                Console.WriteLine("3. Dead Stock (> 30 Days & 0 Orders)");
                Console.WriteLine("4. Stock Value by Category");
                Console.WriteLine("5. Fastest Moving (Last 7 Days)");
                Console.WriteLine("6. Slow Moving (Last 30 Days)");
                Console.WriteLine("7. Export Inventory Report (StringBuilder)");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Select an option: ");
            
            int choice = Convert.ToInt32(Console.ReadLine());
            try
            {
                switch (choice)
                {
                    case 0:
                        return;
                    case 1:
                        Console.Clear();
                        var productswithLessStock = _products.Where(p => p.StockQty < 10).OrderByDescending(i => i.StockQty);
                        Console.WriteLine($"-------------------------------------------------------------------------------\n");
                        foreach (var item in productswithLessStock)
                        {
                            Console.WriteLine($"\nProductName : {item.ProductName} with less Stock : {item.StockQty}\n"); 
                        }
                        Console.WriteLine($"-------------------------------------------------------------------------------\n");
                        break;
                    case 2:
                        Console.Clear();
                        var notRecentlyorderedProducts = _orders.Where(p => p.OrderDate < DateTime.Now.AddDays(-15)).SelectMany(p => p.Items).Select(i => i.ProductId).Distinct().ToList();
                        var productswithMoreStock = _products.Where(p => p.StockQty > 100).OrderByDescending(i => i.StockQty > 10 && !notRecentlyorderedProducts.Contains(i.ProductId)).ToList();
                        Console.WriteLine($"-------------------------------------------------------------------------------\n");
                        foreach (var item in productswithMoreStock)
                        {
                            Console.WriteLine($"\nProductName : {item.ProductName} with less Stock : {item.StockQty}\n");
                        }
                        Console.WriteLine($"-------------------------------------------------------------------------------\n");
                        break;
                    case 3:
                        Console.Clear();
                        ShowDeadStock();
                        break;
                    case 4:
                        Console.Clear();
                        ShowStockValueByCategory();
                        break;
                    case 5:
                        Console.Clear();
                        ShowFastestMovingProducts();
                        break;
                    case 6:
                        Console.Clear();
                        ShowSlowMovingProducts();
                        break;
                    case 7:
                        Console.Clear();
                        ExportInventoryReport();
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please select 0–7.");
                        break;
                }
            }
            catch
            {

            }
            }
        }

        public void ShowCustomQueryBuilder()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
■              CUSTOM QUERY BUILDER                        ■
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■");
            Console.ResetColor();

            IEnumerable<Product> query = _products;

            Console.WriteLine("\nFilter by:");
            Console.WriteLine("  1. Category");
            Console.WriteLine("  2. Price Range");
            Console.WriteLine("  3. Stock Level");
            Console.WriteLine("  4. Rating");
            Console.WriteLine("  5. None (all products)");
            Console.Write("Choice: ");

            string filterDesc = "All Products";   

            switch (ReadInt())
            {
                case 1:
                    Console.WriteLine("\nCategories: 1.Electronics  2.Clothing  3.Food  4.Books  5.Other");
                    Console.Write("Choice: ");
                    ProductCategory cat = ReadInt() switch
                    {
                        1 => ProductCategory.Electronics,
                        2 => ProductCategory.Clothing,
                        3 => ProductCategory.Food,
                        4 => ProductCategory.Books,
                        _ => ProductCategory.Other
                    };
                    query      = query.Where(p => p.Category == cat);
                    filterDesc = $"Category = {cat}";
                    break;

                case 2:
                    Console.Write("Min price: ₹");
                    decimal minPrice = ReadDecimal();
                    Console.Write("Max price: ₹");
                    decimal maxPrice = ReadDecimal();
                    query      = query.Where(p => p.Price >= minPrice && p.Price <= maxPrice);
                    filterDesc = $"Price ₹{minPrice:N0}–₹{maxPrice:N0}";
                    break;

                case 3:
                    Console.WriteLine("\nStock level:");
                    Console.WriteLine("  1. Critical  (< 5)");
                    Console.WriteLine("  2. Low       (5–19)");
                    Console.WriteLine("  3. Healthy   (20+)");
                    Console.WriteLine("  4. Out of Stock (= 0)");
                    Console.Write("Choice: ");
                    (query, filterDesc) = ReadInt() switch
                    {
                        1 => (query.Where(p => p.StockQty > 0 && p.StockQty < 5),  "Stock = Critical (<5)"),
                        2 => (query.Where(p => p.StockQty >= 5 && p.StockQty < 20), "Stock = Low (5–19)"),
                        3 => (query.Where(p => p.StockQty >= 20),                   "Stock = Healthy (20+)"),
                        4 => (query.Where(p => p.StockQty == 0),                    "Stock = Out of Stock"),
                        _ => (query,                                                 "All Stocks")
                    };
                    break;

                case 4:
                    Console.Write("Minimum rating (e.g. 4.0): ");
                    double minRating = double.TryParse(Console.ReadLine(), out double r) ? r : 0.0;
                    query      = query.Where(p => p.Rating >= minRating);
                    filterDesc = $"Rating ≥ {minRating:F1}";
                    break;

                default:
                    break;
            }

            Console.WriteLine("\nSort by:");
            Console.WriteLine("  1. Price");
            Console.WriteLine("  2. Rating");
            Console.WriteLine("  3. Name");
            Console.WriteLine("  4. Stock");
            Console.Write("Choice: ");
            int sortField = ReadInt();

            Console.WriteLine("\nOrder:");
            Console.WriteLine("  1. Ascending");
            Console.WriteLine("  2. Descending");
            Console.Write("Choice: ");
            bool descending = ReadInt() == 2;

            string sortDesc;
            query = (sortField, descending) switch
            {
                (1, false) => Assign(query.OrderBy(p => p.Price),              out sortDesc, "Price ASC"),
                (1, true)  => Assign(query.OrderByDescending(p => p.Price),    out sortDesc, "Price DESC"),
                (2, false) => Assign(query.OrderBy(p => p.Rating),             out sortDesc, "Rating ASC"),
                (2, true)  => Assign(query.OrderByDescending(p => p.Rating),   out sortDesc, "Rating DESC"),
                (3, false) => Assign(query.OrderBy(p => p.ProductName),        out sortDesc, "Name ASC"),
                (3, true)  => Assign(query.OrderByDescending(p => p.ProductName), out sortDesc, "Name DESC"),
                (4, false) => Assign(query.OrderBy(p => p.StockQty),           out sortDesc, "Stock ASC"),
                (4, true)  => Assign(query.OrderByDescending(p => p.StockQty), out sortDesc, "Stock DESC"),
                _          => Assign(query.OrderBy(p => p.ProductId),          out sortDesc, "ID ASC"),
            };

            Console.WriteLine("\nShow:");
            Console.WriteLine("  1. Top 5");
            Console.WriteLine("  2. Top 10");
            Console.WriteLine("  3. All");
            Console.Write("Choice: ");
            (query, string limitDesc) = ReadInt() switch
            {
                1 => (query.Take(5),  "Top 5"),
                2 => (query.Take(10), "Top 10"),
                _  => (query,         "All"),
            };

            List<Product> results = query.ToList();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\n=== QUERY RESULTS ({limitDesc} by {sortDesc}, {filterDesc}) ===\n");
            Console.ResetColor();

            if (!results.Any())
            {
                Console.WriteLine("  No products matched your query.\n");
                return;
            }

            Console.WriteLine(results.ToFormattedTable().ToString());
        }

        private static IEnumerable<Product> Assign(
            IEnumerable<Product> source,
            out string label,
            string value)
        {
            label = value;
            return source;
        }

        private static int     ReadInt()     => int.TryParse(Console.ReadLine(), out int v)     ? v  : 0;
        private static decimal ReadDecimal() => decimal.TryParse(Console.ReadLine(), out decimal v) ? v : 0m;
    }
}

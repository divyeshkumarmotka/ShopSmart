using ShopSmart.Helpers;
using ShopSmart.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace ShopSmart.Extension
{
    
    public static class Extension
    {
        public static List<Product> InStock(this List<Product> products)
        {
                return products.Where(p => p.IsAvailable).ToList();
        }
        public static List<Product> ByCategory(this List<Product> products , ProductCategory category)
        {
                return products.Where(p => p.Category == category).ToList();
        }

        public static List<Product> PremiumOnly(this List<Product> products)
        {
                return products.Where(p => p.Price >= 10000m).ToList();
        }
        public static decimal TotalStockValue(this List<Product> products) 
        {
            decimal TotalStockValue = 0m;
            foreach (var a in products)
            {
                TotalStockValue += a.Price * a.StockQty;
            }
            return TotalStockValue;
        }

        public static StringBuilder ToFormattedTable(this List<Product> list)
        {
            StringBuilder table = new StringBuilder();
                const string line = "─────────────────────────────────────────────────────────────────────────────────────────";
            table.AppendLine(line);
            table.AppendLine($" {"#",-4} {"ID",-5} {"Name",-30} {"Category",-13} {"Price",10} {"Stock",7} {"Rating",7}  Status");
            table.AppendLine(line);

            for (int i = 0; i < list.Count; i++)
            {
                var p = list[i];
                string status = p.StockQty switch
                {
                    0 => "OUT OF STOCK",
                    < 5 => "CRITICAL",
                    < 20 => "LOW",
                    _ => "HEALTHY"
                };
                table.AppendLine(
                    $" {i + 1,-4} {p.ProductId,-5} {p.ProductName,-30} {p.Category,-13} " +
                    $"{p.Price,10} {p.StockQty,7} {p.Rating,7:0.0}  {status}");
            }

            table.AppendLine(line);
            table.AppendLine($" {"TOTAL",-52} StockValue: {list.TotalStockValue()}");
            table.AppendLine(line);

            return table;
        }

        public static decimal RevenueThisMonth(this List<Order> order)
        {
            return order.Where(o => o.OrderDate > DateTime.Now.AddMonths(-1)).Sum(o=>o.OrderAmount);
        }

        public static List<Order> ByCustomer( this List<Order> order ,int customerId)
        {
            return order.Where(o => o.CustomerId == customerId).ToList();
        }


        public static String ToRupees(this decimal amount)
        {
            return amount.ToString("N2", new CultureInfo("en-IN"));
        }
        public static String ToPercentage(this decimal value)
        {
            return value.ToString("P2", CultureInfo.InvariantCulture);
        }
    }
}

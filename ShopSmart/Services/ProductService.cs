using System.Text;
using ShopSmart.Helpers;
using ShopSmart.Interfaces;
using ShopSmart.Models;
using ShopSmart.Models.Exceptions;

namespace ShopSmart.Services
{
    public class ProductService : IPriceable, IExportable
    {
        private readonly ProductCatalog _catalog;
        private readonly DataService    _data;

        public ProductService(ProductCatalog catalog, DataService data)
        {
            _catalog = catalog;
            _data    = data;
        }

        public int Count => _catalog.Count;

        // Persistence
        public async Task LoadAsync()
        {
            var loaded = await _data.LoadAsync<List<ShopSmart.Models.ProductDto>>("products.json");
            if (loaded.Count > 0)
            {
                _catalog.LoadFromDtos(loaded);
            }
            else
            {
                // First launch — seed and save
                await SaveAsync();
            }
        }

        public async Task SaveAsync()
        {
            var dtos = _catalog.Products.Select(ProductDto.FromProduct).ToList();
            await _data.SaveAsync("products.json", dtos);
            await _data.LogActivityAsync("PRODUCT_SAVE", $"{dtos.Count} products saved");
        }

        public void DisplayAllProducts()
        {
            NotificationService.Notify("Loading all products...", NotificationType.Info);
            PrintHeader();
            foreach (var product in _catalog)
                product.DisplayRow();
            Console.ResetColor();
        }

        public void DisplayStockHealth()
        {
            decimal totalValue = _catalog.CalculateTotalStockValue();
            int totalCount     = _catalog.Count;
            int lowStock       = _catalog.Count(p => p.StockQty < PriceHelper.LowStockThreshold && p.IsAvailable);
            int outOfStock     = _catalog.Count(p => !p.IsAvailable);

            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"  Total Products    : {totalCount}");
            Console.WriteLine($"  Total Stock Value : Rs{totalValue:N0}");
            Console.WriteLine($"  Low Stock (<{PriceHelper.LowStockThreshold})   : {lowStock} product(s)");
            Console.WriteLine($"  Out of Stock      : {outOfStock} product(s)");
            Console.WriteLine(new string('-', 60));
        }

        public Product GetProductById(int productId)
        {
            var product = _catalog.FindById(productId);
            if (product is null) throw new ProductNotFoundException(productId);
            return product;
        }

        public void DisplayByCategory(ProductCategory category)
        {
            var results = _catalog.FindByCategory(category);
            PrintHeader();
            results.ForEach(p => p.DisplayRow());
            Console.ResetColor();
            NotificationService.Notify($"{results.Count} product(s) found in '{category}'.", NotificationType.Info);
        }

        public void SearchByName(string term)
        {
            var results = _catalog.SearchByName(term);
            PrintHeader();
            results.ForEach(p => p.DisplayRow());
            Console.ResetColor();
            NotificationService.Notify($"{results.Count} product(s) matched '{term}'.", NotificationType.Info);
        }

        public void SearchByPriceRange(decimal min, decimal max)
        {
            var results = _catalog.SearchByPriceRange(min, max);
            PrintHeader();
            results.ForEach(p => p.DisplayRow());
            Console.ResetColor();
            NotificationService.Notify($"{results.Count} product(s) in range Rs{min:N0}-Rs{max:N0}.", NotificationType.Info);
        }

        public void DisplaySorted(SortField field)
        {
            var sorted = field == SortField.PriceAsc ? _catalog.SortDefault() : _catalog.SortWith(field);
            PrintHeader();
            sorted.ForEach(p => p.DisplayRow());
            Console.ResetColor();
        }

        public void AddProduct(User user, Product product)
        {
            EnforceAdminRole(user, "Add Product");
            _catalog.AddProduct(product);
            _ = _data.LogActivityAsync("PRODUCT_ADD", $"Added: {product.ProductName} (ID:{product.ProductId}) Price:{product.Price}");
            _ = SaveAsync();
        }

        public void UpdateProduct(User user, Product updatedProduct)
        {
            EnforceAdminRole(user, "Update Product");
            _catalog.UpdateProduct(updatedProduct);
            _ = _data.LogActivityAsync("PRODUCT_EDIT", $"Updated: {updatedProduct.ProductName} (ID:{updatedProduct.ProductId})");
            _ = SaveAsync();
        }

        public void RemoveProduct(User user, int productId)
        {
            EnforceAdminRole(user, "Remove Product");
            bool removed = _catalog.RemoveProduct(productId);
            if (!removed) throw new ProductNotFoundException(productId);
            _ = _data.LogActivityAsync("PRODUCT_EDIT", $"Removed product ID:{productId}");
            _ = SaveAsync();
        }

        public void UpdateStock(int productId, int newQty)
        {
            var p = _catalog.FindById(productId);
            if (p is null) return;
            int old = p.StockQty;
            p.StockQty = newQty;
            _ = _data.LogActivityAsync("STOCK_UPDATE", $"{p.ProductName} (ID:{productId}) Stock: {old} -> {newQty}");
            _ = SaveAsync();
        }

        // IExportable
        public void ExportToFile(string path)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, GenerateReport(), System.Text.Encoding.UTF8);
                NotificationService.Notify($"Products exported to {path}", NotificationType.Success);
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
            sb.AppendLine("         SHOPMART PRODUCT REPORT");
            sb.AppendLine($"         Generated: {DateTime.Now:dd-MMM-yyyy HH:mm}");
            sb.AppendLine("===============================================");
            sb.AppendLine($"{"ID",-10}{"Name",-28}{"Category",-15}{"Price",-12}{"Stock",-8}{"Rating"}");
            sb.AppendLine(new string('-', 80));
            foreach (var p in _catalog)
                sb.AppendLine($"{p.ProductId,-10}{p.ProductName,-28}{p.Category,-15}Rs{p.Price:N0,-10}{p.StockQty,-8}{p.Rating:F1}");
            sb.AppendLine("===============================================");
            sb.AppendLine($"  Total: {_catalog.Count} | Stock Value: Rs{_catalog.CalculateTotalStockValue():N0}");
            return sb.ToString();
        }

        public string GenerateSummary()
            => $"Products: {_catalog.Count} | Value: Rs{_catalog.CalculateTotalStockValue():N0}";

        private static void EnforceAdminRole(User user, string action)
        {
            if (user.Role != UserRole.Admin)
                throw new UnauthorizedActionException(action, user.Role);
        }

        private static void PrintHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('-', 95));
            Console.WriteLine($"{"ID",-10}{"Product Name",-28}{"Category",-18}{"Price",-14}{"Stock",-10}{"Rating",-10}{"Available"}");
            Console.WriteLine(new string('-', 95));
            Console.ResetColor();
        }
    }
}

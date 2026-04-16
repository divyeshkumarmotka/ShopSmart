using System.Text.Json;
using System.Text.Json.Serialization;
using ShopSmart.Helpers;
using ShopSmart.Models;

namespace ShopSmart.Services
{
    public record FakeStoreProductDto(
        [property: JsonPropertyName("id")]       int    Id,
        [property: JsonPropertyName("title")]    string Title,
        [property: JsonPropertyName("price")]    double Price,
        [property: JsonPropertyName("category")] string Category
    );

    public class FakeStoreImportService
    {
        private const string ApiUrl = "https://fakestoreapi.com/products";

        private readonly ProductCatalog      _catalog;
        private readonly DataService         _data;
        private readonly ExchangeRateService _exchangeRate;

        public FakeStoreImportService(ProductCatalog catalog, DataService data,
                                      ExchangeRateService exchangeRate)
        {
            _catalog      = catalog;
            _data         = data;
            _exchangeRate = exchangeRate;
        }

        public async Task ImportAsync()
        {
            Console.WriteLine("\n  Fetching products from FakeStore API...");

            string? json = await HttpService.Instance.GetWithRetryAsync(ApiUrl);

            if (json is null)
            {
                NotificationService.Notify("  Failed to reach FakeStore API after retries.", NotificationType.Error);
                return;
            }

            List<FakeStoreProductDto>? dtos;
            try
            {
                dtos = JsonSerializer.Deserialize<List<FakeStoreProductDto>>(json);
            }
            catch (Exception ex)
            {
                NotificationService.Notify($"  Failed to parse API response: {ex.Message}", NotificationType.Error);
                return;
            }

            if (dtos is null || dtos.Count == 0)
            {
                NotificationService.Notify("  No products received from API.", NotificationType.Warning);
                return;
            }

            Console.WriteLine($"  Received {dtos.Count} products. Importing...\n");

            // Existing titles for duplicate check (case-insensitive)
            var existingTitles = _catalog.Products
                .Select(p => p.ProductName.ToLowerInvariant())
                .ToHashSet();

            int nextId  = _catalog.Products.Any()
                ? _catalog.Products.Max(p => p.ProductId) + 1
                : 1000;

            int imported = 0;
            int skipped  = 0;

            foreach (var dto in dtos)
            {
                string title = dto.Title.Length > 27 ? dto.Title[..27] : dto.Title;

                if (existingTitles.Contains(title.ToLowerInvariant()))
                {
                    Console.WriteLine($"  [SKIP]   {title} (already exists)");
                    skipped++;
                    continue;
                }

                // Convert USD price to INR
                decimal usdPrice = (decimal)dto.Price;
                decimal inrPrice = ConvertUsdToInr(usdPrice);

                // Map FakeStore category to our enum
                ProductCategory category = MapCategory(dto.Category);

                var product = new PhysicalProduct
                {
                    ProductId    = nextId++,
                    ProductName  = title,
                    Price        = Math.Round(inrPrice, 0),
                    StockQty     = 10,
                    Rating       = 4.0,
                    Category     = category,
                    IsAvailable  = true,
                    ProductType  = ProductType.Physical,
                    WeightKg     = 0.5,
                    ShippingCost = 50,
                };

                _catalog.AddProduct(product);
                existingTitles.Add(title.ToLowerInvariant());

                string priceDisplay = _exchangeRate.FormatWithConversion(product.Price, "USD");
                Console.WriteLine($"  [IMPORT] {title,-30} {priceDisplay}");
                imported++;
            }

            Console.WriteLine();
            NotificationService.Notify(
                $"Import complete: {imported} imported, {skipped} skipped (duplicates).",
                NotificationType.Success);

            if (imported > 0)
                await _data.LogActivityAsync("API_IMPORT",
                    $"FakeStore import: {imported} products imported, {skipped} skipped.");
        }

        private decimal ConvertUsdToInr(decimal usdAmount)
            => _exchangeRate.UsdToInr(usdAmount);


        private static ProductCategory MapCategory(string fakeCategory) =>
            fakeCategory?.ToLowerInvariant() switch
            {
                "electronics"       => ProductCategory.Electronics,
                "men's clothing"    => ProductCategory.Clothing,
                "women's clothing"  => ProductCategory.Clothing,
                "jewelery"          => ProductCategory.Other,
                _                   => ProductCategory.Other,
            };
    }
}

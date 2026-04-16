using ShopSmart.Helpers;
using ShopSmart.Models;

namespace ShopSmart.Services
{
    public class CsvImportService
    {
        private readonly ProductCatalog _catalog;
        private readonly DataService    _data;

        public CsvImportService(ProductCatalog catalog, DataService data)
        {
            _catalog = catalog;
            _data    = data;
        }

        public async Task ImportAsync(string filePath, CancellationToken ct = default)
        {
            if (!File.Exists(filePath))
            {
                NotificationService.Notify($"Import file not found: {filePath}", NotificationType.Error);
                return;
            }

            int added   = 0;
            int skipped = 0;
            int rowNum  = 0;

            try
            {
                // Count total rows for progress display
                int totalRows = 0;
                using (var counter = new StreamReader(filePath))
                {
                    while (await counter.ReadLineAsync() != null) totalRows++;
                }
                totalRows = Math.Max(0, totalRows - 1); // subtract header

                using var reader = new StreamReader(filePath);

                // Skip header row
                string? header = await reader.ReadLineAsync();
                if (header is null) return;

                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (ct.IsCancellationRequested)
                    {
                        NotificationService.Notify($"Import cancelled. {added} products added, {skipped} skipped.", NotificationType.Warning);
                        await _data.LogActivityAsync("CSV_IMPORT", $"Cancelled — {added} imported, {skipped} skipped from {filePath}");
                        return;
                    }

                    rowNum++;
                    if (string.IsNullOrWhiteSpace(line)) { skipped++; continue; }

                    // Show progress every 10 rows
                    if (rowNum % 10 == 0)
                        Console.WriteLine($"  Importing row {rowNum}/{totalRows}...");

                    var product = ParseRow(line, rowNum, ref skipped);
                    if (product is null) continue;

                    // Skip duplicate IDs
                    if (_catalog.FindById(product.ProductId) is not null)
                    {
                        Console.WriteLine($"  [Row {rowNum}] Skipped — duplicate ID {product.ProductId}");
                        skipped++;
                        continue;
                    }

                    _catalog.AddProduct(product);
                    added++;
                }

                Console.WriteLine($"\n  Import complete. {added} products added, {skipped} skipped.");
                NotificationService.Notify($"CSV import finished: {added} added, {skipped} skipped.", NotificationType.Success);
                await _data.LogActivityAsync("CSV_IMPORT", $"{added} products imported from {filePath}");
            }
            catch (Exception ex)
            {
                NotificationService.Notify($"Import error: {ex.Message}", NotificationType.Error);
                await _data.LogActivityAsync("ERROR", $"CSV_IMPORT failed: {ex.Message}");
            }
        }

        // CSV format: ProductId,ProductName,Category,Price,StockQty,Rating,Type,Weight,DownloadUrl
        private Product? ParseRow(string line, int rowNum, ref int skipped)
        {
            try
            {
                var cols = line.Split(',');
                if (cols.Length < 9)
                {
                    Console.WriteLine($"  [Row {rowNum}] Skipped — not enough columns ({cols.Length})");
                    skipped++;
                    return null;
                }

                if (!int.TryParse(cols[0].Trim(), out int id))        { LogSkip(rowNum, "invalid ID");    skipped++; return null; }
                string name = cols[1].Trim();
                if (string.IsNullOrWhiteSpace(name))                   { LogSkip(rowNum, "empty name");   skipped++; return null; }
                if (!Enum.TryParse<ProductCategory>(cols[2].Trim(), true, out var cat)) cat = ProductCategory.Other;
                if (!decimal.TryParse(cols[3].Trim(), out decimal price))  { LogSkip(rowNum, "invalid price");  skipped++; return null; }
                if (!int.TryParse(cols[4].Trim(), out int stock))          { LogSkip(rowNum, "invalid stock");  skipped++; return null; }
                if (!double.TryParse(cols[5].Trim(), out double rating))   rating = 4.0;
                string typeStr = cols[6].Trim();
                double.TryParse(cols[7].Trim(), out double weight);
                string downloadUrl = cols.Length > 8 ? cols[8].Trim() : string.Empty;

                if (typeStr.Equals("Digital", StringComparison.OrdinalIgnoreCase))
                {
                    return new DigitalProduct
                    {
                        ProductId   = id,
                        ProductName = name,
                        Category    = cat,
                        Price       = price,
                        StockQty    = stock,
                        Rating      = rating,
                        ProductType = ProductType.Digital,
                        IsAvailable = stock > 0,
                        DownloadUrl = downloadUrl,
                        FileSizeMb  = 0,
                        LicenseKey  = "N/A",
                        AddedAt     = DateTime.Now
                    };
                }
                else
                {
                    return new PhysicalProduct
                    {
                        ProductId    = id,
                        ProductName  = name,
                        Category     = cat,
                        Price        = price,
                        StockQty     = stock,
                        Rating       = rating,
                        ProductType  = ProductType.Physical,
                        IsAvailable  = stock > 0,
                        WeightKg     = weight,
                        ShippingCost = Math.Round(price * 0.01m, 0),
                        AddedAt      = DateTime.Now
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [Row {rowNum}] Skipped — parse error: {ex.Message}");
                skipped++;
                return null;
            }
        }

        private static void LogSkip(int row, string reason)
            => Console.WriteLine($"  [Row {row}] Skipped — {reason}");
    }
}

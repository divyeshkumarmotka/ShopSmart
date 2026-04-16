using ShopSmart.Helpers;

namespace ShopSmart.Models
{
    /// <summary>
    /// Flat DTO used for JSON serialization of Product (works around polymorphism).
    /// </summary>
    public class ProductDto
    {
        public int             ProductId   { get; set; }
        public string          ProductName { get; set; } = string.Empty;
        public ProductCategory Category    { get; set; }
        public decimal         Price       { get; set; }
        public int             StockQty    { get; set; }
        public double          Rating      { get; set; }
        public ProductType     ProductType { get; set; }
        public DateTime        AddedAt     { get; set; }

        // PhysicalProduct fields
        public double?  WeightKg     { get; set; }
        public decimal? ShippingCost { get; set; }

        // DigitalProduct fields
        public double?  FileSizeMb   { get; set; }
        public string?  DownloadUrl  { get; set; }
        public string?  LicenseKey   { get; set; }

        public static ProductDto FromProduct(Product p) => new()
        {
            ProductId   = p.ProductId,
            ProductName = p.ProductName,
            Category    = p.Category,
            Price       = p.Price,
            StockQty    = p.StockQty,
            Rating      = p.Rating,
            ProductType = p.ProductType,
            AddedAt     = p.AddedAt,
            WeightKg     = p is PhysicalProduct pp ? pp.WeightKg     : null,
            ShippingCost = p is PhysicalProduct pp2 ? pp2.ShippingCost : null,
            FileSizeMb   = p is DigitalProduct  dp ? dp.FileSizeMb   : null,
            DownloadUrl  = p is DigitalProduct  dp2 ? dp2.DownloadUrl : null,
            LicenseKey   = p is DigitalProduct  dp3 ? dp3.LicenseKey  : null,
        };

        public Product ToProduct()
        {
            if (ProductType == ProductType.Digital)
                return new DigitalProduct
                {
                    ProductId   = ProductId,
                    ProductName = ProductName,
                    Category    = Category,
                    Price       = Price,
                    StockQty    = StockQty,
                    Rating      = Rating,
                    ProductType = ProductType,
                    AddedAt     = AddedAt,
                    FileSizeMb  = FileSizeMb ?? 0,
                    DownloadUrl = DownloadUrl ?? string.Empty,
                    LicenseKey  = LicenseKey  ?? string.Empty,
                };
            return new PhysicalProduct
            {
                ProductId    = ProductId,
                ProductName  = ProductName,
                Category     = Category,
                Price        = Price,
                StockQty     = StockQty,
                Rating       = Rating,
                ProductType  = ProductType,
                AddedAt      = AddedAt,
                WeightKg     = WeightKg     ?? 0,
                ShippingCost = ShippingCost ?? 0,
            };
        }
    }
}

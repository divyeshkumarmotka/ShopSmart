using ShopSmart.Helpers;

namespace ShopSmart.Models
{
    public class DigitalProduct : Product
    {
        private string _downloadUrl = string.Empty;
        private double _fileSizeMb;
        private string _licenseKey = string.Empty;

        public string DownloadUrl
        {
            get { return _downloadUrl; }
            set { _downloadUrl = value; }
        }

        public double FileSizeMb
        {
            get { return _fileSizeMb; }
            set { _fileSizeMb = value; }
        }

        public string LicenseKey
        {
            get { return _licenseKey; }
            set { _licenseKey = value; }
        }

        public DigitalProduct() { ProductType = ProductType.Digital; }

        public DigitalProduct(int productId, string productName, ProductCategory category,
                              decimal price, int stockQty, double rating,
                              string downloadUrl, double fileSizeMb, string licenseKey)
            : base(productId, productName, category, price, stockQty, rating, ProductType.Digital)
        {
            DownloadUrl = downloadUrl;
            FileSizeMb  = fileSizeMb;
            LicenseKey  = licenseKey;
        }

        public override string GetProductData()
        {
            return $"{ProductId.ToString().PadRight(10)}{ProductName.PadRight(30)}{Category.ToString().PadRight(30)}{Price.ToString("C").PadRight(15)}{StockQty.ToString().PadRight(10)}{Rating.ToString("0.0").PadRight(10)}{(IsAvailable ? "Available" : "Unavailable")}";
        }

        public static List<DigitalProduct> GetSeedData() => new()
        {
            new() { ProductId=601, ProductName="Antivirus Plus",    Price=1500, Category=ProductCategory.Electronics, FileSizeMb=450.5,  DownloadUrl="https://example.com", LicenseKey="AV-998-XT", StockQty=500,  Rating=4.5, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=602, ProductName="C# Mastery E-Book", Price=500,  Category=ProductCategory.Books,        FileSizeMb=12.4,   DownloadUrl="https://example.com", LicenseKey="EB-771-BK", StockQty=1000, Rating=4.8, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=603, ProductName="Indie Game Alpha",  Price=800,  Category=ProductCategory.Other,        FileSizeMb=2048.0, DownloadUrl="https://example.com", LicenseKey="GM-442-XY", StockQty=100,  Rating=3.9, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=604, ProductName="Website Template",  Price=1200, Category=ProductCategory.Other,        FileSizeMb=15.2,   DownloadUrl="https://example.com", LicenseKey="WT-101-TP", StockQty=250,  Rating=4.2, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=205, ProductName="Graphic Design Course", Price=2250, Category=ProductCategory.Other, FileSizeMb=4500.0, DownloadUrl="https://ex.com", LicenseKey="DS-552-GR", StockQty=999, Rating=4.7, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=210, ProductName="Mobile Wallpaper Pack", Price=999, Category=ProductCategory.Other, FileSizeMb=50.0, DownloadUrl="https://ex.com", LicenseKey="WL-101-PK", StockQty=5000, Rating=4.1, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=355, ProductName="Stock Trading E-Book", Price=2400, Category=ProductCategory.Books, FileSizeMb=15.5, DownloadUrl="https://ex.com", LicenseKey="TR-882-BK", StockQty=1000, Rating=4.3, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=505, ProductName="Yoga Video Series", Price=1500, Category=ProductCategory.Other, FileSizeMb=1200.0, DownloadUrl="https://ex.com", LicenseKey="YG-331-VD", StockQty=500, Rating=4.6, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=525, ProductName="Meditation Audio", Price=3000, Category=ProductCategory.Other, FileSizeMb=350.0, DownloadUrl="https://ex.com", LicenseKey="MD-229-AU", StockQty=800, Rating=4.8, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=702, ProductName="SEO Tools Subscription", Price=1600, Category=ProductCategory.Electronics, FileSizeMb=0.0, DownloadUrl="https://ex.com", LicenseKey="SE-991-SB", StockQty=200, Rating=4.4, IsAvailable=true, ProductType=ProductType.Digital },
            new() { ProductId=840, ProductName="Digital Planner 2024", Price=3125, Category=ProductCategory.Other, FileSizeMb=25.5, DownloadUrl="https://ex.com", LicenseKey="PL-440-DT", StockQty=1500, Rating=4.5, IsAvailable=true, ProductType=ProductType.Digital },
        };
    }
}

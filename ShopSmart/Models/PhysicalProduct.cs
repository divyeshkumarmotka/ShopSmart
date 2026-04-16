using ShopSmart.Helpers;

namespace ShopSmart.Models
{ 
    public class PhysicalProduct : Product
    {
        private double _weightKg;
        private string _dimensions = string.Empty;
        private decimal _shippingCost;

        public double WeightKg
        {
            get { return _weightKg; }
            set { _weightKg = value; }
        }

        public string Dimensions
        {
            get { return _dimensions; }
            set { _dimensions = value; }
        }

        public decimal ShippingCost
        {
            get { return _shippingCost; }
            set { _shippingCost = value; }
        }
        public PhysicalProduct() { ProductType = ProductType.Physical; }

        public PhysicalProduct(int productId, string productName, ProductCategory category,
                               decimal price, int stockQty, double rating,
                               double weightKg, decimal shippingCost)
            : base(productId, productName, category, price, stockQty, rating, ProductType.Physical)
        {
            WeightKg     = weightKg;
            ShippingCost = shippingCost;
        }

        public override string GetProductData()
        {
            return $"{ProductId.ToString().PadRight(10)}{ProductName.PadRight(30)}{Category.ToString().PadRight(30)}{Price.ToString("C").PadRight(15)}{StockQty.ToString().PadRight(10)}{Rating.ToString("0.0").PadRight(10)}{(IsAvailable ? "In Stock" : "Out of Stock")}";
        }

        public static List<PhysicalProduct> GetSeedData() => new()
        {
            new() { ProductId=101, ProductName="Smartphone",          Price=45000, Category=ProductCategory.Electronics, WeightKg=0.2,  ShippingCost=50,  StockQty=15,  Rating=4.7, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=102, ProductName="Headphones",          Price=2500,  Category=ProductCategory.Electronics, WeightKg=0.3,  ShippingCost=40,  StockQty=45,  Rating=4.3, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=201, ProductName="Cotton T-Shirt",      Price=800,   Category=ProductCategory.Clothing,    WeightKg=0.15, ShippingCost=30,  StockQty=120, Rating=4.0, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=301, ProductName="Organic Honey",       Price=450,   Category=ProductCategory.Food,        WeightKg=0.5,  ShippingCost=20,  StockQty=60,  Rating=4.6, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=401, ProductName="C# Programming Guide",Price=1200,  Category=ProductCategory.Books,       WeightKg=0.8,  ShippingCost=60,  StockQty=30,  Rating=4.9, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=501, ProductName="Yoga Mat",            Price=1500,  Category=ProductCategory.Other,       WeightKg=1.2,  ShippingCost=100, StockQty=10,  Rating=4.1, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=110, ProductName="Mechanical Keyboard", Price=6000, Category=ProductCategory.Electronics, WeightKg=1.1, ShippingCost=80, StockQty=25, Rating=4.8, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=115, ProductName="Gaming Mouse", Price=7250, Category=ProductCategory.Electronics, WeightKg=0.1, ShippingCost=30, StockQty=50, Rating=4.6, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=145, ProductName="USB-C Hub", Price=7800, Category=ProductCategory.Electronics, WeightKg=0.15, ShippingCost=25, StockQty=80, Rating=4.4, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=250, ProductName="Cotton Hoodie", Price=7800, Category=ProductCategory.Clothing, WeightKg=0.6, ShippingCost=50, StockQty=100, Rating=4.2, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=315, ProductName="Running Shoes", Price=5400, Category=ProductCategory.Clothing, WeightKg=0.8, ShippingCost=70, StockQty=40, Rating=4.5, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=405, ProductName="SQL Mastery Guide", Price=5500, Category=ProductCategory.Books, WeightKg=0.9, ShippingCost=60, StockQty=20, Rating=4.7, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=420, ProductName="Python Cookbook", Price=4200, Category=ProductCategory.Books, WeightKg=1.2, ShippingCost=80, StockQty=15, Rating=4.9, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=630, ProductName="Ergonomic Chair", Price=11000, Category=ProductCategory.Other, WeightKg=15.0, ShippingCost=500, StockQty=5, Rating=4.6, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=735, ProductName="Water Bottle", Price=1100, Category=ProductCategory.Other, WeightKg=0.4, ShippingCost=40, StockQty=200, Rating=4.0, IsAvailable=true, ProductType=ProductType.Physical },
            new() { ProductId=805, ProductName="Desk Lamp", Price=9000, Category=ProductCategory.Other, WeightKg=1.5, ShippingCost=150, StockQty=12, Rating=4.3, IsAvailable=true, ProductType=ProductType.Physical },

        };
    }
}

using ShopSmart.Helpers;

namespace ShopSmart.Models
{ 
    public abstract class Product : IComparable<Product>
    {
        private int             _productId;
        private string          _productName = string.Empty;
        private ProductCategory _category;
        private decimal         _price;
        private int             _stockQty;
        private double          _rating;
        private bool            _isAvailable;
        private DateTime _addAt;

        public DateTime AddedAt
        {
            get => _addAt;
            set => _addAt = value;
        }

        public int ProductId
        {
            get => _productId;
            set => _productId = value;
        }

        public string ProductName
        {
            get => _productName;
            set => _productName = value;
        }

        public ProductCategory Category
        {
            get => _category;
            set => _category = value;
        }

        public decimal Price
        {
            get => _price;
            set => _price = value;
        }

        public int StockQty
        {
            get => _stockQty;
            set { _stockQty = value; _isAvailable = value > 0; }
        }

        public double Rating
        {
            get => _rating;
            set => _rating = value;
        }

        public bool IsAvailable
        {
            get => _isAvailable;
            set => _isAvailable = value;
        }

        public ProductType ProductType { get; set; }

        protected Product() { }

        protected Product(int productId, string productName, ProductCategory category,
                          decimal price, int stockQty, double rating, ProductType productType)
        {
            _productId   = productId;
            _productName = productName;
            _category    = category;
            _price       = price;
            _stockQty    = stockQty;
            _rating      = rating;
            _isAvailable = stockQty > 0;
            ProductType  = productType;
            _addAt = DateTime.Now;
        }

        public string  wGetProductName()  => _productName;
        public decimal GetProductPrice() => _price;

        public int CompareTo(Product? other)
        {
            if (other is null) return 1;
            return _price.CompareTo(other._price);
        }

        public abstract string GetProductData();

        public void DisplayRow()
        {
            Console.ForegroundColor = ResolveStockColor();
            Console.WriteLine(
                $"{_productId.ToString(),-10}" +
                $"{_productName,-28}" +
                $"{_category,-18}" +
                $"{"₹" + _price.ToString("N0"),-14}" +
                $"{_stockQty,-10}" +
                $"{_rating,-10}" +
                $"{(_isAvailable ? "Yes" : "No")}");
            Console.ResetColor();
        }

        private ConsoleColor ResolveStockColor()
        {
            if (!_isAvailable)                              return ConsoleColor.Red;
            if (_stockQty < PriceHelper.LowStockThreshold) return ConsoleColor.Red;
            if (_stockQty > PriceHelper.HighStockThreshold)return ConsoleColor.Green;
            return ConsoleColor.White;
        }
    }
}

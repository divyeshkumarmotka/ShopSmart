using ShopSmart.Helpers;

namespace ShopSmart.Models
{
    public class ProductComparer : IComparer<Product>
    {
        private readonly SortField _field;

        public ProductComparer(SortField field) => _field = field;

        public int Compare(Product? x, Product? y)
        {
            if (x is null && y is null) return 0;
            if (x is null) return -1;
            if (y is null) return 1;

            return _field switch
            {
                SortField.PriceAsc   => x.Price.CompareTo(y.Price),
                SortField.PriceDesc  => y.Price.CompareTo(x.Price),
                SortField.NameAsc    => string.Compare(x.ProductName, y.ProductName, StringComparison.OrdinalIgnoreCase),
                SortField.RatingDesc => y.Rating.CompareTo(x.Rating),
                SortField.StockAsc   => x.StockQty.CompareTo(y.StockQty),
                _                    => 0
            };
        }
    }
}

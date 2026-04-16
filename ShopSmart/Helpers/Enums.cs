namespace ShopSmart.Helpers
{ 
    public enum ProductCategory   { Electronics, Clothing, Food, Books, Other }
    public enum OrderStatus       { Pending, Confirmed, Shipped, Delivered, Cancelled }
    public enum ProductType       { Physical, Digital }
    public enum UserRole          { Customer, Admin }
    public enum PaymentStatus     { Pending, Processing, Success, Failed, Refunded }
    public enum CardType          { Visa, Mastercard, Rupay, Amex }
    public enum NotificationType  { Info, Success, Warning, Error }
    public enum SortField         { PriceAsc, PriceDesc, NameAsc, RatingDesc, StockAsc }
}

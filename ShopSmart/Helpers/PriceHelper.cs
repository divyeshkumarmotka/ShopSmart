namespace ShopSmart.Helpers
{
    public static class PriceHelper
    {
        public const decimal GstRate               = 0.18m;
        public const int     LowStockThreshold     = 10;
        public const int     HighStockThreshold     = 50;
        public const decimal FreeDeliveryMinimum   = 2000m;
        public const decimal StandardDelivery      = 49m;
        public const decimal HighDelivery          = 99m;
        public const decimal LoyalCustomerThreshold = 10000m;

        public static decimal CalculateGst(decimal subtotal) => subtotal * GstRate;

        public static decimal CalculateDelivery(decimal subtotal)
        {
            if (subtotal >= FreeDeliveryMinimum) return 0m;
            if (subtotal >= 500m)                return StandardDelivery;
            return HighDelivery;
        }

        public static decimal CalculateTotal(decimal subtotal, decimal discount)
            => subtotal + CalculateGst(subtotal) - discount;
    }
}

namespace ShopSmart.Models.Exceptions
{
    public class InvalidCouponException : ShopSmartException
    {
        public string CouponCode { get; }
        public string Reason     { get; }

        public InvalidCouponException(string couponCode, string reason)
            : base($"Coupon '{couponCode}' is invalid. Reason: {reason}")
        {
            CouponCode = couponCode;
            Reason     = reason;
        }
    }
}

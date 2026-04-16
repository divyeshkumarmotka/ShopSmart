namespace ShopSmart.Models.Exceptions
{
    public class PaymentFailedException : ShopSmartException
    {
        public string  PaymentMethod { get; }
        public decimal Amount        { get; }
        public string  Reason        { get; }

        public PaymentFailedException(string paymentMethod, decimal amount, string reason)
            : base($"Payment failed via '{paymentMethod}' for ₹{amount:N0}. Reason: {reason}")
        {
            PaymentMethod = paymentMethod;
            Amount        = amount;
            Reason        = reason;
        }
    }
}

using ShopSmart.Helpers;
using ShopSmart.Models.Exceptions;

namespace ShopSmart.Payments
{
    /// <summary>Payment via UPI. Validates UPI ID format before processing.</summary>
    public class UpiPayment : Payment
    {
        public string UpiId { get; private set; }

        public UpiPayment(decimal amount, int customerId, string upiId)
            : base(amount, customerId)
        {
            UpiId = upiId;
        }

        public override bool ProcessPayment()
        {
            Status = PaymentStatus.Processing;

            if (!IsValidUpiId(UpiId))
            {
                Status = PaymentStatus.Failed;
                throw new PaymentFailedException("UPI", Amount,
                    $"Invalid UPI ID format: '{UpiId}'. Expected format: name@bank");
            }

            Status = PaymentStatus.Success;
            PaidAt = DateTime.Now;
            return true;
        }

        public override string GetReceipt() => $"""
            ══════════════════════════════════
              UPI PAYMENT RECEIPT
            ══════════════════════════════════
              Customer ID : {CustomerId}
              UPI ID      : {UpiId}
              Amount      : ₹{Amount:N0}
              Status      : {Status}
              Date & Time : {PaidAt:dd-MMM-yyyy HH:mm:ss}
            ══════════════════════════════════
            """;

        private static bool IsValidUpiId(string upiId)
            => !string.IsNullOrWhiteSpace(upiId) &&
               upiId.Contains('@') &&
               upiId.IndexOf('@') > 0 &&
               upiId.IndexOf('@') < upiId.Length - 1;
    }
}

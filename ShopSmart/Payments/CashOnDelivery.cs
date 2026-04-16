using ShopSmart.Helpers;

namespace ShopSmart.Payments
{
    /// <summary>Cash-on-delivery payment. Always succeeds; assigned a delivery agent ID.</summary>
    public class CashOnDelivery : Payment
    {
        public string DeliveryAgentId { get; private set; }

        public CashOnDelivery(decimal amount, int customerId, string deliveryAgentId)
            : base(amount, customerId)
        {
            DeliveryAgentId = deliveryAgentId;
        }

        public override bool ProcessPayment()
        {
            Status = PaymentStatus.Success;
            PaidAt = DateTime.Now;
            return true;
        }

        public override string GetReceipt() => $"""
            ══════════════════════════════════
              CASH ON DELIVERY RECEIPT
            ══════════════════════════════════
              Customer ID      : {CustomerId}
              Delivery Agent   : {DeliveryAgentId}
              Amount (on delivery): ₹{Amount:N0}
              Status           : {Status}
              Date & Time      : {PaidAt:dd-MMM-yyyy HH:mm:ss}
            ══════════════════════════════════
            """;
    }
}

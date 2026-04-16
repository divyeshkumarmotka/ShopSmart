using ShopSmart.Helpers;
using ShopSmart.Services;

namespace ShopSmart.Payments
{
    /// <summary>
    /// Abstract base class for all payment methods.
    /// Defines the template for processing payments and generating receipts.
    /// </summary>
    public abstract class Payment
    {
        public decimal       Amount     { get; protected set; }
        public int           CustomerId { get; protected set; }
        public DateTime      PaidAt     { get; protected set; }
        public PaymentStatus Status     { get; protected set; } = PaymentStatus.Pending;

        protected Payment(decimal amount, int customerId)
        {
            Amount     = amount;
            CustomerId = customerId;
            PaidAt     = DateTime.Now;
        }

        /// <summary>Processes the payment. Returns true on success, false on failure.</summary>
        public abstract bool ProcessPayment();

        /// <summary>Returns a formatted receipt string for this payment.</summary>
        public abstract string GetReceipt();

        /// <summary>Logs payment details to the notification system.</summary>
        public void LogPayment()
        {
            var type = Status == PaymentStatus.Success
                ? NotificationType.Success
                : NotificationType.Error;

            NotificationService.Notify(
                $"Payment [{Status}] | Method: {GetType().Name} | " +
                $"Amount: ₹{Amount:N0} | Customer: #{CustomerId} | At: {PaidAt:HH:mm:ss}",
                type);
        }
    }
}

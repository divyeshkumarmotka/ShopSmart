using ShopSmart.Helpers;
using ShopSmart.Models.Exceptions;

namespace ShopSmart.Payments
{
    /// <summary>Credit/Debit card payment. Stores only the last 4 digits for security.</summary>
    public class CardPayment : Payment
    {
        public string   LastFourDigits { get; private set; }
        public CardType CardType       { get; private set; }

        public CardPayment(decimal amount, int customerId, string fullCardNumber, CardType cardType)
            : base(amount, customerId)
        {
            LastFourDigits = ExtractLastFour(fullCardNumber);
            CardType       = cardType;
        }

        public override bool ProcessPayment()
        {
            Status = PaymentStatus.Processing;

            if (LastFourDigits.Length != 4 || !LastFourDigits.All(char.IsDigit))
            {
                Status = PaymentStatus.Failed;
                throw new PaymentFailedException("Card", Amount, "Invalid card number provided.");
            }

            Status = PaymentStatus.Success;
            PaidAt = DateTime.Now;
            return true;
        }

        public override string GetReceipt() => $"""
            ══════════════════════════════════
              CARD PAYMENT RECEIPT
            ══════════════════════════════════
              Customer ID : {CustomerId}
              Card Type   : {CardType}
              Card Number : **** **** **** {LastFourDigits}
              Amount      : ₹{Amount:N0}
              Status      : {Status}
              Date & Time : {PaidAt:dd-MMM-yyyy HH:mm:ss}
            ══════════════════════════════════
            """;

        private static string ExtractLastFour(string cardNumber)
        {
            var digits = new string(cardNumber.Where(char.IsDigit).ToArray());
            return digits.Length >= 4 ? digits[^4..] : digits;
        }
    }
}

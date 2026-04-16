using ShopSmart.Helpers;
using ShopSmart.Models.Exceptions;
using ShopSmart.Payments;

namespace ShopSmart.Services
{
    /// <summary>
    /// Orchestrates the full checkout payment flow: prompts user, instantiates the
    /// correct Payment subclass, processes the payment, and displays the receipt.
    /// </summary>
    public class PaymentService
    {
        /// <summary>
        /// Runs the interactive payment flow for the given amount and customerId.
        /// Returns true if payment succeeded.
        /// </summary>
        public bool RunCheckout(decimal amount, int customerId)
        {
            Console.WriteLine("\n  Choose Payment Method:");
            Console.WriteLine("  1. UPI");
            Console.WriteLine("  2. Card (Credit / Debit)");
            Console.WriteLine("  3. Cash on Delivery");
            Console.Write("\n  Enter choice: ");

            Payment? payment = null;

            try
            {
                int choice = int.Parse(Console.ReadLine() ?? "0");
                payment = BuildPayment(choice, amount, customerId);

                bool success = payment.ProcessPayment();
                Console.WriteLine();
                Console.WriteLine(payment.GetReceipt());
                return success;
            }
            catch (PaymentFailedException ex)
            {
                NotificationService.Notify(ex.Message, NotificationType.Error);
                return false;
            }
            catch (FormatException)
            {
                NotificationService.Notify("Invalid payment choice entered.", NotificationType.Error);
                return false;
            }
            finally
            {
                payment?.LogPayment();
            }
        }

        private static Payment BuildPayment(int choice, decimal amount, int customerId)
        {
            return choice switch
            {
                1 => BuildUpiPayment(amount, customerId),
                2 => BuildCardPayment(amount, customerId),
                3 => BuildCodPayment(amount, customerId),
                _ => throw new PaymentFailedException("Unknown", amount, "Invalid payment method selected.")
            };
        }

        private static UpiPayment BuildUpiPayment(decimal amount, int customerId)
        {
            Console.Write("  Enter UPI ID (e.g. name@upi): ");
            string upiId = Console.ReadLine() ?? string.Empty;
            return new UpiPayment(amount, customerId, upiId);
        }

        private static CardPayment BuildCardPayment(decimal amount, int customerId)
        {
            Console.Write("  Enter card number: ");
            string cardNumber = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("  Card type — 1.Visa  2.Mastercard  3.Rupay  4.Amex");
            Console.Write("  Enter choice: ");
            int cardChoice = int.TryParse(Console.ReadLine(), out int cc) ? cc : 1;

            CardType cardType = cardChoice switch
            {
                2 => CardType.Mastercard,
                3 => CardType.Rupay,
                4 => CardType.Amex,
                _ => CardType.Visa,
            };
            return new CardPayment(amount, customerId, cardNumber, cardType);
        }

        private static CashOnDelivery BuildCodPayment(decimal amount, int customerId)
        {
            string agentId = $"AGT{new Random().Next(100, 999)}";
            return new CashOnDelivery(amount, customerId, agentId);
        }
    }
}

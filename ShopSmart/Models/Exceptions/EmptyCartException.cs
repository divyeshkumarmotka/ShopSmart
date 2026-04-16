namespace ShopSmart.Models.Exceptions
{
    public class EmptyCartException : ShopSmartException
    {
        public string CustomerName { get; }

        public EmptyCartException(string customerName)
            : base($"Cart is empty for '{customerName}'. Please add items before checkout.")
        {
            CustomerName = customerName;
        }
    }
}

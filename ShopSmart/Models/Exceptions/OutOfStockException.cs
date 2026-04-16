namespace ShopSmart.Models.Exceptions
{
    public class OutOfStockException : ShopSmartException
    {
        public string ProductName  { get; }
        public int    RequestedQty { get; }
        public int    AvailableQty { get; }

        public OutOfStockException(string productName, int requestedQty, int availableQty)
            : base($"'{productName}' is out of stock. Requested: {requestedQty}, Available: {availableQty}.")
        {
            ProductName  = productName;
            RequestedQty = requestedQty;
            AvailableQty = availableQty;
        }
    }
}

namespace ShopSmart.Models.Exceptions
{
    public class ProductNotFoundException : ShopSmartException
    {
        public int RequestedId { get; }

        public ProductNotFoundException(int requestedId)
            : base($"Product with ID '{requestedId}' was not found in the catalog.")
        {
            RequestedId = requestedId;
        }
    }
}

namespace ShopSmart.Models.Exceptions
{
    public class ShopSmartException : System.Exception
    {
        public ShopSmartException(string message) : base(message) { }
        public ShopSmartException(string message, System.Exception inner) : base(message, inner) { }
    }
}

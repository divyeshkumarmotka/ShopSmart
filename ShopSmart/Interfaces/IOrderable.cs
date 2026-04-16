using ShopSmart.Models;

namespace ShopSmart.Interfaces
{
    public interface IOrderable
    {
        bool         PlaceOrder(Customer customer);
        string       CancelOrder(string orderId);
        string       GetOrderStatus(string orderId);
        List<Order>  GetOrderHistory(int customerId);
    }
}

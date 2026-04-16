namespace ShopSmart.Models
{
    public class StoreSettings
    {
        public string StoreName  { get; set; } = "ShopSmart";
        public string Currency   { get; set; } = "INR";
        public string AdminName  { get; set; } = "Admin";
        public string AdminEmail { get; set; } = string.Empty;
        public DateTime CreatedAt{ get; set; } = DateTime.Now;
    }
}

using ShopSmart.Helpers;

namespace ShopSmart.Models
{
    public class Order
    {
        private string _orderId = string.Empty;
        private int _customerId;
        private DateTime _orderDate;
        private OrderStatus _status;
        private List<CartItem> _items = new();
        private decimal _orderAmount;
        private DeliveryAddress _deliveryAddress = new();

        public string OrderId
        {
            get { return _orderId; }
            set { _orderId = value; }
        }

        public int CustomerId
        {
            get { return _customerId; }
            set { _customerId = value; }
        }

        public DateTime OrderDate
        {
            get { return _orderDate; }
            set { _orderDate = value; }
        }

        public OrderStatus Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public List<CartItem> Items
        {
            get { return _items; }
            set { _items = value; }
        }

        public decimal OrderAmount
        {
            get { return _orderAmount; }
            set { _orderAmount = value; }
        }

        public DeliveryAddress DeliveryAddress
        {
            get { return _deliveryAddress; }
            set { _deliveryAddress = value; }
        }

        // Parameterless constructor for JSON deserialization
        public Order() { }

        public Order(string orderId, int customerId, DateTime orderDate,
                     OrderStatus status, List<CartItem> items,
                     decimal orderAmount, DeliveryAddress deliveryAddress)
        {
            OrderId         = orderId;
            CustomerId      = customerId;
            OrderDate       = orderDate;
            Status          = status;
            Items           = items;
            OrderAmount     = orderAmount;
            DeliveryAddress = deliveryAddress;
        }

        public static List<Order> GetSeedData() => new()
        {
            new("ORD001", 1, DateTime.Now.AddDays(-5), OrderStatus.Delivered,
                new List<CartItem> { new(101, 2, ProductType.Physical), new(501, 1, ProductType.Physical) },
                95000m, new DeliveryAddress("123 Main St", "Mumbai", "Maharashtra", 400001)),

            new("ORD002", 2, DateTime.Now.AddDays(-3), OrderStatus.Shipped,
                new List<CartItem> { new(101, 2, ProductType.Physical) },
                3600m, new DeliveryAddress("456 Park Ave", "Delhi", "Delhi", 110001)),

            new("ORD003", 3, DateTime.Now.AddDays(-1), OrderStatus.Pending,
                new List<CartItem> { new(602, 5, ProductType.Digital) },
                2500m, new DeliveryAddress("789 Ring Rd", "Ahmedabad", "Gujarat", 380001)),

            new("ORD004", 4, DateTime.Now.AddDays(-14), OrderStatus.Delivered, 
            new List<CartItem> { new(102, 1, ProductType.Physical) }, 12000m,
            new DeliveryAddress("MG Road", "Pune", "Maharashtra", 411001)),
            new("ORD005", 5, DateTime.Now.AddDays(-13), OrderStatus.Cancelled, 
            new List<CartItem> { new(205, 2, ProductType.Digital) }, 4500m,
            new DeliveryAddress("Brigade Rd", "Bangalore", "Karnataka", 560001)),
            new("ORD006", 1, DateTime.Now.AddDays(-12), OrderStatus.Shipped,
            new List<CartItem> { new(101, 2, ProductType.Physical) }, 8500m,
            new DeliveryAddress("Salt Lake", "Kolkata", "West Bengal", 700091)),
            new("ORD007", 6, DateTime.Now.AddDays(-12), OrderStatus.Delivered, 
            new List<CartItem> { new(405, 4, ProductType.Physical) }, 22000m, 
            new DeliveryAddress("Banjara Hills", "Hyderabad", "Telangana", 500034)),
            new("ORD008", 2, DateTime.Now.AddDays(-11), OrderStatus.Pending, 
            new List<CartItem> { new(505, 1, ProductType.Digital) }, 1500m, 
            new DeliveryAddress("Gomti Nagar", "Lucknow", "Uttar Pradesh", 226010)),
            new("ORD009", 7, DateTime.Now.AddDays(-10), OrderStatus.Shipped, 
            new List<CartItem> { new(110, 3, ProductType.Physical) }, 18000m, 
            new DeliveryAddress("Civil Lines", "Jaipur", "Rajasthan", 302001)),
            new("ORD010", 3, DateTime.Now.AddDays(-9), OrderStatus.Delivered,
            new List<CartItem> { new(601, 1, ProductType.Physical) }, 55000m,
            new DeliveryAddress("Anna Salai", "Chennai", "Tamil Nadu", 600002)),
            new("ORD011", 8, DateTime.Now.AddDays(-9), OrderStatus.Pending, 
            new List<CartItem> { new(702, 2, ProductType.Digital) }, 3200m, 
            new DeliveryAddress("Indore bypass", "Indore", "Madhya Pradesh", 452001)),
            new("ORD012", 4, DateTime.Now.AddDays(-8), OrderStatus.Shipped, 
            new List<CartItem> { new(805, 1, ProductType.Physical) }, 9000m, 
            new DeliveryAddress("Sector 17", "Chandigarh", "Punjab", 160017)),
            new("ORD013", 9, DateTime.Now.AddDays(-7), OrderStatus.Delivered, 
            new List<CartItem> { new(115, 2, ProductType.Physical) }, 14500m, 
            new DeliveryAddress("Paltan Bazaar", "Guwahati", "Assam", 781001)),
            new("ORD014", 5, DateTime.Now.AddDays(-7), OrderStatus.Cancelled, 
            new List<CartItem> { new(210, 1, ProductType.Digital) }, 999m, 
            new DeliveryAddress("Mall Road", "Shimla", "Himachal Pradesh", 171001)),
            new("ORD015", 10, DateTime.Now.AddDays(-6), OrderStatus.Shipped, 
            new List<CartItem> { new(315, 5, ProductType.Physical) }, 27000m,
            new DeliveryAddress("Marine Drive", "Kochi", "Kerala", 682031)),
            new("ORD016", 6, DateTime.Now.AddDays(-5), OrderStatus.Delivered, 
            new List<CartItem> { new(420, 1, ProductType.Physical) }, 4200m,
            new DeliveryAddress("VIP Road", "Raipur", "Chhattisgarh", 492001)),
            new("ORD017", 1, DateTime.Now.AddDays(-4), OrderStatus.Pending, 
            new List<CartItem> { new(525, 2, ProductType.Digital) }, 6000m, 
            new DeliveryAddress("Boring Road", "Patna", "Bihar", 800001)),
            new("ORD018", 7, DateTime.Now.AddDays(-4), OrderStatus.Shipped, 
            new List<CartItem> { new(630, 3, ProductType.Physical) }, 33000m, 
            new DeliveryAddress("Sayajigunj", "Vadodara", "Gujarat", 390001)),
            new("ORD019", 2, DateTime.Now.AddDays(-3), OrderStatus.Delivered, 
            new List<CartItem> { new(735, 1, ProductType.Physical) }, 1100m,
            new DeliveryAddress("Main Guard Cross", "Madurai", "Tamil Nadu", 625001)),
            new("ORD020", 8, DateTime.Now.AddDays(-2), OrderStatus.Pending,
            new List<CartItem> { new(840, 4, ProductType.Digital) }, 12500m,
            new DeliveryAddress("Frazer Town", "Bangalore", "Karnataka", 560005)),
            new("ORD021", 3, DateTime.Now.AddDays(-2), OrderStatus.Shipped,
            new List<CartItem> { new(145, 1, ProductType.Physical) }, 7800m,
            new DeliveryAddress("Andheri East", "Mumbai", "Maharashtra", 400069)),
            new("ORD022", 9, DateTime.Now.AddDays(-1), OrderStatus.Pending, 
            new List<CartItem> { new(250, 2, ProductType.Physical) }, 15600m, 
            new DeliveryAddress("Nayapalli", "Bhubaneswar", "Odisha", 751012)),
            new("ORD023", 10, DateTime.Now.AddDays(0), OrderStatus.Shipped, 
            new List<CartItem> { new(355, 1, ProductType.Digital) }, 2400m,
            new DeliveryAddress("Hitech City", "Hyderabad", "Telangana", 500081))
        };
    }
}

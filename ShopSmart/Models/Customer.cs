using ShopSmart.Helpers;

namespace ShopSmart.Models
{
    public class Customer : User
    {
        public static int CustomerCounter = 10000;

        private int _customerId;
        private string _phone = string.Empty;
        private int _totalOrdersPlaced;
        private decimal _totalAmountSpent;

        public int CustomerId
        {
            get { return _customerId; }
            set { _customerId = value; }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        public int TotalOrdersPlaced
        {
            get { return _totalOrdersPlaced; }
            set { _totalOrdersPlaced = value; }
        }

        public decimal TotalAmountSpent
        {
            get { return _totalAmountSpent; }
            set { _totalAmountSpent = value; }
        }
        public bool IsLoyalCustomer => TotalAmountSpent > PriceHelper.LoyalCustomerThreshold;

        // Parameterless constructor for JSON deserialization
        public Customer() : base("Unknown", "", DateTime.Now, false, UserRole.Customer) { }

        public Customer(string name, string email, DateTime createdAt, bool isActive,
                        int customerId, string phone, int totalOrdersPlaced, decimal totalAmountSpent)
            : base(name, email, createdAt, isActive, UserRole.Customer)
        {
            CustomerId        = customerId;
            Phone             = phone;
            TotalOrdersPlaced = totalOrdersPlaced;
            TotalAmountSpent  = totalAmountSpent;

            new List<User>().Add(this);
        }

        public override void DisplayProfile()
        {
            Console.WriteLine($"""
                -------- Customer Profile --------
                Name          : {Name}
                Email         : {Email}
                Customer ID   : {CustomerId}
                Phone         : {Phone}
                Total Spent   : ₹{TotalAmountSpent:N0}
                Loyal Customer: {IsLoyalCustomer}
                ----------------------------------
                """);
        }
    }
}

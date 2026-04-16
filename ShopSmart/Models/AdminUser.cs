using ShopSmart.Helpers;

namespace ShopSmart.Models
{
    public class AdminUser : User
    {
        public static int AdminCounter = 1;

        private int _adminId;
        private string _department = string.Empty;
        private bool _canManageProducts;
        private bool _canViewReports;
        public int    AdminId           { get => _adminId; set => _adminId = value; }
        public string Department        { get => _department; set => _department = value; } 
        public bool   CanManageProducts { get => _canManageProducts; set => _canManageProducts = value; }
        public bool   CanViewReports    { get => _canViewReports; set => _canViewReports = value; }

        public AdminUser(string name, string email, DateTime createdAt, bool isActive,
                         int adminId, string department, bool canManageProducts, bool canViewReports)
            : base(name, email, createdAt, isActive, UserRole.Admin)
        {
            AdminId           = adminId;
            Department        = department;
            CanManageProducts = canManageProducts;
            CanViewReports    = canViewReports;

            new List<User>().Add(this);
        }

        public override void DisplayProfile()
        {
            Console.WriteLine($"""
                -------- Admin Profile --------
                Name              : {Name}
                Email             : {Email}
                Admin ID          : {AdminId}
                Department        : {Department}
                Can Manage Products: {CanManageProducts}
                Can View Reports  : {CanViewReports}
                -------------------------------
                """);
        }
    }
}

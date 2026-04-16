using ShopSmart.Helpers;
using ShopSmart.Models;

namespace ShopSmart.Services
{
    /// <summary>Handles user registration for both Customer and Admin roles.</summary>
    public static class RegistrationService
    {
        /// <summary>Prompts for admin details, creates an AdminUser, and returns the name.</summary>
        public static string RegisterAdmin()
        {
            NotificationService.Notify("Registering new Admin...", NotificationType.Info);

            Console.Write("Enter Name       : "); string name       = Console.ReadLine() ?? "Admin";
            Console.Write("Enter Email      : "); string email      = Console.ReadLine() ?? "";
            Console.Write("Enter Department : "); string department = Console.ReadLine() ?? "General";

            Console.Write("Can Manage Products? (Y/N): ");
            bool canManage = (Console.ReadLine() ?? "").ToLower() == "y";

            Console.Write("Can View Reports? (Y/N): ");
            bool canReports = (Console.ReadLine() ?? "").ToLower() == "y";

            int adminId = AdminUser.AdminCounter++;
            var admin   = new AdminUser(name, email, DateTime.Now, true,
                                        adminId, department, canManage, canReports);
            User.Users.Add(admin);

            NotificationService.Notify($"Admin '{name}' (ID: {adminId}) registered.", NotificationType.Success);
            return name;
        }

        /// <summary>Prompts for customer details, creates a Customer, and returns the name.</summary>
        public static (string name, int customerId) RegisterCustomer()
        {
            NotificationService.Notify("Registering new Customer...", NotificationType.Info);

            Console.Write("Enter Name  : "); string name  = Console.ReadLine() ?? "Customer";
            Console.Write("Enter Email : "); string email = Console.ReadLine() ?? "";
            Console.Write("Enter Phone : "); string phone = Console.ReadLine() ?? "";
            Console.Write("Enter Password (not stored): "); Console.ReadLine();

            int customerId = Customer.CustomerCounter++;
            var customer   = new Customer(name, email, DateTime.Now, true,
                                          customerId, phone, 0, 0m);
            User.Users.Add(customer);

            NotificationService.Notify($"Customer '{name}' (ID: {customerId}) registered.", NotificationType.Success);
            return (name, customerId);
        }
    }
}

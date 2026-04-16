using ShopSmart.Helpers;

namespace ShopSmart.Models.Exceptions
{
    public class UnauthorizedActionException : ShopSmartException
    {
        public string   AttemptedAction { get; }
        public UserRole UserRole        { get; }

        public UnauthorizedActionException(string attemptedAction, UserRole userRole)
            : base($"Access denied. Role '{userRole}' cannot perform: '{attemptedAction}'.")
        {
            AttemptedAction = attemptedAction;
            UserRole        = userRole;
        }
    }
}

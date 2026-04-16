using ShopSmart.Helpers;

namespace ShopSmart.Models
{
    public abstract class User
    {
        private string   _name;
        private string   _email;
        private DateTime _createdAt;
        private bool     _isActive;
        private UserRole   _role;

        public string   Name      { get => _name;      set => _name = value; }
        public string   Email     { get => _email;     set => _email = value; }
        public DateTime CreatedAt { get => _createdAt; set => _createdAt = value; }
        public bool     IsActive  { get => _isActive;  set => _isActive = value; }
        public UserRole Role      { get => _role ; set => _role = value ; }

        public static List<User> Users { get; } = new();

        protected User(string name, string email, DateTime createdAt, bool isActive, UserRole role)
        {
            _name      = name;
            _email     = email;
            _createdAt = createdAt;
            _isActive  = isActive;
            Role       = role;

            new List<User>().Add(this);
        }

        public abstract void DisplayProfile();
    }
}

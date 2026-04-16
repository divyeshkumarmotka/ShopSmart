using ShopSmart.Models;
using ShopSmart.Services;

namespace ShopSmart.Services
{
    /// <summary>
    /// Manages the in-memory customer list and provides persistence.
    /// Cart state is NOT persisted because a cart is a temporary session artifact;
    /// once the session ends the in-progress items have no meaning for future sessions.
    /// </summary>
    public class CustomerStore
    {
        private readonly List<Customer> _customers = new();
        private readonly DataService    _data;

        public CustomerStore(DataService data) => _data = data;

        public IReadOnlyList<Customer> GetAll() => _customers.AsReadOnly();

        public void Add(Customer c) => _customers.Add(c);

        public Customer? FindById(int id)        => _customers.FirstOrDefault(c => c.CustomerId == id);

        public async Task<Customer?> FindByEmailAsync(string email)
        {
            await Task.CompletedTask; // fulfil async contract
            return _customers.FirstOrDefault(c =>
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public async Task SaveAsync()
        {
            await _data.SaveAsync("customers.json", _customers);
            await _data.LogActivityAsync("CUSTOMER_SAVE", $"{_customers.Count} customers saved");
        }

        public async Task LoadAsync()
        {
            var loaded = await _data.LoadAsync<List<Customer>>("customers.json");
            _customers.Clear();
            _customers.AddRange(loaded);
        }
    }
}

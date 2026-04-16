namespace ShopSmart.Models
{
    class Store
    {
        private string _adminName;
        private string _storeName;
        private string _currency;

        public Store(string adminName, string storeName, string currency)
        {
            this._adminName = adminName;
            this._storeName = storeName;
            this._currency = currency;
        }
        public void displayConfirmation()
        {
            Console.WriteLine($"Store {_storeName} configured successfully! Welcome, {_adminName}!");
        }

    }
}
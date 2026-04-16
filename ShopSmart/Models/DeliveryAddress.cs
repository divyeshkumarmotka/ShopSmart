namespace ShopSmart.Models
{
    public struct DeliveryAddress
    {
        private string _street = string.Empty;
        private string _city = string.Empty;
        private string _state = string.Empty;
        private int _pin;

        public string Street
        {
            get { return _street; }
            set { _street = value; }
        }

        public string City
        {
            get { return _city; }
            set { _city = value; }
        }

        public string State
        {
            get { return _state; }
            set { _state = value; }
        }

        public int Pin
        {
            get { return _pin; }
            set { _pin = value; }
        }

        public DeliveryAddress(string street, string city, string state, int pin)
        {
            Street = street;
            City   = city;
            State  = state;
            Pin    = pin;
        }

        public override string ToString() => $"{Street}, {City}, {State} - {Pin}";
    }
}

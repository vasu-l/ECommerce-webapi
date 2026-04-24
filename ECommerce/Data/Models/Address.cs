namespace ECommerce.Data.Models
{
    public class Address
    {
        public int Id { get; private set; }
        public int AccountId {  get; private set; }
        public string Type {  get; private set; }
        public string Street {  get; private set; }
        public string City { get; private set; }
        public string State { get; private set; }
        public string PinCode {  get; private set; }
        public string Country {  get; private set; }
        public bool IsDefault {  get; private set; }
        protected Address() { }
        public Address(int accountId, string type, string street, string city, string state, string pincode, string country)
        {
            if (string.IsNullOrWhiteSpace(street)) 
                throw new ArgumentException("Street is required.");
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City is required.");
            if (string.IsNullOrWhiteSpace(country))
                throw new ArgumentException("Country is required.");

            AccountId = accountId;
            Type = type;
            Street = street;
            City = city;
            State = state;
            PinCode = pincode;
            Country = country;
        }

        public void SetDefault()
        {
            IsDefault = true;
        }

        public void RemoveDefault()
        {
            IsDefault = false;
        }
    }
}

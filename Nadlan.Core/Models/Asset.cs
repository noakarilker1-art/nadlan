namespace ProjectNoaNadlan.Core.Models
{
    public class Asset
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public Double Price { get; set; }
        public int Size { get; set; }
        public int SizBedrooms { get; set; }
        public int Bathrooms { get; set; }
        public int Bedrooms { get; set; }
        public String PropertyType { get; set; }
        public DateOnly ListingDate { get; set; }
        public String Status { get; set; }
        public String Description { get; set; }
        public int BrokerId { get; set; }
        public Broker Broker { get; set; }
        public int PropertyOwnerId {  get; set; }
        public PropertyOwner PropertyOwner { get; set; }

    }
}

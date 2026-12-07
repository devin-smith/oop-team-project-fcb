namespace FountainCityBakery.Branches.RiversTrail
{
    public class OrderEntry
    {
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string OrderDate { get; set; }
        public string PickupDate { get; set; }
        public string Allergens { get; set; }
        public string SpecialRequests { get; set; }
    }
}

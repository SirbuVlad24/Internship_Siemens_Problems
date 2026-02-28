namespace SieMarket.Models
{
    public class Order
    {
        public int Id { get; set; }
        public required Customer Customer { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}

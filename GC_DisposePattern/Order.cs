namespace GC_DisposePattern
{
    public class Order
    {
        public string Id { get; set; }
        public double Price { get; set; }

        public Order(string id, double price)
        {
            Id = id;
            Price = price;
        }
        ~Order()
        {
            Console.WriteLine($"{Id} finalized.");
        }
    }
}

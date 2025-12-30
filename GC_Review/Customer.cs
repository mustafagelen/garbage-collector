namespace GC_Review
{
    public class Customer
    {
        public string Name { get; set; }
        public List<Order> Orders = new();
        public Customer(string name)
        {
            Name = name;
        }
        public void AddOrder(Order order)
        {
            Orders.Add(order);
        }   
        ~Customer()
        {
            Console.WriteLine($"{Name} finalized.");
        }
    }
}

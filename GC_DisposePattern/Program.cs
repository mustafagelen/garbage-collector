using GC_DisposePattern;

class Program
{
    static void Main(string[] args)
    {

        using var customer = LongLivedCustomer();
    }

    static Customer LongLivedCustomer()
    {
        Customer customer = new("Mustafa Gelen");
        customer.AddOrder(new Order("Order1", 100));
        customer.AddOrder(new Order("Order2", 200));
        return customer;
    }
}
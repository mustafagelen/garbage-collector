using GC_Review;

class Program
{
    static void Main(string[] args)
    {
        double totalPrice = ShortLivedOrders();
        GC.Collect();
        GC.WaitForPendingFinalizers();

        Console.WriteLine(new string('-',30));


        //JIT, bir değişkenin "artık kullanılmadığını" garanti edemiyorsa, onu GC root olarak canlı tutar.
        //Atama yapılmasa bile LongLivedCustomer metodundaki customer değişkeni JIT(Just-In-Time Compiler) tarafından canlı tutulur.
        //Bu nedenle yorum satırını kaldırdığınızda 'Mustafa Gelen' nesnesinin finalize olduğunu göremeyeceksiniz.

        //LongLivedCustomer(); -> Yorum satırını kaldırıp test etmenizde fayda var.

        var customer = LongLivedCustomer();

        GC.Collect();
        GC.WaitForPendingFinalizers();

    }

    //Kısa ömürlü nesneler burada oluşturuluyor. Döngü tamamlandığında bu nesnelere artık referans kalmıyor. İsteseniz dahi ulaşamazsınız.
    //Bu nedenle, GC tarafından scope dışına çıkıldığında toplanabilirler.
    static double ShortLivedOrders()
    {
        double totalPrice = 0;
        for (int i = 0; i < 3; i++)
        {
            Order order = new Order($"Order{i + 1}", (i + 1) * 100);
            totalPrice += order.Price;
        }
        return totalPrice;
    }

    //Uzun ömürlü nesneler burada oluşturuluyor. Metot tamamlandığında bile customer nesnesine hala referans var.
    static Customer LongLivedCustomer()
    {
        Customer customer = new("Mustafa Gelen");
        customer.AddOrder(new Order("Order1", 100));
        customer.AddOrder(new Order("Order2", 200));
        return customer;
    }
}
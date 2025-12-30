namespace GC_DisposePattern
{
    public class Customer : IDisposable
    {
        public string Name { get; set; }
        public List<Order> Orders = new();

        bool _disposed = false;

        // İşletim sistemi kaynağı (Unmanaged)
        private FileStream _reportFile;

        public Customer(string name)
        {
            Name = name;
        }
        public void AddOrder(Order order) => Orders.Add(order);
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            // Managed kaynakları serbest bırak
            if (disposing)
            {
                Orders.Clear();
                Orders = null!;
            }
            // Unmanaged kaynakları serbest bırak
            if (_reportFile != null)
            {
                _reportFile.Close();
                _reportFile.Dispose();
            }
            _disposed = true;
        }
        // Kullanıcının doğrudan çağırdığı metod (using bloğu sonunda burası çalışır)
        public void Dispose()
        {
            Dispose(true);
            // GC'ye: "Bu nesnenin temizliğini ben yaptım, Finalizer kuyruğuna alıp vakit kaybetme" der.
            GC.SuppressFinalize(this);
        }
        //Kullanıcı Dispose etmeyi unutursa GC tarafından son çare olarak çağrılır.
        ~Customer()
        {
            //Unmanaged kaynakları serbest bırakmak için finalize edici
            Dispose(false);

        }
    }
}

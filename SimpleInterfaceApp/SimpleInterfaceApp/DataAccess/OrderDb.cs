using System;


namespace SimpleInterfaceApp.DataAccess
{
    class OrderDb : ICrudable
    {
        public void Create()
        {
            Console.WriteLine("Order Created");
        }
        public void Read()
        {
            Console.WriteLine("Order Reading");
        }
        public void Update()
        {
            Console.WriteLine("Order Updated");
        }
        public void Delete()
        {
            Console.WriteLine("Order Deleted");
        }
    }
}

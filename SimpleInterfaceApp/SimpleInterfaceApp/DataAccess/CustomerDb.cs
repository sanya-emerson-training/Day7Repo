using System;

namespace SimpleInterfaceApp.DataAccess
{
     class CustomerDb : ICrudable
    {
        public void Create()
        {
            Console.WriteLine("Customer Created");
        }
        public void Read()
        {
            Console.WriteLine("Customer Reading");
        }
        public void Update()
        {
            Console.WriteLine("Customer Updated");
        }
        public void Delete()
        {
            Console.WriteLine("Customer Deleted");
        }
    }
}

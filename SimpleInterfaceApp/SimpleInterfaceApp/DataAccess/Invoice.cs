using System;

namespace SimpleInterfaceApp.DataAccess
{
     class Invoice : ICrudable
    {
        public void Create()
        {
            Console.WriteLine("Invoice Created");
        }
        public void Read()
        {
            Console.WriteLine("Invoice Reading");
        }
        public void Update()
        {
            Console.WriteLine("Invoice Updated");
        }
        public void Delete()
        {
            Console.WriteLine("Invoice Deleted");
        }
    }
}
using SimpleInterfaceApp.DataAccess;
using System;
namespace SimpleInterfaceApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DoDbOperations(new CustomerDb());

        }
        static void DoDbOperations(ICrudable obj)
        {
            Console.WriteLine("Doing Db Operations");
            obj.Create();
            obj.Read();
            obj.Update();
            obj.Delete();

        }
    }
}

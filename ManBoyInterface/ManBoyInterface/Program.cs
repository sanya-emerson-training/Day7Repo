using ManBoyInterface.Domain;
using System;

namespace ManBoyInterface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Man man = new Man();
            Boy boy = new Boy();
            AtTheparty(boy);
            AtTheMovies(boy);
            AtTheMovies(man);

        }
        static void AtTheparty(IEmotionable obj)
        {
            Console.WriteLine("At thne Party");
            obj.Cry();
            obj.Laugh();
        }
        static void AtTheMovies(IMannerable obj)
        {
            Console.WriteLine("At thne Movies");
            obj.Wish();
            obj.Depart();
        }
    }
}

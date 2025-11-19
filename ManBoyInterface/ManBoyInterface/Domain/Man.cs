using System;

namespace ManBoyInterface.Domain
{
    class Man : IMannerable
    {
        public void Wish()
        {
            Console.WriteLine("Man wishes");
        }
        public void Depart()
        {
            Console.WriteLine("Man is leaving");
        }
    }
}

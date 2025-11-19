using System;

namespace ManBoyInterface.Domain
{
    class Boy : IEmotionable , IMannerable
    {
        public void Wish()
        {
            Console.WriteLine("Boy wishes");
        }
        public void Depart()
        {
            Console.WriteLine("Boy is leaving");
        }
        public void Cry()
        {
            Console.WriteLine("Boy is crying"); 
        }
        public void Laugh()
        {
            Console.WriteLine("Boy is laughing");
        }
    }
}

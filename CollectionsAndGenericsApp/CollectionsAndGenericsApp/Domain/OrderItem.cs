using System;

namespace CollectionsAndGenericsApp.Domain
{
    class OrderItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Quantity { get; set; }
        public double UnitPrice { get; set; }

        public double TotalCost()
        {
            return Quantity * UnitPrice;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika17
{
     class Order
     {
        public int Id;
        public decimal Total;
        public Order(int id, decimal total)
        {
            Id = id;
            Total = total;
        }
        public override string ToString()
        {
            return $"{Id}, {Total}";
        }

     }
}

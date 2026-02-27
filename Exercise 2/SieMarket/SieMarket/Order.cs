using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SieMarket
{
    internal class Order
    {
        public string CustomerName { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public Order(string customerName)
        {
            CustomerName = customerName;
        }

        public void AddItem(OrderItem item)
        {
            Items.Add(item);
        }

        public decimal GetTotal()
        {
            return Items.Sum(Items => Items.GetTotal());
        }

        public decimal GetFinalPrice()
        {
            decimal total = GetTotal();
            if (total > 500)
            {
                //10% discount menas the customer pays 100% -10% = 90% so i multiply by 0.9
                total *= 0.9m;
            }
            return total;
        }
    }
}

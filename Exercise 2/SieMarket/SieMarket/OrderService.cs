using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SieMarket
{
    internal class OrderService
    {
       
        public static string GetTopCustomer(List<Order> orders)
        {
            Dictionary<string, decimal> totalPerCustomer = new Dictionary<string, decimal>();

            foreach (Order order in orders)
            {
                string customer = order.CustomerName;
                decimal finalPrice = order.GetFinalPrice();

                if (totalPerCustomer.ContainsKey(customer))
                {
                    totalPerCustomer[customer] += finalPrice;
                }
                else
                {
                    totalPerCustomer[customer] = finalPrice;
                }
            }

            string topCustomer = null;
            decimal maxSpent = 0;

            foreach (var pair in totalPerCustomer)
            {
                if (pair.Value > maxSpent)
                {
                    maxSpent = pair.Value;
                    topCustomer = pair.Key;
                }
            }

            return topCustomer;
        }

        public static Dictionary<string, int> GetPopularProducts(List<Order> orders)
        {
            Dictionary<string, int> productQuantities = new Dictionary<string, int>();

            foreach (Order order in orders)
            {
                foreach (OrderItem item in order.Items)
                {
                    if (productQuantities.ContainsKey(item.ProductName))
                    {
                        productQuantities[item.ProductName] =
                            productQuantities[item.ProductName] + item.Quantity;
                    }
                    else
                    {
                        productQuantities.Add(item.ProductName, item.Quantity);
                    }
                }
            }

            List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(productQuantities);

            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = i + 1; j < list.Count; j++)
                {
                    if (list[i].Value < list[j].Value)
                    {
                        KeyValuePair<string, int> temp = list[i];
                        list[i] = list[j];
                        list[j] = temp;
                    }
                }
            }

            Dictionary<string, int> sortedProducts = new Dictionary<string, int>();

            foreach (KeyValuePair<string, int> pair in list)
            {
                sortedProducts.Add(pair.Key, pair.Value);
            }

            return sortedProducts;
        }
    }
}

namespace SieMarket
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>();

            // ----- Order 1 -----
            Order order1 = new Order("Teodor");
            order1.AddItem(new OrderItem("Clock", 1, 200m));
            order1.AddItem(new OrderItem("Mouse",11, 25m));
            order1.AddItem(new OrderItem("Charger", 3, 5m));
            order1.AddItem(new OrderItem("Soundbar", 2, 125m));
            orders.Add(order1);

            // ----- Order 2 -----
            Order order2 = new Order("Ionut");
            order2.AddItem(new OrderItem("Keyboard", 7, 100m));
            order2.AddItem(new OrderItem("Soundbar", 2, 125m));
            orders.Add(order2);

            // ----- Order 3 -----
            Order order3 = new Order("Maria");
            order3.AddItem(new OrderItem("Headphones", 6, 50m));
            orders.Add(order3);

            // ----- Order 4 -----
            Order order4 = new Order("Andrei");
            order4.AddItem(new OrderItem("Extension cord", 2, 20m));
            order4.AddItem(new OrderItem("Charger", 9, 5m));
            order4.AddItem(new OrderItem("Memory stick", 12, 60m));
            orders.Add(order4);

            // ----- Order 5 -----
            Order order5 = new Order("Larisa");
            order5.AddItem(new OrderItem("Extension cord", 2, 20m));
            order5.AddItem(new OrderItem("Headphones", 3, 50m));
            orders.Add(order5);

            // ----- Order 6 -----
            Order order6 = new Order("Olivia");
            order6.AddItem(new OrderItem("Coffee machine", 1, 650m));
            order6.AddItem(new OrderItem("Mouse", 1, 25m));
            order6.AddItem(new OrderItem("Clock", 1, 200m));
            order6.AddItem(new OrderItem("Earbuds", 1, 117m));
            order6.AddItem(new OrderItem("E-reader", 1, 200m));
            orders.Add(order6);

            // ----- Order 7 -----
            Order order7 = new Order("Cecilia");
            order7.AddItem(new OrderItem("DVD - player", 1, 221m));
            order7.AddItem(new OrderItem("Earbuds", 1, 117m));
            orders.Add(order7);
            
            //  Show final price for each order
            foreach (var order in orders)
            {
                Console.WriteLine($"Customer: {order.CustomerName}, Final Price: {order.GetFinalPrice()} euro \n");
            }

            //  – Customer who spent the most
            string topCustomer = OrderService.GetTopCustomer(orders);
            Console.WriteLine("\nTop customer: " + topCustomer);

            //  – Popular products
            var popularProducts = OrderService.GetPopularProducts(orders);

            Console.WriteLine("\nPopular products:");
            foreach (var product in popularProducts)
            {
                Console.WriteLine($"{product.Key} - {product.Value} units sold");
            }
        }
    }
}

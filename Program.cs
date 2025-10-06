namespace Collections
{

    public class Program
    {
        static void Main()
        {
            var products = DataRepository.GetProducts();
            var stock = DataRepository.GetStock();

            Console.WriteLine("Produkter sorterade efter pris:");
            foreach (var p in OrderService.GetSortedProducts(products))
                Console.WriteLine($"{p.Name} - {p.Price} kr");

            Console.WriteLine("\nProdukter över 1000 kr:");
            foreach (var p in OrderService.GetFilteredProducts(products, 1000))
                Console.WriteLine($"{p.Name} - {p.Price} kr");

            Console.WriteLine("\nLagerstatus:");
            foreach (var kvp in stock)
                Console.WriteLine($"{kvp.Key}: {kvp.Value} st");

            var orders = new List<Order>
            {
                new Order { CustomerEmail = "anna@example.com", ProductNames = new List<string> { "Laptop", "Mouse" } },
                new Order { CustomerEmail = "ben@example.com", ProductNames = new List<string> { "Desk", "Chair" } }
            };

            Console.WriteLine("\nUnika produkter som har beställts:");
            foreach (var name in OrderService.GetUniqueProductNames(orders))
            {
                Console.WriteLine(name);
            }
                
            Console.WriteLine("\nOrderkö:");
            var orderQueue = new Queue<string>();
            orderQueue.Enqueue("Order #1");
            orderQueue.Enqueue("Order #2");
            OrderService.ProcessOrderQueue(orderQueue);

            Console.WriteLine("\nÅngra senaste beställning:");
            var orderHistory = new Stack<string>();
            orderHistory.Push("Order #1");
            orderHistory.Push("Order #2");
            OrderService.UndoLastOrder(orderHistory);
        }

    }
}

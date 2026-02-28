using SieMarket.Services;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var orderService = new OrderService();
            var productAnalytics = new ProductAnalytics();
            var dataSeedingService = new DataSeedingService();
            var uiService = new ConsoleUIService(orderService, productAnalytics);

            var customers = dataSeedingService.CreateSampleCustomers();
            var orders = dataSeedingService.CreateSampleOrders(customers);
            dataSeedingService.LinkOrdersToCustomers(customers, orders);

            uiService.DisplayOrderCalculations(customers);
            uiService.DisplayTopCustomer(customers);
            uiService.DisplayPopularProducts(customers);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Application error: {ex.Message}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}

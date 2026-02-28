using SieMarket.Interfaces;
using SieMarket.Models;

namespace SieMarket.Services
{
    public class ConsoleUIService
    {
        private readonly IOrderService _orderService;
        private readonly IProductAnalytics _productAnalytics;

        public ConsoleUIService(IOrderService orderService, IProductAnalytics productAnalytics)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            _productAnalytics = productAnalytics ?? throw new ArgumentNullException(nameof(productAnalytics));
        }

        public void DisplayOrderCalculations(List<Customer> customers)
        {
            try
            {
                Console.WriteLine("Order Price Calculations:");

                foreach (var customer in customers)
                {
                    foreach (var order in customer.Orders)
                    {
                        decimal subtotal = CalculateSubtotal(order);
                        decimal finalPrice = _orderService.CalculateOrderPrice(order);
                        
                        Console.WriteLine($"Order {order.Id} for {customer.Name}:");
                        Console.WriteLine($"  Subtotal: {subtotal:C}");
                        Console.WriteLine($"  Final Price: {finalPrice:C}");
                        
                        if (finalPrice < subtotal)
                        {
                            Console.WriteLine($"  (10% discount applied: {subtotal - finalPrice:C})");
                        }
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error displaying order calculations: {ex.Message}");
            }
        }

        public void DisplayTopCustomer(List<Customer> customers)
        {
            try
            {
                Console.WriteLine("Customer who spent the most money:");
                
                var result = _orderService.GetCustomerWhoSpentMostMoney(customers);
                if (result.HasValue)
                {
                    Console.WriteLine($"Top customer: {result.Value.Name}");
                    Console.WriteLine($"Total spent: {result.Value.TotalSpent:C}");
                }
                else
                {
                    Console.WriteLine("No customers found");
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error displaying top customer: {ex.Message}");
            }
        }

        public void DisplayPopularProducts(List<Customer> customers)
        {
            try
            {
                Console.WriteLine("Popular Products (Total Quantity Sold):");
                
                var popularProducts = _productAnalytics.GetPopularProducts(customers);
                foreach (var product in popularProducts.OrderByDescending(x => x.Value))
                {
                    Console.WriteLine($"{product.Key}: {product.Value} units");
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error displaying popular products: {ex.Message}");
            }
        }

        private decimal CalculateSubtotal(Order order)
        {
            return order.Items?.Sum(item => item.Quantity * item.UnitPrice) ?? 0;
        }
    }
}

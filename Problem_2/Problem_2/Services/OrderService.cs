using SieMarket.Interfaces;
using SieMarket.Models;

namespace SieMarket.Services
{
    public class OrderService : IOrderService
    {
        private const decimal DiscountThreshold = 500m;
        private const decimal DiscountMultiplier = 0.9m;

        public decimal CalculateOrderPrice(Order order)
        {
            ArgumentNullException.ThrowIfNull(order);

            if (order.Items is not { Count: > 0 })
                return 0;

            decimal subtotal = order.Items
                .Where(i => i is not null)
                .Sum(i => GetItemTotal(i!));

            return subtotal > DiscountThreshold ? subtotal * DiscountMultiplier : subtotal;
        }

        private static decimal GetItemTotal(OrderItem item)
        {
            if (item.Quantity <= 0)
                throw new InvalidOperationException($"Item quantity cannot be negative or zero. Product: {item.ProductName}");
            if (item.UnitPrice < 0)
                throw new InvalidOperationException($"Unit price cannot be negative. Product: {item.ProductName}");
            return item.Quantity * item.UnitPrice;
        }

        public (string Name, decimal TotalSpent)? GetCustomerWhoSpentMostMoney(List<Customer> customers)
        {
            try
            {
                if (customers == null || !customers.Any())
                    return null;

                var topCustomer = customers
                    .Select(c => new { Customer = c, TotalSpent = c.Orders?.Sum(o => CalculateOrderPrice(o)) ?? 0 })
                    .OrderByDescending(x => x.TotalSpent)
                    .FirstOrDefault();

                if (topCustomer == null)
                    return null;

                return (topCustomer.Customer.Name, topCustomer.TotalSpent);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error finding top customer: {ex.Message}", ex);
            }
        }
    }
}

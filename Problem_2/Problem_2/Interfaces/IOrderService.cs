using SieMarket.Models;

namespace SieMarket.Interfaces
{
    public interface IOrderService
    {
        decimal CalculateOrderPrice(Order order);
        (string Name, decimal TotalSpent)? GetCustomerWhoSpentMostMoney(List<Customer> customers);
    }
}

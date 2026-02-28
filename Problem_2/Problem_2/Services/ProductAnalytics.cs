using SieMarket.Interfaces;
using SieMarket.Models;

namespace SieMarket.Services
{
    public class ProductAnalytics : IProductAnalytics
    {
        public Dictionary<string, int> GetPopularProducts(List<Customer> customers)
        {
            try
            {
                if (customers == null)
                    return new Dictionary<string, int>();

                return customers
                    .Where(c => c?.Orders != null)
                    .SelectMany(c => c.Orders)
                    .Where(o => o?.Items != null)
                    .SelectMany(o => o.Items)
                    .Where(i => i != null && i.Quantity > 0 && !string.IsNullOrWhiteSpace(i.ProductName))
                    .GroupBy(i => i.ProductName)
                    .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error getting popular products: {ex.Message}", ex);
            }
        }
    }
}

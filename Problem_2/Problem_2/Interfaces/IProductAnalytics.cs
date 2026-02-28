using SieMarket.Models;

namespace SieMarket.Interfaces
{
    public interface IProductAnalytics
    {
        Dictionary<string, int> GetPopularProducts(List<Customer> customers);
    }
}

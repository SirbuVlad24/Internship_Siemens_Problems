using SieMarket.Models;

namespace SieMarket.Services
{
    public class DataSeedingService
    {
        public List<Customer> CreateSampleCustomers()
        {
            try
            {
                return new List<Customer>
                {
                    new Customer { Id = 1, Name = "Aurel Vlaicu", Email = "aurel@yahoo.com" },
                    new Customer { Id = 2, Name = "Mihai Viteazu", Email = "mihaimihai@gmail.com" },
                    new Customer { Id = 3, Name = "Vlad Sirbu", Email = "vladsirbu@yahoo.com" }
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error creating sample customers: {ex.Message}", ex);
            }
        }

        public List<Order> CreateSampleOrders(List<Customer> customers)
        {
            try
            {
                if (customers == null || !customers.Any())
                    throw new ArgumentException("Customers list cannot be null or empty");

                var orders = new List<Order>();

                orders.AddRange(new List<Order>
                {
                    new Order
                    {
                        Id = 1,
                        Customer = customers[0],
                        OrderDate = DateTime.Now.AddDays(-10),
                        Items = new List<OrderItem>
                        {
                            new OrderItem { Id = 1, ProductName = "Carte", Quantity = 3, UnitPrice = 30 },
                            new OrderItem { Id = 2, ProductName = "Semn de Carte", Quantity = 10, UnitPrice = 25.50m }
                        }
                    },
                    new Order
                    {
                        Id = 2,
                        Customer = customers[0],
                        OrderDate = DateTime.Now.AddDays(-5),
                        Items = new List<OrderItem>
                        {
                            new OrderItem { Id = 3, ProductName = "Aspirator", Quantity = 15, UnitPrice = 89.99m }
                        }
                    }
                });

                orders.Add(new Order
                {
                    Id = 3,
                    Customer = customers[1],
                    OrderDate = DateTime.Now.AddDays(-7),
                    Items = new List<OrderItem>
                    {
                        new OrderItem { Id = 4, ProductName = "Calorifer", Quantity = 2, UnitPrice = 699.99m },
                        new OrderItem { Id = 5, ProductName = "Ghiozdan", Quantity = 20, UnitPrice = 149.99m }
                    }
                });

                orders.Add(new Order
                {
                    Id = 4,
                    Customer = customers[2],
                    OrderDate = DateTime.Now.AddDays(-3),
                    Items = new List<OrderItem>
                    {
                        new OrderItem { Id = 6, ProductName = "Tableta", Quantity = 10, UnitPrice = 399.99m },
                        new OrderItem { Id = 7, ProductName = "Husa", Quantity = 4, UnitPrice = 29.99m }
                    }
                });

                return orders;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error creating sample orders: {ex.Message}", ex);
            }
        }

        public void LinkOrdersToCustomers(List<Customer> customers, List<Order> orders)
        {
            try
            {
                if (customers == null || orders == null)
                    throw new ArgumentException("Customers and orders cannot be null");

                customers.ForEach(c => c.Orders.Clear());
                var ordersByCustomer = orders.GroupBy(o => o.Customer.Id);
                foreach (var group in ordersByCustomer)
                {
                    var customer = customers.FirstOrDefault(c => c.Id == group.Key);
                    if (customer != null)
                    {
                        customer.Orders.AddRange(group);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error linking orders to customers: {ex.Message}", ex);
            }
        }
    }
}

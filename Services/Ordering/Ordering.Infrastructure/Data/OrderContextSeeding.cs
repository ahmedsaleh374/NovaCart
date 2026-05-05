using Microsoft.Extensions.Logging;
using Ordering.Core.Entities;

namespace Ordering.Infrastructure.Data
{
    public class OrderContextSeeding
    {
        public static async Task SeedAsync(OrderContext orderContext, ILogger<OrderContextSeeding> logger)
        {
            if (!orderContext.Orders.Any())
            {
                orderContext.Orders.AddRange(GetOrders());
                await orderContext.SaveChangesAsync();
                logger.LogInformation($"Ordering Database {typeof(OrderContext).Name} seeding");
            }
        }

        public static IEnumerable<Order> GetOrders()
        {
            return new List<Order>()
            {
                new()
                {
                    UserName = "AhmedSaleh",
                    FirstName = "Ahmed",
                    LastName = "Saleh",
                    EmailAddress = "AhmedSaleh@ecommerce.com",
                    AddressLine = "cairo",
                    Country = "Egypt",
                    TotalPrice = 750,
                    State = "EG",
                    ZipCode = "11511",

                    CardName = "Visa",
                    CardNumber = "1234567890123",
                    CreatedBy = "Ahmed",
                    Expiration = "12/26",
                    Cvv = "123",
                    PaymentMethod =1,
                    LastModifiedBy = "Ahmed",
                }

            };
        }
    }
}

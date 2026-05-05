using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ordering.Infrastructure.Data
{
    public class OrderContextFactory : IDesignTimeDbContextFactory<OrderContext>
    {
        public OrderContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<OrderContext>();
            optionsBuilder.UseSqlServer("Server= localhost; Database= OrderDB;User Id=sa; Password=P@ssw0rd123;Trust Server Certificate=True");
            return new OrderContext(optionsBuilder.Options);
        }
    }
}

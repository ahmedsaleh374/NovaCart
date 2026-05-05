using Microsoft.EntityFrameworkCore;
using Ordering.Core.Entities;

namespace Ordering.Infrastructure.Data
{
    public class OrderContext : DbContext
    {
        public OrderContext(DbContextOptions<OrderContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            foreach (var Entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (Entry.State)
                {
                    case EntityState.Added:
                        Entry.Entity.CreatedDate = DateTime.Now;
                        Entry.Entity.CreatedBy = "Ahmed Saleh"; //TODO replace with Auth server 
                        break;
                    case EntityState.Modified:
                        Entry.Entity.LastModifiedDate = DateTime.Now;
                        Entry.Entity.LastModifiedBy = "Ahmed Saleh";
                        break;
                }

            }
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
    }
}

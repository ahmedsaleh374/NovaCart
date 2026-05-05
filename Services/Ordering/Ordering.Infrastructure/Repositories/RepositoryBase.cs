using Microsoft.EntityFrameworkCore;
using Ordering.Core.Entities;
using Ordering.Core.Repositories;
using Ordering.Infrastructure.Data;
using System.Linq.Expressions;

namespace Ordering.Infrastructure.Repositories
{
    public class RepositoryBase<T> : IAsyncRepository<T> where T : BaseEntity
    {
        protected readonly OrderContext _orderContext;
        public RepositoryBase(OrderContext orderContext)
        {
            _orderContext = orderContext;
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
            => await _orderContext.Set<T>().ToListAsync();


        public async Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>> predicate)
            => await _orderContext.Set<T>().Where(predicate).ToListAsync();

        public async Task<T?> GetAsync(int id)
            => await _orderContext.Set<T>().FindAsync(id);
        public async Task<T> AddAsync(T entity)
        {
            await _orderContext.Set<T>().AddAsync(entity);
            await _orderContext.SaveChangesAsync();
            return entity;
        }
        public async Task UpdateAsync(T entity)
        {
            _orderContext.Set<T>().Update(entity);  //my version 
           // _orderContext.Entry(entity).State = EntityState.Modified;
            await _orderContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _orderContext.Set<T>().Remove(entity);
            await _orderContext.SaveChangesAsync();
        }




    }
}

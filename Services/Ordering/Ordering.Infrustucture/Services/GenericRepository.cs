using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Ordering.Core.Common;
using Ordering.Core.Repositories;
using Ordering.Infrustucture.Data;

namespace Ordering.Infrustucture.Services;
public class GenericRepository<T>(OrderContext context) : IGenericRepository<T> where T : BaseEntity
{
    //test
    public async Task<T> AddAsync(T entity)
    {
        context.Set<T>().Add(entity);
        await SaveChangeAsync();
        return entity;
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> expression)
    {
        return await context.Set<T>().AnyAsync(expression);
    }

    public async Task DeleteAsync(T entity)
    {
       //context.Entry(entity).State=EntityState.Deleted;
       context.Set<T>().Remove(entity);
        await SaveChangeAsync();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await context.Set<T>().ToListAsync();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>> predicate)
    {
       return await context.Set<T>().Where(predicate).ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        //return await context.Set<T>().Where(x=>x.Id== id).FirstOrDefaultAsync();
        return await context.Set<T>().FindAsync(id);
    }

    public async Task<bool> SaveChangeAsync(CancellationToken cancellationToken = default)
    {
      return await  context.SaveChangesAsync(cancellationToken)>0;
    }

    public async Task UpdateAsync(T entity)
    {
        context.Entry(entity).State = EntityState.Modified;
        await SaveChangeAsync();
    }
}


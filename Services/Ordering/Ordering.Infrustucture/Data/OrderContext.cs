using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Ordering.Core.Common;
using Ordering.Core.Entities;

namespace Ordering.Infrustucture.Data;
public class OrderContext(DbContextOptions<OrderContext> options) : DbContext(options)
{
    public DbSet<Order> Order { get; set; }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach(var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch(entry.State)
            {
                case EntityState.Modified:
                    entry.Entity.DateModified = DateTime.Now;
                    entry.Entity.ModifiedBy = "Ali";
                    entry.Entity.Version += 1;
                    break;
                case EntityState.Added:
                    entry.Entity.DateCreate= DateTime.Now;
                    entry.Entity.CreateBy = "Ali";
                    entry.Entity.DateModified = DateTime.Now;
                    entry.Entity.ModifiedBy = "Ali";
                    entry.Entity.Version += 1;
                    break;
                case EntityState.Detached:
                    break;
                case EntityState.Unchanged:
                    break;
                case EntityState.Deleted:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}

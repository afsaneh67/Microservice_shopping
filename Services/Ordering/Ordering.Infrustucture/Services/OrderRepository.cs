using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ordering.Core.Entities;
using Ordering.Core.Repositories;
using Ordering.Infrustucture.Data;

namespace Ordering.Infrustucture.Services;
public class OrderRepository(OrderContext context) : GenericRepository<Order>(context), IOrderRepository
{
    //test2
    private readonly OrderContext _context = context;
    public async Task<IEnumerable<Order>> GetOrderByUserName(string userName)
    {
      return  await _context.Order.Where(x => x.UserName == userName).ToListAsync();
    }
}

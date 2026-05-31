using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ordering.Core.Entities;

namespace Ordering.Core.Repositories;
public interface IOrderRepository:IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetOrderByUserName(string userName);
}

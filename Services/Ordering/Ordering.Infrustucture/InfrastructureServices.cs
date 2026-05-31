using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Core.Repositories;
using Ordering.Infrustucture.Data;
using Ordering.Infrustucture.Services;

namespace Ordering.Infrustucture;
public static class InfrastructureServices
{
    public static IServiceCollection AddInfrastructureService(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddDbContext<OrderContext>(o =>
        {
            o.UseSqlServer(configuration.GetConnectionString("OrderingConnectionString"));
        });
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped(typeof(IOrderRepository), typeof(OrderRepository));

        return services;
    }

}

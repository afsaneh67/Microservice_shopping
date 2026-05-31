using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Ordering.Infrustucture.Data;
public class OrderContextFactory : IDesignTimeDbContextFactory<OrderContext>
{
    //در زمان مایگریشن تابع زیر اجرا می شود
    public OrderContext CreateDbContext(string[] args)
    {
       var optionBuilder=new DbContextOptionsBuilder<OrderContext>();
        var conf = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        var connectionString = conf.GetConnectionString("");
        optionBuilder.UseSqlServer(connectionString);
        //Seed Data EF Core 9
        //async optionBuilder.UseAsyncSeeding (async(context, _, token)) => { await OrderSeedData.SeedAsync(context); };

        return new OrderContext(optionBuilder.Options);
    }
}

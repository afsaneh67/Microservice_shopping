using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Discount.Infrustucture.Extensions;
public static class DbExtensions
{
    public static IHost MigrateDatabase<TContext>(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var serviceProvide = scope.ServiceProvider;
        var logger = serviceProvide.GetRequiredService<ILogger<TContext>>();
        var configuration = serviceProvide.GetRequiredService<IConfiguration>();
        try
        {
            logger.LogInformation("Start Migration on {DbContextName}", typeof(TContext).Name);
            //Maigreted
            ApplyMigrateOnDB(configuration);

            //
            logger.LogInformation("Database was Migrated");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "an error accured in the database {DbContextName}", typeof(TContext).Name);
            throw;
        }

        return host;
    }

    private static void ApplyMigrateOnDB(IConfiguration configuration)
    {
        var retry = 5;
        while (retry > 0)
        {
            try
            {
                using var connection = new NpgsqlConnection(configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
                connection.Open();
                using var cmd = new NpgsqlCommand();
                cmd.Connection = connection;

                //حذف جدول
                cmd.CommandText = "DROP TABLE IF EXISTS Coupon";
                cmd.ExecuteNonQuery();


                //ایجاد جدول
                cmd.CommandText = @"CREATE TABLE Coupon 
(
Id SERIAL PRIMARY KEY,
ProductId TEXT,
ProductName VARCHAR(500) NOT NULL,
Description TEXT,Amount INT)";
                cmd.ExecuteNonQuery();

                //Seed Data1
                cmd.CommandText = "INSERT INTO Coupon (ProductName,ProductId,Description,Amount) VALUES ('Eyeshadow Palette with Mirror','66b6a1010000000000000002','The Eyeshadow Palette with Mirror offers a versatile range of eyeshadow shades for creating stunning eye looks. With a built-in mirror, its convenient for on-the-go makeup application.',500);";
                cmd.ExecuteNonQuery();

                //Seed Data2
                cmd.CommandText = "INSERT INTO Coupon (ProductName,ProductId,Description,Amount) VALUES ('Powder Canister','66b6a1010000000000000003','The Powder Canister is a finely milled setting powder designed to set makeup and control shine. With a lightweight and translucent formula, it provIdes a smooth and matte finish.',700);";
                cmd.ExecuteNonQuery();
                break;


            }
            catch (Exception ex)
            {
                retry--;
                if (retry == 0)
                {
                    throw;
                }
                Thread.Sleep(2000);
            }
        }
    }
}


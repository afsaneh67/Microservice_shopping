using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Discount.Core.Entities;
using Discount.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Discount.Infrustucture.Services;
public class DiscountRepository(IConfiguration configuration) : IDiscountRepository
{
    private readonly string? _connectionString
        = configuration.GetValue<string>("DatabaseSettings:ConnectionString");

    public async Task<bool> CreateDiscount(Coupon coupon)
    {
        await using var Connection=new NpgsqlConnection(_connectionString);
        const string sql = "INSERT INTO Coupon (ProductName,ProductId,Description,Amount) VALUES (@ProductName,@ProductId,@Description,@Amount)";
        var affected = await Connection.ExecuteAsync(sql, coupon);
        return affected > 0;
    }

    public async Task<bool> DeleteDiscountByProductId(string productId)
    {
        await  using var Connectionn=new NpgsqlConnection(_connectionString);
        var sql = "DELETE FROM COUPON WHERE ProductId=@ProductId";
        var affected =await Connectionn.ExecuteAsync(sql, new { ProductId = productId });
        return affected > 0;

    }

    public async Task<bool> DeleteDiscountByProductName(string productName)
    {
        await using var Connection=new NpgsqlConnection(_connectionString);
        var sql = "DELETE FROM Coupon WHERE ProductName=@ProductName";
        var affected =await Connection.ExecuteAsync(sql, new { ProductName = productName });
        return affected > 0;
    }

    public async Task<Coupon> GetBDiscountByProductId(string productId)
    {
        await using var Connection = new NpgsqlConnection(_connectionString);
        var sql = "SELECT * FROM Coupon WHERE ProductId=@ProductId";
        var Coupons=await Connection.QueryFirstOrDefaultAsync<Coupon>(sql, new {ProductId=productId});
        return Coupons;
    }

    public async Task<Coupon> GetDiscountByProductName(string productName)
    {
        await using var Connection=new NpgsqlConnection(_connectionString);
        var sql = "SELECT * FROM Coupon WHERE ProductName=@ProductName";
        var Coupons =await Connection.QueryFirstOrDefaultAsync(sql, new { ProductName = productName });
        return Coupons;
    }

    public async Task<bool> UpdateDiscount(Coupon coupon)
    {
        await using var Connection = new NpgsqlConnection(_connectionString);
        var sql = "UPDATE Coupon SET ProductName=@ProductName,ProductId=@ProductId,Description=@Description,Amount=@Amount WHERE Id=@Id";
        var parameters = new { coupon.ProductName, coupon.ProductId, coupon.Description, coupon.Amount, coupon.Id };
        var affected = await Connection.ExecuteAsync(sql, parameters);
        return affected > 0;
    }
}


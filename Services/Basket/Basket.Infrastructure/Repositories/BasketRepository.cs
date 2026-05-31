using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Basket.Core.Entities;
using Basket.Core.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace Basket.Infrastucture.Repositories;

public class BasketRepository(IDistributedCache redis) : IBasketRepository
{
    public static string GetBasketKey(string userName) => $"basket:{userName}";
    public async Task DeleteBasket(string userName)
    {
      await redis.RemoveAsync(userName);
    }

    public async Task<ShoppingCart?> GetBasket(string userName)
    {
        var basket = await redis.GetStringAsync(GetBasketKey(userName));
        return string.IsNullOrEmpty(basket) ? null : JsonConvert.DeserializeObject<ShoppingCart>(basket);
    }

    public async Task<ShoppingCart> UpdateBasket(ShoppingCart shoppingCart)
    {
        if (string.IsNullOrWhiteSpace(shoppingCart.UserName))
            throw new ArgumentException("username must be provided");
        var options = new DistributedCacheEntryOptions
        { AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1) };

        await redis.SetStringAsync(
            GetBasketKey(shoppingCart.UserName), JsonConvert.SerializeObject(shoppingCart), options);

        return await GetBasket(shoppingCart.UserName);
       
    }
}


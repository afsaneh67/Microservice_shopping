using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Basket.Core.Entities;

namespace Basket.Application.Response;
    public class ShoppingCartResponse
    {
    public Guid Guid { get; set; }
    public string? UserName { get; set; }
    public decimal TotalPrice { get; set; }
    public List<ShoppingCartItems> Items { get; set; } = [];
    public ShoppingCartResponse()
    {

    }
    public ShoppingCartResponse(string userName)
    {
        UserName = userName;
    }
    public decimal CalculateOriginalPrice()
    {
        return Items.Sum(x => x.Quantity * x.Price);
    }
}

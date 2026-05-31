using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Core.Entities;
    public class ShoppingCart(string username)
    {
    public Guid Guid { get; set; } = Guid.NewGuid();
    public string UserName { get; set; } = username;
    //public string UserId { get; set; } = userid;
    public List<ShoppingCartItems> Items { get; set; } = [];
    public decimal CalculateOriginalPrice()
    {
        return Items.Sum(x => x.Quantity * x.Price);
    }
    
    }


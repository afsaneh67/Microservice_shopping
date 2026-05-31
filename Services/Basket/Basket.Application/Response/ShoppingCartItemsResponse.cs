using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Basket.Core.Entities;

namespace Basket.Application.Response;
    public class ShoppingCartItemsResponse
    {
    public int Quantity { get; set; } = 1;
    public string? ProductId { get; set; }
    public string? ImageFile { get; set; }
    public string? ProductName { get; set; }
    public decimal Price { get; set; }

}

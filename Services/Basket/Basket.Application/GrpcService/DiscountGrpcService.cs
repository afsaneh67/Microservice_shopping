using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Application.GrpcService;
public class DiscountGrpcService(DiscountProtoService.DiscountProtoServiceClient client)
{
    public async Task<CouponModel> GetDiscountByNameAsync(string productName)
    {
        var request = new GetDiscountByNameRequest { ProductName = productName };
        return await client.GetDiscountByNameAsync(request);
    }

    public async Task<CouponModel> GetDiscountByIdAsync(string productId)
    {
        var request = new GetdiscountByIdRequest { ProductId = productId };
        return await client.GetDiscountByIdAsync(request);
    }
}


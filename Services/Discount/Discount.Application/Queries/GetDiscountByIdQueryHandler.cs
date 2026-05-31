using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Discount.Core.Interfaces;
using Grpc.Core;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Discount.Application.Queries;
public class GetDiscountByIdQuery: IRequest<CouponModel>
{
    public string ProductId { get; set; }
    public GetDiscountByIdQuery(string productId)
    {
        ProductId = productId;
    }
}
public class GetDiscountByIdQueryHandler(IDiscountRepository discountRepository
    ,IMapper mapper,ILogger<GetDiscountByIdQueryHandler> logger) : IRequestHandler<GetDiscountByIdQuery, CouponModel>
{
    public async Task<CouponModel> Handle(GetDiscountByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await discountRepository.GetBDiscountByProductId(request.ProductId);
        if (entity == null)
        {

            throw new RpcException(new Status(StatusCode.NotFound, $"Discount Not Found for {request.ProductId}"));
        }
        logger.LogInformation("Discount: {ProductName},Amount:{Amount}", entity.ProductName, entity.Amount);
        return mapper.Map<CouponModel>(entity);
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Discount.Core.Interfaces;
using Grpc.Core;
using MediatR;

namespace Discount.Application.Queries;
public class GetDiscountByNameQuery:IRequest<CouponModel>
{
    public string ProductName { get; set; }
    public GetDiscountByNameQuery(string productName)
    {
        ProductName = productName;
    }
}
public class GetDiscountByNameQueryHandler(IDiscountRepository discountRepository,IMapper mapper) : IRequestHandler<GetDiscountByNameQuery, CouponModel>
{
    public async Task<CouponModel> Handle(GetDiscountByNameQuery request, CancellationToken cancellationToken)
    {
        var entity = await discountRepository.GetDiscountByProductName(request.ProductName);
        if (entity == null)
        {

            throw new RpcException(new Status(StatusCode.NotFound, $"Discount Not Found for {request.ProductName}"));
        }
        return mapper.Map<CouponModel>(entity);
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Discount.Core.Entities;
using Discount.Core.Interfaces;
using Grpc.Core;
using MediatR;

namespace Discount.Application.Commands;

public class UpdateDiscountCommand:IRequest<CouponModel>
{
    public CouponModel CouponModel { get; set; }
    public UpdateDiscountCommand(CouponModel couponModel)
    {
        CouponModel = couponModel;
    }

}

public class UpdateDiscountCommandHandler(IDiscountRepository discountRepository,IMapper mapper) : IRequestHandler<UpdateDiscountCommand, CouponModel>
{
    public async Task<CouponModel> Handle(UpdateDiscountCommand request, CancellationToken cancellationToken)
    {
        var entity = mapper.Map<Coupon>(request.CouponModel);
        var result=await discountRepository.UpdateDiscount(entity);
        if(result) return request.CouponModel;
        throw new RpcException(new Status(StatusCode.Unknown, $"I didnt able to update a entity for discount"));

    }
}

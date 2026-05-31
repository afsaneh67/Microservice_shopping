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
public class CreateDiscountCommand:IRequest<CouponModel>
{
    public CouponModel CouponModel { get; set; }

    public CreateDiscountCommand(CouponModel couponModel)
    {
        CouponModel = couponModel;
    }
}
public class CreateDiscountCommandHandler (IDiscountRepository discountRepository,IMapper mapper): IRequestHandler<CreateDiscountCommand, CouponModel>
{
    public async Task<CouponModel> Handle(CreateDiscountCommand request, CancellationToken cancellationToken)
    {
        var entity = mapper.Map<Coupon>(request.CouponModel);
        var result =await discountRepository.CreateDiscount(entity);
        if (result) return request.CouponModel;
        throw new RpcException(new Status(StatusCode.Unknown, $"I didnt able to create a new entity for discount"));
    }
}

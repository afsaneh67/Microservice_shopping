using Discount.Application.Commands;
using Discount.Application.Queries;
using Grpc.Core;
using MediatR;

namespace Discount.Api.Services;
    public class DiscountService(IMediator mediator):DiscountProtoService.DiscountProtoServiceBase
    {
    public override async Task<CouponModel> GetDiscountById(GetdiscountByIdRequest request, ServerCallContext context)
    {
        var query = new GetDiscountByIdQuery(request.ProductId);
        return await mediator.Send(query);
    }


    public override Task<CouponModel> GetDiscountByName(GetDiscountByNameRequest request, ServerCallContext context)
    {
        var query = new GetDiscountByNameQuery(request.ProductName);
        return mediator.Send(query);
    }
    public override Task<CouponModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
    {
        var command = new UpdateDiscountCommand(request.Coupon);
        return mediator.Send(command);
    }

    public override async Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
       var command=new CreateDiscountCommand(request.Coupon);
        return await mediator.Send(command);
    }

    public override async Task<DeleteDiscountResponse> DeleteDiscountById(DeleteDiscountByIdRequest request, ServerCallContext context)
    {
        var command = new DeleteDiscountByIdCommand(request.ProductId);
        var result= await mediator.Send(command);
        return new DeleteDiscountResponse() { Success = result };
    }
    public override async Task<DeleteDiscountResponse> DeleteDiscountByName(DeleteDiscountByNameRequest request, ServerCallContext context)
    {
       var command=new DeleteDiscountByNameCommand(request.ProductName);
        var result=await mediator.Send(command);
        return new DeleteDiscountResponse() {Success = result};
    }
}


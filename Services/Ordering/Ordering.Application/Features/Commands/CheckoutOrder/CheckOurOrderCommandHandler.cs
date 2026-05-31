using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Core.Entities;
using Ordering.Core.Repositories;

namespace Ordering.Application.Features.Commands.CheckoutOrder;
public class CheckOurOrderCommand:IRequest<int>
{
    public string? UserName { get; set; }
    public decimal TotalPrice { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? EmailAddress { get; set; }
    public string? AddressLine { get; set; }
    public string? State { get; set; }
    public PaymentMethodEnum PaymentMethod { get; set; }
}
public class CheckOurOrderCommandHandlerV2(IOrderRepository orderRepository
    ,IMapper mapper,ILogger<CheckOurOrderCommandHandlerV2> logger)
    : IRequestHandler<CheckOurOrderCommand, int>
{
    public async Task<int> Handle(CheckOurOrderCommand request, CancellationToken cancellationToken)
    {
        var entity = mapper.Map<Order>(request);
        var result=await orderRepository.AddAsync(entity);
        logger.LogInformation("CheckOurOrderCommandHandler {orderId}", result.Id);
        return result.Id;
    }
}


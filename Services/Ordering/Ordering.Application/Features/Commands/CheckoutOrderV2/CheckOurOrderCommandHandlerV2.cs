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

namespace Ordering.Application.Features.Commands.CheckoutOrderV2;
public class CheckOurOrderCommandV2:IRequest<int>
{
    public string? UserName { get; set; }
    public decimal TotalPrice { get; set; }
}
public class CheckOurOrderCommandHandlerV2(IOrderRepository orderRepository
    ,IMapper mapper,ILogger<CheckOurOrderCommandHandlerV2> logger)
    : IRequestHandler<CheckOurOrderCommandV2, int>
{
    public async Task<int> Handle(CheckOurOrderCommandV2 request, CancellationToken cancellationToken)
    {
        var entity = mapper.Map<Order>(request);
        var result=await orderRepository.AddAsync(entity);
        logger.LogInformation("CheckOurOrderCommandHandlerV2 {orderId}", result.Id);
        return result.Id;
    }
}


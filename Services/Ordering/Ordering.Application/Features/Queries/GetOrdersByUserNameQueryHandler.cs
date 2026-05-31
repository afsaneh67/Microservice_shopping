using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MapsterMapper;
using MediatR;
using Ordering.Application.Responses;
using Ordering.Core.Repositories;

namespace Ordering.Application.Features.Queries;
public class GetOrdersByUserNameQuery:IRequest<List<OrderResponse>>
{
    public string UserName { get; set; }

    public GetOrdersByUserNameQuery(string userName)
    {
        UserName = userName;
    }
}
public class GetOrdersByUserNameQueryHandler(IOrderRepository orderRepository,IMapper mapper) : IRequestHandler<GetOrdersByUserNameQuery, List<OrderResponse>>
{
    public async Task<List<OrderResponse>> Handle(GetOrdersByUserNameQuery request, CancellationToken cancellationToken)
    {
        var result = await orderRepository.GetOrderByUserName(request.UserName);
        return mapper.Map<List<OrderResponse>>(result);
    }
}


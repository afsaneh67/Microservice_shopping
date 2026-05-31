using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MapsterMapper;
using MediatR;
using Ordering.Core.Exceptions;
using Ordering.Core.Repositories;

namespace Ordering.Application.Features.Commands.DeleteOrder;
public class DeleteOrderCommand:IRequest
{
    public int Id { get; set; }

    public DeleteOrderCommand(int id)
    {
        Id = id;
    }
}
public class DeleteOrderCommandHandler(IOrderRepository orderRepository,IMapper mapper) : IRequestHandler<DeleteOrderCommand>
{
    public async Task Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order=await orderRepository.GetByIdAsync(request.Id);
        if (order == null) throw new GlobalNotFoundException(nameof(order), request.Id);
        await orderRepository.DeleteAsync(order);
    }
}

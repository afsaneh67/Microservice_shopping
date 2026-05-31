using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ordering.Application.Features.Commands.CheckoutOrder;
using Ordering.Application.Features.Commands.DeleteOrder;
using Ordering.Application.Features.Commands.UpdateOrder;
using Ordering.Application.Features.Queries;
using Ordering.Application.Responses;

namespace Ordering.Api.Controllers
{
    public class OrderController(IMediator mediator) : ApiController
    {
        [HttpGet("{userName}")]
        public async Task<ActionResult<List<OrderResponse>>> GetOrderByUserName(string userName,CancellationToken cancellationToken)
        {
            //var query=new GetOrdersByUserNameQuery(userName);
            //var result = await mediator.Send(query, cancellationToken);
            //return Ok(result);

            return Ok(await mediator.Send(new GetOrdersByUserNameQuery(userName),cancellationToken));
        }

        [HttpPost]
        public async Task<ActionResult<int>> CheckOutOrder([FromBody] CheckOurOrderCommand command,CancellationToken cancellationToken)
        {
            return Ok(await mediator.Send(command,cancellationToken));
        }


        [HttpPut]
        public async Task<ActionResult> UpdateOrder([FromBody] UpdateOrderCommand command, CancellationToken cancellationToken)
        {
            await mediator.Send(command, cancellationToken);
            return Ok();//200
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteOrder(int id, CancellationToken cancellationToken)
        {
            var query = new DeleteOrderCommand(id);
            await mediator.Send(query, cancellationToken);
            return NoContent();//204
        }

    }
}

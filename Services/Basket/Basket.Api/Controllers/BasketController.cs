using Asp.Versioning;
using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.Queries;
using Basket.Application.Response;
using Basket.Core.Entities;
using EventBus.Messages.Events;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Basket.Api.Controllers
{
    [ApiVersion("1.0")]
    public class BasketController(IMediator mediator,IPublishEndpoint publishEndpoint,
        IMapper mapper,ILogger<BasketController> logger) : ApiController
    {
        [HttpGet("{username}")]
        public async Task<ActionResult<ShoppingCartResponse>> GetBasket(string username,CancellationToken cancellationToken)
        {
            return Ok(await mediator.Send(new GetBasketByUserNameQuery(username),cancellationToken));
        }
        [HttpPost]
        public async Task<ActionResult<ShoppingCartResponse>> CreateBasket([FromBody] CreateBasketCommand command,CancellationToken cancellationToken)
        {
            return Ok(await mediator.Send(command, cancellationToken));

        }

        [HttpDelete("{username}")]
        public async Task<ActionResult<bool>> DeleteBasket(string username,CancellationToken cancellationToken)
        {
            return Ok(await mediator.Send(new DeleteBasketCommand(username),cancellationToken));
        }


        [HttpPost]
        public async Task<IActionResult> Checkout([FromBody] BasketCheckout checkout)
        {
            var query = new GetBasketByUserNameQuery(checkout!.UserName!);
            var basket = await mediator.Send(query);

            //publish message in the rabbitmq
            var eventMsg = mapper.Map<BasketCheckoutEvent>(checkout);
            eventMsg.TotalPrice = basket.TotalPrice;
            await publishEndpoint.Publish(eventMsg);

            //log Info
            logger.LogInformation("BasketCheckoutEvent {EventId} {DateTime} {UseName}"
                ,eventMsg.CorrelationId,eventMsg.CreationDate,eventMsg.UserName);
            //remove basket
            var deleteCommand=new DeleteBasketCommand(checkout!.UserName!);
            await mediator.Send(deleteCommand);

            return Accepted();//202
        }
    }
}

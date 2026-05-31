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

namespace Basket.Api.Controllers.V2
{
    [ApiVersion("2.0")]
    public class BasketController(IMediator mediator,IPublishEndpoint publishEndpoint,
        IMapper mapper,ILogger<BasketController> logger) : ApiController
    {
       
        [HttpPost]
        public async Task<IActionResult> Checkout([FromBody] BasketCheckoutV2 checkout)
        {
            var query = new GetBasketByUserNameQuery(checkout!.UserName!);
            var basket = await mediator.Send(query);

            //publish message in the rabbitmq
            var eventMsg = mapper.Map<BasketCheckoutEventV2>(checkout);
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

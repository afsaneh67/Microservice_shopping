using System.Collections.Concurrent;
using EventBus.Messages.Events;
using MapsterMapper;
using MassTransit;
using MediatR;
using Ordering.Application.Features.Commands.CheckoutOrder;
using Ordering.Application.Features.Commands.CheckoutOrderV2;

namespace Ordering.Api.EventBusConsumer;
public class BasketOrderingConsumerV2
(IMediator mediator, IMapper mapper,
    ILogger<BasketOrderingConsumerV2> logger) : IConsumer<BasketCheckoutEventV2>
{
    public async Task Consume(ConsumeContext<BasketCheckoutEventV2> context)
    {
        using var scope = logger.BeginScope("Consuming event! {EventI} {Event}", context.MessageId, context.Message);
        var command=mapper.Map<CheckOurOrderCommandV2>(context.Message);
        //createorder
        var result = await mediator.Send(command);
        logger.LogInformation("CheckoutOrderCommandV2 Result orderId:{Result}", result);
    }
}

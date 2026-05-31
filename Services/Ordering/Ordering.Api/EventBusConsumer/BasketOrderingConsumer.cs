using System.Collections.Concurrent;
using EventBus.Messages.Events;
using MapsterMapper;
using MassTransit;
using MediatR;
using Ordering.Application.Features.Commands.CheckoutOrder;

namespace Ordering.Api.EventBusConsumer;
public class BasketOrderingConsumer
(IMediator mediator, IMapper mapper,
    ILogger<BasketOrderingConsumer> logger) : IConsumer<BasketCheckoutEvent>
{
    public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
    {
        using var scope = logger.BeginScope("Consuming event! {EventI} {Event}", context.MessageId, context.Message);
        var command=mapper.Map<CheckOurOrderCommand>(context.Message);
        //createorder
        var result = await mediator.Send(command);
        logger.LogInformation("CheckoutOrderCommand Result orderId:{Result}", result);
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventBus.Messages.Events;
using Mapster;
using Ordering.Application.Features.Commands.CheckoutOrder;
using Ordering.Application.Features.Commands.CheckoutOrderV2;
using Ordering.Application.Features.Commands.UpdateOrder;
using Ordering.Application.Responses;
using Ordering.Core.Entities;

namespace Ordering.Application.Mapping;
public class OrderMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Order, OrderResponse>();//.Map(x=>x.UserName,c=>c.UserName;
        config.NewConfig<OrderResponse, Order>();
        config.NewConfig<CheckOurOrderCommand, Order>();
        config.NewConfig<UpdateOrderCommand, Order>();
        config.NewConfig<BasketCheckoutEvent, CheckOurOrderCommand>();
        config.NewConfig<BasketCheckoutEventV2, CheckOurOrderCommandV2>();
        config.NewConfig<CheckOurOrderCommandV2,Order>();
    }
}


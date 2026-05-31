using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.Response;
using Basket.Core.Entities;
using EventBus.Messages.Events;

namespace Basket.Application.Mapper;

    public class ProfileMapper:Profile
    {
    public ProfileMapper()
    {
        CreateMap<ShoppingCartResponse, ShoppingCart>().ReverseMap();
        CreateMap<ShoppingCartItemsResponse, ShoppingCartItems>().ReverseMap();
        CreateMap<CreateBasketCommand, ShoppingCart>().ReverseMap();
        CreateMap<BasketCheckoutEvent, BasketCheckout>().ReverseMap();
        CreateMap<BasketCheckoutEventV2, BasketCheckoutV2>().ReverseMap();
    }
}


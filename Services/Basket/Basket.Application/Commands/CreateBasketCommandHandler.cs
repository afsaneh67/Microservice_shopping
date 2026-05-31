using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Basket.Application.GrpcService;
using Basket.Application.Response;
using Basket.Core.Entities;
using Basket.Core.Repositories;
using MediatR;

namespace Basket.Application.Commands;
public class CreateBasketCommand:IRequest<ShoppingCartResponse>
{
    public string? UserName { get; set; }
    public List<ShoppingCartItems> Items { get; set; }

    public CreateBasketCommand(string? userName, List<ShoppingCartItems> items)
    {
        UserName = userName;
        Items = items;
    }
}

public class CreateBasketCommandHandler(IBasketRepository basketRepository,IMapper mapper,DiscountGrpcService discountGrpcService) : IRequestHandler<CreateBasketCommand, ShoppingCartResponse>
{
    public async Task<ShoppingCartResponse> Handle(CreateBasketCommand request, CancellationToken cancellationToken)
    {

        foreach (var product in request.Items)
        {
            var discount = await discountGrpcService.GetDiscountByIdAsync(product.ProductId);
            product.Price -= discount.Amount;
        }
        var shoppingCart=mapper.Map<ShoppingCart>(request);
        var basket =await basketRepository.UpdateBasket(shoppingCart);
        var response = mapper.Map<ShoppingCartResponse>(shoppingCart);
        response.TotalPrice = response.CalculateOriginalPrice();
        return response;
    }
}


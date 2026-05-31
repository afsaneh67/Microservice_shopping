using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Basket.Application.Response;
using Basket.Core.Entities;
using Basket.Core.Repositories;
using MediatR;

namespace Basket.Application.Queries;
public class GetBasketByUserNameQuery(string userName) : IRequest<ShoppingCartResponse>
{
    public string UserName { get; set; } = userName;
}
public class GetBasketByUserNameQueryHandler(IBasketRepository basketRepository,IMapper mapper) : IRequestHandler<GetBasketByUserNameQuery,
   ShoppingCartResponse>
{
    public async Task<ShoppingCartResponse> Handle(GetBasketByUserNameQuery request, CancellationToken cancellationToken)
    {
        var basket=await basketRepository.GetBasket(request.UserName);
        if(basket == null)
        {
            return new ShoppingCartResponse(request.UserName);
        }
        var response= mapper.Map<ShoppingCartResponse>(basket);
        response.TotalPrice=response.CalculateOriginalPrice();
        return response;
    }
}


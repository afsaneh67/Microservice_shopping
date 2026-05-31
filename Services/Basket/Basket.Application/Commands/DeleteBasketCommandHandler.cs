using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Basket.Core.Repositories;
using MediatR;

namespace Basket.Application.Commands;
    public class DeleteBasketCommand:IRequest<bool>
    {
    public string UserName {  get; set; }

    public DeleteBasketCommand(string userName)
    {
        UserName = userName;
    }
}

public class DeleteBasketCommandHandler(IBasketRepository basketRepository) : IRequestHandler<DeleteBasketCommand, bool>
{
    public async Task<bool> Handle(DeleteBasketCommand request, CancellationToken cancellationToken)
    {
      await basketRepository.DeleteBasket(request.UserName);
        return true;
    }
}


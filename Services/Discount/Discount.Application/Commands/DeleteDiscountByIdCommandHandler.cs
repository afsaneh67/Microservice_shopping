using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Discount.Core.Interfaces;
using MediatR;

namespace Discount.Application.Commands;


public class DeleteDiscountByIdCommand : IRequest<bool>
{
    public string ProductId { get; set; }

    public DeleteDiscountByIdCommand(string productId)
    {
        ProductId = productId;
    }
}

public class DeleteDiscountByIdCommandHandler(IDiscountRepository discountRepository, IMapper mapper) : IRequestHandler<DeleteDiscountByIdCommand, bool>
{
    public async Task<bool> Handle(DeleteDiscountByIdCommand request, CancellationToken cancellationToken)
    {
        return await discountRepository.DeleteDiscountByProductName(request.ProductId);
    }
}

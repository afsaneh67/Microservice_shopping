using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Catalog.Application.Response;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Queries.Products;
public class GetProductByIdQuery:IRequest<ProductResponses>
{
    public string Id {  get; set; }
    public GetProductByIdQuery(string id)
    {
        Id = id;
    }
}
public class GetProductByIdQueryHandler (IProductRepository productRepository,IMapper mapper): IRequestHandler<GetProductByIdQuery, ProductResponses>
{
    public async Task<ProductResponses> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await productRepository.GetProductById(request.Id);
        if (result == null) throw new Exception($"not found");
        return mapper.Map<ProductResponses>(result);
    }
}


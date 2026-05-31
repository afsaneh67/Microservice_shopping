using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Catalog.Application.Queries.Products;
using Catalog.Application.Response;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Queries.Products;


public class GetAllProductByTypeQuery : IRequest<IEnumerable<ProductResponses>>
{
    public string Name { get; set; }
    public GetAllProductByTypeQuery(string name)
    {
        Name = name;
    }
}
public class GetAllProductByTypeQueryHandler(IProductRepository productRepository, IMapper mapper) : IRequestHandler<GetAllProductByNameQuery, IEnumerable<ProductResponses>>
{
    public async Task<IEnumerable<ProductResponses>> Handle(GetAllProductByNameQuery request, CancellationToken cancellationToken)
    {
        var result = await productRepository.GetProductsByTypeName(request.Name);
        return mapper.Map<IEnumerable<ProductResponses>>(result);
    }
}

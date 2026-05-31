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
public class GetAllProductsQuery:IRequest<IEnumerable<ProductResponses>>
{

}
public class GetAllProductsQueryHandler (IProductRepository productRepository,IMapper mapper): IRequestHandler<GetAllProductsQuery, IEnumerable<ProductResponses>>
{
    public async Task<IEnumerable<ProductResponses>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var result = await productRepository.GetProducts();
        return mapper.Map<IEnumerable<ProductResponses>>(result);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Catalog.Application.Response;
using Catalog.Core.CatalogSpec;
using Catalog.Core.Common;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Queries.Products;

public class GetAppProductsSpecQuery:CatalogSpecParams,IRequest<Pagination<ProductResponses>>
{
}
public class GetAppProductsSpecQueryHandler(IProductRepository productRepository,IMapper mapper) : IRequestHandler<GetAppProductsSpecQuery, Pagination<ProductResponses>>
{
    public async Task<Pagination<ProductResponses>> Handle(GetAppProductsSpecQuery request, CancellationToken cancellationToken)
    {
       var result=await productRepository.GetProductsSpec(request);
        return mapper.Map<Pagination<ProductResponses>>(result);
    }
}


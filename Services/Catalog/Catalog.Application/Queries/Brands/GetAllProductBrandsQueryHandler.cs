using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Catalog.Application.Response;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Queries.Brands;
public class GetAllProductBrandsQuery:IRequest<IEnumerable<BrandResponses>>
{

}
public class GetAllProductBrandsQueryHandler (IBrandRepository brandRepository,IMapper mapper): IRequestHandler<GetAllProductBrandsQuery, IEnumerable<BrandResponses>>
{
    public async Task<IEnumerable<BrandResponses>> Handle(GetAllProductBrandsQuery request, CancellationToken cancellationToken)
    {
        var result = brandRepository.GetProductBrands();
        return mapper.Map<IEnumerable<BrandResponses>>(result);
    }
}


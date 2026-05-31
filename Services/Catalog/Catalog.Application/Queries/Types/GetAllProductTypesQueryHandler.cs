using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Catalog.Application.Response;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Queries.Types;
public class GetAllProductTypesQuery : IRequest<IEnumerable<TypeRespones>>
{

}
public class GetAllProductTypesQueryHandler(ITypeRepository typeRepository, IMapper mapper)
    : IRequestHandler<GetAllProductTypesQuery, IEnumerable<TypeRespones>>
{
    public async Task<IEnumerable<TypeRespones>> Handle(GetAllProductTypesQuery request, CancellationToken cancellationToken)
    {
        var result = await typeRepository.GetProductTypes();
        return mapper.Map<IEnumerable<TypeRespones>>(result);
    }
}


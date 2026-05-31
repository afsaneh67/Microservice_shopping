using Catalog.Application.Commands.Products;
using Catalog.Application.Queries.Brands;
using Catalog.Application.Queries.Products;
using Catalog.Application.Queries.Types;
using Catalog.Application.Response;
using Catalog.Core.Common;
using Commom.Logging.Correlations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers
{
    public class CatalogController : ApiController
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CatalogController> _logger;
        private readonly ICorrelationIdGenerator _correlationIdGenerator;

        public CatalogController(IMediator mediator, ILogger<CatalogController> logger
            , ICorrelationIdGenerator correlationIdGenerator)
        {
            _mediator = mediator;
            _logger = logger;
            _correlationIdGenerator = correlationIdGenerator;
            _logger.LogInformation("corelationId {corelationId}", _correlationIdGenerator.Get());
        }

        [HttpGet]
        public async Task<ActionResult<Pagination<ProductResponses>>> GetProductsSpec([FromQuery] GetAppProductsSpecQuery request, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(request, cancellationToken));
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponses>>> GetAllProducts(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllProductsQuery(), cancellationToken);
            _logger.LogInformation("CatalogController GetAllProducts GetAllProductsQuery {resultCount}",result.Count());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponses>> GetProductById(string id, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetProductByIdQuery(id), cancellationToken));
        }


        [HttpGet("{name}")]
        public async Task<ActionResult<IEnumerable<ProductResponses>>> GetproductsByName(string name, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAllProductByNameQuery(name), cancellationToken));
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<BrandResponses>>> GetAllBrands(CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAllProductBrandsQuery(), cancellationToken));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TypeRespones>>> GetAllTypes(CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAllProductTypesQuery(), cancellationToken));
        }

        [HttpGet("{name}")]
        public async Task<ActionResult<IEnumerable<ProductResponses>>> GetAllProductsByBrandName(string name, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAlppProductByBrandQuery(name), cancellationToken));
        }

        [HttpGet("{name}")]
        public async Task<ActionResult<IEnumerable<ProductResponses>>> GetAllProductsByTypeName(string name, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new GetAllProductByTypeQuery(name), cancellationToken));
        }

        [HttpPost]
        public async Task<ActionResult<ProductResponses>> CreateProduct([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command, cancellationToken));
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateProduct([FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command, cancellationToken));
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteProduct(string id, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new DeleteProductCommand(id), cancellationToken));
        }

        public override bool Equals(object obj)
        {
            return obj is CatalogController controller &&
                   EqualityComparer<ICorrelationIdGenerator>.Default.Equals(_correlationIdGenerator, controller._correlationIdGenerator);
        }
    }
}

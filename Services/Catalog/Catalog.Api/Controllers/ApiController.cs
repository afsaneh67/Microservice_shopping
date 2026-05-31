using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers
{
    [ApiVersion("1.0")]
    [ApiController]
    [Route("api/V{version:apiVersion}/[controller]/[action]")]
    public class ApiController : ControllerBase
    {

    }
}

using Microsoft.AspNetCore.Mvc;

namespace Ordering.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/V{version:apiVersion}/[controller]/[action]")]
    public class ApiController : ControllerBase
    {
        
    }
}

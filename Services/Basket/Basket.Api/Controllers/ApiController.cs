using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Basket.Api.Controllers
{
  //  [ApiVersion("1.0")]
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    public class ApiController : ControllerBase
    {
      
    }
}

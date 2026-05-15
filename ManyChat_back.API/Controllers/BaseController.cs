using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ManyChat_back.API.Controllers
{
    [ApiVersion("1")]
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BaseController : ControllerBase { }
}

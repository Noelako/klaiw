using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace sql__C__API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class denjerwakoma : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public denjerwakoma(IConfiguration configuration)
        {
            _configuration = configuration;
        }
    }
}

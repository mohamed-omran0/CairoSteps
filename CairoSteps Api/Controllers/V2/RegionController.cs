using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CairoSteps_Api.Controllers.V2
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("2.0")]

    public class RegionController : ControllerBase
    {
        [HttpGet]
        //  [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> GetAllRegions2()
        {
            return Ok("Version 2!");
        }


    }
}

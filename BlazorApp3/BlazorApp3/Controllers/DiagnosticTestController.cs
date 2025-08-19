using Microsoft.AspNetCore.Mvc;

namespace BlazorApp3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiagnosticTestController : ControllerBase
    {
        [HttpPost("Echo")]
        public IActionResult Echo([FromBody] object data)
        {
            return Ok(new { received = data });
        }

        [HttpGet("Ping")]
        public IActionResult Ping()
        {
            return Ok("Ping OK");
        }
    }
}

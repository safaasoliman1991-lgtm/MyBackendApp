using Microsoft.AspNetCore.Mvc;

namespace MyBackendApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        [HttpPost("client-error")]
        public IActionResult ClientError([FromBody] object log)
        {
            Console.WriteLine("Client error log: " + log);
            // TODO: write to file / DB
            return Ok();
        }
    }
}

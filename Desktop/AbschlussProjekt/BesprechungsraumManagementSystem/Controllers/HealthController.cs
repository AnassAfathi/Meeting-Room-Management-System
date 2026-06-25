using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BesprechungsraumManagementSystem.Context;

namespace BesprechungsraumManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("API is running");
        [HttpGet("db")]
        public async Task<IActionResult> CheckDatabase([FromServices] DataContext db)
        {
            var CanConnect = await db.Database.CanConnectAsync();
            return Ok(CanConnect ? "Database connected" : "Database not reachable");
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController:ControllerBase
    {
        [Authorize(Policy = "AdminOnly")]
        [HttpGet("admin")]
        public IActionResult AdminDashboard()
        {
            return Ok("Welcome Admin");
        }
    }
}

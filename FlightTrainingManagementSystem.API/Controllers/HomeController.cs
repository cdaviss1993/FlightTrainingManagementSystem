using Microsoft.AspNetCore.Mvc;

namespace FlightTrainingManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "Welcome to the Flight Training Management System API!" });
        }
    }
}
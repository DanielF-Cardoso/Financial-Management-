using Microsoft.AspNetCore.Mvc;

namespace Fiap.FinancialManagement.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class HealthCheckController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "API is running",
            application = "Financial Management",
            framework = ".NET 10.0"
        });
    }
}
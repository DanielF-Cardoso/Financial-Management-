using Microsoft.AspNetCore.Mvc;

namespace Fiap.FinancialManagement.Api.Controllers;

[ApiController]
[Route("api/info")]
public class ApiInfoController : ControllerBase
{
    [HttpGet]
    public IActionResult GetInfo()
    {
        var response = new
        {
            name = "Personal finance management",
            description = "API for managing personal finances",
            version = "1.0.0",
            application = "Financial Management",
            framework = ".NET 10.0"
        };
        
        return Ok(response);
    }
}
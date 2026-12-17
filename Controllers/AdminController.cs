using Microsoft.AspNetCore.Mvc;

namespace DevSecOpsDemo.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private static readonly List<object> Users =
    [
        new { Id = 1, Name = "Amel", Role = "admin" },
        new { Id = 2, Name = "Bob", Role = "user" }
    ];

    // DAST-01 : endpoint d'administration sans authentification
    [HttpGet("users")]
    public IActionResult GetUsers() => Ok(Users);
}

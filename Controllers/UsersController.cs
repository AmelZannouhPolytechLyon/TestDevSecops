using Microsoft.AspNetCore.Mvc;

namespace DevSecOpsDemo.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private static readonly List<string> Names = ["Amel", "Bob", "Chloe"];

    // DAST-02 : donnée utilisateur concaténée dans une requête SQL simulée
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string name)
    {
        var query = $"SELECT * FROM Users WHERE Name = '{name}'";
        return Ok(new { Query = query, Results = Names.Where(n => n.Contains(name)) });
    }
}

using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase {
    [HttpGet]
    public IActionResult Get() => Ok(new[] { "Alice", "Bob" });
}

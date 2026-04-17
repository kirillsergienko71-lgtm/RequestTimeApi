using Microsoft.AspNetCore.Mvc;

namespace RequestTimeApi.Controllers;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        await Task.Delay(300); // можно менять время
        return Ok("Hello from API");
    }
}
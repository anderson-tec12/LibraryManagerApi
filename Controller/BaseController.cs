using Microsoft.AspNetCore.Mvc;

namespace LibraryManagerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseController : ControllerBase
{
    public string author { get; set; } = "Anderson B Silva";

    [HttpGet("heathCheck")]
    public IActionResult heathCheck()
    {
        return Ok(new { status = "OK" });
    }

}
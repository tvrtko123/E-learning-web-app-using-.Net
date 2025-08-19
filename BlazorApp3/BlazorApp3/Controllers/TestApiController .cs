using Microsoft.AspNetCore.Mvc;
using BlazorApp3.Models.Test;
using static BlazorApp3.Controllers.StudentSTEMTestingActivityController;

[Route("api/test")]
[ApiController]
public class TestApiController : ControllerBase
{
    [HttpPost("save")]
    [IgnoreAntiforgeryToken] // To rule out antiforgery issues
    public IActionResult Save([FromBody] DraftAnswerDto dto)
    {
        Console.WriteLine($"Received: AttemptId = {dto.AttemptId}, Answers = {string.Join(", ", dto.Answers)}");
        return Ok(new { success = true, received = dto });
    }
}

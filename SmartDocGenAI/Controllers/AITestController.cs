using Microsoft.AspNetCore.Mvc;
using SmartDocGenAI.Application.Abstractions;

namespace SmartDocGenAI.Controllers
{
    [ApiController]
    [Route("api/ai-test")]
    public class AITestController : ControllerBase
    {
        private readonly IAIProvider _aiProvider;

        public AITestController(IAIProvider aiProvider)
        {
            _aiProvider = aiProvider;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate(
            [FromBody] AITestRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Prompt is required."
                });
            }

            var result = await _aiProvider.GenerateAsync(
                request.Prompt,
                cancellationToken);

            return Ok(new
            {
                Success = true,
                GeneratedContent = result
            });
        }
    }

    public class AITestRequest
    {
        public string Prompt { get; set; } = string.Empty;
    }
}


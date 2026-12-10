using Microsoft.AspNetCore.Mvc;
using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Application.DTOs;

namespace SmartDocGenAI.Controllers
{
    public class DocumentEnhancementController : Controller
    {
        private readonly IAIDocumentEnhancementService enhancementService;
        private readonly ILogger<DocumentEnhancementController> logger;

        public DocumentEnhancementController(
            IAIDocumentEnhancementService enhancementService,
            ILogger<DocumentEnhancementController> logger)
        {
            this.enhancementService = enhancementService;
            this.logger = logger;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enhance(
            [FromBody] DocumentEnhancementRequest request,
            CancellationToken cancellationToken)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.SelectedText) ||
                string.IsNullOrWhiteSpace(request.Instruction))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Selected text and instruction are required."
                });
            }

            try
            {
                var result = await enhancementService.EnhanceAsync(
                    request,
                    cancellationToken);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, new
                {
                    success = false,
                    message = "The enhancement request was cancelled."
                });
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error occurred while enhancing document content.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to enhance the selected text."
                });
            }
        }
    }
}

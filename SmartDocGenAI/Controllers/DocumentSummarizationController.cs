using Microsoft.AspNetCore.Mvc;
using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Application.DTOs;

namespace SmartDocGenAI.Controllers
{
    public class DocumentSummarizationController: Controller 
    {
        private readonly IAIDocumentSummarizationService summarizationService;
        private readonly ILogger<DocumentSummarizationController> logger;

        public DocumentSummarizationController(
            IAIDocumentSummarizationService summarizationService,
            ILogger<DocumentSummarizationController> logger)
        {
            this.summarizationService = summarizationService;
            this.logger = logger;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Summarize(
            [FromBody] DocumentSummarizationRequest request,
            CancellationToken cancellationToken)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Document content is required."
                });
            }

            try
            {
                var result = await summarizationService.SummarizeAsync(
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
                    message = "The summarization request was cancelled."
                });
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error occurred while summarizing document.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to summarize the document."
                });
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Application.DTOs;
using SmartDocGenAI.Infrastructure.Documents;
using SmartDocGenAI.Models;

namespace SmartDocGenAI.Controllers
{
    public class DocumentGenerationController : Controller
    {
        private readonly IAIDocumentGenerator documentGenerator;
        private readonly IDocumentExportService documentExportService;

        public DocumentGenerationController(
            IAIDocumentGenerator documentGenerator,
            IDocumentExportService documentExportService)
        {
            this.documentGenerator = documentGenerator;
            this.documentExportService = documentExportService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new DocumentGenerationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generate(
            DocumentGenerationViewModel model,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            var request = new AIRequest
            {
                DocumentType = model.DocumentType,
                ProjectName = model.ProjectName,
                Description = model.Description,
                AdditionalInstructions = model.AdditionalInstructions
            };

            var response = await documentGenerator.GenerateAsync(
                request,
                cancellationToken);

            if (!response.Success)
            {
                ModelState.AddModelError(
                    string.Empty,
                    response.ErrorMessage ?? "Document generation failed.");

                return View("Index", model);
            }

            model.GeneratedContent = response.GeneratedContent;

            return View("Index", model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExportWord(DocumentExportRequest request)
        {
            try
            {
                var fileBytes = documentExportService.GenerateWord(request);

                var fileName = $"{request.ProjectName}_Document.docx";

                return File(
                    fileBytes,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExportPdf(DocumentExportRequest request)
        {
            try
            {
                var fileBytes = documentExportService.GeneratePdf(request);

                var fileName = $"{request.ProjectName}_Document.pdf";

                return File(
                    fileBytes,
                    "application/pdf",
                    fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

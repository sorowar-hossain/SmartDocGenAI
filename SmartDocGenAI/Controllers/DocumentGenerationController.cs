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
        private readonly IDocumentStorageService documentStorageService;

        public DocumentGenerationController(
            IAIDocumentGenerator documentGenerator,
            IDocumentExportService documentExportService,
            IDocumentStorageService documentStorageService)
        {
            this.documentGenerator = documentGenerator;
            this.documentExportService = documentExportService;
            this.documentStorageService = documentStorageService;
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


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(
            SavedDocumentDto document,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(document.ProjectName) ||
                string.IsNullOrWhiteSpace(document.DocumentType) ||
                string.IsNullOrWhiteSpace(document.Content))
            {
                TempData["ErrorMessage"] = "Required fields are missing.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(document.Id))
                {
                    // Update existing document
                    var updated = await documentStorageService.UpdateAsync(
                        document,
                        cancellationToken);

                    TempData[updated ? "SuccessMessage" : "ErrorMessage"] =
                        updated
                            ? "Document updated successfully."
                            : "Document not found.";
                }
                else
                {
                    // Save new document
                    await documentStorageService.SaveAsync(
                        document,
                        cancellationToken);

                    TempData["SuccessMessage"] = "Document saved successfully.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Unable to save the document.";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Infrastructure.Documents;
using SmartDocGenAI.Models;

namespace SmartDocGenAI.Controllers
{
    public class DocumentManagerController : Controller
    {
        private readonly IDocumentStorageService documentStorageService;

        public DocumentManagerController(
            IDocumentStorageService documentStorageService)
        {
            this.documentStorageService = documentStorageService;
        }

        public async Task<IActionResult> Index(
                 string? searchTerm,
                 string? selectedDocumentType,
                 CancellationToken cancellationToken)
        {
            var documents = await documentStorageService.GetAllAsync(
                cancellationToken);

            var filteredDocuments = documents.AsEnumerable();

            // Search by Project Name or Custom File Name
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                filteredDocuments = filteredDocuments.Where(d =>
                    (d.ProjectName?.Contains(
                        searchTerm,
                        StringComparison.OrdinalIgnoreCase) ?? false)
                    ||
                    (d.CustomFileName?.Contains(
                        searchTerm,
                        StringComparison.OrdinalIgnoreCase) ?? false));
            }

            // Filter by Document Type
            if (!string.IsNullOrWhiteSpace(selectedDocumentType))
            {
                filteredDocuments = filteredDocuments.Where(d =>
                    string.Equals(
                        d.DocumentType,
                        selectedDocumentType,
                        StringComparison.OrdinalIgnoreCase));
            }

            var viewModel = new DocumentManagerViewModel
            {
                Documents = filteredDocuments.ToList(),

                SearchTerm = searchTerm,

                SelectedDocumentType = selectedDocumentType,

                DocumentTypes = documents
                    .Select(d => d.DocumentType)
                    .Where(type => !string.IsNullOrWhiteSpace(type))
                    .Distinct()
                    .OrderBy(type => type)
                    .ToList()
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Details(
                string id,
                CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var document = await documentStorageService.GetByIdAsync(
                id,
                cancellationToken);

            if (document == null)
                return NotFound();

            return View(document);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(
                string id,
                CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var document = await documentStorageService.GetByIdAsync(
                id,
                cancellationToken);

            if (document == null)
                return NotFound();

            var model = new DocumentGenerationViewModel
            {
                ProjectName = document.ProjectName,
                DocumentType = document.DocumentType,
                CustomFileName = document.CustomFileName,
                GeneratedContent = document.Content
            };

            ViewBag.DocumentId = document.Id;

            return View(
                "~/Views/DocumentGeneration/Index.cshtml",
                model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(
                string id,
                CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            try
            {
                var deleted = await documentStorageService.DeleteAsync(
                    id,
                    cancellationToken);

                if (deleted)
                {
                    TempData["SuccessMessage"] =
                        "Document deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] =
                        "Document not found or already deleted.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "Unable to delete the document.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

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
    }
}

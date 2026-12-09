using SmartDocGenAI.Application.DTOs;

namespace SmartDocGenAI.Models
{
    public class DocumentManagerViewModel
    {
        public List<SavedDocumentDto> Documents { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? SelectedDocumentType { get; set; }
        public List<string> DocumentTypes { get; set; } = new();
    }
}

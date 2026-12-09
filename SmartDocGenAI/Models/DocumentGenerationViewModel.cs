using System.ComponentModel.DataAnnotations;

namespace SmartDocGenAI.Models
{
    public class DocumentGenerationViewModel
    {
        [Required]
        public string DocumentType { get; set; } = string.Empty;

        [Required]
        public string ProjectName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? AdditionalInstructions { get; set; }

        public string? GeneratedContent { get; set; }
        public string? CustomFileName { get; set; } 
        
    }
}

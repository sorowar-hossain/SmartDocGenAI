using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.DTOs
{
    public class SavedDocumentDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string ProjectName { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string CustomFileName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}

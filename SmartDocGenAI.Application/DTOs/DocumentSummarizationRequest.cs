using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.DTOs
{
    public class DocumentSummarizationRequest
    {
        public string Content { get; set; } = string.Empty;
        public string SummaryType { get; set; } = "Brief";
        public string? AdditionalInstructions { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.DTOs
{
    public class DocumentSummarizationResponse
    {
        public string OriginalContent { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public string SummaryType { get; set; } = string.Empty;
    }
}

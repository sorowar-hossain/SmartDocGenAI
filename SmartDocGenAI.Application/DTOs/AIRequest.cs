using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.DTOs
{
    public class AIRequest
    {
        public string DocumentType { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? AdditionalInstructions { get; set; }
    }
}

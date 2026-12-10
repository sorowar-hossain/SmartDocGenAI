using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.DTOs
{
    public class DocumentEnhancementResponse
    {
        public string OriginalText { get; set; } = string.Empty;
        public string EnhancedText { get; set; } = string.Empty;
    }
}

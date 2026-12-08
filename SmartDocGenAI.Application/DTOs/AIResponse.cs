using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.DTOs
{
    public class AIResponse
    {
        public bool Success { get; set; }
        public string? GeneratedContent { get; set; }
        public string? ErrorMessage { get; set; }
    }
}

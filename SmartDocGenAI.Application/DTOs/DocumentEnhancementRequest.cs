using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.DTOs
{
    public class DocumentEnhancementRequest
    {
        public string SelectedText { get; set; } = string.Empty;
        public string Instruction { get; set; } = string.Empty;
    }
}

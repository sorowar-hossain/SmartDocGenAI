using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Infrastructure.AI.Configuration
{
    public class GemmaOptions
    {
        public string ModelPath { get; set; } = string.Empty;
        public int ContextLength { get; set; } = 8192;
        public int MaxNewTokens { get; set; } = 512;
    }
}

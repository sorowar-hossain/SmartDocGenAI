using SmartDocGenAI.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.Abstractions
{
    public interface IAIDocumentEnhancementService
    {
        Task<DocumentEnhancementResponse> EnhanceAsync(
            DocumentEnhancementRequest request,
            CancellationToken cancellationToken = default);
    }
}

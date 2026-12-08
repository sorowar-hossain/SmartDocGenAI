using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.Services
{
    public class AIDocumentGeneratorService : IAIDocumentGenerator
    {
        private readonly IAIProvider aiProvider; 

        public AIDocumentGeneratorService(IAIProvider aiProvider)
        {
            this.aiProvider = aiProvider;
        }

        public async Task<AIResponse> GenerateAsync(
            AIRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.ProjectName))
                throw new ArgumentException("Project name is required.");

            if (string.IsNullOrWhiteSpace(request.Description))
                throw new ArgumentException("Project description is required.");

            var prompt = $"""
            You are an enterprise software documentation assistant.

            Generate content for the following document.

            Document Type: {request.DocumentType}
            Project Name: {request.ProjectName}
            Project Description: {request.Description}

            Additional Instructions:
            {request.AdditionalInstructions}

            Write professionally.
            Do not invent confirmed business facts.
            Clearly identify assumptions requiring user confirmation.
            """;

            var content = await aiProvider.GenerateAsync(
                prompt,
                cancellationToken);

            return new AIResponse
            {
                Success = true,
                GeneratedContent = content
            };
        }
    }
}

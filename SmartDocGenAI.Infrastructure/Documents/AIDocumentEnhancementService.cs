using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Infrastructure.Documents
{
    public class AIDocumentEnhancementService
    : IAIDocumentEnhancementService
    {
        private readonly IAIProvider aiProvider;

        public AIDocumentEnhancementService(
            IAIProvider aiProvider)
        {
            this.aiProvider = aiProvider;
        }

        public async Task<DocumentEnhancementResponse> EnhanceAsync(
            DocumentEnhancementRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.SelectedText))
            {
                throw new ArgumentException(
                    "Selected text cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(request.Instruction))
            {
                throw new ArgumentException(
                    "Enhancement instruction cannot be empty.");
            }

            var prompt = BuildPrompt(request);

            var enhancedText = await aiProvider.GenerateAsync(
                prompt,
                cancellationToken);

            return new DocumentEnhancementResponse
            {
                OriginalText = request.SelectedText,
                EnhancedText = enhancedText.Trim()
            };
        }

        private static string BuildPrompt(
            DocumentEnhancementRequest request)
        {
            return $"""
            You are a professional document writing assistant.

            Your task is to enhance the supplied text according
            to the user's instruction.

            User instruction:
            {request.Instruction}

            Original text:
            {request.SelectedText}

            Important rules:
            1. Preserve the original meaning.
            2. Do not introduce unsupported facts.
            3. Maintain a professional writing style.
            4. Return only the enhanced text.
            5. Do not include explanations or introductory phrases.
            """;
        }
    }
}

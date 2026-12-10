using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Application.Services;
using SmartDocGenAI.Infrastructure.AI.Configuration;
using SmartDocGenAI.Infrastructure.AI.Providers;
using SmartDocGenAI.Infrastructure.Documents;

namespace SmartDocGenAI.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddGemmaAI(
               this IServiceCollection services,
               IConfiguration configuration)
        {
            services.Configure<GemmaOptions>(
                configuration.GetSection("AI:Gemma"));

            services.AddSingleton<IAIProvider, GemmaAIProvider>();

            services.AddScoped<
                IAIDocumentGenerator,
                AIDocumentGeneratorService>();

            return services;
        }

        public static IServiceCollection AddInfrastructure(
                this IServiceCollection services,
                IConfiguration configuration)
        {
            services.AddScoped<
                IDocumentExportService,
                DocumentExportService>();

            services.Configure<DocumentStorageOptions>(
                configuration.GetSection("DocumentStorage"));


            services.AddScoped<
                IDocumentStorageService,
                DocumentStorageService>();
            services.AddScoped<
                IAIDocumentEnhancementService,
                AIDocumentEnhancementService>();
            services.AddScoped<
                IAIDocumentSummarizationService,
                AIDocumentSummarizationService>();

            return services;
        }


    }
}

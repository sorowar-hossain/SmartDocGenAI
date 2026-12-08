using Microsoft.Extensions.Options;
using Microsoft.ML.OnnxRuntimeGenAI;
using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Infrastructure.AI.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Infrastructure.AI.Providers
{
    public sealed class GemmaAIProvider : IAIProvider, IDisposable
    {
        private readonly OgaHandle ogaHandle;
        private readonly Model model;
        private readonly Tokenizer tokenizer;
        private readonly GemmaOptions options; 

        private readonly SemaphoreSlim generationLock = new(1, 1); 

        public GemmaAIProvider(IOptions<GemmaOptions> options)
        {
            this.options = options.Value;

            if (string.IsNullOrWhiteSpace(this.options.ModelPath))
                throw new InvalidOperationException(
                    "Gemma model path is not configured.");

            if (!Directory.Exists(this.options.ModelPath))
                throw new DirectoryNotFoundException(
                    $"Gemma model directory not found: {this.options.ModelPath}");

            if (this.options.MaxNewTokens <= 0 ||
                this.options.ContextLength <= 0 ||
                this.options.ContextLength > 8192)
            {
                throw new InvalidOperationException(
                    "Invalid Gemma generation settings.");
            }

            ogaHandle = new OgaHandle();

            model = new Model(this.options.ModelPath);

            tokenizer = new Tokenizer(model);
        }

        public async Task<string> GenerateAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt cannot be empty.");

            await generationLock.WaitAsync(cancellationToken);

            try
            {
                return await Task.Run(
                    () => GenerateInternal(prompt, cancellationToken),
                    cancellationToken);
            }
            finally
            {
                generationLock.Release();
            }
        }

        private string GenerateInternal(
            string prompt,
            CancellationToken cancellationToken)
        {
            // Gemma does not support a separate system role
            // in the supplied chat template.
            var stopwatch = Stopwatch.StartNew();

            string formattedPrompt = $"""
            <bos><start_of_turn>user
            {prompt.Trim()}<end_of_turn>
            <start_of_turn>model
            """;

            var sequences = tokenizer.Encode(formattedPrompt);

            using var generatorParams = new GeneratorParams(model);

            generatorParams.SetSearchOption(
                "max_length",
                options.ContextLength);

            using var generator = new Generator(
                model,
                generatorParams);

            generator.AppendTokenSequences(sequences);

            using var tokenizerStream = tokenizer.CreateStream();

            var response = new StringBuilder();

            int generatedTokens = 0;

            while (!generator.IsDone() &&
                   generatedTokens < options.MaxNewTokens)
            {
                cancellationToken.ThrowIfCancellationRequested();

                generator.GenerateNextToken();

                var sequence = generator.GetSequence(0);

                string token = tokenizerStream.Decode(
                    sequence[^1]);

                response.Append(token);

                generatedTokens++;
            }

            stopwatch.Stop();

            Console.WriteLine(
                $"Gemma generation time: {stopwatch.ElapsedMilliseconds} ms");

            return response
             .ToString()
             .Replace("▁", " ")
             .Trim();
        }

        public void Dispose()
        {
            tokenizer.Dispose();
            model.Dispose();
            ogaHandle.Dispose();
            generationLock.Dispose();
        }
    }
}

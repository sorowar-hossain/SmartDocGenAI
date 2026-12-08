using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.Abstractions
{
    /*
        Why do we need this interface?
        We don't want our Application layer to know whether AI is running 
        through Gemma, OpenAI, or Azure OpenAI.
        It only needs to know that an AI provider can generate text.
    */
    public interface IAIProvider
    {
        Task<string> GenerateAsync(string prompt,CancellationToken cancellationToken = default);
    }
}

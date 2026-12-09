using SmartDocGenAI.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDocGenAI.Application.Abstractions
{
    public interface IDocumentStorageService
    {
        Task<string> SaveAsync(
            SavedDocumentDto document,
            CancellationToken cancellationToken = default);

        Task<SavedDocumentDto?> GetByIdAsync(
            string id,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<SavedDocumentDto>> GetAllAsync(
            CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(
           string id,
           CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(
            SavedDocumentDto document,
            CancellationToken cancellationToken = default);
    }
}

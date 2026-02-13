using Projekt.Models.Entities;

namespace Projekt.Repositories.Interfaces;

public interface ICaseRepository
{
    IQueryable<Case> Query();
    Task<Case?> GetByIdAsync(int id);
    Task<Case?> GetByIdWithDocumentsAsync(int id);
    Task AddAsync(Case @case);
    void Update(Case @case);
}

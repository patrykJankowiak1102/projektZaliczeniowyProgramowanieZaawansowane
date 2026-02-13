using Projekt.Models.Entities;

namespace Projekt.Repositories.Interfaces;

public interface ISenderRepository
{
    IQueryable<Sender> Query();
    Task<Sender?> GetByIdAsync(int id);
    Task AddAsync(Sender sender);
}

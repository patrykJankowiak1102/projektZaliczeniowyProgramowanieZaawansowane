using System.Linq.Expressions;
using Projekt.Models.Entities;

namespace Projekt.Repositories.Interfaces;

public interface IDocumentRepository
{
    IQueryable<Document> Query();
    Task<Document?> GetByIdAsync(int id);
    Task<Document?> GetByIdWithDetailsAsync(int id);
    Task<bool> ExistsByNumberAsync(string number, int? excludingId = null);
    Task AddAsync(Document document);
    void Update(Document document);
    void Remove(Document document);
    Task<List<Document>> GetListAsync(Expression<Func<Document, bool>> predicate);
}

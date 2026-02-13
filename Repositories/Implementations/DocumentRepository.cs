using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Projekt.Data;
using Projekt.Models.Entities;
using Projekt.Repositories.Interfaces;

namespace Projekt.Repositories.Implementations;

public class DocumentRepository : IDocumentRepository
{
    private readonly ApplicationDbContext _context;

    public DocumentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<Document> Query()
    {
        return _context.Documents.AsQueryable();
    }

    public Task<Document?> GetByIdAsync(int id)
    {
        return _context.Documents.FirstOrDefaultAsync(document => document.Id == id);
    }

    public Task<Document?> GetByIdWithDetailsAsync(int id)
    {
        return _context.Documents
            .Include(document => document.Sender)
            .Include(document => document.Case)
            .Include(document => document.AssignedEmployee)
            .FirstOrDefaultAsync(document => document.Id == id);
    }

    public Task<bool> ExistsByNumberAsync(string number, int? excludingId = null)
    {
        var query = _context.Documents.Where(document => document.Number == number);

        if (excludingId.HasValue)
        {
            query = query.Where(document => document.Id != excludingId.Value);
        }

        return query.AnyAsync();
    }

    public Task AddAsync(Document document)
    {
        return _context.Documents.AddAsync(document).AsTask();
    }

    public void Update(Document document)
    {
        _context.Documents.Update(document);
    }

    public void Remove(Document document)
    {
        _context.Documents.Remove(document);
    }

    public Task<List<Document>> GetListAsync(Expression<Func<Document, bool>> predicate)
    {
        return _context.Documents.Where(predicate).ToListAsync();
    }
}

using Microsoft.EntityFrameworkCore;
using Projekt.Data;
using Projekt.Models.Entities;
using Projekt.Repositories.Interfaces;

namespace Projekt.Repositories.Implementations;

public class CaseRepository : ICaseRepository
{
    private readonly ApplicationDbContext _context;

    public CaseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<Case> Query()
    {
        return _context.Cases.AsQueryable();
    }

    public Task<Case?> GetByIdAsync(int id)
    {
        return _context.Cases.FirstOrDefaultAsync(@case => @case.Id == id);
    }

    public Task<Case?> GetByIdWithDocumentsAsync(int id)
    {
        return _context.Cases
            .Include(@case => @case.Documents)
            .ThenInclude(document => document.AssignedEmployee)
            .FirstOrDefaultAsync(@case => @case.Id == id);
    }

    public Task AddAsync(Case @case)
    {
        return _context.Cases.AddAsync(@case).AsTask();
    }

    public void Update(Case @case)
    {
        _context.Cases.Update(@case);
    }
}

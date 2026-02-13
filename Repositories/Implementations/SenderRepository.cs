using Microsoft.EntityFrameworkCore;
using Projekt.Data;
using Projekt.Models.Entities;
using Projekt.Repositories.Interfaces;

namespace Projekt.Repositories.Implementations;

public class SenderRepository : ISenderRepository
{
    private readonly ApplicationDbContext _context;

    public SenderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<Sender> Query()
    {
        return _context.Senders.AsQueryable();
    }

    public Task<Sender?> GetByIdAsync(int id)
    {
        return _context.Senders.FirstOrDefaultAsync(sender => sender.Id == id);
    }

    public Task AddAsync(Sender sender)
    {
        return _context.Senders.AddAsync(sender).AsTask();
    }
}

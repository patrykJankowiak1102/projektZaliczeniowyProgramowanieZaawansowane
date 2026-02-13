using Microsoft.EntityFrameworkCore;
using Projekt.Data;
using Projekt.Models.Entities;
using Projekt.Repositories.Interfaces;

namespace Projekt.Repositories.Implementations;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<Employee> Query()
    {
        return _context.Employees.AsQueryable();
    }

    public Task<Employee?> GetByIdAsync(int id)
    {
        return _context.Employees.FirstOrDefaultAsync(employee => employee.Id == id);
    }

    public Task<Employee?> GetByIdentityUserIdAsync(string identityUserId)
    {
        return _context.Employees.FirstOrDefaultAsync(employee => employee.IdentityUserId == identityUserId);
    }

    public Task AddAsync(Employee employee)
    {
        return _context.Employees.AddAsync(employee).AsTask();
    }
}

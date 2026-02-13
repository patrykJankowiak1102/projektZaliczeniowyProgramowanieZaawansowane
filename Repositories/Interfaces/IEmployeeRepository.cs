using Projekt.Models.Entities;

namespace Projekt.Repositories.Interfaces;

public interface IEmployeeRepository
{
    IQueryable<Employee> Query();
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee?> GetByIdentityUserIdAsync(string identityUserId);
    Task AddAsync(Employee employee);
}

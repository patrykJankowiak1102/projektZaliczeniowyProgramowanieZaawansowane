using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Projekt.Models.Entities;
using Projekt.Models.ViewModels;
using Projekt.Repositories.Interfaces;
using Projekt.Services.Interfaces;

namespace Projekt.Services.Implementations;

public class EmployeeManagementService : IEmployeeManagementService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeManagementService(
        UserManager<ApplicationUser> userManager,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<EmployeeListItemViewModel>> GetAllAsync()
    {
        return await _employeeRepository.Query()
            .Include(employee => employee.IdentityUser)
            .OrderBy(employee => employee.FullName)
            .Select(employee => new EmployeeListItemViewModel
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Email = employee.IdentityUser != null ? employee.IdentityUser.Email ?? string.Empty : string.Empty
            })
            .ToListAsync();
    }

    public async Task<(bool Success, List<string> Errors)> CreateAsync(EmployeeCreateViewModel model)
    {
        var errors = new List<string>();

        var existingUser = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (existingUser is not null)
        {
            errors.Add("Użytkownik o podanym emailu już istnieje.");
            return (false, errors);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            errors.AddRange(createResult.Errors.Select(error => error.Description));
            return (false, errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "Employee");
        if (!roleResult.Succeeded)
        {
            errors.AddRange(roleResult.Errors.Select(error => error.Description));
            await _userManager.DeleteAsync(user);
            return (false, errors);
        }

        var employee = new Employee
        {
            FullName = model.FullName.Trim(),
            IdentityUserId = user.Id
        };

        try
        {
            await _employeeRepository.AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();
            return (true, []);
        }
        catch
        {
            await _userManager.DeleteAsync(user);
            return (false, ["Nie udało się utworzyć rekordu pracownika."]);
        }
    }
}

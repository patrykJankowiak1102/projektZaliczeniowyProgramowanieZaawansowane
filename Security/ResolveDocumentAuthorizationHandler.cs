using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Projekt.Models.Entities;
using Projekt.Repositories.Interfaces;

namespace Projekt.Security;

public class ResolveDocumentAuthorizationHandler : AuthorizationHandler<ResolveDocumentRequirement, int>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDocumentRepository _documentRepository;

    public ResolveDocumentAuthorizationHandler(
        UserManager<ApplicationUser> userManager,
        IEmployeeRepository employeeRepository,
        IDocumentRepository documentRepository)
    {
        _userManager = userManager;
        _employeeRepository = employeeRepository;
        _documentRepository = documentRepository;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ResolveDocumentRequirement requirement,
        int resource)
    {
        if (!context.User.Identity?.IsAuthenticated ?? true)
        {
            return;
        }

        var user = await _userManager.GetUserAsync(context.User);
        if (user is null)
        {
            return;
        }

        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            context.Succeed(requirement);
            return;
        }

        if (!await _userManager.IsInRoleAsync(user, "Employee"))
        {
            return;
        }

        var employee = await _employeeRepository.GetByIdentityUserIdAsync(user.Id);
        if (employee is null)
        {
            return;
        }

        var document = await _documentRepository.GetByIdAsync(resource);
        if (document is null)
        {
            return;
        }

        if (document.AssignedEmployeeId == employee.Id)
        {
            context.Succeed(requirement);
        }
    }
}
